using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.DotNet;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B2 RID: 178
	public class ShipMangonel : Mangonel
	{
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00065278 File Offset: 0x00063478
		public override string MultipleProjectileId
		{
			get
			{
				return "mangonel_c_grapeshot_stack";
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0006527F File Offset: 0x0006347F
		public override float DirectionRestriction
		{
			get
			{
				return this._directionRestriction;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00065287 File Offset: 0x00063487
		public override string MultipleProjectileFlyingId
		{
			get
			{
				return "mangonel_c_grapeshot_projectile";
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0006528E File Offset: 0x0006348E
		public override string MultipleFireProjectileId
		{
			get
			{
				return "mangonel_c_grapeshot_fire_stack";
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00065295 File Offset: 0x00063495
		public override string MultipleFireProjectileFlyingId
		{
			get
			{
				return "mangonel_c_grapeshot_fire_projectile";
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0006529C File Offset: 0x0006349C
		protected override float ReloadSpeedMultiplier
		{
			get
			{
				return 6.2f;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000652A3 File Offset: 0x000634A3
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x000652AC File Offset: 0x000634AC
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			base.OnInit();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00065348 File Offset: 0x00063548
		private void OnShipSpawned(MissionShip ship)
		{
			if (ship == this._ship)
			{
				this.DefaultSide = ship.BattleSide;
			}
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
		}

		// Token: 0x04000838 RID: 2104
		private MissionShip _ship;

		// Token: 0x04000839 RID: 2105
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400083A RID: 2106
		[EditableScriptComponentVariable(true, "")]
		private float _directionRestriction = 2.0943952f;
	}
}
