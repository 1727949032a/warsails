using System;
using System.Numerics;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipInput;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Engine.Screens;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x0200001D RID: 29
	[OverrideView(typeof(MissionShipControlView))]
	public class MissionGauntletShipControlView : MissionShipControlView
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00008113 File Offset: 0x00006313
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000811B File Offset: 0x0000631B
		public MissionGauntletShipControlView.ShipControlFeatureFlags SuspendedFeatures { get; private set; }

		// Token: 0x060000C1 RID: 193 RVA: 0x00008124 File Offset: 0x00006324
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new MissionShipControlVM(base.Mission.GetMissionBehavior<MissionGauntletAgentStatus>());
			this._gauntletLayer = new GauntletLayer("MissionShipControl", 10, false);
			this._gauntletLayer.LoadMovie("MissionShipControl", this._dataSource);
			this._orderUIHandler = base.Mission.GetMissionBehavior<MissionGauntletSingleplayerOrderUIHandler>();
			this._shipHighlightView = base.Mission.GetMissionBehavior<NavalMissionShipHighlightView>();
			this._crosshairView = base.Mission.GetMissionBehavior<MissionGauntletCrosshair>();
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(false, 0);
			if (!base.MissionScreen.SceneLayer.Input.IsCategoryRegistered(HotKeyManager.GetCategory("NavalShipControlsHotKeyCategory")))
			{
				base.MissionScreen.SceneLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("NavalShipControlsHotKeyCategory"));
			}
			base.MissionScreen.AddLayer(this._gauntletLayer);
			this.SetControlKeys();
			ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000821F File Offset: 0x0000641F
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			this._dataSource.OnFinalize();
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._dataSource = null;
			this._gauntletLayer = null;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00008251 File Offset: 0x00006451
		protected override void OnCreateView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00008267 File Offset: 0x00006467
		protected override void OnDestroyView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000827D File Offset: 0x0000647D
		public void SuspendFeature(MissionGauntletShipControlView.ShipControlFeatureFlags feature)
		{
			this.SuspendedFeatures |= feature;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000828D File Offset: 0x0000648D
		protected override void OnSuspendView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000082A3 File Offset: 0x000064A3
		protected override void OnResumeView()
		{
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000082B9 File Offset: 0x000064B9
		public void ResumeFeature(MissionGauntletShipControlView.ShipControlFeatureFlags feature)
		{
			this.SuspendedFeatures &= ~feature;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000082CA File Offset: 0x000064CA
		public bool IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags feature)
		{
			return (this.SuspendedFeatures & feature) > (MissionGauntletShipControlView.ShipControlFeatureFlags)0;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000082D7 File Offset: 0x000064D7
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 0f;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000082FC File Offset: 0x000064FC
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			if (this._gauntletLayer != null)
			{
				this._gauntletLayer.UIContext.ContextAlpha = 1f;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00008324 File Offset: 0x00006524
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			MissionShip playerControlledShip = this._playerControlledShip;
			NavalShipsLogic navalShipsLogic = this.NavalShipsLogic;
			this._playerControlledShip = ((navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null);
			if (this._dataSource != null)
			{
				this._dataSource.IsControllingShip = (this._playerControlledShip != null);
			}
			if (this._playerControlledShip != null)
			{
				this._isAnyBridgeActive = this._playerControlledShip.GetIsAnyBridgeActive();
				this._isAnyEnemyShipConnected = this._playerControlledShip.GetIsConnectedToEnemy();
				this.RefreshControlKeys();
				this.UpdateFocusedShip(dt);
				this.UpdateShipValues(dt);
				this.TickInput();
			}
			else
			{
				this._playerControlledShipHasHybridSails = false;
				MissionShipControlVM dataSource = this._dataSource;
				if (dataSource != null)
				{
					dataSource.UpdateSelectShipInteraction(false);
				}
				MissionShipControlVM dataSource2 = this._dataSource;
				if (dataSource2 != null)
				{
					dataSource2.UpdateAttemptBoardingInteraction(false, false);
				}
				this.UpdateFocusedShip(dt);
				if (playerControlledShip != null && this.IsAimingWithRangedWeapon)
				{
					this.IsAimingWithRangedWeapon = false;
					playerControlledShip.OnSetRangedWeaponControlMode(false);
				}
				this.TickInput();
			}
			if (this._dataSource != null)
			{
				this._dataSource.IsUsingBallista = base.IsAimingWithRangedWeaponAndAllowed;
				if (base.IsAimingWithRangedWeaponAndAllowed)
				{
					MissionShipControlVM dataSource3 = this._dataSource;
					MissionShip playerControlledShip2 = this._playerControlledShip;
					dataSource3.BallistaAmmoCount = ((((playerControlledShip2 != null) ? playerControlledShip2.ShipSiegeWeapon : null) != null && !this._playerControlledShip.ShipSiegeWeapon.IsDisabled && !this._playerControlledShip.ShipSiegeWeapon.IsDeactivated) ? this._playerControlledShip.ShipSiegeWeapon.AmmoCount : 0);
					this._dataSource.IsAmmoCountWarned = (this._dataSource.BallistaAmmoCount <= 3);
				}
				MissionShipControlVM dataSource4 = this._dataSource;
				MissionShip playerControlledShip3 = this._playerControlledShip;
				dataSource4.IsCutLooseOrderActive = (playerControlledShip3 != null && playerControlledShip3.ShipOrder.GetIsCuttingLoose() && this._isAnyBridgeActive);
				MissionShipControlVM dataSource5 = this._dataSource;
				MissionShip playerControlledShip4 = this._playerControlledShip;
				dataSource5.IsAttemptBoardingOrderActive = (playerControlledShip4 != null && playerControlledShip4.ShipOrder.GetIsAttemptingBoarding());
			}
			if (playerControlledShip != this._playerControlledShip)
			{
				if (this._playerControlledShip != null)
				{
					MissionGauntletCrosshair crosshairView = this._crosshairView;
					if (crosshairView == null)
					{
						return;
					}
					crosshairView.SuspendView();
					return;
				}
				else
				{
					MissionGauntletCrosshair crosshairView2 = this._crosshairView;
					if (crosshairView2 == null)
					{
						return;
					}
					crosshairView2.ResumeView();
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00008524 File Offset: 0x00006724
		private void UpdateHitPoints()
		{
			if (this._dataSource == null)
			{
				return;
			}
			if (this._playerControlledShip == null)
			{
				this._dataSource.ShipHitPoints.IsRelevant = false;
				this._dataSource.SailHitPoints.IsRelevant = false;
				this._dataSource.FireHitPoints.IsRelevant = false;
				return;
			}
			this._dataSource.ShipHitPoints.IsRelevant = true;
			this._dataSource.SailHitPoints.IsRelevant = true;
			this._dataSource.FireHitPoints.IsRelevant = true;
			this._dataSource.ShipHitPoints.ActiveHitPoints = MathF.Round(this._playerControlledShip.HitPoints);
			this._dataSource.ShipHitPoints.MaxHitPoints = MathF.Round(this._playerControlledShip.MaxHealth);
			this._dataSource.SailHitPoints.ActiveHitPoints = MathF.Round(this._playerControlledShip.SailHitPoints);
			this._dataSource.SailHitPoints.MaxHitPoints = MathF.Round(this._playerControlledShip.MaxSailHitPoints);
			this._dataSource.FireHitPoints.ActiveHitPoints = MathF.Round(this._playerControlledShip.FireHitPoints);
			this._dataSource.FireHitPoints.MaxHitPoints = MathF.Round(this._playerControlledShip.MaxFireHealth);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00008669 File Offset: 0x00006869
		public override void OnPreDisplayMissionTick(float dt)
		{
			base.OnPreDisplayMissionTick(dt);
			if (this._playerControlledShip != null)
			{
				base.Mission.CameraIsFirstPerson = false;
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00008688 File Offset: 0x00006888
		private void TickInput()
		{
			if (this._playerControlledShip == null)
			{
				Agent main = Agent.Main;
				MissionShip missionShip;
				if (main == null)
				{
					missionShip = null;
				}
				else
				{
					AgentNavalComponent component = main.GetComponent<AgentNavalComponent>();
					missionShip = ((component != null) ? component.FormationShip : null);
				}
				MissionShip missionShip2 = missionShip;
				bool flag = missionShip2 != null && missionShip2.IsAgentUsingSiegeWeapon(base.Mission.MainAgent);
				if (flag != this.IsAimingWithRangedWeapon)
				{
					this.IsAimingWithRangedWeapon = flag;
					if (missionShip2 != null)
					{
						missionShip2.OnSetRangedWeaponControlMode(this.IsAimingWithRangedWeapon);
					}
				}
			}
			MissionScreen missionScreen = base.MissionScreen;
			InputContext inputContext;
			if (missionScreen == null)
			{
				inputContext = null;
			}
			else
			{
				SceneLayer sceneLayer = missionScreen.SceneLayer;
				inputContext = ((sceneLayer != null) ? sceneLayer.Input : null);
			}
			InputContext inputContext2 = inputContext;
			if (inputContext2 != null && this._playerControlledShip != null && !base.MissionScreen.IsPhotoModeEnabled && !base.IsDisplayingADialog)
			{
				if (inputContext2.IsHotKeyReleased("ToggleOarsmen") && this.GetCanToggleOarsmen())
				{
					int num = (this._playerControlledShip.ShipOrder.OarsmenLevel + 2) % 3;
					this._playerControlledShip.ShipOrder.SetOrderOarsmenLevel(num);
					TextObject textObject = null;
					if (num == 0)
					{
						textObject = new TextObject("{=RtRNkfMA}Stop using the oars!", null);
					}
					else if (num == 1)
					{
						textObject = new TextObject("{=a7CzRLXb}Use oars in half power!", null);
					}
					else if (num == 2)
					{
						textObject = new TextObject("{=RKthVuaC}Use oars in full power!", null);
					}
					if (textObject != null)
					{
						this.DisplayCommandForSelectedFormations(textObject);
					}
				}
				if (!base.MissionScreen.IsCheatGhostMode && inputContext2.IsHotKeyReleased("ToggleSail") && this.GetCanToggleSail())
				{
					if (this.SailControl.IsMax())
					{
						this.SailControl = this.SailControl.Min(this._playerControlledShipHasHybridSails);
					}
					else
					{
						this.SailControl = this.SailControl.Raise(this._playerControlledShipHasHybridSails);
					}
					switch (this.SailControl)
					{
					case SailInput.Raised:
						this.DisplayCommandForSelectedFormations(new TextObject("{=kWfyfiVA}Furl sails!", null));
						break;
					case SailInput.SquareSailsRaised:
						this.DisplayCommandForSelectedFormations(new TextObject("{=kGtL9Kea}Furl square sails!", null));
						break;
					case SailInput.Full:
						this.DisplayCommandForSelectedFormations(new TextObject("{=75VaP7bL}Open sails!", null));
						break;
					}
				}
				if (inputContext2.IsHotKeyReleased("CutLoose") && this.GetCanCutLoose() && !this.GetIsCutLooseTemporarilyBlocked())
				{
					this._playerControlledShip.ShipOrder.SetCutLoose(true);
					this.DisplayCommandForSelectedFormations(new TextObject("{=siE18G0C}Cut loose!", null));
				}
				if (inputContext2.IsHotKeyReleased("ChangeCamera") && this.GetCanChangeCamera())
				{
					base.ActiveCameraMode = (base.ActiveCameraMode + 1) % MissionShipControlView.CameraModes.NumPositions;
				}
				if (inputContext2.IsHotKeyReleased("SelectShip") && this.GetCanSelectShip())
				{
					Formation formation = this._focusedShip.Formation;
					int num2 = (formation != null) ? formation.Index : -1;
					if (num2 >= 0)
					{
						this._orderUIHandler.SelectFormationAtIndex(num2);
					}
				}
				if (inputContext2.IsHotKeyReleased("AttemptBoarding") && this.GetCanAttemptBoarding() && !this.GetIsAttemptBoardingTemporarilyBlocked())
				{
					this._playerControlledShip.ShipOrder.SetBoardingTargetShip(this._focusedShip);
					this.DisplayCommandForSelectedFormations(new TextObject("{=6lRn6azK}Attempt boarding!", null));
				}
				if (inputContext2.IsHotKeyReleased("ToggleRangedWeaponDirectOrderMode") && this.GetCanToggleRangedWeaponOrderMode())
				{
					this.IsAimingWithRangedWeapon = !this.IsAimingWithRangedWeapon;
					this._playerControlledShip.OnSetRangedWeaponControlMode(this.IsAimingWithRangedWeapon);
				}
				if (inputContext2.IsHotKeyReleased("ShootBallista") && this.GetCanShootBallista())
				{
					this._playerControlledShip.ShootBallista();
				}
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000089BC File Offset: 0x00006BBC
		private void DisplayCommandForSelectedFormations(TextObject command)
		{
			TextObject textObject = new TextObject("{=ApD0xQXT}{STR1}: {STR2}", null);
			string text = "STR1";
			MissionShip playerControlledShip = this._playerControlledShip;
			TextObject textObject2;
			if (playerControlledShip == null)
			{
				textObject2 = null;
			}
			else
			{
				IShipOrigin shipOrigin = playerControlledShip.ShipOrigin;
				textObject2 = ((shipOrigin != null) ? shipOrigin.Name : null);
			}
			textObject.SetTextVariable(text, textObject2 ?? new TextObject("{=wXCM8BnW}Crew", null));
			textObject.SetTextVariable("STR2", command);
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00008A2C File Offset: 0x00006C2C
		private void UpdateFocusedShip(float dt)
		{
			if (base.Mission.Scene == null || this._playerControlledShip == null || base.IsDisplayingADialog || MBCommon.IsPaused || this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ShipFocus))
			{
				MissionShipControlVM dataSource = this._dataSource;
				if (dataSource != null)
				{
					dataSource.SetTargetedShip(null, -5000f, -5000f, -1f);
				}
				this.SetFocusedShip(null);
				return;
			}
			float enemyFocusDistance = 100f;
			float friendlyFocusDistance = 350f;
			MatrixFrame lastFinalRenderCameraFrame = base.Mission.Scene.LastFinalRenderCameraFrame;
			Vec2 screenCenter = Screen.RealScreenResolution * 0.5f;
			float maxValue = float.MaxValue;
			float horizontalFocusRange = Screen.RealScreenResolutionWidth / 6f;
			float verticalFocusRange = Screen.RealScreenResolutionHeight / 6f;
			MissionShip missionShip = null;
			Vec3 globalPosition = this._playerControlledShip.GameEntity.GlobalPosition;
			Vec3 zero = Vec3.Zero;
			for (int i = 0; i < this.NavalShipsLogic.AllShips.Count; i++)
			{
				bool flag;
				this.CheckFocusableShip(this.NavalShipsLogic.AllShips[i], globalPosition, enemyFocusDistance, friendlyFocusDistance, lastFinalRenderCameraFrame, screenCenter, ref zero, ref maxValue, horizontalFocusRange, verticalFocusRange, ref missionShip, out flag);
				if (flag)
				{
					break;
				}
			}
			this.SetFocusedShip(missionShip);
			if (this._dataSource != null)
			{
				this._dataSource.SetTargetedShip(missionShip, zero.x, zero.y - 110f, zero.z);
				this._dataSource.TargetedShipHasAction = (this.GetCanAttemptBoarding() || this.GetCanSelectShip());
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00008BA4 File Offset: 0x00006DA4
		private void CheckFocusableShip(MissionShip focusableShip, Vec3 playerShipPosition, float enemyFocusDistance, float friendlyFocusDistance, MatrixFrame cameraFrame, Vec2 screenCenter, ref Vec3 hitScreenPosition, ref float closestDistance, float horizontalFocusRange, float verticalFocusRange, ref MissionShip closestShip, out bool directHitFound)
		{
			directHitFound = false;
			if (focusableShip.IsDisabled || focusableShip.IsSinking || focusableShip == this._playerControlledShip)
			{
				return;
			}
			Vec3 globalPosition = focusableShip.GameEntity.GlobalPosition;
			if (focusableShip.BattleSide == base.Mission.PlayerEnemyTeam.Side && globalPosition.Distance(playerShipPosition) > enemyFocusDistance)
			{
				return;
			}
			if (focusableShip.BattleSide == base.Mission.PlayerTeam.Side && globalPosition.Distance(playerShipPosition) > friendlyFocusDistance)
			{
				return;
			}
			Vec3 shipFocusPosition = this.GetShipFocusPosition(focusableShip);
			float num = -5000f;
			float num2 = -5000f;
			float num3 = -5000f;
			MBWindowManager.WorldToScreenInsideUsableArea(base.MissionScreen.CombatCamera, shipFocusPosition, ref num, ref num2, ref num3);
			float num4 = 0f;
			if (focusableShip.GameEntity.RayHitEntity(cameraFrame.origin, -cameraFrame.rotation.u, 1000f, ref num4))
			{
				hitScreenPosition = new Vec3(num, num2, num3, -1f);
				closestShip = focusableShip;
				directHitFound = true;
				return;
			}
			Vec2 vec;
			vec..ctor(num, num2);
			float num5 = vec.Distance(screenCenter);
			if (num3 > 0f && num5 < closestDistance && MathF.Abs(screenCenter.X - vec.X) < horizontalFocusRange && MathF.Abs(screenCenter.Y - vec.Y) < verticalFocusRange)
			{
				closestShip = focusableShip;
				closestDistance = num5;
				hitScreenPosition = new Vec3(num, num2, num3, -1f);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00008D22 File Offset: 0x00006F22
		private void SetFocusedShip(MissionShip ship)
		{
			this._focusedShip = ship;
			NavalMissionShipHighlightView shipHighlightView = this._shipHighlightView;
			if (shipHighlightView == null)
			{
				return;
			}
			shipHighlightView.OnShipFocused(ship);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00008D3C File Offset: 0x00006F3C
		private Vec3 GetShipFocusPosition(MissionShip ship)
		{
			return ship.GameEntity.GlobalPosition + Vec3.Up * 3f;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00008D6C File Offset: 0x00006F6C
		private void UpdateShipValues(float dt)
		{
			if (this._playerControlledShip == null || base.Mission.Scene == null || this._dataSource == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			bool flag4 = true;
			foreach (MissionSail missionSail in this._playerControlledShip.Sails)
			{
				if (missionSail.SailObject.Type == 1)
				{
					flag = true;
					if (missionSail.TargetSailSetting <= 0f)
					{
						flag4 = false;
					}
				}
				else if (missionSail.SailObject.Type == null)
				{
					flag2 = true;
					if (missionSail.TargetSailSetting <= 0f)
					{
						flag3 = false;
					}
				}
			}
			this._playerControlledShipHasHybridSails = (flag && flag2);
			if (this._playerControlledShipHasHybridSails)
			{
				if (flag4 && flag3)
				{
					this._dataSource.SetSailState(SailInput.Full);
				}
				else if (!flag4 && !flag3)
				{
					this._dataSource.SetSailState(SailInput.Raised);
				}
				else
				{
					this._dataSource.SetSailState(SailInput.SquareSailsRaised);
				}
			}
			else if (flag)
			{
				if (flag4)
				{
					this._dataSource.SetSailState(SailInput.Full);
				}
				else
				{
					this._dataSource.SetSailState(SailInput.Raised);
				}
			}
			else if (flag3)
			{
				this._dataSource.SetSailState(SailInput.Full);
			}
			else
			{
				this._dataSource.SetSailState(SailInput.Raised);
			}
			this._dataSource.SetOarsmanLevel(this._playerControlledShip.ShipOrder.OarsmenLevel);
			this._dataSource.SetSailType(flag, flag2);
			Vec2 to = base.Mission.Scene.GetGlobalWindStrengthVector().Normalized();
			Vec2 from = this._playerControlledShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			this._dataSource.ProjectedWindDirection = MissionGauntletShipControlView.GetProjection(from, to).Normalized();
			this.UpdateHitPoints();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00008F44 File Offset: 0x00007144
		private static Vec2 GetProjection(Vec2 from, Vec2 to)
		{
			Vec2 vec = from.Normalized();
			Vec2 vec2;
			vec2..ctor(-vec.y, vec.x);
			return new Vector2(Vec2.DotProduct(to, vec), Vec2.DotProduct(to, vec2));
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00008F88 File Offset: 0x00007188
		private void SetControlKeys()
		{
			GameKeyContext category = HotKeyManager.GetCategory("NavalShipControlsHotKeyCategory");
			this._dataSource.SetChangeCameraKey(category.GetHotKey("ChangeCamera"));
			this._dataSource.SetCutLooseKey(category.GetHotKey("CutLoose"));
			this._dataSource.SetToggleOarsmenKey(category.GetHotKey("ToggleOarsmen"));
			this._dataSource.SetToggleSailKey(category.GetHotKey("ToggleSail"));
			this._dataSource.SetToggleBallistaKey(category.GetHotKey("ToggleRangedWeaponDirectOrderMode"));
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00009010 File Offset: 0x00007210
		private void RefreshControlKeys()
		{
			if (this._dataSource == null)
			{
				return;
			}
			if (base.IsDisplayingADialog)
			{
				this._dataSource.ChangeCameraKey.IsVisible = false;
				this._dataSource.CutLooseKey.IsVisible = false;
				this._dataSource.ToggleOarsmenKey.IsVisible = false;
				this._dataSource.ToggleSailKey.IsVisible = false;
				this._dataSource.ToggleBallistaKey.IsVisible = false;
				this._dataSource.UpdateSelectShipInteraction(false);
				this._dataSource.UpdateAttemptBoardingInteraction(false, false);
				return;
			}
			this._dataSource.ChangeCameraKey.IsVisible = this.GetCanChangeCamera();
			this._dataSource.CutLooseKey.IsVisible = this.GetCanCutLoose();
			this._dataSource.CutLooseKey.IsDisabled = this.GetIsCutLooseTemporarilyBlocked();
			this._dataSource.ToggleOarsmenKey.IsVisible = this.GetCanToggleOarsmen();
			this._dataSource.ToggleSailKey.IsVisible = this.GetCanToggleSail();
			this._dataSource.ToggleBallistaKey.IsVisible = this.GetCanToggleRangedWeaponOrderMode();
			this._dataSource.UpdateSelectShipInteraction(this.GetCanSelectShip());
			this._dataSource.UpdateAttemptBoardingInteraction(this.GetCanAttemptBoarding(), this.GetIsAttemptBoardingTemporarilyBlocked());
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000914C File Offset: 0x0000734C
		private bool GetCanAttemptBoarding()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.AttemptBoarding) && (this._focusedShip != null && !this._focusedShip.IsConnectionPermanentlyBlocked() && this._focusedShip.ShipOrder.IsBoardingAvailable && !this._playerControlledShip.GetIsThereActiveBridgeTo(this._focusedShip) && this._focusedShip.GameEntity.GlobalPosition.Distance(this._playerControlledShip.GameEntity.GlobalPosition) <= 50f) && !base.IsAimingWithRangedWeaponAndAllowed;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000091DE File Offset: 0x000073DE
		private bool GetIsAttemptBoardingTemporarilyBlocked()
		{
			MissionShip focusedShip = this._focusedShip;
			return focusedShip != null && focusedShip.IsConnectionBlocked();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000091F1 File Offset: 0x000073F1
		private bool GetCanChangeCamera()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ChangeCamera) && !base.IsAimingWithRangedWeaponAndAllowed;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000920B File Offset: 0x0000740B
		private bool GetCanCutLoose()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.CutLoose) && this._isAnyBridgeActive;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000921F File Offset: 0x0000741F
		private bool GetIsCutLooseTemporarilyBlocked()
		{
			return this._playerControlledShip.ShipOrder.GetIsCuttingLoose() || this._playerControlledShip.IsDisconnectionBlocked();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00009240 File Offset: 0x00007440
		private bool GetCanSelectShip()
		{
			if (this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ShipSelection))
			{
				return false;
			}
			if (this._orderUIHandler != null && this._focusedShip != null && this._focusedShip.Formation != null && this._focusedShip.Formation.CountOfUnits > 0)
			{
				Team team = this._focusedShip.Team;
				if (team != null && team.IsPlayerTeam && this._focusedShip.Formation.PlayerOwner == Agent.Main && this._focusedShip.GameEntity.GlobalPosition.Distance(this._playerControlledShip.GameEntity.GlobalPosition) <= 300f)
				{
					return !base.IsAimingWithRangedWeaponAndAllowed;
				}
			}
			return false;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00009301 File Offset: 0x00007501
		private bool GetCanToggleOarsmen()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ToggleOarsmen) && !this._isAnyEnemyShipConnected && !this._playerControlledShip.ShipOrder.IsOarsmenLevelLocked();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000932B File Offset: 0x0000752B
		private bool GetCanToggleSail()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ToggleSails) && !this._isAnyBridgeActive && this._playerControlledShip.ShipSailState == MissionShip.SailState.Intact;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00009354 File Offset: 0x00007554
		private bool GetCanToggleRangedWeaponOrderMode()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.BallistaOrder) && (this._playerControlledShip.ShipSiegeWeapon != null && !this._playerControlledShip.ShipSiegeWeapon.IsDisabled && !this._playerControlledShip.ShipSiegeWeapon.IsDeactivated) && base.IsAimingWithRangedWeaponAllowed;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000093A6 File Offset: 0x000075A6
		private bool GetCanShootBallista()
		{
			return !this.IsFeatureSuspended(MissionGauntletShipControlView.ShipControlFeatureFlags.ShootBallista) && (base.IsAimingWithRangedWeaponAndAllowed && this._playerControlledShip.ShipSiegeWeapon != null) && this._playerControlledShip.ShipSiegeWeapon.UserCountNotInStruckAction > 0;
		}

		// Token: 0x04000067 RID: 103
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000068 RID: 104
		private MissionShipControlVM _dataSource;

		// Token: 0x04000069 RID: 105
		private MissionGauntletSingleplayerOrderUIHandler _orderUIHandler;

		// Token: 0x0400006A RID: 106
		private MissionGauntletCrosshair _crosshairView;

		// Token: 0x0400006B RID: 107
		private NavalMissionShipHighlightView _shipHighlightView;

		// Token: 0x0400006C RID: 108
		private MissionShip _playerControlledShip;

		// Token: 0x0400006D RID: 109
		private MissionShip _focusedShip;

		// Token: 0x0400006E RID: 110
		private bool _playerControlledShipHasHybridSails;

		// Token: 0x0400006F RID: 111
		private bool _isAnyBridgeActive;

		// Token: 0x04000070 RID: 112
		private bool _isAnyEnemyShipConnected;

		// Token: 0x04000071 RID: 113
		private const float AttemptBoardingDistance = 50f;

		// Token: 0x04000072 RID: 114
		private const float SelectShipDistance = 300f;

		// Token: 0x02000032 RID: 50
		[Flags]
		public enum ShipControlFeatureFlags
		{
			// Token: 0x040000AE RID: 174
			ShipFocus = 1,
			// Token: 0x040000AF RID: 175
			ShipSelection = 2,
			// Token: 0x040000B0 RID: 176
			AttemptBoarding = 4,
			// Token: 0x040000B1 RID: 177
			ToggleOarsmen = 8,
			// Token: 0x040000B2 RID: 178
			ToggleSails = 16,
			// Token: 0x040000B3 RID: 179
			CutLoose = 32,
			// Token: 0x040000B4 RID: 180
			BallistaOrder = 64,
			// Token: 0x040000B5 RID: 181
			ShootBallista = 128,
			// Token: 0x040000B6 RID: 182
			ChangeCamera = 256
		}
	}
}
