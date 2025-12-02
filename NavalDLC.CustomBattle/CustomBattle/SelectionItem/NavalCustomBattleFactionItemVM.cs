using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x0200001D RID: 29
	public class NavalCustomBattleFactionItemVM : ViewModel
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000779B File Offset: 0x0000599B
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000077A3 File Offset: 0x000059A3
		public BasicCultureObject Faction { get; private set; }

		// Token: 0x0600019F RID: 415 RVA: 0x000077AC File Offset: 0x000059AC
		public NavalCustomBattleFactionItemVM(BasicCultureObject faction, Action<NavalCustomBattleFactionItemVM> onSelected)
		{
			this.Faction = faction;
			this._onSelected = onSelected;
			this.CultureCode = faction.StringId.ToLower();
			this.Hint = new HintViewModel(faction.Name, null);
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000077E5 File Offset: 0x000059E5
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x000077ED File Offset: 0x000059ED
		[DataSourceProperty]
		public HintViewModel Hint
		{
			get
			{
				return this._hint;
			}
			set
			{
				if (value != this._hint)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000780B File Offset: 0x00005A0B
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00007813 File Offset: 0x00005A13
		[DataSourceProperty]
		public string CultureCode
		{
			get
			{
				return this._cultureCode;
			}
			set
			{
				if (value != this._cultureCode)
				{
					this._cultureCode = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureCode");
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00007836 File Offset: 0x00005A36
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000783E File Offset: 0x00005A3E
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
					if (value)
					{
						this._onSelected(this);
					}
				}
			}
		}

		// Token: 0x040000B7 RID: 183
		private Action<NavalCustomBattleFactionItemVM> _onSelected;

		// Token: 0x040000B8 RID: 184
		private HintViewModel _hint;

		// Token: 0x040000B9 RID: 185
		private string _cultureCode;

		// Token: 0x040000BA RID: 186
		private bool _isSelected;
	}
}
