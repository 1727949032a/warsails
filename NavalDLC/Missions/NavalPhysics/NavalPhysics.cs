using System;
using System.Linq;
using System.Runtime.InteropServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000BA RID: 186
	[ScriptComponentParams("ship_visual_only", "")]
	public class NavalPhysics : ScriptComponentBehavior
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0006696A File Offset: 0x00064B6A
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00066972 File Offset: 0x00064B72
		public bool IsInitialized { get; private set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0006697B File Offset: 0x00064B7B
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00066983 File Offset: 0x00064B83
		public Vec3 PhysicsBoundingBoxWithChildrenSize { get; private set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0006698C File Offset: 0x00064B8C
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00066994 File Offset: 0x00064B94
		public Vec3 PhysicsBoundingBoxSizeWithoutChildren { get; private set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0006699D File Offset: 0x00064B9D
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x000669A5 File Offset: 0x00064BA5
		public BoundingBox PhysicsBoundingBoxWithChildren { get; private set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x000669AE File Offset: 0x00064BAE
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x000669B6 File Offset: 0x00064BB6
		public BoundingBox PhysicsBoundingBoxWithoutChildren { get; private set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x000669BF File Offset: 0x00064BBF
		public float Mass
		{
			get
			{
				return this._cachedMass;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x000669C8 File Offset: 0x00064BC8
		public Vec3 LocalCenterOfMass
		{
			get
			{
				return base.GameEntity.CenterOfMass;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000669E3 File Offset: 0x00064BE3
		public Vec3 MassSpaceInertia
		{
			get
			{
				return GameEntityPhysicsExtensions.GetMassSpaceInertia(base.GameEntity);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000669F0 File Offset: 0x00064BF0
		public ref readonly NavalPhysics.NavalPhysicsParameters PhysicsParameters
		{
			get
			{
				return ref this._physicsParameters;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000669F8 File Offset: 0x00064BF8
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x00066A00 File Offset: 0x00064C00
		public NavalPhysics.SinkingState NavalSinkingState { get; private set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00066A09 File Offset: 0x00064C09
		private float StabilitySubmergedVolume
		{
			get
			{
				return this.Mass / (NavalPhysics.GetWaterDensity() * this._physicsParameters.FloatingForceMultiplier);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x00066A23 File Offset: 0x00064C23
		public float FloatingForceMultiplierWhenDamaged
		{
			get
			{
				return this.StabilitySubmergedVolume / (this._totalFloaterVolumeCached * this._physicsParameters.MaximumSubmergedVolumeRatio);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00066A3E File Offset: 0x00064C3E
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x00066A46 File Offset: 0x00064C46
		public float StabilitySubmergedHeightOfShip { get; private set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00066A4F File Offset: 0x00064C4F
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00066A57 File Offset: 0x00064C57
		public float LastSubmergedHeightFactorForActuators { get; private set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00066A60 File Offset: 0x00064C60
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00066A68 File Offset: 0x00064C68
		public LinearFrictionTerm LinearDragTerm { get; private set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00066A71 File Offset: 0x00064C71
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00066A79 File Offset: 0x00064C79
		public LinearFrictionTerm LinearDampingTerm { get; private set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x00066A82 File Offset: 0x00064C82
		public float MinFloaterEntitialBottomPos
		{
			get
			{
				return this._minFloaterEntitialBottomPos;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00066A8A File Offset: 0x00064C8A
		public float MaxFloaterEntitialTopPos
		{
			get
			{
				return this._maxFloaterEntitialTopPos;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00066A92 File Offset: 0x00064C92
		public float AngularDragYSideComponentTerm
		{
			get
			{
				return this._angularDragYSideComponentTerm;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00066A9A File Offset: 0x00064C9A
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x00066AA2 File Offset: 0x00064CA2
		public LinearFrictionTerm ConstantLinearDampingTerm { get; private set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00066AAB File Offset: 0x00064CAB
		public float AngularDampingYSideComponentTerm
		{
			get
			{
				return this._angularDampingYSideComponentTerm;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00066AB3 File Offset: 0x00064CB3
		public Vec3 LinearVelocity
		{
			get
			{
				return GameEntityPhysicsExtensions.GetLinearVelocity(base.GameEntity);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00066AC0 File Offset: 0x00064CC0
		public Vec3 AngularVelocity
		{
			get
			{
				return GameEntityPhysicsExtensions.GetAngularVelocity(base.GameEntity);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00066ACD File Offset: 0x00064CCD
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00066AD5 File Offset: 0x00064CD5
		public bool IsAnchored { get; private set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00066ADE File Offset: 0x00064CDE
		public MatrixFrame AnchorGlobalFrame
		{
			get
			{
				return this._anchorGlobalFrame;
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00066B10 File Offset: 0x00064D10
		protected override void OnEditorInit()
		{
			this._ownScene = base.GameEntity.Scene;
			if (this._ownScene.GetEnginePhysicsEnabled())
			{
				if (!this.IsInitialized && !base.GameEntity.HasScriptOfType<MissionShip>())
				{
					this.OnInit();
					return;
				}
			}
			else
			{
				this.IsInitialized = false;
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00066B64 File Offset: 0x00064D64
		protected override void OnInit()
		{
			if (!this.IsInitialized && base.GameEntity.GetFirstScriptOfType<MissionShip>() == null)
			{
				this.StabilitySubmergedHeightOfShip = 0f;
				this._weightedAgentsPosition = Vec3.Zero;
				this._totalMass = 0f;
				this._committedWeightedAgentsPosition = Vec3.Zero;
				this._committedTotalMass = 0f;
				CustomNavalPhysicsParameters customNavalPhysicsParameters = base.GameEntity.GetFirstScriptOfType<CustomNavalPhysicsParameters>() ?? new CustomNavalPhysicsParameters();
				ShipPhysicsReference basePhysicsRef = customNavalPhysicsParameters.BehaveLikeShip ? ShipPhysicsReference.Default : ShipPhysicsReference.DefaultDebris;
				NavalPhysics.NavalPhysicsParameters physicsParameters = new NavalPhysics.NavalPhysicsParameters
				{
					OverrideMass = 0f,
					MassMultiplier = 1f,
					MomentOfInertiaMultiplier = Vec3.One,
					FloatingForceMultiplier = customNavalPhysicsParameters.FloatingForceMultiplier,
					LinearFrictionMultiplier = new LinearFrictionTerm(customNavalPhysicsParameters.LinearFrictionMultiplierRight, customNavalPhysicsParameters.LinearFrictionMultiplierLeft, customNavalPhysicsParameters.LinearFrictionMultiplierForward, customNavalPhysicsParameters.LinearFrictionMultiplierBackward, customNavalPhysicsParameters.LinearFrictionMultiplierUp, customNavalPhysicsParameters.LinearFrictionMultiplierDown),
					AngularFrictionMultiplier = customNavalPhysicsParameters.AngularFrictionMultiplier,
					MaximumSubmergedVolumeRatio = 0.7f,
					ForwardDragMultiplier = 1f,
					TorqueMultiplierOfLateralBuoyantForces = 1f,
					TorqueMultiplierOfVerticalBuoyantForces = Vec3.One,
					UpSideDownFrictionMultiplier = 1f,
					MaxLinearSpeedForLateralDragCenterShift = 1E+09f,
					MaxLateralDragShift = 0f,
					LateralDragShiftCriticalAngle = 1f,
					StepAgentWeightMultiplier = 1f,
					MakeAgentsStepToEntityEvenUnderWater = false
				};
				this.Initialize(physicsParameters, basePhysicsRef);
			}
			this._ownScene = base.GameEntity.Scene;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00066CFC File Offset: 0x00064EFC
		protected override void OnPreInit()
		{
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("batched_physics_entity");
			if (firstChildEntityWithTag != WeakGameEntity.Invalid)
			{
				GameEntityPhysicsExtensions.CreateVariableRatePhysics(firstChildEntityWithTag, true);
			}
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				if (weakGameEntity != firstChildEntityWithTag)
				{
					GameEntityPhysicsExtensions.CreateVariableRatePhysics(weakGameEntity, true);
				}
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00066D84 File Offset: 0x00064F84
		protected override void OnRemoved(int removeReason)
		{
			if (this._floaterVolumeDataPinnedPointer != UIntPtr.Zero)
			{
				this._floaterVolumeDataPinnedGCHandler.Free();
				this._floaterVolumeDataPinnedPointer = UIntPtr.Zero;
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00066DB0 File Offset: 0x00064FB0
		public void Initialize(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			if (base.GameEntity.GetScriptComponents<NavalPhysics>().Count<NavalPhysics>() != 1)
			{
				return;
			}
			this._shipForceRecord = ShipForceRecord.None();
			this._continuousDriftForceData.Initialize();
			this.UpdateShipPhysics(physicsParameters, basePhysicsRef);
			this.LoadFloaterVolumes();
			this.PreComputeAngularDragTerms(out this.AngularDampingTerm, out this.AngularDragTerm, out this._angularDampingYSideComponentTerm, out this._angularDragYSideComponentTerm);
			if (!physicsParameters.MakeAgentsStepToEntityEvenUnderWater)
			{
				base.GameEntity.AddBodyFlags(-1073741824, true);
			}
			base.GameEntity.Scene.SetFixedTickCallbackActive(true);
			this.IsInitialized = true;
			this.IsAnchored = false;
			this._anchorGlobalFrame = MatrixFrame.Zero;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00066E5F File Offset: 0x0006505F
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 52;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x00066E63 File Offset: 0x00065063
		protected override void OnSaveAsPrefab()
		{
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x00066E65 File Offset: 0x00065065
		public static float GetAirDensity()
		{
			return GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity();
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00066E76 File Offset: 0x00065076
		public static float GetWaterDensity()
		{
			return GameModels.Instance.ShipPhysicsParametersModel.GetWaterDensity();
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00066E88 File Offset: 0x00065088
		public void CheckPrefab()
		{
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num = base.GameEntity.Mass * 9.806f * 1.01f;
			float num2 = this._totalFloaterVolumeCached * waterDensity * 9.806f * this._physicsParameters.FloatingForceMultiplier * this.FloatingForceMultiplierWhenDamaged;
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00066EDE File Offset: 0x000650DE
		public void OnShipObjectUpdated(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			this.UpdateShipPhysics(physicsParameters, basePhysicsRef);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00066EE8 File Offset: 0x000650E8
		public void SetShipForceRecord(in ShipForceRecord record)
		{
			this._shipForceRecord = record;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00066EF6 File Offset: 0x000650F6
		public void SetContinuousDriftSpeed(float driftSpeed)
		{
			this._continuousDriftForceData.DriftSpeed = driftSpeed;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00066F04 File Offset: 0x00065104
		public void SetAnchor(bool isAnchored, bool anchorInPlace = false, float forceMultiplier = 1f)
		{
			this.IsAnchored = isAnchored;
			if (this.IsAnchored)
			{
				if (this._anchorGlobalFrame.IsZero || anchorInPlace)
				{
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					Vec2 asVec = globalFrame.origin.AsVec2;
					Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
					this.SetAnchorFrame(asVec, vec, forceMultiplier);
					return;
				}
			}
			else
			{
				this._anchorGlobalFrame = MatrixFrame.Zero;
				this._anchorForceMultiplier = 1f;
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00066F88 File Offset: 0x00065188
		public void SetAnchorFrame(in Vec2 position, in Vec2 direction, float forceMultiplier = 1f)
		{
			float waterLevelAtPosition = base.GameEntity.Scene.GetWaterLevelAtPosition(position, true, false);
			Vec2 vec = position;
			this._anchorGlobalFrame.origin = vec.ToVec3(waterLevelAtPosition);
			vec = direction;
			this._anchorGlobalFrame.rotation.f = vec.ToVec3(0f);
			this._anchorGlobalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			this._anchorForceMultiplier = forceMultiplier;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00067008 File Offset: 0x00065208
		protected override void OnParallelFixedTick(float fixedDt)
		{
			if (!GameEntityPhysicsExtensions.HasDynamicRigidBodyAndActiveSimulation(base.GameEntity))
			{
				return;
			}
			base.GameEntity.GetBodyWorldTransform();
			TWSharedMutexReadLock twsharedMutexReadLock;
			twsharedMutexReadLock..ctor(Scene.PhysicsAndRayCastLock);
			Vec3 linearVelocity;
			Vec3 angularVelocity;
			Vec3 massSpaceInertia;
			try
			{
				linearVelocity = this.LinearVelocity;
				angularVelocity = this.AngularVelocity;
				massSpaceInertia = this.MassSpaceInertia;
			}
			finally
			{
				twsharedMutexReadLock.Dispose();
			}
			if (this.IsAnchored)
			{
				float waterLevelAtPosition = base.GameEntity.Scene.GetWaterLevelAtPosition(this._anchorGlobalFrame.origin.AsVec2, true, false);
				this._anchorGlobalFrame.origin.z = waterLevelAtPosition;
			}
			this.UpdateFloaterVolumeData();
			this.TickFloaterDurabilities(fixedDt);
			this.FillWaterHeightQueryResultsIterative();
			this.ComputeBuoyancyForces(fixedDt, linearVelocity, angularVelocity);
			this.ComputeDragForces(fixedDt, linearVelocity, angularVelocity, massSpaceInertia);
			this.ComputeContinuousDriftForce(fixedDt);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x000670E8 File Offset: 0x000652E8
		protected override void OnFixedTick(float fixedDt)
		{
			if (!GameEntityPhysicsExtensions.HasDynamicRigidBodyAndActiveSimulation(base.GameEntity))
			{
				return;
			}
			this.LastSubmergedHeightFactorForActuators = this._buoyancyComputationResult.SubmergedHeightFactor;
			Vec3 vec = MBGlobals.GravitationalAcceleration * this.Mass;
			this.ApplyForceToDynamicBody(vec, 0);
			this.ApplyAgentForces();
			this.ApplyBuoyancyForces();
			this.ApplyDragForces();
			this.ApplyActuatorForces();
			this.ApplyAnchorForces();
			this.ApplyContinuousDriftForce();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00067154 File Offset: 0x00065354
		protected override void OnEditorTick(float dt)
		{
			if (base.GameEntity.Scene.GetEnginePhysicsEnabled())
			{
				if (!this.IsInitialized && !base.GameEntity.HasScriptOfType<MissionShip>())
				{
					this.OnInit();
					return;
				}
			}
			else
			{
				this.IsInitialized = false;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0006719C File Offset: 0x0006539C
		public void ApplyGlobalForceAtLocalPos(in Vec3 localPos, in Vec3 globalForceVec, GameEntityPhysicsExtensions.ForceMode forceMode = 0)
		{
			GameEntityPhysicsExtensions.ApplyGlobalForceAtLocalPosToDynamicBody(base.GameEntity, localPos, globalForceVec, forceMode);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x000671B6 File Offset: 0x000653B6
		public void ApplyLocalForceAtLocalPos(in Vec3 localPos, in Vec3 localForceVec, GameEntityPhysicsExtensions.ForceMode forceMode = 0)
		{
			GameEntityPhysicsExtensions.ApplyLocalForceAtLocalPosToDynamicBody(base.GameEntity, localPos, localForceVec, forceMode);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000671D0 File Offset: 0x000653D0
		public void ApplyForceToDynamicBody(in Vec3 forceVec, GameEntityPhysicsExtensions.ForceMode forceMode = 0)
		{
			GameEntityPhysicsExtensions.ApplyForceToDynamicBody(base.GameEntity, forceVec, forceMode);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x000671E4 File Offset: 0x000653E4
		public void ApplyTorque(in Vec3 torqueVec, GameEntityPhysicsExtensions.ForceMode forceMode = 0)
		{
			GameEntityPhysicsExtensions.ApplyTorqueToDynamicBody(base.GameEntity, torqueVec, forceMode);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000671F8 File Offset: 0x000653F8
		public MatrixFrame GetGlobalMassFrame()
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame result;
			result.rotation = bodyWorldTransform.rotation;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			result.origin = bodyWorldTransform.TransformToParent(ref localCenterOfMass);
			return result;
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0006723C File Offset: 0x0006543C
		public Vec3 GetClosestPointToBoundingBox(in Vec3 localPoint)
		{
			Vec3 min = this.PhysicsBoundingBoxWithoutChildren.min;
			Vec3 max = this.PhysicsBoundingBoxWithoutChildren.max;
			float num = Math.Max(min.x, Math.Min(max.x, localPoint.x));
			float num2 = Math.Max(min.y, Math.Min(max.y, localPoint.y));
			float num3 = Math.Max(min.z, Math.Min(max.z, localPoint.z));
			return new Vec3(num, num2, num3, -1f);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000672C3 File Offset: 0x000654C3
		public void SetTargetDurabilityOfPart(int part, float targetDurability)
		{
			this._shipPartsTargetDurabilities[part] = MathF.Max(0.01f, MathF.Min(this._shipPartsTargetDurabilities[part], targetDurability));
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000672E8 File Offset: 0x000654E8
		private void SetTargetDurabilityToAdjacentParts(int part, float targetDurability)
		{
			if (part - 1 >= 0 && part % 2 - (part - 1) % 2 == 1)
			{
				this.SetTargetDurabilityOfPart(part - 1, targetDurability);
			}
			if (part + 1 < 6 && (part + 1) % 2 - part % 2 == 1)
			{
				this.SetTargetDurabilityOfPart(part + 1, targetDurability);
			}
			if (part - 2 >= 0)
			{
				this.SetTargetDurabilityOfPart(part - 2, targetDurability);
			}
			if (part + 2 < 6)
			{
				this.SetTargetDurabilityOfPart(part + 2, targetDurability);
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00067350 File Offset: 0x00065550
		private void TickFloaterDurabilities(float fixedDt)
		{
			float floatingForceMultiplierWhenDamaged = this.FloatingForceMultiplierWhenDamaged;
			for (int i = 0; i < 6; i++)
			{
				float num = (this.NavalSinkingState != NavalPhysics.SinkingState.Floating) ? this._shipPartsTargetDurabilities[i] : MathF.Max(this._shipPartsTargetDurabilities[i], floatingForceMultiplierWhenDamaged);
				if (num < this._shipPartsDurabilities[i])
				{
					this._shipPartsDurabilities[i] = MathF.Max(num, this._shipPartsDurabilities[i] - 0.2f * fixedDt * MathF.Max(0.5f, this._shipPartsDurabilities[i]));
					float targetDurability = (this._shipPartsDurabilities[i] <= 0.01f) ? 0.01f : MathF.Min(1f, 1f - (1f - this._shipPartsDurabilities[i]) / 2f);
					this.SetTargetDurabilityToAdjacentParts(i, targetDurability);
				}
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00067418 File Offset: 0x00065618
		private void FillWaterHeightQueryResultsIterative()
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			this._ownScene.GetBulkWaterLevelAtVolumes(this._floaterVolumeDataPinnedPointer, this._floaterVolumeData.Length, ref bodyWorldTransform);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00067450 File Offset: 0x00065650
		private static ValueTuple<float, float> RungeKuttaIntegrationStepForBuoyancyAndGravity(float prevIterationUpSpeed, float prevIterationUpAcceleration, float baseShipUpSpeed, float fixedDt, float baseSubmergedHeight, float volumeHeight, float volumeWidthMultDepth, float waterDensity, float durabilityMultiplier, float curInvVolumeMass)
		{
			float num = prevIterationUpSpeed * fixedDt;
			float item = MathF.Clamp(baseSubmergedHeight - num, 0f, volumeHeight) * volumeWidthMultDepth * waterDensity * 9.806f * durabilityMultiplier * curInvVolumeMass + -9.806f;
			float item2 = baseShipUpSpeed + fixedDt * prevIterationUpAcceleration;
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00067498 File Offset: 0x00065698
		private void ComputeBuoyancyForces(float fixedDt, in Vec3 globalLinearVelocity, in Vec3 globalAngularVelocity)
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame globalMassFrame = this.GetGlobalMassFrame();
			float waterDensity = NavalPhysics.GetWaterDensity();
			float z = globalLinearVelocity.z;
			float num = this.Mass / this._totalFloaterVolumeCached;
			float num2;
			if (this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				num2 = this._minimumFloaterDurabilityToFloatWhileNotSinking;
			}
			else
			{
				num2 = 0f;
			}
			this._buoyancyComputationResult.Reset();
			int num3 = 0;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			float floatingForceMultiplier = this._physicsParameters.FloatingForceMultiplier;
			float num4 = 0f;
			Vec3 vec = Vec3.Zero;
			float num5 = 0f;
			Vec3 vec2 = globalMassFrame.rotation.TransformToLocal(ref globalAngularVelocity);
			Mat3 identity = Mat3.Identity;
			Vec3 vec3 = bodyWorldTransform.rotation.TransformToLocal(ref Vec3.Up);
			float num6 = 0f;
			float num7 = 0f;
			float num8 = (this.LinearDampingTerm.Up / this.LinearDampingTerm.Down + this.LinearDragTerm.Up / this.LinearDragTerm.Down) * 0.5f;
			for (int i = 0; i < this._floaterVolumeData.Length; i++)
			{
				VolumeDataForSubmergeComputation volumeDataForSubmergeComputation = this._floaterVolumeData[i];
				float inOutWaterHeightWrtVolume = volumeDataForSubmergeComputation.InOutWaterHeightWrtVolume;
				if (inOutWaterHeightWrtVolume > 0f)
				{
					float height = volumeDataForSubmergeComputation.Height;
					float width = volumeDataForSubmergeComputation.Width;
					float depth = volumeDataForSubmergeComputation.Depth;
					float num9 = MathF.Clamp(inOutWaterHeightWrtVolume, 0f, height);
					if (MathF.Abs((volumeDataForSubmergeComputation.LocalFrame.origin - localCenterOfMass).y) < 1E-05f)
					{
						num6 += 0.5f + num8 * 0.5f;
					}
					else if (MathF.Sign((volumeDataForSubmergeComputation.LocalFrame.origin - localCenterOfMass).y) == MathF.Sign(vec2.x))
					{
						num6 += num8;
					}
					else
					{
						num6 += 1f;
					}
					if (MathF.Abs((volumeDataForSubmergeComputation.LocalFrame.origin - localCenterOfMass).x) < 1E-05f)
					{
						num7 += 0.5f + num8 * 0.5f;
					}
					else if (MathF.Sign((volumeDataForSubmergeComputation.LocalFrame.origin - localCenterOfMass).x) == MathF.Sign(vec2.y))
					{
						num7 += 1f;
					}
					else
					{
						num7 += num8;
					}
					num3++;
					num5 += num9;
					Vec3 vec4 = Vec3.CrossProduct(vec2, volumeDataForSubmergeComputation.DynamicLocalBottomPos - localCenterOfMass);
					float baseShipUpSpeed = globalMassFrame.rotation.TransformToParent(ref vec4).z + z;
					float num10 = width * depth;
					float num11 = height * num10 * num;
					float curInvVolumeMass = 1f / num11;
					float num12 = this._shipPartsDurabilities[(int)this._floaterVolumesShipPartMap[i]] * floatingForceMultiplier;
					if (num12 < num2)
					{
						num12 = num2;
					}
					Vec3 vec5;
					if (bodyWorldTransform.rotation[volumeDataForSubmergeComputation.DynamicUpAxis].z < 0f)
					{
						vec5 = volumeDataForSubmergeComputation.DynamicLocalBottomPos + identity[volumeDataForSubmergeComputation.DynamicUpAxis] * (height - num9 * 0.5f);
					}
					else
					{
						vec5 = volumeDataForSubmergeComputation.DynamicLocalBottomPos + identity[volumeDataForSubmergeComputation.DynamicUpAxis] * (num9 * 0.5f);
					}
					ValueTuple<float, float> valueTuple = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(0f, 0f, baseShipUpSpeed, fixedDt, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item = valueTuple.Item1;
					ValueTuple<float, float> valueTuple2 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple.Item2, item, baseShipUpSpeed, fixedDt * 0.5f, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item2 = valueTuple2.Item1;
					ValueTuple<float, float> valueTuple3 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple2.Item2, item2, baseShipUpSpeed, fixedDt * 0.5f, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item3 = valueTuple3.Item1;
					float item4 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple3.Item2, item3, baseShipUpSpeed, fixedDt, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass).Item1;
					float num13 = 0.16666667f * (item + 2f * item2 + 2f * item3 + item4);
					float num14 = num9 * num10;
					float num15 = (num13 + 9.806f) * num11;
					num4 += num14;
					vec += vec5 * num14;
					Vec3 vec11;
					if (inOutWaterHeightWrtVolume < height)
					{
						Vec3 outGlobalWaterSurfaceNormal = this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal;
						float num16 = MathF.Clamp(outGlobalWaterSurfaceNormal.x / outGlobalWaterSurfaceNormal.z * width, -height, height);
						float num17 = MathF.Clamp(outGlobalWaterSurfaceNormal.y / outGlobalWaterSurfaceNormal.z * depth, -height, height);
						Vec2 vec6;
						vec6..ctor(num16, num17);
						Vec2 vec7 = Vec2.Abs(new Vec2(vec6.x * width, vec6.y * depth));
						Vec2 vec8 = vec6 * 0.5f;
						Vec2 vec9 = Vec2.ElementWiseProduct(waterDensity * 9.806f * vec8, vec7) * num12;
						Vec3 vec10 = new Vec3(vec9, 0f, -1f);
						vec11 = bodyWorldTransform.rotation.TransformToLocal(ref vec10);
					}
					else
					{
						vec11 = Vec3.Zero;
					}
					Vec3 vec12 = bodyWorldTransform.rotation.TransformToLocal(ref this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal) * (num15 * 0.1f) + vec3 * num15;
					Vec3 vec13 = vec12 + vec11;
					this._buoyancyComputationResult.NetGlobalBuoyancyForce = this._buoyancyComputationResult.NetGlobalBuoyancyForce + bodyWorldTransform.rotation.TransformToParent(ref vec13);
					Vec3 torqueMultiplierOfVerticalBuoyantForces = this._physicsParameters.TorqueMultiplierOfVerticalBuoyantForces;
					Vec3 vec14 = Vec3.CrossProduct(Vec3.ElementWiseProduct(vec12, torqueMultiplierOfVerticalBuoyantForces) + vec11 * this._physicsParameters.TorqueMultiplierOfLateralBuoyantForces, localCenterOfMass - vec5);
					Vec3 vec15 = bodyWorldTransform.rotation.TransformToParent(ref vec14);
					this._buoyancyComputationResult.NetBuoyancyTorque = this._buoyancyComputationResult.NetBuoyancyTorque + vec15;
				}
			}
			this._buoyancyComputationResult.SubmergedFloaterCountFactor = (float)num3 / (float)this._stabilitySubmergedFloaterCount;
			this._buoyancyComputationResult.PitchSubmergedAreaFactor = num6 / ((float)this._stabilitySubmergedFloaterCount * 0.5f) / (1f + num8);
			this._buoyancyComputationResult.RollSubmergedAreaFactor = num7 / ((float)this._stabilitySubmergedFloaterCount * 0.5f) / (1f + num8);
			if (num3 > 0)
			{
				float num18 = num5 / (float)this._stabilitySubmergedFloaterCount;
				this._buoyancyComputationResult.SubmergedHeightFactor = num18 / this._stabilityAvgSubmergedHeight;
				if (this._buoyancyComputationResult.SubmergedHeightFactor > 2f)
				{
					this._buoyancyComputationResult.SubmergedHeightFactor = 2f;
				}
			}
			else
			{
				this._buoyancyComputationResult.SubmergedHeightFactor = 0f;
			}
			float num19 = NavalPhysics.GetAirDensity() / NavalPhysics.GetWaterDensity();
			if (this._buoyancyComputationResult.SubmergedHeightFactor < num19)
			{
				this._buoyancyComputationResult.SubmergedHeightFactor = num19;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.SubmergedFloaterCountFactor < num19)
			{
				this._buoyancyComputationResult.SubmergedFloaterCountFactor = num19;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.PitchSubmergedAreaFactor < num19)
			{
				this._buoyancyComputationResult.PitchSubmergedAreaFactor = num19;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.RollSubmergedAreaFactor < num19)
			{
				this._buoyancyComputationResult.RollSubmergedAreaFactor = num19;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.RollSubmergedAreaFactor < 0.25f)
			{
				this._buoyancyComputationResult.RollSubmergedAreaFactor = 0.25f;
			}
			if (num4 > 0f)
			{
				vec /= num4;
				this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition = vec;
				return;
			}
			this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition = Vec3.Zero;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00067C28 File Offset: 0x00065E28
		private void PreComputeAngularDragTerms(out Vec3 angularDampingTerm, out Vec3 angularDragTerm, out float angularDampingYSideComponentTerm, out float angularDragYSideComponentTerm)
		{
			angularDampingTerm = Vec3.One;
			angularDragTerm = Vec3.One;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			double num = (double)(this.PhysicsBoundingBoxWithoutChildren.max.y - this.PhysicsBoundingBoxWithoutChildren.min.y);
			double num2 = 0.001;
			double num3 = 0.001;
			double num4 = (double)localCenterOfMass.y;
			double num5 = (double)this.LinearDragTerm.Up / num;
			double num6 = (double)this.LinearDampingTerm.Up / num;
			double num7 = (double)this.LinearDragTerm.Down / num;
			double num8 = (double)this.LinearDampingTerm.Down / num;
			double num9 = num3 * num5 + num3 * num7;
			double num10 = num3 * num6 + num3 * num8;
			double num11 = 0.0;
			double num12 = 0.0;
			for (double num13 = (double)this.PhysicsBoundingBoxWithoutChildren.min.y; num13 <= (double)this.PhysicsBoundingBoxWithoutChildren.max.y; num13 += num3)
			{
				double num14 = Math.Abs(num13 - num4);
				num11 += num14 * num14 * num14;
				num12 += num14 * num14;
			}
			num11 *= num9;
			num12 *= num10;
			angularDampingTerm.x = (float)num12;
			angularDragTerm.x = (float)num11;
			double num15 = (double)localCenterOfMass.x;
			double num16 = (double)(MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.min.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.max.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.min.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.max.x)) * 0.25;
			double num17 = (double)this.LinearDragTerm.Up / num16;
			double num18 = (double)this.LinearDampingTerm.Up / num16;
			double num19 = (double)this.LinearDragTerm.Down / num16;
			double num20 = (double)this.LinearDampingTerm.Down / num16;
			double num21 = num2 * num17 + num2 * num19;
			double num22 = num2 * num18 + num2 * num20;
			double num23 = 0.0;
			double num24 = 0.0;
			for (double num25 = -num16; num25 <= num16; num25 += num2)
			{
				double num26 = Math.Abs(num25 - num15);
				num23 += num26 * num26 * num26;
				num24 += num26 * num26;
			}
			num23 *= num21;
			num24 *= num22;
			angularDampingTerm.y = (float)num24;
			angularDragTerm.y = (float)num23;
			double num27 = (double)localCenterOfMass.z;
			double num28 = (double)this.StabilitySubmergedHeightOfShip;
			double num29 = num28 - (double)this._minFloaterEntitialBottomPos;
			double num30 = 0.001;
			double num31 = (double)(this.LinearDragTerm.Left + this.LinearDragTerm.Right) * 1.0 / num29;
			double num32 = (double)(this.LinearDampingTerm.Left + this.LinearDampingTerm.Right) * 1.0 / num29;
			double num33 = num30 * num31;
			double num34 = num30 * num32;
			double num35 = 0.0;
			double num36 = 0.0;
			for (double num37 = (double)this._minFloaterEntitialBottomPos; num37 <= num28; num37 += num30)
			{
				double num38 = Math.Abs(num37 - num27);
				num35 += num38 * num38 * num38;
				num36 += num38 * num38;
			}
			num35 *= num33;
			num36 *= num34;
			angularDampingYSideComponentTerm = (float)num36;
			angularDragYSideComponentTerm = (float)num35;
			double num39 = (double)localCenterOfMass.y;
			double num40 = num;
			double num41 = (double)(this.LinearDragTerm.Left + this.LinearDragTerm.Right) * 0.5 / num40;
			double num42 = (double)(this.LinearDampingTerm.Left + this.LinearDampingTerm.Right) * 0.5 / num40;
			double num43 = num3 * num41;
			double num44 = num3 * num42;
			double num45 = 0.0;
			double num46 = 0.0;
			for (double num47 = (double)this.PhysicsBoundingBoxWithoutChildren.min.y; num47 <= (double)this.PhysicsBoundingBoxWithoutChildren.max.y; num47 += num3)
			{
				double num48 = Math.Abs(num47 - num39);
				num45 += num48 * num48 * num48;
				num46 += num48 * num48;
			}
			num45 *= num43;
			num46 *= num44;
			angularDampingTerm.z = (float)num46;
			angularDragTerm.z = (float)num45;
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00068084 File Offset: 0x00066284
		private void ComputeDragForces(float fixedDt, in Vec3 globalLinearVelocity, in Vec3 globalAngularVelocity, in Vec3 massSpaceLocalInertia)
		{
			this._dragComputationResult.Reset();
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame globalMassFrame = this.GetGlobalMassFrame();
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			int num = MathF.Ceiling(fixedDt / 0.016666668f);
			NavalPhysics.ComputeAngularDrag(fixedDt, num, globalAngularVelocity, globalMassFrame, massSpaceLocalInertia, this._physicsParameters, this._buoyancyComputationResult, this.AngularDragTerm, this.AngularDampingTerm, this._angularDragYSideComponentTerm, this._angularDampingYSideComponentTerm, ref this._dragComputationResult);
			this.ComputeDriftFromAngularFriction(fixedDt, bodyWorldTransform, globalMassFrame);
			int substepCount = num;
			float mass = this.Mass;
			LinearFrictionTerm linearDragTerm = this.LinearDragTerm;
			LinearFrictionTerm linearDampingTerm = this.LinearDampingTerm;
			LinearFrictionTerm constantLinearDampingTerm = this.ConstantLinearDampingTerm;
			float num2;
			NavalPhysics.ComputeLinearDrag(fixedDt, substepCount, globalLinearVelocity, bodyWorldTransform, mass, localCenterOfMass, this._physicsParameters, this._buoyancyComputationResult, linearDragTerm, linearDampingTerm, constantLinearDampingTerm, this._minFloaterEntitialBottomPos, this._maxFloaterEntitialTopPos, ref this._dragComputationResult, out num2);
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0006815C File Offset: 0x0006635C
		private void ComputeDriftFromAngularFriction(float fixedDt, in MatrixFrame entityGlobalFrame, in MatrixFrame centerOfMassGlobalFrame)
		{
			if (!this._buoyancyComputationResult.SimulatingAirFriction && this._buoyancyComputationResult.SubmergedHeightFactor < 2f && this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				MatrixFrame matrixFrame = entityGlobalFrame;
				Vec3 vec = matrixFrame.TransformToParent(ref this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition);
				Vec3 vec2 = this._dragComputationResult.AngularDragTorqueGlobal * fixedDt;
				vec2.z = 0f;
				Vec3 vec3;
				Vec3 vec4;
				GameEntityPhysicsExtensions.ComputeVelocityDeltaFromImpulse(base.GameEntity, ref Vec3.Zero, ref vec2, ref vec3, ref vec4);
				Vec3 vec5 = -Vec3.CrossProduct(centerOfMassGlobalFrame.origin - vec, vec4);
				float num = 1f;
				if (this._buoyancyComputationResult.SubmergedHeightFactor > 1f)
				{
					num = 2f / this._buoyancyComputationResult.SubmergedHeightFactor - 1f;
				}
				vec5 *= num;
				if (vec5.LengthSquared > 0.010000001f)
				{
					vec5 = vec5.NormalizedCopy() * 0.1f;
				}
				this._dragComputationResult.DriftForceFromAngularDragGlobal = this.Mass * (-vec5 / fixedDt);
			}
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0006827D File Offset: 0x0006647D
		protected override void OnTickParallel(float dt)
		{
			this._committedWeightedAgentsPosition = this._weightedAgentsPosition;
			this._committedTotalMass = this._totalMass;
			this.ClearAgentWeightAndPositionInformation();
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000682A0 File Offset: 0x000664A0
		private void ApplyDragForces()
		{
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfLateralDragLocal, this._dragComputationResult.LateralDragForceGlobal, 0);
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfLongitudinalDragLocal, this._dragComputationResult.LongitudinalDragForceGlobal, 0);
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfVerticalDragLocal, this._dragComputationResult.VerticalDragForceGlobal, 0);
			this.ApplyTorque(this._dragComputationResult.AngularDragTorqueGlobal, 0);
			this.ApplyForceToDynamicBody(this._dragComputationResult.DriftForceFromAngularDragGlobal, 0);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00068328 File Offset: 0x00066528
		private void ApplyAgentForces()
		{
			if (this._committedTotalMass > 0f)
			{
				float stepAgentWeightMultiplier = this._physicsParameters.StepAgentWeightMultiplier;
				Vec3 vec = this._committedWeightedAgentsPosition / this._committedTotalMass;
				Vec3 vec2 = base.GameEntity.GetBodyWorldTransform().TransformToLocal(ref vec);
				Vec3 vec3 = this._committedTotalMass * stepAgentWeightMultiplier * MBGlobals.GravitationalAcceleration;
				this.ApplyGlobalForceAtLocalPos(vec2, vec3, 0);
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00068399 File Offset: 0x00066599
		private void ClearAgentWeightAndPositionInformation()
		{
			this._weightedAgentsPosition = Vec3.Zero;
			this._totalMass = 0f;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000683B1 File Offset: 0x000665B1
		private void ApplyBuoyancyForces()
		{
			this.ApplyForceToDynamicBody(this._buoyancyComputationResult.NetGlobalBuoyancyForce, 0);
			this.ApplyTorque(this._buoyancyComputationResult.NetBuoyancyTorque, 0);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000683D8 File Offset: 0x000665D8
		public void AddAgentWeightAndPositionInformation(Agent agent)
		{
			float totalMass = agent.GetTotalMass();
			Vec3 position = agent.Position;
			if (this.PhysicsBoundingBoxWithoutChildren.PointInsideBox(base.GameEntity.GetBodyWorldTransform().TransformToLocal(ref position), 0.1f))
			{
				this._weightedAgentsPosition += totalMass * position;
				this._totalMass += totalMass;
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00068448 File Offset: 0x00066648
		private void ApplyActuatorForces()
		{
			if (this._shipForceRecord.HasLeftOarForces)
			{
				foreach (ShipForce shipForce in this._shipForceRecord.LeftOarForces)
				{
					if (shipForce.IsApplicable)
					{
						this.ApplyGlobalForceAtLocalPos(shipForce.LocalPosition, shipForce.Force, 0);
					}
				}
			}
			if (this._shipForceRecord.HasRightOarForces)
			{
				foreach (ShipForce shipForce2 in this._shipForceRecord.RightOarForces)
				{
					if (shipForce2.IsApplicable)
					{
						this.ApplyGlobalForceAtLocalPos(shipForce2.LocalPosition, shipForce2.Force, 0);
					}
				}
			}
			if (this._shipForceRecord.HasSailForces)
			{
				foreach (ShipForce shipForce3 in this._shipForceRecord.SailForces)
				{
					if (shipForce3.IsApplicable)
					{
						Vec3 vec;
						Vec3 vec2;
						shipForce3.ComputeRealisticAndGamifiedForceComponents(out vec, out vec2);
						this.ApplyGlobalForceAtLocalPos(shipForce3.LocalPosition, vec, 0);
						this.ApplyForceToDynamicBody(vec2, 0);
					}
				}
			}
			if (this._shipForceRecord.RudderForce.IsApplicable)
			{
				Vec3 vec3;
				Vec3 vec4;
				this._shipForceRecord.RudderForce.ComputeRealisticAndGamifiedForceComponents(out vec3, out vec4);
				this.ApplyGlobalForceAtLocalPos(this._shipForceRecord.RudderForce.LocalPosition, vec3, 0);
				Vec3 localPosition = this._shipForceRecord.RudderForce.LocalPosition;
				localPosition.z = this.LocalCenterOfMass.z;
				this.ApplyGlobalForceAtLocalPos(localPosition, vec4, 0);
			}
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00068620 File Offset: 0x00066820
		private void ApplyAnchorForces()
		{
			Vec3 vec = Vec3.Zero;
			Vec3 vec2 = Vec3.Zero;
			Vec3 zero = Vec3.Zero;
			if (this.IsAnchored)
			{
				MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
				bodyWorldTransform.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				Vec3 vec3 = this._anchorGlobalFrame.origin - bodyWorldTransform.origin;
				vec = this.Mass * this._anchorForceMultiplier * (1.2f * vec3 - 3.6f * this.LinearVelocity);
				vec.z = 0f;
				float num = vec.Normalize();
				float num2 = 2f * this.Mass * 9.806f;
				vec = MathF.Min(num, num2) * vec;
				float y = this.PhysicsBoundingBoxWithChildrenSize.y;
				float num3 = 0.6f * y;
				if (vec3.LengthSquared <= num3 * num3)
				{
					Vec2 vec4 = bodyWorldTransform.rotation.f.AsVec2.Normalized();
					Vec2 vec5 = this.AnchorGlobalFrame.rotation.f.AsVec2.Normalized();
					float num4 = MathF.Atan2(Vec2.Determinant(ref vec4, ref vec5), Vec2.DotProduct(vec4, vec5));
					float num5 = (1.4f * num4 - 4.2f * this.AngularVelocity.z) * this._anchorForceMultiplier;
					num5 = (float)MathF.Sign(num5) * MathF.Min(0.34906587f, MathF.Abs(num5));
					Vec3 vec6 = num5 * Vec3.Up;
					Vec3 vec7 = bodyWorldTransform.rotation.TransformToLocal(ref vec6);
					Vec3 vec8 = Vec3.ElementWiseProduct(this.MassSpaceInertia, vec7);
					Vec3 vec9 = bodyWorldTransform.rotation.TransformToParent(ref vec8);
					vec2 = this.LocalCenterOfMass;
					this.ApplyGlobalForceAtLocalPos(vec2, vec, 0);
					this.ApplyTorque(vec9, 0);
					return;
				}
				Vec3 vec10 = ((Vec3.DotProduct(vec3.NormalizedCopy(), bodyWorldTransform.rotation.f) >= 0f) ? 1f : -1f) * (0.1f * y * Vec3.Forward);
				vec2 = this.LocalCenterOfMass + vec10;
				this.ApplyGlobalForceAtLocalPos(vec2, vec, 0);
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00068860 File Offset: 0x00066A60
		public Oriented2DArea GetGlobalMaximal2DArea()
		{
			BoundingBox physicsBoundingBoxWithChildren = this.PhysicsBoundingBoxWithChildren;
			Vec2 asVec = physicsBoundingBoxWithChildren.min.AsVec2;
			physicsBoundingBoxWithChildren = this.PhysicsBoundingBoxWithChildren;
			Vec2 asVec2 = physicsBoundingBoxWithChildren.max.AsVec2;
			Vec2 vec = (asVec2 + asVec) / 2f;
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			Vec2 vec2 = bodyWorldTransform.rotation.f.AsVec2.Normalized();
			Vec2 vec3 = -vec2.LeftVec();
			Vec2 vec4 = bodyWorldTransform.origin.AsVec2 + vec.X * vec3 + vec.Y * vec2;
			Vec2 vec5 = asVec2 - asVec;
			return new Oriented2DArea(ref vec4, ref vec2, ref vec5);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00068928 File Offset: 0x00066B28
		public int GetPartIndexAtPosition(Vec3 position)
		{
			BoundingBox physicsBoundingBoxWithoutChildren = this.PhysicsBoundingBoxWithoutChildren;
			Vec2 asVec = physicsBoundingBoxWithoutChildren.min.AsVec2;
			physicsBoundingBoxWithoutChildren = this.PhysicsBoundingBoxWithoutChildren;
			Vec2 asVec2 = physicsBoundingBoxWithoutChildren.max.AsVec2;
			float num = asVec2.Y - asVec.Y;
			float num2 = asVec2.X - asVec.X;
			float num3 = num / 3f;
			float num4 = num2 / 2f;
			float num5 = position.y + num * 0.5f - (asVec2.y + asVec.y) * 0.5f;
			float num6 = position.x + num2 * 0.5f - (asVec2.x + asVec.x) * 0.5f;
			int num7 = MathF.Floor(num5 / num3);
			int num8 = MathF.Floor(num6 / num4);
			num7 = MBMath.ClampIndex(num7, 0, 3);
			num8 = MBMath.ClampIndex(num8, 0, 2);
			return num7 * 2 + num8;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00068A0C File Offset: 0x00066C0C
		private void LoadFloaterVolumes()
		{
			this.PhysicsBoundingBoxWithChildren = GameEntityPhysicsExtensions.GetLocalPhysicsBoundingBox(base.GameEntity, true);
			this.PhysicsBoundingBoxWithChildrenSize = this.PhysicsBoundingBoxWithChildren.max - this.PhysicsBoundingBoxWithChildren.min;
			this.PhysicsBoundingBoxWithoutChildren = GameEntityPhysicsExtensions.GetLocalPhysicsBoundingBox(base.GameEntity, false);
			this.PhysicsBoundingBoxSizeWithoutChildren = this.PhysicsBoundingBoxWithoutChildren.max - this.PhysicsBoundingBoxWithoutChildren.min;
			this._totalFloaterVolumeCached = 0f;
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			foreach (WeakGameEntity weakGameEntity2 in base.GameEntity.GetChildren())
			{
				if (weakGameEntity2.Name == "floater_volume_holder")
				{
					weakGameEntity = weakGameEntity2;
					break;
				}
			}
			if (weakGameEntity == WeakGameEntity.Invalid)
			{
				return;
			}
			int num = weakGameEntity.GetChildren().Count<WeakGameEntity>();
			this._floaterVolumesShipPartMap = new NavalPhysics.ShipPart[num];
			this._floaterVolumeData = new VolumeDataForSubmergeComputation[num];
			this._floaterVolumeDataPinnedGCHandler = GCHandle.Alloc(this._floaterVolumeData, GCHandleType.Pinned);
			this._floaterVolumeDataPinnedPointer = (UIntPtr)((ulong)((long)this._floaterVolumeDataPinnedGCHandler.AddrOfPinnedObject()));
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			for (int i = 0; i < num; i++)
			{
				MatrixFrame localFrame = weakGameEntity.GetChild(i).GetLocalFrame();
				this._floaterVolumeData[i].DynamicUpAxis = 2;
				this._floaterVolumeData[i].DynamicLocalBottomPos = localFrame.origin;
				this._floaterVolumeData[i].LocalFrame = localFrame;
				this._floaterVolumeData[i].LocalScale = localFrame.GetScale();
				this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal = Vec3.Up;
				this._floaterVolumeData[i].InOutWaterHeightWrtVolume = this._floaterVolumeData[i].Height * 0.5f;
				this._floaterVolumesShipPartMap[i] = (NavalPhysics.ShipPart)this.GetPartIndexAtPosition(this._floaterVolumeData[i].DynamicLocalBottomPos);
				this._totalFloaterVolumeCached += this._floaterVolumeData[i].Width * this._floaterVolumeData[i].Depth * this._floaterVolumeData[i].Height;
				num2 = Math.Min(num2, this._floaterVolumeData[i].DynamicLocalBottomPos.z);
				num3 = Math.Max(num3, this._floaterVolumeData[i].DynamicLocalBottomPos.z + this._floaterVolumeData[i].Height);
			}
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num4 = this.Mass * 9.806f;
			float num5 = this._totalFloaterVolumeCached * waterDensity * 9.806f;
			this._minimumFloaterDurabilityToFloatWhileNotSinking = num4 * 1.1f / num5;
			this._shipPartsDurabilities = Enumerable.Repeat<float>(1f, 6).ToArray<float>();
			this._shipPartsTargetDurabilities = Enumerable.Repeat<float>(1f, 6).ToArray<float>();
			this.ComputeAndCacheStabilityAvgSubmergedHeight(num2, num3);
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00068D44 File Offset: 0x00066F44
		private void UpdateFloaterVolumeData()
		{
			Mat3 rotation = base.GameEntity.GetBodyWorldTransform().rotation;
			for (int i = 0; i < this._floaterVolumeData.Length; i++)
			{
				Vec3 localScale = this._floaterVolumeData[i].LocalScale;
				int num = this._floaterVolumeData[i].DynamicUpAxis;
				float num2 = localScale[num] * MathF.Abs(rotation[num].z);
				for (int j = 1; j < 3; j++)
				{
					int num3 = (this._floaterVolumeData[i].DynamicUpAxis + j) % 3;
					float num4 = localScale[num3] * MathF.Abs(rotation[num3].z);
					if (num4 > num2 * 1.1f)
					{
						num2 = num4;
						num = num3;
					}
				}
				if (this._floaterVolumeData[i].DynamicUpAxis != (byte)num)
				{
					float num5 = this._floaterVolumeData[i].InOutWaterHeightWrtVolume / this._floaterVolumeData[i].Height;
					this._floaterVolumeData[i].DynamicUpAxis = (byte)num;
					switch (this._floaterVolumeData[i].DynamicUpAxis)
					{
					case 0:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin + new Vec3(-localScale.x * 0.5f, 0f, localScale.z * 0.5f, -1f);
						break;
					case 1:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin + new Vec3(0f, -localScale.y * 0.5f, localScale.z * 0.5f, -1f);
						break;
					case 2:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin;
						break;
					}
					this._floaterVolumeData[i].InOutWaterHeightWrtVolume = this._floaterVolumeData[i].Height * num5;
				}
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00068F94 File Offset: 0x00067194
		private void ComputeAndCacheStabilityAvgSubmergedHeight(float minimumEntitialFloaterZ, float maximumEntitialFloaterZ)
		{
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num = this.Mass * 9.806f;
			float num2 = minimumEntitialFloaterZ + 0.01f;
			float floatingForceMultiplier = this._physicsParameters.FloatingForceMultiplier;
			this._stabilityAvgSubmergedHeight = maximumEntitialFloaterZ - minimumEntitialFloaterZ;
			this._stabilitySubmergedFloaterCount = this._floaterVolumeData.Length;
			this._minFloaterEntitialBottomPos = minimumEntitialFloaterZ;
			this._maxFloaterEntitialTopPos = maximumEntitialFloaterZ;
			while (maximumEntitialFloaterZ > num2)
			{
				float num3 = 0f;
				int num4 = 0;
				float num5 = 0f;
				for (int i = 0; i < this._floaterVolumeData.Length; i++)
				{
					float num6 = num2 - this._floaterVolumeData[i].DynamicLocalBottomPos.z;
					if (num6 > 0f)
					{
						float num7 = Math.Min(num6, this._floaterVolumeData[i].Height);
						float num8 = num7 * this._floaterVolumeData[i].Width * this._floaterVolumeData[i].Depth * waterDensity * 9.806f * floatingForceMultiplier;
						num3 += num7;
						num4++;
						num5 += num8;
					}
				}
				if (num5 >= num)
				{
					this.StabilitySubmergedHeightOfShip = num2;
					this._stabilityAvgSubmergedHeight = num3 / (float)num4;
					this._stabilitySubmergedFloaterCount = num4;
					return;
				}
				num2 += 0.01f;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000690D8 File Offset: 0x000672D8
		private void UpdateShipPhysics(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			this._physicsParameters = physicsParameters;
			float overrideMass = this._physicsParameters.OverrideMass;
			float num;
			if (overrideMass > 0f)
			{
				num = overrideMass;
			}
			else
			{
				num = base.GameEntity.Mass;
			}
			num *= this._physicsParameters.MassMultiplier;
			Vec3 centerOfMass = base.GameEntity.CenterOfMass;
			GameEntityPhysicsExtensions.SetMassAndUpdateInertiaAndCenterOfMass(base.GameEntity, num);
			GameEntityPhysicsExtensions.SetCenterOfMass(base.GameEntity, centerOfMass);
			this._cachedMass = base.GameEntity.Mass;
			Vec3 vec = Vec3.ElementWiseProduct(GameEntityPhysicsExtensions.GetMassSpaceInertia(base.GameEntity), this._physicsParameters.MomentOfInertiaMultiplier);
			GameEntityPhysicsExtensions.SetMassSpaceInertia(base.GameEntity, vec);
			this.LinearDragTerm = basePhysicsRef.LinearDragTerm * this._cachedMass;
			this.LinearDampingTerm = basePhysicsRef.LinearDampingTerm * this._cachedMass;
			this.ConstantLinearDampingTerm = basePhysicsRef.ConstantLinearDampingTerm * this._cachedMass;
			GameEntityPhysicsExtensions.SetLinearVelocity(base.GameEntity, Vec3.Zero);
			GameEntityPhysicsExtensions.SetAngularVelocity(base.GameEntity, Vec3.Zero);
			GameEntityPhysicsExtensions.DisableGravity(base.GameEntity);
			PhysicsMaterial physicsMaterial = base.GameEntity.GetPhysicsMaterial();
			GameEntityPhysicsExtensions.SetDamping(base.GameEntity, physicsMaterial.GetLinearDamping(), physicsMaterial.GetAngularDamping());
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00069224 File Offset: 0x00067424
		private void ComputeContinuousDriftForce(float fixedDt)
		{
			this._continuousDriftForceData.ResultForce = Vec3.Zero;
			if (this._continuousDriftForceData.DriftSpeed > 0f && this.IsInitialized && !this._buoyancyComputationResult.SimulatingAirFriction && this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				Vec2 vec = base.GameEntity.GetGlobalWindVelocityOfScene().Normalized();
				Vec2 vec2 = vec * this._continuousDriftForceData.DriftSpeed;
				Vec2 vec3 = vec2 - this.LinearVelocity.AsVec2;
				float num = vec.DotProduct(vec3);
				if (num > 0f)
				{
					Vec2 vec4 = vec * num;
					float num2 = MathF.Clamp(this.LastSubmergedHeightFactorForActuators, 0f, 1f);
					float num3 = MathF.Sin(this._continuousDriftForceData.DriftForceTimer * 3.1415927f * 0.1f);
					this._continuousDriftForceData.DriftForceTimer = this._continuousDriftForceData.DriftForceTimer + fixedDt * num2 * this._continuousDriftForceData.DriftRandom.NextFloat();
					num2 *= num3 * 0.4f + 0.8f;
					float num4 = num3;
					Vec2 vec5 = vec4;
					vec5.RotateCCW(num4 * 0.08726646f);
					this._continuousDriftForceData.ResultForce = vec5.ToVec3(0f) * num2 * this.Mass;
				}
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00069381 File Offset: 0x00067581
		private void ApplyContinuousDriftForce()
		{
			if (this._continuousDriftForceData.ResultForce.LengthSquared > 0f)
			{
				this.ApplyForceToDynamicBody(this._continuousDriftForceData.ResultForce, 0);
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x000693AC File Offset: 0x000675AC
		private static float ComputeLateralDragShift(in Vec3 localVelocity, float maxLateralDragShift, float lateralDragShiftCriticalAngle, float maxLateralShiftSpeed)
		{
			Vec3 vec = localVelocity;
			float num = MathF.Acos(MathF.Max(vec.NormalizedCopy().y, 0f));
			float num2 = 2.5f * num / lateralDragShiftCriticalAngle;
			float num3 = 1f - (float)Math.Exp((double)(-(double)(num2 * num2)));
			return MathF.Clamp(localVelocity.y / maxLateralShiftSpeed, 0f, 1f) * num3 * maxLateralDragShift;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00069413 File Offset: 0x00067613
		public void SetSinkingState(NavalPhysics.SinkingState state)
		{
			this.NavalSinkingState = state;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0006941C File Offset: 0x0006761C
		private static Vec3 SubStepIntegrationStepForLinearFriction(Vec3 absLinearVelocityLocal, float subStepFixedDt, float mass, Vec3 submergedLinearDragTerm, Vec3 submergedLinearDampingTerm, Vec3 submergedConstantLinearDampingTerm, Vec3 submergedFactorLinear)
		{
			Vec3 vec = Vec3.ElementWiseProduct(NavalPhysics.ComputeVelocityFactorForClampingDrag(absLinearVelocityLocal), submergedFactorLinear);
			Vec3 vec2 = Vec3.ElementWiseProduct(absLinearVelocityLocal, absLinearVelocityLocal);
			return (Vec3.ElementWiseProduct(submergedLinearDragTerm, vec2) + Vec3.ElementWiseProduct(submergedLinearDampingTerm, absLinearVelocityLocal) + submergedConstantLinearDampingTerm + Vec3.ElementWiseProduct(submergedLinearDragTerm, vec)) / mass * subStepFixedDt;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00069474 File Offset: 0x00067674
		private static Vec3 SubStepIntegrationStepForAngularFriction(Vec3 absMassLocalAngularVelocity, float subStepFixedDt, Vec3 massLocalInertia, Vec3 angularDragTerm, Vec3 angularDampingTerm, float angularDragYSideComponentTerm, float angularDampingYSideComponentTerm, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult)
		{
			Vec3 zero = Vec3.Zero;
			zero.x = angularDragTerm.x * absMassLocalAngularVelocity.x * absMassLocalAngularVelocity.x;
			zero.x += angularDampingTerm.x * absMassLocalAngularVelocity.x;
			zero.x *= buoyancyComputationResult.PitchSubmergedAreaFactor;
			float num = angularDragTerm.y * absMassLocalAngularVelocity.y * absMassLocalAngularVelocity.y;
			num += angularDampingTerm.y * absMassLocalAngularVelocity.y;
			num *= buoyancyComputationResult.RollSubmergedAreaFactor;
			zero.y = num;
			float num2 = angularDragYSideComponentTerm * absMassLocalAngularVelocity.y * absMassLocalAngularVelocity.y;
			num2 += angularDampingYSideComponentTerm * absMassLocalAngularVelocity.y;
			num2 *= buoyancyComputationResult.SubmergedHeightFactor;
			zero.y += num2;
			zero.z = angularDragTerm.z * absMassLocalAngularVelocity.z * absMassLocalAngularVelocity.z;
			zero.z += angularDampingTerm.z * absMassLocalAngularVelocity.z;
			zero.z *= buoyancyComputationResult.SubmergedHeightFactor;
			return Vec3.ElementWiseDivision(zero, massLocalInertia) * subStepFixedDt;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0006958C File Offset: 0x0006778C
		public static void ComputeLinearDrag(float fixedDt, int substepCount, in Vec3 globalLinearVelocity, in MatrixFrame globalFrame, in float mass, in Vec3 localCenterOfMass, in NavalPhysics.NavalPhysicsParameters physicsParameters, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult, in LinearFrictionTerm linearDragTerm, in LinearFrictionTerm linearDampingTerm, in LinearFrictionTerm constantLinearDampingTerm, float minFloaterEntitialBottomPos, float maxFloaterEntitialTopPos, ref NavalPhysics.DragForceComputationResult dragComputationResult, out float lateralDragForwardShift)
		{
			Vec3 vec = globalLinearVelocity;
			Mat3 rotation = globalFrame.rotation;
			Vec3 vec2 = rotation.TransformToLocal(ref vec);
			Vec3 vec3;
			vec3..ctor(buoyancyComputationResult.SubmergedHeightFactor, buoyancyComputationResult.SubmergedHeightFactor, buoyancyComputationResult.SubmergedFloaterCountFactor, -1f);
			LinearFrictionTerm linearFrictionTerm = linearDragTerm;
			LinearFrictionTerm linearFrictionTerm2 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			linearFrictionTerm = linearDampingTerm;
			LinearFrictionTerm linearFrictionTerm3 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			linearFrictionTerm = constantLinearDampingTerm;
			LinearFrictionTerm linearFrictionTerm4 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			Vec3 vec4;
			vec4..ctor((vec2.x >= 0f) ? linearFrictionTerm2.Right : linearFrictionTerm2.Left, (vec2.y >= 0f) ? linearFrictionTerm2.Forward : linearFrictionTerm2.Backward, (vec2.z >= 0f) ? linearFrictionTerm2.Up : linearFrictionTerm2.Down, -1f);
			Vec3 vec5;
			vec5..ctor((vec2.x >= 0f) ? linearFrictionTerm3.Right : linearFrictionTerm3.Left, (vec2.y >= 0f) ? linearFrictionTerm3.Forward : linearFrictionTerm3.Backward, (vec2.z >= 0f) ? linearFrictionTerm3.Up : linearFrictionTerm3.Down, -1f);
			Vec3 vec6 = new Vec3((vec2.x >= 0f) ? linearFrictionTerm4.Right : linearFrictionTerm4.Left, (vec2.y >= 0f) ? linearFrictionTerm4.Forward : linearFrictionTerm4.Backward, (vec2.z >= 0f) ? linearFrictionTerm4.Up : linearFrictionTerm4.Down, -1f);
			Vec3 submergedLinearDragTerm = Vec3.ElementWiseProduct(vec4, vec3);
			Vec3 submergedLinearDampingTerm = Vec3.ElementWiseProduct(vec5, vec3);
			Vec3 submergedConstantLinearDampingTerm = Vec3.ElementWiseProduct(vec6, vec3);
			Vec3 vec7 = Vec3.Abs(vec2);
			Vec3 vec8 = Vec3.One;
			vec8.y *= physicsParameters.ForwardDragMultiplier;
			vec8 *= NavalPhysics.GetWaterDensity();
			if (globalFrame.rotation.u.z < -0.4f)
			{
				vec8 *= physicsParameters.UpSideDownFrictionMultiplier;
			}
			float subStepFixedDt = fixedDt / (float)substepCount;
			Vec3 vec9 = vec7;
			for (int i = 0; i < substepCount; i++)
			{
				Vec3 vec10 = NavalPhysics.SubStepIntegrationStepForLinearFriction(vec9, subStepFixedDt, mass, submergedLinearDragTerm, submergedLinearDampingTerm, submergedConstantLinearDampingTerm, vec3);
				vec10 = Vec3.ElementWiseProduct(vec10, vec8);
				vec9 -= vec10;
				if (vec9.x < 0f)
				{
					vec9.x = 0f;
				}
				if (vec9.y < 0f)
				{
					vec9.y = 0f;
				}
				if (vec9.z < 0f)
				{
					vec9.z = 0f;
				}
			}
			Vec3 vec11 = (vec7 - vec9) * (mass / fixedDt);
			Vec3 vec12 = mass * vec7;
			Vec3 vec13 = 1f / fixedDt * vec12;
			Vec3 vec14 = new Vec3((float)(-(float)MathF.Sign(vec2.x)) * MathF.Min(vec13.x, vec11.x), (float)(-(float)MathF.Sign(vec2.y)) * MathF.Min(vec13.y, vec11.y), (float)(-(float)MathF.Sign(vec2.z)) * MathF.Min(vec13.z, vec11.z), -1f);
			Vec3 lateralDragForceGlobal = vec14.x * globalFrame.rotation.s;
			Vec3 longitudinalDragForceGlobal = vec14.y * globalFrame.rotation.f;
			Vec3 verticalDragForceGlobal = vec14.z * globalFrame.rotation.u;
			float maxLateralShiftSpeed = physicsParameters.MaxLinearSpeedForLateralDragCenterShift * 0.2f;
			lateralDragForwardShift = NavalPhysics.ComputeLateralDragShift(vec2, physicsParameters.MaxLateralDragShift, physicsParameters.LateralDragShiftCriticalAngle, maxLateralShiftSpeed);
			dragComputationResult.LateralDragForceGlobal = lateralDragForceGlobal;
			dragComputationResult.LongitudinalDragForceGlobal = longitudinalDragForceGlobal;
			dragComputationResult.VerticalDragForceGlobal = verticalDragForceGlobal;
			if (buoyancyComputationResult.SimulatingAirFriction)
			{
				dragComputationResult.CenterOfLateralDragLocal = localCenterOfMass;
				dragComputationResult.CenterOfLongitudinalDragLocal = localCenterOfMass;
				dragComputationResult.CenterOfVerticalDragLocal = localCenterOfMass;
				return;
			}
			dragComputationResult.CenterOfLateralDragLocal.x = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.x;
			dragComputationResult.CenterOfLateralDragLocal.y = localCenterOfMass.y - Vec3.Forward.y * lateralDragForwardShift;
			dragComputationResult.CenterOfLateralDragLocal.z = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.z;
			dragComputationResult.CenterOfLongitudinalDragLocal = localCenterOfMass;
			dragComputationResult.CenterOfVerticalDragLocal.x = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.x;
			dragComputationResult.CenterOfVerticalDragLocal.y = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.y;
			dragComputationResult.CenterOfVerticalDragLocal.z = ((globalFrame.rotation.u.z >= 0f) ? minFloaterEntitialBottomPos : maxFloaterEntitialTopPos);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00069A5C File Offset: 0x00067C5C
		public static void ComputeAngularDrag(float fixedDt, int substepCount, in Vec3 globalAngularVelocity, in MatrixFrame centerOfMassGlobalFrame, in Vec3 massSpaceLocalInertia, in NavalPhysics.NavalPhysicsParameters physicsParameters, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult, in Vec3 angularDragTerm, in Vec3 angularDampingTerm, float angularDragYSideComponentTerm, float angularDampingYSideComponentTerm, ref NavalPhysics.DragForceComputationResult dragComputationResult)
		{
			Vec3 vec = globalAngularVelocity;
			Mat3 rotation = centerOfMassGlobalFrame.rotation;
			Vec3 vec2 = rotation.TransformToLocal(ref vec);
			Vec3 vec3 = Vec3.Abs(vec2);
			Vec3 vec4 = Vec3.ElementWiseProduct(massSpaceLocalInertia, vec3);
			Vec3 vec5 = 1f / fixedDt * vec4;
			Vec3 vec6 = physicsParameters.AngularFrictionMultiplier * NavalPhysics.GetWaterDensity();
			if (centerOfMassGlobalFrame.rotation.u.z < -0.4f)
			{
				vec6 *= physicsParameters.UpSideDownFrictionMultiplier;
			}
			float subStepFixedDt = fixedDt / (float)substepCount;
			Vec3 vec7 = vec3;
			for (int i = 0; i < substepCount; i++)
			{
				Vec3 vec8 = NavalPhysics.SubStepIntegrationStepForAngularFriction(vec7, subStepFixedDt, massSpaceLocalInertia, angularDragTerm, angularDampingTerm, angularDragYSideComponentTerm, angularDampingYSideComponentTerm, buoyancyComputationResult);
				vec8 = Vec3.ElementWiseProduct(vec8, vec6);
				vec7 -= vec8;
				if (vec7.x < 0f)
				{
					vec7.x = 0f;
				}
				if (vec7.y < 0f)
				{
					vec7.y = 0f;
				}
				if (vec7.z < 0f)
				{
					vec7.z = 0f;
				}
			}
			Vec3 vec9 = Vec3.ElementWiseProduct(vec3 - vec7, massSpaceLocalInertia) / fixedDt;
			Vec3 vec10;
			vec10..ctor((float)(-(float)MathF.Sign(vec2.x)) * MathF.Min(vec5.x, vec9.x), (float)(-(float)MathF.Sign(vec2.y)) * MathF.Min(vec5.y, vec9.y), (float)(-(float)MathF.Sign(vec2.z)) * MathF.Min(vec5.z, vec9.z), -1f);
			rotation = centerOfMassGlobalFrame.rotation;
			Vec3 angularDragTorqueGlobal = rotation.TransformToParent(ref vec10);
			dragComputationResult.AngularDragTorqueGlobal = angularDragTorqueGlobal;
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00069C30 File Offset: 0x00067E30
		private static Vec3 ComputeVelocityFactorForClampingDrag(Vec3 absLinearVelocityLocal)
		{
			Vec3 vec;
			vec..ctor(7f, 20f, 20f, -1f);
			Vec3 zero = Vec3.Zero;
			for (int i = 0; i < 3; i++)
			{
				float num = absLinearVelocityLocal[i] - vec[i];
				if (num > 0f)
				{
					zero[i] = MathF.Pow(num, 4f);
				}
			}
			return zero;
		}

		// Token: 0x04000866 RID: 2150
		public const byte VerticalPartitionCount = 3;

		// Token: 0x04000867 RID: 2151
		public const byte HorizontalPartitionCount = 2;

		// Token: 0x0400086D RID: 2157
		private NavalPhysics.NavalPhysicsParameters _physicsParameters;

		// Token: 0x0400086F RID: 2159
		private float _stabilityAvgSubmergedHeight;

		// Token: 0x04000870 RID: 2160
		private int _stabilitySubmergedFloaterCount;

		// Token: 0x04000871 RID: 2161
		private float _minFloaterEntitialBottomPos;

		// Token: 0x04000872 RID: 2162
		private Scene _ownScene;

		// Token: 0x04000873 RID: 2163
		private float _maxFloaterEntitialTopPos;

		// Token: 0x04000874 RID: 2164
		private float _minimumFloaterDurabilityToFloatWhileNotSinking;

		// Token: 0x04000879 RID: 2169
		[EditableScriptComponentVariable(false, "")]
		public Vec3 AngularDragTerm;

		// Token: 0x0400087A RID: 2170
		[EditableScriptComponentVariable(true, "Sink")]
		private SimpleButton _sinkButton = new SimpleButton();

		// Token: 0x0400087B RID: 2171
		private float _angularDragYSideComponentTerm;

		// Token: 0x0400087D RID: 2173
		[EditableScriptComponentVariable(false, "")]
		public Vec3 AngularDampingTerm;

		// Token: 0x0400087E RID: 2174
		private float _angularDampingYSideComponentTerm;

		// Token: 0x04000880 RID: 2176
		private float _cachedMass;

		// Token: 0x04000881 RID: 2177
		private float[] _shipPartsDurabilities;

		// Token: 0x04000882 RID: 2178
		private NavalPhysics.ShipPart[] _floaterVolumesShipPartMap;

		// Token: 0x04000883 RID: 2179
		private float[] _shipPartsTargetDurabilities;

		// Token: 0x04000884 RID: 2180
		private VolumeDataForSubmergeComputation[] _floaterVolumeData;

		// Token: 0x04000885 RID: 2181
		private UIntPtr _floaterVolumeDataPinnedPointer = UIntPtr.Zero;

		// Token: 0x04000886 RID: 2182
		private GCHandle _floaterVolumeDataPinnedGCHandler;

		// Token: 0x04000887 RID: 2183
		private float _totalFloaterVolumeCached;

		// Token: 0x04000888 RID: 2184
		private ShipForceRecord _shipForceRecord;

		// Token: 0x04000889 RID: 2185
		private NavalPhysics.BuoyancyComputationResult _buoyancyComputationResult;

		// Token: 0x0400088A RID: 2186
		private NavalPhysics.DragForceComputationResult _dragComputationResult;

		// Token: 0x0400088B RID: 2187
		private MatrixFrame _anchorGlobalFrame;

		// Token: 0x0400088C RID: 2188
		private float _anchorForceMultiplier = 1f;

		// Token: 0x0400088D RID: 2189
		private Vec3 _weightedAgentsPosition;

		// Token: 0x0400088E RID: 2190
		private float _totalMass;

		// Token: 0x0400088F RID: 2191
		private Vec3 _committedWeightedAgentsPosition;

		// Token: 0x04000890 RID: 2192
		private float _committedTotalMass;

		// Token: 0x04000891 RID: 2193
		private NavalPhysics.WaterDriftForceData _continuousDriftForceData;

		// Token: 0x02000212 RID: 530
		public struct NavalPhysicsParameters
		{
			// Token: 0x04000EC5 RID: 3781
			public float OverrideMass;

			// Token: 0x04000EC6 RID: 3782
			public float MassMultiplier;

			// Token: 0x04000EC7 RID: 3783
			public Vec3 MomentOfInertiaMultiplier;

			// Token: 0x04000EC8 RID: 3784
			public float FloatingForceMultiplier;

			// Token: 0x04000EC9 RID: 3785
			public float MaximumSubmergedVolumeRatio;

			// Token: 0x04000ECA RID: 3786
			public float ForwardDragMultiplier;

			// Token: 0x04000ECB RID: 3787
			public LinearFrictionTerm LinearFrictionMultiplier;

			// Token: 0x04000ECC RID: 3788
			public Vec3 AngularFrictionMultiplier;

			// Token: 0x04000ECD RID: 3789
			public float TorqueMultiplierOfLateralBuoyantForces;

			// Token: 0x04000ECE RID: 3790
			public Vec3 TorqueMultiplierOfVerticalBuoyantForces;

			// Token: 0x04000ECF RID: 3791
			public float UpSideDownFrictionMultiplier;

			// Token: 0x04000ED0 RID: 3792
			public float MaxLinearSpeedForLateralDragCenterShift;

			// Token: 0x04000ED1 RID: 3793
			public float MaxLateralDragShift;

			// Token: 0x04000ED2 RID: 3794
			public float LateralDragShiftCriticalAngle;

			// Token: 0x04000ED3 RID: 3795
			public float StepAgentWeightMultiplier;

			// Token: 0x04000ED4 RID: 3796
			public bool MakeAgentsStepToEntityEvenUnderWater;
		}

		// Token: 0x02000213 RID: 531
		public struct BuoyancyComputationResult
		{
			// Token: 0x0600192D RID: 6445 RVA: 0x000A7F1C File Offset: 0x000A611C
			public void Reset()
			{
				this.PitchSubmergedAreaFactor = 0f;
				this.RollSubmergedAreaFactor = 0f;
				this.SubmergedHeightFactor = 0f;
				this.SubmergedFloaterCountFactor = 1f;
				this.AvgLocalBuoyancyApplyPosition = Vec3.Zero;
				this.NetGlobalBuoyancyForce = Vec3.Zero;
				this.NetBuoyancyTorque = Vec3.Zero;
				this.SimulatingAirFriction = false;
			}

			// Token: 0x04000ED5 RID: 3797
			public float PitchSubmergedAreaFactor;

			// Token: 0x04000ED6 RID: 3798
			public float RollSubmergedAreaFactor;

			// Token: 0x04000ED7 RID: 3799
			public float SubmergedHeightFactor;

			// Token: 0x04000ED8 RID: 3800
			public float SubmergedFloaterCountFactor;

			// Token: 0x04000ED9 RID: 3801
			public Vec3 AvgLocalBuoyancyApplyPosition;

			// Token: 0x04000EDA RID: 3802
			public Vec3 NetGlobalBuoyancyForce;

			// Token: 0x04000EDB RID: 3803
			public Vec3 NetBuoyancyTorque;

			// Token: 0x04000EDC RID: 3804
			public bool SimulatingAirFriction;
		}

		// Token: 0x02000214 RID: 532
		public struct DragForceComputationResult
		{
			// Token: 0x0600192E RID: 6446 RVA: 0x000A7F80 File Offset: 0x000A6180
			public void Reset()
			{
				this.CenterOfLateralDragLocal = Vec3.Zero;
				this.LateralDragForceGlobal = Vec3.Zero;
				this.CenterOfVerticalDragLocal = Vec3.Zero;
				this.VerticalDragForceGlobal = Vec3.Zero;
				this.CenterOfLongitudinalDragLocal = Vec3.Zero;
				this.LongitudinalDragForceGlobal = Vec3.Zero;
				this.AngularDragTorqueGlobal = Vec3.Zero;
				this.DriftForceFromAngularDragGlobal = Vec3.Zero;
			}

			// Token: 0x04000EDD RID: 3805
			public Vec3 CenterOfLateralDragLocal;

			// Token: 0x04000EDE RID: 3806
			public Vec3 LateralDragForceGlobal;

			// Token: 0x04000EDF RID: 3807
			public Vec3 CenterOfVerticalDragLocal;

			// Token: 0x04000EE0 RID: 3808
			public Vec3 VerticalDragForceGlobal;

			// Token: 0x04000EE1 RID: 3809
			public Vec3 CenterOfLongitudinalDragLocal;

			// Token: 0x04000EE2 RID: 3810
			public Vec3 LongitudinalDragForceGlobal;

			// Token: 0x04000EE3 RID: 3811
			public Vec3 AngularDragTorqueGlobal;

			// Token: 0x04000EE4 RID: 3812
			public Vec3 DriftForceFromAngularDragGlobal;
		}

		// Token: 0x02000215 RID: 533
		public struct WaterDriftForceData
		{
			// Token: 0x0600192F RID: 6447 RVA: 0x000A7FE8 File Offset: 0x000A61E8
			public void Initialize()
			{
				this.DriftSpeed = 0f;
				this.DriftForceTimer = 0f;
				this.DriftRandom = new MBFastRandom();
				this.DriftForceTimer = this.DriftRandom.NextFloatRanged(0f, 31.415928f);
				this.ResultForce = Vec3.Zero;
			}

			// Token: 0x04000EE5 RID: 3813
			public float DriftSpeed;

			// Token: 0x04000EE6 RID: 3814
			public float DriftForceTimer;

			// Token: 0x04000EE7 RID: 3815
			public MBFastRandom DriftRandom;

			// Token: 0x04000EE8 RID: 3816
			public Vec3 ResultForce;
		}

		// Token: 0x02000216 RID: 534
		public enum ShipPart : byte
		{
			// Token: 0x04000EEA RID: 3818
			LeftBack,
			// Token: 0x04000EEB RID: 3819
			RightBack,
			// Token: 0x04000EEC RID: 3820
			LeftMid,
			// Token: 0x04000EED RID: 3821
			RightMid,
			// Token: 0x04000EEE RID: 3822
			LeftFront,
			// Token: 0x04000EEF RID: 3823
			RightFront,
			// Token: 0x04000EF0 RID: 3824
			Count
		}

		// Token: 0x02000217 RID: 535
		public enum SinkingState : byte
		{
			// Token: 0x04000EF2 RID: 3826
			Floating,
			// Token: 0x04000EF3 RID: 3827
			Sinking,
			// Token: 0x04000EF4 RID: 3828
			Sunk
		}
	}
}
