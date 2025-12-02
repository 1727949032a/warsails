using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000118 RID: 280
	public class NavalDLCSettlementGarrisonModel : SettlementGarrisonModel
	{
		// Token: 0x060012DC RID: 4828 RVA: 0x000848AE File Offset: 0x00082AAE
		public override int GetMaximumDailyAutoRecruitmentCount(Town town)
		{
			return base.BaseModel.GetMaximumDailyAutoRecruitmentCount(town);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000848BC File Offset: 0x00082ABC
		public override ExplainedNumber CalculateBaseGarrisonChange(Settlement settlement, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateBaseGarrisonChange(settlement, includeDescriptions);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000848CB File Offset: 0x00082ACB
		public override int FindNumberOfTroopsToTakeFromGarrison(MobileParty mobileParty, Settlement settlement, float idealGarrisonStrengthPerWalledCenter = 0f)
		{
			return base.BaseModel.FindNumberOfTroopsToTakeFromGarrison(mobileParty, settlement, idealGarrisonStrengthPerWalledCenter);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x000848DB File Offset: 0x00082ADB
		public override int FindNumberOfTroopsToLeaveToGarrison(MobileParty mobileParty, Settlement settlement)
		{
			return base.BaseModel.FindNumberOfTroopsToLeaveToGarrison(mobileParty, settlement);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000848EA File Offset: 0x00082AEA
		public override float GetMaximumDailyRepairAmount(Settlement settlement)
		{
			return base.BaseModel.GetMaximumDailyRepairAmount(settlement);
		}
	}
}
