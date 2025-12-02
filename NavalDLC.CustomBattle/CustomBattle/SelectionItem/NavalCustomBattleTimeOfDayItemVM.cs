using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000023 RID: 35
	public class NavalCustomBattleTimeOfDayItemVM : SelectorItemVM
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00008146 File Offset: 0x00006346
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000814E File Offset: 0x0000634E
		public int TimeOfDay { get; private set; }

		// Token: 0x060001D8 RID: 472 RVA: 0x00008157 File Offset: 0x00006357
		public NavalCustomBattleTimeOfDayItemVM(string timeOfDayName, int timeOfDay) : base(timeOfDayName)
		{
			this.TimeOfDay = timeOfDay;
		}
	}
}
