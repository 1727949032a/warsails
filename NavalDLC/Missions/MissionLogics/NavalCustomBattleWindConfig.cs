using System;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C2 RID: 194
	public class NavalCustomBattleWindConfig
	{
		// Token: 0x040008AF RID: 2223
		public static NavalCustomBattleWindConfig.Direction WindDirection;

		// Token: 0x0200021D RID: 541
		public enum Direction
		{
			// Token: 0x04000F03 RID: 3843
			TowardsDefender,
			// Token: 0x04000F04 RID: 3844
			TowardsAttacker,
			// Token: 0x04000F05 RID: 3845
			Side,
			// Token: 0x04000F06 RID: 3846
			Random
		}
	}
}
