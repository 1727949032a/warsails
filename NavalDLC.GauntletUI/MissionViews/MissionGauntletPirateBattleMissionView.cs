using System;
using NavalDLC.View.MissionViews;
using TaleWorlds.MountAndBlade.View;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x0200001B RID: 27
	[OverrideView(typeof(NavalStorylinePirateBattleMissionView))]
	internal class MissionGauntletPirateBattleMissionView : NavalStorylinePirateBattleMissionView
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00007584 File Offset: 0x00005784
		protected override void OnShipsInitializedInternal()
		{
			MissionGauntletShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.SetActiveCameraMode(MissionShipControlView.CameraModes.Back);
			}
		}
	}
}
