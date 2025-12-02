using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B7 RID: 183
	public class StandingPointWithSwimmingLimit : StandingPoint
	{
		// Token: 0x06000D62 RID: 3426 RVA: 0x0006687D File Offset: 0x00064A7D
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !agent.IsInWater() || base.IsDisabledForAgent(agent);
		}
	}
}
