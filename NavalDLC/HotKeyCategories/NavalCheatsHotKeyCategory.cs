using System;
using TaleWorlds.InputSystem;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x020000EC RID: 236
	public class NavalCheatsHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600112C RID: 4396 RVA: 0x0007C934 File Offset: 0x0007AB34
		public NavalCheatsHotKeyCategory() : base("NavalCheatsHotKeyCategory", 0, 0)
		{
			base.RegisterHotKey(new HotKey("DebugSailingMoveToLeft", "NavalCheatsHotKeyCategory", 30, 2, 0), true);
			base.RegisterHotKey(new HotKey("DebugSailingMoveToRight", "NavalCheatsHotKeyCategory", 32, 2, 0), true);
			base.RegisterHotKey(new HotKey("DebugRammingCollision", "NavalCheatsHotKeyCategory", 19, 3, 0), true);
			base.RegisterHotKey(new HotKey("DebugDealSiegeEngineDamage", "NavalCheatsHotKeyCategory", 48, 3, 0), true);
			base.RegisterHotKey(new HotKey("DebugSetWindDirection", "NavalCheatsHotKeyCategory", 17, 3, 0), true);
		}

		// Token: 0x040009C5 RID: 2501
		public const string CategoryId = "NavalCheatsHotKeyCategory";

		// Token: 0x040009C6 RID: 2502
		public const string DebugSailingMoveToRight = "DebugSailingMoveToRight";

		// Token: 0x040009C7 RID: 2503
		public const string DebugSailingMoveToLeft = "DebugSailingMoveToLeft";

		// Token: 0x040009C8 RID: 2504
		public const string DebugRammingCollision = "DebugRammingCollision";

		// Token: 0x040009C9 RID: 2505
		public const string DebugDealSiegeEngineDamage = "DebugDealSiegeEngineDamage";

		// Token: 0x040009CA RID: 2506
		public const string DebugSetWindDirection = "DebugSetWindDirection";
	}
}
