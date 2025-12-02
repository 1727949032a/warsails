using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010E RID: 270
	public class NavalDLCPartyMoraleModel : PartyMoraleModel
	{
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x000838FB File Offset: 0x00081AFB
		public override float HighMoraleValue
		{
			get
			{
				return base.BaseModel.HighMoraleValue;
			}
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00083908 File Offset: 0x00081B08
		public override int GetDailyStarvationMoralePenalty(PartyBase party)
		{
			return base.BaseModel.GetDailyStarvationMoralePenalty(party);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00083916 File Offset: 0x00081B16
		public override int GetDailyNoWageMoralePenalty(MobileParty party)
		{
			return base.BaseModel.GetDailyNoWageMoralePenalty(party);
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00083924 File Offset: 0x00081B24
		public override float GetStandardBaseMorale(PartyBase party)
		{
			return base.BaseModel.GetStandardBaseMorale(party);
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00083932 File Offset: 0x00081B32
		public override float GetVictoryMoraleChange(PartyBase party)
		{
			return base.BaseModel.GetVictoryMoraleChange(party);
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00083940 File Offset: 0x00081B40
		public override float GetDefeatMoraleChange(PartyBase party)
		{
			return base.BaseModel.GetDefeatMoraleChange(party);
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00083950 File Offset: 0x00081B50
		public override ExplainedNumber GetEffectivePartyMorale(MobileParty party, bool includeDescription = false)
		{
			ExplainedNumber effectivePartyMorale = base.BaseModel.GetEffectivePartyMorale(party, includeDescription);
			if (party.Anchor != null && party.CurrentSettlement != null && party.Anchor.IsAtSettlement(party.CurrentSettlement))
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.EfficientCaptain, party, false, ref effectivePartyMorale, false);
			}
			return effectivePartyMorale;
		}
	}
}
