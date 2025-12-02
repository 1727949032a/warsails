using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000054 RID: 84
	internal class AgentObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x06000549 RID: 1353 RVA: 0x0001FF80 File Offset: 0x0001E180
		internal AgentObjectiveTarget(Agent agent)
		{
			this._agent = agent;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001FF8F File Offset: 0x0001E18F
		public override Vec3 GetGlobalPosition()
		{
			return this._agent.Position;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001FF9C File Offset: 0x0001E19C
		public override TextObject GetName()
		{
			return this._agent.NameTextObject;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001FFA9 File Offset: 0x0001E1A9
		public override bool IsActive()
		{
			return this._agent != null && this._agent.IsActive();
		}

		// Token: 0x04000296 RID: 662
		private readonly Agent _agent;
	}
}
