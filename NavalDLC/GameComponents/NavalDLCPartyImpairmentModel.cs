using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010D RID: 269
	public class NavalDLCPartyImpairmentModel : PartyImpairmentModel
	{
		// Token: 0x0600128E RID: 4750 RVA: 0x00083898 File Offset: 0x00081A98
		public override ExplainedNumber GetDisorganizedStateDuration(MobileParty party)
		{
			ExplainedNumber disorganizedStateDuration = base.BaseModel.GetDisorganizedStateDuration(party);
			if (party.IsCurrentlyAtSea)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.Windborne, party, false, ref disorganizedStateDuration, false);
			}
			return disorganizedStateDuration;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000838CA File Offset: 0x00081ACA
		public override float GetVulnerabilityStateDuration(PartyBase party)
		{
			return base.BaseModel.GetVulnerabilityStateDuration(party);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000838D8 File Offset: 0x00081AD8
		public override float GetSiegeExpectedVulnerabilityTime()
		{
			return base.BaseModel.GetSiegeExpectedVulnerabilityTime();
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000838E5 File Offset: 0x00081AE5
		public override bool CanGetDisorganized(PartyBase partyBase)
		{
			return base.BaseModel.CanGetDisorganized(partyBase);
		}
	}
}
