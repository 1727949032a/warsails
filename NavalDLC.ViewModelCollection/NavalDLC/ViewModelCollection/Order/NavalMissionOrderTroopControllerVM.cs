using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000022 RID: 34
	public class NavalMissionOrderTroopControllerVM : MissionOrderTroopControllerVM
	{
		// Token: 0x06000260 RID: 608 RVA: 0x0000CBB9 File Offset: 0x0000ADB9
		public NavalMissionOrderTroopControllerVM(MissionOrderVM missionOrder, bool isDeployment, Action onTransferFinised) : base(missionOrder, isDeployment, onTransferFinised)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
		protected override OrderTroopItemVM CreateTroopItemVM(Formation formation, Action<OrderTroopItemVM> onSelectFormation, Func<Formation, int> getFormationMorale)
		{
			return new NavalOrderTroopItemVM(formation, onSelectFormation, getFormationMorale);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000CBD0 File Offset: 0x0000ADD0
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			if (classData == null)
			{
				return;
			}
			this._classData = classData;
			using (List<MissionOrderVM.ClassConfiguration>.Enumerator enumerator = classData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MissionOrderVM.ClassConfiguration classItem = enumerator.Current;
					NavalOrderTroopItemVM navalOrderTroopItemVM;
					if ((navalOrderTroopItemVM = (base.TroopList.FirstOrDefault((OrderTroopItemVM f) => f.Formation.Index == classItem.FormationIndex) as NavalOrderTroopItemVM)) != null)
					{
						navalOrderTroopItemVM.UpdateClassData(classItem.FormationClass);
					}
					NavalOrderTroopItemVM navalOrderTroopItemVM2;
					if ((navalOrderTroopItemVM2 = (base.TransferTargetList.FirstOrDefault((OrderTroopItemVM f) => f.Formation.Index == classItem.FormationIndex) as NavalOrderTroopItemVM)) != null)
					{
						navalOrderTroopItemVM2.UpdateClassData(classItem.FormationClass);
					}
				}
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000CC90 File Offset: 0x0000AE90
		protected override void OnAfterNewTroopItemAdded()
		{
			base.OnAfterNewTroopItemAdded();
			this.OnClassesSet(this._classData);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		public override void SelectAllFormations(bool uiFeedback = true)
		{
			foreach (OrderSetVM orderSetVM in this.MissionOrder.OrderSets)
			{
				orderSetVM.ExecuteDeSelect();
			}
			if (base.TroopList.Count((OrderTroopItemVM x) => x.IsSelectable) == 1)
			{
				base.OnSelectFormation(base.TroopList.FirstOrDefault((OrderTroopItemVM x) => x.IsSelectable));
				return;
			}
			if (base.TroopList.Any((OrderTroopItemVM t) => t.IsSelectable))
			{
				base.OrderController.ClearSelectedFormations();
				if (Mission.Current.IsNavalBattle)
				{
					for (int i = 0; i < base.TroopList.Count; i++)
					{
						OrderTroopItemVM orderTroopItemVM = base.TroopList[i];
						if (!NavalDLCHelpers.IsPlayerCaptainOfFormationShip(orderTroopItemVM.Formation))
						{
							this.AddSelectedFormation(orderTroopItemVM);
						}
					}
				}
				else
				{
					base.OrderController.SelectAllFormations(uiFeedback);
				}
				if (uiFeedback && base.OrderController.SelectedFormations.Count > 0)
				{
					InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=xTv4tCbZ}Everybody!! Listen to me", null).ToString()));
				}
			}
			this.MissionOrder.SetActiveOrders();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CE18 File Offset: 0x0000B018
		public override void AddSelectedFormation(OrderTroopItemVM item)
		{
			if (!item.IsSelectable)
			{
				return;
			}
			if (Mission.Current.IsNavalBattle)
			{
				if (this.IsOnlyPlayerFormationSelected() && !NavalDLCHelpers.IsPlayerCaptainOfFormationShip(item.Formation))
				{
					base.SetSelectedFormation(item);
					return;
				}
				if (NavalDLCHelpers.IsPlayerCaptainOfFormationShip(item.Formation))
				{
					base.OrderController.ClearSelectedFormations();
				}
			}
			Formation formation = base.Team.GetFormation(item.InitialFormationClass);
			base.OrderController.SelectFormation(formation);
			this.MissionOrder.SetActiveOrders();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CE98 File Offset: 0x0000B098
		private bool IsOnlyPlayerFormationSelected()
		{
			int num = 0;
			for (int i = 0; i < base.TroopList.Count; i++)
			{
				if (base.TroopList[i].IsSelected)
				{
					num++;
					if (!NavalDLCHelpers.IsPlayerCaptainOfFormationShip(base.TroopList[i].Formation))
					{
						return false;
					}
				}
				if (num > 1)
				{
					return false;
				}
			}
			return num == 1;
		}

		// Token: 0x040000C5 RID: 197
		private List<MissionOrderVM.ClassConfiguration> _classData;
	}
}
