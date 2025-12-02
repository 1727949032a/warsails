using System;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000017 RID: 23
	public class NavalCustomBattleShipSelectionPopUpVM : ViewModel
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00005B0C File Offset: 0x00003D0C
		public NavalCustomBattleShipSelectionPopUpVM()
		{
			MBBindingList<NavalCustomBattleShipHullItemVM> mbbindingList = new MBBindingList<NavalCustomBattleShipHullItemVM>();
			mbbindingList.Add(new NavalCustomBattleShipHullItemVM(new TextObject("{=koX9okuG}None", null), new TextObject("{=fNyb979i}Must have at least one ship", null), new Action<NavalCustomBattleShipHullItemVM>(this.OnShipHullSelected)));
			this.Items = mbbindingList;
			foreach (ShipHull shipHull in NavalCustomBattleData.ShipHulls)
			{
				this.Items.Add(new NavalCustomBattleShipHullItemVM(shipHull, new Action<NavalCustomBattleShipHullItemVM>(this.OnShipHullSelected)));
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005BAC File Offset: 0x00003DAC
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.CloseInputKey.OnFinalize();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public void OpenPopUp(string title, ShipHull selectedItem, bool canSelectEmpty, Action<ShipHull> onConfirm)
		{
			this.Title = title;
			this.IsOpen = true;
			this._onConfirm = onConfirm;
			this.Items.ApplyActionOnAllItems(delegate(NavalCustomBattleShipHullItemVM item)
			{
				item.IsSelected = (item.ShipHull == selectedItem);
				item.IsDisabled = (item.ShipHull == null && !canSelectEmpty);
			});
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005C0E File Offset: 0x00003E0E
		public void ExecuteClose()
		{
			this.IsOpen = false;
			this._onConfirm = null;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005C1E File Offset: 0x00003E1E
		private void OnShipHullSelected(NavalCustomBattleShipHullItemVM item)
		{
			Action<ShipHull> onConfirm = this._onConfirm;
			if (onConfirm != null)
			{
				onConfirm((item != null) ? item.ShipHull : null);
			}
			this.IsOpen = false;
			this._onConfirm = null;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005C4B File Offset: 0x00003E4B
		public void SetCloseInputKey(HotKey hotkey)
		{
			this.CloseInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005C5A File Offset: 0x00003E5A
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00005C62 File Offset: 0x00003E62
		[DataSourceProperty]
		public InputKeyItemVM CloseInputKey
		{
			get
			{
				return this._closeInputKey;
			}
			set
			{
				if (value != this._closeInputKey)
				{
					this._closeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CloseInputKey");
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005C80 File Offset: 0x00003E80
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00005C88 File Offset: 0x00003E88
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleShipHullItemVM> Items
		{
			get
			{
				return this._items;
			}
			set
			{
				if (value != this._items)
				{
					this._items = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleShipHullItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005CA6 File Offset: 0x00003EA6
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00005CAE File Offset: 0x00003EAE
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005CD1 File Offset: 0x00003ED1
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005CD9 File Offset: 0x00003ED9
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				if (value != this._doneLbl)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00005CFC File Offset: 0x00003EFC
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005D04 File Offset: 0x00003F04
		[DataSourceProperty]
		public string CancelLbl
		{
			get
			{
				return this._cancelLbl;
			}
			set
			{
				if (value != this._cancelLbl)
				{
					this._cancelLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelLbl");
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00005D27 File Offset: 0x00003F27
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00005D2F File Offset: 0x00003F2F
		[DataSourceProperty]
		public bool IsOpen
		{
			get
			{
				return this._isOpen;
			}
			set
			{
				if (value != this._isOpen)
				{
					this._isOpen = value;
					base.OnPropertyChangedWithValue(value, "IsOpen");
				}
			}
		}

		// Token: 0x04000075 RID: 117
		private Action<ShipHull> _onConfirm;

		// Token: 0x04000076 RID: 118
		private InputKeyItemVM _closeInputKey;

		// Token: 0x04000077 RID: 119
		private MBBindingList<NavalCustomBattleShipHullItemVM> _items;

		// Token: 0x04000078 RID: 120
		private string _title;

		// Token: 0x04000079 RID: 121
		private string _doneLbl;

		// Token: 0x0400007A RID: 122
		private string _cancelLbl;

		// Token: 0x0400007B RID: 123
		private bool _isOpen;
	}
}
