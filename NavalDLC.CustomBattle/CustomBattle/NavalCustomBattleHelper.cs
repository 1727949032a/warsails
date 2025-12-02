using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000012 RID: 18
	public static class NavalCustomBattleHelper
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00004340 File Offset: 0x00002540
		public static void StartGame(NavalCustomBattleData data)
		{
			Game.Current.PlayerTroop = data.PlayerCharacter;
			CustomNavalMissions.OpenNavalBattleForCustomMission(data.SceneId, data.PlayerCharacter, data.PlayerParty, Extensions.ToMBList<IShipOrigin>(data.PlayerShips), data.EnemyParty, Extensions.ToMBList<IShipOrigin>(data.EnemyShips), true, data.SeasonId, data.TimeOfDay, data.WindStrength, data.WindDirection, data.Terrain);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000043B0 File Offset: 0x000025B0
		public static NavalCustomBattleData PrepareBattleData(BasicCharacterObject playerCharacter, CustomBattleCombatant playerParty, List<IShipOrigin> playerShips, CustomBattleCombatant enemyParty, List<IShipOrigin> enemyShips, string scene, string season, float timeOfDay, float windStrength, NavalCustomBattleWindConfig.Direction windDirection, TerrainType terrain)
		{
			return new NavalCustomBattleData
			{
				SceneId = scene,
				PlayerCharacter = playerCharacter,
				PlayerParty = playerParty,
				PlayerShips = playerShips,
				EnemyParty = enemyParty,
				EnemyShips = enemyShips,
				SeasonId = season,
				TimeOfDay = timeOfDay,
				WindStrength = windStrength,
				WindDirection = windDirection,
				Terrain = terrain
			};
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004428 File Offset: 0x00002628
		public static CustomBattleCombatant[] GetCustomBattleParties(BasicCharacterObject playerCharacter, BasicCharacterObject enemyCharacter, List<BasicCharacterObject> remainingHeroes, BasicCultureObject playerFaction, int[] playerNumbers, List<BasicCharacterObject>[] playerTroopSelections, int playerShipCount, BasicCultureObject enemyFaction, int[] enemyNumbers, List<BasicCharacterObject>[] enemyTroopSelections, int enemyShipCount, bool isPlayerAttacker)
		{
			string text;
			if (playerFaction == null)
			{
				text = null;
			}
			else
			{
				Banner banner = playerFaction.Banner;
				text = ((banner != null) ? banner.BannerCode : null);
			}
			Banner banner2;
			if (Banner.IsValidBannerCode(text ?? string.Empty))
			{
				banner2 = new Banner(playerFaction.Banner, playerFaction.Color, playerFaction.Color2);
			}
			else
			{
				string str = "Banner code for player faction is not valid: ";
				string str2;
				if (playerFaction == null)
				{
					str2 = null;
				}
				else
				{
					Banner banner3 = playerFaction.Banner;
					str2 = ((banner3 != null) ? banner3.BannerCode : null);
				}
				Debug.FailedAssert(str + str2, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleHelper.cs", "GetCustomBattleParties", 91);
				banner2 = Banner.CreateOneColoredEmptyBanner(92);
			}
			string text2;
			if (enemyFaction == null)
			{
				text2 = null;
			}
			else
			{
				Banner banner4 = enemyFaction.Banner;
				text2 = ((banner4 != null) ? banner4.BannerCode : null);
			}
			Banner banner5;
			if (Banner.IsValidBannerCode(text2 ?? string.Empty))
			{
				banner5 = new Banner(enemyFaction.Banner, enemyFaction.Color, enemyFaction.Color2);
			}
			else
			{
				string str3 = "Banner code for enemy faction is not valid: ";
				string str4;
				if (playerFaction == null)
				{
					str4 = null;
				}
				else
				{
					Banner banner6 = playerFaction.Banner;
					str4 = ((banner6 != null) ? banner6.BannerCode : null);
				}
				Debug.FailedAssert(str3 + str4, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleHelper.cs", "GetCustomBattleParties", 101);
				banner5 = Banner.CreateOneColoredEmptyBanner(92);
			}
			if (playerFaction.StringId == enemyFaction.StringId)
			{
				uint primaryColor = banner5.GetPrimaryColor();
				banner5.ChangePrimaryColor(banner5.GetFirstIconColor());
				banner5.ChangeIconColors(primaryColor);
			}
			CustomBattleCombatant[] array = new CustomBattleCombatant[]
			{
				new CustomBattleCombatant(new TextObject("{=sSJSTe5p}Player Party", null), playerFaction, banner2),
				new CustomBattleCombatant(new TextObject("{=0xC75dN6}Enemy Party", null), enemyFaction, banner5)
			};
			int num = playerShipCount - 1;
			int num2 = enemyShipCount - 1;
			array[0].Side = (isPlayerAttacker ? 1 : 0);
			array[0].AddCharacter(playerCharacter, 1);
			array[0].SetGeneral(playerCharacter);
			for (int i = 0; i < num; i++)
			{
				int index = MBRandom.RandomInt(0, remainingHeroes.Count);
				array[0].AddCharacter(remainingHeroes[index], 1);
				remainingHeroes.RemoveAt(index);
			}
			array[1].Side = Extensions.GetOppositeSide(array[0].Side);
			array[1].AddCharacter(enemyCharacter, 1);
			for (int j = 0; j < num2; j++)
			{
				int index2 = MBRandom.RandomInt(0, remainingHeroes.Count);
				array[1].AddCharacter(remainingHeroes[index2], 1);
				remainingHeroes.RemoveAt(index2);
			}
			for (int k = 0; k < array.Length; k++)
			{
				NavalCustomBattleHelper.PopulateListsWithDefaults(ref array[k], (k == 0) ? playerNumbers : enemyNumbers, (k == 0) ? playerTroopSelections : enemyTroopSelections);
			}
			return array;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004688 File Offset: 0x00002888
		public static List<IShipOrigin>[] GetCustomBattleShipLists(List<IShipOrigin> playerShips, List<IShipOrigin> enemyShips)
		{
			List<IShipOrigin>[] array = new List<IShipOrigin>[]
			{
				new List<IShipOrigin>(),
				new List<IShipOrigin>()
			};
			using (List<IShipOrigin>.Enumerator enumerator = playerShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CustomBattleShip customBattleShip;
					if ((customBattleShip = (enumerator.Current as CustomBattleShip)) != null)
					{
						array[0].Add(customBattleShip.GetCopy());
					}
				}
			}
			using (List<IShipOrigin>.Enumerator enumerator = enemyShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CustomBattleShip customBattleShip2;
					if ((customBattleShip2 = (enumerator.Current as CustomBattleShip)) != null)
					{
						array[1].Add(customBattleShip2.GetCopy());
					}
				}
			}
			return array;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000474C File Offset: 0x0000294C
		private static void PopulateListsWithDefaults(ref CustomBattleCombatant customBattleParties, int[] numbers, List<BasicCharacterObject>[] troopList)
		{
			BasicCultureObject basicCulture = customBattleParties.BasicCulture;
			if (troopList == null)
			{
				troopList = new List<BasicCharacterObject>[]
				{
					new List<BasicCharacterObject>(),
					new List<BasicCharacterObject>()
				};
			}
			if (troopList[0].Count == 0)
			{
				troopList[0] = new List<BasicCharacterObject>
				{
					NavalCustomBattleHelper.GetDefaultTroopOfFormationForFaction(basicCulture, 0)
				};
			}
			if (troopList[1].Count == 0)
			{
				troopList[1] = new List<BasicCharacterObject>
				{
					NavalCustomBattleHelper.GetDefaultTroopOfFormationForFaction(basicCulture, 1)
				};
			}
			for (int i = 0; i < 2; i++)
			{
				int count = troopList[i].Count;
				int num = numbers[i];
				if (num > 0)
				{
					float num2 = (float)num / (float)count;
					float num3 = 0f;
					for (int j = 0; j < count; j++)
					{
						float num4 = num2 + num3;
						int num5 = MathF.Floor(num4);
						num3 = num4 - (float)num5;
						customBattleParties.AddCharacter(troopList[i][j], num5);
						numbers[i] -= num5;
						if (j == count - 1 && numbers[i] > 0)
						{
							customBattleParties.AddCharacter(troopList[i][j], numbers[i]);
							numbers[i] = 0;
						}
					}
				}
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004854 File Offset: 0x00002A54
		public static int[] GetTroopCounts(int armySize, int shipCount, NavalCustomBattleCompositionData compositionData)
		{
			int[] array = new int[2];
			armySize -= shipCount;
			array[1] = MathF.Round(compositionData.RangedPercentage * (float)armySize);
			array[0] = armySize - array.Sum();
			return array;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000488A File Offset: 0x00002A8A
		private static BasicCharacterObject GetTroopFromId(string troopId)
		{
			return MBObjectManager.Instance.GetObject<BasicCharacterObject>(troopId);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004898 File Offset: 0x00002A98
		public static BasicCharacterObject GetDefaultTroopOfFormationForFaction(BasicCultureObject culture, FormationClass formation)
		{
			if (culture.StringId.ToLower() == "empire")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("imperial_veteran_infantryman");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("imperial_archer");
				}
			}
			else if (culture.StringId.ToLower() == "sturgia")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("sturgian_spearman");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("sturgian_archer");
				}
			}
			else if (culture.StringId.ToLower() == "aserai")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("aserai_infantry");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("aserai_archer");
				}
			}
			else if (culture.StringId.ToLower() == "vlandia")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("vlandian_swordsman");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("vlandian_hardened_crossbowman");
				}
			}
			else if (culture.StringId.ToLower() == "battania")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("battanian_picked_warrior");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("battanian_hero");
				}
			}
			else if (culture.StringId.ToLower() == "khuzait")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("khuzait_spear_infantry");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("khuzait_archer");
				}
			}
			else if (culture.StringId.ToLower() == "nord")
			{
				if (formation == null)
				{
					return NavalCustomBattleHelper.GetTroopFromId("nord_spear_warrior");
				}
				if (formation == 1)
				{
					return NavalCustomBattleHelper.GetTroopFromId("nord_marksman");
				}
			}
			return null;
		}

		// Token: 0x04000046 RID: 70
		private const string EmpireInfantryTroop = "imperial_veteran_infantryman";

		// Token: 0x04000047 RID: 71
		private const string EmpireRangedTroop = "imperial_archer";

		// Token: 0x04000048 RID: 72
		private const string SturgiaInfantryTroop = "sturgian_spearman";

		// Token: 0x04000049 RID: 73
		private const string SturgiaRangedTroop = "sturgian_archer";

		// Token: 0x0400004A RID: 74
		private const string AseraiInfantryTroop = "aserai_infantry";

		// Token: 0x0400004B RID: 75
		private const string AseraiRangedTroop = "aserai_archer";

		// Token: 0x0400004C RID: 76
		private const string VlandiaInfantryTroop = "vlandian_swordsman";

		// Token: 0x0400004D RID: 77
		private const string VlandiaRangedTroop = "vlandian_hardened_crossbowman";

		// Token: 0x0400004E RID: 78
		private const string BattaniaInfantryTroop = "battanian_picked_warrior";

		// Token: 0x0400004F RID: 79
		private const string BattaniaRangedTroop = "battanian_hero";

		// Token: 0x04000050 RID: 80
		private const string KhuzaitInfantryTroop = "khuzait_spear_infantry";

		// Token: 0x04000051 RID: 81
		private const string KhuzaitRangedTroop = "khuzait_archer";

		// Token: 0x04000052 RID: 82
		private const string NordInfantryTroop = "nord_spear_warrior";

		// Token: 0x04000053 RID: 83
		private const string NordRangedTroop = "nord_marksman";
	}
}
