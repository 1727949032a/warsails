using System;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x0200008C RID: 140
	public class MissionOar
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003EDB7 File Offset: 0x0003CFB7
		public MissionShip OwnerShip { get; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0003EDBF File Offset: 0x0003CFBF
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0003EDC7 File Offset: 0x0003CFC7
		public float VisualPhase { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0003EDD0 File Offset: 0x0003CFD0
		public Vec3 GateOffset
		{
			get
			{
				return this._oarGateOffset;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0003EDD8 File Offset: 0x0003CFD8
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x0003EDE0 File Offset: 0x0003CFE0
		public float Extraction { get; private set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0003EDE9 File Offset: 0x0003CFE9
		public bool IsRetracted
		{
			get
			{
				return this.Extraction <= 0f;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0003EDFB File Offset: 0x0003CFFB
		public bool IsExtracted
		{
			get
			{
				return this.Extraction >= 1f;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0003EE0D File Offset: 0x0003D00D
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x0003EE15 File Offset: 0x0003D015
		public bool IsUsed { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0003EE1E File Offset: 0x0003D01E
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0003EE26 File Offset: 0x0003D026
		public bool IsRetracting { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0003EE2F File Offset: 0x0003D02F
		public Vec3 BladeContact
		{
			get
			{
				if (!this._bladeContact.IsValid)
				{
					this._bladeContact = this.ComputeBladeContactPosition(true);
				}
				return this._bladeContact;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x0003EE51 File Offset: 0x0003D051
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x0003EE59 File Offset: 0x0003D059
		public OarDeckParameters DeckParameters { get; private set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0003EE62 File Offset: 0x0003D062
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0003EE6A File Offset: 0x0003D06A
		public float ForceMultiplierFromUserAgent { get; private set; }

		// Token: 0x0600096D RID: 2413 RVA: 0x0003EE74 File Offset: 0x0003D074
		private MissionOar(MissionShip ownerShip, GameEntity entity, OarDeckParameters deckParameters, OarSidePhaseController phaseData)
		{
			this.OwnerShip = ownerShip;
			this.DeckParameters = deckParameters;
			this._ownerSceneCached = this.OwnerShip.Scene;
			MatrixFrame globalFrame = entity.GetGlobalFrame();
			MatrixFrame matrixFrame = this.OwnerShip.GameEntity.GetGlobalFrame().TransformToLocal(ref globalFrame);
			this._oarGateOffset = matrixFrame.origin;
			this._sidePhaseData = phaseData;
			this.VisualPhase = this._sidePhaseData.VisualPhase;
			this.ReRandomizeVisualParameters(-1);
			this._phaseDelayForSlowDown = 0f;
			this.Extraction = 1f;
			this.IsRetracting = false;
			this.IsUsed = true;
			this._slowDownPhaseMultiplier = 1f;
			this._slowDownPhaseDuration = 0f;
			this._timeLeftToCheckForCloseShipsForRetraction = 0f;
			this.ForceMultiplierFromUserAgent = 1f;
			if (!this._ownerSceneCached.IsEditorScene())
			{
				MatrixFrame identity = MatrixFrame.Identity;
				this._oarWaterParticleSmall = ParticleSystem.CreateParticleSystemAttachedToEntity("psys_naval_oar_on_move_small", ownerShip.GameEntity, ref identity);
				this._oarWaterParticleSmall.SetEnable(false);
			}
			for (int i = 0; i < 4; i++)
			{
				this._splashFoamDecals[i] = new MissionOar.OarFoamDecal();
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0003EFB4 File Offset: 0x0003D1B4
		private void ReRandomizeVisualParameters(int userAgentIndex)
		{
			uint num;
			if (userAgentIndex >= 0)
			{
				num = (uint)userAgentIndex;
			}
			else
			{
				num = (uint)((this._oarGateOffset.x + this._oarGateOffset.y + this._oarGateOffset.z) * 1000f);
			}
			this._oarEffectsRandom = new MBFastRandom(num);
			this._phaseDelayOffset = this._oarEffectsRandom.NextFloatRanged(-10f, 10f) * 0.017453292f;
			this._phaseDelayOffsetTimeScale = this._oarEffectsRandom.NextFloatRanged(0.5f, 1.2f);
			this._visualVerticalBaseAngleOffset = this._oarEffectsRandom.NextFloatRanged(-0.02617994f, 0.02617994f);
			this._visualVerticalAngleMultiplier = this._oarEffectsRandom.NextFloatRanged(1f, 1.1f);
			this._visualLateralAngleMultiplier = this._oarEffectsRandom.NextFloatRanged(0.95f, 1.01f);
			this._visualOarConstantRollAngle = this._oarEffectsRandom.NextFloatRanged(-0.05235988f, 0.05235988f);
			this._visualOarRollAnimationAngleFactor = this._oarEffectsRandom.NextFloatRanged(0.7f, 1f);
			this._visualOarRollAnimationIndex = this._oarEffectsRandom.Next(MissionOar.OarRollAnimManager.RollAnimations.Length);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0003F0DB File Offset: 0x0003D2DB
		public void SetUsed(bool newIsUsed, int userAgentIndex)
		{
			if (this.IsUsed != newIsUsed)
			{
				this.SetRetractOars(this.IsUsed);
				this.IsUsed = newIsUsed;
				if (this.IsUsed)
				{
					this.ReRandomizeVisualParameters(userAgentIndex);
				}
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0003F108 File Offset: 0x0003D308
		public void SetRetractOars(bool value)
		{
			this.IsRetracting = value;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0003F111 File Offset: 0x0003D311
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._slowDownPhaseMultiplier = slowDownMultiplier;
			this._slowDownPhaseDuration = slowDownDuration;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0003F124 File Offset: 0x0003D324
		public void OnTick(float dt)
		{
			float num = this.Extraction;
			if (this.IsRetracting)
			{
				num -= dt * this.DeckParameters.RetractionRate;
				num = MathF.Max(0f, num);
			}
			else
			{
				num += dt * this.DeckParameters.RetractionRate;
				num = MathF.Min(num, 1f);
			}
			this.Extraction = num;
			float num2 = 0f;
			if (!this.IsRetracted)
			{
				float currentTime = Mission.Current.CurrentTime;
				num2 = this._phaseDelayOffset * MathF.Sin(currentTime * this._phaseDelayOffsetTimeScale) * num;
			}
			float num3 = MBMath.WrapAngleSafe(this._sidePhaseData.VisualPhase + num2);
			if (this._slowDownPhaseDuration > 0f || this._phaseDelayForSlowDown != 0f)
			{
				this._slowDownPhaseDuration -= dt;
				if (this._slowDownPhaseDuration > 0f)
				{
					this._phaseDelayForSlowDown -= this._sidePhaseData.PhaseRate * dt * (1f - this._slowDownPhaseMultiplier);
					this._phaseDelayForSlowDown = MBMath.WrapAngleSafe(this._phaseDelayForSlowDown);
				}
				else
				{
					this._slowDownPhaseDuration = 0f;
					float phaseDelayForSlowDown = this._phaseDelayForSlowDown;
					this._phaseDelayForSlowDown += this._sidePhaseData.PhaseRate * dt * (1f - this._slowDownPhaseMultiplier);
					this._phaseDelayForSlowDown = MBMath.WrapAngleSafe(this._phaseDelayForSlowDown);
					if (phaseDelayForSlowDown * this._phaseDelayForSlowDown <= 0f && MathF.Abs(phaseDelayForSlowDown) < 1.5707964f && MathF.Abs(this._phaseDelayForSlowDown) < 1.5707964f)
					{
						this._phaseDelayForSlowDown = 0f;
					}
				}
			}
			num3 += this._phaseDelayForSlowDown;
			this.VisualPhase = MBMath.WrapAngleSafe(num3);
			this.TickFoamDecals(dt);
			MatrixFrame matrixFrame = this.OwnerShip.GlobalFrame;
			Vec3 vec = matrixFrame.TransformToParent(ref this._bladeContact);
			if (this.IsExtracted && MBMath.IsBetweenInclusive(this.VisualPhase, -0.87266463f, 0.87266463f))
			{
				if (this._wakeActive)
				{
					float lastSubmergedHeightFactorForActuators = this._sidePhaseData.GetLastSubmergedHeightFactorForActuators();
					if (this._sidePhaseData.CycleArcSizeMult > 0.5f && lastSubmergedHeightFactorForActuators > 0.01f)
					{
						float num4 = (1f - this._sidePhaseData.LastSlowDownFactor * this._sidePhaseData.LastSlowDownFactor * this._sidePhaseData.LastSlowDownFactor + 0.4f) * 0.25f * dt * lastSubmergedHeightFactorForActuators;
						this._ownerSceneCached.AddWaterWakeWithCapsule(this._lastGlobalBladeContact, 0.90000004f, vec, num4, num4, 0f);
					}
					if (lastSubmergedHeightFactorForActuators > 0.01f && this._sidePhaseData.CycleArcSizeMult > 0.5f && (MBMath.IsBetweenInclusive(this.VisualPhase, -0.87266463f, -0.5235988f) || MBMath.IsBetweenInclusive(this.VisualPhase, 0.17453295f, 0.87266463f)))
					{
						MatrixFrame globalFrame = this.OwnerShip.GameEntity.GetGlobalFrame();
						MatrixFrame identity = MatrixFrame.Identity;
						identity.rotation.s = globalFrame.rotation.s;
						if (this.GateOffset.x < 0f)
						{
							identity.rotation.s = identity.rotation.s * -1f;
						}
						identity.rotation.s.z = 0f;
						identity.rotation.s.Normalize();
						identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
						identity.origin = vec;
						identity.origin.z = this._ownerSceneCached.GetWaterLevelAtPosition(identity.origin.AsVec2, true, false);
						ParticleSystem oarWaterParticleSmall = this._oarWaterParticleSmall;
						matrixFrame = globalFrame.TransformToLocalNonOrthogonal(ref identity);
						oarWaterParticleSmall.SetLocalFrame(ref matrixFrame);
						this._oarWaterParticleSmall.SetEnable(true);
						if (!this._decalSpawned)
						{
							if (this._oarEffectsRandom.NextFloat() > 0.4f)
							{
								this.SpawnNewDecal(vec);
							}
							this._decalSpawned = true;
						}
					}
					else
					{
						this._oarWaterParticleSmall.SetEnable(false);
					}
				}
				this._wakeActive = true;
			}
			else
			{
				this._oarWaterParticleSmall.SetEnable(false);
				this._wakeActive = false;
				this._decalSpawned = false;
			}
			this._lastGlobalBladeContact = vec;
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0003F564 File Offset: 0x0003D764
		private void SpawnNewDecal(Vec3 spawnPosition)
		{
			Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this.OwnerShip.GameEntity, spawnPosition);
			Vec3 s = this.OwnerShip.GameEntity.GetGlobalFrame().rotation.s;
			MissionOar.OarFoamDecal oarFoamDecal = this._splashFoamDecals[this._nextDecalIndexToUse];
			if (oarFoamDecal._splashFoamDecal == null)
			{
				Decal decal = Decal.CreateDecal(null);
				decal.SetMaterial(Material.GetFromResource("decal_water_foam"));
				this.OwnerShip.GameEntity.Scene.AddDecalInstance(decal, "editor_set", true);
				oarFoamDecal._splashFoamDecal = decal;
			}
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = spawnPosition;
			identity.rotation.u = Vec3.Up;
			Vec3 vec = s;
			vec.z = 0f;
			vec.Normalize();
			identity.rotation.s = vec;
			identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
			identity.rotation.f.Normalize();
			identity.origin += (-0.5f + this._oarEffectsRandom.NextFloat()) * identity.rotation.f;
			identity.origin += (-0.5f + this._oarEffectsRandom.NextFloat()) * identity.rotation.s;
			oarFoamDecal._cumulativeDtTillStart = 0f;
			MathF.Clamp((linearVelocityAtGlobalPointForEntityWithDynamicBody.Length - 4f) / 8f, 0f, 1f);
			float num = 1f;
			oarFoamDecal._randomScale = (0.7f + this._oarEffectsRandom.NextFloat() * 0.6f) * num;
			oarFoamDecal._splashFoamDecal.Frame = identity;
			oarFoamDecal._splashFoamDecal.SetAlpha(0f);
			oarFoamDecal._currentFrame = identity;
			oarFoamDecal._baseRotation = oarFoamDecal._currentFrame.rotation;
			int num2 = this._oarEffectsRandom.Next(3);
			float num3 = (float)(num2 % 2) * 0.5f;
			float num4 = (float)(num2 / 2) * 0.5f;
			oarFoamDecal._splashFoamDecal.SetVectorArgument(num3, num4, -0.5f, -0.5f);
			float num5 = 0.1f * (-0.5f + this._oarEffectsRandom.NextFloat()) * 0.25f;
			float num6 = 0.2f * (0.9f + this._oarEffectsRandom.NextFloat() * 0.2f);
			oarFoamDecal._currentSpeed = linearVelocityAtGlobalPointForEntityWithDynamicBody * num6 + identity.rotation.s * linearVelocityAtGlobalPointForEntityWithDynamicBody.Length * num5;
			oarFoamDecal._lifeTimeRandomness = (-0.5f + this._oarEffectsRandom.NextFloat()) * 2f;
			float num7 = 3.1415927f * (2f * this._oarEffectsRandom.NextFloat() - 1f);
			float num8 = -0.34906584f * (0.8f + this._oarEffectsRandom.NextFloat() * 0.4f);
			oarFoamDecal._sideVectorStart = vec;
			oarFoamDecal._sideVectorStart.RotateAboutZ(num7);
			oarFoamDecal._sideVectorEnd = oarFoamDecal._sideVectorStart;
			oarFoamDecal._sideVectorEnd.RotateAboutZ(num8);
			oarFoamDecal._isLeft = true;
			Vec2 vec2;
			vec2..ctor(2.5f, 2.5f);
			oarFoamDecal._splashFoamDecal.OverrideRoadBoundaryP0(vec2);
			Vec2 vec3;
			vec3..ctor(this._oarEffectsRandom.NextFloat(), this._oarEffectsRandom.NextFloat());
			oarFoamDecal._splashFoamDecal.OverrideRoadBoundaryP1(vec3);
			this._nextDecalIndexToUse = (this._nextDecalIndexToUse + 1) % 4;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0003F900 File Offset: 0x0003DB00
		private void TickFoamDecals(float dt)
		{
			Vec3 vec;
			vec..ctor(0.65f, 1f, 1f, -1f);
			Vec3 vec2 = vec * 4.5f;
			foreach (MissionOar.OarFoamDecal oarFoamDecal in this._splashFoamDecals)
			{
				float num = 5.8f + oarFoamDecal._lifeTimeRandomness;
				float num2 = num - 1.05f;
				if (oarFoamDecal._splashFoamDecal != null && oarFoamDecal._cumulativeDtTillStart < num)
				{
					oarFoamDecal._cumulativeDtTillStart += dt;
					float num4;
					if (oarFoamDecal._cumulativeDtTillStart > 1.05f)
					{
						float num3 = oarFoamDecal._cumulativeDtTillStart - 1.05f;
						num4 = MathF.Clamp(1f - num3 / num2, 0f, 1f);
					}
					else
					{
						num4 = MathF.Clamp(oarFoamDecal._cumulativeDtTillStart / 1.05f, 0f, 1f);
					}
					float num5 = MathF.Pow(num4, 4f);
					oarFoamDecal._splashFoamDecal.SetAlpha(num5 * 0.17499998f + 0.475f);
					oarFoamDecal._currentFrame.origin.z = this._ownerSceneCached.GetWaterLevelAtPosition(oarFoamDecal._currentFrame.origin.AsVec2, true, false) - 0.15f;
					MissionOar.OarFoamDecal oarFoamDecal2 = oarFoamDecal;
					oarFoamDecal2._currentFrame.origin = oarFoamDecal2._currentFrame.origin + oarFoamDecal._currentSpeed * dt;
					Vec3 currentSpeed = oarFoamDecal._currentSpeed;
					float num6 = currentSpeed.Normalize();
					num6 = MathF.Max(num6 - dt * 0.5f, 0f);
					oarFoamDecal._currentSpeed = num6 * currentSpeed;
					float num7 = MathF.Clamp(oarFoamDecal._cumulativeDtTillStart / num, 0f, 1f);
					Vec3 vec3 = Vec3.Lerp(vec, vec2, num7) * oarFoamDecal._randomScale;
					float num8 = MathF.Clamp(oarFoamDecal._cumulativeDtTillStart / num, 0f, 1f);
					Vec3 s = Vec3.Slerp(oarFoamDecal._sideVectorStart, oarFoamDecal._sideVectorEnd, num8);
					s.Normalize();
					oarFoamDecal._currentFrame.rotation.s = s;
					oarFoamDecal._currentFrame.rotation.u = Vec3.Up;
					oarFoamDecal._currentFrame.rotation.f = -oarFoamDecal._currentFrame.rotation.s.CrossProductWithUp();
					oarFoamDecal._currentFrame.rotation.ApplyScaleLocal(ref vec3);
					oarFoamDecal._splashFoamDecal.Frame = oarFoamDecal._currentFrame;
				}
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0003FBA4 File Offset: 0x0003DDA4
		public void FixedUpdate(float fixedDt, in MatrixFrame shipGlobalFrame, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> nearbyShips)
		{
			if (!this.IsUsed)
			{
				this.IsRetracting = true;
				this._timeLeftToCheckForCloseShipsForRetraction = 0f;
			}
			else
			{
				this._timeLeftToCheckForCloseShipsForRetraction -= fixedDt;
				if (this._timeLeftToCheckForCloseShipsForRetraction < 0f)
				{
					this._timeLeftToCheckForCloseShipsForRetraction = this._oarEffectsRandom.NextFloatRanged(0.15f, 0.2f);
					this.IsRetracting = false;
					MatrixFrame matrixFrame = shipGlobalFrame;
					Vec3 vec = matrixFrame.TransformToParent(ref this._oarGateOffset);
					foreach (ValueTuple<MissionShip, OarSidePhaseController.OarSide> valueTuple in nearbyShips)
					{
						if (this._sidePhaseData.Side == valueTuple.Item2)
						{
							MissionShip item = valueTuple.Item1;
							Vec3 vec2 = item.GameEntity.GetBodyWorldTransform().TransformToLocal(ref vec);
							Vec3 closestPointToBoundingBox = item.Physics.GetClosestPointToBoundingBox(vec2);
							float num = this.DeckParameters.OarLength + this.DeckParameters.RetractionOffset;
							if (closestPointToBoundingBox.DistanceSquared(vec2) < num * num)
							{
								this.IsRetracting = true;
								break;
							}
						}
					}
				}
			}
			this._bladeContact = this.ComputeBladeContactPosition(true);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0003FCE4 File Offset: 0x0003DEE4
		public Vec3 ComputeBladeContactPosition(bool ignoreRetraction = true)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			return MissionOar.ComputeBladeContactPositionAux(this._oarGateOffset, this.DeckParameters, this._sidePhaseData.Phase, retraction, 0f, 1f, 1f);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0003FD30 File Offset: 0x0003DF30
		public Vec3 ComputeBladeVisualContactPosition(bool ignoreRetraction = true)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			float verticalBaseAngleOffset = this._sidePhaseData.VisualVerticalBaseAngleOffsetFromShipRoll + this._visualVerticalBaseAngleOffset;
			float verticalAngleMultiplier = this._sidePhaseData.CycleArcSizeMult * this._visualVerticalAngleMultiplier;
			float visualLateralAngleMultiplier = this._visualLateralAngleMultiplier;
			return MissionOar.ComputeBladeContactPositionAux(this._oarGateOffset, this.DeckParameters, this.VisualPhase, retraction, verticalBaseAngleOffset, verticalAngleMultiplier, visualLateralAngleMultiplier);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0003FD98 File Offset: 0x0003DF98
		public static Vec3 ComputeBladeContactPositionAux(in Vec3 gateOffset, OarDeckParameters deckParameters, float phase = 0f, float retraction = 1f, float verticalBaseAngleOffset = 0f, float verticalAngleMultiplier = 1f, float lateralAngleMultiplier = 1f)
		{
			int num = MathF.Sign(gateOffset.x);
			Vec3 vec;
			vec..ctor((float)num * deckParameters.OarLength * retraction, 0f, 0f, -1f);
			float verticalRotationAngle = deckParameters.VerticalRotationAngle * verticalAngleMultiplier;
			float lateralRotationAngle = deckParameters.LateralRotationAngle * lateralAngleMultiplier;
			float num2 = (float)num * MissionOar.GetVerticalAngle(phase, deckParameters.VerticalBaseAngle + verticalBaseAngleOffset, verticalRotationAngle);
			float num3 = (float)num * MissionOar.GetLateralAngle(phase, deckParameters.LateralBaseAngle, lateralRotationAngle);
			float num4;
			float num5;
			MathF.SinCos(num2, ref num4, ref num5);
			vec.z = -vec.x * num4;
			vec.x *= num5;
			MathF.SinCos(num3, ref num4, ref num5);
			vec.y = vec.x * num4;
			vec.x *= num5;
			return gateOffset + vec;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0003FE68 File Offset: 0x0003E068
		public Vec3 ComputeBladeContactVelocity(bool ignoreRetraction = false)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			return MissionOar.ComputeBladeContactVelocityAux(this.DeckParameters, this._sidePhaseData.Phase, this._sidePhaseData.PhaseRate, retraction);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0003FEA8 File Offset: 0x0003E0A8
		public static Vec3 ComputeBladeContactVelocityAux(OarDeckParameters deckParameters, float phase, float phaseRate, float retraction = 1f)
		{
			float verticalAngle = MissionOar.GetVerticalAngle(phase, deckParameters.VerticalBaseAngle, deckParameters.VerticalRotationAngle);
			float lateralAngle = MissionOar.GetLateralAngle(phase, deckParameters.LateralBaseAngle, deckParameters.LateralRotationAngle);
			float num = MathF.Sin(-phase) * deckParameters.VerticalRotationAngle * phaseRate;
			float num2 = -MathF.Cos(-phase) * deckParameters.LateralRotationAngle * phaseRate;
			float num3 = MathF.Sin(verticalAngle);
			float num4 = MathF.Cos(verticalAngle);
			float num5 = MathF.Sin(lateralAngle);
			float num6 = MathF.Cos(lateralAngle);
			float num7 = retraction * deckParameters.OarLength;
			float num8 = -num7 * num3 * num * num6 - num7 * num4 * num5 * num2;
			float num9 = -num7 * num3 * num * num5 + num7 * num4 * num6 * num2;
			float num10 = -num7 * num4 * num;
			return new Vec3(num8, num9, num10, -1f);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0003FF69 File Offset: 0x0003E169
		public static float GetVerticalAngle(float phase, float verticalBaseAngle, float verticalRotationAngle)
		{
			return verticalBaseAngle + MathF.Cos(-phase) * verticalRotationAngle;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0003FF76 File Offset: 0x0003E176
		public static float GetLateralAngle(float phase, float lateralBaseAngle, float lateralRotationAngle)
		{
			return lateralBaseAngle + MathF.Sin(-phase) * lateralRotationAngle;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0003FF83 File Offset: 0x0003E183
		public static MissionOar CreateShipOar(MissionShip ownerShip, GameEntity entity, OarDeckParameters deckParameters, OarSidePhaseController sidePhase)
		{
			return new MissionOar(ownerShip, entity, deckParameters, sidePhase);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0003FF90 File Offset: 0x0003E190
		public MatrixFrame ComputeOarEntityFrame(float dt, in MatrixFrame oarMachineLocalFrame, in MatrixFrame oarEntityLocalFrame, in MatrixFrame _oarExtractedEntitialFrame, in MatrixFrame _oarRetractedEntitialFrame, float _lastIdleTime, bool forUnmanned)
		{
			Vec3 vec = this.ComputeBladeVisualContactPosition(true);
			MatrixFrame matrixFrame = oarMachineLocalFrame;
			Vec3 vec2 = matrixFrame.TransformToLocal(ref vec);
			Mat3 mat;
			if (this.IsExtracted)
			{
				float currentTime = Mission.Current.CurrentTime;
				MatrixFrame matrixFrame2 = _oarExtractedEntitialFrame;
				matrixFrame2.rotation.f = vec2 - matrixFrame2.origin;
				matrixFrame2.rotation.Orthonormalize();
				float num = this._phaseDelayOffset * MathF.Sin(currentTime * this._phaseDelayOffsetTimeScale);
				float num2 = this.ComputeOarRollAccordingToPhase(MBMath.WrapAngleSafe(num + this.VisualPhase)) * this._visualOarRollAnimationAngleFactor + this._visualOarConstantRollAngle;
				if (this._sidePhaseData.Side == OarSidePhaseController.OarSide.Left)
				{
					num2 *= -1f;
				}
				matrixFrame2.rotation.RotateAboutForward(num2);
				float num3 = currentTime - _lastIdleTime;
				if (num3 < 1.5f)
				{
					Quaternion quaternion = matrixFrame2.rotation.ToQuaternion();
					mat = _oarExtractedEntitialFrame.rotation;
					Quaternion quaternion2 = mat.ToQuaternion();
					matrixFrame2.rotation = Quaternion.Slerp(quaternion2, quaternion, num3 / 1.5f).ToMat3();
					matrixFrame2.rotation.Orthonormalize();
				}
				return matrixFrame2;
			}
			Vec3 vec3;
			if (this.IsRetracted)
			{
				MatrixFrame matrixFrame3 = _oarRetractedEntitialFrame;
				if (forUnmanned)
				{
					Vec2 asVec = matrixFrame3.origin.AsVec2;
					vec3 = _oarExtractedEntitialFrame.origin;
					Vec2 vec4 = asVec - vec3.AsVec2;
					matrixFrame3.origin.z = _oarExtractedEntitialFrame.origin.z + (float)MathF.Sign(Vec2.DotProduct(matrixFrame3.rotation.f.AsVec2, vec4)) * (vec4.Length / matrixFrame3.rotation.f.AsVec2.Length) * matrixFrame3.rotation.f.z;
				}
				else
				{
					float z = _oarExtractedEntitialFrame.origin.z;
					Vec2 asVec2 = matrixFrame3.origin.AsVec2;
					vec3 = _oarExtractedEntitialFrame.origin;
					matrixFrame3.origin.z = z + asVec2.Distance(vec3.AsVec2) / matrixFrame3.rotation.f.AsVec2.Length * matrixFrame3.rotation.f.z;
				}
				return matrixFrame3;
			}
			mat = oarEntityLocalFrame.rotation;
			Quaternion quaternion3 = mat.ToQuaternion();
			Quaternion quaternion4;
			if (!this.IsRetracting)
			{
				mat = _oarExtractedEntitialFrame.rotation;
				quaternion4 = mat.ToQuaternion();
			}
			else
			{
				mat = _oarRetractedEntitialFrame.rotation;
				quaternion4 = mat.ToQuaternion();
			}
			Quaternion quaternion5 = quaternion4;
			mat = Quaternion.Slerp(quaternion5, quaternion3, MathF.Pow(2f, dt * -3f)).ToMat3();
			vec3 = Vec3.Lerp(_oarRetractedEntitialFrame.origin, _oarExtractedEntitialFrame.origin, this.Extraction);
			MatrixFrame matrixFrame4 = new MatrixFrame(ref mat, ref vec3);
			matrixFrame4.rotation.Orthonormalize();
			if (forUnmanned)
			{
				Vec2 asVec3 = matrixFrame4.origin.AsVec2;
				vec3 = _oarExtractedEntitialFrame.origin;
				Vec2 vec5 = asVec3 - vec3.AsVec2;
				matrixFrame4.origin.z = _oarExtractedEntitialFrame.origin.z + (float)MathF.Sign(Vec2.DotProduct(matrixFrame4.rotation.f.AsVec2, vec5)) * (vec5.Length / matrixFrame4.rotation.f.AsVec2.Length) * matrixFrame4.rotation.f.z;
			}
			else
			{
				float z2 = _oarExtractedEntitialFrame.origin.z;
				Vec2 asVec2 = matrixFrame4.origin.AsVec2;
				vec3 = _oarExtractedEntitialFrame.origin;
				matrixFrame4.origin.z = z2 + asVec2.Distance(vec3.AsVec2) / matrixFrame4.rotation.f.AsVec2.Length * matrixFrame4.rotation.f.z;
			}
			return matrixFrame4;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0004036C File Offset: 0x0003E56C
		private float ComputeOarRollAccordingToPhase(float phase)
		{
			MissionOar.OarRollAnimKeyFrame[] array = MissionOar.OarRollAnimManager.RollAnimations[this._visualOarRollAnimationIndex];
			float num = (phase + 3.1415927f) / 6.2831855f;
			if (num >= 1f)
			{
				num -= 1f;
			}
			float result = 0f;
			for (int i = 0; i < array.Length - 1; i++)
			{
				MissionOar.OarRollAnimKeyFrame oarRollAnimKeyFrame = array[i];
				MissionOar.OarRollAnimKeyFrame oarRollAnimKeyFrame2 = array[i + 1];
				if (oarRollAnimKeyFrame.KeyProgress <= num && num < oarRollAnimKeyFrame2.KeyProgress)
				{
					float num2 = oarRollAnimKeyFrame2.KeyProgress - oarRollAnimKeyFrame.KeyProgress;
					float num3 = (num - oarRollAnimKeyFrame.KeyProgress) / num2;
					result = MathF.Lerp(oarRollAnimKeyFrame.RollAngleInRad, oarRollAnimKeyFrame2.RollAngleInRad, num3, 1E-05f);
					break;
				}
			}
			return result;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0004041F File Offset: 0x0003E61F
		public void SetOarForceMultiplierFromUserAgent(float forceMultiplierFromUserAgent)
		{
			this.ForceMultiplierFromUserAgent = forceMultiplierFromUserAgent;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00040428 File Offset: 0x0003E628
		public void OnPilotAssignedDuringSpawn()
		{
			this.IsRetracting = false;
			this.Extraction = 1f;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0004043C File Offset: 0x0003E63C
		public bool IsInRowingMotion()
		{
			return this._sidePhaseData.IsInRowingMotion();
		}

		// Token: 0x0400055B RID: 1371
		private const int numberOfFoamDecals = 4;

		// Token: 0x0400055E RID: 1374
		private float _phaseDelayForSlowDown;

		// Token: 0x0400055F RID: 1375
		private float _phaseDelayOffset;

		// Token: 0x04000560 RID: 1376
		private float _phaseDelayOffsetTimeScale;

		// Token: 0x04000561 RID: 1377
		private float _visualVerticalBaseAngleOffset;

		// Token: 0x04000562 RID: 1378
		private float _visualVerticalAngleMultiplier;

		// Token: 0x04000563 RID: 1379
		private float _visualLateralAngleMultiplier;

		// Token: 0x04000564 RID: 1380
		private float _visualOarConstantRollAngle;

		// Token: 0x04000565 RID: 1381
		private float _visualOarRollAnimationAngleFactor;

		// Token: 0x04000566 RID: 1382
		private int _visualOarRollAnimationIndex;

		// Token: 0x04000567 RID: 1383
		private float _slowDownPhaseMultiplier;

		// Token: 0x04000568 RID: 1384
		private float _slowDownPhaseDuration;

		// Token: 0x0400056C RID: 1388
		private MissionOar.OarFoamDecal[] _splashFoamDecals = new MissionOar.OarFoamDecal[4];

		// Token: 0x0400056D RID: 1389
		private int _nextDecalIndexToUse;

		// Token: 0x0400056E RID: 1390
		private Vec3 _bladeContact = Vec3.Invalid;

		// Token: 0x0400056F RID: 1391
		private readonly Vec3 _oarGateOffset;

		// Token: 0x04000570 RID: 1392
		private OarSidePhaseController _sidePhaseData;

		// Token: 0x04000572 RID: 1394
		private float _timeLeftToCheckForCloseShipsForRetraction;

		// Token: 0x04000574 RID: 1396
		private Vec3 _lastGlobalBladeContact;

		// Token: 0x04000575 RID: 1397
		private ParticleSystem _oarWaterParticleSmall;

		// Token: 0x04000576 RID: 1398
		private bool _wakeActive;

		// Token: 0x04000577 RID: 1399
		private bool _decalSpawned;

		// Token: 0x04000578 RID: 1400
		private MBFastRandom _oarEffectsRandom;

		// Token: 0x04000579 RID: 1401
		private Scene _ownerSceneCached;

		// Token: 0x020001DE RID: 478
		private class OarFoamDecal
		{
			// Token: 0x0600189D RID: 6301 RVA: 0x000A0FFC File Offset: 0x0009F1FC
			internal OarFoamDecal()
			{
				this._splashFoamDecal = null;
				this._currentFrame = MatrixFrame.Identity;
				this._cumulativeDtTillStart = 0f;
				this._randomScale = 1f;
				this._currentSpeed = Vec3.Zero;
				this._isLeft = false;
				this._lifeTimeRandomness = 0f;
				this._sideVectorStart = Vec3.Zero;
				this._sideVectorEnd = Vec3.Zero;
			}

			// Token: 0x04000D5B RID: 3419
			internal Decal _splashFoamDecal;

			// Token: 0x04000D5C RID: 3420
			internal MatrixFrame _currentFrame;

			// Token: 0x04000D5D RID: 3421
			internal Mat3 _baseRotation;

			// Token: 0x04000D5E RID: 3422
			internal Vec3 _sideVectorStart;

			// Token: 0x04000D5F RID: 3423
			internal Vec3 _sideVectorEnd;

			// Token: 0x04000D60 RID: 3424
			internal float _cumulativeDtTillStart;

			// Token: 0x04000D61 RID: 3425
			internal float _randomScale;

			// Token: 0x04000D62 RID: 3426
			internal Vec3 _currentSpeed;

			// Token: 0x04000D63 RID: 3427
			internal float _lifeTimeRandomness;

			// Token: 0x04000D64 RID: 3428
			internal bool _isLeft;
		}

		// Token: 0x020001DF RID: 479
		private struct OarRollAnimKeyFrame
		{
			// Token: 0x0600189E RID: 6302 RVA: 0x000A106A File Offset: 0x0009F26A
			public OarRollAnimKeyFrame(float keyProgress, float rollAngleInRad)
			{
				this.KeyProgress = keyProgress;
				this.RollAngleInRad = rollAngleInRad;
			}

			// Token: 0x04000D65 RID: 3429
			public float KeyProgress;

			// Token: 0x04000D66 RID: 3430
			public float RollAngleInRad;
		}

		// Token: 0x020001E0 RID: 480
		private static class OarRollAnimManager
		{
			// Token: 0x04000D67 RID: 3431
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(0.15f, 0.31415927f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.73f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.2217305f)
			};

			// Token: 0x04000D68 RID: 3432
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim2 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000D69 RID: 3433
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim3 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0f),
				new MissionOar.OarRollAnimKeyFrame(0.75f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.88f, -1.0471976f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.2217305f)
			};

			// Token: 0x04000D6A RID: 3434
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim4 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.27f, 0.5235988f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.5235988f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000D6B RID: 3435
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim5 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.27f, 0.17453292f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.77f, -0.43633232f),
				new MissionOar.OarRollAnimKeyFrame(1f, -0.34906584f)
			};

			// Token: 0x04000D6C RID: 3436
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim6 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.15f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.55f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000D6D RID: 3437
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim7 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.4835298f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.61086524f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.4835298f)
			};

			// Token: 0x04000D6E RID: 3438
			public static readonly MissionOar.OarRollAnimKeyFrame[][] RollAnimations = new MissionOar.OarRollAnimKeyFrame[][]
			{
				MissionOar.OarRollAnimManager.rollAnim,
				MissionOar.OarRollAnimManager.rollAnim2,
				MissionOar.OarRollAnimManager.rollAnim3,
				MissionOar.OarRollAnimManager.rollAnim4,
				MissionOar.OarRollAnimManager.rollAnim5,
				MissionOar.OarRollAnimManager.rollAnim6,
				MissionOar.OarRollAnimManager.rollAnim7
			};
		}
	}
}
