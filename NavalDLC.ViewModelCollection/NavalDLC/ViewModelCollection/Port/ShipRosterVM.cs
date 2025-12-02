using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000011 RID: 17
	public class ShipRosterVM : ViewModel
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00008008 File Offset: 0x00006208
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00008010 File Offset: 0x00006210
		public PartyBase Owner { get; private set; }

		// Token: 0x0600010F RID: 271 RVA: 0x00008019 File Offset: 0x00006219
		public ShipRosterVM(Action onSelected)
		{
			this._onSelected = onSelected;
			this.Ships = new MBBindingList<ShipItemVM>();
			this.Tooltip = new HintViewModel();
			this.RefreshValues();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008044 File Offset: 0x00006244
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject rosterName = this._rosterName;
			this.Name = ((rosterName != null) ? rosterName.ToString() : null);
			this.HasNoShipsText = new TextObject("{=vfXHD89T}No ships available", null).ToString();
			this.ShipCountText = new TextObject("{=nx9Pk1ca}{AMOUNT} {?AMOUNT==1}ship{?}ships{\\?}", null).SetTextVariable("AMOUNT", this.Ships.Count).ToString();
			if (this.HasOwnerCharacter)
			{
				MobileParty mobileParty = this.Owner.MobileParty;
				float num = (mobileParty != null) ? mobileParty.TotalWeightCarried : 0f;
				float num2 = this._ships.Sum((ShipItemVM x) => x.Ship.InventoryCapacity);
				this.WeightText = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)num).SetTextVariable("RIGHT", (int)num2).ToString();
				this.IsWeightDangerous = (num > num2);
				int numberOfAllMembers = this.Owner.NumberOfAllMembers;
				int num3 = this._ships.Sum((ShipItemVM x) => x.Ship.TotalCrewCapacity);
				this.TroopCountText = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", numberOfAllMembers).SetTextVariable("RIGHT", num3).ToString();
				this.IsTroopCountDangerous = (numberOfAllMembers > num3);
			}
			else
			{
				this.WeightText = string.Empty;
				this.TroopCountText = string.Empty;
				this.IsWeightDangerous = false;
				this.IsTroopCountDangerous = false;
			}
			if (!this.HasAnyShips)
			{
				this.Tooltip.HintText = new TextObject("{=vfXHD89T}No ships available", null);
			}
			else if (this.IsWeightDangerous || this.IsTroopCountDangerous)
			{
				this.Tooltip.HintText = new TextObject("{=qSRbt9qc}Over the carrying limit, sailing speed will be negatively affected!", null);
			}
			else
			{
				this.Tooltip.HintText = null;
			}
			this.Ships.ApplyActionOnAllItems(delegate(ShipItemVM s)
			{
				s.RefreshValues();
			});
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000824B File Offset: 0x0000644B
		public void SetRosterName(TextObject rosterName)
		{
			this._rosterName = rosterName;
			this.RefreshValues();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000825C File Offset: 0x0000645C
		public void SetRosterOwner(PartyBase owner)
		{
			this.Owner = owner;
			this.HasOwnerCharacter = (this.Owner != null && this.Owner.LeaderHero != null);
			CharacterImageIdentifierVM ownerCharacterVisual = this.OwnerCharacterVisual;
			if (ownerCharacterVisual != null)
			{
				ownerCharacterVisual.OnFinalize();
			}
			if (this.HasOwnerCharacter)
			{
				this.OwnerCharacterVisual = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(this.Owner.LeaderHero.CharacterObject));
			}
			else
			{
				this.OwnerCharacterVisual = null;
			}
			this.RefreshValues();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000082D8 File Offset: 0x000064D8
		public void RefreshShips(MBReadOnlyList<ShipItemVM> removedShips, MBReadOnlyList<ShipItemVM> addedShips, MBReadOnlyList<Ship> orderedShipsList)
		{
			for (int i = 0; i < removedShips.Count; i++)
			{
				this.Ships.Remove(removedShips[i]);
			}
			for (int j = 0; j < addedShips.Count; j++)
			{
				this.Ships.Add(addedShips[j]);
			}
			this.Ships.Sort(new ShipRosterVM.PortShipVMComparer(orderedShipsList));
			this.HasAnyShips = (this.Ships.Count > 0);
			this.HasMultipleShips = (this.Ships.Count > 1);
			this.RefreshValues();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000836B File Offset: 0x0000656B
		public void ExecuteSelectRoster()
		{
			Action onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008380 File Offset: 0x00006580
		public override void OnFinalize()
		{
			base.OnFinalize();
			foreach (ShipItemVM shipItemVM in this.Ships)
			{
				shipItemVM.OnFinalize();
			}
			this.Ships.Clear();
			CharacterImageIdentifierVM ownerCharacterVisual = this.OwnerCharacterVisual;
			if (ownerCharacterVisual != null)
			{
				ownerCharacterVisual.OnFinalize();
			}
			this.OwnerCharacterVisual = null;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000083F4 File Offset: 0x000065F4
		// (set) Token: 0x06000117 RID: 279 RVA: 0x000083FC File Offset: 0x000065FC
		[DataSourceProperty]
		public bool HasAnyShips
		{
			get
			{
				return this._hasAnyShips;
			}
			set
			{
				if (value != this._hasAnyShips)
				{
					this._hasAnyShips = value;
					base.OnPropertyChangedWithValue(value, "HasAnyShips");
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000841A File Offset: 0x0000661A
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00008422 File Offset: 0x00006622
		[DataSourceProperty]
		public bool HasMultipleShips
		{
			get
			{
				return this._hasMultipleShips;
			}
			set
			{
				if (value != this._hasMultipleShips)
				{
					this._hasMultipleShips = value;
					base.OnPropertyChangedWithValue(value, "HasMultipleShips");
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00008440 File Offset: 0x00006640
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00008448 File Offset: 0x00006648
		[DataSourceProperty]
		public bool HasOwnerCharacter
		{
			get
			{
				return this._hasOwnerCharacter;
			}
			set
			{
				if (value != this._hasOwnerCharacter)
				{
					this._hasOwnerCharacter = value;
					base.OnPropertyChangedWithValue(value, "HasOwnerCharacter");
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00008466 File Offset: 0x00006666
		// (set) Token: 0x0600011D RID: 285 RVA: 0x0000846E File Offset: 0x0000666E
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000848C File Offset: 0x0000668C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00008494 File Offset: 0x00006694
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000084B7 File Offset: 0x000066B7
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000084BF File Offset: 0x000066BF
		[DataSourceProperty]
		public string HasNoShipsText
		{
			get
			{
				return this._hasNoShipsText;
			}
			set
			{
				if (value != this._hasNoShipsText)
				{
					this._hasNoShipsText = value;
					base.OnPropertyChangedWithValue<string>(value, "HasNoShipsText");
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000084E2 File Offset: 0x000066E2
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000084EA File Offset: 0x000066EA
		[DataSourceProperty]
		public string ShipCountText
		{
			get
			{
				return this._shipCountText;
			}
			set
			{
				if (value != this._shipCountText)
				{
					this._shipCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipCountText");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000850D File Offset: 0x0000670D
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00008515 File Offset: 0x00006715
		[DataSourceProperty]
		public string WeightText
		{
			get
			{
				return this._weightText;
			}
			set
			{
				if (value != this._weightText)
				{
					this._weightText = value;
					base.OnPropertyChangedWithValue<string>(value, "WeightText");
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00008538 File Offset: 0x00006738
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00008540 File Offset: 0x00006740
		[DataSourceProperty]
		public string TroopCountText
		{
			get
			{
				return this._troopCountText;
			}
			set
			{
				if (value != this._troopCountText)
				{
					this._troopCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "TroopCountText");
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00008563 File Offset: 0x00006763
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000856B File Offset: 0x0000676B
		[DataSourceProperty]
		public bool IsWeightDangerous
		{
			get
			{
				return this._isWeightDangerous;
			}
			set
			{
				if (value != this._isWeightDangerous)
				{
					this._isWeightDangerous = value;
					base.OnPropertyChangedWithValue(value, "IsWeightDangerous");
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00008589 File Offset: 0x00006789
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00008591 File Offset: 0x00006791
		[DataSourceProperty]
		public bool IsTroopCountDangerous
		{
			get
			{
				return this._isTroopCountDangerous;
			}
			set
			{
				if (value != this._isTroopCountDangerous)
				{
					this._isTroopCountDangerous = value;
					base.OnPropertyChangedWithValue(value, "IsTroopCountDangerous");
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000085AF File Offset: 0x000067AF
		// (set) Token: 0x0600012D RID: 301 RVA: 0x000085B7 File Offset: 0x000067B7
		[DataSourceProperty]
		public MBBindingList<ShipItemVM> Ships
		{
			get
			{
				return this._ships;
			}
			set
			{
				if (value != this._ships)
				{
					this._ships = value;
					base.OnPropertyChangedWithValue<MBBindingList<ShipItemVM>>(value, "Ships");
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000085D5 File Offset: 0x000067D5
		// (set) Token: 0x0600012F RID: 303 RVA: 0x000085DD File Offset: 0x000067DD
		[DataSourceProperty]
		public CharacterImageIdentifierVM OwnerCharacterVisual
		{
			get
			{
				return this._ownerVisual;
			}
			set
			{
				if (value != this._ownerVisual)
				{
					this._ownerVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "OwnerCharacterVisual");
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000085FB File Offset: 0x000067FB
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00008603 File Offset: 0x00006803
		[DataSourceProperty]
		public HintViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x04000064 RID: 100
		private TextObject _rosterName;

		// Token: 0x04000065 RID: 101
		private readonly Action _onSelected;

		// Token: 0x04000066 RID: 102
		private bool _hasAnyShips;

		// Token: 0x04000067 RID: 103
		private bool _hasMultipleShips;

		// Token: 0x04000068 RID: 104
		private bool _hasOwnerCharacter;

		// Token: 0x04000069 RID: 105
		private bool _isSelected;

		// Token: 0x0400006A RID: 106
		private string _name;

		// Token: 0x0400006B RID: 107
		private string _hasNoShipsText;

		// Token: 0x0400006C RID: 108
		private string _shipCountText;

		// Token: 0x0400006D RID: 109
		private string _weightText;

		// Token: 0x0400006E RID: 110
		private string _troopCountText;

		// Token: 0x0400006F RID: 111
		private bool _isWeightDangerous;

		// Token: 0x04000070 RID: 112
		private bool _isTroopCountDangerous;

		// Token: 0x04000071 RID: 113
		private MBBindingList<ShipItemVM> _ships;

		// Token: 0x04000072 RID: 114
		private CharacterImageIdentifierVM _ownerVisual;

		// Token: 0x04000073 RID: 115
		private HintViewModel _tooltip;

		// Token: 0x0200004A RID: 74
		private class PortShipVMComparer : IComparer<ShipItemVM>
		{
			// Token: 0x06000448 RID: 1096 RVA: 0x00013BAF File Offset: 0x00011DAF
			public PortShipVMComparer(MBReadOnlyList<Ship> orderedShipsList)
			{
				this._orderedShipsList = orderedShipsList;
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x00013BC0 File Offset: 0x00011DC0
			public int Compare(ShipItemVM x, ShipItemVM y)
			{
				int num = this._orderedShipsList.IndexOf(x.Ship);
				int value = this._orderedShipsList.IndexOf(y.Ship);
				return num.CompareTo(value);
			}

			// Token: 0x040001B0 RID: 432
			private readonly MBReadOnlyList<Ship> _orderedShipsList;
		}
	}
}
