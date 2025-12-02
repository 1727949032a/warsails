using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.HUD.ShipMarker;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x0200001A RID: 26
	[OverrideView(typeof(NavalMissionShipMarkerUIHandler))]
	public class MissionGauntletNavalShipMarker : MissionBattleUIBaseView
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00006F84 File Offset: 0x00005184
		protected override void OnCreateView()
		{
			this._dataSource = new NavalShipMarkersVM(base.Mission);
			this._gauntletLayer = new GauntletLayer("NavalShipMarker", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("NavalShipMarker", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
			this._shipTargetHandler = base.Mission.GetMissionBehavior<NavalShipTargetSelectionHandler>();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (this._shipTargetHandler != null)
			{
				this._shipTargetHandler.OnShipsFocused += this.OnShipFocusedFromHandler;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00007024 File Offset: 0x00005224
		protected override void OnDestroyView()
		{
			if (this._shipTargetHandler != null)
			{
				this._shipTargetHandler.OnShipsFocused -= this.OnShipFocusedFromHandler;
			}
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer = null;
			this._dataSource.OnFinalize();
			this._dataSource = null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000707A File Offset: 0x0000527A
		protected override void OnSuspendView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007090 File Offset: 0x00005290
		protected override void OnResumeView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000070A8 File Offset: 0x000052A8
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (base.IsViewCreated)
			{
				if (base.Mission.Mode != 6)
				{
					this._dataSource.IsEnabled = (base.Input.IsGameKeyDown(5) || base.Mission.IsOrderMenuOpen);
				}
				this._dataSource.IsShipTargetingRelevant = (this._shipTargetHandler != null && base.Mission.IsOrderMenuOpen);
				if (this._dataSource.IsEnabled)
				{
					this._dataSource.RefreshShipMarkers();
					this.RefreshShipTargetProperties();
					this.UpdateMarkerPositions(this._fadeOutTimer < 0f);
					this._fadeOutTimer = 2f;
					return;
				}
				if (this._fadeOutTimer >= 0f)
				{
					this._dataSource.RefreshShipMarkers();
					this._fadeOutTimer -= dt;
					this.UpdateMarkerPositions(false);
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00007188 File Offset: 0x00005388
		private void UpdateMarkerPositions(bool isFirstFrame)
		{
			for (int i = 0; i < this._dataSource.ShipMarkers.Count; i++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = this._dataSource.ShipMarkers[i];
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				Vec3 vec = Vec3.Invalid;
				if (navalShipMarkerItemVM.IsShipActive())
				{
					vec = navalShipMarkerItemVM.Ship.GlobalFrame.origin;
				}
				else
				{
					vec = navalShipMarkerItemVM.Formation.CachedMedianPosition.GetNavMeshVec3();
				}
				if (vec.IsValid)
				{
					MBWindowManager.WorldToScreen(base.MissionScreen.CombatCamera, vec + this._heightOffset, ref num, ref num2, ref num3);
					if (!MathF.IsValidValue(num3) || !MathF.IsValidValue(num) || !MathF.IsValidValue(num2))
					{
						num = -10000f;
						num2 = -10000f;
						num3 = -1f;
					}
					navalShipMarkerItemVM.WSign = ((num3 < 0f) ? -1 : 1);
				}
				if (!navalShipMarkerItemVM.IsTargetingAShip && (!vec.IsValid || !MathF.IsValidValue(num3) || num3 < 0f || !MathF.IsValidValue(num) || !MathF.IsValidValue(num2)))
				{
					num = -10000f;
					num2 = -10000f;
					num3 = 0f;
				}
				if (isFirstFrame)
				{
					navalShipMarkerItemVM.ScreenPosition = new Vec2(num, num2);
				}
				else
				{
					navalShipMarkerItemVM.ScreenPosition = Vec2.Lerp(navalShipMarkerItemVM.ScreenPosition, new Vec2(num, num2), 0.9f);
				}
				if (vec.IsValid)
				{
					NavalShipMarkerItemVM navalShipMarkerItemVM2 = navalShipMarkerItemVM;
					Agent main = Agent.Main;
					navalShipMarkerItemVM2.Distance = ((main != null && main.IsActive()) ? Agent.Main.Position.Distance(vec) : base.MissionScreen.CombatCamera.Position.Distance(vec));
				}
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000734C File Offset: 0x0000554C
		private unsafe void RefreshShipTargetProperties()
		{
			if (!this._dataSource.IsShipTargetingRelevant)
			{
				for (int i = 0; i < this._dataSource.ShipMarkers.Count; i++)
				{
					this._dataSource.ShipMarkers[i].SetTargetedState(false, false);
				}
				return;
			}
			List<MissionShip> list = new List<MissionShip>();
			List<Formation> list2 = new List<Formation>();
			Agent main = Agent.Main;
			MBReadOnlyList<Formation> mbreadOnlyList;
			if (main == null)
			{
				mbreadOnlyList = null;
			}
			else
			{
				OrderController playerOrderController = main.Team.PlayerOrderController;
				mbreadOnlyList = ((playerOrderController != null) ? playerOrderController.SelectedFormations : null);
			}
			MBReadOnlyList<Formation> mbreadOnlyList2 = mbreadOnlyList;
			if (mbreadOnlyList2 != null)
			{
				for (int j = 0; j < mbreadOnlyList2.Count; j++)
				{
					ShipAssignment shipAssignment = this._navalShipsLogic.GetShipAssignment(mbreadOnlyList2[j].Team.TeamSide, mbreadOnlyList2[j].FormationIndex);
					MissionShip missionShip = (shipAssignment != null) ? shipAssignment.MissionShip : null;
					if (missionShip != null)
					{
						if (mbreadOnlyList2[j].TargetFormation != null)
						{
							MovementOrder movementOrder = *mbreadOnlyList2[j].GetReadonlyMovementOrderReference();
							if (movementOrder.OrderType == 4 || movementOrder.OrderType == 12)
							{
								list2.Add(mbreadOnlyList2[j].TargetFormation);
							}
						}
						if (missionShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage && missionShip.ShipOrder.TargetShip != null && !missionShip.ShipOrder.IsAutoSelectingTargetShip)
						{
							list.Add(missionShip.ShipOrder.TargetShip);
						}
					}
				}
			}
			for (int k = 0; k < this._dataSource.ShipMarkers.Count; k++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = this._dataSource.ShipMarkers[k];
				if (navalShipMarkerItemVM.TeamType == 2)
				{
					bool isTargetingAShip = list.Contains(navalShipMarkerItemVM.Ship) || list2.Contains(navalShipMarkerItemVM.Formation);
					NavalShipMarkerItemVM navalShipMarkerItemVM2 = navalShipMarkerItemVM;
					MBReadOnlyList<MissionShip> focusedShipsCache = this._focusedShipsCache;
					navalShipMarkerItemVM2.SetTargetedState(focusedShipsCache != null && focusedShipsCache.Contains(navalShipMarkerItemVM.Ship), isTargetingAShip);
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00007531 File Offset: 0x00005731
		private void OnShipFocusedFromHandler(MBReadOnlyList<MissionShip> focusedShips)
		{
			this._focusedShipsCache = focusedShips;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000753A File Offset: 0x0000573A
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			if (base.IsViewCreated)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 0f;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000755F File Offset: 0x0000575F
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			if (base.IsViewCreated)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 1f;
			}
		}

		// Token: 0x04000052 RID: 82
		private NavalShipMarkersVM _dataSource;

		// Token: 0x04000053 RID: 83
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000054 RID: 84
		private NavalShipTargetSelectionHandler _shipTargetHandler;

		// Token: 0x04000055 RID: 85
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000056 RID: 86
		private MBReadOnlyList<MissionShip> _focusedShipsCache;

		// Token: 0x04000057 RID: 87
		private readonly Vec3 _heightOffset = new Vec3(0f, 0f, 3f, -1f);

		// Token: 0x04000058 RID: 88
		private float _fadeOutTimer;
	}
}
