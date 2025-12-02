using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000013 RID: 19
	public class ShipStatVM : ViewModel
	{
		// Token: 0x0600013D RID: 317 RVA: 0x00008E22 File Offset: 0x00007022
		public ShipStatVM(string statId, TextObject name, string value, string bonusValue = "", bool isBonusBeneficial = true)
		{
			this._nameTextObj = name;
			this.ValueText = value;
			this.BonusValueText = bonusValue;
			this.IsBonusBeneficial = isBonusBeneficial;
			this.StatId = statId;
			this.Hint = new HintViewModel();
			this.RefreshValues();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008E60 File Offset: 0x00007060
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameTextObj.ToString();
			this.Hint.HintText = GameTexts.FindText("str_ship_stat_explanation", this.StatId);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00008E94 File Offset: 0x00007094
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00008E9C File Offset: 0x0000709C
		[DataSourceProperty]
		public bool IsBonusBeneficial
		{
			get
			{
				return this._isBonusBeneficial;
			}
			set
			{
				if (value != this._isBonusBeneficial)
				{
					this._isBonusBeneficial = value;
					base.OnPropertyChangedWithValue(value, "IsBonusBeneficial");
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00008EBA File Offset: 0x000070BA
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00008EC2 File Offset: 0x000070C2
		[DataSourceProperty]
		public string StatId
		{
			get
			{
				return this._statId;
			}
			set
			{
				if (value != this._statId)
				{
					this._statId = value;
					base.OnPropertyChangedWithValue<string>(value, "StatId");
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00008EE5 File Offset: 0x000070E5
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00008EED File Offset: 0x000070ED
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00008F10 File Offset: 0x00007110
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00008F18 File Offset: 0x00007118
		[DataSourceProperty]
		public string ValueText
		{
			get
			{
				return this._valueText;
			}
			set
			{
				if (value != this._valueText)
				{
					this._valueText = value;
					base.OnPropertyChangedWithValue<string>(value, "ValueText");
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00008F3B File Offset: 0x0000713B
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00008F43 File Offset: 0x00007143
		[DataSourceProperty]
		public string BonusValueText
		{
			get
			{
				return this._bonusValueText;
			}
			set
			{
				if (value != this._bonusValueText)
				{
					this._bonusValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "BonusValueText");
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00008F66 File Offset: 0x00007166
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00008F6E File Offset: 0x0000716E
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

		// Token: 0x04000076 RID: 118
		private readonly TextObject _nameTextObj;

		// Token: 0x04000077 RID: 119
		private bool _isBonusBeneficial;

		// Token: 0x04000078 RID: 120
		private string _statId;

		// Token: 0x04000079 RID: 121
		private string _name;

		// Token: 0x0400007A RID: 122
		private string _valueText;

		// Token: 0x0400007B RID: 123
		private string _bonusValueText;

		// Token: 0x0400007C RID: 124
		private HintViewModel _hint;
	}
}
