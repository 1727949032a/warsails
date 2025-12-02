using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CE RID: 206
	public class ShipCollisionOutcomeLogic : MissionLogic
	{
		// Token: 0x06000FC6 RID: 4038 RVA: 0x000734BA File Offset: 0x000716BA
		public ShipCollisionOutcomeLogic(Mission mission)
		{
			this._mission = mission;
			this._shipCollisionEffectCooldowns = new Dictionary<MissionShip, float>();
			this._agentActionQueue = new Queue<ValueTuple<MissionShip, Vec3, Vec2, float>>();
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x000734E0 File Offset: 0x000716E0
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._effectRandom = new MBFastRandom();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipRammingEvent += this.OnShipRamming;
			this._navalShipsLogic.ShipCollisionEvent += this.OnShipCollision;
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0007353D File Offset: 0x0007173D
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipRammingEvent -= this.OnShipRamming;
			this._navalShipsLogic.ShipCollisionEvent -= this.OnShipCollision;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00073574 File Offset: 0x00071774
		public override void OnMissionTick(float dt)
		{
			while (this._agentActionQueue.Count > 0)
			{
				ValueTuple<MissionShip, Vec3, Vec2, float> valueTuple = this._agentActionQueue.Dequeue();
				this.HandleAgentActions(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3, valueTuple.Item4);
			}
			if (this._cameraShakeStartTime > 0f)
			{
				float currentTime = Mission.Current.CurrentTime;
				if (this._cameraShakeStartTime > currentTime - 2f)
				{
					float num = 1f - MathF.Pow((currentTime - this._cameraShakeStartTime) / 2f, 0.4f);
					float num2 = num * this._cameraShakeIntensity * 0.6f;
					float num3 = num2 * 0.02f;
					this._cameraShakeCurrentTimeWithFrequency += dt * 15f * num;
					if (num2 > 0f)
					{
						Vec3 vec = MBPerlin.NoiseVec3(this._cameraShakeCurrentTimeWithFrequency);
						float num4 = (currentTime - this._cameraShakeStartTime) / 2f;
						this._mission.SetCustomCameraLocalOffset2(new Vec3(vec.x * num2, 0f, vec.z * num2, -1f));
						this._mission.SetCustomCameraGlobalOffset(new Vec3(this._cameraShakeInitialVelocity * (9.821568f * num4 - 32.17632f * num4 * num4 + 41.68837f * num4 * num4 * num4 - 25.76999f * num4 * num4 * num4 * num4 + 6.436929f * num4 * num4 * num4 * num4 * num4), 0f, -1f));
						this._mission.SetCustomCameraLocalRotationalOffset(new Vec3(vec.x * num3, vec.y * num3, 0f, -1f));
						return;
					}
				}
				else
				{
					this._cameraShakeStartTime = 0f;
					this._mission.SetCustomCameraLocalOffset2(Vec3.Zero);
					this._mission.SetCustomCameraGlobalOffset(Vec3.Zero);
					this._mission.SetCustomCameraLocalRotationalOffset(Vec3.Zero);
				}
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00073764 File Offset: 0x00071964
		private void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			if (isFirstImpact)
			{
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(rammingShip.GameEntity, capsuleData.P2);
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody2 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(rammedShip.GameEntity, capsuleData.P2);
				Vec3 collisionDirection = linearVelocityAtGlobalPointForEntityWithDynamicBody - linearVelocityAtGlobalPointForEntityWithDynamicBody2;
				collisionDirection.Normalize();
				this.ShipCollisionEffect(rammingShip, rammedShip.GameEntity, capsuleData.P2, collisionDirection, false);
				this.ShipCollisionEffect(rammedShip, rammingShip.GameEntity, capsuleData.P2, collisionDirection, false);
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x000737D8 File Offset: 0x000719D8
		private void OnShipCollision(MissionShip ship, WeakGameEntity targetEntity, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			if (isFirstImpact)
			{
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(ship.GameEntity, averageContactPoint);
				Vec3 vec = (!targetEntity.IsValid || !Extensions.HasAnyFlag<BodyFlags>(targetEntity.BodyFlag, 40)) ? Vec3.Zero : GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(targetEntity, averageContactPoint);
				Vec3 vec2 = linearVelocityAtGlobalPointForEntityWithDynamicBody - vec;
				vec2.Normalize();
				this.ShipCollisionEffect(ship, targetEntity, averageContactPoint, -vec2, true);
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00073840 File Offset: 0x00071A40
		private void ShipCollisionEffect(MissionShip ship, WeakGameEntity targetEntity, Vec3 collisionGlobalPosition, Vec3 collisionDirection, bool shouldMakeSound)
		{
			float currentTime = Mission.Current.CurrentTime;
			float num;
			if (!this._shipCollisionEffectCooldowns.TryGetValue(ship, out num) || currentTime - num >= 2f)
			{
				object obj = targetEntity.IsValid && Extensions.HasAnyFlag<BodyFlags>(targetEntity.BodyFlag, 40);
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(ship.GameEntity, collisionGlobalPosition);
				object obj2 = obj;
				Vec3 vec = (obj2 == null) ? Vec3.Zero : GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(targetEntity, collisionGlobalPosition);
				float num2 = (linearVelocityAtGlobalPointForEntityWithDynamicBody - vec).Normalize();
				float num3 = (obj2 != null) ? GameEntityPhysicsExtensions.GetMass(targetEntity) : float.MaxValue;
				float mass = ship.GameEntity.Mass;
				float num4 = 1f / mass + 1f / num3;
				float num5 = num2 * num2 * (1f / num4);
				float num6 = 0.15f * (num5 / mass);
				if (num6 >= 1f)
				{
					this._shipCollisionEffectCooldowns[ship] = currentTime;
					Vec2 asVec = ship.Physics.LinearVelocity.AsVec2;
					asVec.Normalize();
					Agent mainAgent = this._mission.MainAgent;
					if (mainAgent != null && mainAgent.IsActive() && ship.GetIsAgentOnShip(this._mission.MainAgent))
					{
						this._cameraShakeStartTime = currentTime;
						this._cameraShakeIntensity = MathF.Clamp(num6 * 0.3f, 1f, 3f);
						this._cameraShakeInitialVelocity = asVec * num6 * 0.5f;
						this._cameraShakeCurrentTimeWithFrequency = 0f;
					}
					MissionShip firstScriptOfType = targetEntity.GetFirstScriptOfType<MissionShip>();
					shouldMakeSound = (shouldMakeSound && (firstScriptOfType == null || !this._shipCollisionEffectCooldowns.TryGetValue(firstScriptOfType, out num) || currentTime - num >= 2f));
					if (shouldMakeSound)
					{
						SoundEventParameter soundEventParameter;
						soundEventParameter..ctor("Force", MathF.Min(num6 * 0.1f, 0.5f));
						MBSoundEvent.PlaySound(ShipCollisionOutcomeLogic._ramCollisionSoundEffectSoundId, ref soundEventParameter, collisionGlobalPosition);
					}
					this._agentActionQueue.Enqueue(new ValueTuple<MissionShip, Vec3, Vec2, float>(ship, collisionGlobalPosition, collisionDirection.AsVec2, num6));
					foreach (ShipUnmannedOar shipUnmannedOar in ship.ShipUnmannedOars)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipUnmannedOar.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num7 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num7 < 900f)
						{
							float num8 = num6 * 0.04f * (30f / (MathF.Sqrt(num7) + 0.1f)) * this._effectRandom.NextFloat();
							if (num8 > 1f)
							{
								shipUnmannedOar.SetSlowDownPhaseForDuration(Math.Max(1f - num8 * 0.3f, 0f), Math.Min(num8, 3f));
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine in ship.LeftSideShipOarMachines)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipOarMachine.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num9 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num9 < 900f)
						{
							float num10 = num6 * 0.04f * (30f / (MathF.Sqrt(num9) + 0.1f)) * this._effectRandom.NextFloat();
							if (num10 > 1f)
							{
								shipOarMachine.SetSlowDownPhaseForDuration(Math.Max(1f - num10 * 0.3f, 0f), Math.Min(num10, 3f));
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine2 in ship.RightSideShipOarMachines)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipOarMachine2.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num11 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num11 < 900f)
						{
							float num12 = num6 * 0.04f * (30f / (MathF.Sqrt(num11) + 0.1f)) * this._effectRandom.NextFloat();
							if (num12 > 1f)
							{
								shipOarMachine2.SetSlowDownPhaseForDuration(Math.Max(1f - num12 * 0.3f, 0f), Math.Min(num12, 3f));
							}
						}
					}
				}
			}
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00073CA4 File Offset: 0x00071EA4
		public void ActivateCooldownForShip(MissionShip ship, float cooldown)
		{
			float currentTime = Mission.Current.CurrentTime;
			float num;
			if (!this._shipCollisionEffectCooldowns.TryGetValue(ship, out num) || currentTime - num > -cooldown)
			{
				this._shipCollisionEffectCooldowns[ship] = currentTime - (2f - cooldown);
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00073CE8 File Offset: 0x00071EE8
		private void HandleAgentActions(MissionShip ship, Vec3 collisionGlobalPosition, Vec2 shipDirection, float impactFactor)
		{
			foreach (Agent agent in this._mission.Agents)
			{
				if (!agent.IsUsingGameObject || !Extensions.HasAnyFlag<AnimFlags>(agent.GetCurrentAnimationFlag(0), 17592186044416L))
				{
					float num = agent.Position.DistanceSquared(collisionGlobalPosition);
					if (num < 900f && ship.GetIsAgentOnShip(agent))
					{
						int num2 = 0;
						if (Campaign.Current != null)
						{
							num2 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, NavalSkills.Mariner);
						}
						float num3 = impactFactor * 0.15f * (30f / (MathF.Sqrt(num) + 0.1f)) * (0.5f + this._effectRandom.NextFloat() * 0.5f) * (100f / ((float)num2 + 100f));
						if (num3 > 1f)
						{
							ShipControllerMachine shipControllerMachine = ship.ShipControllerMachine;
							if (((shipControllerMachine != null) ? shipControllerMachine.PilotAgent : null) == agent)
							{
								num3 = Math.Min(num3, 2f);
							}
							float num4 = agent.GetMovementDirection().DotProduct(shipDirection);
							if (num4 > 0.7f)
							{
								Agent agent2 = agent;
								int num5 = 0;
								ActionIndexCache actionIndexCache = (num3 >= 3f) ? ActionIndexCache.act_stagger_backward_3 : ((num3 >= 2f) ? ActionIndexCache.act_stagger_backward_2 : ActionIndexCache.act_stagger_backward);
								agent2.SetActionChannel(num5, ref actionIndexCache, false, 0L, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else if (num4 < -0.7f)
							{
								Agent agent3 = agent;
								int num6 = 0;
								ActionIndexCache actionIndexCache = (num3 >= 3f) ? ActionIndexCache.act_stagger_forward_3 : ((num3 >= 2f) ? ActionIndexCache.act_stagger_forward_2 : ActionIndexCache.act_stagger_forward);
								agent3.SetActionChannel(num6, ref actionIndexCache, false, 0L, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else if (agent.GetMovementDirection().RightVec().DotProduct(shipDirection) > 0f)
							{
								Agent agent4 = agent;
								int num7 = 0;
								ActionIndexCache actionIndexCache = (num3 >= 3f) ? ActionIndexCache.act_stagger_left_3 : ((num3 >= 2f) ? ActionIndexCache.act_stagger_left_2 : ActionIndexCache.act_stagger_left);
								agent4.SetActionChannel(num7, ref actionIndexCache, false, 0L, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else
							{
								Agent agent5 = agent;
								int num8 = 0;
								ActionIndexCache actionIndexCache = (num3 >= 3f) ? ActionIndexCache.act_stagger_right_3 : ((num3 >= 2f) ? ActionIndexCache.act_stagger_right_2 : ActionIndexCache.act_stagger_right);
								agent5.SetActionChannel(num8, ref actionIndexCache, false, 0L, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x0400091E RID: 2334
		private const float EffectCooldownForShipInSeconds = 2f;

		// Token: 0x0400091F RID: 2335
		private static readonly int _ramCollisionSoundEffectSoundId = SoundManager.GetEventGlobalIndex("event:/physics/vessel/ship_ramming");

		// Token: 0x04000920 RID: 2336
		private readonly Mission _mission;

		// Token: 0x04000921 RID: 2337
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000922 RID: 2338
		private float _cameraShakeStartTime;

		// Token: 0x04000923 RID: 2339
		private float _cameraShakeCurrentTimeWithFrequency;

		// Token: 0x04000924 RID: 2340
		private float _cameraShakeIntensity;

		// Token: 0x04000925 RID: 2341
		private Vec2 _cameraShakeInitialVelocity;

		// Token: 0x04000926 RID: 2342
		private readonly Dictionary<MissionShip, float> _shipCollisionEffectCooldowns;

		// Token: 0x04000927 RID: 2343
		private readonly Queue<ValueTuple<MissionShip, Vec3, Vec2, float>> _agentActionQueue;

		// Token: 0x04000928 RID: 2344
		private MBFastRandom _effectRandom;
	}
}
