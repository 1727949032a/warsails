using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A1 RID: 161
	public class ShipFloatsamManager : ScriptComponentBehavior
	{
		// Token: 0x06000C01 RID: 3073 RVA: 0x0005A5DC File Offset: 0x000587DC
		internal ShipFloatsamManager()
		{
			Color white = Colors.White;
			this._shipColor = white.ToUnsignedInteger();
			white = Colors.White;
			this._shipDecalColor = white.ToUnsignedInteger();
			this._collisionDecals = new List<GameEntity>();
			this._shieldName = "";
			base..ctor();
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0005A678 File Offset: 0x00058878
		protected override void OnInit()
		{
			this._identityFrameParticleParent = GameEntity.CreateEmpty(base.GameEntity.Scene, false, false, false);
			this._identityFrameParticleParent.EntityFlags |= 131072;
			this._scrapeParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_ship_scrape_emit_on_move");
			this._collisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_ship_collision");
			this._midCollisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_hit_mid");
			this._bigCollisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_hit_large");
			WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.GetFirstChildEntityWithTagRecursive("body_mesh");
			if (firstChildEntityWithTagRecursive != null)
			{
				this._shipBodyBB = firstChildEntityWithTagRecursive.GetLocalBoundingBox();
				this._bodyEntity = GameEntity.CreateFromWeakEntity(firstChildEntityWithTagRecursive);
			}
			ColorAssigner firstScriptOfType = base.GameEntity.GetFirstScriptOfType<ColorAssigner>();
			if (firstScriptOfType != null)
			{
				this._shipColor = firstScriptOfType.ShipColor.ToUnsignedInteger();
				this._shipDecalColor = firstScriptOfType.RamDebrisColor.ToUnsignedInteger();
			}
			this._floatsamMissionLogic = Mission.Current.GetMissionBehavior<NavalFloatsamLogic>();
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				ShipShieldComponent firstScriptOfType2 = weakGameEntity.GetFirstScriptOfType<ShipShieldComponent>();
				if (firstScriptOfType2 != null)
				{
					firstScriptOfType2.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnShieldDestroyed);
					this._shieldName = weakGameEntity.Name;
				}
			}
			this._ownMissionShipCached = base.GameEntity.GetFirstScriptOfType<MissionShip>();
			if (this._ownMissionShipCached != null)
			{
				NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				if (missionBehavior != null)
				{
					missionBehavior.ShipHitEvent += this.OnShipHit;
				}
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0005A838 File Offset: 0x00058A38
		protected override void OnTick(float dt)
		{
			this.CheckSinking();
			this.ProcessImpulseEffects();
			this.ProcessShieldBreakRecords();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0005A84C File Offset: 0x00058A4C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0005A850 File Offset: 0x00058A50
		protected override void OnPhysicsCollision(ref PhysicsContact contact, WeakGameEntity entity0, WeakGameEntity entity1, bool isFirstShape)
		{
			if (!entity1.HasScriptComponent(MissionShip.MissionShipScriptNameHash))
			{
				return;
			}
			MatrixFrame bodyWorldTransform = entity0.GetBodyWorldTransform();
			bool flag = true;
			Vec3 vec = Vec3.Zero;
			Vec3 vec2 = Vec3.Zero;
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < contact.NumberOfContactPairs; i++)
			{
				PhysicsContactPair physicsContactPair = contact[i];
				for (int j = 0; j < physicsContactPair.NumberOfContacts; j++)
				{
					PhysicsContactInfo physicsContactInfo = physicsContactPair[j];
					vec += physicsContactInfo.Position;
					num += physicsContactInfo.Impulse.Length;
					vec2 += physicsContactInfo.Normal;
					Color white = Colors.White;
					if (physicsContactPair.ContactEventType == null)
					{
						flag = false;
					}
					else if (physicsContactPair.ContactEventType == 1)
					{
						flag = false;
					}
					num2 += 1f;
				}
			}
			if (num2 > 0f)
			{
				vec /= num2;
				vec2 /= num2;
				vec2.Normalize();
				if (isFirstShape)
				{
					vec2 *= -1f;
				}
			}
			ShipFloatsamManager.ScrapeRecord scrapeRecord;
			if (this._scrapeRecords.TryGetValue(entity1, out scrapeRecord))
			{
				if (flag || num2 == 0f)
				{
					base.GameEntity.RemoveComponent(scrapeRecord.Particle);
					this._scrapeRecords.Remove(entity1);
					return;
				}
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.u = Vec3.Up;
				identity.rotation.s = vec2;
				identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
				identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
				identity.origin = vec;
				scrapeRecord.AccumulatedDistance += scrapeRecord.PreviousPosition.Distance(vec);
				scrapeRecord.PreviousPosition = vec;
				scrapeRecord.Particle.SetLocalFrame(ref identity);
				if (scrapeRecord.AccumulatedDistance > 2.5f)
				{
					scrapeRecord.AccumulatedDistance = 0f;
					if (this._numberOfPendingImpulseRecords < 10)
					{
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = vec;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec2;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = 150000f;
						Vec3 speed = Vec3.Zero;
						if (GameEntityPhysicsExtensions.HasDynamicRigidBody(entity0))
						{
							speed = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity, vec);
						}
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = speed;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Scrape;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 0.25f;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = bodyWorldTransform.TransformToLocal(ref vec);
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = bodyWorldTransform.rotation.TransformToLocal(ref vec2);
						this._numberOfPendingImpulseRecords++;
						return;
					}
				}
			}
			else if (num2 > 0f)
			{
				ShipFloatsamManager.ScrapeRecord scrapeRecord2 = new ShipFloatsamManager.ScrapeRecord();
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.rotation.u = Vec3.Up;
				identity2.rotation.s = vec2;
				identity2.rotation.f = -identity2.rotation.s.CrossProductWithUp();
				identity2.rotation.s = Vec3.CrossProduct(identity2.rotation.f, identity2.rotation.u);
				identity2.origin = vec;
				scrapeRecord2.Particle = ParticleSystem.CreateParticleSystemAttachedToEntity(this._scrapeParticleIndex, this._identityFrameParticleParent, ref identity2);
				scrapeRecord2.PreviousPosition = vec;
				this._scrapeRecords.Add(entity1, scrapeRecord2);
				if (num > 15000f)
				{
					base.GameEntity.Scene.CreateBurstParticle(this._collisionHitParticleIndex, identity2);
				}
				Vec3 vec3 = Vec3.Zero;
				if (GameEntityPhysicsExtensions.HasDynamicRigidBody(entity0))
				{
					vec3 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity, vec);
				}
				Vec3 vec4 = Vec3.Zero;
				if (GameEntityPhysicsExtensions.HasDynamicRigidBody(entity1))
				{
					vec4 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity, vec);
				}
				if (this._numberOfPendingImpulseRecords < 10)
				{
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = vec;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec2;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = num;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = vec3 - vec4;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Collision;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 1f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = bodyWorldTransform.TransformToLocal(ref vec);
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = bodyWorldTransform.rotation.TransformToLocal(ref vec2);
					this._numberOfPendingImpulseRecords++;
				}
			}
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0005ADB8 File Offset: 0x00058FB8
		private void ProcessImpulseEffects()
		{
			while (this._numberOfPendingImpulseRecords > 0)
			{
				int num = this._numberOfPendingImpulseRecords - 1;
				this.ProcessImpactEffect(this._impulseRecordsToProcess[num]);
				this._numberOfPendingImpulseRecords--;
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0005ADFC File Offset: 0x00058FFC
		private void ProcessShieldBreakRecords()
		{
			while (this._numberOfPendingShieldBreakRecords > 0)
			{
				int num = this._numberOfPendingShieldBreakRecords - 1;
				this.SpawnBrokenShield(this._shieldBreakRecords[num]);
				this._numberOfPendingShieldBreakRecords--;
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0005AE3D File Offset: 0x0005903D
		private void SpawnBrokenShield(ShipFloatsamManager.ShieldBreakRecord record)
		{
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0005AE40 File Offset: 0x00059040
		private void ProcessImpactEffect(ShipFloatsamManager.ImpulseRecord record)
		{
			if (this._collisionDecals.Count < 30)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				Vec3 origin = record.ShipLocalPosition;
				Vec3 u = record.ShipLocalNormal;
				if (this._bodyEntity != null)
				{
					float num = 2.5f;
					Vec3 vec = globalFrame.rotation.TransformToParent(ref record.ShipLocalNormal);
					Vec3 vec2 = -vec.NormalizedCopy();
					Vec3 vec3 = globalFrame.TransformToParent(ref record.ShipLocalPosition) - vec2 * num;
					Vec3 zero = Vec3.Zero;
					float num2 = 0f;
					if (this._bodyEntity.RayHitEntityWithNormal(vec3, vec2, num, ref zero, ref num2))
					{
						vec = vec3 + vec2 * num2;
						origin = globalFrame.TransformToLocalNonOrthogonal(ref vec);
						vec = globalFrame.rotation.TransformToLocal(ref zero);
						u = vec.NormalizedCopy();
					}
				}
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = origin;
				identity.rotation.u = u;
				identity.rotation.f = Vec3.Up;
				identity.rotation.s = Vec3.CrossProduct(identity.rotation.u, identity.rotation.s);
				identity.rotation.f.Normalize();
				identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
				if (record.DecalType == ShipFloatsamManager.DecalType.Scrape)
				{
					float num3 = this._randomGenerator.NextFloatRanged(1.75f, 2.75f);
					float num4 = this._randomGenerator.NextFloatRanged(1.25f, 1.75f);
					Vec3 vec = new Vec3(num3, num4, 0.2f, -1f);
					identity.rotation.ApplyScaleLocal(ref vec);
				}
				else if (record.DecalType == ShipFloatsamManager.DecalType.Collision)
				{
					float num5 = this._randomGenerator.NextFloatRanged(1.55f, 2.55f);
					Vec3 vec = new Vec3(num5, 1f, 0.2f, -1f);
					identity.rotation.ApplyScaleLocal(ref vec);
				}
				string text = "";
				if (record.DecalType == ShipFloatsamManager.DecalType.Collision)
				{
					text = this.GetRandomCollisionDecalPrefab();
				}
				else if (record.DecalType == ShipFloatsamManager.DecalType.Scrape)
				{
					text = this.GetRandomScrapeDecalPrefab();
				}
				GameEntity gameEntity = GameEntity.Instantiate(base.GameEntity.Scene, text, MatrixFrame.Identity, true, "");
				base.GameEntity.AddChild(gameEntity.WeakEntity, false);
				gameEntity.SetFrame(ref identity, true);
				gameEntity.SetFactorColor(this._shipDecalColor);
				this._collisionDecals.Add(gameEntity);
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0005B0E4 File Offset: 0x000592E4
		private string GetRandomDebrisPrefab(ShipFloatsamManager.DebrisType type)
		{
			if (type == ShipFloatsamManager.DebrisType.Generic)
			{
				int num = this._randomGenerator.Next(ShipFloatsamManager.GenericPrefabNames.Length);
				return ShipFloatsamManager.GenericPrefabNames[num];
			}
			if (type != ShipFloatsamManager.DebrisType.Scrape)
			{
				return "";
			}
			int num2 = this._randomGenerator.Next(ShipFloatsamManager.ScrapeDebrisPrefabNames.Length);
			return ShipFloatsamManager.ScrapeDebrisPrefabNames[num2];
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0005B138 File Offset: 0x00059338
		private string GetRandomCollisionDecalPrefab()
		{
			int num = this._randomGenerator.Next(ShipFloatsamManager.CollisionDecalPrefabNames.Length);
			return ShipFloatsamManager.CollisionDecalPrefabNames[num];
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0005B160 File Offset: 0x00059360
		private string GetRandomScrapeDecalPrefab()
		{
			int num = this._randomGenerator.Next(ShipFloatsamManager.ScrapeDecalPrefabNames.Length);
			return ShipFloatsamManager.ScrapeDecalPrefabNames[num];
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0005B188 File Offset: 0x00059388
		private void SetRandomAngularVelocityToEntity(GameEntity entity)
		{
			float num = 0.8f;
			GameEntityPhysicsExtensions.SetAngularVelocity(entity, new Vec3(this._randomGenerator.NextFloatRanged(-num, num), this._randomGenerator.NextFloatRanged(-num, num), this._randomGenerator.NextFloatRanged(-num, num), -1f));
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0005B1D8 File Offset: 0x000593D8
		private void CheckSinking()
		{
			if (!this._navalPhysicsSunk)
			{
				Vec3 globalPosition = base.GameEntity.GlobalPosition;
				float num = (this._shipBodyBB.max.z - this._shipBodyBB.min.z) * 0.75f;
				if (globalPosition.z + num < base.GameEntity.GetWaterLevelAtPosition(globalPosition.AsVec2, true, false))
				{
					this._navalPhysicsSunk = true;
					Vec3 min = this._shipBodyBB.min;
					Vec3 max = this._shipBodyBB.max;
					max.z = min.z;
					Vec3 vec = max - min;
					float num2 = 1.5f;
					float num3 = MathF.Max(Vec2.DotProduct(vec.AsVec2, vec.AsVec2) / 1000f, 1f);
					int num4 = (int)((float)this._randomGenerator.Next(7, 10) * num3);
					for (int i = 0; i < num4; i++)
					{
						GameEntity gameEntity = GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_oar_a", true, true, "");
						if (gameEntity != null)
						{
							Vec3 vec2 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
							MatrixFrame identity = MatrixFrame.Identity;
							identity.origin = globalPosition + vec2;
							float waterLevelAtPosition = base.GameEntity.GetWaterLevelAtPosition(identity.origin.AsVec2, true, false);
							identity.origin.z = waterLevelAtPosition - num2 * this._randomGenerator.NextFloatRanged(1f, 4.5f);
							gameEntity.SetFrame(ref identity, true);
							gameEntity.SetFactorColor(this._shipColor);
							this.SetRandomAngularVelocityToEntity(gameEntity);
						}
					}
					Vec3 vec3 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
					GameEntity gameEntity2 = GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_rudder", true, true, "");
					MatrixFrame identity2 = MatrixFrame.Identity;
					identity2.origin = globalPosition + vec3;
					float waterLevelAtPosition2 = base.GameEntity.GetWaterLevelAtPosition(identity2.origin.AsVec2, true, false);
					identity2.origin.z = waterLevelAtPosition2 - num2 * this._randomGenerator.NextFloatRanged(1f, 4.5f);
					gameEntity2.SetFrame(ref identity2, true);
					gameEntity2.SetFactorColor(this._shipColor);
					this.SetRandomAngularVelocityToEntity(gameEntity2);
					GameEntity gameEntity3 = GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_mast", true, true, "");
					if (gameEntity3 != null)
					{
						Vec3 vec4 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
						MatrixFrame identity3 = MatrixFrame.Identity;
						identity3.origin = globalPosition + vec4;
						float waterLevelAtPosition3 = base.GameEntity.GetWaterLevelAtPosition(identity3.origin.AsVec2, true, false);
						identity3.origin.z = waterLevelAtPosition3 - num2 * this._randomGenerator.NextFloatRanged(3.5f, 5.5f);
						gameEntity3.SetFrame(ref identity3, true);
						gameEntity3.SetFactorColor(this._shipColor);
						this.SetRandomAngularVelocityToEntity(gameEntity3);
					}
					int num5 = (int)((float)this._randomGenerator.Next(10, 16) * num3);
					for (int j = 0; j < num5; j++)
					{
						Vec3 vec5 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
						GameEntity gameEntity4 = GameEntity.Instantiate(base.GameEntity.Scene, this.GetRandomDebrisPrefab(ShipFloatsamManager.DebrisType.Generic), true, true, "");
						MatrixFrame identity4 = MatrixFrame.Identity;
						identity4.origin = globalPosition + vec5;
						float waterLevelAtPosition4 = base.GameEntity.GetWaterLevelAtPosition(identity4.origin.AsVec2, true, false);
						identity4.origin.z = waterLevelAtPosition4 - num2 * this._randomGenerator.NextFloatRanged(1f, 4.5f);
						gameEntity4.SetFrame(ref identity4, true);
						gameEntity4.SetFactorColor(this._shipColor);
						this.SetRandomAngularVelocityToEntity(gameEntity4);
					}
				}
			}
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0005B684 File Offset: 0x00059884
		private void OnShieldDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (this._numberOfPendingShieldBreakRecords < 10)
			{
				Texture bannerTexture = null;
				MetaMesh metaMesh = target.GameEntity.GetComponentAtIndex(0, 0) as MetaMesh;
				if (metaMesh != null && metaMesh.MeshCount > 0)
				{
					bannerTexture = metaMesh.GetMeshAtIndex(0).GetMaterial().GetTexture(1);
				}
				string text = "floatable_debris_";
				text += this._shieldName;
				if (this._randomGenerator.NextFloat() > 0.15f)
				{
					int num = this._randomGenerator.Next(0, 3);
					if (num == 0)
					{
						text += "_broken_a";
					}
					else if (num == 1)
					{
						text += "_broken_b";
					}
					else if (num == 2)
					{
						text += "_broken_c";
					}
				}
				Vec3 vec = GameEntityPhysicsExtensions.GetLinearVelocity(target.GameEntity.Root);
				vec += Vec3.Up * 1.5f;
				ShipFloatsamManager.ShieldBreakRecord[] shieldBreakRecords = this._shieldBreakRecords;
				int numberOfPendingShieldBreakRecords = this._numberOfPendingShieldBreakRecords;
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = target.GameEntity.GetGlobalFrame();
				shieldBreakRecords[numberOfPendingShieldBreakRecords].ShipLocalSpawnFrame = globalFrame.TransformToLocal(ref globalFrame2);
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].BannerTexture = bannerTexture;
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].LinearVelocity = vec;
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].PrefabName = text;
				this._numberOfPendingShieldBreakRecords++;
			}
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0005B808 File Offset: 0x00059A08
		private void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, MissionWeapon weapon, int missileIndex)
		{
			if (ship == this._ownMissionShipCached && weapon.CurrentUsageItem != null)
			{
				WeaponClass weaponClass = weapon.CurrentUsageItem.WeaponClass;
				if ((weaponClass == 20 || weaponClass == 19 || weaponClass == 26 || weaponClass == 27) && this._numberOfPendingImpulseRecords < 10)
				{
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					Vec3 vec = -impactDirection;
					Vec3 vec2 = vec;
					if (this._bodyEntity != null)
					{
						Vec3 zero = Vec3.Zero;
						float num = 0f;
						if (this._bodyEntity.RayHitEntityWithNormal(impactPosition - impactDirection, impactDirection.NormalizedCopy(), 2f, ref zero, ref num))
						{
							vec = zero;
							vec2 = zero;
							vec.Normalize();
						}
					}
					int num2;
					if (weapon.Item.StringId.Contains("grape"))
					{
						num2 = this._collisionHitParticleIndex;
					}
					else
					{
						num2 = this._midCollisionHitParticleIndex;
					}
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.u = Vec3.Up;
					identity.rotation.s = vec;
					identity.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
					identity.rotation.s = Vec3.CrossProduct(globalFrame.rotation.f, globalFrame.rotation.u);
					identity.origin = impactPosition;
					base.GameEntity.Scene.CreateBurstParticle(num2, identity);
					Vec3 speed = Vec3.Zero;
					if (GameEntityPhysicsExtensions.HasDynamicRigidBody(base.GameEntity))
					{
						speed = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity, impactPosition);
					}
					float num3 = (float)damage / 150f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = impactPosition;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = 150000f * num3;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = speed;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Collision;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 1f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = globalFrame.TransformToLocal(ref impactPosition);
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = globalFrame.rotation.TransformToLocal(ref vec2);
					this._numberOfPendingImpulseRecords++;
				}
			}
		}

		// Token: 0x0400072B RID: 1835
		private static readonly string[] GenericPrefabNames = new string[]
		{
			"floatable_debris_broken_barrel",
			"floatable_debris_door",
			"floatable_debris_barrel_a"
		};

		// Token: 0x0400072C RID: 1836
		private static readonly string[] ScrapeDebrisPrefabNames = new string[]
		{
			"floatable_debris_plank_b",
			"floatable_debris_plank_e",
			"floatable_debris_plank_f",
			"floatable_debris_plank_g",
			"floatable_debris_plank_h",
			"floatable_debris_plank_j",
			"floatable_debris_plank_k"
		};

		// Token: 0x0400072D RID: 1837
		private static readonly string[] CollisionDecalPrefabNames = new string[]
		{
			"decal_ship_damaged_a",
			"decal_ship_damaged_b",
			"decal_ship_damaged_c"
		};

		// Token: 0x0400072E RID: 1838
		private static readonly string[] ScrapeDecalPrefabNames = new string[]
		{
			"decal_ship_damage_02",
			"decal_ship_damage_03",
			"decal_ship_damage_04"
		};

		// Token: 0x0400072F RID: 1839
		private const string RudderPrefabName = "floatable_debris_rudder";

		// Token: 0x04000730 RID: 1840
		private const string ShieldPrefabName = "floatable_debris_";

		// Token: 0x04000731 RID: 1841
		private const string OarPrefabName = "floatable_debris_oar_a";

		// Token: 0x04000732 RID: 1842
		private const string MastPrefabName = "floatable_debris_mast";

		// Token: 0x04000733 RID: 1843
		private const string BodyMeshTag = "body_mesh";

		// Token: 0x04000734 RID: 1844
		private const string BannerTag = "banner_with_faction_color";

		// Token: 0x04000735 RID: 1845
		private const int MaxNumberOfPendingImpulseRecords = 10;

		// Token: 0x04000736 RID: 1846
		private const float DebrisBreakImpulseThreshold = 150000f;

		// Token: 0x04000737 RID: 1847
		private const int MaxDecalCount = 30;

		// Token: 0x04000738 RID: 1848
		private Dictionary<WeakGameEntity, ShipFloatsamManager.ScrapeRecord> _scrapeRecords = new Dictionary<WeakGameEntity, ShipFloatsamManager.ScrapeRecord>();

		// Token: 0x04000739 RID: 1849
		private GameEntity _identityFrameParticleParent;

		// Token: 0x0400073A RID: 1850
		private int _scrapeParticleIndex = -1;

		// Token: 0x0400073B RID: 1851
		private int _collisionHitParticleIndex = -1;

		// Token: 0x0400073C RID: 1852
		private int _midCollisionHitParticleIndex = -1;

		// Token: 0x0400073D RID: 1853
		private int _bigCollisionHitParticleIndex = -1;

		// Token: 0x0400073E RID: 1854
		private readonly MBFastRandom _randomGenerator = new MBFastRandom();

		// Token: 0x0400073F RID: 1855
		private ShipFloatsamManager.ImpulseRecord[] _impulseRecordsToProcess = new ShipFloatsamManager.ImpulseRecord[10];

		// Token: 0x04000740 RID: 1856
		private ShipFloatsamManager.ShieldBreakRecord[] _shieldBreakRecords = new ShipFloatsamManager.ShieldBreakRecord[10];

		// Token: 0x04000741 RID: 1857
		private uint _shipColor;

		// Token: 0x04000742 RID: 1858
		private int _numberOfPendingImpulseRecords;

		// Token: 0x04000743 RID: 1859
		private int _numberOfPendingShieldBreakRecords;

		// Token: 0x04000744 RID: 1860
		private uint _shipDecalColor;

		// Token: 0x04000745 RID: 1861
		private bool _navalPhysicsSunk;

		// Token: 0x04000746 RID: 1862
		private List<GameEntity> _collisionDecals;

		// Token: 0x04000747 RID: 1863
		private string _shieldName;

		// Token: 0x04000748 RID: 1864
		private BoundingBox _shipBodyBB;

		// Token: 0x04000749 RID: 1865
		private NavalFloatsamLogic _floatsamMissionLogic;

		// Token: 0x0400074A RID: 1866
		private GameEntity _bodyEntity;

		// Token: 0x0400074B RID: 1867
		private MissionShip _ownMissionShipCached;

		// Token: 0x020001FE RID: 510
		private enum DebrisType
		{
			// Token: 0x04000E04 RID: 3588
			Generic,
			// Token: 0x04000E05 RID: 3589
			Scrape
		}

		// Token: 0x020001FF RID: 511
		private enum DecalType
		{
			// Token: 0x04000E07 RID: 3591
			Collision,
			// Token: 0x04000E08 RID: 3592
			Scrape
		}

		// Token: 0x02000200 RID: 512
		private struct ImpulseRecord
		{
			// Token: 0x04000E09 RID: 3593
			internal Vec3 AveragePosition;

			// Token: 0x04000E0A RID: 3594
			internal Vec3 AverageNormal;

			// Token: 0x04000E0B RID: 3595
			internal float TotalImpulse;

			// Token: 0x04000E0C RID: 3596
			internal Vec3 Speed;

			// Token: 0x04000E0D RID: 3597
			internal ShipFloatsamManager.DebrisType DebrisType;

			// Token: 0x04000E0E RID: 3598
			internal float InitialSpeedMultiplier;

			// Token: 0x04000E0F RID: 3599
			internal Vec3 ShipLocalPosition;

			// Token: 0x04000E10 RID: 3600
			internal Vec3 ShipLocalNormal;

			// Token: 0x04000E11 RID: 3601
			internal ShipFloatsamManager.DecalType DecalType;
		}

		// Token: 0x02000201 RID: 513
		private struct ShieldBreakRecord
		{
			// Token: 0x04000E12 RID: 3602
			internal Vec3 LinearVelocity;

			// Token: 0x04000E13 RID: 3603
			internal Texture BannerTexture;

			// Token: 0x04000E14 RID: 3604
			internal MatrixFrame ShipLocalSpawnFrame;

			// Token: 0x04000E15 RID: 3605
			internal string PrefabName;
		}

		// Token: 0x02000202 RID: 514
		private class ScrapeRecord
		{
			// Token: 0x04000E16 RID: 3606
			internal ParticleSystem Particle;

			// Token: 0x04000E17 RID: 3607
			internal float AccumulatedDistance;

			// Token: 0x04000E18 RID: 3608
			internal Vec3 PreviousPosition;
		}
	}
}
