using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000015 RID: 21
	public class NavalCustomBattleShipSelectionGroupVM : ViewModel
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00005568 File Offset: 0x00003768
		public NavalCustomBattleShipSelectionGroupVM(bool isPlayerSide, NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp, Action onShipSelectedOrUpgraded, Action<NavalCustomBattleShipItemVM> onShipFocused)
		{
			this._onShipSelectedOrUpgraded = onShipSelectedOrUpgraded;
			this.ShipSelectionItems = new MBBindingList<NavalCustomBattleShipSelectionItemVM>();
			for (int i = 0; i < 8; i++)
			{
				this.ShipSelectionItems.Add(new NavalCustomBattleShipSelectionItemVM(isPlayerSide, shipSelectionPopUp, new Action(this.OnShipSelectedOrUpgraded), onShipFocused));
			}
			this.ShipSelectionItems[0].SelectedItem = new NavalCustomBattleShipItemVM(NavalCustomBattleData.ShipHulls.ElementAt(0), isPlayerSide, new Action(this.OnShipSelectedOrUpgraded));
			this.UpdateCanShipsBecomeEmpty();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000055ED File Offset: 0x000037ED
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005620 File Offset: 0x00003820
		public void ExecuteRandomize(int targetDeckSize)
		{
			List<ShipHull> source = new List<ShipHull>();
			int num = int.MaxValue;
			for (int i = 0; i < 20; i++)
			{
				int num2;
				List<ShipHull> list = this.CreateRandomFleet(targetDeckSize, out num2);
				int num3 = Math.Abs(targetDeckSize - num2);
				if (num3 < num)
				{
					num = num3;
					source = list;
					if (num3 == 0)
					{
						break;
					}
				}
			}
			for (int j = 0; j < this.ShipSelectionItems.Count; j++)
			{
				this.ShipSelectionItems[j].SetHull(source.ElementAtOrDefault(j));
				NavalCustomBattleShipItemVM selectedItem = this.ShipSelectionItems[j].SelectedItem;
				if (selectedItem != null)
				{
					selectedItem.RandomizeUpgrades();
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000056BC File Offset: 0x000038BC
		private List<ShipHull> CreateRandomFleet(int targetDeckSize, out int deckSize)
		{
			List<ShipHull> list = new List<ShipHull>();
			deckSize = 0;
			for (int i = 0; i < this.ShipSelectionItems.Count; i++)
			{
				ShipHull randomElementInefficiently = Extensions.GetRandomElementInefficiently<ShipHull>(NavalCustomBattleData.ShipHulls);
				list.Add(randomElementInefficiently);
				deckSize += randomElementInefficiently.MainDeckCrewCapacity;
				if (deckSize >= targetDeckSize)
				{
					break;
				}
			}
			return list;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000570C File Offset: 0x0000390C
		public List<IShipOrigin> GetSelectedShips()
		{
			List<IShipOrigin> list = new List<IShipOrigin>();
			foreach (NavalCustomBattleShipSelectionItemVM navalCustomBattleShipSelectionItemVM in this.ShipSelectionItems)
			{
				if (navalCustomBattleShipSelectionItemVM.HasSelectedItem)
				{
					list.Add(navalCustomBattleShipSelectionItemVM.SelectedItem.Ship);
				}
			}
			return list;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005774 File Offset: 0x00003974
		private void OnShipSelectedOrUpgraded()
		{
			Action onShipSelectedOrUpgraded = this._onShipSelectedOrUpgraded;
			if (onShipSelectedOrUpgraded != null)
			{
				onShipSelectedOrUpgraded();
			}
			this.UpdateCanShipsBecomeEmpty();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005790 File Offset: 0x00003990
		private void UpdateCanShipsBecomeEmpty()
		{
			int totalSelectedItemCount = this.ShipSelectionItems.Count((NavalCustomBattleShipSelectionItemVM x) => x.HasSelectedItem);
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.CanBecomeEmpty = (x.HasSelectedItem && totalSelectedItemCount > 1);
			});
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000057EA File Offset: 0x000039EA
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.OnFinalize();
			});
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000581C File Offset: 0x00003A1C
		public void SetCycleTierInputKey(HotKey hotkey)
		{
			foreach (NavalCustomBattleShipSelectionItemVM navalCustomBattleShipSelectionItemVM in this.ShipSelectionItems)
			{
				navalCustomBattleShipSelectionItemVM.SetCycleTierInputKey(hotkey);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00005868 File Offset: 0x00003A68
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00005870 File Offset: 0x00003A70
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleShipSelectionItemVM> ShipSelectionItems
		{
			get
			{
				return this._shipSelectionItems;
			}
			set
			{
				if (value != this._shipSelectionItems)
				{
					this._shipSelectionItems = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleShipSelectionItemVM>>(value, "ShipSelectionItems");
				}
			}
		}

		// Token: 0x04000069 RID: 105
		private readonly Action _onShipSelectedOrUpgraded;

		// Token: 0x0400006A RID: 106
		private MBBindingList<NavalCustomBattleShipSelectionItemVM> _shipSelectionItems;
	}
}
