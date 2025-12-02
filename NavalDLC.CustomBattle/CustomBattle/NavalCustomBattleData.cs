using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200000E RID: 14
	public struct NavalCustomBattleData
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003F86 File Offset: 0x00002186
		public static IEnumerable<Tuple<string, NavalCustomBattlePlayerSide>> PlayerSides
		{
			get
			{
				yield return new Tuple<string, NavalCustomBattlePlayerSide>(new TextObject("{=KASD0tnO}Attacker", null).ToString(), NavalCustomBattlePlayerSide.Attacker);
				yield return new Tuple<string, NavalCustomBattlePlayerSide>(new TextObject("{=XEVFUaFj}Defender", null).ToString(), NavalCustomBattlePlayerSide.Defender);
				yield break;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003F8F File Offset: 0x0000218F
		public static IEnumerable<BasicCharacterObject> Characters
		{
			get
			{
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_1");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_2");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_3");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_4");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_5");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_6");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_7");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_8");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_9");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_10");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_11");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_12");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_13");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_14");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_15");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_16");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_17");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_18");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_19");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_20");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_21");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_22");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_23");
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>("commander_24");
				yield break;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003F98 File Offset: 0x00002198
		public static IEnumerable<BasicCultureObject> Factions
		{
			get
			{
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("empire");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("sturgia");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("aserai");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("vlandia");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("battania");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("khuzait");
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>("nord");
				yield break;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003FA1 File Offset: 0x000021A1
		public static IEnumerable<ShipHull> ShipHulls
		{
			get
			{
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("empire_medium_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("empire_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("aserai_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("nord_medium_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("northern_light_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("northern_trade_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("eastern_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("western_light_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("khuzait_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("eastern_medium_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("western_medium_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("vlandia_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("sturgia_heavy_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("northern_medium_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("battanian_light_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("western_trade_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("central_light_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("eastern_trade_ship");
				yield return Game.Current.ObjectManager.GetObject<ShipHull>("empire_trade_ship");
				yield break;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003FAA File Offset: 0x000021AA
		public static IEnumerable<Tuple<string, NavalCustomBattleTimeOfDay>> TimesOfDay
		{
			get
			{
				yield return new Tuple<string, NavalCustomBattleTimeOfDay>(new TextObject("{=X3gcUz7C}Morning", null).ToString(), NavalCustomBattleTimeOfDay.Morning);
				yield return new Tuple<string, NavalCustomBattleTimeOfDay>(new TextObject("{=CTtjSwRb}Noon", null).ToString(), NavalCustomBattleTimeOfDay.Noon);
				yield return new Tuple<string, NavalCustomBattleTimeOfDay>(new TextObject("{=J2gvnexb}Afternoon", null).ToString(), NavalCustomBattleTimeOfDay.Afternoon);
				yield return new Tuple<string, NavalCustomBattleTimeOfDay>(new TextObject("{=gENb9SSW}Evening", null).ToString(), NavalCustomBattleTimeOfDay.Evening);
				yield return new Tuple<string, NavalCustomBattleTimeOfDay>(new TextObject("{=fAxjyMt5}Night", null).ToString(), NavalCustomBattleTimeOfDay.Night);
				yield break;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003FB3 File Offset: 0x000021B3
		public static IEnumerable<Tuple<string, string>> Seasons
		{
			get
			{
				yield return new Tuple<string, string>(new TextObject("{=f7vOVQb7}Summer", null).ToString(), "summer");
				yield return new Tuple<string, string>(new TextObject("{=cZzfNlxd}Fall", null).ToString(), "fall");
				yield return new Tuple<string, string>(new TextObject("{=nwqUFaU8}Winter", null).ToString(), "winter");
				yield return new Tuple<string, string>(new TextObject("{=nWbp3o3H}Spring", null).ToString(), "spring");
				yield break;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003FBC File Offset: 0x000021BC
		public static IEnumerable<Tuple<string, float>> WindStrengths
		{
			get
			{
				yield return new Tuple<string, float>(new TextObject("{=windstrengthweak}Weak", null).ToString(), 0.4f);
				yield return new Tuple<string, float>(new TextObject("{=windstrengthmild}Mild", null).ToString(), 0.5f);
				yield return new Tuple<string, float>(new TextObject("{=windstrengthstrong}Strong", null).ToString(), 0.7f);
				yield return new Tuple<string, float>(new TextObject("{=windstrengthstormy}Stormy", null).ToString(), 1f);
				yield break;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003FC5 File Offset: 0x000021C5
		public static IEnumerable<Tuple<string, NavalCustomBattleWindConfig.Direction>> WindDirections
		{
			get
			{
				yield return new Tuple<string, NavalCustomBattleWindConfig.Direction>(new TextObject("{=vz4kmcdI}Towards the Defender", null).ToString(), NavalCustomBattleWindConfig.Direction.TowardsDefender);
				yield return new Tuple<string, NavalCustomBattleWindConfig.Direction>(new TextObject("{=OjOsvTkT}Towards the Side", null).ToString(), NavalCustomBattleWindConfig.Direction.Side);
				yield return new Tuple<string, NavalCustomBattleWindConfig.Direction>(new TextObject("{=M0Fiya6u}Towards the Attacker", null).ToString(), NavalCustomBattleWindConfig.Direction.TowardsAttacker);
				yield return new Tuple<string, NavalCustomBattleWindConfig.Direction>(new TextObject("{=vBkrw5VV}Random", null).ToString(), NavalCustomBattleWindConfig.Direction.Random);
				yield break;
			}
		}

		// Token: 0x04000032 RID: 50
		public string SceneId;

		// Token: 0x04000033 RID: 51
		public string SeasonId;

		// Token: 0x04000034 RID: 52
		public BasicCharacterObject PlayerCharacter;

		// Token: 0x04000035 RID: 53
		public CustomBattleCombatant PlayerParty;

		// Token: 0x04000036 RID: 54
		public CustomBattleCombatant EnemyParty;

		// Token: 0x04000037 RID: 55
		public List<IShipOrigin> PlayerShips;

		// Token: 0x04000038 RID: 56
		public List<IShipOrigin> EnemyShips;

		// Token: 0x04000039 RID: 57
		public float TimeOfDay;

		// Token: 0x0400003A RID: 58
		public float WindStrength;

		// Token: 0x0400003B RID: 59
		public NavalCustomBattleWindConfig.Direction WindDirection;

		// Token: 0x0400003C RID: 60
		public TerrainType Terrain;
	}
}
