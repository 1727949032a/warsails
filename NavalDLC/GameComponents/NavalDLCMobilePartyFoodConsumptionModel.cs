using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010B RID: 267
	public class NavalDLCMobilePartyFoodConsumptionModel : MobilePartyFoodConsumptionModel
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x00083730 File Offset: 0x00081930
		public override int NumberOfMenOnMapToEatOneFood
		{
			get
			{
				return base.BaseModel.NumberOfMenOnMapToEatOneFood;
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0008373D File Offset: 0x0008193D
		public override ExplainedNumber CalculateDailyBaseFoodConsumptionf(MobileParty party, bool includeDescription = false)
		{
			return base.BaseModel.CalculateDailyBaseFoodConsumptionf(party, includeDescription);
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0008374C File Offset: 0x0008194C
		public override ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber baseConsumption)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyFoodConsumptionf(party, baseConsumption);
			if (party.IsCurrentlyAtSea)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.SmoothOperator, party, false, ref result, false);
			}
			return result;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0008377F File Offset: 0x0008197F
		public override bool DoesPartyConsumeFood(MobileParty mobileParty)
		{
			return base.BaseModel.DoesPartyConsumeFood(mobileParty);
		}
	}
}
