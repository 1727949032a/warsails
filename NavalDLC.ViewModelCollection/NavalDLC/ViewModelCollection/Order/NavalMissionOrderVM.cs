using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000023 RID: 35
	public class NavalMissionOrderVM : MissionOrderVM
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		public NavalMissionOrderVM(OrderController orderController, bool isDeployment, bool isMultiplayer) : base(orderController, isDeployment, isMultiplayer)
		{
			this.RefreshValues();
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CF09 File Offset: 0x0000B109
		protected override MissionOrderTroopControllerVM CreateTroopController(OrderController orderController)
		{
			return new NavalMissionOrderTroopControllerVM(this, base.IsDeployment, new Action(base.OnTransferFinished));
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CF23 File Offset: 0x0000B123
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			this._classData = classData;
			(base.TroopController as NavalMissionOrderTroopControllerVM).OnClassesSet(this._classData);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CF42 File Offset: 0x0000B142
		public override void OnOrderLayoutTypeChanged()
		{
			base.OnOrderLayoutTypeChanged();
			(base.TroopController as NavalMissionOrderTroopControllerVM).OnClassesSet(this._classData);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CF60 File Offset: 0x0000B160
		protected override void HighlightAllTroops()
		{
			if (base.TroopController.TroopList.Count((OrderTroopItemVM t) => t.IsSelectable) == 1)
			{
				base.TroopController.TroopList.FirstOrDefault((OrderTroopItemVM t) => t.IsSelectable).IsSelectionHighlightActive = true;
				return;
			}
			foreach (OrderTroopItemVM orderTroopItemVM in base.TroopController.TroopList)
			{
				if (orderTroopItemVM.IsSelectable && !NavalDLCHelpers.IsPlayerCaptainOfFormationShip(orderTroopItemVM.Formation))
				{
					orderTroopItemVM.IsSelectionHighlightActive = true;
				}
			}
		}

		// Token: 0x040000C6 RID: 198
		private List<MissionOrderVM.ClassConfiguration> _classData;
	}
}
