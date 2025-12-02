using System;
using NavalDLC.View.MissionViews;
using NavalDLC.View.MissionViews.Storyline;
using TaleWorlds.MountAndBlade.View;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000012 RID: 18
	[OverrideView(typeof(NavalCaptivityBattleMissionView))]
	public class MissionGauntletCaptivityMissionView : NavalCaptivityBattleMissionView
	{
		// Token: 0x06000069 RID: 105 RVA: 0x000054A0 File Offset: 0x000036A0
		protected override void OnFirstHighlightClearedInternal()
		{
			MissionGauntletShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.ResumeFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ToggleSails);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000054CC File Offset: 0x000036CC
		protected override void OnPlayerStartedEscapeInternal()
		{
			MissionGauntletShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.SuspendFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ToggleSails);
				missionBehavior.SuspendFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ChangeCamera);
				missionBehavior.SetActiveCameraMode(MissionShipControlView.CameraModes.Shoulder);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000550A File Offset: 0x0000370A
		protected override void OnOarsmenLevelChangedInternal(int level)
		{
			if (!this._hasHandledOarsmenLevel && level == 2)
			{
				this._hasHandledOarsmenLevel = true;
				base.Mission.GetMissionBehavior<MissionGauntletShipControlView>().ResumeFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ChangeCamera);
			}
		}

		// Token: 0x04000027 RID: 39
		private bool _hasHandledOarsmenLevel;
	}
}
