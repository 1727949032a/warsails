using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.CustomBattle;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000004 RID: 4
	public class NavalCustomBattleProvider : ICustomBattleProvider
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002CF6 File Offset: 0x00000EF6
		public void StartCustomBattle()
		{
			MBGameManager.StartNewGame(new NavalCustomGameManager());
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D02 File Offset: 0x00000F02
		public TextObject GetName()
		{
			return new TextObject("{=Q8gbZIiM}Naval Custom Battle", null);
		}
	}
}
