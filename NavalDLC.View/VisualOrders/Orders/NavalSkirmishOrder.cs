using System;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace NavalDLC.View.VisualOrders.Orders
{
	// Token: 0x02000011 RID: 17
	public class NavalSkirmishOrder : VisualOrder
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000545F File Offset: 0x0000365F
		public NavalSkirmishOrder(string stringId) : base(stringId)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005468 File Offset: 0x00003668
		public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
		{
			orderController.SetOrder(35);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005472 File Offset: 0x00003672
		public override TextObject GetName(OrderController orderController)
		{
			return new TextObject("{=VRdy76RQ}Skirmish", null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000547F File Offset: 0x0000367F
		public override bool IsTargeted()
		{
			return false;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005484 File Offset: 0x00003684
		protected override bool? OnGetFormationHasOrder(Formation formation)
		{
			if (this._shipsLogic == null)
			{
				this._shipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			}
			if (this._shipsLogic != null)
			{
				MissionShip missionShip;
				this._shipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (missionShip != null)
				{
					return new bool?(missionShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Skirmish);
				}
			}
			return new bool?(VisualOrderHelper.DoesFormationHaveOrderType(formation, 35));
		}

		// Token: 0x04000023 RID: 35
		private NavalShipsLogic _shipsLogic;
	}
}
