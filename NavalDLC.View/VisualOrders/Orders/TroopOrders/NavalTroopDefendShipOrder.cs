using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace NavalDLC.View.VisualOrders.Orders.TroopOrders
{
	// Token: 0x02000013 RID: 19
	public class NavalTroopDefendShipOrder : VisualOrder
	{
		// Token: 0x06000084 RID: 132 RVA: 0x0000562A File Offset: 0x0000382A
		public NavalTroopDefendShipOrder(string iconId) : base(iconId)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005633 File Offset: 0x00003833
		public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
		{
			orderController.SetOrder(34);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000563D File Offset: 0x0000383D
		public override TextObject GetName(OrderController orderController)
		{
			return new TextObject("{=FUeeV5aO}Defend Ship", null);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000564A File Offset: 0x0000384A
		public override bool IsTargeted()
		{
			return false;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000564D File Offset: 0x0000384D
		protected override bool? OnGetFormationHasOrder(Formation formation)
		{
			return new bool?(VisualOrderHelper.DoesFormationHaveOrderType(formation, 34));
		}
	}
}
