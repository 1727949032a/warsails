using System;
using System.Collections.Generic;
using NavalDLC.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000021 RID: 33
	public class NavalCustomBattleShipHullItemVM : ViewModel
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x000079BC File Offset: 0x00005BBC
		public NavalCustomBattleShipHullItemVM(ShipHull shipHull, Action<NavalCustomBattleShipHullItemVM> onSelected)
		{
			this.ShipHull = shipHull;
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(this.ShipHull);
			this._nameText = this.ShipHull.Name;
			this.Tooltip = new BasicTooltipViewModel(() => this.GetTooltip());
			this._onSelected = onSelected;
			this.IsEmpty = false;
			this.RefreshValues();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007A23 File Offset: 0x00005C23
		public NavalCustomBattleShipHullItemVM(TextObject nameText, TextObject disabledHintText, Action<NavalCustomBattleShipHullItemVM> onSelected)
		{
			this._nameText = nameText;
			this._onSelected = onSelected;
			this.DisabledHint = new HintViewModel(disabledHintText, null);
			this.IsEmpty = true;
			this.RefreshValues();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007A54 File Offset: 0x00005C54
		protected virtual List<TooltipProperty> GetTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			list.Add(new TooltipProperty(this.Name, string.Empty, 0, false, 4096));
			list.Add(new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", this.ShipHull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, 0));
			list.Add(new TooltipProperty(new TextObject("{=UbZL2BJQ}Hitpoints", null).ToString(), this.ShipHull.MaxHitPoints.ToString(), 0, false, 0));
			int num = this.ShipHull.TotalCrewCapacity - this.ShipHull.MainDeckCrewCapacity;
			string text;
			if (num > 0)
			{
				text = new TextObject("{=r2fvxfwZ}{TOTAL} ({MAIN_DECK}+{RESERVE})", null).SetTextVariable("TOTAL", this.ShipHull.TotalCrewCapacity.ToString()).SetTextVariable("MAIN_DECK", this.ShipHull.MainDeckCrewCapacity.ToString()).SetTextVariable("RESERVE", num.ToString()).ToString();
			}
			else
			{
				text = this.ShipHull.TotalCrewCapacity.ToString();
			}
			list.Add(new TooltipProperty(new TextObject("{=oqVVGxgb}Crew Capacity", null).ToString(), text, 0, false, 0));
			return list;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00007BAC File Offset: 0x00005DAC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameText.ToString();
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00007BC5 File Offset: 0x00005DC5
		public void ExecuteSelect()
		{
			Action<NavalCustomBattleShipHullItemVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007BD8 File Offset: 0x00005DD8
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00007BE0 File Offset: 0x00005DE0
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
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
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007BFE File Offset: 0x00005DFE
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00007C06 File Offset: 0x00005E06
		[DataSourceProperty]
		public HintViewModel DisabledHint
		{
			get
			{
				return this._disabledHint;
			}
			set
			{
				if (value != this._disabledHint)
				{
					this._disabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DisabledHint");
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00007C24 File Offset: 0x00005E24
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00007C2C File Offset: 0x00005E2C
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00007C4F File Offset: 0x00005E4F
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00007C57 File Offset: 0x00005E57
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00007C75 File Offset: 0x00005E75
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00007C7D File Offset: 0x00005E7D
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00007C9B File Offset: 0x00005E9B
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00007CA3 File Offset: 0x00005EA3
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
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00007CC1 File Offset: 0x00005EC1
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00007CC9 File Offset: 0x00005EC9
		[DataSourceProperty]
		public string PrefabId
		{
			get
			{
				return this._prefabId;
			}
			set
			{
				if (value != this._prefabId)
				{
					this._prefabId = value;
					base.OnPropertyChangedWithValue<string>(value, "PrefabId");
				}
			}
		}

		// Token: 0x040000C2 RID: 194
		public readonly ShipHull ShipHull;

		// Token: 0x040000C3 RID: 195
		private readonly TextObject _nameText;

		// Token: 0x040000C4 RID: 196
		private readonly Action<NavalCustomBattleShipHullItemVM> _onSelected;

		// Token: 0x040000C5 RID: 197
		private BasicTooltipViewModel _tooltip;

		// Token: 0x040000C6 RID: 198
		private HintViewModel _disabledHint;

		// Token: 0x040000C7 RID: 199
		private string _name;

		// Token: 0x040000C8 RID: 200
		private bool _isSelected;

		// Token: 0x040000C9 RID: 201
		private bool _isDisabled;

		// Token: 0x040000CA RID: 202
		private bool _isEmpty;

		// Token: 0x040000CB RID: 203
		private string _prefabId;
	}
}
