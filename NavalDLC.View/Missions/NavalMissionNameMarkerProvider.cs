using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.ViewModelCollection.Missions.NameMarkers;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.View.Missions
{
	// Token: 0x0200002D RID: 45
	public class NavalMissionNameMarkerProvider : MissionNameMarkerProvider
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00008BCD File Offset: 0x00006DCD
		protected override void OnInitialize(Mission mission)
		{
			base.OnInitialize(mission);
			Agent main = Agent.Main;
			this._mainAgentNavalComponent = ((main != null) ? main.GetComponent<AgentNavalComponent>() : null);
			this._navalShipsLogic = mission.GetMissionBehavior<NavalShipsLogic>();
			mission.OnMainAgentChanged += new Mission.OnMainAgentChangedDelegate(this.OnMainAgentChanged);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008C0B File Offset: 0x00006E0B
		protected override void OnDestroy(Mission mission)
		{
			base.OnDestroy(mission);
			mission.OnMainAgentChanged -= new Mission.OnMainAgentChangedDelegate(this.OnMainAgentChanged);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00008C26 File Offset: 0x00006E26
		private void OnMainAgentChanged(Agent oldAgent)
		{
			Agent main = Agent.Main;
			this._mainAgentNavalComponent = ((main != null) ? main.GetComponent<AgentNavalComponent>() : null);
			base.SetMarkersDirty();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00008C48 File Offset: 0x00006E48
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._mainAgentNavalComponent == null)
			{
				Agent main = Agent.Main;
				this._mainAgentNavalComponent = ((main != null) ? main.GetComponent<AgentNavalComponent>() : null);
			}
			AgentNavalComponent mainAgentNavalComponent = this._mainAgentNavalComponent;
			if (((mainAgentNavalComponent != null) ? mainAgentNavalComponent.SteppedShip : null) != this._lastSteppedShip)
			{
				AgentNavalComponent mainAgentNavalComponent2 = this._mainAgentNavalComponent;
				this._lastSteppedShip = ((mainAgentNavalComponent2 != null) ? mainAgentNavalComponent2.SteppedShip : null);
				base.SetMarkersDirty();
			}
			NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
			if (((navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null) != this._lastControlledShip)
			{
				NavalShipsLogic navalShipsLogic2 = this._navalShipsLogic;
				this._lastControlledShip = ((navalShipsLogic2 != null) ? navalShipsLogic2.PlayerControlledShip : null);
				base.SetMarkersDirty();
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00008CEC File Offset: 0x00006EEC
		public override void CreateMarkers(List<MissionNameMarkerTargetBaseVM> markers)
		{
			if (this._lastSteppedShip != null && this._lastSteppedShip != this._lastControlledShip)
			{
				bool flag = false;
				ShipControllerMachine shipControllerMachine = this._lastSteppedShip.ShipControllerMachine;
				bool flag2 = false;
				for (int i = 0; i < markers.Count; i++)
				{
					NavalMissionShipControlPointMarkerTargetVM navalMissionShipControlPointMarkerTargetVM;
					if ((navalMissionShipControlPointMarkerTargetVM = (markers[i] as NavalMissionShipControlPointMarkerTargetVM)) != null && navalMissionShipControlPointMarkerTargetVM.Target == shipControllerMachine && navalMissionShipControlPointMarkerTargetVM.IsPersistent == flag)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					markers.Add(new NavalMissionShipControlPointMarkerTargetVM(shipControllerMachine)
					{
						IsPersistent = flag
					});
				}
			}
		}

		// Token: 0x04000081 RID: 129
		private MissionShip _lastSteppedShip;

		// Token: 0x04000082 RID: 130
		private MissionShip _lastControlledShip;

		// Token: 0x04000083 RID: 131
		private AgentNavalComponent _mainAgentNavalComponent;

		// Token: 0x04000084 RID: 132
		private NavalShipsLogic _navalShipsLogic;
	}
}
