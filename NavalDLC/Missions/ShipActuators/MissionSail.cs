using System;
using System.Collections.Generic;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x0200008D RID: 141
	public class MissionSail : MissionObject
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00040449 File Offset: 0x0003E649
		public override TextObject HitObjectName
		{
			get
			{
				return new TextObject("{=92jVTPDA}Ship Sails", null);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00040456 File Offset: 0x0003E656
		public int Index
		{
			get
			{
				return this._sailObject.Index;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00040463 File Offset: 0x0003E663
		public ShipSail SailObject
		{
			get
			{
				return this._sailObject;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0004046B File Offset: 0x0003E66B
		public ShipForce Force
		{
			get
			{
				return this._force;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00040473 File Offset: 0x0003E673
		public float LocalSailRotation
		{
			get
			{
				return this._localSailRotation;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0004047B File Offset: 0x0003E67B
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x00040483 File Offset: 0x0003E683
		public float Setting { get; private set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0004048C File Offset: 0x0003E68C
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x00040494 File Offset: 0x0003E694
		public float TargetSailSetting { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0004049D File Offset: 0x0003E69D
		public Vec3 CenterOfSailForceShipLocal
		{
			get
			{
				return this._centerOfSailForceShipLocal;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x000404A5 File Offset: 0x0003E6A5
		public float FoldDuration
		{
			get
			{
				return this._sailVisual.TotalFoldDuration;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x000404B2 File Offset: 0x0003E6B2
		public float UnfoldDuration
		{
			get
			{
				return this._sailVisual.TotalUnfoldDuration;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x000404BF File Offset: 0x0003E6BF
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x000404C7 File Offset: 0x0003E6C7
		public GameEntity SailEntity { get; private set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x000404D0 File Offset: 0x0003E6D0
		public float Area
		{
			get
			{
				return this._width * ((this._sailObject.Type == 1) ? (this._height * 0.5f) : this._height);
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00040504 File Offset: 0x0003E704
		internal void InitWithVariables(ShipSail sailObject, MissionShip ownerShip, SailVisual sailVisual)
		{
			this._sailObject = sailObject;
			this._ownerShip = ownerShip;
			this._sailVisual = sailVisual;
			this.SailEntity = GameEntity.CreateFromWeakEntity(sailVisual.GameEntity);
			this.InitializeCenterOfSailForceLocal();
			this.Setting = 0f;
			this._sailRotationStateTimer = 7f;
			this._fullSailWeight = 0f;
			this._localSailRotation = (-this._sailObject.RightRotationLimit + this._sailObject.LeftRotationLimit) * 0.5f;
			this._localSailRotation = MathF.Clamp(this._localSailRotation, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
			this._targetSailRotation = this._localSailRotation;
			this._currentSailRotationSpeed = 0f;
			this.TargetSailSetting = 1f;
			this._currentSailTurningState = MissionSail.SailTurningState.Stationary;
			this._gustMode = false;
			this.SetVisualSailEnabled(false);
			this.InitializeSailSounds();
			this.InitSailRotationAccordingToWindDirection();
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000405F0 File Offset: 0x0003E7F0
		private void InitSailRotationAccordingToWindDirection()
		{
			Vec2 globalWindVelocity = this._ownerShip.Scene.GetGlobalWindVelocity();
			if (globalWindVelocity.LengthSquared > 1f)
			{
				MatrixFrame matrixFrame = ref this._ownerShip.GameEntity.GetGlobalFrame();
				Vec3 vec = globalWindVelocity.ToVec3(0f);
				Vec2 relWindDirection2DShip = matrixFrame.rotation.TransformToLocal(ref vec).AsVec2.Normalized();
				this.FixedTickTargetSailRotation(relWindDirection2DShip, true);
				this._localSailRotation = this._targetSailRotation;
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00040674 File Offset: 0x0003E874
		public bool CheckSailFlags(bool editMode)
		{
			List<GameEntity> list = new List<GameEntity>();
			this.SailEntity.GetChildrenRecursive(ref list);
			bool flag = false;
			list.Add(this.SailEntity);
			foreach (GameEntity gameEntity in list)
			{
				if (!Extensions.HasAnyFlag<EntityFlags>(gameEntity.EntityFlags, 131072) && !Extensions.HasAnyFlag<EntityFlags>(gameEntity.EntityFlags, 4096))
				{
					flag = true;
				}
			}
			if (flag)
			{
				string text = string.Concat(new string[]
				{
					"In Root Entity ",
					this.SailEntity.Root.Name,
					", ",
					this.SailEntity.Name,
					"'s every descendant including itself must have Does not Affect Parent's Local Bounding Box flag."
				});
				if (editMode)
				{
					MBEditor.AddEntityWarning(this.SailEntity.WeakEntity, text);
				}
			}
			return flag;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00040764 File Offset: 0x0003E964
		public void UpdateForcedWindOfSailsAndTopBanner(float dt)
		{
			Vec3 linearVelocity = this._ownerShip.Physics.LinearVelocity;
			Vec3 angularVelocity = this._ownerShip.Physics.AngularVelocity;
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 localCenterOfMass = this._ownerShip.Physics.LocalCenterOfMass;
			Vec3 vec = bodyWorldTransform.TransformToParent(ref localCenterOfMass);
			Vec3 vec2 = this._ownerShip.Scene.GetGlobalWindVelocity().ToVec3(0f);
			Vec3 vec3 = this.ComputeCenterOfSailForceGlobal() - vec;
			Vec3 vec4 = Vec3.CrossProduct(angularVelocity, vec3) + linearVelocity;
			Vec3 vec5 = vec2 - vec4;
			Vec3 vec6 = this._sailVisual.SailTopBannerEntity.GetGlobalFrame().origin - vec;
			Vec3 vec7 = Vec3.CrossProduct(angularVelocity, vec6) + linearVelocity;
			Vec3 globalBannerRelativeWindVelocity = vec2 - vec7;
			Vec3 vec8;
			if (this._force.IsApplicable)
			{
				vec8 = this._force.Force / this._force.GamifiedForceMultiplier;
			}
			else
			{
				vec8 = Vec3.Zero;
			}
			this._sailVisual.UpdateForcedWindOfSailsAndTopBanner(dt, globalBannerRelativeWindVelocity, vec5, vec8);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00040887 File Offset: 0x0003EA87
		private void SetTargetSailSetting(in ShipActuatorRecord actuatorInput)
		{
			if (this._sailObject.Type == null)
			{
				this.TargetSailSetting = actuatorInput.SquareSailSetting;
				return;
			}
			if (this._sailObject.Type == 1)
			{
				this.TargetSailSetting = actuatorInput.LateenSailSetting;
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000408C0 File Offset: 0x0003EAC0
		private void FixedUpdateSailForce(Vec3 windVelocityGlobal, Vec3 sailLinearVelocityGlobal, Vec3 sailLinearVelocityFromAngularGlobal)
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 vec = this.Compute3DSailDirection();
			Vec3 vec2 = Vec3.Zero;
			if (bodyWorldTransform.rotation.u.z > 0f)
			{
				Vec3 vec3 = windVelocityGlobal * bodyWorldTransform.rotation.u.z * bodyWorldTransform.rotation.u.z - sailLinearVelocityGlobal;
				float num = 16f;
				if (vec3.LengthSquared > num * num)
				{
					vec3 = vec3.NormalizedCopy() * num;
				}
				Vec2 asVec = bodyWorldTransform.rotation.TransformToLocal(ref vec3).AsVec2;
				float num2 = asVec.Normalize();
				Vec2 vec4 = bodyWorldTransform.rotation.TransformToLocal(ref vec).AsVec2.Normalized();
				float num3 = MathF.Abs(bodyWorldTransform.rotation.u.z);
				float effectiveSailArea = this.Setting * this.Area * num3;
				float relWindSpeed2DShip = num2 * num3;
				Vec3 vec5 = MissionSail.ComputeSailForce(vec4, asVec, relWindSpeed2DShip, bodyWorldTransform, effectiveSailArea, this._sailObject.Type);
				if (this._gustMode)
				{
					vec5 *= 0.5f;
				}
				vec2 += vec5;
			}
			Vec3 vec6 = -sailLinearVelocityFromAngularGlobal;
			Vec2 asVec2 = bodyWorldTransform.rotation.TransformToLocal(ref vec6).AsVec2;
			float num4 = asVec2.Normalize();
			Vec2 vec7 = bodyWorldTransform.rotation.TransformToLocal(ref vec).AsVec2.Normalized();
			float effectiveSailArea2 = this.Setting * this.Area;
			float relWindSpeed2DShip2 = num4;
			Vec3 vec8 = MissionSail.ComputeSailForce(vec7, asVec2, relWindSpeed2DShip2, bodyWorldTransform, effectiveSailArea2, this._sailObject.Type);
			if (bodyWorldTransform.rotation.u.z <= 0f)
			{
				vec8 *= 2f;
			}
			vec2 += vec8;
			float num5 = (1f + this._ownerShip.ShipOrigin.SailForceFactor) * this._sailObject.ForceMultiplier;
			vec2 *= num5;
			float num6 = vec2.Normalize();
			float num7 = MissionGameModels.Current.MissionShipParametersModel.CalculateWindBonus(this._ownerShip.ShipOrigin, this._ownerShip.Captain, num6);
			float num8 = (num6 > 0f) ? (num7 / num6) : 1f;
			num5 *= num8;
			vec2 *= num7;
			this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref vec2, ShipForce.SourceType.Sail, num5);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00040B48 File Offset: 0x0003ED48
		public void FixedUpdate(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 shipLinearVelocityGlobal, in Vec3 shipAngularVelocityGlobal)
		{
			if (this._ownerShip.ShipSailState != MissionShip.SailState.Intact)
			{
				this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref Vec3.Zero, ShipForce.SourceType.Sail, 1f);
				return;
			}
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 localCenterOfMass = this._ownerShip.Physics.LocalCenterOfMass;
			Vec3 vec = bodyWorldTransform.TransformToParent(ref localCenterOfMass);
			Vec3 vec2 = this.ComputeCenterOfSailForceGlobal() - vec;
			Vec3 sailLinearVelocityFromAngularGlobal = Vec3.CrossProduct(shipAngularVelocityGlobal, vec2);
			Vec3 vec3 = shipLinearVelocityGlobal;
			Vec3 vec4 = this._ownerShip.GameEntity.GetGlobalWindVelocityOfScene().ToVec3(0f);
			Vec3 vec5 = vec4 - vec3;
			this.SetTargetSailSetting(actuatorInput);
			float localSailRotation = this._localSailRotation;
			this.FixedUpdateSailRotation(fixedDt, actuatorInput, vec5);
			if (this.TargetSailSetting == 1f)
			{
				Vec3 force = this._force.Force;
				this.FixedUpdateSailForce(vec4, vec3, sailLinearVelocityFromAngularGlobal);
				if (this._ownerShip.ShouldUpdateSoundPos && this._blowSoundEventCooldown <= 0.01f && this._force.Force.LengthSquared / force.LengthSquared > 1.21f)
				{
					this._shouldMakeBlowingSound = true;
					this._blowSoundEventCooldown += 10f;
				}
				this.CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(fixedDt, MathF.Abs(this._localSailRotation - localSailRotation));
				this._blowSoundEventCooldown -= fixedDt;
				this._blowSoundEventCooldown = ((this._blowSoundEventCooldown < 0f) ? 0f : this._blowSoundEventCooldown);
				return;
			}
			this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref Vec3.Zero, ShipForce.SourceType.Sail, 1f);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00040CF8 File Offset: 0x0003EEF8
		private void UpdateSailRotationVisual(float dt)
		{
			float value = this._targetSailRotation - this._localSailRotation;
			float val = Math.Abs(value);
			float num = dt * this._currentSailRotationSpeed;
			num = Math.Min(val, num);
			float num2 = this._localSailRotation + (float)Math.Sign(value) * num;
			this._localSailRotation = MathF.Clamp(num2, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00040D60 File Offset: 0x0003EF60
		private void UpdateSailSetting(float dt)
		{
			float targetSailSetting = this.TargetSailSetting;
			float num = (targetSailSetting - this.Setting >= 0f) ? this.UnfoldDuration : this.FoldDuration;
			float num2 = 1f / num;
			this.Setting = ShipActuators.ComputeActuatorParameter(this.Setting, targetSailSetting, dt, num2 * (1f + this._ownerShip.ShipOrigin.FurlUnfurlSpeedFactor));
			this.Setting = MathF.Clamp(this.Setting, 0f, 1f);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00040DE0 File Offset: 0x0003EFE0
		private void UpdateSailVisuals(float dt)
		{
			MatrixFrame localFrame = this._sailVisual.SailYawRotationEntity.GetLocalFrame();
			localFrame.rotation = Mat3.Identity;
			localFrame.rotation.RotateAboutUp(this._localSailRotation);
			this._sailVisual.SailYawRotationEntity.SetLocalFrame(ref localFrame, false);
			this.SetVisualSailEnabled(this.TargetSailSetting > 0.5f);
			this.UpdateForcedWindOfSailsAndTopBanner(dt);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00040E4C File Offset: 0x0003F04C
		private void UpdateSoundPos()
		{
			if (this._ownerShip.ShouldUpdateSoundPos && this._sailContinuousSoundEvent == null)
			{
				this._sailContinuousSoundEvent = SoundEvent.CreateEvent(MissionSail._sailContinuousSoundEventId, this._ownerShip.GameEntity.Scene);
				this._sailRotationSoundEvent = SoundEvent.CreateEvent(MissionSail._sailRotationSoundEventId, this._ownerShip.GameEntity.Scene);
				Vec3 position = this.ComputeCenterOfSailForceGlobal();
				this._sailContinuousSoundEvent.SetPosition(position);
				this._sailRotationSoundEvent.SetPosition(position);
				this._sailRotationSoundEvent.SetParameter("SailRotation", this._sailSoundEventRotationParam);
				this._sailRotationSoundEvent.Play();
				this._sailContinuousSoundEvent.Play();
				return;
			}
			if (this._ownerShip.ShouldUpdateSoundPos)
			{
				Vec3 position2 = this.ComputeCenterOfSailForceGlobal();
				this._sailContinuousSoundEvent.SetPosition(position2);
				this._sailRotationSoundEvent.SetPosition(position2);
				this._sailRotationSoundEvent.SetParameter("SailRotation", this._sailSoundEventRotationParam);
				if (this._shouldMakeBlowingSound)
				{
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/sail/sail_blow", ref this.SailEntity.GetGlobalFrame().origin);
					this._shouldMakeBlowingSound = false;
					return;
				}
			}
			else if (this._sailContinuousSoundEvent != null)
			{
				this._sailRotationSoundEvent.Stop();
				this._sailContinuousSoundEvent.Stop();
				this._sailRotationSoundEvent = null;
				this._sailContinuousSoundEvent = null;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00040FA4 File Offset: 0x0003F1A4
		public void Update(float dt)
		{
			this.UpdateSailRotationVisual(dt);
			this.UpdateSailSetting(dt);
			this.UpdateSailVisuals(dt);
			this.UpdateSoundPos();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00040FC4 File Offset: 0x0003F1C4
		public static Vec3 ComputeSailForce(in Vec2 sailDirection2DShip, in Vec2 relWindDirection2DShip, float relWindSpeed2DShip, in MatrixFrame shipFrame, float effectiveSailArea, SailType sailType)
		{
			Vec2 sailForceCoefficients = SailWindProfile.Instance.GetSailForceCoefficients(sailType, sailDirection2DShip, relWindDirection2DShip);
			float num = relWindSpeed2DShip * relWindSpeed2DShip;
			float airDensity = GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity();
			Vec2 vec = 0.5f * airDensity * num * sailForceCoefficients * effectiveSailArea;
			Mat3 rotation = shipFrame.rotation;
			Vec3 vec2 = vec.ToVec3(0f);
			return rotation.TransformToParent(ref vec2);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00041034 File Offset: 0x0003F234
		public float ComputeMaximumForceMagnitudeSailCanApply()
		{
			Vec2 maximumSailForceCoefficients = SailWindProfile.Instance.GetMaximumSailForceCoefficients(this._sailObject.Type);
			float maximumWindSpeed = Scene.MaximumWindSpeed;
			float area = this.Area;
			return 0.5f * GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity() * maximumWindSpeed * maximumWindSpeed * (this._sailObject.ForceMultiplier * maximumSailForceCoefficients.Length) * area * (1f + this._ownerShip.ShipOrigin.SailForceFactor);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000410AC File Offset: 0x0003F2AC
		private Vec3 ComputeWindVectorForSailVisuals(in Vec3 sailForceGlobal)
		{
			Vec3 vec = sailForceGlobal;
			Vec3 vec2 = vec.NormalizedCopy();
			vec = sailForceGlobal;
			float num = MathF.Sqrt(vec.Length * 2f / (GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity() * this._sailObject.ForceMultiplier * this.Area));
			return vec2 * num;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0004110A File Offset: 0x0003F30A
		private void SetVisualSailEnabled(bool visualSailEnabled)
		{
			this._sailVisual.SailEnabled = visualSailEnabled;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00041118 File Offset: 0x0003F318
		private void FixedTickFullSailInputWeight(float fixedDt, in ShipActuatorRecord actuatorInput)
		{
			float num = actuatorInput.RowerThrust;
			if (this.TargetSailSetting <= 0f || (!this._gustMode && this.TargetSailSetting < 1f))
			{
				num = 0f;
			}
			if (num > 0f)
			{
				float rowerThrustDoubleTap = actuatorInput.RowerThrustDoubleTap;
				if (this._fullSailWeight >= 0f)
				{
					this._fullSailWeight += fixedDt * 0.4f;
					if (rowerThrustDoubleTap > 0f && this._fullSailWeight < 0.5f)
					{
						this._fullSailWeight = 0.5f;
					}
				}
				else
				{
					this._fullSailWeight += fixedDt * 2f;
					this._fullSailMode = false;
				}
				if (this._fullSailWeight >= 1f)
				{
					this._fullSailMode = true;
					this._fullSailWeight = 1f;
					return;
				}
			}
			else if (num < 0f)
			{
				if (this._fullSailWeight <= 0f)
				{
					this._fullSailWeight -= fixedDt * 0.4f;
				}
				else
				{
					this._fullSailWeight -= fixedDt * 2f;
					this._fullSailMode = false;
				}
				if (this._fullSailWeight <= -1f)
				{
					this._fullSailMode = true;
					this._fullSailWeight = -1f;
					return;
				}
			}
			else
			{
				float num2 = fixedDt * 2f;
				if (MathF.Abs(this._fullSailWeight) <= num2)
				{
					this._fullSailMode = false;
					this._fullSailWeight = 0f;
					return;
				}
				this._fullSailWeight -= (float)MathF.Sign(this._fullSailWeight) * num2;
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00041291 File Offset: 0x0003F491
		public bool GetVisualSailEnabled()
		{
			return this._sailVisual.SailEnabled;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x000412A0 File Offset: 0x0003F4A0
		private void FixedTickTargetSailRotation(Vec2 relWindDirection2DShip, bool forInit = false)
		{
			float num = (this._currentSailTurningState != MissionSail.SailTurningState.Stationary) ? this._targetSailRotation : this._localSailRotation;
			Vec2 forward = Vec2.Forward;
			forward.RotateCCW(num);
			float num2 = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward, Vec2.Forward, relWindDirection2DShip);
			float targetSailRotation = num;
			float num3 = 1f;
			if (!forInit && !this._gustMode && this._currentSailTurningState == MissionSail.SailTurningState.Stationary)
			{
				if (this._fullSailMode && this._fullSailWeight > 0f)
				{
					num3 = 1.1f;
				}
				else
				{
					num3 = 1.3f;
				}
			}
			float num4 = num2 * num3;
			float num5 = -this._sailObject.RightRotationLimit;
			float num6 = this._sailObject.LeftRotationLimit;
			if (this._currentSailTurningState == MissionSail.SailTurningState.TurningLeft)
			{
				num5 = this._localSailRotation;
			}
			else if (this._currentSailTurningState == MissionSail.SailTurningState.TurningRight)
			{
				num6 = this._localSailRotation;
			}
			float num7 = (num6 - num5) * 0.01f;
			if (num6 - num5 > 0.10471976f)
			{
				for (float num8 = num5; num8 <= num6; num8 += num7)
				{
					Vec2 forward2 = Vec2.Forward;
					forward2.RotateCCW(num8);
					float num9 = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward2, Vec2.Forward, relWindDirection2DShip);
					float num10 = num9;
					if (num10 > num4)
					{
						num4 = num10;
						num2 = num9;
						targetSailRotation = num8;
					}
				}
				if (forInit)
				{
					if (num2 > 0f)
					{
						this._targetSailRotation = targetSailRotation;
					}
				}
				else if (!this._gustMode || num2 > 0f)
				{
					this._targetSailRotation = targetSailRotation;
				}
			}
			this._targetSailRotation = MathF.Clamp(this._targetSailRotation, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0004143C File Offset: 0x0003F63C
		private void FixedTickSailGustMode(float thrustDirection, float curSailThrustValue, float maxThrustValue)
		{
			if (thrustDirection >= 0f)
			{
				if (this._fullSailMode && this._fullSailWeight > 0f)
				{
					this._gustMode = (curSailThrustValue < 0f);
					return;
				}
				if (this._gustMode && (curSailThrustValue > 0f || maxThrustValue > 0f || curSailThrustValue * this._fullSailWeight > 0f))
				{
					this._gustMode = false;
					return;
				}
			}
			else
			{
				this._gustMode = true;
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000414AC File Offset: 0x0003F6AC
		private Vec3 Compute3DSailDirection()
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 f = bodyWorldTransform.rotation.f;
			Vec3 u = bodyWorldTransform.rotation.u;
			Vec3 result = f.RotateAboutAnArbitraryVector(u, this._localSailRotation);
			result.Normalize();
			return result;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000414FC File Offset: 0x0003F6FC
		private void InitializeCenterOfSailForceLocal()
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			this._sailVisual.GetDimensions(bodyWorldTransform, this._sailObject.Type == 1, out this._width, out this._height, out this._centerOfSailForceShipLocal);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0004154C File Offset: 0x0003F74C
		private void FixedUpdateSailRotation(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 relWindVelocityGlobal)
		{
			Vec2 vec = this._ownerShip.GameEntity.GetBodyWorldTransform().rotation.TransformToLocal(ref relWindVelocityGlobal).AsVec2.Normalized();
			float rowerThrust = actuatorInput.RowerThrust;
			if (this.TargetSailSetting > 0f)
			{
				if (!this._gustMode && this.TargetSailSetting < 1f)
				{
					this._currentSailTurningState = MissionSail.SailTurningState.Stationary;
					this._sailRotationStateTimer = 1f;
				}
			}
			else
			{
				this._sailRotationStateTimer = 2f;
			}
			this.FixedTickFullSailInputWeight(fixedDt, actuatorInput);
			if (this._fullSailMode && this._fullSailWeight > 0f && this._sailRotationStateTimer > 2f && this._currentSailTurningState == MissionSail.SailTurningState.Stationary)
			{
				this._sailRotationStateTimer = 2f;
			}
			this._sailRotationStateTimer -= fixedDt;
			Vec2 forward = Vec2.Forward;
			forward.RotateCCW(this._localSailRotation);
			float num = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward, Vec2.Forward, vec);
			bool flag = this._currentSailTurningState != MissionSail.SailTurningState.Stationary || this._sailRotationStateTimer <= 0f;
			float num2 = num;
			if (flag)
			{
				this.FixedTickTargetSailRotation(vec, false);
				Vec2 forward2 = Vec2.Forward;
				forward2.RotateCCW(this._targetSailRotation);
				float num3 = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward2, Vec2.Forward, vec);
				num2 = MathF.Max(num2, num3);
				if (this._currentSailTurningState == MissionSail.SailTurningState.Stationary && !MBMath.ApproximatelyEqualsTo(this._targetSailRotation, this._localSailRotation, 0.10471976f))
				{
					this._sailRotationStateTimer = 30f;
					this._currentSailTurningState = ((this._targetSailRotation < this._localSailRotation) ? MissionSail.SailTurningState.TurningRight : MissionSail.SailTurningState.TurningLeft);
				}
			}
			this.FixedTickSailGustMode(rowerThrust, num, num2);
			if (this._currentSailTurningState != MissionSail.SailTurningState.Stationary)
			{
				float num4 = Math.Abs(this._targetSailRotation - this._localSailRotation);
				float num5 = this._sailObject.RotationRate * (1f + this._ownerShip.ShipOrigin.SailRotationSpeedFactor);
				float num6;
				if (num4 / num5 > 1f)
				{
					num6 = num5;
				}
				else
				{
					num6 = num4 / 1f;
				}
				this._currentSailRotationSpeed = MathF.Lerp(this._currentSailRotationSpeed, num6, fixedDt * 2f, 1E-05f);
				if (MBMath.ApproximatelyEqualsTo(this._currentSailRotationSpeed, 0f, 0.005f) && MBMath.ApproximatelyEqualsTo(num4, 0f, 0.005f))
				{
					this._sailRotationStateTimer = ((this._fullSailMode && this._fullSailWeight > 0f) ? 2f : 2f);
					this._currentSailTurningState = MissionSail.SailTurningState.Stationary;
					this._currentSailRotationSpeed = 0f;
				}
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000417EC File Offset: 0x0003F9EC
		private Vec3 ComputeCenterOfSailForceGlobal()
		{
			return this._ownerShip.GameEntity.GetBodyWorldTransform().TransformToParent(ref this._centerOfSailForceShipLocal);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0004181A File Offset: 0x0003FA1A
		public void ForceFold()
		{
			this._sailVisual.InstantCloseSails();
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00041828 File Offset: 0x0003FA28
		private void CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(float dt, float rotationDiff)
		{
			if (this._ownerShip.ShouldUpdateSoundPos)
			{
				float num = dt * this._sailObject.RotationRate;
				this._sailSoundEventRotationParam = ((num > 0f) ? MathF.Clamp(rotationDiff / num, 0f, 1f) : 0f);
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00041877 File Offset: 0x0003FA77
		private void InitializeSailSounds()
		{
			this.CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(0f, 0f);
			this.UpdateSoundPos();
			this._blowSoundEventCooldown = 0f;
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0004189C File Offset: 0x0003FA9C
		private BoundingBox GetPhysicsBoundingBox()
		{
			BoundingBox result = default(BoundingBox);
			result.BeginRelaxation();
			MatrixFrame globalFrame = this._sailVisual.SailSkeletonEntity.GetGlobalFrame();
			if (this._sailObject.Type == null)
			{
				Vec3 vec;
				vec..ctor(-0.5f, 0f, -0.5f, -1f);
				for (int i = 0; i < 9; i++)
				{
					for (int j = 0; j < 9; j++)
					{
						Vec3 globalSailPoint = this.GetGlobalSailPoint(vec + 0.125f * new Vec3((float)j, 0f, (float)i, -1f), globalFrame);
						result.RelaxMinMaxWithPoint(ref globalSailPoint);
					}
				}
			}
			else
			{
				Vec3 vec2;
				vec2..ctor(-0.5f, 0f, 0f, -1f);
				for (int k = 0; k < 5; k++)
				{
					int num = 9 - k * 2;
					for (int l = 0; l < num; l++)
					{
						Vec3 globalSailPoint2 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
						result.RelaxMinMaxWithPoint(ref globalSailPoint2);
					}
				}
			}
			return result;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000419CE File Offset: 0x0003FBCE
		public bool IsBurningFinished()
		{
			return this._sailVisual.IsBurningFinished();
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000419DB File Offset: 0x0003FBDB
		public bool IsBurning()
		{
			return this._sailVisual.IsBurning();
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000419E8 File Offset: 0x0003FBE8
		public void StartFire()
		{
			this._sailVisual.StartFire();
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x000419F8 File Offset: 0x0003FBF8
		public bool IntersectLineSegmentWithSail(in Vec3 lineSegmentStart, in Vec3 lineSegmentEnd)
		{
			BoundingBox physicsBoundingBox = this.GetPhysicsBoundingBox();
			if (MBMath.IntersectLineSegmentWithBoundingBox(ref lineSegmentStart, ref lineSegmentEnd, ref physicsBoundingBox.min, ref physicsBoundingBox.max))
			{
				MatrixFrame globalFrame = this._sailVisual.SailSkeletonEntity.GetGlobalFrame();
				if (this._sailObject.Type == null)
				{
					Vec3 vec;
					vec..ctor(-0.5f, 0f, -0.5f, -1f);
					for (int i = 0; i < 8; i++)
					{
						for (int j = 0; j < 8; j++)
						{
							Vec3 globalSailPoint = this.GetGlobalSailPoint(vec + 0.125f * new Vec3((float)j, 0f, (float)i, -1f), globalFrame);
							Vec3 globalSailPoint2 = this.GetGlobalSailPoint(vec + 0.125f * new Vec3((float)(j + 1), 0f, (float)i, -1f), globalFrame);
							Vec3 globalSailPoint3 = this.GetGlobalSailPoint(vec + 0.125f * new Vec3((float)(j + 1), 0f, (float)(i + 1), -1f), globalFrame);
							if (MBMath.IntersectLineSegmentWithTriangle(ref lineSegmentStart, ref lineSegmentEnd, ref globalSailPoint, ref globalSailPoint3, ref globalSailPoint2))
							{
								return true;
							}
							Vec3 globalSailPoint4 = this.GetGlobalSailPoint(vec + 0.125f * new Vec3((float)j, 0f, (float)(i + 1), -1f), globalFrame);
							if (MBMath.IntersectLineSegmentWithTriangle(ref lineSegmentStart, ref lineSegmentEnd, ref globalSailPoint, ref globalSailPoint4, ref globalSailPoint3))
							{
								return true;
							}
						}
					}
				}
				else
				{
					Vec3 vec2;
					vec2..ctor(-0.5f, 0f, 0f, -1f);
					for (int k = 0; k < 4; k++)
					{
						int num = 9 - k * 2 - 1;
						for (int l = 0; l < num; l++)
						{
							if (l == num - 1)
							{
								Vec3 globalSailPoint5 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint6 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint7 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k - 1), -1f), globalFrame);
								if (MBMath.IntersectLineSegmentWithTriangle(ref lineSegmentStart, ref lineSegmentEnd, ref globalSailPoint5, ref globalSailPoint7, ref globalSailPoint6))
								{
									return true;
								}
							}
							else
							{
								Vec3 globalSailPoint8 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint9 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint10 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k - 1), -1f), globalFrame);
								if (MBMath.IntersectLineSegmentWithTriangle(ref lineSegmentStart, ref lineSegmentEnd, ref globalSailPoint8, ref globalSailPoint10, ref globalSailPoint9))
								{
									return true;
								}
								if (l > 0)
								{
									Vec3 globalSailPoint11 = this.GetGlobalSailPoint(vec2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k - 1), -1f), globalFrame);
									if (MBMath.IntersectLineSegmentWithTriangle(ref lineSegmentStart, ref lineSegmentEnd, ref globalSailPoint8, ref globalSailPoint11, ref globalSailPoint10))
									{
										return true;
									}
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00041D84 File Offset: 0x0003FF84
		private Vec3 GetGlobalSailPoint(Vec3 point, in MatrixFrame sailGlobalFrame)
		{
			MatrixFrame matrixFrame = sailGlobalFrame;
			Vec3 scale = matrixFrame.GetScale();
			float num = this._width / scale.x;
			float num2 = this._height / scale.z;
			point.x *= num;
			point.z *= num2;
			float num3 = MathF.Min((this._sailObject.Type == null) ? (0.5f * num2 - point.z) : (-point.z), (this._sailObject.Type == null) ? point.Distance(new Vec3(((point.x > 0f) ? 0.5f : -0.5f) * num, 0f, -0.5f * num2, -1f)) : point.Distance(new Vec3(0f, 0f, -0.5f * num2, -1f)));
			float num4 = (this._sailObject.Type == null) ? (0.5f * num2 + ((point.z > 0f) ? (-point.z) : point.z)) : (-point.z);
			num4 = Math.Min(num4, (this._sailObject.Type == null) ? (0.5f * num + ((point.x > 0f) ? (-point.x) : point.x)) : (-point.z));
			float num5 = MathF.Sqrt(num3 * (num4 + 0.4f) / (Math.Min(num2, num) * 0.5f + 0.4f));
			point.z += (1f - this.Setting) * ((this._sailObject.Type == null) ? (0.25f * num2 - point.z) : (-point.z));
			Vec2 asVec = this._force.Force.AsVec2;
			float num6 = asVec.Normalize();
			Vec2 vec = asVec * (MathF.Sqrt(num6) / 100f);
			matrixFrame = sailGlobalFrame;
			Vec3 vec2 = matrixFrame.TransformToParent(ref point);
			if (this._sailObject.Type == null)
			{
				Vec3 vec3 = sailGlobalFrame.rotation.s;
				Vec2 vec4 = vec3.AsVec2.Normalized();
				vec3 = sailGlobalFrame.rotation.f;
				Vec2 vec5 = vec3.AsVec2.Normalized();
				float num7 = Math.Max(0f, Vec2.DotProduct(vec5, vec));
				vec2 += new Vec3(vec4 * (Vec2.DotProduct(vec4, vec) * 0.65f * num5), 0f, -1f);
				vec2 += new Vec3(vec5 * (num7 * 0.9f * num5), 0f, -1f);
				vec2 += new Vec3(0f, 0f, (0.5f - point.z / num2) * 0.35f * num7 * 0.9f * num5, -1f);
				vec2 += (0.5f - point.z / num2) * sailGlobalFrame.rotation.f * 0.6f;
			}
			else
			{
				Vec3 vec3 = sailGlobalFrame.rotation.s;
				Vec2 vec6 = -vec3.AsVec2.Normalized();
				vec3 = sailGlobalFrame.rotation.f;
				Vec2 vec7 = -vec3.AsVec2.Normalized();
				float num8 = Math.Max(0f, Vec2.DotProduct(vec7, vec));
				vec2 += new Vec3(vec6 * (Vec2.DotProduct(vec6, vec) * 0.1f * num5), 0f, -1f);
				vec2 += new Vec3(vec7 * (num8 * 0.7f * num5), 0f, -1f);
				vec2 += new Vec3(0f, 0f, (0.5f - point.z / num2) * 0.1f * num8 * 0.7f * num5, -1f);
				vec2 += sailGlobalFrame.rotation.f * 0.25f;
			}
			return vec2;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x000421CC File Offset: 0x000403CC
		public void OnSailHit(Agent attackerAgent, float rawDamage, out float inflictedDamage)
		{
			bool flag;
			this.OnHit(attackerAgent, (int)rawDamage, Vec3.Invalid, Vec3.Invalid, ref MissionWeapon.Invalid, -1, this, ref flag, ref inflictedDamage);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000421F7 File Offset: 0x000403F7
		public void StartShipCaptureAnimation(Texture newTexture)
		{
			this._sailVisual.StartFlagCaptureAnimation(newTexture);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00042208 File Offset: 0x00040408
		protected override bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float finalDamage)
		{
			reportDamage = false;
			finalDamage = 0f;
			if (attackerScriptComponentBehavior == this)
			{
				finalDamage = (float)damage;
				if (finalDamage > 0f)
				{
					reportDamage = true;
					bool flag = false;
					bool isHuman = attackerAgent.IsHuman;
					bool isMine = attackerAgent.IsMine;
					bool flag2 = attackerAgent.RiderAgent != null;
					Agent riderAgent = attackerAgent.RiderAgent;
					CombatLogData combatLogData;
					combatLogData..ctor(flag, isHuman, isMine, flag2, riderAgent != null && riderAgent.IsMine, attackerAgent.IsMount, false, false, false, false, false, false, this, false, false, false, 0f);
					combatLogData.DamageType = 2;
					combatLogData.InflictedDamage = damage;
					combatLogData.ModifiedDamage = MathF.Round(finalDamage - (float)damage);
					Mission.Current.AddCombatLogSafe(attackerAgent, null, combatLogData);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400057A RID: 1402
		public const float OptimalDirectionSearchInterval = 1f;

		// Token: 0x0400057B RID: 1403
		private const int PhysicsPointCountPerAxis = 9;

		// Token: 0x0400057C RID: 1404
		private const float BlowSoundEventCooldown = 10f;

		// Token: 0x0400057D RID: 1405
		private static readonly int _sailContinuousSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/sail/sail_movement");

		// Token: 0x0400057E RID: 1406
		private static readonly int _sailRotationSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/sail/sail_rotation");

		// Token: 0x0400057F RID: 1407
		private const float MinSearchSpaceForTargetSailRotationInRadians = 0.10471976f;

		// Token: 0x04000583 RID: 1411
		private ShipSail _sailObject;

		// Token: 0x04000584 RID: 1412
		private MissionShip _ownerShip;

		// Token: 0x04000585 RID: 1413
		private SailVisual _sailVisual;

		// Token: 0x04000586 RID: 1414
		private float _localSailRotation;

		// Token: 0x04000587 RID: 1415
		private float _currentSailRotationSpeed;

		// Token: 0x04000588 RID: 1416
		private Vec3 _centerOfSailForceShipLocal;

		// Token: 0x04000589 RID: 1417
		private float _width;

		// Token: 0x0400058A RID: 1418
		private float _height;

		// Token: 0x0400058B RID: 1419
		private float _sailRotationStateTimer;

		// Token: 0x0400058C RID: 1420
		private float _fullSailWeight;

		// Token: 0x0400058D RID: 1421
		private bool _fullSailMode;

		// Token: 0x0400058E RID: 1422
		private ShipForce _force;

		// Token: 0x0400058F RID: 1423
		private bool _gustMode;

		// Token: 0x04000590 RID: 1424
		private MissionSail.SailTurningState _currentSailTurningState;

		// Token: 0x04000591 RID: 1425
		private float _targetSailRotation;

		// Token: 0x04000592 RID: 1426
		private SoundEvent _sailContinuousSoundEvent;

		// Token: 0x04000593 RID: 1427
		private SoundEvent _sailRotationSoundEvent;

		// Token: 0x04000594 RID: 1428
		private float _blowSoundEventCooldown;

		// Token: 0x04000595 RID: 1429
		private float _sailSoundEventRotationParam;

		// Token: 0x04000596 RID: 1430
		private bool _shouldMakeBlowingSound;

		// Token: 0x020001E1 RID: 481
		public enum SailTurningState : sbyte
		{
			// Token: 0x04000D70 RID: 3440
			Stationary,
			// Token: 0x04000D71 RID: 3441
			TurningLeft,
			// Token: 0x04000D72 RID: 3442
			TurningRight
		}
	}
}
