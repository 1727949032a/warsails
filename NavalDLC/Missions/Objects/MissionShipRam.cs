using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000098 RID: 152
	public class MissionShipRam : MissionObject
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0004CB4A File Offset: 0x0004AD4A
		public float RamLength
		{
			get
			{
				return this._ramLength;
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0004CB54 File Offset: 0x0004AD54
		private CapsuleData GetRamCapsuleData(float fixedDt, bool getDataForNextFrame)
		{
			MatrixFrame matrixFrame = base.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow();
			Vec3 f = matrixFrame.rotation.f;
			Vec3 vec = matrixFrame.TransformToParent(ref this._ramAttachmentPointOffset);
			Vec3 vec2 = vec + f * this._ramLength;
			float num = this._ramRadius * Math.Max(matrixFrame.rotation.u.Length, matrixFrame.rotation.s.Length);
			if (getDataForNextFrame)
			{
				vec += GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ownerShip.GameEntity, vec) * fixedDt;
				vec2 += GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ownerShip.GameEntity, vec2) * fixedDt;
			}
			return new CapsuleData(num, vec, vec2);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0004CC14 File Offset: 0x0004AE14
		protected override void OnTick(float dt)
		{
			if (this._ramDamageData.IsValid)
			{
				float calculatedDamage = this._ramDamageData.CalculatedDamage;
				if (calculatedDamage > 0f)
				{
					this._ramDamageData.TargetShip.DealRammingDamage(this._ownerShip, this._ramDamageData.SelectedIntersectionPoint, calculatedDamage);
					this._ownerShip.UpdateDamageCooldown(this._ramDamageData.TargetShip);
					Vec3 averageIntersectionPoint = this._ramDamageData.AverageIntersectionPoint;
					foreach (DestructableComponent destructableComponent in this._ramDamageData.TargetShip.AllDestructableComponents)
					{
						if (!destructableComponent.IsDestroyed && destructableComponent.GameEntity.GlobalPosition.DistanceSquared(averageIntersectionPoint) < 25f)
						{
							destructableComponent.DestroyOnAnyHit = true;
							destructableComponent.TriggerOnHit(null, 1, averageIntersectionPoint, this._ramDamageData.RamDirection, ref MissionWeapon.Invalid, -1, this);
						}
					}
					Agent agent = this._ownerShip.Formation.Captain;
					if (agent == null || !agent.IsMainAgent)
					{
						Agent agent2 = null;
						if (this._ownerShip.ShipControllerMachine.PilotAgent != null && (agent2 == null || this._ownerShip.ShipControllerMachine.PilotAgent.IsMainAgent))
						{
							agent2 = this._ownerShip.ShipControllerMachine.PilotAgent;
						}
						if (agent == null || (agent2 != null && agent2.IsMainAgent))
						{
							agent = agent2;
						}
					}
					for (int i = Mission.Current.Agents.Count - 1; i >= 0; i--)
					{
						Agent agent3 = Mission.Current.Agents[i];
						Vec3 position = agent3.Position;
						if (agent3.IsActive() && position.AsVec2.DistanceSquared(averageIntersectionPoint.AsVec2) < 4f)
						{
							Blow blow;
							blow..ctor((agent != null) ? agent.Index : agent3.Index);
							blow.DamageType = 2;
							blow.BaseMagnitude = 200f;
							blow.InflictedDamage = 200;
							blow.GlobalPosition = position;
							blow.DamagedPercentage = 1f;
							agent3.Die(blow, -1);
						}
					}
				}
				this.TriggerRamCollisionParticleAndSoundEffect(this._ramDamageData.TargetShip.Index, this._ramDamageData.TargetShip.GameEntity, this._ramDamageData.CapsuleData, calculatedDamage);
				this._ramDamageData = default(MissionShipRam.RamCollisionData);
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0004CE94 File Offset: 0x0004B094
		protected override void OnInit()
		{
			base.OnInit();
			this._ownerShip = base.GameEntity.Root.GetFirstScriptOfTypeInFamily<MissionShip>();
			CapsuleData ramCapsuleData = this.GetRamCapsuleData(0f, false);
			this._scaledRamRadius = ramCapsuleData.Radius;
			Vec3 vec = ramCapsuleData.P2 - ramCapsuleData.P1;
			this._scaledRamLength = vec.Length + this._scaledRamRadius;
			MatrixFrame globalFrame = this._ownerShip.GameEntity.GetGlobalFrame();
			WeakGameEntity gameEntity = this._ownerShip.GameEntity;
			vec = ramCapsuleData.P1;
			Vec3 vec2 = globalFrame.TransformToLocal(ref vec);
			Vec3 p = ramCapsuleData.P2;
			GameEntityPhysicsExtensions.PushCapsuleShapeToEntityBody(gameEntity, vec2, globalFrame.TransformToLocal(ref p), ramCapsuleData.Radius, "wood_ship");
			this._ownScene = base.GameEntity.Scene;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0004CF6C File Offset: 0x0004B16C
		protected override void OnFixedTick(float fixedDt)
		{
			this.RamCollisionHandleFixedTick(fixedDt);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0004CF75 File Offset: 0x0004B175
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this.RamCollisionCheckTick(fixedDt);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0004CF7E File Offset: 0x0004B17E
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 50;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0004CF84 File Offset: 0x0004B184
		private void TriggerRamCollisionParticleAndSoundEffect(int targetShipIndex, WeakGameEntity targetEntity, CapsuleData shipRamCapsule, float damage)
		{
			List<WeakGameEntity> list = targetEntity.CollectChildrenEntitiesWithTag("body_mesh");
			if (list.Count != 0)
			{
				WeakGameEntity weakGameEntity = list[0];
				Vec3 vec = shipRamCapsule.P2 - shipRamCapsule.P1;
				vec.Normalize();
				Vec3 p = shipRamCapsule.P1;
				float num = this._scaledRamLength * 3f;
				Vec3 vec2 = p;
				float num2 = num;
				Vec3 zero = Vec3.Zero;
				if (weakGameEntity.RayHitEntityWithNormal(p, vec, num, ref zero, ref num2))
				{
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = p + vec * num2;
					identity.rotation.u = zero;
					identity.rotation.f = Vec3.Up;
					identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
					identity.rotation.s.Normalize();
					identity.rotation.f = Vec3.CrossProduct(identity.rotation.u, identity.rotation.s);
					GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, "decal_ship_damaged_b_heap", identity, true, "");
					targetEntity.AddChild(gameEntity.WeakEntity, true);
					vec2 = identity.origin;
					Color color = Colors.White;
					ColorAssigner firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<ColorAssigner>();
					if (firstScriptOfType != null)
					{
						color = firstScriptOfType.RamDebrisColor;
					}
					using (IEnumerator<GameEntity> enumerator = gameEntity.GetChildren().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameEntity gameEntity2 = enumerator.Current;
							if (gameEntity2.HasTag("plank"))
							{
								MatrixFrame globalFrame = gameEntity2.GetGlobalFrame();
								Vec3 vec3 = globalFrame.origin + zero * 2f;
								float num3 = 0f;
								Vec3 vec4 = globalFrame.origin;
								bool flag = weakGameEntity.RayHitEntity(vec3, -zero, 2.5f, ref num3);
								if (flag)
								{
									vec4 = vec3 - zero * num3;
									Vec3 boundingBoxMax = gameEntity2.GetBoundingBoxMax();
									Vec3 boundingBoxMin = gameEntity2.GetBoundingBoxMin();
									vec4 + boundingBoxMax.z * globalFrame.rotation.u + boundingBoxMax.x * globalFrame.rotation.s;
									Vec3 vec5 = vec4 + zero;
									flag = weakGameEntity.RayHitEntity(vec5, -zero, 1.5f, ref num3);
									if (flag)
									{
										vec4 + boundingBoxMin.z * globalFrame.rotation.u + boundingBoxMax.x * globalFrame.rotation.s;
										Vec3 vec6 = vec4 + zero;
										flag = weakGameEntity.RayHitEntity(vec6, -zero, 1.5f, ref num3);
									}
									if (flag)
									{
										vec4 + boundingBoxMin.z * globalFrame.rotation.u + boundingBoxMin.x * globalFrame.rotation.s;
										Vec3 vec7 = vec4 + zero;
										flag = weakGameEntity.RayHitEntity(vec7, -zero, 1.5f, ref num3);
									}
									if (flag)
									{
										vec4 + boundingBoxMax.z * globalFrame.rotation.u + boundingBoxMin.x * globalFrame.rotation.s;
										Vec3 vec8 = vec4 + zero;
										flag = weakGameEntity.RayHitEntity(vec8, -zero, 1.5f, ref num3);
									}
								}
								if (flag)
								{
									globalFrame.origin = vec4;
									gameEntity2.SetGlobalFrame(ref globalFrame, true);
									gameEntity2.SetFactorColor(color.ToUnsignedInteger());
								}
								else
								{
									gameEntity2.SetVisibilityExcludeParents(false);
								}
							}
							else if (gameEntity2.HasTag("decal"))
							{
								gameEntity2.SetFactorColor(color.ToUnsignedInteger());
							}
						}
						goto IL_428;
					}
				}
				MBDebug.Print("Could not hit body\n", 0, 12, 17592186044416UL);
				IL_428:
				SoundEventParameter soundEventParameter;
				soundEventParameter..ctor("Force", MathF.Min(damage * 0.01f, 1f));
				MBSoundEvent.PlaySound(MissionShipRam.RamCollisionSoundEffectSoundId, ref soundEventParameter, vec2);
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0004D404 File Offset: 0x0004B604
		private void RamCollisionHandleFixedTick(float fixedDt)
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 vec = bodyWorldTransform.rotation.f.NormalizedCopy();
			MissionShip targetShip = this._ramCollisionData.TargetShip;
			CapsuleData capsuleData = this._ramCollisionData.CapsuleData;
			bool flag = this._ramCollisionData.RamWillBeHandled;
			if (this._ramCollisionData.HasPoint)
			{
				Vec3 averageIntersectionPoint = this._ramCollisionData.AverageIntersectionPoint;
				WeakGameEntity gameEntity = targetShip.GameEntity;
				MatrixFrame bodyWorldTransform2 = gameEntity.GetBodyWorldTransform();
				Vec3 vec2 = bodyWorldTransform2.rotation.f.NormalizedCopy();
				if (this._ramStuckTargetShip == null && this._lastRamHitQuality > 0 && MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - this._lastRamHitQuality].Item5 && this._ramCollisionData.PenetrationLength >= this._scaledRamLength * 0.33f && targetShip.HitPoints > 0f)
				{
					this._ramStuckTargetShip = targetShip;
				}
				if (this._ramStuckTargetShip != null)
				{
					if (this._ramStuckTargetShip.HitPoints <= 0f)
					{
						this._ramStuckTargetShip = null;
					}
					flag = true;
				}
				Vec3 pointVelocityOnOwner = this._ramCollisionData.PointVelocityOnOwner;
				Vec3 pointVelocityOnTarget = this._ramCollisionData.PointVelocityOnTarget;
				Vec3 vec3 = pointVelocityOnOwner - pointVelocityOnTarget;
				float num = vec3.Normalize();
				bool flag2 = true;
				float num2 = num * 0.03f;
				if (this._ramStuckTargetShip == null)
				{
					flag = true;
					if (flag)
					{
						float num3 = 1f / this._ownerShip.GameEntity.Mass + 1f / targetShip.GameEntity.Mass;
						Vec3 vec4 = -vec3 * num2 / num3;
						Vec3 vec5 = vec3 * num2 / num3;
						float num4 = Vec3.DotProduct(vec5, -vec);
						if (num4 > 0f)
						{
							Vec3 vec6 = -vec * num4;
							vec5 -= vec6;
						}
						GameEntityPhysicsExtensions.ApplyGlobalForceAtLocalPosToDynamicBody(gameEntity, bodyWorldTransform2.TransformToLocal(ref averageIntersectionPoint), vec5, 1);
						GameEntityPhysicsExtensions.ApplyGlobalForceAtLocalPosToDynamicBody(this._ownerShip.GameEntity, bodyWorldTransform.TransformToLocal(ref averageIntersectionPoint), vec4, 1);
						Vec3 vec7 = Vec3.DotProduct(pointVelocityOnOwner - pointVelocityOnTarget, vec) * vec;
						float length = vec7.Length;
						if (length >= 2f)
						{
							BoundingBox localPhysicsBoundingBox = GameEntityPhysicsExtensions.GetLocalPhysicsBoundingBox(gameEntity, false);
							Vec3 vec8 = localPhysicsBoundingBox.center;
							vec8 = bodyWorldTransform2.TransformToParent(ref vec8);
							vec8.z = this._ramCollisionData.SelectedIntersectionPoint.z;
							vec7 = Vec3.DotProduct(this._ramCollisionData.SelectedIntersectionPoint - vec8, vec2) * vec2;
							float length2 = vec7.Length;
							float num5 = localPhysicsBoundingBox.max.y - localPhysicsBoundingBox.min.y;
							int num6 = 1;
							float item = MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - 1].Item4;
							for (int i = 0; i < MissionShipRam._ramQualityThresholds.Length; i++)
							{
								ValueTuple<float, float, float, float, bool> valueTuple = MissionShipRam._ramQualityThresholds[i];
								float num7 = MathF.Acos(MathF.Abs(Vec3.DotProduct(vec, vec2))) * 57.295776f;
								if (length >= valueTuple.Item1 && num7 >= valueTuple.Item2 && length2 * 2f <= num5 * valueTuple.Item3)
								{
									if (valueTuple.Item5)
									{
										flag2 = true;
									}
									item = valueTuple.Item4;
									num6 = MissionShipRam._ramQualityThresholds.Length - i;
									break;
								}
							}
							float num8 = 12f * (float)Math.Sqrt((double)(this._ownerShip.Physics.Mass / 500f)) * this._ramTierDamageMultiplier * item * length;
							bool flag3 = !this._ramCollisionBeingHandled && flag;
							if (flag3 && this._ownerShip.CanDealDamage(targetShip))
							{
								this._lastRamHitQuality = num6;
								if (!this._ramDamageData.IsValid)
								{
									this._ramDamageData = new MissionShipRam.RamCollisionData
									{
										TargetShip = this._ramCollisionData.TargetShip,
										CapsuleData = this._ramCollisionData.CapsuleData,
										RamWillBeHandled = this._ramCollisionData.RamWillBeHandled,
										SelectedIntersectionPoint = this._ramCollisionData.SelectedIntersectionPoint,
										AverageIntersectionPoint = this._ramCollisionData.AverageIntersectionPoint,
										RamDirection = this._ramCollisionData.RamDirection,
										PenetrationLength = this._ramCollisionData.PenetrationLength,
										HasPoint = this._ramCollisionData.HasPoint,
										CalculatedDamage = num8
									};
								}
							}
							this._ownerShip.ShipsLogic.OnShipRamming(this._ownerShip, targetShip, num8 / targetShip.HitPoints, flag3, capsuleData, num6);
						}
					}
				}
				if (flag && this._ramStuckTargetShip != null)
				{
					if (1f - Math.Abs(Vec3.DotProduct(vec, vec2)) < 0.3f)
					{
						this._ramStuckTargetShip = null;
					}
					else if (flag2)
					{
						Vec3 vec9 = pointVelocityOnOwner - pointVelocityOnTarget;
						float num9 = 1f / this._ownerShip.GameEntity.Mass + 1f / targetShip.GameEntity.Mass;
						Vec3 vec10 = -0.1f * vec9 / num9;
						Vec3 vec11 = 0.1f * vec9 / num9;
						float num10 = Vec3.DotProduct(vec11, -vec);
						if (num10 > 0f)
						{
							Vec3 vec12 = -vec.NormalizedCopy() * num10;
							vec11 -= vec12;
						}
						GameEntityPhysicsExtensions.ApplyGlobalForceAtLocalPosToDynamicBody(this._ownerShip.GameEntity, bodyWorldTransform.TransformToLocal(ref averageIntersectionPoint), vec10, 1);
						GameEntityPhysicsExtensions.ApplyGlobalForceAtLocalPosToDynamicBody(targetShip.GameEntity, bodyWorldTransform2.TransformToLocal(ref averageIntersectionPoint), vec11, 1);
					}
				}
			}
			else if (this._ramStuckTargetShip != null)
			{
				this._ramStuckTargetShip = null;
			}
			if (this._ramCollisionBeingHandled != flag)
			{
				if (flag)
				{
					GameEntityPhysicsExtensions.PopCapsuleShapeFromEntityBody(this._ownerShip.GameEntity);
				}
				else
				{
					this._lastRamHitQuality = 0;
					WeakGameEntity gameEntity2 = this._ownerShip.GameEntity;
					Vec3 vec7 = capsuleData.P1;
					Vec3 vec13 = bodyWorldTransform.TransformToLocal(ref vec7);
					Vec3 p = capsuleData.P2;
					GameEntityPhysicsExtensions.PushCapsuleShapeToEntityBody(gameEntity2, vec13, bodyWorldTransform.TransformToLocal(ref p), capsuleData.Radius, "wood_ship");
					ShipCollisionOutcomeLogic missionBehavior = Mission.Current.GetMissionBehavior<ShipCollisionOutcomeLogic>();
					if (missionBehavior != null)
					{
						missionBehavior.ActivateCooldownForShip(this._ownerShip, 0.2f);
					}
				}
				this._ramCollisionBeingHandled = flag;
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0004DA6C File Offset: 0x0004BC6C
		private void RamCollisionCheckTick(float fixedDt)
		{
			bool flag = false;
			int num = -1;
			WeakGameEntity root = base.GameEntity.Root;
			Vec3 vec = this._ownerShip.GameEntity.GetBodyWorldTransform().rotation.f.NormalizedCopy();
			CapsuleData ramCapsuleData = this.GetRamCapsuleData(fixedDt, !this._ramCollisionBeingHandled);
			Vec3 vec2 = ramCapsuleData.P2 - ramCapsuleData.P1;
			Vec3 invalid = Vec3.Invalid;
			WeakGameEntity invalid2 = WeakGameEntity.Invalid;
			float num2 = -1f;
			BodyFlags bodyFlag = this._ownerShip.GameEntity.BodyFlag;
			Scene ownScene = this._ownScene;
			Vec3 vec3 = ramCapsuleData.P1;
			Vec3 vec4 = ramCapsuleData.P1 + vec2 * 2f;
			if (ownScene.RayCastForRamming(ref vec3, ref vec4, this._ownerShip.GameEntity, this._scaledRamRadius, ref num2, ref invalid, ref invalid2, -2147469567, bodyFlag))
			{
				float num3 = -1f;
				MissionShip missionShip = invalid2.GetFirstScriptWithNameHash(MissionShip.MissionShipScriptNameHash) as MissionShip;
				if (missionShip != null)
				{
					float num4 = 0f;
					int num5 = 0;
					int num6 = this._ownScene.GenerateContactsWithCapsule(ref ramCapsuleData, 896, true, this._intersectionsCache, this._entitiesCache, this._entityPointersCache);
					for (int i = 0; i < num6; i++)
					{
						WeakGameEntity weakGameEntity = this._entitiesCache[i];
						if (!(weakGameEntity == null))
						{
							WeakGameEntity root2 = weakGameEntity.Root;
							if (!(root == root2))
							{
								MissionShip firstScriptOfType = root2.GetFirstScriptOfType<MissionShip>();
								if (firstScriptOfType != null && firstScriptOfType != this._ownerShip && firstScriptOfType == missionShip)
								{
									if (this._ramCollisionBeingHandled && Extensions.HasAnyFlag<BodyFlags>(weakGameEntity.BodyFlag, 32))
									{
										flag = true;
									}
									else
									{
										this._selectedIntersectionsCache[num5] = this._intersectionsCache[i];
										num5++;
										num4 += Vec3.DotProduct(this._intersectionsCache[i].IntersectionPoint - ramCapsuleData.P1, vec);
									}
								}
							}
						}
					}
					if (num5 > 0)
					{
						num3 = num4 / (float)num5;
					}
					float num7 = float.MaxValue;
					for (int j = 0; j < num5; j++)
					{
						if (missionShip != null && missionShip != this._ownerShip)
						{
							float num8 = Math.Abs(this._selectedIntersectionsCache[j].IntersectionPoint.DistanceSquared(ramCapsuleData.P1) - num3 * num3);
							if (num8 < num7)
							{
								num7 = num8;
								num = j;
							}
						}
					}
				}
				Vec3 vec5 = Vec3.Invalid;
				Vec3 selectedIntersectionPoint = Vec3.Invalid;
				Vec3 vec6 = Vec3.Invalid;
				Vec3 vec7 = Vec3.Invalid;
				if (num >= 0)
				{
					vec5 = ramCapsuleData.P1 + vec * num3;
					vec6 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ownerShip.GameEntity, vec5);
					vec7 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(missionShip.GameEntity, vec5);
					(vec6 - vec7).Normalize();
					selectedIntersectionPoint = this._selectedIntersectionsCache[num].IntersectionPoint;
				}
				if (missionShip != null && !flag && !this._ramCollisionBeingHandled)
				{
					Vec2 asVec = vec.AsVec2;
					vec3 = this._ownerShip.Physics.LinearVelocity;
					float speedInRamDirection = asVec.DotProduct(vec3.AsVec2);
					this._ownerShip.ShipsLogic.OnShipAboutToBeRammed(this._ownerShip, missionShip, num2, speedInRamDirection);
				}
				this._ramCollisionData = new MissionShipRam.RamCollisionData
				{
					TargetShip = missionShip,
					CapsuleData = ramCapsuleData,
					RamWillBeHandled = flag,
					SelectedIntersectionPoint = selectedIntersectionPoint,
					AverageIntersectionPoint = vec5,
					RamDirection = vec,
					PenetrationLength = MathF.Max(0f, this._scaledRamLength - num2),
					HasPoint = (num >= 0),
					PointVelocityOnOwner = vec6,
					PointVelocityOnTarget = vec7
				};
				return;
			}
			this._ramCollisionData = new MissionShipRam.RamCollisionData
			{
				CapsuleData = ramCapsuleData
			};
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0004DE54 File Offset: 0x0004C054
		protected override bool CanPhysicsCollideBetweenTwoEntities(WeakGameEntity myEntity, WeakGameEntity otherEntity)
		{
			return myEntity != base.GameEntity || !otherEntity.IsValid || !otherEntity.Root.HasScriptOfType<MissionShip>();
		}

		// Token: 0x04000650 RID: 1616
		private const float SpeedFactorOnMagnitude = 0.03f;

		// Token: 0x04000651 RID: 1617
		private const string ShipDebrisAndParticlePrefabName = "decal_ship_damaged_b_heap";

		// Token: 0x04000652 RID: 1618
		private const string ShipBodyPhysicsEntityTag = "body_mesh";

		// Token: 0x04000653 RID: 1619
		private const float RamHitDirectionThresholdPercentage = 0.3f;

		// Token: 0x04000654 RID: 1620
		private const float ForwardSpeedThresholdToDamage = 2f;

		// Token: 0x04000655 RID: 1621
		private const float RamStickThresholdPercentage = 0.33f;

		// Token: 0x04000656 RID: 1622
		private const string PhysicsMaterialName = "wood_ship";

		// Token: 0x04000657 RID: 1623
		private static readonly int RamCollisionSoundEffectSoundId = SoundManager.GetEventGlobalIndex("event:/physics/vessel/ship_ramming");

		// Token: 0x04000658 RID: 1624
		private const BodyFlags RamRaycastExcludeFlags = -2147469567;

		// Token: 0x04000659 RID: 1625
		private static ValueTuple<float, float, float, float, bool>[] _ramQualityThresholds = new ValueTuple<float, float, float, float, bool>[]
		{
			new ValueTuple<float, float, float, float, bool>(10f, 70f, 15f, 5f, true),
			new ValueTuple<float, float, float, float, bool>(8f, 60f, 25f, 4f, true),
			new ValueTuple<float, float, float, float, bool>(6f, 45f, 35f, 2.5f, false),
			new ValueTuple<float, float, float, float, bool>(5f, 30f, 40f, 1.5f, false),
			new ValueTuple<float, float, float, float, bool>(3f, 0f, 50f, 0.5f, false)
		};

		// Token: 0x0400065A RID: 1626
		private Intersection[] _intersectionsCache = new Intersection[128];

		// Token: 0x0400065B RID: 1627
		private WeakGameEntity[] _entitiesCache = new WeakGameEntity[128];

		// Token: 0x0400065C RID: 1628
		private UIntPtr[] _entityPointersCache = new UIntPtr[128];

		// Token: 0x0400065D RID: 1629
		private Intersection[] _selectedIntersectionsCache = new Intersection[128];

		// Token: 0x0400065E RID: 1630
		private MissionShip _ownerShip;

		// Token: 0x0400065F RID: 1631
		private MissionShip _ramStuckTargetShip;

		// Token: 0x04000660 RID: 1632
		private bool _ramCollisionBeingHandled;

		// Token: 0x04000661 RID: 1633
		private MissionShipRam.RamCollisionData _ramDamageData;

		// Token: 0x04000662 RID: 1634
		private MissionShipRam.RamCollisionData _ramCollisionData;

		// Token: 0x04000663 RID: 1635
		private Scene _ownScene;

		// Token: 0x04000664 RID: 1636
		private int _lastRamHitQuality;

		// Token: 0x04000665 RID: 1637
		[EditableScriptComponentVariable(true, "")]
		private float _ramLength = 5f;

		// Token: 0x04000666 RID: 1638
		[EditableScriptComponentVariable(true, "")]
		private float _ramRadius = 0.5f;

		// Token: 0x04000667 RID: 1639
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _ramAttachmentPointOffset = Vec3.Zero;

		// Token: 0x04000668 RID: 1640
		[EditableScriptComponentVariable(true, "")]
		private float _ramTierDamageMultiplier = 1f;

		// Token: 0x04000669 RID: 1641
		private float _scaledRamRadius = -1f;

		// Token: 0x0400066A RID: 1642
		private float _scaledRamLength = -1f;

		// Token: 0x020001EC RID: 492
		private struct RamCollisionData
		{
			// Token: 0x170003B7 RID: 951
			// (get) Token: 0x060018AD RID: 6317 RVA: 0x000A17E5 File Offset: 0x0009F9E5
			public bool IsValid
			{
				get
				{
					return this.TargetShip != null;
				}
			}

			// Token: 0x04000D97 RID: 3479
			public MissionShip TargetShip;

			// Token: 0x04000D98 RID: 3480
			public CapsuleData CapsuleData;

			// Token: 0x04000D99 RID: 3481
			public bool RamWillBeHandled;

			// Token: 0x04000D9A RID: 3482
			public Vec3 SelectedIntersectionPoint;

			// Token: 0x04000D9B RID: 3483
			public Vec3 AverageIntersectionPoint;

			// Token: 0x04000D9C RID: 3484
			public Vec3 RamDirection;

			// Token: 0x04000D9D RID: 3485
			public float PenetrationLength;

			// Token: 0x04000D9E RID: 3486
			public bool HasPoint;

			// Token: 0x04000D9F RID: 3487
			public float CalculatedDamage;

			// Token: 0x04000DA0 RID: 3488
			public Vec3 PointVelocityOnOwner;

			// Token: 0x04000DA1 RID: 3489
			public Vec3 PointVelocityOnTarget;
		}
	}
}
