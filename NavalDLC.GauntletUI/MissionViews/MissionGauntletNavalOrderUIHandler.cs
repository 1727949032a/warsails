using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.Order;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000019 RID: 25
	[OverrideView(typeof(NavalMissionOrderUIHandler))]
	public class MissionGauntletNavalOrderUIHandler : MissionGauntletSingleplayerOrderUIHandler
	{
		// Token: 0x0600009E RID: 158 RVA: 0x00006C29 File Offset: 0x00004E29
		public MissionGauntletNavalOrderUIHandler()
		{
			this._radialOrderMovieName = "NavalOrderRadial";
			this._barOrderMovieName = "NavalOrderBar";
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00006C48 File Offset: 0x00004E48
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._shipTargetHandler = base.Mission.GetMissionBehavior<NavalShipTargetSelectionHandler>();
			Mission mission = base.Mission;
			OrderController orderController;
			if (mission == null)
			{
				orderController = null;
			}
			else
			{
				Team playerTeam = mission.PlayerTeam;
				orderController = ((playerTeam != null) ? playerTeam.PlayerOrderController : null);
			}
			this._orderController = orderController;
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged += this.OnSelectedFormationsChanged;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006CAF File Offset: 0x00004EAF
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged -= this.OnSelectedFormationsChanged;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00006CD8 File Offset: 0x00004ED8
		protected override MissionOrderVM CreateDataSource(OrderController orderController)
		{
			NavalMissionOrderVM navalMissionOrderVM = new NavalMissionOrderVM(orderController, this.IsDeployment, false);
			navalMissionOrderVM.SetDeploymentParemeters(base.MissionScreen.CombatCamera, this.IsSiegeDeployment ? this._siegeDeploymentHandler.PlayerDeploymentPoints.ToList<DeploymentPoint>() : new List<DeploymentPoint>());
			MissionOrderCallbacks callbacks = default(MissionOrderCallbacks);
			callbacks.ToggleMissionInputs = new Action<bool>(base.ToggleScreenRotation);
			callbacks.RefreshVisuals = new MissionOrderCallbacks.OnRefreshVisualsDelegate(base.RefreshVisuals);
			callbacks.GetVisualOrderExecutionParameters = new MissionOrderCallbacks.GetOrderExecutionParametersDelegate(base.GetVisualOrderExecutionParameters);
			callbacks.SetSuspendTroopPlacer = new MissionOrderCallbacks.ToggleOrderPositionVisibilityDelegate(this.SetSuspendTroopPlacer);
			callbacks.OnActivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnActivateToggleOrder);
			callbacks.OnDeactivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnDeactivateToggleOrder);
			callbacks.OnTransferTroopsFinished = new MissionOrderCallbacks.OnTransferTroopsFinishedDelegate(this.OnTransferFinished);
			callbacks.OnBeforeOrder = new MissionOrderCallbacks.OnBeforeOrderDelegate(base.OnBeforeOrder);
			navalMissionOrderVM.SetCallbacks(callbacks);
			return navalMissionOrderVM;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00006DCC File Offset: 0x00004FCC
		protected override OrderItemVM GetChargeOrder()
		{
			string b = NavalDLCHelpers.IsShipOrdersAvailable() ? "order_movement_advance" : "order_movement_charge";
			for (int i = 0; i < this._dataSource.OrderSets.Count; i++)
			{
				OrderSetVM orderSetVM = this._dataSource.OrderSets[i];
				for (int j = 0; j < orderSetVM.Orders.Count; j++)
				{
					OrderItemVM orderItemVM = orderSetVM.Orders[j];
					if (orderItemVM.Order.StringId == b)
					{
						return orderItemVM;
					}
				}
			}
			return null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006E56 File Offset: 0x00005056
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			(this._dataSource as NavalMissionOrderVM).OnClassesSet(classData);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00006E6C File Offset: 0x0000506C
		protected override void TickInput(float dt)
		{
			bool flag = true;
			if (Agent.Main != null)
			{
				AgentNavalComponent component = Agent.Main.GetComponent<AgentNavalComponent>();
				ShipControllerMachine shipControllerMachine;
				if (component == null)
				{
					shipControllerMachine = null;
				}
				else
				{
					MissionShip steppedShip = component.SteppedShip;
					shipControllerMachine = ((steppedShip != null) ? steppedShip.ShipControllerMachine : null);
				}
				ShipControllerMachine shipControllerMachine2 = shipControllerMachine;
				if (shipControllerMachine2 != null && shipControllerMachine2.PilotAgent == Agent.Main && shipControllerMachine2.CaptureTimer > 0f)
				{
					flag = false;
				}
			}
			if (flag)
			{
				base.TickInput(dt);
				return;
			}
			this._isReceivingInput = false;
			MissionOrderVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.UpdateCanUseShortcuts(false);
			}
			MissionOrderVM dataSource2 = this._dataSource;
			if (dataSource2 == null)
			{
				return;
			}
			dataSource2.TryCloseToggleOrder(false);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00006EFC File Offset: 0x000050FC
		private void OnSelectedFormationsChanged()
		{
			OrderController orderController = this._orderController;
			MBReadOnlyList<Formation> mbreadOnlyList = (orderController != null) ? orderController.SelectedFormations : null;
			if (mbreadOnlyList != null)
			{
				bool isFormationTargetingDisabled = mbreadOnlyList.Count == 1 && NavalDLCHelpers.IsPlayerCaptainOfFormationShip(mbreadOnlyList[0]);
				MissionFormationTargetSelectionHandler formationTargetHandler = this._formationTargetHandler;
				if (formationTargetHandler != null)
				{
					formationTargetHandler.SetIsFormationTargetingDisabled(isFormationTargetingDisabled);
				}
				NavalShipTargetSelectionHandler shipTargetHandler = this._shipTargetHandler;
				if (shipTargetHandler == null)
				{
					return;
				}
				shipTargetHandler.SetIsFormationTargetingDisabled(isFormationTargetingDisabled);
			}
		}

		// Token: 0x04000050 RID: 80
		protected NavalShipTargetSelectionHandler _shipTargetHandler;

		// Token: 0x04000051 RID: 81
		private OrderController _orderController;
	}
}
