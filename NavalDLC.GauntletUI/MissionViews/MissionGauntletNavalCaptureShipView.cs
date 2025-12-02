using System;
using NavalDLC.Missions;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.Missions.CaptureShip;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000016 RID: 22
	[OverrideView(typeof(NavalMissionCaptureShipView))]
	public class MissionGauntletNavalCaptureShipView : MissionView
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00006181 File Offset: 0x00004381
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00006189 File Offset: 0x00004389
		public ShipControllerMachine ControllerMachine { get; private set; }

		// Token: 0x0600007E RID: 126 RVA: 0x00006194 File Offset: 0x00004394
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new NavalMissionCaptureShipVM(3f);
			this._gauntletLayer = new GauntletLayer("NavalMissionCaptureShip", 47, false);
			this._gauntletLayer.LoadMovie("NavalMissionCaptureShip", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000061F2 File Offset: 0x000043F2
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			this._gauntletLayer = null;
			this._dataSource.OnFinalize();
			this._dataSource = null;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006214 File Offset: 0x00004414
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			Agent main = Agent.Main;
			ShipControllerMachine controllerMachine;
			if (main == null)
			{
				controllerMachine = null;
			}
			else
			{
				AgentNavalComponent component = main.GetComponent<AgentNavalComponent>();
				if (component == null)
				{
					controllerMachine = null;
				}
				else
				{
					MissionShip steppedShip = component.SteppedShip;
					controllerMachine = ((steppedShip != null) ? steppedShip.ShipControllerMachine : null);
				}
			}
			this.ControllerMachine = controllerMachine;
			if (this.ControllerMachine != null && Agent.Main != null && this.ControllerMachine.PilotAgent == Agent.Main)
			{
				this._dataSource.UpdateCaptureTimer(this.ControllerMachine.CaptureTimer);
				return;
			}
			this._dataSource.UpdateCaptureTimer(-1f);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000629F File Offset: 0x0000449F
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 0f;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000062C4 File Offset: 0x000044C4
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 1f;
			}
		}

		// Token: 0x04000042 RID: 66
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000043 RID: 67
		private NavalMissionCaptureShipVM _dataSource;
	}
}
