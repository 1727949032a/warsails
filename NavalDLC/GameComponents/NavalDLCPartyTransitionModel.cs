using System;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000112 RID: 274
	public class NavalDLCPartyTransitionModel : PartyTransitionModel
	{
		// Token: 0x060012B8 RID: 4792 RVA: 0x0008437B File Offset: 0x0008257B
		public override CampaignTime GetTransitionTimeForEmbarking(MobileParty mobileParty)
		{
			return base.BaseModel.GetTransitionTimeForEmbarking(mobileParty);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0008438C File Offset: 0x0008258C
		public override CampaignTime GetTransitionTimeDisembarking(MobileParty mobileParty)
		{
			CampaignTime result = base.BaseModel.GetTransitionTimeDisembarking(mobileParty);
			if (mobileParty.HasPerk(NavalPerks.Shipmaster.Unflinching, false))
			{
				float num = NavalPerks.Shipmaster.Unflinching.PrimaryBonus * 100f;
				float num2 = -(num * 100f) / (100f + num);
				result = CampaignTime.Hours((float)result.ToHours * num2);
			}
			return result;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000843E8 File Offset: 0x000825E8
		public override CampaignTime GetFleetTravelTimeToPoint(MobileParty owner, CampaignVec2 target)
		{
			CampaignTime result = base.BaseModel.GetFleetTravelTimeToPoint(owner, target);
			if (owner.HasPerk(NavalPerks.Shipmaster.ShoreMaster, false))
			{
				result = CampaignTime.Hours((float)result.ToHours * NavalPerks.Shipmaster.ShoreMaster.PrimaryBonus * -1f);
			}
			return result;
		}
	}
}
