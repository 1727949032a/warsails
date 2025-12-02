using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000149 RID: 329
	public interface INavalPatrolPartiesCampaignBehavior
	{
		// Token: 0x060014F1 RID: 5361
		TextObject GetSettlementPatrolStatus(Settlement settlement);

		// Token: 0x060014F2 RID: 5362
		MobileParty GetNavalPatrolParty(Settlement settlement);
	}
}
