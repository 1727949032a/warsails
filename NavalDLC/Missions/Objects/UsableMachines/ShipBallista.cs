using System;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000AF RID: 175
	public class ShipBallista : Ballista
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00063D72 File Offset: 0x00061F72
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return this._horizontalAimSensitivity;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00063D7A File Offset: 0x00061F7A
		protected override float VerticalAimSensitivity
		{
			get
			{
				return this._verticalAimSensitivity;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x00063D82 File Offset: 0x00061F82
		protected override bool WeaponMovesDownToReload
		{
			get
			{
				return base.PilotAgent.IsAIControlled;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00063D8F File Offset: 0x00061F8F
		public override string MultipleProjectileId
		{
			get
			{
				return "ballista_c_projectile_grape";
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00063D96 File Offset: 0x00061F96
		public override string MultipleProjectileFlyingId
		{
			get
			{
				return "ballista_c_projectile_grape_projectile";
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00063D9D File Offset: 0x00061F9D
		public override string MultipleFireProjectileId
		{
			get
			{
				return "ballista_c_projectile_grape_fire";
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x00063DA4 File Offset: 0x00061FA4
		public override string MultipleFireProjectileFlyingId
		{
			get
			{
				return "ballista_c_projectile_grape_fire_projectile";
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00063DAC File Offset: 0x00061FAC
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			base.OnInit();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00063E02 File Offset: 0x00062002
		private void OnShipSpawned(MissionShip ship)
		{
			if (ship == this._ship)
			{
				this.DefaultSide = ship.BattleSide;
			}
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00063E30 File Offset: 0x00062030
		public override float GetTargetReleaseAngle(Vec3 target)
		{
			Vec3 globalVelocity = this.GetGlobalVelocity();
			float num = (this.ShootingSpeed * this.ShootingDirection + globalVelocity).Normalize();
			return Mission.GetMissileVerticalAimCorrection(target - base.MissileStartingGlobalPositionForSimulation, num, ref this.OriginalMissileWeaponStatsDataForTargeting, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags)) + MBMath.ToRadians(base.GameEntity.GetGlobalFrame().rotation.GetEulerAngles().x);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00063EC8 File Offset: 0x000620C8
		public override Vec3 GetEstimatedTargetMovementVector(Vec3 targetPosition, Vec3 targetVelocity)
		{
			Vec3 vec = this.ShootingSpeed * this.ShootingDirection + this.GetGlobalVelocity();
			float num = vec.Normalize();
			float num2 = 0f;
			float missileTravelTimeApproximation = this.GetMissileTravelTimeApproximation(base.MissileStartingGlobalPositionForSimulation, targetPosition, vec * num, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags));
			Vec3 vec2 = targetPosition + targetVelocity * missileTravelTimeApproximation;
			int num3 = 0;
			while (MathF.Abs(missileTravelTimeApproximation - num2) > 1E-05f && num3++ < 10)
			{
				num2 = missileTravelTimeApproximation;
				missileTravelTimeApproximation = this.GetMissileTravelTimeApproximation(base.MissileStartingGlobalPositionForSimulation, vec2, vec * num, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags));
				vec2 = targetPosition + targetVelocity * missileTravelTimeApproximation;
			}
			return vec2 - targetPosition;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00063FBC File Offset: 0x000621BC
		private float GetMissileTravelTimeApproximation(Vec3 startingPos, Vec3 targetPos, Vec3 velocity, float airFriction)
		{
			Vec3 vec = startingPos;
			float num = 0f;
			do
			{
				vec += velocity * 0.02f;
				velocity += MBGlobals.GravitationalAcceleration * 0.02f;
				float num2 = velocity.Normalize();
				num2 -= airFriction * num2 * num2 * 0.02f;
				velocity *= num2;
				num += 0.02f;
			}
			while (vec.DistanceSquared(targetPos) >= 0.1f && (vec.DistanceSquared(startingPos) <= 100f || vec.z >= targetPos.z));
			return num;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00064050 File Offset: 0x00062250
		protected override Mission.Missile ShootProjectileAux(ItemObject missileItem, bool randomizeMissileSpeed)
		{
			Vec3 vec;
			Mat3 mat;
			float num;
			base.SetupProjectileToShoot(randomizeMissileSpeed, ref vec, ref mat, ref num);
			if (base.PlayerForceUse)
			{
				this.LastShooterAgent = Agent.Main;
			}
			MissionObject missionObject = base.GameEntity.Root.GetFirstScriptOfType<MissionObject>() ?? this;
			Mission mission = Mission.Current;
			Agent lastShooterAgent = this.LastShooterAgent;
			ItemModifier itemModifier = null;
			IAgentOriginBase origin = this.LastShooterAgent.Origin;
			Mission.Missile missile = mission.AddCustomMissile(lastShooterAgent, new MissionWeapon(missileItem, itemModifier, (origin != null) ? origin.Banner : null, 1), this.ProjectileEntityCurrentGlobalPosition, vec, mat, num, num, false, missionObject, -1);
			this._navalShipsLogic.AddShipSiegeEngineMissile(missile);
			return missile;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000640E8 File Offset: 0x000622E8
		public override Vec3 GetGlobalVelocity()
		{
			return GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ship.GameEntity, base.MissileStartingGlobalPositionForSimulation);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00064100 File Offset: 0x00062300
		protected override bool CheckFriendlyFireForObjects(Vec3 globalTargetPosition)
		{
			if (base.CheckFriendlyFireForObjects(globalTargetPosition))
			{
				return true;
			}
			foreach (MissionShip missionShip in this._ship.ShipsLogic.AllShips)
			{
				if (missionShip != this._ship && missionShip.Team != null && this._ship.Team != null && missionShip.Team.TeamSide == this._ship.Team.TeamSide)
				{
					MatrixFrame globalFrame = missionShip.GameEntity.GetGlobalFrame();
					Vec3 max = missionShip.Physics.PhysicsBoundingBoxWithChildren.max;
					Vec3 min = missionShip.Physics.PhysicsBoundingBoxWithChildren.min;
					Vec3 center = missionShip.Physics.PhysicsBoundingBoxWithChildren.center;
					Vec2 asVec = globalFrame.TransformToParent(ref center).AsVec2;
					Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
					Vec2 asVec2 = (max - min).AsVec2;
					Oriented2DArea oriented2DArea = new Oriented2DArea(ref asVec, ref vec, ref asVec2);
					LineSegment2D lineSegment2D;
					lineSegment2D..ctor(globalTargetPosition.AsVec2, base.MissileStartingGlobalPositionForSimulation.AsVec2);
					if (oriented2DArea.Intersects(ref lineSegment2D, 1f))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00064284 File Offset: 0x00062484
		public override float ProcessTargetValue(float baseValue, TargetFlags flags)
		{
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 64))
			{
				return -1000f;
			}
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 512))
			{
				baseValue *= 2f;
			}
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 128))
			{
				baseValue *= 10000f;
			}
			return baseValue;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000642C3 File Offset: 0x000624C3
		protected override void DetermineDefaultBattleSide()
		{
			this.DefaultSide = this._ship.BattleSide;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000642D6 File Offset: 0x000624D6
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipBallistaAI(this);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000642DE File Offset: 0x000624DE
		protected override void GetSoundEventIndices()
		{
			this.MoveSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/move");
			this.ReloadSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/reload");
			this.FireSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/fire");
		}

		// Token: 0x04000813 RID: 2067
		private MissionShip _ship;

		// Token: 0x04000814 RID: 2068
		[EditableScriptComponentVariable(true, "")]
		private float _horizontalAimSensitivity = 0.5f;

		// Token: 0x04000815 RID: 2069
		[EditableScriptComponentVariable(true, "")]
		private float _verticalAimSensitivity = 0.5f;

		// Token: 0x04000816 RID: 2070
		private NavalShipsLogic _navalShipsLogic;
	}
}
