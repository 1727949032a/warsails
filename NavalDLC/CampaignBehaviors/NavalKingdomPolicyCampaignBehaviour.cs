using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000150 RID: 336
	public class NavalKingdomPolicyCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060015B2 RID: 5554 RVA: 0x00093868 File Offset: 0x00091A68
		public override void RegisterEvents()
		{
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, RaidEventComponent>(this.OnRaidCompleted));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.OnBarterAcceptedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, List<Barterable>>(this.OnBarterAccepted));
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00093918 File Offset: 0x00091B18
		private void OnBarterAccepted(Hero offererHero, Hero otherHero, List<Barterable> barters)
		{
			Clan clan = offererHero.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			if (kingdom != null && kingdom.RulingClan != clan && kingdom.HasPolicy(NavalPolicies.RoyalRansomClaim))
			{
				IEnumerable<SetPrisonerFreeBarterable> enumerable = (from x in barters
				where x is SetPrisonerFreeBarterable
				select x).Cast<SetPrisonerFreeBarterable>();
				float num = 0f;
				foreach (SetPrisonerFreeBarterable setPrisonerFreeBarterable in enumerable)
				{
					num = (float)setPrisonerFreeBarterable.GetUnitValueForFaction(otherHero.MapFaction);
				}
				int num2 = MathF.Round(num * 0.15f);
				GiveGoldAction.ApplyBetweenCharacters(offererHero, kingdom.Leader, num2, false);
			}
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x000939E8 File Offset: 0x00091BE8
		private void OnDailyTick()
		{
			foreach (Kingdom kingdom in Kingdom.All)
			{
				if (kingdom.HasPolicy(NavalPolicies.KingsPardonForPirates))
				{
					Settlement randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<Settlement>(kingdom.Settlements, (Settlement x) => x.HasPort);
					MobileParty availableNearbyPirateParty = this.GetAvailableNearbyPirateParty(randomElementWithPredicate);
					if (availableNearbyPirateParty != null)
					{
						availableNearbyPirateParty.SetMoveGoToPoint(randomElementWithPredicate.PortPosition, 2);
						availableNearbyPirateParty.Ai.SetDoNotMakeNewDecisions(true);
						this._settlementToSurrenderByParty.Add(availableNearbyPirateParty, randomElementWithPredicate);
						break;
					}
				}
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00093AA0 File Offset: 0x00091CA0
		private void OnHourlyTickParty(MobileParty party)
		{
			Settlement settlement;
			float num;
			if (this._settlementToSurrenderByParty.TryGetValue(party, out settlement) && Campaign.Current.Models.MapDistanceModel.GetDistance(party, settlement, true, 2, ref num) <= 5f)
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				foreach (TroopRosterElement troopRosterElement in garrisonParty.MemberRoster.GetTroopRoster())
				{
					garrisonParty.MemberRoster.Add(troopRosterElement);
				}
				settlement.Town.Security -= 5f;
				for (int i = party.Ships.Count - 1; i >= 0; i--)
				{
					ChangeShipOwnerAction.ApplyByTransferring(settlement.Party, party.Ships[i]);
				}
				DestroyPartyAction.Apply(null, party);
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00093B94 File Offset: 0x00091D94
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			this._settlementToSurrenderByParty.Remove(mobileParty);
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00093BA4 File Offset: 0x00091DA4
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			KeyValuePair<MobileParty, Settlement> keyValuePair = this._settlementToSurrenderByParty.FirstOrDefault((KeyValuePair<MobileParty, Settlement> x) => x.Value == settlement);
			Clan clan = newOwner.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			if (keyValuePair.Key != null && (kingdom == null || !kingdom.HasPolicy(NavalPolicies.KingsPardonForPirates)))
			{
				DestroyPartyAction.Apply(null, keyValuePair.Key);
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00093C10 File Offset: 0x00091E10
		private void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent raidEvent)
		{
			if (winnerSide == 1)
			{
				Hero owner = raidEvent.AttackerSide.LeaderParty.Owner;
				Clan clan = (owner != null) ? owner.Clan : null;
				Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
				if (kingdom != null && kingdom.HasPolicy(NavalPolicies.RaidersSpoils))
				{
					foreach (MapEventParty mapEventParty in raidEvent.AttackerSide.Parties)
					{
						GainKingdomInfluenceAction.ApplyForDefault(mapEventParty.Party.LeaderHero, 5f);
					}
				}
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00093CB4 File Offset: 0x00091EB4
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail details)
		{
			if (details == null && oldOwner.IsSettlement)
			{
				Clan ownerClan = oldOwner.Settlement.OwnerClan;
				Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
				if (kingdom != null && kingdom.RulingClan != ownerClan && kingdom.HasPolicy(NavalPolicies.KingsTitheOnKeels))
				{
					int num = MathF.Round(Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, oldOwner, ship.Owner) * 0.15f);
					GiveGoldAction.ApplyForPartyToCharacter(oldOwner, kingdom.Leader, num, false);
				}
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00093D34 File Offset: 0x00091F34
		private MobileParty GetAvailableNearbyPirateParty(Settlement settlement)
		{
			LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(settlement.PortPosition.ToVec2(), 50f);
			for (MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty != null; mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData))
			{
				if (mobileParty.IsBandit && mobileParty.MapEvent == null && mobileParty.HasNavalNavigationCapability && !this._settlementToSurrenderByParty.ContainsKey(mobileParty))
				{
					return mobileParty;
				}
			}
			return null;
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00093D98 File Offset: 0x00091F98
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, Settlement>>("_settlementsToSurrenderByParties", ref this._settlementToSurrenderByParty);
		}

		// Token: 0x04000AF9 RID: 2809
		private const float KingsPardonForPiratesSearchRadius = 50f;

		// Token: 0x04000AFA RID: 2810
		private const float KingsPardonForPiratesArriveDistance = 5f;

		// Token: 0x04000AFB RID: 2811
		private Dictionary<MobileParty, Settlement> _settlementToSurrenderByParty = new Dictionary<MobileParty, Settlement>();
	}
}
