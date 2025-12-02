using System;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000015 RID: 21
	public class ShipUpgradePieceBaseVM : ViewModel
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600015D RID: 349 RVA: 0x00009324 File Offset: 0x00007524
		// (remove) Token: 0x0600015E RID: 350 RVA: 0x00009358 File Offset: 0x00007558
		public static event Action<ShipUpgradePieceBaseVM> OnInspected;

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000938B File Offset: 0x0000758B
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00009394 File Offset: 0x00007594
		public ShipUpgradePieceBaseVM.ShipUpgradePieceTier UpgradePieceTier
		{
			get
			{
				return this._upgradePieceTier;
			}
			set
			{
				if (this._upgradePieceTier != value)
				{
					this._upgradePieceTier = value;
					this.IsBronzeTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Bronze);
					this.IsSilverTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Silver);
					this.IsGoldTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Gold);
					this.IsDiamondTier = (this._upgradePieceTier == ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Diamond);
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000093ED File Offset: 0x000075ED
		public ShipUpgradePieceBaseVM(Action<ShipUpgradePieceBaseVM> onSelected)
		{
			this._onSelected = onSelected;
			this.Properties = new MBBindingList<StringPairItemVM>();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00009418 File Offset: 0x00007618
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Properties.Clear();
			PropertyBasedTooltipVM properties = this.GetProperties();
			if (properties != null)
			{
				for (int i = 0; i < properties.TooltipPropertyList.Count; i++)
				{
					TooltipProperty tooltipProperty = properties.TooltipPropertyList[i];
					if (tooltipProperty.PropertyModifier != 4096)
					{
						this.Properties.Add(new StringPairItemVM(tooltipProperty.DefinitionLabel, tooltipProperty.ValueLabel, null));
					}
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000948D File Offset: 0x0000768D
		protected virtual PropertyBasedTooltipVM GetProperties()
		{
			return null;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00009490 File Offset: 0x00007690
		public void ExecuteSelect()
		{
			Action<ShipUpgradePieceBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000094A3 File Offset: 0x000076A3
		public virtual void ExecuteInspectBegin()
		{
			Action<ShipUpgradePieceBaseVM> onInspected = ShipUpgradePieceBaseVM.OnInspected;
			if (onInspected == null)
			{
				return;
			}
			onInspected(this);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000094B5 File Offset: 0x000076B5
		public virtual void ExecuteInspectEnd()
		{
			Action<ShipUpgradePieceBaseVM> onInspected = ShipUpgradePieceBaseVM.OnInspected;
			if (onInspected == null)
			{
				return;
			}
			onInspected(null);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000094C7 File Offset: 0x000076C7
		public virtual void Update()
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000094C9 File Offset: 0x000076C9
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000094D1 File Offset: 0x000076D1
		[DataSourceProperty]
		public string Identifier
		{
			get
			{
				return this._identifier;
			}
			set
			{
				if (value != this._identifier)
				{
					this._identifier = value;
					base.OnPropertyChangedWithValue<string>(value, "Identifier");
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000094F4 File Offset: 0x000076F4
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000094FC File Offset: 0x000076FC
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000951F File Offset: 0x0000771F
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00009527 File Offset: 0x00007727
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00009545 File Offset: 0x00007745
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000954D File Offset: 0x0000774D
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000956B File Offset: 0x0000776B
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00009573 File Offset: 0x00007773
		[DataSourceProperty]
		public bool IsInspected
		{
			get
			{
				return this._isInspected;
			}
			set
			{
				if (value != this._isInspected)
				{
					this._isInspected = value;
					base.OnPropertyChangedWithValue(value, "IsInspected");
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00009591 File Offset: 0x00007791
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009599 File Offset: 0x00007799
		[DataSourceProperty]
		public bool IsDiamondTier
		{
			get
			{
				return this._isDiamondTier;
			}
			set
			{
				if (value != this._isDiamondTier)
				{
					this._isDiamondTier = value;
					base.OnPropertyChangedWithValue(value, "IsDiamondTier");
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000095B7 File Offset: 0x000077B7
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000095BF File Offset: 0x000077BF
		[DataSourceProperty]
		public bool IsBronzeTier
		{
			get
			{
				return this._isBronzeTier;
			}
			set
			{
				if (value != this._isBronzeTier)
				{
					this._isBronzeTier = value;
					base.OnPropertyChangedWithValue(value, "IsBronzeTier");
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000095DD File Offset: 0x000077DD
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000095E5 File Offset: 0x000077E5
		[DataSourceProperty]
		public bool IsSilverTier
		{
			get
			{
				return this._isSilverTier;
			}
			set
			{
				if (value != this._isSilverTier)
				{
					this._isSilverTier = value;
					base.OnPropertyChangedWithValue(value, "IsSilverTier");
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009603 File Offset: 0x00007803
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000960B File Offset: 0x0000780B
		[DataSourceProperty]
		public bool IsGoldTier
		{
			get
			{
				return this._isGoldTier;
			}
			set
			{
				if (value != this._isGoldTier)
				{
					this._isGoldTier = value;
					base.OnPropertyChangedWithValue(value, "IsGoldTier");
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00009629 File Offset: 0x00007829
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00009631 File Offset: 0x00007831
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000964F File Offset: 0x0000784F
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009657 File Offset: 0x00007857
		[DataSourceProperty]
		public MBBindingList<StringPairItemVM> Properties
		{
			get
			{
				return this._properties;
			}
			set
			{
				if (value != this._properties)
				{
					this._properties = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringPairItemVM>>(value, "Properties");
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009675 File Offset: 0x00007875
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000967D File Offset: 0x0000787D
		[DataSourceProperty]
		public int Price
		{
			get
			{
				return this._price;
			}
			set
			{
				if (value != this._price)
				{
					this._price = value;
					base.OnPropertyChangedWithValue(value, "Price");
				}
			}
		}

		// Token: 0x04000084 RID: 132
		public Action<ShipUpgradePieceBaseVM> _onSelected;

		// Token: 0x04000085 RID: 133
		private ShipUpgradePieceBaseVM.ShipUpgradePieceTier _upgradePieceTier = ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Bronze;

		// Token: 0x04000086 RID: 134
		private string _identifier;

		// Token: 0x04000087 RID: 135
		private string _name;

		// Token: 0x04000088 RID: 136
		private bool _isSelected;

		// Token: 0x04000089 RID: 137
		private bool _isDisabled;

		// Token: 0x0400008A RID: 138
		private bool _isInspected;

		// Token: 0x0400008B RID: 139
		private bool _isBronzeTier = true;

		// Token: 0x0400008C RID: 140
		private bool _isSilverTier;

		// Token: 0x0400008D RID: 141
		private bool _isGoldTier;

		// Token: 0x0400008E RID: 142
		private bool _isDiamondTier;

		// Token: 0x0400008F RID: 143
		private bool _isUnexamined;

		// Token: 0x04000090 RID: 144
		private int _price;

		// Token: 0x04000091 RID: 145
		private MBBindingList<StringPairItemVM> _properties;

		// Token: 0x0200004F RID: 79
		public enum ShipUpgradePieceTier
		{
			// Token: 0x040001BE RID: 446
			Bronze = 1,
			// Token: 0x040001BF RID: 447
			Silver,
			// Token: 0x040001C0 RID: 448
			Gold,
			// Token: 0x040001C1 RID: 449
			Diamond
		}
	}
}
