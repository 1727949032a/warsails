using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews.Order;

namespace NavalDLC.View.MissionViews.Order
{
	// Token: 0x0200002C RID: 44
	public class NavalOrderTroopPlacer : OrderTroopPlacer
	{
		// Token: 0x06000126 RID: 294 RVA: 0x00008A3E File Offset: 0x00006C3E
		public NavalOrderTroopPlacer(OrderController orderController) : base(orderController)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00008A47 File Offset: 0x00006C47
		public override void AfterStart()
		{
			base.AfterStart();
			base.OrderFlag.IsVisible = false;
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00008A6C File Offset: 0x00006C6C
		protected override bool CanUpdate()
		{
			if (base.OrderController == Mission.Current.PlayerEnemyTeam.MasterOrderController)
			{
				return base.CanUpdate();
			}
			if (base.CanUpdate())
			{
				NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
				return navalShipsLogic != null && navalShipsLogic.GetNumTeamShips(0) > 0;
			}
			return false;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00008AAB File Offset: 0x00006CAB
		protected override OrderFlag CreateOrderFlag()
		{
			return new NavalOrderFlag(base.Mission, base.MissionScreen, 20f);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00008AC3 File Offset: 0x00006CC3
		protected override OrderTroopPlacer.CursorState GetCursorState()
		{
			if (base.Mission.IsNavalBattle)
			{
				return base.GetGroundOrNormalCursor();
			}
			return base.GetCursorState();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008AE0 File Offset: 0x00006CE0
		protected override bool TryGetScreenMiddleToWorldPosition(out WorldPosition worldPosition, out float collisionDistance, out WeakGameEntity collidedEntity)
		{
			if (!base.Mission.IsNavalBattle)
			{
				return base.TryGetScreenMiddleToWorldPosition(ref worldPosition, ref collisionDistance, ref collidedEntity);
			}
			Vec3 vec;
			if (base.MissionScreen.GetProjectedMousePositionOnWater(ref vec))
			{
				worldPosition = new WorldPosition(base.Mission.Scene, vec);
				collisionDistance = (vec - base.Mission.GetCameraFrame().origin).Length;
				collidedEntity = WeakGameEntity.Invalid;
				return true;
			}
			worldPosition = WorldPosition.Invalid;
			collisionDistance = 0f;
			collidedEntity = WeakGameEntity.Invalid;
			return false;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008B78 File Offset: 0x00006D78
		protected override Vec3 GetGroundedVec3(WorldPosition worldPosition)
		{
			if (base.Mission.IsNavalBattle)
			{
				Vec2 asVec = worldPosition.AsVec2;
				return new Vec3(asVec.X, asVec.Y, base.Mission.Scene.GetWaterLevelAtPosition(asVec, true, true), -1f);
			}
			return base.GetGroundedVec3(worldPosition);
		}

		// Token: 0x04000080 RID: 128
		private NavalShipsLogic _navalShipsLogic;
	}
}
