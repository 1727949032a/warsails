using System;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FF RID: 255
	public class NavalDLCCombatSimulationModel : CombatSimulationModel
	{
		// Token: 0x06001201 RID: 4609 RVA: 0x000811FC File Offset: 0x0007F3FC
		public override void GetBattleAdvantage(MapEvent mapEvent, out ExplainedNumber defenderAdvantage, out ExplainedNumber attackerAdvantage)
		{
			base.BaseModel.GetBattleAdvantage(mapEvent, ref defenderAdvantage, ref attackerAdvantage);
			if (mapEvent.IsNavalMapEvent)
			{
				PartyBase leaderParty = mapEvent.GetLeaderParty(0);
				PartyBase leaderParty2 = mapEvent.GetLeaderParty(1);
				if (leaderParty.IsMobile)
				{
					SkillHelper.AddSkillBonusForParty(NavalSkillEffects.NavalAutoBattleSimulationAdvantage, leaderParty.MobileParty, ref defenderAdvantage);
				}
				if (leaderParty2.IsMobile)
				{
					SkillHelper.AddSkillBonusForParty(NavalSkillEffects.NavalAutoBattleSimulationAdvantage, leaderParty.MobileParty, ref attackerAdvantage);
					if (leaderParty.MobileParty.IsBandit)
					{
						PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PirateHunter, leaderParty2.MobileParty, true, ref attackerAdvantage, false);
					}
				}
			}
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00081281 File Offset: 0x0007F481
		public override int GetPursuitRoundCount(MapEvent mapEvent)
		{
			return base.BaseModel.GetPursuitRoundCount(mapEvent);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0008128F File Offset: 0x0007F48F
		public override float GetMaximumSiegeEquipmentProgress(Settlement settlement)
		{
			return base.BaseModel.GetMaximumSiegeEquipmentProgress(settlement);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x0008129D File Offset: 0x0007F49D
		public override int GetNumberOfEquipmentsBuilt(Settlement settlement)
		{
			return base.BaseModel.GetNumberOfEquipmentsBuilt(settlement);
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x000812AB File Offset: 0x0007F4AB
		public override float GetSettlementAdvantage(Settlement settlement)
		{
			return base.BaseModel.GetSettlementAdvantage(settlement);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000812BC File Offset: 0x0007F4BC
		public override float GetShipSiegeEngineHitChance(Ship ship, SiegeEngineType siegeEngineType, BattleSideEnum battleSide)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(0.3f, false, null);
			ShipHull.ShipType type = ship.ShipHull.Type;
			if (!siegeEngineType.IsRanged)
			{
				if (battleSide == 1)
				{
					if (type == null)
					{
						explainedNumber.Add(0.05f, null, null);
					}
					else if (type == 2)
					{
						explainedNumber.Add(-0.05f, null, null);
					}
				}
				else if (type == null)
				{
					explainedNumber.Add(-0.05f, null, null);
				}
				else if (type == 2)
				{
					explainedNumber.Add(0.05f, null, null);
				}
			}
			else if (battleSide == null)
			{
				if (type == null)
				{
					explainedNumber.Add(-0.1f, null, null);
				}
				else if (type == 2)
				{
					explainedNumber.Add(0.1f, null, null);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x0008136C File Offset: 0x0007F56C
		[return: TupleElementNames(new string[]
		{
			"defenderRounds",
			"attackerRounds"
		})]
		public override ValueTuple<int, int> GetSimulationTicksForBattleRound(MapEvent mapEvent)
		{
			if (mapEvent.IsNavalMapEvent)
			{
				MapEvent.BattleTypes eventType = mapEvent.EventType;
				Settlement mapEventSettlement = mapEvent.MapEventSettlement;
				int item = 0;
				int item2 = 0;
				int totalCrewCapacity = this.GetTotalCrewCapacity(mapEvent.DefenderSide);
				int totalCrewCapacity2 = this.GetTotalCrewCapacity(mapEvent.AttackerSide);
				int num = Math.Min(mapEvent.DefenderSide.NumRemainingSimulationTroops, totalCrewCapacity);
				int num2 = Math.Min(mapEvent.AttackerSide.NumRemainingSimulationTroops, totalCrewCapacity2);
				if (!mapEvent.IsInvulnerable)
				{
					if (eventType == 5 && ((mapEventSettlement.IsTown && num > 100) || (mapEventSettlement.IsCastle && num > 30)))
					{
						float num3 = this.GetSettlementAdvantage(mapEventSettlement) * 0.7f;
						item2 = MathF.Round(1.5f + MathF.Pow((float)num, 0.3f)) * 2;
						item = MathF.Round(0.5f + MathF.Max(1f + MathF.Pow((float)num, 0.3f) * num3, (float)((num + 1) / (num2 + 1)))) * 2;
					}
					else if (num <= 10)
					{
						item = Math.Max(MathF.Round(MathF.Min((float)num2 * 3f, (float)num * 0.3f)), 1);
						item2 = Math.Max(MathF.Round(MathF.Min((float)num * 3f, (float)num2 * 0.3f)), 1);
					}
					else
					{
						item = MathF.Round(MathF.Min((float)num2 * 2f, MathF.Pow((float)num, 0.6f)));
						item2 = MathF.Round(MathF.Min((float)num * 2f, MathF.Pow((float)num2, 0.6f)));
					}
					if (mapEvent.RetreatingSide != -1)
					{
						if (mapEvent.RetreatingSide == 1)
						{
							item2 = 0;
						}
						else
						{
							item = 0;
						}
					}
				}
				return new ValueTuple<int, int>(item, item2);
			}
			return base.BaseModel.GetSimulationTicksForBattleRound(mapEvent);
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00081524 File Offset: 0x0007F724
		public override ExplainedNumber SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop, PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent battle, float strikerSideMorale, float struckSideMorale)
		{
			ExplainedNumber result = base.BaseModel.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage, battle, strikerSideMorale, struckSideMorale);
			if (battle.IsNavalMapEvent)
			{
				float weightedShipCombatFactor = battle.GetMapEventSide(strikerParty.Side).WeightedShipCombatFactor;
				result.AddFactor(weightedShipCombatFactor, null);
			}
			return result;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00081570 File Offset: 0x0007F770
		public override ExplainedNumber SimulateHit(Ship strikerShip, Ship struckShip, PartyBase strikerParty, PartyBase struckParty, SiegeEngineType siegeEngine, float strikerAdvantage, MapEvent battle, out int troopCasualties)
		{
			troopCasualties = 0;
			ExplainedNumber result;
			if (siegeEngine.IsRanged)
			{
				result..ctor((float)siegeEngine.Damage, false, null);
				troopCasualties = 1;
			}
			else
			{
				int num = 1;
				switch (strikerShip.ShipHull.Type)
				{
				case 0:
					num = 1;
					break;
				case 1:
					num = 2;
					break;
				case 2:
					num = 3;
					break;
				default:
					Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCombatSimulationModel.cs", "SimulateHit", 212);
					break;
				}
				result..ctor((float)(siegeEngine.Damage * num), false, null);
				if (struckParty.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.SeaborneFortress, struckParty.MobileParty, true, ref result, false);
				}
			}
			if (strikerParty.IsMobile && !strikerParty.MobileParty.IsCurrentlyAtSea && strikerParty.MobileParty.HasPerk(DefaultPerks.Crossbow.Terror, false) && RandomOwnerExtensions.RandomFloatWithSeed(strikerParty, (uint)battle.UpdateCount) < DefaultPerks.Crossbow.Terror.PrimaryBonus)
			{
				troopCasualties++;
			}
			return result;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00081664 File Offset: 0x0007F864
		private int GetTotalCrewCapacity(MapEventSide side)
		{
			int num = 0;
			for (int i = 0; i < side.SimulationShipList.Count; i++)
			{
				Ship ship = side.SimulationShipList[i];
				num += ship.MainDeckCrewCapacity;
			}
			return num;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000816A0 File Offset: 0x0007F8A0
		public override float GetBluntDamageChance(CharacterObject strikerTroop, CharacterObject strikedTroop, PartyBase strikerParty, PartyBase strikedParty, MapEvent battle)
		{
			return base.BaseModel.GetBluntDamageChance(strikerTroop, strikedTroop, strikerParty, strikedParty, battle);
		}
	}
}
