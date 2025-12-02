using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.CampaignBehaviors;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F6 RID: 246
	public class NavalDLCBattleRewardModel : BattleRewardModel
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x0007F431 File Offset: 0x0007D631
		public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero)
		{
			return base.BaseModel.CalculateGoldLossAfterDefeat(partyLeaderHero);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0007F43F File Offset: 0x0007D63F
		public override ExplainedNumber CalculateInfluenceGain(PartyBase party, float influenceValueOfBattle, float contributionShare)
		{
			return base.BaseModel.CalculateInfluenceGain(party, influenceValueOfBattle, contributionShare);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0007F44F File Offset: 0x0007D64F
		public override ExplainedNumber CalculateMoraleChangeOnRoundVictory(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner)
		{
			return base.BaseModel.CalculateMoraleChangeOnRoundVictory(party, partySide, roundWinner);
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0007F45F File Offset: 0x0007D65F
		public override ExplainedNumber CalculateMoraleGainVictory(PartyBase party, float renownValueOfBattle, float contributionShare, MapEvent battle)
		{
			return base.BaseModel.CalculateMoraleGainVictory(party, renownValueOfBattle, contributionShare, battle);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0007F471 File Offset: 0x0007D671
		public override int CalculatePlunderedGoldAmountFromDefeatedParty(PartyBase defeatedParty)
		{
			return base.BaseModel.CalculatePlunderedGoldAmountFromDefeatedParty(defeatedParty);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0007F47F File Offset: 0x0007D67F
		public override ExplainedNumber CalculateRenownGain(PartyBase party, float renownValueOfBattle, float contributionShare)
		{
			return base.BaseModel.CalculateRenownGain(party, renownValueOfBattle, contributionShare);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0007F48F File Offset: 0x0007D68F
		public override float GetAITradePenalty()
		{
			return base.BaseModel.GetAITradePenalty();
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0007F49C File Offset: 0x0007D69C
		public override float GetBannerLootChanceFromDefeatedHero(Hero defeatedHero)
		{
			return base.BaseModel.GetBannerLootChanceFromDefeatedHero(defeatedHero);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0007F4AA File Offset: 0x0007D6AA
		public override ItemObject GetBannerRewardForWinningMapEvent(MapEvent mapEvent)
		{
			return base.BaseModel.GetBannerRewardForWinningMapEvent(mapEvent);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0007F4B8 File Offset: 0x0007D6B8
		public override float GetExpectedLootedItemValueFromCasualty(Hero winnerPartyLeaderHero, CharacterObject casualtyCharacter)
		{
			return base.BaseModel.GetExpectedLootedItemValueFromCasualty(winnerPartyLeaderHero, casualtyCharacter);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0007F4C7 File Offset: 0x0007D6C7
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootCasualtyChances(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			return base.BaseModel.GetLootCasualtyChances(winnerParties, defeatedParty);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0007F4D6 File Offset: 0x0007D6D6
		public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue)
		{
			return base.BaseModel.GetLootedItemFromTroop(character, targetValue);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0007F4E5 File Offset: 0x0007D6E5
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties)
		{
			return base.BaseModel.GetLootGoldChances(winnerParties);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0007F4F4 File Offset: 0x0007D6F4
		public override MBList<KeyValuePair<MapEventParty, float>> GetLootItemChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			MBList<KeyValuePair<MapEventParty, float>> lootItemChancesForWinnerParties = base.BaseModel.GetLootItemChancesForWinnerParties(winnerParties, defeatedParty);
			if (defeatedParty.IsMobile && (defeatedParty.MobileParty.IsCaravan || defeatedParty.MobileParty.IsVillager))
			{
				for (int i = 0; i < lootItemChancesForWinnerParties.Count; i++)
				{
					PartyBase party = lootItemChancesForWinnerParties[i].Key.Party;
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(lootItemChancesForWinnerParties[i].Value, false, null);
					if (PartyBaseHelper.HasFeat(party, NavalCulturalFeats.NordHostileActionBonusFeat))
					{
						explainedNumber.AddFactor(NavalCulturalFeats.NordHostileActionBonusFeat.EffectBonus, null);
					}
					if (defeatedParty.MobileParty.IsCaravan && defeatedParty.MobileParty.CaravanPartyComponent.CanHaveNavalNavigationCapability)
					{
						PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PiratesProwess, party.MobileParty, false, ref explainedNumber, false);
					}
					lootItemChancesForWinnerParties[i] = new KeyValuePair<MapEventParty, float>(lootItemChancesForWinnerParties[i].Key, explainedNumber.ResultNumber);
				}
			}
			return lootItemChancesForWinnerParties;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0007F5F8 File Offset: 0x0007D7F8
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootMemberChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties)
		{
			List<KeyValuePair<MapEventParty, float>> lootMemberChancesForWinnerParties = base.BaseModel.GetLootMemberChancesForWinnerParties(winnerParties);
			MBList<KeyValuePair<MapEventParty, float>> mblist = new MBList<KeyValuePair<MapEventParty, float>>();
			foreach (KeyValuePair<MapEventParty, float> keyValuePair in lootMemberChancesForWinnerParties)
			{
				MapEventParty key = keyValuePair.Key;
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(keyValuePair.Value, false, null);
				if (key.Party.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.RiverRaider, key.Party.MobileParty, false, ref explainedNumber, false);
				}
				mblist.Add(new KeyValuePair<MapEventParty, float>(key, explainedNumber.ResultNumber));
			}
			return mblist;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0007F6A4 File Offset: 0x0007D8A4
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement)
		{
			return base.BaseModel.GetLootPrisonerChances(winnerParties, prisonerElement);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0007F6B3 File Offset: 0x0007D8B3
		public override float CalculateShipDamageAfterDefeat(Ship ship)
		{
			return ship.MaxHitPoints * MBRandom.RandomFloatRanged(0.2f, 0.5f);
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0007F6CC File Offset: 0x0007D8CC
		public override MBReadOnlyList<KeyValuePair<Ship, MapEventParty>> DistributeDefeatedPartyShipsAmongWinners(MapEvent mapEvent, MBReadOnlyList<Ship> shipsToLoot, MBReadOnlyList<MapEventParty> winnerParties)
		{
			if (mapEvent.IsPlayerMapEvent && NavalStorylineData.IsNavalStoryLineActive())
			{
				return new MBReadOnlyList<KeyValuePair<Ship, MapEventParty>>();
			}
			Dictionary<Ship, MapEventParty> dictionary = new Dictionary<Ship, MapEventParty>();
			MBList<Ship> mblist = new MBList<Ship>();
			foreach (Ship ship in shipsToLoot)
			{
				dictionary.Add(ship, null);
				if (MBRandom.RandomFloat < 0.5f)
				{
					if (ship.CanEquipFigurehead)
					{
						ship.ChangeFigurehead(null);
					}
					mblist.Add(ship);
				}
			}
			IEnumerable<MapEventParty> enumerable = LinQuick.WhereQ<MapEventParty>(winnerParties, (MapEventParty x) => x.Party.IsMobile && x.Party.MobileParty.PartyComponent.CanHaveNavalNavigationCapability && !x.Party.MobileParty.IsPatrolParty);
			if (LinQuick.AnyQ<MapEventParty>(enumerable))
			{
				float winnerPartiesTotalScoreForLootingShips = LinQuick.SumQ<MapEventParty>(enumerable, (MapEventParty x) => this.PartyLootShipScore(x));
				List<MapEventParty> list = LinQuick.OrderByQ<MapEventParty, float>(enumerable, (MapEventParty x) => (float)x.Party.Ships.Count + (1f - this.PartyLootShipScore(x) / winnerPartiesTotalScoreForLootingShips)).ToList<MapEventParty>();
				List<MapEventParty> list2 = new List<MapEventParty>();
				if (mblist.Count < list.Count)
				{
					list2 = list.GetRange(mblist.Count, list.Count - mblist.Count).ToList<MapEventParty>();
					list.RemoveRange(mblist.Count, list.Count - mblist.Count);
				}
				list = (from x in list
				orderby this.PartyLootShipScore(x) descending
				select x).ToList<MapEventParty>();
				if (LinQuick.AnyQ<MapEventParty>(list2))
				{
					list.AddRange((from x in list2
					orderby this.PartyLootShipScore(x) descending
					select x).ToList<MapEventParty>());
				}
				bool flag = true;
				while (flag && mblist.Count > 0)
				{
					flag = false;
					foreach (MapEventParty mapEventParty in list)
					{
						MBList<Ship> mblist2 = Extensions.ToMBList<Ship>(mapEventParty.Ships);
						foreach (KeyValuePair<Ship, MapEventParty> keyValuePair in dictionary)
						{
							if (keyValuePair.Value == mapEventParty)
							{
								mblist2.Add(keyValuePair.Key);
							}
						}
						Ship shipToLootForWinnerParty = this.GetShipToLootForWinnerParty(mapEventParty, mblist2, mblist);
						if (shipToLootForWinnerParty != null)
						{
							flag = true;
							dictionary[shipToLootForWinnerParty] = mapEventParty;
							mblist.Remove(shipToLootForWinnerParty);
						}
						if (mblist.Count == 0)
						{
							break;
						}
					}
					if (mblist.Count > 0)
					{
						list = (from x in list
						orderby this.PartyLootShipScore(x) descending
						select x).ToList<MapEventParty>();
					}
				}
			}
			if (mblist.Count > 0)
			{
				if (LinQuick.AnyQ<MapEventParty>(winnerParties, (MapEventParty x) => x.Party == PartyBase.MainParty))
				{
					Extensions.Shuffle<Ship>(mblist);
					int num = LinQuick.CountQ<KeyValuePair<Ship, MapEventParty>>(dictionary, delegate(KeyValuePair<Ship, MapEventParty> x)
					{
						MapEventParty value = x.Value;
						return ((value != null) ? value.Party : null) == PartyBase.MainParty;
					});
					if (mblist.Count + num > 25)
					{
						mblist = Extensions.ToMBList<Ship>(mblist.Take(25 - num));
					}
					MapEventParty mapEventParty2 = winnerParties.Find((MapEventParty x) => x.Party == PartyBase.MainParty);
					int num2 = 0;
					foreach (MapEventParty mapEventParty3 in winnerParties)
					{
						int contributionToBattle = mapEventParty3.ContributionToBattle;
						num2 += contributionToBattle;
					}
					foreach (Ship key in mblist)
					{
						if (MBRandom.RandomInt(num2) >= mapEventParty2.ContributionToBattle)
						{
							break;
						}
						dictionary[key] = mapEventParty2;
					}
				}
			}
			return Extensions.ToMBList<KeyValuePair<Ship, MapEventParty>>(dictionary);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0007FAC0 File Offset: 0x0007DCC0
		private float PartyLootShipScore(MapEventParty party)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)party.ContributionToBattle, false, null);
			explainedNumber.Add((float)party.Party.MemberRoster.TotalManCount, null, null);
			if (party.Party.LeaderHero != null)
			{
				Hero leaderHero = party.Party.LeaderHero;
				if (leaderHero.IsKingdomLeader)
				{
					explainedNumber.Add(50000f, null, null);
				}
				else if (leaderHero.IsClanLeader)
				{
					explainedNumber.Add(20000f, null, null);
				}
				if (leaderHero.Clan != null)
				{
					float num = MBMath.Map((float)leaderHero.Clan.Tier, (float)Campaign.Current.Models.ClanTierModel.MinClanTier, (float)Campaign.Current.Models.ClanTierModel.MaxClanTier, 5000f, 10000f);
					explainedNumber.Add(num, null, null);
				}
			}
			MobileParty mobileParty = party.Party.MobileParty;
			if (((mobileParty != null) ? mobileParty.ActualClan : null) != null)
			{
				float num2 = MBMath.Map((float)party.Party.MobileParty.ActualClan.Tier, (float)Campaign.Current.Models.ClanTierModel.MinClanTier, (float)Campaign.Current.Models.ClanTierModel.MaxClanTier, 5000f, 10000f);
				explainedNumber.Add(num2, null, null);
			}
			if (party.Party.IsMobile)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.GildedPurse, party.Party.MobileParty, true, ref explainedNumber, false);
			}
			return (float)explainedNumber.RoundedResultNumber;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0007FC3C File Offset: 0x0007DE3C
		private Ship GetShipToLootForWinnerParty(MapEventParty winnerParty, MBList<Ship> partyShipsToConsider, MBList<Ship> lootableShips)
		{
			float num = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(winnerParty.Party.MobileParty, partyShipsToConsider);
			Ship result = null;
			foreach (Ship ship in lootableShips)
			{
				if (NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanPartyTakeShip(winnerParty.Party, ship))
				{
					partyShipsToConsider.Add(ship);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(winnerParty.Party.MobileParty, partyShipsToConsider);
					partyShipsToConsider.Remove(ship);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						result = ship;
					}
				}
			}
			return result;
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0007FD00 File Offset: 0x0007DF00
		public override float GetMainPartyMemberScatterChance()
		{
			return base.BaseModel.GetMainPartyMemberScatterChance();
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0007FD0D File Offset: 0x0007DF0D
		public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero)
		{
			return base.BaseModel.GetPlayerGainedRelationAmount(mapEvent, hero);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0007FD1C File Offset: 0x0007DF1C
		public override float GetShipSiegeEngineHitMoraleEffect(Ship ship, SiegeEngineType siegeEngineType)
		{
			return 0f;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0007FD24 File Offset: 0x0007DF24
		public override float GetSunkenShipMoraleEffect(PartyBase shipOwner, Ship ship)
		{
			float result = -2f;
			switch (ship.ShipHull.Type)
			{
			case 0:
				result = -1f;
				break;
			case 1:
				result = -2f;
				break;
			case 2:
				result = -3f;
				break;
			default:
				Debug.FailedAssert("Ship type not handled", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCBattleRewardModel.cs", "GetSunkenShipMoraleEffect", 396);
				break;
			}
			return result;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0007FD8C File Offset: 0x0007DF8C
		public override MBReadOnlyList<MapEventParty> GetWinnerPartiesThatCanPlunderGoldFromShips(MBReadOnlyList<MapEventParty> winnerParties)
		{
			MBList<MapEventParty> mblist = new MBList<MapEventParty>();
			foreach (MapEventParty mapEventParty in winnerParties)
			{
				if (mapEventParty.Party != PartyBase.MainParty && mapEventParty.ContributionToBattle > 0 && mapEventParty.Party.IsMobile && !mapEventParty.Party.MobileParty.IsBandit && !mapEventParty.Party.MobileParty.IsCaravan)
				{
					mblist.Add(mapEventParty);
				}
			}
			return mblist;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0007FE28 File Offset: 0x0007E028
		public override Figurehead GetFigureheadLoot(MBReadOnlyList<MapEventParty> defeatedParties, PartyBase defeatedSideLeaderParty)
		{
			Figurehead result = null;
			if (this.CanUnlockFigurehead())
			{
				IEnumerable<Hero> heroes = LinQuick.SelectQ<MapEventParty, Hero>(LinQuick.WhereQ<MapEventParty>(defeatedParties, (MapEventParty x) => x.Party.LeaderHero != null), (MapEventParty x) => x.Party.LeaderHero);
				float figureheadDropChanceForHeroes = this.GetFigureheadDropChanceForHeroes(heroes);
				if (MBRandom.RandomFloat <= figureheadDropChanceForHeroes)
				{
					List<Figurehead> unlockedFigureheadsByMainHero = Campaign.Current.UnlockedFigureheadsByMainHero;
					List<ValueTuple<Figurehead, float>> list = new List<ValueTuple<Figurehead, float>>();
					foreach (MapEventParty mapEventParty in defeatedParties)
					{
						foreach (Ship ship in mapEventParty.Ships)
						{
							if (ship.Figurehead != null && !unlockedFigureheadsByMainHero.Contains(ship.Figurehead))
							{
								if (mapEventParty.Party == defeatedSideLeaderParty)
								{
									MobileParty mobileParty = defeatedSideLeaderParty.MobileParty;
									MobileParty mobileParty2;
									if (mobileParty == null)
									{
										mobileParty2 = null;
									}
									else
									{
										Army army = mobileParty.Army;
										mobileParty2 = ((army != null) ? army.LeaderParty : null);
									}
									if (mobileParty2 == defeatedSideLeaderParty.MobileParty)
									{
										list.Add(new ValueTuple<Figurehead, float>(ship.Figurehead, 0.2f));
										continue;
									}
								}
								list.Add(new ValueTuple<Figurehead, float>(ship.Figurehead, 0.1f));
							}
						}
					}
					return MBRandom.ChooseWeighted<Figurehead>(list);
				}
			}
			return result;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0007FFBC File Offset: 0x0007E1BC
		private bool CanUnlockFigurehead()
		{
			return Campaign.Current.GetCampaignBehavior<NavalDLCFigureheadCampaignBehavior>().LastFigureheadLootTime.ElapsedDaysUntilNow >= 8f;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0007FFEC File Offset: 0x0007E1EC
		private float GetFigureheadDropChanceForHeroes(IEnumerable<Hero> heroes)
		{
			float num = 0f;
			foreach (Hero hero in heroes)
			{
				IFaction mapFaction = hero.MapFaction;
				if (mapFaction != null && mapFaction.IsKingdomFaction && hero.MapFaction.Leader == hero)
				{
					num = 0.5f;
					break;
				}
				Clan clan = hero.Clan;
				if (((clan != null) ? clan.Leader : null) == hero && num < 0.25f)
				{
					num = 0.25f;
				}
				else if (hero.Clan != null && num < 0.1f)
				{
					num = 0.1f;
				}
			}
			return num;
		}
	}
}
