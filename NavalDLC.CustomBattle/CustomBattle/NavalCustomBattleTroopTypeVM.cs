using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200001A RID: 26
	public class NavalCustomBattleTroopTypeVM : ViewModel
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00006985 File Offset: 0x00004B85
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000698D File Offset: 0x00004B8D
		public BasicCharacterObject Character { get; private set; }

		// Token: 0x06000150 RID: 336 RVA: 0x00006998 File Offset: 0x00004B98
		public NavalCustomBattleTroopTypeVM(BasicCharacterObject character, Action<NavalCustomBattleTroopTypeVM> onSelectionToggled, StringItemWithHintVM typeIconData, MBReadOnlyList<SkillObject> allSkills, bool isDefault)
		{
			this.Character = character;
			this.IsDefault = isDefault;
			this._onSelectionToggled = onSelectionToggled;
			this._allSkills = allSkills;
			if (character != null)
			{
				this.Visual = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(character));
				this.NameHint = new HintViewModel(character.Name, null);
				this.TroopSkillsHint = new BasicTooltipViewModel(() => this.GetTroopSkillsTooltip(this.Character));
				this.TierIconData = NavalCustomBattleTroopTypeVM.GetCharacterTierData(this.Character, false);
				this.TypeIconData = typeIconData;
			}
			else
			{
				Debug.FailedAssert("Character shouldn't be null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleTroopTypeVM.cs", ".ctor", 38);
			}
			this.RefreshValues();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006A3D File Offset: 0x00004C3D
		public override void RefreshValues()
		{
			base.RefreshValues();
			BasicCharacterObject character = this.Character;
			this.Name = ((character != null) ? character.Name.ToString() : null);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006A62 File Offset: 0x00004C62
		public void ExecuteToggleSelection()
		{
			Action<NavalCustomBattleTroopTypeVM> onSelectionToggled = this._onSelectionToggled;
			if (onSelectionToggled == null)
			{
				return;
			}
			onSelectionToggled(this);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006A75 File Offset: 0x00004C75
		public void ExecuteRandomize()
		{
			this.IsSelected = (MBRandom.RandomInt(2) == 1);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006A88 File Offset: 0x00004C88
		private List<TooltipProperty> GetTroopSkillsTooltip(BasicCharacterObject character)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			list.Add(new TooltipProperty("", character.Name.ToString(), 1, false, 4096));
			list.Add(new TooltipProperty(GameTexts.FindText("str_skills", null).ToString(), " ", 0, false, 0));
			list.Add(new TooltipProperty("", "", 0, false, 512));
			foreach (SkillObject skillObject in this._allSkills)
			{
				int skillValue = character.GetSkillValue(skillObject);
				if (skillValue > 0)
				{
					list.Add(new TooltipProperty(skillObject.Name.ToString(), skillValue.ToString(), 0, false, 0));
				}
			}
			return list;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006B68 File Offset: 0x00004D68
		public static StringItemWithHintVM GetCharacterTierData(BasicCharacterObject character, bool isBig = false)
		{
			int characterTier = NavalCustomBattleTroopTypeVM.GetCharacterTier(character);
			if (characterTier <= 0 || characterTier > 7)
			{
				return new StringItemWithHintVM("", null);
			}
			string str = isBig ? (characterTier.ToString() + "_big") : characterTier.ToString();
			string text = "General\\TroopTierIcons\\icon_tier_" + str;
			GameTexts.SetVariable("TIER_LEVEL", characterTier);
			TextObject textObject = new TextObject("{=!}" + GameTexts.FindText("str_party_troop_tier", null).ToString(), null);
			return new StringItemWithHintVM(text, textObject);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006BEB File Offset: 0x00004DEB
		public static int GetCharacterTier(BasicCharacterObject character)
		{
			if (character.IsHero)
			{
				return 0;
			}
			return MathF.Min(MathF.Max(MathF.Ceiling(((float)character.Level - 5f) / 5f), 0), 7);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00006C1B File Offset: 0x00004E1B
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00006C23 File Offset: 0x00004E23
		[DataSourceProperty]
		public CharacterImageIdentifierVM Visual
		{
			get
			{
				return this._visual;
			}
			set
			{
				if (value != this._visual)
				{
					this._visual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "Visual");
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006C41 File Offset: 0x00004E41
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00006C49 File Offset: 0x00004E49
		[DataSourceProperty]
		public BasicTooltipViewModel TroopSkillsHint
		{
			get
			{
				return this._troopSkillsHint;
			}
			set
			{
				if (value != this._troopSkillsHint)
				{
					this._troopSkillsHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "TroopSkillsHint");
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006C67 File Offset: 0x00004E67
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00006C6F File Offset: 0x00004E6F
		[DataSourceProperty]
		public HintViewModel NameHint
		{
			get
			{
				return this._nameHint;
			}
			set
			{
				if (value != this._nameHint)
				{
					this._nameHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "NameHint");
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00006C8D File Offset: 0x00004E8D
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00006C95 File Offset: 0x00004E95
		[DataSourceProperty]
		public StringItemWithHintVM TierIconData
		{
			get
			{
				return this._tierIconData;
			}
			set
			{
				if (value != this._tierIconData)
				{
					this._tierIconData = value;
					base.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "TierIconData");
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006CB3 File Offset: 0x00004EB3
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00006CBB File Offset: 0x00004EBB
		[DataSourceProperty]
		public StringItemWithHintVM TypeIconData
		{
			get
			{
				return this._typeIconData;
			}
			set
			{
				if (value != this._typeIconData)
				{
					this._typeIconData = value;
					base.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "TypeIconData");
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00006CD9 File Offset: 0x00004ED9
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00006CE1 File Offset: 0x00004EE1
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00006D04 File Offset: 0x00004F04
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00006D0C File Offset: 0x00004F0C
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

		// Token: 0x04000098 RID: 152
		public bool IsDefault;

		// Token: 0x04000099 RID: 153
		private readonly Action<NavalCustomBattleTroopTypeVM> _onSelectionToggled;

		// Token: 0x0400009A RID: 154
		private readonly MBReadOnlyList<SkillObject> _allSkills;

		// Token: 0x0400009B RID: 155
		private CharacterImageIdentifierVM _visual;

		// Token: 0x0400009C RID: 156
		private BasicTooltipViewModel _troopSkillsHint;

		// Token: 0x0400009D RID: 157
		private HintViewModel _nameHint;

		// Token: 0x0400009E RID: 158
		private StringItemWithHintVM _tierIconData;

		// Token: 0x0400009F RID: 159
		private StringItemWithHintVM _typeIconData;

		// Token: 0x040000A0 RID: 160
		private string _name;

		// Token: 0x040000A1 RID: 161
		private bool _isSelected;
	}
}
