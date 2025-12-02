using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000012 RID: 18
	public class NavalPatrolPartiesCampaignBehavior : CampaignBehaviorBase, INavalPatrolPartiesCampaignBehavior
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChangedEvent));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreated));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005EA6 File Offset: 0x000040A6
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase destroyerParty)
		{
			if (party.IsPatrolParty && party.PatrolPartyComponent.IsNaval)
			{
				this._patrolParties.Remove(party.HomeSettlement);
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005ED0 File Offset: 0x000040D0
		private void SettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party != null && party.IsPatrolParty && party.PatrolPartyComponent.IsNaval && settlement == party.HomeSettlement)
			{
				for (int i = 0; i < party.Ships.Count; i++)
				{
					RepairShipAction.ApplyForFree(party.Ships[i]);
				}
				foreach (ShipTemplateStack shipTemplateStack in Campaign.Current.Models.SettlementPatrolModel.GetPartyTemplateForPatrolParty(settlement, true).ShipHulls)
				{
					ShipHull shipHull = shipTemplateStack.ShipHull;
					int num = party.Ships.Count((Ship x) => x.ShipHull == shipHull);
					if (num < shipTemplateStack.MaxValue)
					{
						for (int j = 0; j < shipTemplateStack.MaxValue - num; j++)
						{
							Ship ship = new Ship(shipHull);
							ChangeShipOwnerAction.ApplyByTransferring(party.Party, ship);
						}
					}
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005FEC File Offset: 0x000041EC
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
		{
			if (!mobileParty.IsPatrolParty || mobileParty.IsDisbanding)
			{
				return;
			}
			if (!mobileParty.PatrolPartyComponent.IsNaval)
			{
				return;
			}
			Settlement currentSettlement = mobileParty.CurrentSettlement;
			if (((currentSettlement != null) ? currentSettlement.SiegeEvent : null) != null && mobileParty.CurrentSettlement.SiegeEvent.IsBlockadeActive)
			{
				return;
			}
			this.CalculateVisitHomeSettlementScoreDueToShipHealth(mobileParty, p);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006048 File Offset: 0x00004248
		private void CalculateVisitHomeSettlementScoreDueToShipHealth(MobileParty mobileParty, PartyThinkParams p)
		{
			if (this.CanVisitSettlement(mobileParty, mobileParty.HomeSettlement))
			{
				float overallShipHealthRatio = this.GetOverallShipHealthRatio(mobileParty);
				if (overallShipHealthRatio < 0.95f)
				{
					float num = 1f / MathF.Max(overallShipHealthRatio, 0.01f);
					MobileParty.NavigationType navigationType;
					float num2;
					bool flag;
					AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, mobileParty.HomeSettlement, true, ref navigationType, ref num2, ref flag);
					AIBehaviorData item;
					item..ctor(mobileParty.HomeSettlement, 2, navigationType, false, flag, true);
					float num3;
					if (p.TryGetBehaviorScore(ref item, ref num3))
					{
						p.SetBehaviorScore(ref item, num + num3);
						return;
					}
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, num);
					p.AddBehaviorScore(ref valueTuple);
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000060D7 File Offset: 0x000042D7
		private bool CanVisitSettlement(MobileParty mobileParty, Settlement settlement)
		{
			return settlement.SiegeEvent == null || !settlement.SiegeEvent.IsBlockadeActive;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000060F4 File Offset: 0x000042F4
		private float GetOverallShipHealthRatio(MobileParty mobileParty)
		{
			float num = (float)Campaign.Current.Models.SettlementPatrolModel.GetPartyTemplateForPatrolParty(mobileParty.HomeSettlement, true).ShipHulls.Sum((ShipTemplateStack x) => x.ShipHull.MaxHitPoints * x.MaxValue);
			return mobileParty.Ships.Sum((Ship x) => MathF.Min(x.HitPoints, (float)x.ShipHull.MaxHitPoints)) / num;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006173 File Offset: 0x00004373
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party.IsPatrolParty && party.PatrolPartyComponent.IsNaval)
			{
				Settlement homeSettlement = party.HomeSettlement;
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006194 File Offset: 0x00004394
		private void DailyTickSettlement(Settlement settlement)
		{
			TextObject textObject;
			if (this.CanSettlementSpawnNewPartyCurrently(settlement, out textObject))
			{
				CampaignTime campaignTime;
				if (!this._partyGenerationQueue.TryGetValue(settlement, out campaignTime))
				{
					this.UpdateSettlementQueue(settlement, CampaignTime.Now + Campaign.Current.Models.SettlementPatrolModel.GetPatrolPartySpawnDuration(settlement, true));
					return;
				}
				if (campaignTime.IsPast)
				{
					this.SpawnPatrolParty(settlement);
					return;
				}
			}
			else
			{
				this.UpdateSettlementParties(settlement);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000061FC File Offset: 0x000043FC
		private void OnNewGameCreated(CampaignGameStarter starter, int index)
		{
			if (index == 88)
			{
				foreach (Town town in Town.AllFiefs)
				{
					TextObject textObject;
					if (this.CanSettlementSpawnNewPartyCurrently(town.Settlement, out textObject))
					{
						this.SpawnPatrolParty(town.Settlement);
					}
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006264 File Offset: 0x00004464
		private void OnSettlementOwnerChangedEvent(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			if (this.GetNavalPatrolParty(settlement) != null)
			{
				this.RemoveSettlementParties(settlement);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006278 File Offset: 0x00004478
		private bool CanSettlementSpawnNewPartyCurrently(Settlement settlement, out TextObject reason)
		{
			if (!Campaign.Current.Models.SettlementPatrolModel.CanSettlementHavePatrolParties(settlement, true))
			{
				PolicyObject coastalGuardEdict = NavalPolicies.CoastalGuardEdict;
				reason = new TextObject("{=ipat9DbO}No {POLICY_NAME}", null);
				reason.SetTextVariable("POLICY_NAME", coastalGuardEdict.Name);
				return false;
			}
			if (settlement.InRebelliousState)
			{
				reason = new TextObject("{=UHDv0qer}Rebellious", null);
				return false;
			}
			if (settlement.Town.IsUnderSiege || settlement.Party.MapEvent != null)
			{
				reason = new TextObject("{=BhiOmgst}Under Siege", null);
				return false;
			}
			reason = TextObject.GetEmpty();
			return this.GetNavalPatrolParty(settlement) == null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006316 File Offset: 0x00004516
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Settlement, CampaignTime>>("_partyGenerationQueue", ref this._partyGenerationQueue);
			dataStore.SyncData<Dictionary<Settlement, MobileParty>>("_patrolParties", ref this._patrolParties);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000633C File Offset: 0x0000453C
		private void UpdateSettlementParties(Settlement settlement)
		{
			if (!Campaign.Current.Models.SettlementPatrolModel.CanSettlementHavePatrolParties(settlement, true) && this.GetNavalPatrolParty(settlement) != null)
			{
				this.RemoveSettlementParties(settlement);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006368 File Offset: 0x00004568
		private void RemoveSettlementParties(Settlement settlement)
		{
			this._partyGenerationQueue.Remove(settlement);
			MobileParty navalPatrolParty = this.GetNavalPatrolParty(settlement);
			navalPatrolParty.MapEventSide = null;
			if (navalPatrolParty.IsActive)
			{
				DestroyPartyAction.Apply(null, navalPatrolParty);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000063A0 File Offset: 0x000045A0
		private void UpdateSettlementQueue(Settlement settlement, CampaignTime time)
		{
			this._partyGenerationQueue[settlement] = time;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000063B0 File Offset: 0x000045B0
		private void SpawnPatrolParty(Settlement settlement)
		{
			this._partyGenerationQueue.Remove(settlement);
			PartyTemplateObject partyTemplateForPatrolParty = Campaign.Current.Models.SettlementPatrolModel.GetPartyTemplateForPatrolParty(settlement, true);
			MobileParty value = PatrolPartyComponent.CreatePatrolParty("naval_patrol_party_1", settlement.PortPosition, 8f * Campaign.Current.EstimatedAverageBanditPartySpeed, settlement, partyTemplateForPatrolParty);
			this._patrolParties[settlement] = value;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006414 File Offset: 0x00004614
		public TextObject GetSettlementPatrolStatus(Settlement settlement)
		{
			TextObject textObject = TextObject.GetEmpty();
			MobileParty navalPatrolParty = this.GetNavalPatrolParty(settlement);
			TextObject textObject2;
			CampaignTime campaignTime;
			if (navalPatrolParty != null)
			{
				textObject = new TextObject("{=sUb6FHIE}{REMAINING_TROOP_COUNT}/{TOTAL_TROOP_COUNT}", null);
				textObject.SetTextVariable("REMAINING_TROOP_COUNT", navalPatrolParty.MemberRoster.TotalManCount);
				textObject.SetTextVariable("TOTAL_TROOP_COUNT", navalPatrolParty.Party.PartySizeLimit);
			}
			else if (!this.CanSettlementSpawnNewPartyCurrently(settlement, out textObject2))
			{
				textObject = textObject2;
			}
			else if (this._partyGenerationQueue.TryGetValue(settlement, out campaignTime))
			{
				int num = (campaignTime == CampaignTime.Zero) ? 1 : Math.Max((int)Math.Ceiling((double)campaignTime.RemainingDaysFromNow), 1);
				textObject = new TextObject("{=LvwUsZ9p}Ready in {DAYS} {?DAYS > 1}days{?}day{\\?}", null);
				textObject.SetTextVariable("DAYS", num);
			}
			else
			{
				textObject = new TextObject("{=trainingPatrolParties}Training", null);
			}
			return textObject;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000064DC File Offset: 0x000046DC
		public MobileParty GetNavalPatrolParty(Settlement settlement)
		{
			MobileParty result;
			if (this._patrolParties.TryGetValue(settlement, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x04000068 RID: 104
		private Dictionary<Settlement, CampaignTime> _partyGenerationQueue = new Dictionary<Settlement, CampaignTime>();

		// Token: 0x04000069 RID: 105
		private Dictionary<Settlement, MobileParty> _patrolParties = new Dictionary<Settlement, MobileParty>();
	}
}
