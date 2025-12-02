using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.DWA;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009F RID: 159
	public class ShipDWAAgentDelegate : IDWAAgentDelegate
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00059ABC File Offset: 0x00057CBC
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00059AC4 File Offset: 0x00057CC4
		public int Id { get; private set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00059ACD File Offset: 0x00057CCD
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00059AD5 File Offset: 0x00057CD5
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00059ADE File Offset: 0x00057CDE
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00059AE6 File Offset: 0x00057CE6
		public float ShapeOffsetY { get; private set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00059AEF File Offset: 0x00057CEF
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00059AF7 File Offset: 0x00057CF7
		public float ShapeComOffsetY { get; private set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00059B00 File Offset: 0x00057D00
		public ref readonly DWAAgentState State
		{
			get
			{
				return ref this._state;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00059B08 File Offset: 0x00057D08
		public float NeighborDistance
		{
			get
			{
				return this._detectionRadius;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00059B10 File Offset: 0x00057D10
		public float MaxLinearSpeed
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxLinearSpeed;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00059B22 File Offset: 0x00057D22
		public float MaxLinearAcceleration
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxLinearAccel;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00059B34 File Offset: 0x00057D34
		public float MaxAngularSpeed
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxAngularSpeed;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00059B46 File Offset: 0x00057D46
		public float MaxAngularAcceleration
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxAngularAccel;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00059B58 File Offset: 0x00057D58
		bool IDWAAgentDelegate.AvoidAgentCollisions
		{
			get
			{
				return this.OwnerShip.IsAIControlled && this.OwnerShip.AIController.AvoidShipCollisions;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x00059B79 File Offset: 0x00057D79
		bool IDWAAgentDelegate.AvoidObstacleCollisions
		{
			get
			{
				return this.OwnerShip.IsAIControlled && this.OwnerShip.AIController.AvoidObstacleCollisions;
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00059B9C File Offset: 0x00057D9C
		public ShipDWAAgentDelegate(MissionShip ownerShip, in DWASimulatorParameters parameters)
		{
			this.Id = -1;
			this.OwnerShip = ownerShip;
			BoundingBox physicsBoundingBoxWithoutChildren = ownerShip.Physics.PhysicsBoundingBoxWithoutChildren;
			Vec3 physicsBoundingBoxSizeWithoutChildren = ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren;
			Vec3 vec = (physicsBoundingBoxWithoutChildren.min + physicsBoundingBoxWithoutChildren.max) * 0.5f;
			this.ShapeOffsetY = vec.y;
			Vec3 localCenterOfMass = ownerShip.Physics.LocalCenterOfMass;
			this.ShapeComOffsetY = this.ShapeOffsetY - localCenterOfMass.y;
			this._state.ShapeHalfSize = new Vec2(physicsBoundingBoxSizeWithoutChildren.x / 2f, physicsBoundingBoxSizeWithoutChildren.y / 2f);
			this._state.ShapeOffset = new Vec2(0f, this.ShapeComOffsetY);
			DWASimulatorParameters dwasimulatorParameters = parameters;
			this.SetTimeHorizon(dwasimulatorParameters.TimeHorizon);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00059C74 File Offset: 0x00057E74
		void IDWAAgentDelegate.Initialize(int id)
		{
			this.Id = id;
			this.CacheDynamicParameters();
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00059C84 File Offset: 0x00057E84
		void IDWAAgentDelegate.SetParameters(in DWASimulatorParameters parameters)
		{
			DWASimulatorParameters dwasimulatorParameters = parameters;
			this.SetTimeHorizon(dwasimulatorParameters.TimeHorizon);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00059CA5 File Offset: 0x00057EA5
		float IDWAAgentDelegate.GetSafetyFactor()
		{
			return 1f;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00059CAC File Offset: 0x00057EAC
		bool IDWAAgentDelegate.CanPlanTrajectory()
		{
			return this.OwnerShip.IsAIControlled;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00059CC0 File Offset: 0x00057EC0
		bool IDWAAgentDelegate.HasArrivedAtTarget()
		{
			float num;
			float num2;
			return this._hasTarget && this.OwnerShip.AIController.HasArrivedAtTarget(out num, out num2);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00059CEC File Offset: 0x00057EEC
		bool IDWAAgentDelegate.IsAgentEligibleNeighbor(int targetAgentId, IDWAAgentDelegate targetAgentDelegate)
		{
			using (List<MissionShip>.Enumerator enumerator = this.OwnerShip.AIController.ShipCollisionIgnoreList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.DWAAgentId == targetAgentId)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00059D50 File Offset: 0x00057F50
		bool IDWAAgentDelegate.IsObstacleSegmentEligibleNeighbor(IDWAObstacleVertex obstacle1, IDWAObstacleVertex obstacle2)
		{
			return true;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00059D54 File Offset: 0x00057F54
		void IDWAAgentDelegate.OnStateUpdate()
		{
			this.CacheDynamicParameters();
			this._hasTarget = false;
			if (this.OwnerShip.IsAIControlled)
			{
				Vec2 vec;
				Vec2 vec2;
				float targetSpeed;
				this._hasTarget = this.OwnerShip.AIController.GetNextTarget(out vec, out vec2, out targetSpeed);
				if (this._hasTarget)
				{
					this.CacheShipTrajectoryData(vec, vec2, targetSpeed);
				}
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00059DAA File Offset: 0x00057FAA
		void IDWAAgentDelegate.UpdateSelectedAction(float dV, float dOmega)
		{
			if (this.OwnerShip.IsAIControlled)
			{
				this.OwnerShip.AIController.UpdateTrajectory(dV, dOmega);
			}
			this._selectedAction = new ValueTuple<float, float>(dV, dOmega);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00059DD8 File Offset: 0x00057FD8
		float IDWAAgentDelegate.GetGoalDirection(out Vec2 goalDir)
		{
			goalDir = this._shipToTargetDir;
			return this._shipToTargetDistance;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00059DEC File Offset: 0x00057FEC
		[return: TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		ValueTuple<float, float> IDWAAgentDelegate.GetSelectedAction()
		{
			return this._selectedAction;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00059DF4 File Offset: 0x00057FF4
		float IDWAAgentDelegate.ComputeGoalCost(int sampleIndex, in DWAAgentState sampleState, [TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})] ValueTuple<float, float> targetOcclusion)
		{
			if (!this._hasTarget)
			{
				return 0f;
			}
			float num = 8f;
			float num2 = 16f;
			float num3 = 16f;
			float num4 = 1f;
			float num5 = 0.5f;
			float num6 = 0.1f;
			DWAAgentState dwaagentState = sampleState;
			Vec2 shapeCenter = dwaagentState.ShapeCenter;
			Vec2 direction = sampleState.Direction;
			Vec2 linearVelocity = sampleState.LinearVelocity;
			Vec2 vec2;
			Vec2 vec = vec2 = this._targetPos - shapeCenter;
			float num7 = vec2.Normalize();
			if (num7 <= 1E-06f)
			{
				vec2 = this._targetHeadingDir;
			}
			float distance = MathF.Abs(Vec2.DotProduct(vec, this._shipToTargetNormalDir));
			float x = sampleState.ShapeHalfSize.x;
			float y = sampleState.ShapeHalfSize.y;
			float num8 = 2f * y;
			float num9 = MBMath.SmoothStep(0.15f, 0.85f, targetOcclusion.Item2);
			float num10 = DWAHelpers.GateNear(targetOcclusion.Item1, num8, num8);
			float num11 = MathF.Clamp(num9 * num10, 0f, 1f);
			float num12 = 1f - num11;
			float num13 = this._timeHorizon * this.MaxLinearSpeed;
			float num14 = this._shipToTargetDistance - num7;
			float num15 = 0f;
			if (num14 >= 0f)
			{
				float num16 = MathF.Min(this._shipToTargetDistance, num13);
				num15 = MathF.Clamp(num14 / MathF.Max(num16, 0.001f), 0f, 1f);
			}
			float num17 = num * (1f - num15);
			float num18 = 0f;
			if (num14 < 0f)
			{
				num18 = -num14 / num13;
				num18 = MathF.Min(num18, 1f);
			}
			float num19 = num2 * num18;
			float num20 = MathF.Clamp(Vec2.DotProduct(direction, this._targetHeadingDir), -1f, 1f);
			float num21 = MathF.Clamp(Vec2.DotProduct(direction, vec2), -1f, 1f);
			float num22 = 0.5f * (1f - num20);
			float num23 = 0.5f * (1f - num21);
			float num24 = DWAHelpers.GateNear(distance, 0.5f * x, 0.5f * x);
			float num25 = num24 * num22 + (1f - num24) * num23;
			float num26 = 0.2f + 0.8f * DWAHelpers.GateNear(num7, 2.5f * num8, x);
			float num27 = num3 * (num12 * num12) * num26 * num25;
			float num28 = MathF.Clamp(Vec2.DotProduct(linearVelocity, direction) / this.MaxLinearSpeed, -1f, 1f);
			float num29 = DWAHelpers.GateFar(num7, 2f * num8, num8);
			float num30 = num4 * num12 * num29 * MathF.Max(0f, -num28);
			float num31 = Vec2.DotProduct(linearVelocity, this._targetHeadingDir);
			float num32 = MathF.Abs(this._targetSpeed - num31) / this.MaxLinearSpeed;
			float num33 = DWAHelpers.GateNear(num7, 3f * num8, num8);
			float num34 = num5 * num12 * num33 * MathF.Clamp(num32, 0f, 1f);
			Vec2 vec3 = this.OwnerShip.Scene.GetGlobalWindVelocity();
			if (vec3.Normalize() <= 1E-06f)
			{
				vec3 = this._targetHeadingDir;
			}
			float num35 = MathF.Clamp(Vec2.DotProduct(direction, vec3), -1f, 1f);
			float num36 = 0.5f * (1f - num35);
			float num37 = DWAHelpers.GateFar(num7, 2f * num8, num8);
			float num38 = num6 * num12 * num37 * num36;
			return num17 + num19 + num27 + num30 + num34 + num38;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0005A158 File Offset: 0x00058358
		void IDWAAgentDelegate.ComputeExternalAccelerationsOnState(float dt, in DWAAgentState state, out Vec2 extLinearAcc, out float extAngularAcc)
		{
			extLinearAcc = Vec2.Zero;
			extAngularAcc = 0f;
			MatrixFrame matrixFrame = default(MatrixFrame);
			DWAAgentState dwaagentState = state;
			matrixFrame.origin = dwaagentState.Position3D;
			Vec2 vec = state.Direction;
			matrixFrame.rotation.f = vec.ToVec3(0f);
			matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			NavalPhysics physics = this.OwnerShip.Physics;
			NavalPhysics.BuoyancyComputationResult buoyancyComputationResult = default(NavalPhysics.BuoyancyComputationResult);
			buoyancyComputationResult.NetGlobalBuoyancyForce = physics.Mass * -MBGlobals.GravitationalAcceleration;
			buoyancyComputationResult.SimulatingAirFriction = true;
			buoyancyComputationResult.SubmergedHeightFactor = 1f;
			buoyancyComputationResult.SubmergedFloaterCountFactor = 1f;
			buoyancyComputationResult.PitchSubmergedAreaFactor = 1f;
			buoyancyComputationResult.RollSubmergedAreaFactor = 1f;
			NavalPhysics.DragForceComputationResult dragForceComputationResult = default(NavalPhysics.DragForceComputationResult);
			MatrixFrame matrixFrame2;
			matrixFrame2.rotation = matrixFrame.rotation;
			Vec3 vec2 = physics.LocalCenterOfMass;
			matrixFrame2.origin = matrixFrame.TransformToParent(ref vec2);
			int substepCount = 1;
			vec2 = state.AngularVelocity * Vec3.Up;
			Vec3 vec3 = physics.MassSpaceInertia;
			NavalPhysics.ComputeAngularDrag(dt, substepCount, vec2, matrixFrame2, vec3, physics.PhysicsParameters, buoyancyComputationResult, physics.AngularDragTerm, physics.AngularDampingTerm, physics.AngularDragYSideComponentTerm, physics.AngularDampingYSideComponentTerm, ref dragForceComputationResult);
			int substepCount2 = 1;
			vec = state.LinearVelocity;
			vec2 = vec.ToVec3(0f);
			float mass = physics.Mass;
			vec3 = physics.LocalCenterOfMass;
			ref readonly NavalPhysics.NavalPhysicsParameters physicsParameters = ref physics.PhysicsParameters;
			LinearFrictionTerm linearDragTerm = physics.LinearDragTerm;
			LinearFrictionTerm linearDampingTerm = physics.LinearDampingTerm;
			LinearFrictionTerm constantLinearDampingTerm = physics.ConstantLinearDampingTerm;
			float num;
			NavalPhysics.ComputeLinearDrag(dt, substepCount2, vec2, matrixFrame, mass, vec3, physicsParameters, buoyancyComputationResult, linearDragTerm, linearDampingTerm, constantLinearDampingTerm, physics.MinFloaterEntitialBottomPos, physics.MaxFloaterEntitialTopPos, ref dragForceComputationResult, out num);
			extLinearAcc += (dragForceComputationResult.LateralDragForceGlobal.AsVec2 + dragForceComputationResult.LongitudinalDragForceGlobal.AsVec2) / physics.Mass;
			extAngularAcc += dragForceComputationResult.AngularDragTorqueGlobal.z / physics.MassSpaceInertia.z;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0005A364 File Offset: 0x00058564
		private void CacheDynamicParameters()
		{
			MatrixFrame globalFrame = this.OwnerShip.GlobalFrame;
			this._state.Position = globalFrame.origin.AsVec2;
			this._state.PositionZ = globalFrame.origin.z;
			this._state.Direction = globalFrame.rotation.f.AsVec2.Normalized();
			this._state.LinearVelocity = this.OwnerShip.Physics.LinearVelocity.AsVec2;
			this._state.AngularVelocity = this.OwnerShip.Physics.AngularVelocity.z;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0005A411 File Offset: 0x00058611
		private static float ComputeDetectionRadius(float halfLength, float timeHorizon, float maxLinearSpeed)
		{
			return 4f * halfLength + timeHorizon * maxLinearSpeed;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0005A420 File Offset: 0x00058620
		private void CacheShipTrajectoryData(in Vec2 targetPos, in Vec2 targetDir, float targetSpeed)
		{
			this._targetPos = targetPos;
			this._targetSpeed = targetSpeed;
			Vec2 vec = this.OwnerShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			this._shipToTargetDir = this._targetPos - this.State.Position;
			this._shipToTargetDistance = this._shipToTargetDir.Normalize();
			if (this._shipToTargetDistance <= 1E-06f)
			{
				this._shipToTargetDir = vec;
				this._shipToTargetDistance = 0f;
			}
			this._targetHeadingDir = targetDir;
			if (this._targetHeadingDir.Normalize() <= 1E-06f)
			{
				this._targetHeadingDir = vec;
			}
			this._dotShipFwdToTargetHeading = Vec2.DotProduct(vec, this._targetHeadingDir);
			Vec2 vec2 = this.State.Position - this._targetPos;
			Vec2 vec3 = Vec2.DotProduct(vec2, this._targetHeadingDir) * this._targetHeadingDir;
			Vec2 vec4 = vec2 - vec3;
			if (vec3.LengthSquared >= 1E-05f)
			{
				this._shipToTargetTangentDir = -vec3;
				this._shipToTargetTangentDir.Normalize();
			}
			else
			{
				this._shipToTargetTangentDir = -this._targetHeadingDir;
			}
			if (vec4.LengthSquared >= 1E-05f)
			{
				this._shipToTargetNormalDir = -vec4;
				return;
			}
			this._shipToTargetNormalDir = (-this._targetHeadingDir).LeftVec();
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0005A58D File Offset: 0x0005878D
		private void SetTimeHorizon(float timeHorizon)
		{
			this._timeHorizon = timeHorizon;
			this._detectionRadius = ShipDWAAgentDelegate.ComputeDetectionRadius(this._state.ShapeHalfSize.y, timeHorizon, this.OwnerShip.MissionShipObject.MaxLinearSpeed);
		}

		// Token: 0x0400071E RID: 1822
		private DWAAgentState _state;

		// Token: 0x0400071F RID: 1823
		private float _detectionRadius;

		// Token: 0x04000720 RID: 1824
		private bool _hasTarget;

		// Token: 0x04000721 RID: 1825
		private Vec2 _targetPos;

		// Token: 0x04000722 RID: 1826
		private Vec2 _targetHeadingDir;

		// Token: 0x04000723 RID: 1827
		private Vec2 _shipToTargetDir;

		// Token: 0x04000724 RID: 1828
		private Vec2 _shipToTargetNormalDir;

		// Token: 0x04000725 RID: 1829
		private Vec2 _shipToTargetTangentDir;

		// Token: 0x04000726 RID: 1830
		private float _dotShipFwdToTargetHeading;

		// Token: 0x04000727 RID: 1831
		private float _targetSpeed;

		// Token: 0x04000728 RID: 1832
		private float _shipToTargetDistance;

		// Token: 0x04000729 RID: 1833
		private float _timeHorizon;

		// Token: 0x0400072A RID: 1834
		[TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		private ValueTuple<float, float> _selectedAction;
	}
}
