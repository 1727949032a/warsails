using System;
using NavalDLC.View.VisualOrders.Orders.TroopOrders;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.VisualOrders.OrderSets;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual.Default.Orders.MovementOrders;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual.Default.Orders.ToggleOrders;

namespace NavalDLC.View.VisualOrders
{
	// Token: 0x0200000F RID: 15
	public class NavalTroopVisualOrderProvider : VisualOrderProvider
	{
		// Token: 0x06000070 RID: 112 RVA: 0x000051C0 File Offset: 0x000033C0
		public override MBReadOnlyList<VisualOrderSet> GetOrders()
		{
			MBList<VisualOrderSet> mblist = new MBList<VisualOrderSet>();
			if (Input.IsGamepadActive)
			{
				GenericVisualOrderSet genericVisualOrderSet = new GenericVisualOrderSet("troop_visual_orders", new TextObject("{=bEmrKaHS}Orders", null), true, false);
				genericVisualOrderSet.AddOrder(new NavalTroopDefendShipOrder("naval_troop_defend_ship_order"));
				genericVisualOrderSet.AddOrder(new FollowMeVisualOrder("order_movement_follow"));
				genericVisualOrderSet.AddOrder(new ChargeVisualOrder("order_movement_charge"));
				genericVisualOrderSet.AddOrder(new GenericToggleVisualOrder("order_toggle_fire", 32, 31));
				genericVisualOrderSet.AddOrder(new ReturnVisualOrder());
				mblist.Add(genericVisualOrderSet);
				mblist.Add(new SingleVisualOrderSet(new ReturnVisualOrder()));
			}
			else
			{
				mblist.Add(new SingleVisualOrderSet(new NavalTroopDefendShipOrder("naval_troop_defend_ship_order")));
				mblist.Add(new SingleVisualOrderSet(new FollowMeVisualOrder("order_movement_follow")));
				mblist.Add(new SingleVisualOrderSet(new ChargeVisualOrder("order_movement_charge")));
				mblist.Add(new SingleVisualOrderSet(new GenericToggleVisualOrder("order_toggle_fire", 32, 31)));
			}
			return mblist;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000052B6 File Offset: 0x000034B6
		public override bool IsAvailable()
		{
			Mission mission = Mission.Current;
			return mission != null && mission.IsNavalBattle && !NavalDLCHelpers.IsShipOrdersAvailable();
		}
	}
}
