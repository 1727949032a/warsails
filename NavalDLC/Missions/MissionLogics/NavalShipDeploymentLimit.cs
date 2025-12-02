using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C7 RID: 199
	public struct NavalShipDeploymentLimit
	{
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0006D924 File Offset: 0x0006BB24
		public bool IsValid
		{
			get
			{
				return this.NetDeploymentLimit > 0;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0006D92F File Offset: 0x0006BB2F
		public int NetDeploymentLimit
		{
			get
			{
				return MathF.Min(MathF.Min(this.PartiesLimit, this.SkeletalCrewLimit), this.BattleAllocationLimit);
			}
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0006D94D File Offset: 0x0006BB4D
		public NavalShipDeploymentLimit(int partiesLimit, int skeletalCrewLimit, int battleAllocationLimit = 8)
		{
			this.PartiesLimit = partiesLimit;
			this.SkeletalCrewLimit = skeletalCrewLimit;
			this.BattleAllocationLimit = battleAllocationLimit;
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0006D964 File Offset: 0x0006BB64
		public NavalShipDeploymentLimit(int commonLimit)
		{
			this.PartiesLimit = commonLimit;
			this.SkeletalCrewLimit = commonLimit;
			this.BattleAllocationLimit = commonLimit;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0006D97B File Offset: 0x0006BB7B
		public static NavalShipDeploymentLimit Invalid()
		{
			return new NavalShipDeploymentLimit(0, 0, 0);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0006D985 File Offset: 0x0006BB85
		public static NavalShipDeploymentLimit Max()
		{
			return new NavalShipDeploymentLimit(8, 8, 8);
		}

		// Token: 0x040008C7 RID: 2247
		public readonly int PartiesLimit;

		// Token: 0x040008C8 RID: 2248
		public readonly int SkeletalCrewLimit;

		// Token: 0x040008C9 RID: 2249
		public readonly int BattleAllocationLimit;
	}
}
