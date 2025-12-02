using System;
using NavalDLC.View.MissionViews.Order;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x02000019 RID: 25
	public class NavalDeploymentMissionView : DeploymentMissionView
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x000067ED File Offset: 0x000049ED
		public override void AfterStart()
		{
			this._orderTroopPlacer = base.Mission.GetMissionBehavior<NavalOrderTroopPlacer>();
			this._deploymentBoundaryMarkerHandler = base.Mission.GetMissionBehavior<NavalMissionDeploymentBoundaryMarker>();
		}
	}
}
