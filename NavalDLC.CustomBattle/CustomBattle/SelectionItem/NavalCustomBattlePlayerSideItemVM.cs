using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x0200001F RID: 31
	public class NavalCustomBattlePlayerSideItemVM : SelectorItemVM
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000797A File Offset: 0x00005B7A
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00007982 File Offset: 0x00005B82
		public NavalCustomBattlePlayerSide PlayerSide { get; private set; }

		// Token: 0x060001B2 RID: 434 RVA: 0x0000798B File Offset: 0x00005B8B
		public NavalCustomBattlePlayerSideItemVM(string playerSideName, NavalCustomBattlePlayerSide playerSide) : base(playerSideName)
		{
			this.PlayerSide = playerSide;
		}
	}
}
