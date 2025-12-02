using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200000A RID: 10
	public class NavalCustomBattleArmyCompositionGroupVM : ViewModel
	{
		// Token: 0x0600004D RID: 77 RVA: 0x000034BC File Offset: 0x000016BC
		public NavalCustomBattleArmyCompositionGroupVM(NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp)
		{
			foreach (BasicCharacterObject item in from c in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>()
			where c.IsSoldier && !c.IsObsolete
			select c)
			{
				this._allCharacterObjects.Add(item);
			}
			this.CompositionValues = new int[2];
			this.CompositionValues[0] = 50;
			this.CompositionValues[1] = 50;
			this.MeleeInfantryComposition = new NavalCustomBattleArmyCompositionItemVM(NavalCustomBattleArmyCompositionItemVM.CompositionType.MeleeInfantry, this._allCharacterObjects, this._allSkills, new Action<int, int>(this.UpdateSliders), troopTypeSelectionPopUp, this.CompositionValues);
			this.RangedInfantryComposition = new NavalCustomBattleArmyCompositionItemVM(NavalCustomBattleArmyCompositionItemVM.CompositionType.RangedInfantry, this._allCharacterObjects, this._allSkills, new Action<int, int>(this.UpdateSliders), troopTypeSelectionPopUp, this.CompositionValues);
			this._cachedArmySizeRatio = 0.75f;
			this.UpdateTroopCountLimits(1, BannerlordConfig.MaxBattleSize, 1);
			this.RefreshValues();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000035F8 File Offset: 0x000017F8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ArmySizeTitle = new TextObject("{=EQLbYxec}Crew Count", null).ToString();
			this.WarningText = new TextObject("{=nkIeNadI}Ships may be undercrewed!", null).ToString();
			this.MeleeInfantryComposition.RefreshValues();
			this.RangedInfantryComposition.RefreshValues();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000364D File Offset: 0x0000184D
		public void SetCurrentSelectedCulture(BasicCultureObject selectedCulture)
		{
			if (this._selectedCulture != selectedCulture)
			{
				this.MeleeInfantryComposition.SetCurrentSelectedCulture(selectedCulture);
				this.RangedInfantryComposition.SetCurrentSelectedCulture(selectedCulture);
				this._selectedCulture = selectedCulture;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003678 File Offset: 0x00001878
		private void UpdateSliders(int value, int changedSliderIndex)
		{
			if (this._updatingSliders)
			{
				return;
			}
			this._updatingSliders = true;
			int[] array = new int[]
			{
				this.CompositionValues[0],
				this.CompositionValues[1]
			};
			array[changedSliderIndex] = value;
			array[(changedSliderIndex + 1) % 2] = 100 - value;
			this.SetArmyCompositionValue(0, array[0], this.MeleeInfantryComposition);
			this.SetArmyCompositionValue(1, array[1], this.RangedInfantryComposition);
			this._updatingSliders = false;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000036E8 File Offset: 0x000018E8
		private void SetArmyCompositionValue(int index, int value, NavalCustomBattleArmyCompositionItemVM composition)
		{
			this.CompositionValues[index] = value;
			composition.RefreshCompositionValue();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000036FC File Offset: 0x000018FC
		public void ExecuteRandomize()
		{
			int num = MBRandom.RandomInt(100);
			this.MeleeInfantryComposition.ExecuteRandomize(num);
			this.RangedInfantryComposition.ExecuteRandomize(100 - num);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000372C File Offset: 0x0000192C
		public void UpdateTroopCountLimits(int minTroopCount, int maxTroopCount, int minimumSafeTroopCount)
		{
			float cachedArmySizeRatio = this._cachedArmySizeRatio;
			this.MinArmySize = MathF.Max(1, minTroopCount);
			this.MaxArmySize = MathF.Min(BannerlordConfig.MaxBattleSize, maxTroopCount);
			if (this.MaxArmySize < this.MinArmySize)
			{
				Debug.FailedAssert("Max army size is less than min army size!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleArmyCompositionGroupVM.cs", "UpdateTroopCountLimits", 110);
				this.MaxArmySize = this.MinArmySize;
			}
			this._minimumSafeTroopCount = minimumSafeTroopCount;
			this.ArmySize = MathF.Round(MathF.Lerp((float)this.MinArmySize, (float)this.MaxArmySize, cachedArmySizeRatio, 1E-05f));
			this._cachedArmySizeRatio = cachedArmySizeRatio;
			this.UpdateIsWarned();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000037C6 File Offset: 0x000019C6
		private void UpdateIsWarned()
		{
			this.IsWarned = (this.ArmySize < this._minimumSafeTroopCount);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000037DC File Offset: 0x000019DC
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000037E4 File Offset: 0x000019E4
		[DataSourceProperty]
		public NavalCustomBattleArmyCompositionItemVM MeleeInfantryComposition
		{
			get
			{
				return this._meleeInfantryComposition;
			}
			set
			{
				if (value != this._meleeInfantryComposition)
				{
					this._meleeInfantryComposition = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleArmyCompositionItemVM>(value, "MeleeInfantryComposition");
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003802 File Offset: 0x00001A02
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000380A File Offset: 0x00001A0A
		[DataSourceProperty]
		public NavalCustomBattleArmyCompositionItemVM RangedInfantryComposition
		{
			get
			{
				return this._rangedInfantryComposition;
			}
			set
			{
				if (value != this._rangedInfantryComposition)
				{
					this._rangedInfantryComposition = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleArmyCompositionItemVM>(value, "RangedInfantryComposition");
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003830 File Offset: 0x00001A30
		[DataSourceProperty]
		public string ArmySizeTitle
		{
			get
			{
				return this._armySizeTitle;
			}
			set
			{
				if (value != this._armySizeTitle)
				{
					this._armySizeTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "ArmySizeTitle");
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003853 File Offset: 0x00001A53
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000385B File Offset: 0x00001A5B
		[DataSourceProperty]
		public string WarningText
		{
			get
			{
				return this._warningText;
			}
			set
			{
				if (value != this._warningText)
				{
					this._warningText = value;
					base.OnPropertyChangedWithValue<string>(value, "WarningText");
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000387E File Offset: 0x00001A7E
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003886 File Offset: 0x00001A86
		[DataSourceProperty]
		public bool IsWarned
		{
			get
			{
				return this._isWarned;
			}
			set
			{
				if (value != this._isWarned)
				{
					this._isWarned = value;
					base.OnPropertyChangedWithValue(value, "IsWarned");
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000038A4 File Offset: 0x00001AA4
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000038AC File Offset: 0x00001AAC
		[DataSourceProperty]
		public int ArmySize
		{
			get
			{
				return this._armySize;
			}
			set
			{
				value = (int)MathF.Clamp((float)value, (float)this.MinArmySize, (float)this.MaxArmySize);
				if (this._armySize != value)
				{
					this._armySize = value;
					base.OnPropertyChangedWithValue(value, "ArmySize");
					this._cachedArmySizeRatio = (float)(value - this.MinArmySize) / (float)(this.MaxArmySize - this.MinArmySize);
					this.UpdateIsWarned();
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003911 File Offset: 0x00001B11
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003919 File Offset: 0x00001B19
		[DataSourceProperty]
		public int MaxArmySize
		{
			get
			{
				return this._maxArmySize;
			}
			set
			{
				if (this._maxArmySize != value)
				{
					this._maxArmySize = value;
					base.OnPropertyChangedWithValue(value, "MaxArmySize");
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003937 File Offset: 0x00001B37
		// (set) Token: 0x06000064 RID: 100 RVA: 0x0000393F File Offset: 0x00001B3F
		[DataSourceProperty]
		public int MinArmySize
		{
			get
			{
				return this._minArmySize;
			}
			set
			{
				if (this._minArmySize != value)
				{
					this._minArmySize = value;
					base.OnPropertyChangedWithValue(value, "MinArmySize");
				}
			}
		}

		// Token: 0x0400000D RID: 13
		public int[] CompositionValues;

		// Token: 0x0400000E RID: 14
		private bool _updatingSliders;

		// Token: 0x0400000F RID: 15
		private BasicCultureObject _selectedCulture;

		// Token: 0x04000010 RID: 16
		private int _minimumSafeTroopCount;

		// Token: 0x04000011 RID: 17
		private float _cachedArmySizeRatio;

		// Token: 0x04000012 RID: 18
		private readonly MBReadOnlyList<SkillObject> _allSkills = Game.Current.ObjectManager.GetObjectTypeList<SkillObject>();

		// Token: 0x04000013 RID: 19
		private readonly List<BasicCharacterObject> _allCharacterObjects = new List<BasicCharacterObject>();

		// Token: 0x04000014 RID: 20
		private NavalCustomBattleArmyCompositionItemVM _meleeInfantryComposition;

		// Token: 0x04000015 RID: 21
		private NavalCustomBattleArmyCompositionItemVM _rangedInfantryComposition;

		// Token: 0x04000016 RID: 22
		private int _armySize;

		// Token: 0x04000017 RID: 23
		private int _maxArmySize;

		// Token: 0x04000018 RID: 24
		private int _minArmySize;

		// Token: 0x04000019 RID: 25
		private string _armySizeTitle;

		// Token: 0x0400001A RID: 26
		private string _warningText;

		// Token: 0x0400001B RID: 27
		private bool _isWarned;
	}
}
