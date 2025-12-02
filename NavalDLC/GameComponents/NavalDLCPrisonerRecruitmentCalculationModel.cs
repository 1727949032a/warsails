using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000115 RID: 277
	internal class NavalDLCPrisonerRecruitmentCalculationModel : PrisonerRecruitmentCalculationModel
	{
		// Token: 0x060012CA RID: 4810 RVA: 0x000846B5 File Offset: 0x000828B5
		public override int GetConformityNeededToRecruitPrisoner(CharacterObject character)
		{
			return base.BaseModel.GetConformityNeededToRecruitPrisoner(character);
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000846C4 File Offset: 0x000828C4
		public override ExplainedNumber GetConformityChangePerHour(PartyBase party, CharacterObject troopToBoost)
		{
			ExplainedNumber conformityChangePerHour = base.BaseModel.GetConformityChangePerHour(party, troopToBoost);
			if (party.IsMobile && party.MobileParty.IsCurrentlyAtSea && troopToBoost.IsPirate())
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.RollingThunder, party.MobileParty, false, ref conformityChangePerHour, false);
			}
			return conformityChangePerHour;
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00084711 File Offset: 0x00082911
		public override int GetPrisonerRecruitmentMoraleEffect(PartyBase party, CharacterObject character, int num)
		{
			return base.BaseModel.GetPrisonerRecruitmentMoraleEffect(party, character, num);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00084721 File Offset: 0x00082921
		public override bool IsPrisonerRecruitable(PartyBase party, CharacterObject character, out int conformityNeeded)
		{
			return base.BaseModel.IsPrisonerRecruitable(party, character, ref conformityNeeded);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00084731 File Offset: 0x00082931
		public override bool ShouldPartyRecruitPrisoners(PartyBase party)
		{
			return base.BaseModel.ShouldPartyRecruitPrisoners(party);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0008473F File Offset: 0x0008293F
		public override int CalculateRecruitableNumber(PartyBase party, CharacterObject character)
		{
			return base.BaseModel.CalculateRecruitableNumber(party, character);
		}
	}
}
