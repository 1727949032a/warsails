using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011A RID: 282
	public class NavalDLCSettlementProsperityModel : SettlementProsperityModel
	{
		// Token: 0x060012E7 RID: 4839 RVA: 0x00084A73 File Offset: 0x00082C73
		public override ExplainedNumber CalculateProsperityChange(Town fortification, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateProsperityChange(fortification, includeDescriptions);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00084A84 File Offset: 0x00082C84
		public override ExplainedNumber CalculateHearthChange(Village village, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateHearthChange(village, includeDescriptions);
			if (village.Bound.HasPort && village.Bound.IsFortification)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.CrowdOnTheSail, village.Bound.Town, ref result);
			}
			return result;
		}
	}
}
