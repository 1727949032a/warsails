using System;
using NavalDLC.Settlements.Building;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F8 RID: 248
	public class NavalDLCBuildingModel : BuildingModel
	{
		// Token: 0x060011CA RID: 4554 RVA: 0x00080190 File Offset: 0x0007E390
		public override bool CanAddBuildingTypeToTown(BuildingType buildingType, Town town)
		{
			if (buildingType == NavalBuildingTypes.SettlementShipyard)
			{
				return town.IsTown && town.Settlement.HasPort;
			}
			return base.BaseModel.CanAddBuildingTypeToTown(buildingType, town);
		}
	}
}
