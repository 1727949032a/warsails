using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000019 RID: 25
	public class NavalCustomBattleTroopTypeSelectionPopUpVM : ViewModel
	{
		// Token: 0x0600012E RID: 302 RVA: 0x000064DC File Offset: 0x000046DC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.DoneLbl = GameTexts.FindText("str_done", null).ToString();
			this.CancelLbl = GameTexts.FindText("str_cancel", null).ToString();
			this.SelectAllLbl = GameTexts.FindText("str_custom_battle_select_all", null).ToString();
			this.BackToDefaultLbl = GameTexts.FindText("str_custom_battle_back_to_default", null).ToString();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006547 File Offset: 0x00004747
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.DoneInputKey.OnFinalize();
			this.CancelInputKey.OnFinalize();
			this.ResetInputKey.OnFinalize();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00006570 File Offset: 0x00004770
		public void OpenPopUp(string title, MBBindingList<NavalCustomBattleTroopTypeVM> troops)
		{
			this._itemSelectionsBackUp = new List<bool>();
			foreach (NavalCustomBattleTroopTypeVM navalCustomBattleTroopTypeVM in troops)
			{
				this._itemSelectionsBackUp.Add(navalCustomBattleTroopTypeVM.IsSelected);
			}
			this._selectedItemCount = troops.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
			this.Title = title;
			this.Items = troops;
			this.IsOpen = true;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006610 File Offset: 0x00004810
		public void OnItemSelectionToggled(NavalCustomBattleTroopTypeVM item)
		{
			if (this._selectedItemCount > 1 || !item.IsSelected)
			{
				item.IsSelected = !item.IsSelected;
				this._selectedItemCount += (item.IsSelected ? 1 : -1);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000665C File Offset: 0x0000485C
		public void ExecuteSelectAll()
		{
			this.Items.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.IsSelected = true;
			});
			this._selectedItemCount = this.Items.Count;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000669C File Offset: 0x0000489C
		public void ExecuteBackToDefault()
		{
			this.Items.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.IsSelected = x.IsDefault;
			});
			this._selectedItemCount = this.Items.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006703 File Offset: 0x00004903
		public void ExecuteCancel()
		{
			this.ExecuteReset();
			Action onPopUpClosed = this.OnPopUpClosed;
			if (onPopUpClosed != null)
			{
				onPopUpClosed();
			}
			this.IsOpen = false;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006723 File Offset: 0x00004923
		public void ExecuteDone()
		{
			this.IsOpen = false;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000672C File Offset: 0x0000492C
		public void ExecuteReset()
		{
			int count = this._itemSelectionsBackUp.Count;
			if (count != this.Items.Count)
			{
				Debug.FailedAssert("Backup troop count does not match with the actual troop count.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleTroopTypeSelectionPopUpVM.cs", "ExecuteReset", 99);
				return;
			}
			for (int i = 0; i < count; i++)
			{
				this.Items[i].IsSelected = this._itemSelectionsBackUp[i];
			}
			this._selectedItemCount = this.Items.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000067C3 File Offset: 0x000049C3
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000067D2 File Offset: 0x000049D2
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000067E1 File Offset: 0x000049E1
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000067F0 File Offset: 0x000049F0
		// (set) Token: 0x0600013B RID: 315 RVA: 0x000067F8 File Offset: 0x000049F8
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00006816 File Offset: 0x00004A16
		// (set) Token: 0x0600013D RID: 317 RVA: 0x0000681E File Offset: 0x00004A1E
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000683C File Offset: 0x00004A3C
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00006844 File Offset: 0x00004A44
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00006862 File Offset: 0x00004A62
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000686A File Offset: 0x00004A6A
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleTroopTypeVM> Items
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
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleTroopTypeVM>>(value, "Items");
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00006888 File Offset: 0x00004A88
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00006890 File Offset: 0x00004A90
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000068B3 File Offset: 0x00004AB3
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000068BB File Offset: 0x00004ABB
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000068DE File Offset: 0x00004ADE
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000068E6 File Offset: 0x00004AE6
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00006909 File Offset: 0x00004B09
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00006911 File Offset: 0x00004B11
		[DataSourceProperty]
		public string SelectAllLbl
		{
			get
			{
				return this._selectAllLbl;
			}
			set
			{
				if (value != this._selectAllLbl)
				{
					this._selectAllLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectAllLbl");
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00006934 File Offset: 0x00004B34
		// (set) Token: 0x0600014B RID: 331 RVA: 0x0000693C File Offset: 0x00004B3C
		[DataSourceProperty]
		public string BackToDefaultLbl
		{
			get
			{
				return this._backToDefaultLbl;
			}
			set
			{
				if (value != this._backToDefaultLbl)
				{
					this._backToDefaultLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "BackToDefaultLbl");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000695F File Offset: 0x00004B5F
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00006967 File Offset: 0x00004B67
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

		// Token: 0x0400008A RID: 138
		public Action OnPopUpClosed;

		// Token: 0x0400008B RID: 139
		private List<bool> _itemSelectionsBackUp;

		// Token: 0x0400008C RID: 140
		private int _selectedItemCount;

		// Token: 0x0400008D RID: 141
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400008E RID: 142
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400008F RID: 143
		private InputKeyItemVM _resetInputKey;

		// Token: 0x04000090 RID: 144
		private MBBindingList<NavalCustomBattleTroopTypeVM> _items;

		// Token: 0x04000091 RID: 145
		private string _title;

		// Token: 0x04000092 RID: 146
		private string _doneLbl;

		// Token: 0x04000093 RID: 147
		private string _cancelLbl;

		// Token: 0x04000094 RID: 148
		private string _selectAllLbl;

		// Token: 0x04000095 RID: 149
		private string _backToDefaultLbl;

		// Token: 0x04000096 RID: 150
		private bool _isOpen;
	}
}
