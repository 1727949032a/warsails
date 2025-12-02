using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000107 RID: 263
	public class NavalDLCMapVisibilityModel : MapVisibilityModel
	{
		// Token: 0x0600124F RID: 4687 RVA: 0x00082B1B File Offset: 0x00080D1B
		public override float MaximumSeeingRange()
		{
			return base.BaseModel.MaximumSeeingRange();
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00082B28 File Offset: 0x00080D28
		public override float GetPartySpottingRangeBase(MobileParty party)
		{
			float num = base.BaseModel.GetPartySpottingRangeBase(party);
			if (party.IsCurrentlyAtSea)
			{
				if (party.IsInRaftState)
				{
					num *= 0.5f;
				}
				if (Campaign.Current.IsNight && party.HasPerk(NavalPerks.Shipmaster.NightRaider, false))
				{
					num += 3f;
				}
			}
			return num;
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x00082B80 File Offset: 0x00080D80
		public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber partySpottingRange = base.BaseModel.GetPartySpottingRange(party, includeDescriptions);
			if (party.IsCurrentlyAtSea)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.RavenEye, party, true, ref partySpottingRange, false);
			}
			return partySpottingRange;
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00082BB3 File Offset: 0x00080DB3
		public override float GetPartyRelativeInspectionRange(IMapPoint party)
		{
			return base.BaseModel.GetPartyRelativeInspectionRange(party);
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00082BC1 File Offset: 0x00080DC1
		public override float GetPartySpottingDifficulty(MobileParty spotterParty, MobileParty party)
		{
			return base.BaseModel.GetPartySpottingDifficulty(spotterParty, party);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00082BD0 File Offset: 0x00080DD0
		public override float GetHideoutSpottingDistance()
		{
			return base.BaseModel.GetHideoutSpottingDistance();
		}
	}
}
