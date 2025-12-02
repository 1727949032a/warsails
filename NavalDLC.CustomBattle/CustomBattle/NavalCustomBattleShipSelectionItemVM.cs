using System;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000016 RID: 22
	public class NavalCustomBattleShipSelectionItemVM : ViewModel
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x0000588E File Offset: 0x00003A8E
		public NavalCustomBattleShipSelectionItemVM(bool isPlayerSide, NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp, Action onShipSelectedOrUpgraded, Action<NavalCustomBattleShipItemVM> onShipFocused)
		{
			this._isPlayerSide = isPlayerSide;
			this._shipSelectionPopUp = shipSelectionPopUp;
			this._onShipSelectedOrUpgraded = onShipSelectedOrUpgraded;
			this._onShipFocused = onShipFocused;
			this.ClearShipHint = new HintViewModel(new TextObject("{=On45SbIp}Clear ship", null), null);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000058CA File Offset: 0x00003ACA
		public override void RefreshValues()
		{
			base.RefreshValues();
			NavalCustomBattleShipItemVM selectedItem = this.SelectedItem;
			if (selectedItem != null)
			{
				selectedItem.RefreshValues();
			}
			InputKeyItemVM cycleTierInputKey = this.CycleTierInputKey;
			if (cycleTierInputKey == null)
			{
				return;
			}
			cycleTierInputKey.RefreshValues();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000058F4 File Offset: 0x00003AF4
		public void SetHull(ShipHull shipHull)
		{
			if (shipHull == null)
			{
				this.SelectedItem = null;
			}
			else
			{
				NavalCustomBattleShipItemVM selectedItem = this.SelectedItem;
				if (shipHull != ((selectedItem != null) ? selectedItem.ShipHull : null))
				{
					this.SelectedItem = new NavalCustomBattleShipItemVM(shipHull, this._isPlayerSide, this._onShipSelectedOrUpgraded);
				}
			}
			Action onShipSelectedOrUpgraded = this._onShipSelectedOrUpgraded;
			if (onShipSelectedOrUpgraded == null)
			{
				return;
			}
			onShipSelectedOrUpgraded();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000594A File Offset: 0x00003B4A
		public void ExecuteClearShip()
		{
			this.OnConfirm(null);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005954 File Offset: 0x00003B54
		public void ExecuteOpenPopUp()
		{
			bool canSelectEmpty = !this.HasSelectedItem || this.CanBecomeEmpty;
			NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp = this._shipSelectionPopUp;
			string title = new TextObject("{=QVlyuUu6}Select Ship", null).ToString();
			NavalCustomBattleShipItemVM selectedItem = this.SelectedItem;
			shipSelectionPopUp.OpenPopUp(title, (selectedItem != null) ? selectedItem.ShipHull : null, canSelectEmpty, new Action<ShipHull>(this.OnConfirm));
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000059AD File Offset: 0x00003BAD
		public void ExecuteHoverBegin()
		{
			this.IsHovered = true;
			Action<NavalCustomBattleShipItemVM> onShipFocused = this._onShipFocused;
			if (onShipFocused == null)
			{
				return;
			}
			onShipFocused(this.SelectedItem);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000059CC File Offset: 0x00003BCC
		public void ExecuteHoverEnd()
		{
			this.IsHovered = false;
			Action<NavalCustomBattleShipItemVM> onShipFocused = this._onShipFocused;
			if (onShipFocused == null)
			{
				return;
			}
			onShipFocused(null);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000059E6 File Offset: 0x00003BE6
		private void OnConfirm(ShipHull selectedHull)
		{
			this.SetHull(selectedHull);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000059EF File Offset: 0x00003BEF
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM cycleTierInputKey = this.CycleTierInputKey;
			if (cycleTierInputKey == null)
			{
				return;
			}
			cycleTierInputKey.OnFinalize();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005A07 File Offset: 0x00003C07
		public void SetCycleTierInputKey(HotKey hotkey)
		{
			this.CycleTierInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00005A16 File Offset: 0x00003C16
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00005A1E File Offset: 0x00003C1E
		public InputKeyItemVM CycleTierInputKey
		{
			get
			{
				return this._cycleTierInputKey;
			}
			set
			{
				if (value != this._cycleTierInputKey)
				{
					this._cycleTierInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CycleTierInputKey");
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00005A3C File Offset: 0x00003C3C
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00005A44 File Offset: 0x00003C44
		[DataSourceProperty]
		public bool IsHovered
		{
			get
			{
				return this._isHovered;
			}
			set
			{
				if (value != this._isHovered)
				{
					this._isHovered = value;
					base.OnPropertyChangedWithValue(value, "IsHovered");
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00005A62 File Offset: 0x00003C62
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00005A6A File Offset: 0x00003C6A
		[DataSourceProperty]
		public bool HasSelectedItem
		{
			get
			{
				return this._hasSelectedItem;
			}
			set
			{
				if (value != this._hasSelectedItem)
				{
					this._hasSelectedItem = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedItem");
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00005A88 File Offset: 0x00003C88
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00005A90 File Offset: 0x00003C90
		[DataSourceProperty]
		public bool CanBecomeEmpty
		{
			get
			{
				return this._canBecomeEmpty;
			}
			set
			{
				if (value != this._canBecomeEmpty)
				{
					this._canBecomeEmpty = value;
					base.OnPropertyChangedWithValue(value, "CanBecomeEmpty");
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00005AAE File Offset: 0x00003CAE
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00005AB6 File Offset: 0x00003CB6
		[DataSourceProperty]
		public NavalCustomBattleShipItemVM SelectedItem
		{
			get
			{
				return this._selectedItem;
			}
			set
			{
				if (value != this._selectedItem)
				{
					this._selectedItem = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleShipItemVM>(value, "SelectedItem");
					this.HasSelectedItem = (this._selectedItem != null);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00005AE3 File Offset: 0x00003CE3
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00005AEB File Offset: 0x00003CEB
		[DataSourceProperty]
		public HintViewModel ClearShipHint
		{
			get
			{
				return this._clearShipHint;
			}
			set
			{
				if (value != this._clearShipHint)
				{
					this._clearShipHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ClearShipHint");
				}
			}
		}

		// Token: 0x0400006B RID: 107
		private readonly bool _isPlayerSide;

		// Token: 0x0400006C RID: 108
		private readonly NavalCustomBattleShipSelectionPopUpVM _shipSelectionPopUp;

		// Token: 0x0400006D RID: 109
		private readonly Action _onShipSelectedOrUpgraded;

		// Token: 0x0400006E RID: 110
		private readonly Action<NavalCustomBattleShipItemVM> _onShipFocused;

		// Token: 0x0400006F RID: 111
		private InputKeyItemVM _cycleTierInputKey;

		// Token: 0x04000070 RID: 112
		private bool _isHovered;

		// Token: 0x04000071 RID: 113
		private bool _hasSelectedItem;

		// Token: 0x04000072 RID: 114
		private bool _canBecomeEmpty;

		// Token: 0x04000073 RID: 115
		private NavalCustomBattleShipItemVM _selectedItem;

		// Token: 0x04000074 RID: 116
		private HintViewModel _clearShipHint;
	}
}
