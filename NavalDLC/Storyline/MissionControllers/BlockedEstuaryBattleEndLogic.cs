using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000064 RID: 100
	public class BlockedEstuaryBattleEndLogic : NavalBattleEndLogic
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x00020DF0 File Offset: 0x0001EFF0
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00020E09 File Offset: 0x0001F009
		public override void OnMissionTick(float dt)
		{
			if (this._controller.CanEndBattleNatively)
			{
				base.OnMissionTick(dt);
			}
		}

		// Token: 0x040002CB RID: 715
		private BlockedEstuaryMissionController _controller;
	}
}
