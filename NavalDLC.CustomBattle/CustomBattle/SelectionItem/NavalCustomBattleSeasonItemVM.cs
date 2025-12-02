using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000020 RID: 32
	public class NavalCustomBattleSeasonItemVM : SelectorItemVM
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000799B File Offset: 0x00005B9B
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x000079A3 File Offset: 0x00005BA3
		public string SeasonId { get; private set; }

		// Token: 0x060001B5 RID: 437 RVA: 0x000079AC File Offset: 0x00005BAC
		public NavalCustomBattleSeasonItemVM(string seasonName, string seasonId) : base(seasonName)
		{
			this.SeasonId = seasonId;
		}
	}
}
