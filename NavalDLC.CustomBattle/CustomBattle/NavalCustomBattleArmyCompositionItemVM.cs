using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200000B RID: 11
	public class NavalCustomBattleArmyCompositionItemVM : ViewModel
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00003960 File Offset: 0x00001B60
		public NavalCustomBattleArmyCompositionItemVM(NavalCustomBattleArmyCompositionItemVM.CompositionType type, List<BasicCharacterObject> allCharacterObjects, MBReadOnlyList<SkillObject> allSkills, Action<int, int> onCompositionValueChanged, NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp, int[] compositionValues)
		{
			this._allCharacterObjects = allCharacterObjects;
			this._allSkills = allSkills;
			this._onCompositionValueChanged = onCompositionValueChanged;
			this._troopTypeSelectionPopUp = troopTypeSelectionPopUp;
			this._type = type;
			this._compositionValues = compositionValues;
			this.TroopTypes = new MBBindingList<NavalCustomBattleTroopTypeVM>();
			this.InvalidHint = new HintViewModel(new TextObject("{=iSQTtNUD}This faction doesn't have this troop type.", null), null);
			this.AddTroopTypeHint = new HintViewModel(new TextObject("{=eMbuGGus}Select troops to spawn in formation.", null), null);
			this.UpdatePercentageText(this._compositionValues[(int)this._type]);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000039EC File Offset: 0x00001BEC
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000039F4 File Offset: 0x00001BF4
		public void SetCurrentSelectedCulture(BasicCultureObject culture)
		{
			this.IsLocked = false;
			this._culture = culture;
			this.PopulateTroopTypes();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003A0C File Offset: 0x00001C0C
		public void ExecuteRandomize(int compositionValue)
		{
			this.IsValid = true;
			this.IsLocked = false;
			this.CompositionValue = compositionValue;
			this.IsValid = (this.TroopTypes.Count > 0);
			this.TroopTypes.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.ExecuteRandomize();
			});
			if (!this.TroopTypes.Any((NavalCustomBattleTroopTypeVM x) => x.IsSelected) && this.IsValid)
			{
				this.TroopTypes[0].IsSelected = true;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003AB4 File Offset: 0x00001CB4
		public void ExecuteAddTroopTypes()
		{
			string title = GameTexts.FindText("str_custom_battle_choose_troop", this._type.ToString()).ToString();
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this._troopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp == null)
			{
				return;
			}
			troopTypeSelectionPopUp.OpenPopUp(title, this.TroopTypes);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003AF9 File Offset: 0x00001CF9
		public void RefreshCompositionValue()
		{
			base.OnPropertyChanged("CompositionValue");
			this.UpdatePercentageText(this._compositionValues[(int)this._type]);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003B1C File Offset: 0x00001D1C
		private void UpdatePercentageText(int percentage)
		{
			int num = (int)MathF.Clamp((float)percentage, 0f, 100f);
			this.CompositionValuePercentageText = GameTexts.FindText("str_NUMBER_percent", null).SetTextVariable("NUMBER", num).ToString();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003B5D File Offset: 0x00001D5D
		private void OnValidityChanged(bool value)
		{
			this.IsLocked = false;
			if (!value)
			{
				this.CompositionValue = 0;
			}
			this.IsLocked = !value;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003B7C File Offset: 0x00001D7C
		private void PopulateTroopTypes()
		{
			this.TroopTypes.Clear();
			MBReadOnlyList<BasicCharacterObject> defaultCharacters = this.GetDefaultCharacters();
			foreach (BasicCharacterObject basicCharacterObject in this._allCharacterObjects)
			{
				if (this.IsValidUnitItem(basicCharacterObject))
				{
					this.TroopTypes.Add(new NavalCustomBattleTroopTypeVM(basicCharacterObject, new Action<NavalCustomBattleTroopTypeVM>(this._troopTypeSelectionPopUp.OnItemSelectionToggled), NavalCustomBattleArmyCompositionItemVM.GetTroopTypeIconData(basicCharacterObject, this._type, false), this._allSkills, defaultCharacters.Contains(basicCharacterObject)));
				}
			}
			this.IsValid = (this.TroopTypes.Count > 0);
			if (this.IsValid)
			{
				if (!this.TroopTypes.Any((NavalCustomBattleTroopTypeVM x) => x.IsDefault))
				{
					this.TroopTypes[0].IsDefault = true;
				}
			}
			this.TroopTypes.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.IsSelected = x.IsDefault;
			});
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003CA8 File Offset: 0x00001EA8
		private bool IsValidUnitItem(BasicCharacterObject o)
		{
			if (o == null || this._culture != o.Culture)
			{
				return false;
			}
			NavalCustomBattleArmyCompositionItemVM.CompositionType type = this._type;
			if (type != NavalCustomBattleArmyCompositionItemVM.CompositionType.MeleeInfantry)
			{
				return type == NavalCustomBattleArmyCompositionItemVM.CompositionType.RangedInfantry && (o.DefaultFormationClass == 1 || o.DefaultFormationClass == 3);
			}
			return o.DefaultFormationClass == null || o.DefaultFormationClass == 5 || o.DefaultFormationClass == 2 || o.DefaultFormationClass == 7 || o.DefaultFormationClass == 6;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003D20 File Offset: 0x00001F20
		private MBReadOnlyList<BasicCharacterObject> GetDefaultCharacters()
		{
			MBList<BasicCharacterObject> mblist = new MBList<BasicCharacterObject>();
			FormationClass formation = 10;
			NavalCustomBattleArmyCompositionItemVM.CompositionType type = this._type;
			if (type != NavalCustomBattleArmyCompositionItemVM.CompositionType.MeleeInfantry)
			{
				if (type == NavalCustomBattleArmyCompositionItemVM.CompositionType.RangedInfantry)
				{
					formation = 1;
				}
			}
			else
			{
				formation = 0;
			}
			mblist.Add(NavalCustomBattleHelper.GetDefaultTroopOfFormationForFaction(this._culture, formation));
			return mblist;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003D60 File Offset: 0x00001F60
		public static StringItemWithHintVM GetTroopTypeIconData(BasicCharacterObject basicCharacterObject, NavalCustomBattleArmyCompositionItemVM.CompositionType type, bool isBig = false)
		{
			bool flag = false;
			if (basicCharacterObject != null)
			{
				flag = (basicCharacterObject.StringId.Contains("marine") || basicCharacterObject.Culture.StringId.Contains("nord"));
			}
			TextObject textObject = new TextObject("{=!}{TYPENAME}{MARINER}{BIG}", null);
			TextObject textObject2;
			if (type != NavalCustomBattleArmyCompositionItemVM.CompositionType.MeleeInfantry)
			{
				if (type != NavalCustomBattleArmyCompositionItemVM.CompositionType.RangedInfantry)
				{
					return new StringItemWithHintVM("", null);
				}
				textObject.SetTextVariable("TYPENAME", "bow");
				textObject2 = GameTexts.FindText("str_troop_type_name", "Ranged");
			}
			else
			{
				textObject.SetTextVariable("TYPENAME", "infantry");
				textObject2 = GameTexts.FindText("str_troop_type_name", "Infantry");
			}
			textObject.SetTextVariable("MARINER", flag ? "_mariner" : "");
			textObject.SetTextVariable("BIG", isBig ? "_big" : "");
			return new StringItemWithHintVM("General\\TroopTypeIcons\\icon_troop_type_" + textObject.ToString(), new TextObject("{=!}" + textObject2.ToString(), null));
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003E63 File Offset: 0x00002063
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003E6B File Offset: 0x0000206B
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleTroopTypeVM> TroopTypes
		{
			get
			{
				return this._troopTypes;
			}
			set
			{
				if (value != this._troopTypes)
				{
					this._troopTypes = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleTroopTypeVM>>(value, "TroopTypes");
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003E89 File Offset: 0x00002089
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003E91 File Offset: 0x00002091
		[DataSourceProperty]
		public HintViewModel InvalidHint
		{
			get
			{
				return this._invalidHint;
			}
			set
			{
				if (value != this._invalidHint)
				{
					this._invalidHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "InvalidHint");
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003EAF File Offset: 0x000020AF
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003EB7 File Offset: 0x000020B7
		[DataSourceProperty]
		public HintViewModel AddTroopTypeHint
		{
			get
			{
				return this._addTroopTypeHint;
			}
			set
			{
				if (value != this._addTroopTypeHint)
				{
					this._addTroopTypeHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "AddTroopTypeHint");
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003ED5 File Offset: 0x000020D5
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003EDD File Offset: 0x000020DD
		[DataSourceProperty]
		public bool IsLocked
		{
			get
			{
				return this._isLocked;
			}
			set
			{
				if (value != this._isLocked)
				{
					this._isLocked = value;
					base.OnPropertyChangedWithValue(value, "IsLocked");
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003EFB File Offset: 0x000020FB
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00003F03 File Offset: 0x00002103
		[DataSourceProperty]
		public bool IsValid
		{
			get
			{
				return this._isValid;
			}
			set
			{
				if (value != this._isValid)
				{
					this._isValid = value;
					base.OnPropertyChangedWithValue(value, "IsValid");
				}
				this.OnValidityChanged(value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003F28 File Offset: 0x00002128
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00003F37 File Offset: 0x00002137
		[DataSourceProperty]
		public int CompositionValue
		{
			get
			{
				return this._compositionValues[(int)this._type];
			}
			set
			{
				if (value != this._compositionValues[(int)this._type])
				{
					this._onCompositionValueChanged(value, (int)this._type);
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003F5B File Offset: 0x0000215B
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00003F63 File Offset: 0x00002163
		[DataSourceProperty]
		public string CompositionValuePercentageText
		{
			get
			{
				return this._compositionValuePercentageText;
			}
			set
			{
				if (value != this._compositionValuePercentageText)
				{
					this._compositionValuePercentageText = value;
					base.OnPropertyChangedWithValue<string>(value, "CompositionValuePercentageText");
				}
			}
		}

		// Token: 0x0400001C RID: 28
		private readonly MBReadOnlyList<SkillObject> _allSkills;

		// Token: 0x0400001D RID: 29
		private readonly List<BasicCharacterObject> _allCharacterObjects;

		// Token: 0x0400001E RID: 30
		private readonly Action<int, int> _onCompositionValueChanged;

		// Token: 0x0400001F RID: 31
		private readonly NavalCustomBattleTroopTypeSelectionPopUpVM _troopTypeSelectionPopUp;

		// Token: 0x04000020 RID: 32
		private BasicCultureObject _culture;

		// Token: 0x04000021 RID: 33
		private readonly NavalCustomBattleArmyCompositionItemVM.CompositionType _type;

		// Token: 0x04000022 RID: 34
		private readonly int[] _compositionValues;

		// Token: 0x04000023 RID: 35
		private MBBindingList<NavalCustomBattleTroopTypeVM> _troopTypes;

		// Token: 0x04000024 RID: 36
		private HintViewModel _invalidHint;

		// Token: 0x04000025 RID: 37
		private HintViewModel _addTroopTypeHint;

		// Token: 0x04000026 RID: 38
		private bool _isLocked;

		// Token: 0x04000027 RID: 39
		private bool _isValid;

		// Token: 0x04000028 RID: 40
		private string _compositionValuePercentageText;

		// Token: 0x02000029 RID: 41
		public enum CompositionType
		{
			// Token: 0x040000EC RID: 236
			MeleeInfantry,
			// Token: 0x040000ED RID: 237
			RangedInfantry
		}
	}
}
