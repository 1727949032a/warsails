using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000024 RID: 36
	public class NavalCustomBattleWindDirectionItemVM : SelectorItemVM
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00008167 File Offset: 0x00006367
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000816F File Offset: 0x0000636F
		public NavalCustomBattleWindConfig.Direction WindDirection { get; private set; }

		// Token: 0x060001DB RID: 475 RVA: 0x00008178 File Offset: 0x00006378
		public NavalCustomBattleWindDirectionItemVM(string windDirectionName, NavalCustomBattleWindConfig.Direction windDirection) : base(windDirectionName)
		{
			this.WindDirection = windDirection;
		}
	}
}
