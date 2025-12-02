using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E8 RID: 232
	public abstract class NavalBehaviorComponent : BehaviorComponent
	{
		// Token: 0x06001103 RID: 4355 RVA: 0x0007C038 File Offset: 0x0007A238
		public NavalBehaviorComponent(Formation formation) : base(formation)
		{
		}

		// Token: 0x06001104 RID: 4356
		public abstract void RefreshShipReferences();
	}
}
