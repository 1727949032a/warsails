using System;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x02000009 RID: 9
	public class NavalStorylinePirateBattleScoreboardVM : NavalScoreboardVM
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00004DAE File Offset: 0x00002FAE
		public NavalStorylinePirateBattleScoreboardVM(BattleSimulation simulation) : base(simulation)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004DB7 File Offset: 0x00002FB7
		protected override bool IsPowerComparerRelevant()
		{
			return false;
		}
	}
}
