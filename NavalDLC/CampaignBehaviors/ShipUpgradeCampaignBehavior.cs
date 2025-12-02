using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200015F RID: 351
	public class ShipUpgradeCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001699 RID: 5785 RVA: 0x0009C494 File Offset: 0x0009A694
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickPartyEvent));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0009C4E8 File Offset: 0x0009A6E8
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && settlement.HasPort && settlement.IsTown && this.CanPartyUpgradeShips(mobileParty) && settlement.Town.GetShipyard().CurrentLevel > 0)
			{
				List<ShipUpgradePiece> availableShipUpgradePieces = settlement.Town.GetAvailableShipUpgradePieces();
				foreach (Ship ship in mobileParty.Ships)
				{
					if (MBRandom.RandomFloat < 0.4f)
					{
						KeyValuePair<string, ShipSlot> randomSlot = Extensions.GetRandomElementInefficiently<KeyValuePair<string, ShipSlot>>(ship.ShipHull.AvailableSlots);
						ShipUpgradePiece randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<ShipUpgradePiece>(availableShipUpgradePieces, (ShipUpgradePiece x) => x.DoesPieceMatchSlot(randomSlot.Value));
						if (randomElementWithPredicate != null)
						{
							int shipUpgradeCost = Campaign.Current.Models.ShipCostModel.GetShipUpgradeCost(ship, randomElementWithPredicate, ship.Owner);
							if ((float)mobileParty.PartyTradeGold * 0.2f > (float)shipUpgradeCost)
							{
								this.UpgradeShip(ship, randomSlot.Key, randomElementWithPredicate);
								GiveGoldAction.ApplyForPartyToSettlement(mobileParty.Party, settlement, shipUpgradeCost, false);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0009C628 File Offset: 0x0009A828
		private float GetChanceToUpgradeShipForLord(Hero hero)
		{
			float num = (float)(hero.Clan.Tier + 1 - Campaign.Current.Models.ClanTierModel.MinClanTier) / (float)(1 + Campaign.Current.Models.ClanTierModel.MaxClanTier - Campaign.Current.Models.ClanTierModel.MinClanTier);
			float num2 = hero.IsKingdomLeader ? 0.6f : (hero.IsClanLeader ? 0.4f : 0.2f);
			return num * num2;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0009C6AC File Offset: 0x0009A8AC
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			if (index % 2 == 0)
			{
				foreach (MobileParty party in MobileParty.All)
				{
					this.DailyTickPartyEvent(party);
				}
			}
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0009C704 File Offset: 0x0009A904
		private void DailyTickPartyEvent(MobileParty party)
		{
			if (party.LeaderHero != null && !party.IsCurrentlyAtSea && this.CanPartyUpgradeShips(party))
			{
				float chanceToUpgradeShipForLord = this.GetChanceToUpgradeShipForLord(party.LeaderHero);
				foreach (Ship ship in party.Ships)
				{
					if (MBRandom.RandomFloat < chanceToUpgradeShipForLord)
					{
						KeyValuePair<string, ShipSlot> randomElementInefficiently = Extensions.GetRandomElementInefficiently<KeyValuePair<string, ShipSlot>>(ship.ShipHull.AvailableSlots);
						ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(randomElementInefficiently.Key);
						int upgradePieceLevelToLook = (pieceAtSlot == null) ? 1 : (pieceAtSlot.RequiredPortLevel + 1);
						ShipUpgradePiece randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<ShipUpgradePiece>(randomElementInefficiently.Value.MatchingPieces, (ShipUpgradePiece x) => !x.NotMerchandise && x.RequiredPortLevel == upgradePieceLevelToLook);
						if (randomElementWithPredicate != null)
						{
							this.UpgradeShip(ship, randomElementInefficiently.Key, randomElementWithPredicate);
						}
					}
				}
			}
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0009C800 File Offset: 0x0009AA00
		private void UpgradeShip(Ship ship, string slotId, ShipUpgradePiece upgradePiece)
		{
			ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(slotId);
			ShipSlot shipSlot = ship.ShipHull.AvailableSlots[slotId];
			if (pieceAtSlot == null || pieceAtSlot.RequiredPortLevel != 3)
			{
				ship.SetPieceAtSlot(slotId, upgradePiece);
			}
			PartyBase owner = ship.Owner;
			if (owner == null)
			{
				return;
			}
			MobileParty mobileParty = owner.MobileParty;
			if (mobileParty == null)
			{
				return;
			}
			mobileParty.SetNavalVisualAsDirty();
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0009C858 File Offset: 0x0009AA58
		private bool CanPartyUpgradeShips(MobileParty party)
		{
			return party.ActualClan != Clan.PlayerClan && party.Ships.Count > 0 && !party.IsCurrentlyUsedByAQuest && party.IsActive && party.MapEvent == null && party.SiegeEvent == null && !party.IsInRaftState && !party.IsDisbanding;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0009C8B3 File Offset: 0x0009AAB3
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000B19 RID: 2841
		private const float CaravanShipUpgradeChance = 0.4f;
	}
}
