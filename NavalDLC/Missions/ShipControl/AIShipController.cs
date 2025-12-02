using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x02000086 RID: 134
	public class AIShipController : ShipController
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0003D833 File Offset: 0x0003BA33
		internal MBReadOnlyList<MissionShip> ShipCollisionIgnoreList
		{
			get
			{
				return this._shipCollisionIgnoreList;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0003D83B File Offset: 0x0003BA3B
		public bool CanAvoidCollisions
		{
			get
			{
				return this._ownerShip.HasDWAAgent && this.CollisionChecksActive && (this.AvoidShipCollisions || this.AvoidObstacleCollisions);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0003D864 File Offset: 0x0003BA64
		internal bool CollisionChecksActive
		{
			get
			{
				return this._collisionChecksActive;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0003D86C File Offset: 0x0003BA6C
		internal bool AvoidShipCollisions
		{
			get
			{
				return this._avoidShipCollisions;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0003D874 File Offset: 0x0003BA74
		internal bool AvoidObstacleCollisions
		{
			get
			{
				return this._avoidObstacleCollisions;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0003D87C File Offset: 0x0003BA7C
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0003D884 File Offset: 0x0003BA84
		internal float DesiredLinearAcceleration { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0003D88D File Offset: 0x0003BA8D
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0003D895 File Offset: 0x0003BA95
		internal float DesiredAngularAcceleration { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0003D89E File Offset: 0x0003BA9E
		public bool HasTarget
		{
			get
			{
				return this._targetMode > AIShipController.TargetMode.None;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0003D8A9 File Offset: 0x0003BAA9
		public bool HasNavigationPath
		{
			get
			{
				if (this._navigationPath == null && this._navalShipsLogic.SceneHasNavMeshForPathFinding)
				{
					this._navigationPath = new NavigationPath();
					this._lastNavPathPointIndex = -1;
				}
				return this._navigationPath != null;
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0003D8DC File Offset: 0x0003BADC
		public AIShipController(MissionShip ownerShip) : base(ownerShip)
		{
			this._controllerType = ShipControllerType.AI;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this.ClearTarget();
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0003D934 File Offset: 0x0003BB34
		public override ShipInputRecord Update(float dt)
		{
			ShipInputRecord shipInputRecord = ShipInputRecord.None();
			if (this.UpdateTargetState())
			{
				float num;
				float desiredLinearAcceleration;
				bool flag = this.HasArrivedAtTarget(out num, out desiredLinearAcceleration);
				if (this._stopOnArrival && flag)
				{
					this.ClearTarget();
					shipInputRecord = ShipInputRecord.Stop();
				}
				else if (!flag)
				{
					ShipInputRecord shipInputRecord2 = shipInputRecord;
					MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
					Vec2 vec = globalFrame.rotation.f.AsVec2;
					Vec2 vec2 = vec.Normalized();
					globalFrame = this._ownerShip.GameEntity.GetGlobalFrame();
					Vec3 linearVelocity = this._ownerShip.Physics.LinearVelocity;
					Vec3 shipLocalVelocity = globalFrame.rotation.TransformToLocal(ref linearVelocity);
					vec = this._ownerShip.Scene.GetGlobalWindVelocity();
					float desiredAngularAcceleration = this.DesiredAngularAcceleration;
					desiredLinearAcceleration = this.DesiredLinearAcceleration;
					AIShipController.DecideControl(shipInputRecord2, vec2, vec, desiredAngularAcceleration, desiredLinearAcceleration, this._ownerShip.MissionShipObject.MaxLinearAccel, this._ownerShip.MissionShipObject.MaxAngularAccel, out shipInputRecord, shipLocalVelocity);
				}
			}
			this._inputRecord = shipInputRecord;
			return this._inputRecord;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0003DA40 File Offset: 0x0003BC40
		public void SetTargetPosition(in Vec2 targetPosition, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.Position;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			Vec2 vec = this._ownerShip.GlobalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			NavalState targetState = new NavalState(ref targetPosition, ref vec, 0f);
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0003DAC8 File Offset: 0x0003BCC8
		public void SetTargetState(in Vec2 targetPosition, in Vec2 targetDirection, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.State;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			NavalState targetState = new NavalState(ref targetPosition, ref targetDirection, 0f);
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0003DB2C File Offset: 0x0003BD2C
		public void SetTargetState(in NavalState targetState, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.State;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0003DB84 File Offset: 0x0003BD84
		public void SetTargetShip(in MissionShip targetShip, bool stopOnArrival = false, bool ignoreTargetShipCollision = false)
		{
			this._targetMode = AIShipController.TargetMode.Ship;
			this.SetTargetShipAux(targetShip, ignoreTargetShipCollision);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			NavalState navalState = this._targetShip.GetNavalState();
			if (this.HasNavigationPath)
			{
				NavalState navalState2 = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState2, navalState, false);
			}
			this._targetState = navalState;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0003DBE8 File Offset: 0x0003BDE8
		public void SetTargetShipWithOffset(in MissionShip targetShip, in NavalVec localOffset, bool stopOnArrival = false, bool ignoreTargetShipCollision = false)
		{
			this._targetMode = AIShipController.TargetMode.ShipOffset;
			this.SetTargetShipAux(targetShip, ignoreTargetShipCollision);
			this._targetOffset = localOffset;
			this._stopOnArrival = stopOnArrival;
			NavalState navalState = this._targetShip.GetNavalState(localOffset);
			if (this.HasNavigationPath)
			{
				NavalState navalState2 = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState2, navalState, false);
			}
			this._targetState = navalState;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0003DC4C File Offset: 0x0003BE4C
		internal void AddShipToCollisionIgnoreListOnAccountOfRamming(MissionShip ship)
		{
			this.AddShipToCollisionIgnoreList(ship);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0003DC55 File Offset: 0x0003BE55
		internal void AddShipToCollisionIgnoreList(MissionShip ship)
		{
			if (!this._shipCollisionIgnoreList.Contains(ship))
			{
				this._shipCollisionIgnoreList.Add(ship);
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0003DC71 File Offset: 0x0003BE71
		internal void SetAvoidShipCollisions(bool value = true)
		{
			this._avoidShipCollisions = value;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003DC7A File Offset: 0x0003BE7A
		internal void RemoveShipFromCollisionIgnoreListOnAccountOfRamming(MissionShip ship)
		{
			this.RemoveShipFromCollisionIgnoreList(ship);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0003DC83 File Offset: 0x0003BE83
		internal void RemoveShipFromCollisionIgnoreList(MissionShip ship)
		{
			this._shipCollisionIgnoreList.Remove(ship);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0003DC92 File Offset: 0x0003BE92
		internal void SetAvoidObstacleCollisions(bool value = true)
		{
			this._avoidObstacleCollisions = value;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0003DC9B File Offset: 0x0003BE9B
		internal void SetCollisionChecksActive(bool value = true)
		{
			this._collisionChecksActive = value;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
		internal void ClearShipCollisionIgnoreList()
		{
			this._shipCollisionIgnoreList.Clear();
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0003DCB1 File Offset: 0x0003BEB1
		internal bool CheckShipInCollisionIgnoreList(MissionShip ship)
		{
			return this._shipCollisionIgnoreList.Contains(ship);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0003DCC0 File Offset: 0x0003BEC0
		public bool GetRawTargetState(out Vec2 targetPosition, out Vec2 targetDirection, out float targetSpeed)
		{
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				targetPosition = this._targetState.Position;
				targetDirection = this._targetState.Direction;
				targetSpeed = this._targetState.Speed;
				return true;
			}
			targetPosition = Vec2.Invalid;
			targetDirection = Vec2.Invalid;
			targetSpeed = 0f;
			return false;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0003DD24 File Offset: 0x0003BF24
		public bool GetNextTarget(out Vec2 targetPosition, out Vec2 targetDirection, out float targetSpeed)
		{
			if (this._targetMode == AIShipController.TargetMode.None)
			{
				targetPosition = Vec2.Invalid;
				targetDirection = Vec2.Invalid;
				targetSpeed = 0f;
				return false;
			}
			if (this.HasNavigationPath)
			{
				NavalState nextTargetStateOverPath = this.GetNextTargetStateOverPath();
				targetPosition = nextTargetStateOverPath.Position;
				targetDirection = nextTargetStateOverPath.Direction;
				targetSpeed = this._targetState.Speed;
				return true;
			}
			return this.GetRawTargetState(out targetPosition, out targetDirection, out targetSpeed);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0003DD9C File Offset: 0x0003BF9C
		public bool HasArrivedAtTarget(out float postionErrorSquared, out float rotationError)
		{
			float num = this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.y / 20f;
			float num2 = 0.2617994f;
			NavalState navalState = this._ownerShip.GetNavalState();
			NavalVec navalVec = this._targetState - navalState;
			postionErrorSquared = navalVec.DeltaPosition.LengthSquared;
			rotationError = MathF.Abs(navalVec.DeltaOrientation);
			return postionErrorSquared < num * num && rotationError < num2;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0003DE14 File Offset: 0x0003C014
		internal void UpdateTrajectory(float desiredLinearAcceleration, float desiredAngularAcceleration)
		{
			this.DesiredLinearAcceleration = desiredLinearAcceleration;
			this.DesiredAngularAcceleration = desiredAngularAcceleration;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0003DE24 File Offset: 0x0003C024
		public void ClearTarget()
		{
			if (this._ignoreTargetShipCollision)
			{
				this.RemoveShipFromCollisionIgnoreList(this._targetShip);
				this._ignoreTargetShipCollision = false;
			}
			this._targetShip = null;
			this._targetMode = AIShipController.TargetMode.None;
			this._targetState = NavalState.Zero;
			if (this.HasNavigationPath)
			{
				this._navigationPath.Size = 0;
				this._lastNavPathPointIndex = -1;
			}
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = false;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003DE94 File Offset: 0x0003C094
		public bool UpdateTargetState()
		{
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				if (this._targetMode == AIShipController.TargetMode.Position)
				{
					Vec2 vec = this._ownerShip.GlobalFrame.rotation.f.AsVec2;
					vec = vec.Normalized();
					this._targetState.SetTargetDirection(vec);
					if (this.HasNavigationPath)
					{
						this.UpdateNavigationPath(navalState);
					}
					return true;
				}
				if (this._targetMode == AIShipController.TargetMode.State)
				{
					if (this.HasNavigationPath)
					{
						this.UpdateNavigationPath(navalState);
					}
					return true;
				}
				if (this._targetMode == AIShipController.TargetMode.Ship || this._targetMode == AIShipController.TargetMode.ShipOffset)
				{
					NavalState navalState2;
					if (this._targetMode == AIShipController.TargetMode.Ship)
					{
						navalState2 = this._targetShip.GetNavalState();
					}
					else
					{
						navalState2 = this._targetShip.GetNavalState(this._targetOffset);
					}
					if (this.HasNavigationPath)
					{
						this.ReComputeNavigationPath(navalState, navalState2, false);
					}
					this._targetState = navalState2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0003DF7C File Offset: 0x0003C17C
		public float GetTargetStateZ()
		{
			float result = 0f;
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				if (this._targetMode == AIShipController.TargetMode.Ship)
				{
					result = this._targetShip.GlobalFrame.origin.z;
				}
				else if (this._targetMode == AIShipController.TargetMode.ShipOffset)
				{
					Vec3 origin = this._targetShip.GlobalFrame.origin;
					float waterLevelAtPosition = this._ownerShip.Scene.GetWaterLevelAtPosition(origin.AsVec2, true, false);
					float num = MathF.Max(0f, origin.z - waterLevelAtPosition);
					result = this._ownerShip.Scene.GetWaterLevelAtPosition(this._targetState.Position, true, false) + num;
				}
				else
				{
					result = this._ownerShip.Scene.GetWaterLevelAtPosition(this._targetState.Position, true, false);
				}
			}
			return result;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0003E048 File Offset: 0x0003C248
		private ShipInputRecord StabilizeInput(ShipInputRecord inputRecord)
		{
			int num = 5;
			RowerLateralInput rowerLateral = this._inputRecord.RowerLateral;
			RowerLongitudinalInput rowerLongitudinal = this._inputRecord.RowerLongitudinal;
			RowerLongitudinalInput rowerLongitudinalDoubleTap = this._inputRecord.RowerLongitudinalDoubleTap;
			float rudderLateral = this._inputRecord.RudderLateral;
			SailInput sail = this._inputRecord.Sail;
			if (inputRecord.RowerLateral != rowerLateral)
			{
				this._rowerLateralDebounceCounter += 1U;
				if ((ulong)this._rowerLateralDebounceCounter >= (ulong)((long)num))
				{
					rowerLateral = inputRecord.RowerLateral;
					this._rowerLateralDebounceCounter = 0U;
				}
			}
			else
			{
				this._rowerLateralDebounceCounter = 0U;
			}
			if (inputRecord.RowerLongitudinal != rowerLongitudinal)
			{
				this._rowerLongitudinalDebounceCounter += 1U;
				if ((ulong)this._rowerLongitudinalDebounceCounter >= (ulong)((long)num))
				{
					rowerLongitudinal = inputRecord.RowerLongitudinal;
					this._rowerLongitudinalDebounceCounter = 0U;
				}
			}
			else
			{
				this._rowerLongitudinalDebounceCounter = 0U;
			}
			if (inputRecord.RudderLateral != rudderLateral)
			{
				this._rudderLateralDebounceCounter += 1U;
				if ((ulong)this._rudderLateralDebounceCounter >= (ulong)((long)num))
				{
					rudderLateral = inputRecord.RudderLateral;
					this._rudderLateralDebounceCounter = 0U;
				}
			}
			else
			{
				this._rudderLateralDebounceCounter = 0U;
			}
			if (inputRecord.Sail != sail)
			{
				this._sailDebounceCounter += 1U;
				if ((ulong)this._sailDebounceCounter >= (ulong)((long)num))
				{
					sail = inputRecord.Sail;
					this._sailDebounceCounter = 0U;
				}
			}
			else
			{
				this._sailDebounceCounter = 0U;
			}
			return new ShipInputRecord(rowerLateral, rowerLongitudinal, rowerLongitudinalDoubleTap, rudderLateral, sail);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0003E191 File Offset: 0x0003C391
		private void SetTargetShipAux(MissionShip targetShip, bool ignoreCollision = false)
		{
			if (this._ignoreTargetShipCollision != ignoreCollision || this._targetShip != targetShip)
			{
				if (this._ignoreTargetShipCollision)
				{
					this.RemoveShipFromCollisionIgnoreList(this._targetShip);
				}
				if (ignoreCollision)
				{
					this.AddShipToCollisionIgnoreList(targetShip);
				}
				this._ignoreTargetShipCollision = ignoreCollision;
				this._targetShip = targetShip;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0003E1D4 File Offset: 0x0003C3D4
		private static void DecideControl(in ShipInputRecord oldInputRecord, in Vec2 shipForward2D, in Vec2 globalWindVelocity, float desiredAngularAcceleration, in float desiredLinearAcceleration, float maxLinearAcceleration, float maxAngularAcceleration, out ShipInputRecord inputRecord, Vec3 shipLocalVelocity)
		{
			inputRecord = ShipInputRecord.None();
			float num = MathF.Abs(desiredAngularAcceleration);
			bool flag = num > 0.3f;
			if (num > 0.01f && flag)
			{
				if (desiredAngularAcceleration > 0f)
				{
					inputRecord.SetRowerLateral(RowerLateralInput.Left);
				}
				else if (desiredAngularAcceleration < 0f)
				{
					inputRecord.SetRowerLateral(RowerLateralInput.Right);
				}
			}
			float num2 = MathF.Abs(desiredLinearAcceleration);
			if (flag)
			{
				if (shipLocalVelocity.y > 1f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Backward);
				}
				else if (shipLocalVelocity.y < -1f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Forward);
				}
			}
			else if (num2 >= 0.01f)
			{
				if (desiredLinearAcceleration >= 0f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Forward);
				}
				else
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Backward);
				}
			}
			float rudderLateral = 0f;
			if (flag)
			{
				rudderLateral = inputRecord.RowerLateral.ToRudderInput();
			}
			else if (desiredAngularAcceleration > 0f)
			{
				rudderLateral = -1f;
			}
			else if (desiredAngularAcceleration < 0f)
			{
				rudderLateral = 1f;
			}
			inputRecord.SetRudderLateral(rudderLateral);
			Vec2 vec = globalWindVelocity;
			float num3 = Vec2.DotProduct(vec.Normalized(), shipForward2D) * desiredLinearAcceleration;
			float num4 = 0.2f * maxLinearAcceleration;
			float num5 = 0.6f * maxLinearAcceleration;
			if (flag)
			{
				inputRecord.SetSail(SailInput.Raised);
				return;
			}
			if (num3 > num5)
			{
				inputRecord.SetSail(SailInput.Full);
				return;
			}
			if (num3 < num4)
			{
				inputRecord.SetSail(SailInput.Raised);
				return;
			}
			ShipInputRecord shipInputRecord = oldInputRecord;
			inputRecord.SetSail(shipInputRecord.Sail);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0003E338 File Offset: 0x0003C538
		private void ReComputeNavigationPath(in NavalState currentState, in NavalState newTargetState, bool forceRecompute = false)
		{
			NavalState navalState;
			Vec2 vec3;
			if (forceRecompute || this.ShouldRecomputePath(currentState, newTargetState))
			{
				navalState = currentState;
				Vec3 vec;
				vec..ctor(navalState.Position, 0f, -1f);
				navalState = newTargetState;
				Vec3 vec2;
				vec2..ctor(navalState.Position, 0f, -1f);
				Mission.Current.Scene.SetAbilityOfFacesWithId(1, true);
				UIntPtr nearestNavigationMeshForPosition = Mission.Current.Scene.GetNearestNavigationMeshForPosition(ref vec, 1000000f, true);
				UIntPtr nearestNavigationMeshForPosition2 = Mission.Current.Scene.GetNearestNavigationMeshForPosition(ref vec2, 1000000f, true);
				float num = MathF.Lerp(this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.x, this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.y, 0.75f, 1E-05f);
				bool flag = nearestNavigationMeshForPosition == this._lastNavPathStartFace && nearestNavigationMeshForPosition2 == this._lastNavPathTargetFace;
				bool flag2 = false;
				if (!flag || this._navigationPath.Size == 0)
				{
					this._navigationPath.Size = 0;
					Mission.Current.Scene.GetPathBetweenAIFaces(nearestNavigationMeshForPosition, nearestNavigationMeshForPosition2, vec.AsVec2, vec2.AsVec2, num, this._navigationPath, null);
					flag2 = true;
				}
				else if (this._navigationPath.Size > 0)
				{
					NavigationPath navigationPath = this._navigationPath;
					int num2 = this._navigationPath.Size - 1;
					navalState = newTargetState;
					vec3 = navalState.Position;
					navigationPath.OverridePathPointAtIndex(num2, ref vec3);
				}
				Mission.Current.Scene.SetAbilityOfFacesWithId(1, false);
				if (flag2)
				{
					this._lastNavPathPointIndex = 0;
					this._lastNavPathHardRecomputeTime = Mission.Current.CurrentTime;
				}
				this._lastNavPathStartFace = nearestNavigationMeshForPosition;
				this._lastNavPathTargetFace = nearestNavigationMeshForPosition2;
				navalState = newTargetState;
				this._lastNavPathTargetPosition = navalState.Position;
				this._navPathTargetDriftAccumulator = 0f;
				this.UpdateNavigationPath(currentState);
				return;
			}
			if (this._navigationPath.Size > 0)
			{
				NavigationPath navigationPath2 = this._navigationPath;
				int num3 = this._navigationPath.Size - 1;
				navalState = newTargetState;
				vec3 = navalState.Position;
				navigationPath2.OverridePathPointAtIndex(num3, ref vec3);
			}
			navalState = newTargetState;
			vec3 = navalState.Position - this._lastNavPathTargetPosition;
			float length = vec3.Length;
			if (length >= 0.0001f)
			{
				this._navPathTargetDriftAccumulator += length;
			}
			navalState = newTargetState;
			this._lastNavPathTargetPosition = navalState.Position;
			this.UpdateNavigationPath(currentState);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003E5AC File Offset: 0x0003C7AC
		private bool ShouldRecomputePath(in NavalState currentState, in NavalState newTargetState)
		{
			if (this._navigationPath.Size == 0)
			{
				return true;
			}
			float num = Mission.Current.CurrentTime - this._lastNavPathHardRecomputeTime;
			Vec2 lastNavPathTargetPosition = this._lastNavPathTargetPosition;
			NavalState navalState = newTargetState;
			Vec2 vec = lastNavPathTargetPosition - navalState.Position;
			if (vec.LengthSquared >= 16f)
			{
				return true;
			}
			if (num >= 0.5f)
			{
				if (this._navPathTargetDriftAccumulator >= 4f)
				{
					return true;
				}
				navalState = currentState;
				vec = navalState.Position;
				navalState = newTargetState;
				Vec2 position = navalState.Position;
				if (this.NavPathStartOrGoalFaceChanged(vec, position))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003E648 File Offset: 0x0003C848
		private bool NavPathStartOrGoalFaceChanged(in Vec2 currentPos, in Vec2 newTargetPos)
		{
			bool result = false;
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, true);
			Vec3 vec;
			vec..ctor(currentPos, 0f, -1f);
			Vec3 vec2;
			vec2..ctor(newTargetPos, 0f, -1f);
			UIntPtr nearestNavigationMeshForPosition = Mission.Current.Scene.GetNearestNavigationMeshForPosition(ref vec, 1000000f, true);
			UIntPtr nearestNavigationMeshForPosition2 = Mission.Current.Scene.GetNearestNavigationMeshForPosition(ref vec2, 1000000f, true);
			if (nearestNavigationMeshForPosition == UIntPtr.Zero || nearestNavigationMeshForPosition2 == UIntPtr.Zero)
			{
				result = true;
			}
			else if (nearestNavigationMeshForPosition != this._lastNavPathStartFace || nearestNavigationMeshForPosition2 != this._lastNavPathTargetFace)
			{
				result = true;
			}
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, false);
			return result;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003E71C File Offset: 0x0003C91C
		private void UpdateNavigationPath(in NavalState currentState)
		{
			Vec2[] pathPoints = this._navigationPath.PathPoints;
			int num = this._navigationPath.Size - 1;
			NavalState navalState = currentState;
			Vec2 position = navalState.Position;
			while (this._lastNavPathPointIndex < num)
			{
				int lastNavPathPointIndex = this._lastNavPathPointIndex;
				int num2 = lastNavPathPointIndex + 1;
				Vec2 vec = pathPoints[lastNavPathPointIndex];
				Vec2 vec2 = pathPoints[num2];
				Vec2 vec3 = position - vec;
				if (vec3.LengthSquared <= 900f)
				{
					this._lastNavPathPointIndex++;
				}
				else
				{
					Vec2 vec4 = vec2 - vec;
					if (vec3.DotProduct(vec4) <= 0f)
					{
						break;
					}
					this._lastNavPathPointIndex++;
				}
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0003E7D0 File Offset: 0x0003C9D0
		private NavalState GetNextTargetStateOverPath()
		{
			if (this._lastNavPathPointIndex < this._navigationPath.Size - 1)
			{
				Vec2 vec = this._navigationPath[this._lastNavPathPointIndex];
				return new NavalState(ref vec, (this._navigationPath[this._lastNavPathPointIndex + 1] - this._navigationPath[this._lastNavPathPointIndex]).RotationInRadians, 0f);
			}
			return this._targetState;
		}

		// Token: 0x04000530 RID: 1328
		public const float ProportionalControllerSamplingPeriod = 0.033333335f;

		// Token: 0x04000531 RID: 1329
		private const float LateralInputAccelerationThreshold = 0.01f;

		// Token: 0x04000532 RID: 1330
		private const float LongitudinalInputAccelerationThreshold = 0.01f;

		// Token: 0x04000533 RID: 1331
		private const float RaisedSailInputThresholdMultiplier = 0.2f;

		// Token: 0x04000534 RID: 1332
		private const float FullSailInputThresholdMultiplier = 0.6f;

		// Token: 0x04000535 RID: 1333
		private AIShipController.TargetMode _targetMode;

		// Token: 0x04000536 RID: 1334
		private NavalState _targetState;

		// Token: 0x04000537 RID: 1335
		private MissionShip _targetShip;

		// Token: 0x04000538 RID: 1336
		private NavalVec _targetOffset;

		// Token: 0x04000539 RID: 1337
		private bool _stopOnArrival;

		// Token: 0x0400053A RID: 1338
		private bool _ignoreTargetShipCollision;

		// Token: 0x0400053B RID: 1339
		private uint _rowerLateralDebounceCounter;

		// Token: 0x0400053C RID: 1340
		private uint _rowerLongitudinalDebounceCounter;

		// Token: 0x0400053D RID: 1341
		private uint _rudderLateralDebounceCounter;

		// Token: 0x0400053E RID: 1342
		private uint _sailDebounceCounter;

		// Token: 0x0400053F RID: 1343
		private ShipInputRecord _inputRecord;

		// Token: 0x04000540 RID: 1344
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000541 RID: 1345
		private NavigationPath _navigationPath;

		// Token: 0x04000542 RID: 1346
		private int _lastNavPathPointIndex = -1;

		// Token: 0x04000543 RID: 1347
		private UIntPtr _lastNavPathStartFace;

		// Token: 0x04000544 RID: 1348
		private UIntPtr _lastNavPathTargetFace;

		// Token: 0x04000545 RID: 1349
		private Vec2 _lastNavPathTargetPosition;

		// Token: 0x04000546 RID: 1350
		private float _navPathTargetDriftAccumulator;

		// Token: 0x04000547 RID: 1351
		private float _lastNavPathHardRecomputeTime;

		// Token: 0x0400054A RID: 1354
		private bool _collisionChecksActive = true;

		// Token: 0x0400054B RID: 1355
		private bool _avoidShipCollisions = true;

		// Token: 0x0400054C RID: 1356
		private bool _avoidObstacleCollisions = true;

		// Token: 0x0400054D RID: 1357
		private MBList<MissionShip> _shipCollisionIgnoreList = new MBList<MissionShip>();

		// Token: 0x020001DD RID: 477
		public enum TargetMode
		{
			// Token: 0x04000D56 RID: 3414
			None,
			// Token: 0x04000D57 RID: 3415
			Position,
			// Token: 0x04000D58 RID: 3416
			State,
			// Token: 0x04000D59 RID: 3417
			Ship,
			// Token: 0x04000D5A RID: 3418
			ShipOffset
		}
	}
}
