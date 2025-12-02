using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200015E RID: 350
	public class ShipTradeCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001681 RID: 5761 RVA: 0x0009B500 File Offset: 0x00099700
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.OnShipRepairedEvent.AddNonSerializedListener(this, new Action<Ship, Settlement>(this.OnShipRepaired));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x0009B598 File Offset: 0x00099798
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			foreach (Clan clan in Clan.All)
			{
				this.DailyTickClan(clan);
			}
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x0009B5EC File Offset: 0x000997EC
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0009B5F0 File Offset: 0x000997F0
		private void DailyTickClan(Clan clan)
		{
			if (!clan.IsBanditFaction && !clan.IsEliminated && clan != Clan.PlayerClan)
			{
				this.ConsiderPurchasingShip(clan);
				this.ConsiderSwappingClanLeaderShips(clan);
				this.ConsiderSwappingShipsBetweenClanParties(clan);
				if (this.GetTotalNumberOfWarShipsInClan(clan) > NavalDLCManager.Instance.GameModels.ClanShipOwnershipModel.GetIdealShipNumberForClan(clan))
				{
					this.ConsiderSellingShips(clan);
				}
			}
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0009B650 File Offset: 0x00099850
		private void ConsiderPurchasingShip(Clan clan)
		{
			if (MBRandom.RandomFloat < this.GetClanShipPurchaseChance(clan))
			{
				MobileParty partyToGiveShipTo = this.GetPartyToGiveShipTo(clan);
				if (partyToGiveShipTo != null)
				{
					Town townToBuyShipFrom = this.GetTownToBuyShipFrom(clan);
					if (townToBuyShipFrom != null)
					{
						this.TryPurchasingShipFromTown(partyToGiveShipTo, townToBuyShipFrom);
					}
				}
			}
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x0009B689 File Offset: 0x00099889
		private float GetClanShipPurchaseChance(Clan clan)
		{
			return 0.5f;
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x0009B690 File Offset: 0x00099890
		private void TryPurchasingShipFromTown(MobileParty mobileParty, Town town)
		{
			Ship ship = null;
			MBList<Ship> mblist = Extensions.ToMBList<Ship>(mobileParty.Ships);
			float num = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
			foreach (Ship ship2 in town.AvailableShips)
			{
				if (NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship2) && Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship2, town.Settlement.Party, mobileParty.Party) < (float)mobileParty.ActualClan.Gold * 0.2f)
				{
					mblist.Add(ship2);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
					mblist.Remove(ship2);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						ship = ship2;
					}
				}
			}
			Ship ship3 = null;
			foreach (Ship ship4 in town.AvailableShips)
			{
				if (NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship4))
				{
					for (int i = 0; i < mblist.Count; i++)
					{
						if (Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship4, town.Settlement.Party, mobileParty.Party) < (float)mobileParty.ActualClan.Gold * 0.2f)
						{
							Ship ship5 = mblist[i];
							mblist[i] = ship4;
							float scoreForPartyShipComposition2 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
							if (scoreForPartyShipComposition2 > num)
							{
								num = scoreForPartyShipComposition2;
								ship = ship4;
								ship3 = ship5;
							}
							mblist[i] = ship5;
						}
					}
				}
			}
			if (ship != null)
			{
				if (ship3 != null)
				{
					ChangeShipOwnerAction.ApplyByTrade(town.Settlement.Party, ship3);
				}
				ChangeShipOwnerAction.ApplyByTrade(mobileParty.Party, ship);
			}
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x0009B8BC File Offset: 0x00099ABC
		private MobileParty GetPartyToGiveShipTo(Clan clan)
		{
			MobileParty result = null;
			float num = float.MaxValue;
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
			{
				if (this.CanPartyTradeShip(warPartyComponent.MobileParty))
				{
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, warPartyComponent.MobileParty.Ships);
					if (scoreForPartyShipComposition < num)
					{
						num = scoreForPartyShipComposition;
						result = warPartyComponent.MobileParty;
					}
				}
			}
			return result;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0009B958 File Offset: 0x00099B58
		private Town GetTownToBuyShipFrom(Clan clan)
		{
			Town town = null;
			if (clan.MapFaction.Fiefs.Count > 0)
			{
				town = Extensions.GetRandomElementWithPredicate<Town>(clan.MapFaction.Fiefs, (Town x) => this.CanClanBuyShipFromTown(clan, x));
			}
			if (town == null && MBRandom.RandomFloat < 0.2f)
			{
				town = Extensions.GetRandomElementWithPredicate<Town>(Town.AllTowns, (Town x) => this.CanClanBuyShipFromTown(clan, x) && !x.MapFaction.IsAtWarWith(clan));
			}
			return town;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x0009B9DC File Offset: 0x00099BDC
		private bool CanClanBuyShipFromTown(Clan clan, Town town)
		{
			return !town.IsUnderSiege && town.AvailableShips.Count > 0;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x0009B9F8 File Offset: 0x00099BF8
		private void ConsiderSwappingClanLeaderShips(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.75f && clan.WarPartyComponents.Count > 2 && this.CanPartyTradeShip(clan.Leader.PartyBelongedTo))
			{
				MobileParty mobileParty = Extensions.GetRandomElementWithPredicate<WarPartyComponent>(clan.WarPartyComponents, (WarPartyComponent x) => x.MobileParty != clan.Leader.PartyBelongedTo).MobileParty;
				if (mobileParty != null && this.CanPartyTradeShip(mobileParty))
				{
					MBList<Ship> mblist = Extensions.ToMBList<Ship>(clan.Leader.PartyBelongedTo.Ships);
					float num = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(clan.Leader.PartyBelongedTo, mblist);
					Tuple<Ship, Ship> tuple = new Tuple<Ship, Ship>(null, null);
					for (int i = mblist.Count - 1; i >= 0; i--)
					{
						Ship ship = mblist[i];
						if (ship.IsTradeable && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship))
						{
							MBList<Ship> mblist2 = Extensions.ToMBList<Ship>(mobileParty.Ships);
							if (mblist2.Any<Ship>())
							{
								mblist.RemoveAt(i);
								for (int j = 0; j < mblist2.Count; j++)
								{
									Ship ship2 = mblist2[j];
									if (ship2.IsTradeable && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(clan.Leader.PartyBelongedTo.Party, ship2))
									{
										mblist.Add(ship2);
										float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(clan.Leader.PartyBelongedTo, mblist);
										if (scoreForPartyShipComposition > num)
										{
											num = scoreForPartyShipComposition;
											tuple = new Tuple<Ship, Ship>(ship, ship2);
										}
										mblist.Remove(ship2);
									}
								}
								mblist.Add(ship);
							}
						}
					}
					if (tuple.Item1 != null)
					{
						ChangeShipOwnerAction.ApplyByTransferring(tuple.Item2.Owner, tuple.Item1);
						ChangeShipOwnerAction.ApplyByTransferring(clan.Leader.PartyBelongedTo.Party, tuple.Item2);
					}
				}
			}
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x0009BC38 File Offset: 0x00099E38
		private void ConsiderSwappingShipsBetweenClanParties(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.75f && clan.WarPartyComponents.Count > 2)
			{
				ShipTradeCampaignBehavior.<>c__DisplayClass15_0 CS$<>8__locals1 = new ShipTradeCampaignBehavior.<>c__DisplayClass15_0();
				CS$<>8__locals1.<>4__this = this;
				ShipTradeCampaignBehavior.<>c__DisplayClass15_0 CS$<>8__locals2 = CS$<>8__locals1;
				WarPartyComponent randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<WarPartyComponent>(clan.WarPartyComponents, (WarPartyComponent x) => this.CanPartyTradeShip(x.MobileParty));
				CS$<>8__locals2.party1 = ((randomElementWithPredicate != null) ? randomElementWithPredicate.MobileParty : null);
				WarPartyComponent randomElementWithPredicate2 = Extensions.GetRandomElementWithPredicate<WarPartyComponent>(clan.WarPartyComponents, (WarPartyComponent x) => x.MobileParty != CS$<>8__locals1.party1 && CS$<>8__locals1.<>4__this.CanPartyTradeShip(x.MobileParty));
				MobileParty mobileParty = (randomElementWithPredicate2 != null) ? randomElementWithPredicate2.MobileParty : null;
				if (CS$<>8__locals1.party1 != null && mobileParty != null && !CS$<>8__locals1.party1.IsDisbanding && !mobileParty.IsDisbanding)
				{
					MBList<Ship> mblist = Extensions.ToMBList<Ship>(CS$<>8__locals1.party1.Ships);
					MBList<Ship> mblist2 = Extensions.ToMBList<Ship>(mobileParty.Ships);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
					float scoreForPartyShipComposition2 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
					float num = scoreForPartyShipComposition + scoreForPartyShipComposition2;
					Tuple<Ship, Ship> tuple = new Tuple<Ship, Ship>(null, null);
					for (int i = mblist.Count - 1; i >= 0; i--)
					{
						Ship ship = mblist[i];
						if (ship.IsTradeable && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship))
						{
							mblist.RemoveAt(i);
							float scoreForPartyShipComposition3 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
							mblist2.Add(ship);
							float scoreForPartyShipComposition4 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
							mblist2.Remove(ship);
							if (scoreForPartyShipComposition3 + scoreForPartyShipComposition4 > num && CS$<>8__locals1.party1.Ships.Count > 1 && (clan.Leader.PartyBelongedTo != CS$<>8__locals1.party1 || scoreForPartyShipComposition3 > scoreForPartyShipComposition) && (clan.Leader.PartyBelongedTo != mobileParty || scoreForPartyShipComposition4 > scoreForPartyShipComposition2))
							{
								num = scoreForPartyShipComposition3 + scoreForPartyShipComposition4;
								tuple = new Tuple<Ship, Ship>(ship, null);
							}
							for (int j = mblist2.Count - 1; j >= 0; j--)
							{
								Ship ship2 = mblist2[j];
								if (ship2.IsTradeable && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(CS$<>8__locals1.party1.Party, ship2))
								{
									mblist.Add(ship2);
									mblist2.Add(ship);
									mblist2.RemoveAt(j);
									scoreForPartyShipComposition3 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
									scoreForPartyShipComposition4 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
									if (scoreForPartyShipComposition3 + scoreForPartyShipComposition4 > num && (clan.Leader.PartyBelongedTo != CS$<>8__locals1.party1 || scoreForPartyShipComposition3 > scoreForPartyShipComposition) && (clan.Leader.PartyBelongedTo != mobileParty || scoreForPartyShipComposition4 > scoreForPartyShipComposition2))
									{
										num = scoreForPartyShipComposition3 + scoreForPartyShipComposition4;
										tuple = new Tuple<Ship, Ship>(ship, ship2);
									}
									mblist2.Remove(ship);
									mblist2.Add(ship2);
								}
							}
							mblist.Add(ship);
						}
					}
					if (tuple.Item1 != null)
					{
						if (tuple.Item2 != null)
						{
							ChangeShipOwnerAction.ApplyByTransferring(CS$<>8__locals1.party1.Party, tuple.Item2);
						}
						ChangeShipOwnerAction.ApplyByTransferring(mobileParty.Party, tuple.Item1);
					}
				}
			}
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x0009BF8C File Offset: 0x0009A18C
		private void ConsiderSellingShips(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.1f && clan.WarPartyComponents.Any<WarPartyComponent>())
			{
				MobileParty mobileParty = Extensions.GetRandomElement<WarPartyComponent>(clan.WarPartyComponents).MobileParty;
				Ship ship;
				if (!mobileParty.IsDisbanding && this.CanPartyTradeShip(mobileParty) && this.TryGetShipToSell(mobileParty, out ship))
				{
					Town townToSellShip = this.GetTownToSellShip(clan);
					if (townToSellShip != null)
					{
						ChangeShipOwnerAction.ApplyByTrade(townToSellShip.Settlement.Party, ship);
					}
				}
			}
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x0009BFFC File Offset: 0x0009A1FC
		private bool TryGetShipToSell(MobileParty mobileParty, out Ship shipToSell)
		{
			shipToSell = null;
			MBList<Ship> mblist = Extensions.ToMBList<Ship>(mobileParty.Ships);
			float num = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
			for (int i = mblist.Count - 1; i >= 0; i--)
			{
				Ship ship = mblist[i];
				if (ship.IsTradeable)
				{
					mblist.RemoveAt(i);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						shipToSell = ship;
					}
					mblist.Add(ship);
				}
			}
			return shipToSell != null;
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x0009C088 File Offset: 0x0009A288
		private Town GetTownToSellShip(Clan clan)
		{
			return Extensions.GetRandomElementWithPredicate<Town>(clan.MapFaction.Fiefs, (Town x) => x.IsTown && x.GetShipyard() != null && x.GetShipyard().CurrentLevel > 0);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x0009C0BC File Offset: 0x0009A2BC
		private int GetTotalNumberOfWarShipsInClan(Clan clan)
		{
			int num = 0;
			for (int i = 0; i < clan.WarPartyComponents.Count; i++)
			{
				num += clan.WarPartyComponents[i].MobileParty.Ships.Count;
			}
			return num;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x0009C100 File Offset: 0x0009A300
		private bool CanPartyTradeShip(MobileParty party)
		{
			return party != null && party.MapEvent == null && party.SiegeEvent == null && !party.IsCurrentlyAtSea && party.LeaderHero != null && party.IsActive;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x0009C130 File Offset: 0x0009A330
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail details)
		{
			if (details == null)
			{
				Hero hero = null;
				if (oldOwner.IsSettlement)
				{
					hero = oldOwner.Settlement.Town.Governor;
				}
				else if (ship.Owner.IsSettlement)
				{
					hero = ship.Owner.Settlement.Town.Governor;
				}
				if (hero != null && (hero != Hero.MainHero || ship.Owner.LeaderHero != Hero.MainHero))
				{
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(0f, false, null);
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.MerchantPrince, hero.CurrentSettlement.Town, ref explainedNumber);
					GiveGoldAction.ApplyBetweenCharacters(null, hero, explainedNumber.RoundedResultNumber, false);
				}
			}
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x0009C1D4 File Offset: 0x0009A3D4
		private void OnShipRepaired(Ship ship, Settlement repairPort)
		{
			if (repairPort != null && repairPort.IsTown)
			{
				Hero governor = repairPort.Town.Governor;
				if (governor != null && (governor != Hero.MainHero || ship.Owner.LeaderHero != Hero.MainHero))
				{
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(0f, false, null);
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.MasterShipwright, repairPort.Town, ref explainedNumber);
					GiveGoldAction.ApplyBetweenCharacters(null, governor, explainedNumber.RoundedResultNumber, false);
				}
			}
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x0009C244 File Offset: 0x0009A444
		public void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && mobileParty.HasNavalNavigationCapability && settlement.IsTown && settlement.Town.Governor != null)
			{
				if (settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.Salvage))
				{
					settlement.Town.TradeTaxAccumulated += MathF.Round(NavalPerks.Boatswain.Salvage.SecondaryBonus);
				}
				if (settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.ShipwrightsHand))
				{
					MobileParty garrisonParty = settlement.Town.GarrisonParty;
					if (garrisonParty != null)
					{
						CharacterObject basicTroop = settlement.MapFaction.BasicTroop;
						int characterWage = Campaign.Current.Models.PartyWageModel.GetCharacterWage(basicTroop);
						int num = Math.Min(garrisonParty.GetAvailableWageBudget() / characterWage, MathF.Round(NavalPerks.Boatswain.ShipwrightsHand.SecondaryBonus));
						if (num > 0)
						{
							garrisonParty.MemberRoster.AddToCounts(basicTroop, num, false, 0, 0, true, -1);
						}
					}
				}
			}
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x0009C33C File Offset: 0x0009A53C
		private void Tick(float dt)
		{
			if (ShipTradeCampaignBehavior.DebugNavalLordParties)
			{
				foreach (MobileParty mobileParty in MobileParty.AllLordParties)
				{
					if ((mobileParty.Army == null || mobileParty.Army.LeaderParty == mobileParty) && mobileParty.CurrentSettlement == null && mobileParty != MobileParty.MainParty && mobileParty.Ships.Count > 0)
					{
						(mobileParty.Position.AsVec3() + Vec3.Up * 3.75f).x -= 1f;
						string empty = string.Empty;
						if (mobileParty.Army != null)
						{
							string.Format("Army Ship Count: {0}", mobileParty.Ships.Count + mobileParty.AttachedParties.Sum((MobileParty x) => x.Ships.Count));
						}
						else
						{
							string.Format("Ship Count: {0}", mobileParty.Ships.Count);
						}
					}
				}
			}
		}

		// Token: 0x04000B15 RID: 2837
		private const float ShipSellingChance = 0.1f;

		// Token: 0x04000B16 RID: 2838
		private const float ShipTransferringChance = 0.75f;

		// Token: 0x04000B17 RID: 2839
		private const float ClanGoldRatioToBuyShip = 0.2f;

		// Token: 0x04000B18 RID: 2840
		public static bool DebugNavalLordParties;
	}
}
