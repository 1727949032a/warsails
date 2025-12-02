using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F7 RID: 247
	public class NavalDLCBuildingConstructionModel : BuildingConstructionModel
	{
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x000800C8 File Offset: 0x0007E2C8
		public override int TownBoostCost
		{
			get
			{
				return base.BaseModel.TownBoostCost;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000800D5 File Offset: 0x0007E2D5
		public override int TownBoostBonus
		{
			get
			{
				return base.BaseModel.TownBoostBonus;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000800E2 File Offset: 0x0007E2E2
		public override int CastleBoostCost
		{
			get
			{
				return base.BaseModel.CastleBoostCost;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000800EF File Offset: 0x0007E2EF
		public override int CastleBoostBonus
		{
			get
			{
				return base.BaseModel.CastleBoostBonus;
			}
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x000800FC File Offset: 0x0007E2FC
		public override ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyConstructionPower(town, includeDescriptions);
			Clan ownerClan = town.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict) && !town.Settlement.HasPort)
			{
				result.AddFactor(0.2f, NavalPolicies.MaritimeWealEdict.Name);
			}
			return result;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0008015E File Offset: 0x0007E35E
		public override int CalculateDailyConstructionPowerWithoutBoost(Town town)
		{
			return base.BaseModel.CalculateDailyConstructionPowerWithoutBoost(town);
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0008016C File Offset: 0x0007E36C
		public override int GetBoostCost(Town town)
		{
			return base.BaseModel.GetBoostCost(town);
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0008017A File Offset: 0x0007E37A
		public override int GetBoostAmount(Town town)
		{
			return base.BaseModel.GetBoostAmount(town);
		}
	}
}
