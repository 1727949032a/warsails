using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200015D RID: 349
	public class ShipRepairCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001673 RID: 5747 RVA: 0x0009ADF8 File Offset: 0x00098FF8
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.SettlementOwnerChanged));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnAfterSettlementEnter));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x0009AE90 File Offset: 0x00099090
		private void OnShipDestroyed(PartyBase party, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			if (detail == 1 && party.IsMobile && party.MobileParty.HasPerk(NavalPerks.Boatswain.ShipwrightsHand, false))
			{
				float num = ship.HitPoints * 0.5f;
				foreach (Ship ship2 in party.Ships)
				{
					if (num <= 0f)
					{
						break;
					}
					float num2 = ship2.MaxHitPoints - ship2.HitPoints;
					float num3 = MathF.Min(num, num2);
					ship2.HitPoints += num3;
					num -= num3;
				}
			}
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x0009AF44 File Offset: 0x00099144
		private void AfterSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this._factionsThatDoNotHavePort = new List<IFaction>();
			foreach (Clan clan in Clan.All)
			{
				if (!clan.IsBanditFaction && !this._factionsThatDoNotHavePort.Contains(clan.MapFaction))
				{
					bool flag = false;
					using (List<Settlement>.Enumerator enumerator2 = clan.MapFaction.Settlements.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.HasPort)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						this._factionsThatDoNotHavePort.Add(clan.MapFaction);
					}
				}
			}
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0009B018 File Offset: 0x00099218
		private void SettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			if (settlement.HasPort)
			{
				if (this._factionsThatDoNotHavePort.Contains(newOwner.MapFaction))
				{
					this._factionsThatDoNotHavePort.Remove(newOwner.MapFaction);
				}
				bool flag = false;
				using (List<Settlement>.Enumerator enumerator = oldOwner.MapFaction.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this._factionsThatDoNotHavePort.Add(oldOwner.MapFaction);
				}
			}
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0009B0B8 File Offset: 0x000992B8
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification = true)
		{
			if (oldKingdom != null)
			{
				bool flag = false;
				using (List<Settlement>.Enumerator enumerator = oldKingdom.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					this._factionsThatDoNotHavePort.Remove(oldKingdom);
				}
			}
			else if (newKingdom != null)
			{
				this._factionsThatDoNotHavePort.Remove(clan);
			}
			if (newKingdom != null)
			{
				bool flag2 = false;
				using (List<Settlement>.Enumerator enumerator = newKingdom.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					this._factionsThatDoNotHavePort.Remove(newKingdom);
					return;
				}
			}
			else
			{
				bool flag3 = false;
				using (List<Settlement>.Enumerator enumerator = clan.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag3 = true;
							break;
						}
					}
				}
				if (!flag3)
				{
					this._factionsThatDoNotHavePort.Add(clan);
				}
			}
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x0009B1E8 File Offset: 0x000993E8
		private void DailyTickParty(MobileParty mobileParty)
		{
			if ((mobileParty.IsBandit || this._factionsThatDoNotHavePort.Contains(mobileParty.MapFaction)) && !mobileParty.IsMainParty && mobileParty.Ships.Any<Ship>() && mobileParty.IsCurrentlyAtSea && !mobileParty.IsInRaftState && mobileParty.MapEvent == null && MBRandom.RandomFloat < 0.1f)
			{
				if (mobileParty.IsBandit)
				{
					this.RepairBanditPartyShips(mobileParty);
					return;
				}
				this.RepairPortlessFactionPartyShips(mobileParty);
			}
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x0009B260 File Offset: 0x00099460
		private void OnAfterSettlementEnter(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && !mobileParty.IsMainParty && settlement.HasPort && settlement.IsFortification)
			{
				if (mobileParty.IsCaravan)
				{
					this.RepairCaravanPartyShips(mobileParty);
					return;
				}
				Hero leaderHero = mobileParty.LeaderHero;
				if (leaderHero != null && leaderHero.IsMinorFactionHero)
				{
					this.RepairMinorFactionLordPartyShips(mobileParty);
					return;
				}
				if (mobileParty.IsLordParty)
				{
					this.RepairLordPartyShips(mobileParty, settlement);
				}
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x0009B2C4 File Offset: 0x000994C4
		private void RepairPortlessFactionPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x0009B324 File Offset: 0x00099524
		private void RepairCaravanPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints && (float)mobileParty.PartyTradeGold > Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, null))
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0009B3A4 File Offset: 0x000995A4
		private void RepairBanditPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForBanditShip(ship);
				}
			}
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0009B404 File Offset: 0x00099604
		private void RepairMinorFactionLordPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x0009B464 File Offset: 0x00099664
		private void RepairLordPartyShips(MobileParty mobileParty, Settlement settlement)
		{
			if (mobileParty.LeaderHero != null)
			{
				foreach (Ship ship in mobileParty.Ships)
				{
					if (ship.HitPoints < ship.MaxHitPoints && (float)mobileParty.PartyTradeGold > Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, mobileParty.Party))
					{
						RepairShipAction.Apply(ship, settlement);
					}
				}
			}
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x0009B4F4 File Offset: 0x000996F4
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000B14 RID: 2836
		private List<IFaction> _factionsThatDoNotHavePort;
	}
}
