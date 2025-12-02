using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000058 RID: 88
	internal class ReachPositionTarget : MissionObjectiveTarget
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00020379 File Offset: 0x0001E579
		internal ReachPositionTarget(Vec3 escapePosition, TextObject name)
		{
			this._name = name;
			this._position = escapePosition;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002038F File Offset: 0x0001E58F
		public override Vec3 GetGlobalPosition()
		{
			return this._position + Vec3.Up * 3f;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000203AB File Offset: 0x0001E5AB
		public override TextObject GetName()
		{
			return this._name;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000203B3 File Offset: 0x0001E5B3
		public override bool IsActive()
		{
			return true;
		}

		// Token: 0x040002A0 RID: 672
		private readonly Vec3 _position;

		// Token: 0x040002A1 RID: 673
		private readonly TextObject _name;
	}
}
