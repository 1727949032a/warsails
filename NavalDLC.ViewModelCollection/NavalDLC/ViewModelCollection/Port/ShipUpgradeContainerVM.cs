using System;
using System.Collections.Generic;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000014 RID: 20
	public class ShipUpgradeContainerVM : ViewModel
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00008F8C File Offset: 0x0000718C
		public ShipUpgradeContainerVM(ShipItemVM ship)
		{
			this.Ship = ship;
			this.UpgradeSlots = new MBBindingList<ShipUpgradeSlotBaseVM>();
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in this.Ship.Ship.ShipHull.AvailableSlots)
			{
				this.UpgradeSlots.Add(new ShipUpgradeSlotVM(this.Ship.Ship, keyValuePair.Value.GetSlotTypeName(), keyValuePair.Key, keyValuePair.Value.TypeId, new Action<ShipUpgradeSlotBaseVM>(this.OnSlotSelectedAux)));
			}
			if (this.Ship.Ship.CanEquipFigurehead)
			{
				this.UpgradeSlots.Add(new ShipFigureheadSlotVM(this.Ship.Ship, new TextObject("{=YLbBHN0Z}Figurehead", null), "figurehead", "figurehead", new Action<ShipUpgradeSlotBaseVM>(this.OnSlotSelectedAux)));
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00009094 File Offset: 0x00007294
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM us)
			{
				us.RefreshValues();
			});
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000090C6 File Offset: 0x000072C6
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM us)
			{
				us.OnFinalize();
			});
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000090F8 File Offset: 0x000072F8
		public void ResetUpgradePieces()
		{
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM s)
			{
				s.ResetPieces();
			});
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009124 File Offset: 0x00007324
		public void UpdateEnabledStatus(in PortActionInfo actionInfo)
		{
			this.CanTradeUpgrades = actionInfo.IsEnabled;
			for (int i = 0; i < this.UpgradeSlots.Count; i++)
			{
				this.UpgradeSlots[i].UpdateEnabledStatus(actionInfo);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009168 File Offset: 0x00007368
		private void OnSlotSelectedAux(ShipUpgradeSlotBaseVM slot)
		{
			if (this.SelectedSlot != null && this.SelectedSlot == slot)
			{
				this.SelectedSlot = null;
				ShipUpgradeContainerVM.ShipSlotSelectedDelegate onSlotSelected = ShipUpgradeContainerVM.OnSlotSelected;
				if (onSlotSelected == null)
				{
					return;
				}
				onSlotSelected(this.SelectedSlot);
				return;
			}
			else
			{
				if (slot != null && slot.AvailablePieces.Count == 0 && !slot.HasSelectedPiece)
				{
					return;
				}
				this.SelectedSlot = slot;
				ShipUpgradeContainerVM.ShipSlotSelectedDelegate onSlotSelected2 = ShipUpgradeContainerVM.OnSlotSelected;
				if (onSlotSelected2 == null)
				{
					return;
				}
				onSlotSelected2(this.SelectedSlot);
				return;
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000091D8 File Offset: 0x000073D8
		public void ExecuteClearSelection()
		{
			ShipUpgradeSlotBaseVM selectedSlot = this.SelectedSlot;
			if (selectedSlot == null)
			{
				return;
			}
			selectedSlot.ExecuteDeselect();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000091EC File Offset: 0x000073EC
		public void Update()
		{
			for (int i = 0; i < this.UpgradeSlots.Count; i++)
			{
				this.UpgradeSlots[i].Update();
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00009220 File Offset: 0x00007420
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00009228 File Offset: 0x00007428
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00009246 File Offset: 0x00007446
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000924E File Offset: 0x0000744E
		[DataSourceProperty]
		public bool HasSelectedSlot
		{
			get
			{
				return this._hasSelectedSlot;
			}
			set
			{
				if (value != this._hasSelectedSlot)
				{
					this._hasSelectedSlot = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedSlot");
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000926C File Offset: 0x0000746C
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00009274 File Offset: 0x00007474
		[DataSourceProperty]
		public ShipItemVM Ship
		{
			get
			{
				return this._ship;
			}
			set
			{
				if (value != this._ship)
				{
					this._ship = value;
					base.OnPropertyChangedWithValue<ShipItemVM>(value, "Ship");
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00009292 File Offset: 0x00007492
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000929C File Offset: 0x0000749C
		[DataSourceProperty]
		public ShipUpgradeSlotBaseVM SelectedSlot
		{
			get
			{
				return this._selectedSlot;
			}
			set
			{
				if (value != this._selectedSlot)
				{
					if (this._selectedSlot != null)
					{
						this._selectedSlot.IsSelected = false;
					}
					this._selectedSlot = value;
					base.OnPropertyChangedWithValue<ShipUpgradeSlotBaseVM>(value, "SelectedSlot");
					if (this._selectedSlot != null)
					{
						this._selectedSlot.IsSelected = true;
					}
					this.HasSelectedSlot = (this._selectedSlot != null);
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000092FC File Offset: 0x000074FC
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00009304 File Offset: 0x00007504
		[DataSourceProperty]
		public MBBindingList<ShipUpgradeSlotBaseVM> UpgradeSlots
		{
			get
			{
				return this._upgradeSlots;
			}
			set
			{
				if (value != this._upgradeSlots)
				{
					this._upgradeSlots = value;
					base.OnPropertyChangedWithValue<MBBindingList<ShipUpgradeSlotBaseVM>>(value, "UpgradeSlots");
				}
			}
		}

		// Token: 0x0400007D RID: 125
		public static ShipUpgradeContainerVM.ShipSlotSelectedDelegate OnSlotSelected;

		// Token: 0x0400007E RID: 126
		private bool _canTradeUpgrades;

		// Token: 0x0400007F RID: 127
		private bool _hasSelectedSlot;

		// Token: 0x04000080 RID: 128
		private ShipItemVM _ship;

		// Token: 0x04000081 RID: 129
		private ShipUpgradeSlotBaseVM _selectedSlot;

		// Token: 0x04000082 RID: 130
		private MBBindingList<ShipUpgradeSlotBaseVM> _upgradeSlots;

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000455 RID: 1109
		public delegate void ShipSlotSelectedDelegate(ShipUpgradeSlotBaseVM slot);
	}
}
