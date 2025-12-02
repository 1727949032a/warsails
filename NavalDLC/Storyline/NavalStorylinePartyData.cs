using System;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002E RID: 46
	public class NavalStorylinePartyData
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00013BC0 File Offset: 0x00011DC0
		// (set) Token: 0x060002AB RID: 683 RVA: 0x00013BC8 File Offset: 0x00011DC8
		public bool IsQuestParty { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00013BD1 File Offset: 0x00011DD1
		// (set) Token: 0x060002AD RID: 685 RVA: 0x00013BD9 File Offset: 0x00011DD9
		public int PartySize { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00013BE2 File Offset: 0x00011DE2
		// (set) Token: 0x060002AF RID: 687 RVA: 0x00013BEA File Offset: 0x00011DEA
		public PartyTemplateObject Template { get; set; }
	}
}
