using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x0200001C RID: 28
	public class NavalCustomBattleCharacterItemVM : SelectorItemVM
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00007770 File Offset: 0x00005970
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00007778 File Offset: 0x00005978
		public BasicCharacterObject Character { get; private set; }

		// Token: 0x0600019C RID: 412 RVA: 0x00007781 File Offset: 0x00005981
		public NavalCustomBattleCharacterItemVM(BasicCharacterObject character) : base(character.Name.ToString())
		{
			this.Character = character;
		}
	}
}
