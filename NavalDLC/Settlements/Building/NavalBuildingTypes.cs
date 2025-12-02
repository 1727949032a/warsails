using System;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.Settlements.Building
{
	// Token: 0x02000078 RID: 120
	public class NavalBuildingTypes
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0003840B File Offset: 0x0003660B
		public static BuildingType SettlementShipyard
		{
			get
			{
				return NavalBuildingTypes.Instance._buildingShipyard;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00038417 File Offset: 0x00036617
		private static NavalBuildingTypes Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalBuildingTypes;
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00038423 File Offset: 0x00036623
		public NavalBuildingTypes()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00038437 File Offset: 0x00036637
		private void RegisterAll()
		{
			this._buildingShipyard = this.Create("building_shipyard");
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0003844A File Offset: 0x0003664A
		private BuildingType Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<BuildingType>(new BuildingType(stringId));
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00038464 File Offset: 0x00036664
		private void InitializeAll()
		{
			this._buildingShipyard.Initialize(GameTexts.FindText("str_shipyard", null), new TextObject("{=!}[TEMP NEED DESCRIPTION]", null), new int[]
			{
				0,
				4800,
				6000
			}, new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[]
			{
				new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>(28, 0, 9f, 12f, 15f)
			}, false, 0f, 1);
		}

		// Token: 0x040004C9 RID: 1225
		private BuildingType _buildingShipyard;
	}
}
