using System;
using TaleWorlds.Core;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000006 RID: 6
	public class NavalCustomBattleState : GameState
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002D61 File Offset: 0x00000F61
		public override bool IsMusicMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002D6C File Offset: 0x00000F6C
		protected override void OnInitialize()
		{
			base.OnInitialize();
		}
	}
}
