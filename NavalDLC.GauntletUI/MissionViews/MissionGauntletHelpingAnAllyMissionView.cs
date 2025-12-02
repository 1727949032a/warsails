using System;
using NavalDLC.View.MissionViews;
using NavalDLC.View.MissionViews.Storyline;
using TaleWorlds.MountAndBlade.View;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000014 RID: 20
	[OverrideView(typeof(HelpingAnAllyMissionView))]
	public class MissionGauntletHelpingAnAllyMissionView : HelpingAnAllyMissionView
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00006104 File Offset: 0x00004304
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
