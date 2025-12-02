using System;
using System.Collections.Generic;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000017 RID: 23
	public class ShipUpgradeSlotBaseVM : ViewModel
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000185 RID: 389 RVA: 0x00009894 File Offset: 0x00007A94
		// (remove) Token: 0x06000186 RID: 390 RVA: 0x000098C8 File Offset: 0x00007AC8
		public static event ShipUpgradeSlotBaseVM.ShipPieceSelectedDelegate OnShipPieceSelected;

		// Token: 0x06000187 RID: 391 RVA: 0x000098FC File Offset: 0x00007AFC
		public ShipUpgradeSlotBaseVM(Ship ship, TextObject slotName, string shipSlotTag, string slotTypeId, Action<ShipUpgradeSlotBaseVM> onSelected)
		{
			this._onSelected = onSelected;
			this.Ship = ship;
			this.ShipSlotTag = shipSlotTag;
			this.SlotTypeId = slotTypeId;
			this._nameText = slotName;
			this.AvailablePieces = new MBBindingList<ShipUpgradePieceBaseVM>();
			this.SlotHint = new HintViewModel();
			this.ClearSlotHint = new HintViewModel(new TextObject("{=pJgyBSz7}Clear Slot", null), null);
			this.IsChanged = false;
			this.RefreshValues();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009978 File Offset: 0x00007B78
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.AvailablePieces.ApplyActionOnAllItems(delegate(ShipUpgradePieceBaseVM p)
			{
				p.RefreshValues();
			});
			this.SlotName = this._nameText.ToString();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000099C8 File Offset: 0x00007BC8
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.AvailablePieces.ApplyActionOnAllItems(delegate(ShipUpgradePieceBaseVM p)
			{
				p.OnFinalize();
			});
			if (this.SelectedPiece != null && !this.AvailablePieces.Contains(this.SelectedPiece))
			{
				this.SelectedPiece.OnFinalize();
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00009A2C File Offset: 0x00007C2C
		public void Update()
		{
			bool isUnexamined = false;
			for (int i = 0; i < this.AvailablePieces.Count; i++)
			{
				this.AvailablePieces[i].Update();
				if (this.AvailablePieces[i].IsUnexamined)
				{
					isUnexamined = true;
				}
			}
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece != null)
			{
				selectedPiece.Update();
			}
			ShipUpgradePieceBaseVM selectedPiece2 = this.SelectedPiece;
			if (selectedPiece2 != null && selectedPiece2.IsUnexamined)
			{
				isUnexamined = true;
			}
			this.IsUnexamined = isUnexamined;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009AA5 File Offset: 0x00007CA5
		public virtual void ResetPieces()
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009AA8 File Offset: 0x00007CA8
		public void UpdateEnabledStatus(in PortActionInfo actionInfo)
		{
			this.CanTradeUpgrades = actionInfo.IsEnabled;
			this.SlotHint.HintText = ((this.SelectedPiece == null) ? actionInfo.Tooltip : null);
			if (this.CanTradeUpgrades && this.AvailablePieces.Count == 0 && this.SelectedPiece == null)
			{
				this.CanTradeUpgrades = false;
				this.SlotHint.HintText = new TextObject("{=s96ObCLT}There are no available upgrades for this slot", null);
			}
			if (!this.CanTradeUpgrades && this.IsSelected)
			{
				this.ExecuteDeselect();
			}
			if (TextObject.IsNullOrEmpty(this.SlotHint.HintText) && this.SelectedPiece == null)
			{
				this.SlotHint.HintText = new TextObject("{=!}" + this.SlotName, null);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009B68 File Offset: 0x00007D68
		protected virtual void OnPieceSelected(ShipUpgradePieceBaseVM piece)
		{
			this.SelectedPiece = piece;
			ShipUpgradeSlotBaseVM.ShipPieceSelectedDelegate onShipPieceSelected = ShipUpgradeSlotBaseVM.OnShipPieceSelected;
			if (onShipPieceSelected == null)
			{
				return;
			}
			onShipPieceSelected(this.Ship, this.ShipSlotTag, this.SlotTypeId, this.SelectedPiece);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00009B98 File Offset: 0x00007D98
		protected virtual bool GetIsChanged()
		{
			return false;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00009B9B File Offset: 0x00007D9B
		public void ExecuteClearSlot()
		{
			this.ExecuteInspectEnd();
			this.OnPieceSelected(null);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00009BAA File Offset: 0x00007DAA
		public void ExecuteSelect()
		{
			Action<ShipUpgradeSlotBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00009BBD File Offset: 0x00007DBD
		public void ExecuteDeselect()
		{
			Action<ShipUpgradeSlotBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(null);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00009BD0 File Offset: 0x00007DD0
		public void ExecuteInspectBegin()
		{
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece == null)
			{
				return;
			}
			selectedPiece.ExecuteInspectBegin();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00009BE2 File Offset: 0x00007DE2
		public void ExecuteInspectEnd()
		{
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece == null)
			{
				return;
			}
			selectedPiece.ExecuteInspectEnd();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00009BF4 File Offset: 0x00007DF4
		protected void UpdateAnyBetterPiecesAvailable()
		{
			int num = (int)((this.SelectedPiece != null) ? this.SelectedPiece.UpgradePieceTier : ((ShipUpgradePieceBaseVM.ShipUpgradePieceTier)(-1)));
			int num2 = -1;
			for (int i = 0; i < this.AvailablePieces.Count; i++)
			{
				ShipUpgradePieceBaseVM shipUpgradePieceBaseVM = this.AvailablePieces[i];
				if (!shipUpgradePieceBaseVM.IsDisabled)
				{
					num2 = MathF.Max((int)shipUpgradePieceBaseVM.UpgradePieceTier, num2);
				}
			}
			this.AnyBetterPiecesAvailable = (num2 > num);
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00009C5C File Offset: 0x00007E5C
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009C64 File Offset: 0x00007E64
		[DataSourceProperty]
		public bool CanTradeUpgrades
		{
			get
			{
				return this._canTradeUpgrades;
			}
			set
			{
				if (value != this._canTradeUpgrades)
				{
					this._canTradeUpgrades = value;
					base.OnPropertyChangedWithValue(value, "CanTradeUpgrades");
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009C82 File Offset: 0x00007E82
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00009C8A File Offset: 0x00007E8A
		[DataSourceProperty]
		public bool IsChanged
		{
			get
			{
				return this._isChanged;
			}
			set
			{
				if (value != this._isChanged)
				{
					this._isChanged = value;
					base.OnPropertyChangedWithValue(value, "IsChanged");
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00009CA8 File Offset: 0x00007EA8
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00009CB0 File Offset: 0x00007EB0
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00009CCE File Offset: 0x00007ECE
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00009CD6 File Offset: 0x00007ED6
		[DataSourceProperty]
		public bool HasSelectedPiece
		{
			get
			{
				return this._hasSelectedPiece;
			}
			set
			{
				if (value != this._hasSelectedPiece)
				{
					this._hasSelectedPiece = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedPiece");
					this.IsEmpty = !this._hasSelectedPiece;
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00009D03 File Offset: 0x00007F03
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00009D0B File Offset: 0x00007F0B
		[DataSourceProperty]
		public bool IsEmpty
		{
			get
			{
				return this._isEmpty;
			}
			set
			{
				if (value != this._isEmpty)
				{
					this._isEmpty = value;
					base.OnPropertyChangedWithValue(value, "IsEmpty");
					this.HasSelectedPiece = !this._isEmpty;
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00009D38 File Offset: 0x00007F38
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009D40 File Offset: 0x00007F40
		[DataSourceProperty]
		public bool IsUnexamined
		{
			get
			{
				return this._isUnexamined;
			}
			set
			{
				if (value != this._isUnexamined)
				{
					this._isUnexamined = value;
					base.OnPropertyChangedWithValue(value, "IsUnexamined");
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00009D5E File Offset: 0x00007F5E
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00009D66 File Offset: 0x00007F66
		[DataSourceProperty]
		public string SlotName
		{
			get
			{
				return this._slotName;
			}
			set
			{
				if (value != this._slotName)
				{
					this._slotName = value;
					base.OnPropertyChangedWithValue<string>(value, "SlotName");
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00009D89 File Offset: 0x00007F89
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00009D91 File Offset: 0x00007F91
		[DataSourceProperty]
		public string SlotTypeId
		{
			get
			{
				return this._slotTypeId;
			}
			set
			{
				if (value != this._slotTypeId)
				{
					this._slotTypeId = value;
					base.OnPropertyChangedWithValue<string>(value, "SlotTypeId");
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009DB4 File Offset: 0x00007FB4
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009DBC File Offset: 0x00007FBC
		[DataSourceProperty]
		public HintViewModel ClearSlotHint
		{
			get
			{
				return this._clearSlotHint;
			}
			set
			{
				if (value != this._clearSlotHint)
				{
					this._clearSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ClearSlotHint");
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009DDA File Offset: 0x00007FDA
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009DE2 File Offset: 0x00007FE2
		[DataSourceProperty]
		public HintViewModel SlotHint
		{
			get
			{
				return this._slotHint;
			}
			set
			{
				if (value != this._slotHint)
				{
					this._slotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "SlotHint");
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009E00 File Offset: 0x00008000
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00009E08 File Offset: 0x00008008
		[DataSourceProperty]
		public ShipUpgradePieceBaseVM SelectedPiece
		{
			get
			{
				return this._selectedPiece;
			}
			set
			{
				if (value != this._selectedPiece)
				{
					if (this._selectedPiece != null)
					{
						this._selectedPiece.IsSelected = false;
					}
					this._selectedPiece = value;
					base.OnPropertyChangedWithValue<ShipUpgradePieceBaseVM>(value, "SelectedPiece");
					if (this._selectedPiece != null)
					{
						this._selectedPiece.IsSelected = true;
					}
					this.HasSelectedPiece = (this._selectedPiece != null);
					this.IsChanged = this.GetIsChanged();
					this.UpdateAnyBetterPiecesAvailable();
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00009E7A File Offset: 0x0000807A
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00009E82 File Offset: 0x00008082
		[DataSourceProperty]
		public MBBindingList<ShipUpgradePieceBaseVM> AvailablePieces
		{
			get
			{
				return this._availablePieces;
			}
			set
			{
				if (value != this._availablePieces)
				{
					this._availablePieces = value;
					base.OnPropertyChangedWithValue<MBBindingList<ShipUpgradePieceBaseVM>>(value, "AvailablePieces");
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00009EA0 File Offset: 0x000080A0
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00009EA8 File Offset: 0x000080A8
		[DataSourceProperty]
		public bool AnyBetterPiecesAvailable
		{
			get
			{
				return this._anyBetterPiecesAvailable;
			}
			set
			{
				if (value != this._anyBetterPiecesAvailable)
				{
					this._anyBetterPiecesAvailable = value;
					base.OnPropertyChangedWithValue(value, "AnyBetterPiecesAvailable");
				}
			}
		}

		// Token: 0x04000096 RID: 150
		public readonly Ship Ship;

		// Token: 0x04000097 RID: 151
		public readonly string ShipSlotTag;

		// Token: 0x04000098 RID: 152
		private readonly TextObject _nameText;

		// Token: 0x04000099 RID: 153
		private readonly Action<ShipUpgradeSlotBaseVM> _onSelected;

		// Token: 0x0400009A RID: 154
		private bool _canTradeUpgrades;

		// Token: 0x0400009B RID: 155
		private bool _isChanged;

		// Token: 0x0400009C RID: 156
		private bool _isSelected;

		// Token: 0x0400009D RID: 157
		private bool _hasSelectedPiece;

		// Token: 0x0400009E RID: 158
		private bool _isEmpty = true;

		// Token: 0x0400009F RID: 159
		private bool _isUnexamined;

		// Token: 0x040000A0 RID: 160
		private HintViewModel _clearSlotHint;

		// Token: 0x040000A1 RID: 161
		private string _slotName;

		// Token: 0x040000A2 RID: 162
		private string _slotTypeId;

		// Token: 0x040000A3 RID: 163
		private HintViewModel _slotHint;

		// Token: 0x040000A4 RID: 164
		private ShipUpgradePieceBaseVM _selectedPiece;

		// Token: 0x040000A5 RID: 165
		private MBBindingList<ShipUpgradePieceBaseVM> _availablePieces;

		// Token: 0x040000A6 RID: 166
		private bool _anyBetterPiecesAvailable;

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600045E RID: 1118
		public delegate void ShipPieceSelectedDelegate(Ship ship, string shipSlotTag, string slotTypeId, ShipUpgradePieceBaseVM pieceVM);

		// Token: 0x02000051 RID: 81
		protected class UpgradePieceComparer : IComparer<ShipUpgradePieceBaseVM>
		{
			// Token: 0x06000461 RID: 1121 RVA: 0x00013C90 File Offset: 0x00011E90
			public int Compare(ShipUpgradePieceBaseVM x, ShipUpgradePieceBaseVM y)
			{
				int num = x.UpgradePieceTier.CompareTo(y.UpgradePieceTier);
				if (num != 0)
				{
					return num;
				}
				return this.ResolveEquality(x, y);
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x00013CCA File Offset: 0x00011ECA
			private int ResolveEquality(ShipUpgradePieceBaseVM x, ShipUpgradePieceBaseVM y)
			{
				return x.Name.CompareTo(y.Name);
			}
		}
	}
}
