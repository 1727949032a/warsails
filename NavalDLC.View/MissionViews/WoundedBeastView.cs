using System;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x02000025 RID: 37
	public class WoundedBeastView : MissionView
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x0000797F File Offset: 0x00005B7F
		public override void OnMissionTick(float dt)
		{
			if (!this._initialized)
			{
				this.Initialize();
				this._initialized = true;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007998 File Offset: 0x00005B98
		private void Initialize()
		{
			MissionShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionShipControlView>();
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.SetSailInput(SailInput.Full);
			}
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.SetActiveCameraMode(MissionShipControlView.CameraModes.Back);
			}
		}

		// Token: 0x04000063 RID: 99
		private bool _initialized;
	}
}
