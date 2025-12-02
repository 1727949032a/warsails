using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Storyline;
using NavalDLC.View.MissionViews.Storyline;
using NavalDLC.ViewModelCollection.Missions.NameMarkers;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.View.Missions
{
	// Token: 0x0200002E RID: 46
	public class NavalStorylineCaptivityMissionNameMarkerProvider : MissionNameMarkerProvider
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00008D7C File Offset: 0x00006F7C
		protected override void OnInitialize(Mission mission)
		{
			base.OnInitialize(mission);
			this._captivityMissionController = mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>();
			this._captivityMissionView = mission.GetMissionBehavior<NavalCaptivityBattleMissionView>();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008DA0 File Offset: 0x00006FA0
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!this._hasSetTargets && this._captivityMissionController.IsInitialized())
			{
				this._hasSetTargets = true;
				base.SetMarkersDirty();
			}
			if (this._captivityMissionView.AreMarkersDirty)
			{
				base.SetMarkersDirty();
				this._captivityMissionView.OnDirtyMarkersHandled();
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00008DF4 File Offset: 0x00006FF4
		public override void CreateMarkers(List<MissionNameMarkerTargetBaseVM> markers)
		{
			if (this._hasSetTargets)
			{
				ShipControllerMachine markedShipControllerMachine = this._captivityMissionController.GetMarkedShipControllerMachine();
				if (markedShipControllerMachine != null)
				{
					markers.Add(new NavalMissionShipControlPointMarkerTargetVM(markedShipControllerMachine)
					{
						IsPersistent = true
					});
				}
			}
		}

		// Token: 0x04000085 RID: 133
		private NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x04000086 RID: 134
		private NavalCaptivityBattleMissionView _captivityMissionView;

		// Token: 0x04000087 RID: 135
		private bool _hasSetTargets;
	}
}
