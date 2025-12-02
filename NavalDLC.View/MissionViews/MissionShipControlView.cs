using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.SiegeWeapon;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x02000018 RID: 24
	public class MissionShipControlView : MissionBattleUIBaseView
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005E6F File Offset: 0x0000406F
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005E77 File Offset: 0x00004077
		public MissionShipControlView.CameraModes ActiveCameraMode { get; protected set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005E80 File Offset: 0x00004080
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005E88 File Offset: 0x00004088
		public ShipControllerMachine ControllerMachine { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00005E91 File Offset: 0x00004091
		protected bool IsAimingWithRangedWeaponAndAllowed
		{
			get
			{
				return this.IsAimingWithRangedWeapon && this.IsAimingWithRangedWeaponAllowed;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005EA3 File Offset: 0x000040A3
		protected bool IsAimingWithRangedWeaponAllowed
		{
			get
			{
				return !base.Mission.IsOrderMenuOpen && !this._wasOrderMenuOpenLastFrame;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00005EBD File Offset: 0x000040BD
		protected bool IsDisplayingADialog
		{
			get
			{
				MissionScreen missionScreen = base.MissionScreen;
				if (missionScreen == null || !missionScreen.GetDisplayDialog())
				{
					MissionScreen missionScreen2 = base.MissionScreen;
					if (missionScreen2 == null || !missionScreen2.IsRadialMenuActive)
					{
						Mission mission = base.Mission;
						return mission != null && mission.IsOrderMenuOpen;
					}
				}
				return true;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005EFA File Offset: 0x000040FA
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00005F02 File Offset: 0x00004102
		private protected RangedSiegeWeapon RangedSiegeWeapon { protected get; private set; }

		// Token: 0x060000B0 RID: 176 RVA: 0x00005F0B File Offset: 0x0000410B
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this.NavalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005F23 File Offset: 0x00004123
		public override void OnPreMissionTick(float dt)
		{
			base.OnPreMissionTick(dt);
			this.HandleShipControls(dt);
			this.HandleShipCamera(dt);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005F3C File Offset: 0x0000413C
		public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			StandingPoint standingPoint;
			ShipControllerMachine shipControllerMachine;
			if (userAgent.IsMainAgent && (standingPoint = (usedObject as StandingPoint)) != null && (shipControllerMachine = (MissionShipControlView.GetUsableMachineFromPoint(standingPoint) as ShipControllerMachine)) != null && shipControllerMachine.AttachedShip.AnyActiveFormationTroopOnShip)
			{
				this.ControllerMachine = shipControllerMachine;
				RangedSiegeWeapon firstScriptInFamilyDescending = MBExtensions.GetFirstScriptInFamilyDescending<RangedSiegeWeapon>(shipControllerMachine.GameEntity.Root);
				if (firstScriptInFamilyDescending != null)
				{
					this.RangedSiegeWeapon = firstScriptInFamilyDescending;
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005F9C File Offset: 0x0000419C
		public override void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			StandingPoint standingPoint;
			if (userAgent.IsPlayerControlled && (standingPoint = (usedObject as StandingPoint)) != null && MissionShipControlView.GetUsableMachineFromPoint(standingPoint) is ShipControllerMachine)
			{
				RangedSiegeWeapon rangedSiegeWeapon = this.RangedSiegeWeapon;
				if (rangedSiegeWeapon != null)
				{
					rangedSiegeWeapon.SetPlayerForceUse(false);
				}
				this.ControllerMachine = null;
				this.RangedSiegeWeapon = null;
				base.Mission.SetListenerAndAttenuationPosBlendFactor(0f);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005FF8 File Offset: 0x000041F8
		private static UsableMachine GetUsableMachineFromPoint(StandingPoint standingPoint)
		{
			WeakGameEntity weakGameEntity = standingPoint.GameEntity;
			while (weakGameEntity.IsValid && !weakGameEntity.HasScriptOfType<UsableMachine>())
			{
				weakGameEntity = weakGameEntity.Parent;
			}
			if (weakGameEntity.IsValid)
			{
				UsableMachine firstScriptOfType = weakGameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType != null)
				{
					return firstScriptOfType;
				}
			}
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006040 File Offset: 0x00004240
		private void TickRowerInput(Vec2 inputVec, out RowerLongitudinalInput longitudinalRowerControl, out RowerLongitudinalInput longitudinalControlDoubleTap, out RowerLateralInput lateralRowerControl)
		{
			int num = 0;
			int num2 = 0;
			if (inputVec.LengthSquared > 0f)
			{
				inputVec.Normalize();
				float num3 = MBMath.ToDegrees(inputVec.RotationInRadians);
				bool flag = false;
				if (num3 < 0f)
				{
					flag = true;
					num3 = -num3;
				}
				if (num3 <= 22.5f)
				{
					num = 1;
				}
				else if (num3 <= 67.5f)
				{
					num = 1;
					num2 = 1;
				}
				else if (num3 <= 112.5f)
				{
					num2 = 1;
				}
				else if (num3 < 157.5f)
				{
					num = -1;
					num2 = 1;
				}
				else
				{
					num = -1;
				}
				if (flag)
				{
					num2 = -num2;
				}
			}
			bool flag2 = num == 1 && this._lastAccelerationAxisInput == 1;
			bool flag3 = num == -1 && this._lastAccelerationAxisInput == -1;
			this._lastAccelerationAxisInput = num;
			bool flag4 = false;
			bool flag5 = false;
			longitudinalRowerControl = RowerLongitudinalInput.None;
			longitudinalControlDoubleTap = RowerLongitudinalInput.None;
			if (num == 1)
			{
				longitudinalRowerControl = RowerLongitudinalInput.Forward;
				if (flag2 && this._lastForwardKeyPressTime + 0.3f > Time.ApplicationTime)
				{
					longitudinalControlDoubleTap = RowerLongitudinalInput.Forward;
					flag4 = true;
				}
			}
			else if (num == -1)
			{
				longitudinalRowerControl = RowerLongitudinalInput.Backward;
				if (flag3 && this._lastBackwardKeyPressTime + 0.3f > Time.ApplicationTime)
				{
					longitudinalControlDoubleTap = RowerLongitudinalInput.Backward;
					flag5 = true;
				}
			}
			lateralRowerControl = RowerLateralInput.None;
			if (num2 == -1)
			{
				lateralRowerControl = RowerLateralInput.Right;
			}
			else if (num2 == 1)
			{
				lateralRowerControl = RowerLateralInput.Left;
			}
			if (!flag4 && flag2)
			{
				this._lastForwardKeyPressTime = Time.ApplicationTime;
			}
			if (!flag5 && flag3)
			{
				this._lastBackwardKeyPressTime = Time.ApplicationTime;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006185 File Offset: 0x00004385
		private float TickRudderInput(Vec2 inputVec)
		{
			return MathF.Min(MathF.Abs(inputVec.x) * 1.4f, 1f) * (float)MathF.Sign(inputVec.x);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000061B0 File Offset: 0x000043B0
		private void HandleShipControls(float dt)
		{
			this._wasOrderMenuOpenLastFrame = base.Mission.IsOrderMenuOpen;
			NavalShipsLogic navalShipsLogic = this.NavalShipsLogic;
			MissionShip missionShip = (navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null;
			if (missionShip != null && missionShip.IsPlayerControlled)
			{
				PlayerShipController playerController = missionShip.PlayerController;
				RowerLongitudinalInput rowerLongitudinal = RowerLongitudinalInput.None;
				RowerLongitudinalInput rowerLongitudinalDoubleTap = RowerLongitudinalInput.None;
				RowerLateralInput rowerLateral = RowerLateralInput.None;
				float rudderLateral = 0f;
				if (!base.MissionScreen.IsCheatGhostMode)
				{
					float gameKeyAxis = base.Input.GetGameKeyAxis("MovementAxisY");
					float gameKeyAxis2 = base.Input.GetGameKeyAxis("MovementAxisX");
					Vec2 vec;
					vec..ctor(gameKeyAxis2, gameKeyAxis);
					if (MathF.Abs(vec.x) <= 0.2f)
					{
						vec.x = 0f;
					}
					if (MathF.Abs(vec.y) <= 0.2f)
					{
						vec.y = 0f;
					}
					this.TickRowerInput(vec, out rowerLongitudinal, out rowerLongitudinalDoubleTap, out rowerLateral);
					rudderLateral = this.TickRudderInput(vec);
				}
				ShipInputRecord shipInputRecord = new ShipInputRecord(rowerLateral, rowerLongitudinal, rowerLongitudinalDoubleTap, rudderLateral, this.SailControl);
				playerController.SetInput(shipInputRecord);
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000062B3 File Offset: 0x000044B3
		public void SetSailInput(SailInput sailInput)
		{
			this.SailControl = sailInput;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000062BC File Offset: 0x000044BC
		public void SetActiveCameraMode(MissionShipControlView.CameraModes mode)
		{
			this.ActiveCameraMode = mode;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000062C8 File Offset: 0x000044C8
		private void HandleShipCamera(float dt)
		{
			if (this.ControllerMachine != null)
			{
				if (this.RangedSiegeWeapon != null)
				{
					if (this.RangedSiegeWeapon.GetComponent<RangedSiegeWeaponView>() == null)
					{
						RangedSiegeWeaponView rangedSiegeWeaponView = new BallistaView();
						rangedSiegeWeaponView.Initialize(this.RangedSiegeWeapon, base.MissionScreen);
						this.RangedSiegeWeapon.AddComponent(rangedSiegeWeaponView);
					}
					this.RangedSiegeWeapon.SetPlayerForceUse(this.IsAimingWithRangedWeaponAndAllowed);
				}
				Agent pilotAgent = this.ControllerMachine.PilotAgent;
				Vec3 vec;
				Vec3 vec2;
				float num;
				switch (this.ActiveCameraMode)
				{
				case MissionShipControlView.CameraModes.Back:
					vec = this.ControllerMachine.BackCameraOffset;
					vec2 = this.ControllerMachine.BackCameraTargetLocalPosition;
					num = this.ControllerMachine.BackCameraFovMultiplier;
					if (base.Mission.InputManager.IsGameKeyDown(28))
					{
						this._backCameraDistanceMultiplier -= 0.5f * dt;
					}
					if (base.Mission.InputManager.IsGameKeyDown(29))
					{
						this._backCameraDistanceMultiplier += 0.5f * dt;
					}
					this._backCameraDistanceMultiplier = MBMath.ClampFloat(this._backCameraDistanceMultiplier, 0.2f, 3f);
					vec *= 0.5f;
					base.Mission.SetListenerAndAttenuationPosBlendFactor(0.33f);
					goto IL_19F;
				case MissionShipControlView.CameraModes.Front:
					vec = this.ControllerMachine.FrontCameraOffset;
					vec2 = this.ControllerMachine.FrontCameraTargetLocalPosition;
					num = this.ControllerMachine.FrontCameraFovMultiplier;
					base.Mission.SetListenerAndAttenuationPosBlendFactor(1f);
					goto IL_19F;
				}
				vec = this.ControllerMachine.ShoulderCameraOffset;
				vec2 = this.ControllerMachine.ShoulderCameraTargetLocalPosition;
				num = this.ControllerMachine.ShoulderCameraFovMultiplier;
				base.Mission.SetListenerAndAttenuationPosBlendFactor(0f);
				IL_19F:
				bool flag = (!this._lastCameraOffset.NearlyEquals(ref vec, 0.001f) || MathF.Abs(this._lastCameraFovMultiplier - num) > 0.001f) && !this.IsAimingWithRangedWeaponAndAllowed;
				this._lastCameraOffset = (flag ? MBMath.Lerp(this._lastCameraOffset, vec, dt * 5f, 0.001f) : vec);
				this._lastCameraFovMultiplier = (flag ? MBMath.Lerp(this._lastCameraFovMultiplier, num, dt * 5f, 0.001f) : num);
				WeakGameEntity root = this.ControllerMachine.GameEntity.Root;
				float num2;
				Vec3 vec3;
				if (pilotAgent != null)
				{
					num2 = MBMath.WrapAngle(base.MissionScreen.CameraBearing - pilotAgent.MovementDirectionAsAngle);
					vec3 = pilotAgent.Position;
				}
				else
				{
					num2 = MBMath.WrapAngle(base.MissionScreen.CameraBearing);
					vec3 = root.GlobalPosition;
				}
				Vec3 vec4;
				if (!vec2.IsNonZero)
				{
					vec4 = Vec3.Zero;
				}
				else
				{
					Vec3 vec5 = vec3;
					MatrixFrame globalFrame = this.ControllerMachine.GameEntity.GetGlobalFrame();
					Vec3 vec6 = vec5 - globalFrame.TransformToParent(ref vec2);
					Vec3 vec7;
					if (this.ActiveCameraMode != MissionShipControlView.CameraModes.Shoulder)
					{
						if (this.ActiveCameraMode != MissionShipControlView.CameraModes.Front)
						{
							vec7 = Vec3.Zero;
						}
						else
						{
							globalFrame = this.ControllerMachine.AttachedShip.GameEntity.GetGlobalFrame();
							vec7 = globalFrame.rotation.f.NormalizedCopy() * MathF.Cos(Math.Min(MathF.Abs(num2) * 2.5f, 1.5707964f)) * 8f;
						}
					}
					else
					{
						globalFrame = this.ControllerMachine.AttachedShip.GameEntity.GetGlobalFrame();
						vec7 = globalFrame.rotation.s.NormalizedCopy() * MathF.Sin(num2) * this.ControllerMachine.ShoulderCameraDistance;
					}
					vec4 = vec6 - vec7;
				}
				Vec3 vec8 = vec4;
				Mission.Current.SetCustomCameraFixedDistance((this.ActiveCameraMode == MissionShipControlView.CameraModes.Front) ? this.ControllerMachine.FrontCameraDistance : ((this.ActiveCameraMode == MissionShipControlView.CameraModes.Back) ? (vec.Length * this._backCameraDistanceMultiplier) : float.MinValue));
				Mission.Current.SetCustomCameraTargetLocalOffset(MBMath.Lerp(Mission.Current.CustomCameraTargetLocalOffset, -vec8, dt * 10f, 0.001f));
				if (this.ActiveCameraMode == MissionShipControlView.CameraModes.Shoulder)
				{
					if (!flag)
					{
						Mission.Current.SetIgnoredEntityForCamera(null);
					}
				}
				else if (Mission.Current.IgnoredEntityForCamera != root)
				{
					Mission.Current.SetIgnoredEntityForCamera(GameEntity.CreateFromWeakEntity(root));
				}
				Mission.Current.SetCustomCameraIgnoreCollision(this.ActiveCameraMode == MissionShipControlView.CameraModes.Front);
			}
			else
			{
				this._lastCameraOffset = MBMath.Lerp(this._lastCameraOffset, Vec3.Zero, dt * 5f, 0.001f);
				this._lastCameraFovMultiplier = MBMath.Lerp(this._lastCameraFovMultiplier, 1f, dt * 5f, 0.001f);
				Mission.Current.SetCustomCameraFixedDistance(float.MinValue);
				Mission.Current.SetCustomCameraTargetLocalOffset(MBMath.Lerp(Mission.Current.CustomCameraTargetLocalOffset, Vec3.Zero, dt * 5f, 0.001f));
				if (!this._lastCameraOffset.IsNonZero)
				{
					Mission.Current.SetIgnoredEntityForCamera(null);
				}
				Mission.Current.SetCustomCameraIgnoreCollision(false);
			}
			Mission.Current.SetCustomCameraLocalOffset(this._lastCameraOffset);
			Mission.Current.SetCustomCameraFovMultiplier(this._lastCameraFovMultiplier);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000067C7 File Offset: 0x000049C7
		protected override void OnCreateView()
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000067C9 File Offset: 0x000049C9
		protected override void OnDestroyView()
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000067CB File Offset: 0x000049CB
		protected override void OnSuspendView()
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000067CD File Offset: 0x000049CD
		protected override void OnResumeView()
		{
		}

		// Token: 0x04000038 RID: 56
		protected SailInput SailControl;

		// Token: 0x04000039 RID: 57
		protected NavalShipsLogic NavalShipsLogic;

		// Token: 0x0400003A RID: 58
		private Vec3 _lastCameraOffset;

		// Token: 0x0400003B RID: 59
		private float _lastCameraFovMultiplier = 1f;

		// Token: 0x0400003D RID: 61
		private bool _wasOrderMenuOpenLastFrame;

		// Token: 0x0400003E RID: 62
		protected bool IsAimingWithRangedWeapon;

		// Token: 0x0400003F RID: 63
		private float _backCameraDistanceMultiplier = 1f;

		// Token: 0x04000040 RID: 64
		private float _lastForwardKeyPressTime;

		// Token: 0x04000041 RID: 65
		private float _lastBackwardKeyPressTime;

		// Token: 0x04000042 RID: 66
		private int _lastAccelerationAxisInput;

		// Token: 0x02000041 RID: 65
		public enum CameraModes
		{
			// Token: 0x040000F2 RID: 242
			Back,
			// Token: 0x040000F3 RID: 243
			Shoulder,
			// Token: 0x040000F4 RID: 244
			Front,
			// Token: 0x040000F5 RID: 245
			NumPositions
		}
	}
}
