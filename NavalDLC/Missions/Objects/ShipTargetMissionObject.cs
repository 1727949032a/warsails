using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A4 RID: 164
	public class ShipTargetMissionObject : MissionObject, ITargetable
	{
		// Token: 0x06000C1B RID: 3099 RVA: 0x0005C120 File Offset: 0x0005A320
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0005C14C File Offset: 0x0005A34C
		public TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = 513;
			if (this._ship.IsSinking)
			{
				targetFlags |= 64;
			}
			return targetFlags;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0005C172 File Offset: 0x0005A372
		public float GetTargetValue(List<Vec3> weaponPositions)
		{
			return 500f * this.GetHitPointsMultiplierOfShip();
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0005C180 File Offset: 0x0005A380
		public WeakGameEntity GetTargetEntity()
		{
			return base.GameEntity;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0005C188 File Offset: 0x0005A388
		public Vec3 GetTargetingOffset()
		{
			return Vec3.Zero;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0005C18F File Offset: 0x0005A38F
		public BattleSideEnum GetSide()
		{
			return this._ship.BattleSide;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0005C19C File Offset: 0x0005A39C
		public WeakGameEntity Entity()
		{
			return base.GameEntity;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0005C1A4 File Offset: 0x0005A3A4
		public ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax()
		{
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			return new ValueTuple<Vec3, Vec3>(globalPosition - this.BoundingBoxOffset, globalPosition + this.BoundingBoxOffset);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0005C1E0 File Offset: 0x0005A3E0
		public Vec3 GetTargetGlobalVelocity()
		{
			return GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ship.GameEntity, base.GameEntity.GlobalPosition);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0005C20B File Offset: 0x0005A40B
		public bool IsDestructable()
		{
			return true;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0005C20E File Offset: 0x0005A40E
		private float GetHitPointsMultiplierOfShip()
		{
			return MathF.Max(1f, 2f - MathF.Log10(this._ship.HitPoints / this._ship.MaxHealth * 10f + 1f));
		}

		// Token: 0x0400075F RID: 1887
		private readonly Vec3 BoundingBoxOffset = Vec3.One;

		// Token: 0x04000760 RID: 1888
		private MissionShip _ship;
	}
}
