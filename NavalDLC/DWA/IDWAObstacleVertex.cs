using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000139 RID: 313
	public interface IDWAObstacleVertex
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600143A RID: 5178
		int Id { get; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600143B RID: 5179
		Vec2 Point { get; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600143C RID: 5180
		float PointZ { get; }
	}
}
