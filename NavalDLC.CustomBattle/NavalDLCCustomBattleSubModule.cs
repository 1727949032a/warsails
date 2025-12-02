using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.CustomBattle;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000009 RID: 9
	public class NavalDLCCustomBattleSubModule : MBSubModuleBase
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000034A1 File Offset: 0x000016A1
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			CustomBattleFactory.RegisterProvider<NavalCustomBattleProvider>();
			TauntUsageManager.Initialize();
		}
	}
}
