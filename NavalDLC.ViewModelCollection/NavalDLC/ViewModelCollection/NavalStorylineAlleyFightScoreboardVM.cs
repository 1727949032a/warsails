using System;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x02000008 RID: 8
	public class NavalStorylineAlleyFightScoreboardVM : SPScoreboardVM
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00004DA2 File Offset: 0x00002FA2
		public NavalStorylineAlleyFightScoreboardVM(BattleSimulation simulation) : base(simulation)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004DAB File Offset: 0x00002FAB
		protected override bool IsPowerComparerRelevant()
		{
			return false;
		}
	}
}
