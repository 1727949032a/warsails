using System;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.OrderOfBattle;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000018 RID: 24
	[OverrideView(typeof(NavalOrderOfBattleView))]
	public class MissionGauntletNavalOrderOfBattleView : MissionView
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00006494 File Offset: 0x00004694
		public MissionGauntletNavalOrderOfBattleView(Mission mission)
		{
			this._dataSource = new NavalOrderOfBattleVM(mission, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationSelected), new Action(this.ClearFormationSelection), new Action(this.OnAutoDeploy), new Action(this.OnBeginMission));
			this._dataSource.SetDoneInputKey(HotKeyManager.GetCategory("OrderOfBattleHotKeyCategory").GetHotKey("Confirm"));
			this._dataSource.SetResetInputKey(HotKeyManager.GetCategory("OrderOfBattleHotKeyCategory").GetHotKey("AutoDeploy"));
			this.ViewOrderPriority = 13;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00006529 File Offset: 0x00004729
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this.InitializeView();
			this._orderUIHandler = base.Mission.GetMissionBehavior<MissionGauntletNavalOrderUIHandler>();
			this._navalDeploymentController = base.Mission.GetMissionBehavior<NavalDeploymentMissionController>();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000655C File Offset: 0x0000475C
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (!this._isActive && this._navalDeploymentController.TeamSetupOver && !base.Mission.IsDeploymentFinished)
			{
				this._cachedOrderTypeSetting = ManagedOptions.GetConfig(34);
				ManagedOptions.SetConfig(34, 1f);
				this._dataSource.Initialize();
				this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, 7);
				this._isActive = true;
			}
			if (this._isActive)
			{
				this.UpdateFormationPositions();
				this._wereHotkeysEnabledLastFrame = this._dataSource.AreHotkeysEnabled;
				this.HandleLayerFocus();
				this._dataSource.AreHotkeysEnabled = (!base.MissionScreen.IsRadialMenuActive && !base.Mission.IsOrderMenuOpen && Input.IsGamepadActive && !this._gauntletLayer.IsFocusLayer);
				this.TickInput();
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00006637 File Offset: 0x00004837
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this.DestroyView();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00006648 File Offset: 0x00004848
		private void TickInput()
		{
			if (this._dataSource.IsAssignmentDirty)
			{
				return;
			}
			if (base.MissionScreen.SceneLayer.Input.IsKeyDown(225) || base.MissionScreen.SceneLayer.Input.IsKeyDown(254))
			{
				this._gauntletLayer.InputRestrictions.SetMouseVisibility(false);
				this._dataSource.AreCameraControlsEnabled = true;
			}
			else
			{
				this._gauntletLayer.InputRestrictions.SetMouseVisibility(true);
				this._dataSource.AreCameraControlsEnabled = false;
			}
			if (this._gauntletLayer.Input.IsHotKeyReleased("Exit") && (this._dataSource.HasSelectedHero || this._dataSource.HasSelectedShip) && this._dataSource.CanToggleHeroOrShipSelection)
			{
				UISoundsHelper.PlayUISound("event:/ui/oob/officer_pick");
				this._dataSource.ExecuteClearHeroAndShipSelection();
			}
			if (base.MissionScreen.SceneLayer.Input.IsHotKeyPressed("AutoDeploy"))
			{
				this._isResetPressed = (this._dataSource.AreHotkeysEnabled && this._wereHotkeysEnabledLastFrame);
			}
			if (base.MissionScreen.SceneLayer.Input.IsHotKeyPressed("Confirm"))
			{
				this._isReadyPressed = (this._dataSource.AreHotkeysEnabled && this._wereHotkeysEnabledLastFrame);
			}
			if (!this._dataSource.AreHotkeysEnabled)
			{
				this._isResetPressed = false;
				this._isReadyPressed = false;
			}
			if (base.MissionScreen.SceneLayer.Input.IsHotKeyReleased("AutoDeploy") && this._dataSource.AreHotkeysEnabled && this._isResetPressed)
			{
				UISoundsHelper.PlayUISound("event:/ui/default");
				this._dataSource.ExecuteAutoDeploy();
			}
			if (base.MissionScreen.SceneLayer.Input.IsHotKeyReleased("Confirm") && this._dataSource.AreHotkeysEnabled && this._dataSource.CanStartMission && this._isReadyPressed)
			{
				UISoundsHelper.PlayUISound("event:/ui/default");
				this._dataSource.ExecuteBeginMission();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006850 File Offset: 0x00004A50
		private void HandleLayerFocus()
		{
			bool flag = this._dataSource.HasSelectedHero || this._dataSource.HasSelectedShip;
			if (this._gauntletLayer.IsFocusLayer && !flag)
			{
				base.MissionScreen.SetDisplayDialog(false);
				this._gauntletLayer.IsFocusLayer = false;
				ScreenManager.TryLoseFocus(this._gauntletLayer);
				return;
			}
			if (!this._gauntletLayer.IsFocusLayer && flag)
			{
				base.MissionScreen.SetDisplayDialog(true);
				this._gauntletLayer.IsFocusLayer = true;
				ScreenManager.TrySetFocus(this._gauntletLayer);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000068E4 File Offset: 0x00004AE4
		private void UpdateFormationPositions()
		{
			if (this._dataSource.IsAssignmentDirty)
			{
				return;
			}
			for (int i = 0; i < this._dataSource.AllFormations.Count; i++)
			{
				this.UpdateFormationPosition(this._dataSource.AllFormations[i]);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00006934 File Offset: 0x00004B34
		private void UpdateFormationPosition(NavalOrderOfBattleFormationItemVM formation)
		{
			if (!formation.HasShip)
			{
				return;
			}
			MissionShip missionShip = formation.Ship.MissionShip;
			if (missionShip == null)
			{
				return;
			}
			Vec3 vec = missionShip.GlobalFrame.origin + Vec3.Up * 3f;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(base.MissionScreen.CombatCamera, vec, ref num, ref num2, ref num3);
			formation.ScreenPosition = new Vec2(num, num2 - 50f);
			formation.WSign = MathF.Sign(num3);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000069C8 File Offset: 0x00004BC8
		public override bool OnEscape()
		{
			bool flag = false;
			if (this._isActive)
			{
				bool flag2 = false;
				if (this._orderUIHandler != null && this._orderUIHandler.IsOrderMenuActive)
				{
					flag2 = this._orderUIHandler.IsAnyOrderSetActive;
					flag = this._orderUIHandler.OnEscape();
				}
				if (!flag2)
				{
					flag = (this._dataSource.OnEscape() || flag);
				}
			}
			return flag;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006A20 File Offset: 0x00004C20
		public override void OnMissionScreenFinalize()
		{
			this.DestroyView();
			base.OnMissionScreenFinalize();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006A2E File Offset: 0x00004C2E
		public override bool IsOpeningEscapeMenuOnFocusChangeAllowed()
		{
			return !this._isActive;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006A39 File Offset: 0x00004C39
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 0f;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00006A5E File Offset: 0x00004C5E
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 1f;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006A84 File Offset: 0x00004C84
		private void InitializeView()
		{
			this._gauntletLayer = new GauntletLayer("NavalOrderOfBattle", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("NavalOrderOfBattle", this._dataSource);
			this._orderOfBattleSpriteCategory = UIResourceManager.LoadSpriteCategory("ui_order_of_battle");
			base.MissionScreen.SceneLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("OrderOfBattleHotKeyCategory"));
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("OrderOfBattleHotKeyCategory"));
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006B1C File Offset: 0x00004D1C
		private void DestroyView()
		{
			if (this._gauntletLayer == null && this._dataSource == null)
			{
				return;
			}
			if (this._isActive)
			{
				ManagedOptions.SetConfig(34, this._cachedOrderTypeSetting);
			}
			this._isActive = false;
			base.MissionScreen.SetDisplayDialog(false);
			this._dataSource.OnFinalize();
			this._dataSource = null;
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer = null;
			this._orderOfBattleSpriteCategory.Unload();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00006B98 File Offset: 0x00004D98
		private void OnFormationSelected(NavalOrderOfBattleFormationItemVM selectedFormation)
		{
			this.SelectFormationAtIndex(selectedFormation.Formation.Index);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00006BAB File Offset: 0x00004DAB
		private void SelectFormationAtIndex(int index)
		{
			MissionGauntletNavalOrderUIHandler orderUIHandler = this._orderUIHandler;
			if (orderUIHandler == null)
			{
				return;
			}
			orderUIHandler.SelectFormationAtIndex(index);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00006BBE File Offset: 0x00004DBE
		private void DeselectFormationAtIndex(int index)
		{
			MissionGauntletNavalOrderUIHandler orderUIHandler = this._orderUIHandler;
			if (orderUIHandler == null)
			{
				return;
			}
			orderUIHandler.DeselectFormationAtIndex(index);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00006BD1 File Offset: 0x00004DD1
		private void ClearFormationSelection()
		{
			MissionGauntletNavalOrderUIHandler orderUIHandler = this._orderUIHandler;
			if (orderUIHandler == null)
			{
				return;
			}
			orderUIHandler.ClearFormationSelection();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00006BE3 File Offset: 0x00004DE3
		private void OnAutoDeploy()
		{
			this._orderUIHandler.OnAutoDeploy();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00006BF0 File Offset: 0x00004DF0
		private void OnBeginMission()
		{
			this._orderUIHandler.OnFiltersSet(this._dataSource.CurrentFilterConfiguration);
			this._orderUIHandler.OnClassesSet(this._dataSource.CurrentClassConfiguration);
			this._orderUIHandler.OnBeginMission();
		}

		// Token: 0x04000046 RID: 70
		private NavalOrderOfBattleVM _dataSource;

		// Token: 0x04000047 RID: 71
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000048 RID: 72
		private SpriteCategory _orderOfBattleSpriteCategory;

		// Token: 0x04000049 RID: 73
		private MissionGauntletNavalOrderUIHandler _orderUIHandler;

		// Token: 0x0400004A RID: 74
		private NavalDeploymentMissionController _navalDeploymentController;

		// Token: 0x0400004B RID: 75
		private bool _isActive;

		// Token: 0x0400004C RID: 76
		private bool _wereHotkeysEnabledLastFrame;

		// Token: 0x0400004D RID: 77
		private bool _isResetPressed;

		// Token: 0x0400004E RID: 78
		private bool _isReadyPressed;

		// Token: 0x0400004F RID: 79
		private float _cachedOrderTypeSetting;
	}
}
