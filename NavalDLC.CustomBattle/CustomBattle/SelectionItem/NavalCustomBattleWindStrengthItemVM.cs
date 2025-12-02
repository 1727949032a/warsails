using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000025 RID: 37
	public class NavalCustomBattleWindStrengthItemVM : SelectorItemVM
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00008188 File Offset: 0x00006388
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00008190 File Offset: 0x00006390
		public float WindStrength { get; private set; }

		// Token: 0x060001DE RID: 478 RVA: 0x00008199 File Offset: 0x00006399
		public NavalCustomBattleWindStrengthItemVM(string windStrengthName, float windStrength) : base(windStrengthName)
		{
			this.WindStrength = windStrength;
		}
	}
}
