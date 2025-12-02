using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000018 RID: 24
	public class NavalCustomBattleSideVM : ViewModel
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00005D4D File Offset: 0x00003F4D
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00005D55 File Offset: 0x00003F55
		public BasicCharacterObject SelectedCharacter { get; private set; }

		// Token: 0x06000110 RID: 272 RVA: 0x00005D60 File Offset: 0x00003F60
		public NavalCustomBattleSideVM(TextObject sideName, bool isPlayerSide, NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp, NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp, Action<NavalCustomBattleShipItemVM> onShipFocused, Action onCharacterSelected)
		{
			this._sideName = sideName;
			this._isPlayerSide = isPlayerSide;
			this._onCharacterSelected = onCharacterSelected;
			this.CompositionGroup = new NavalCustomBattleArmyCompositionGroupVM(troopTypeSelectionPopUp);
			this.FactionSelectionGroup = new NavalCustomBattleFactionSelectionVM(new Action<BasicCultureObject>(this.OnCultureSelection));
			this.CharacterSelectionGroup = new SelectorVM<NavalCustomBattleCharacterItemVM>(0, new Action<SelectorVM<NavalCustomBattleCharacterItemVM>>(this.OnCharacterSelection));
			this.ShipSelectionGroup = new NavalCustomBattleShipSelectionGroupVM(this._isPlayerSide, shipSelectionPopUp, new Action(this.UpdateTroopCountLimits), onShipFocused);
			this.ArmorsList = new MBBindingList<CharacterEquipmentItemVM>();
			this.WeaponsList = new MBBindingList<CharacterEquipmentItemVM>();
			this.UpdateTroopCountLimits();
			this.RefreshValues();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005E08 File Offset: 0x00004008
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._sideName.ToString();
			this.FactionText = GameTexts.FindText("str_faction", null).ToString();
			if (this._isPlayerSide)
			{
				this.TitleText = new TextObject("{=bLXleed8}Player Character", null).ToString();
			}
			else
			{
				this.TitleText = new TextObject("{=QAYngoNQ}Enemy Character", null).ToString();
			}
			this.CharacterSelectionGroup.ItemList.Clear();
			foreach (BasicCharacterObject character in NavalCustomBattleData.Characters)
			{
				this.CharacterSelectionGroup.AddItem(new NavalCustomBattleCharacterItemVM(character));
			}
			this.CharacterSelectionGroup.SelectedIndex = (this._isPlayerSide ? 0 : 1);
			this.UpdateCharacterVisual();
			Action onCharacterSelected = this._onCharacterSelected;
			if (onCharacterSelected != null)
			{
				onCharacterSelected();
			}
			this.CompositionGroup.RefreshValues();
			this.CharacterSelectionGroup.RefreshValues();
			this.FactionSelectionGroup.RefreshValues();
			this.ShipSelectionGroup.RefreshValues();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005F2C File Offset: 0x0000412C
		public void UpdateTroopCountLimits()
		{
			if (this.ShipSelectionGroup != null && this.CompositionGroup != null)
			{
				List<IShipOrigin> selectedShips = this.ShipSelectionGroup.GetSelectedShips();
				int minTroopCount = selectedShips.Count<IShipOrigin>();
				int maxTroopCount = selectedShips.Sum((IShipOrigin x) => x.TotalCrewCapacity);
				int minimumSafeTroopCount = selectedShips.Sum((IShipOrigin x) => x.SkeletalCrewCapacity);
				this.CompositionGroup.UpdateTroopCountLimits(minTroopCount, maxTroopCount, minimumSafeTroopCount);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005FB4 File Offset: 0x000041B4
		private void OnCultureSelection(BasicCultureObject selectedCulture)
		{
			this.CompositionGroup.SetCurrentSelectedCulture(selectedCulture);
			if (this.CurrentSelectedCharacter != null)
			{
				this.CurrentSelectedCharacter.ArmorColor1 = selectedCulture.Color;
				this.CurrentSelectedCharacter.ArmorColor2 = selectedCulture.Color2;
				this.CurrentSelectedCharacter.BannerCodeText = selectedCulture.Banner.BannerCode;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006010 File Offset: 0x00004210
		private void OnCharacterSelection(SelectorVM<NavalCustomBattleCharacterItemVM> selector)
		{
			BasicCharacterObject character = selector.SelectedItem.Character;
			this.SelectedCharacter = character;
			this.UpdateCharacterVisual();
			Action onCharacterSelected = this._onCharacterSelected;
			if (onCharacterSelected == null)
			{
				return;
			}
			onCharacterSelected();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006048 File Offset: 0x00004248
		public void UpdateCharacterVisual()
		{
			this.CurrentSelectedCharacter = new CharacterViewModel(1);
			CharacterViewModel currentSelectedCharacter = this.CurrentSelectedCharacter;
			BasicCharacterObject selectedCharacter = this.SelectedCharacter;
			int num = -1;
			NavalCustomBattleFactionSelectionVM factionSelectionGroup = this.FactionSelectionGroup;
			string text;
			if (factionSelectionGroup == null)
			{
				text = null;
			}
			else
			{
				NavalCustomBattleFactionItemVM selectedItem = factionSelectionGroup.SelectedItem;
				text = ((selectedItem != null) ? selectedItem.Faction.Banner.BannerCode : null);
			}
			currentSelectedCharacter.FillFrom(selectedCharacter, num, text);
			this.CurrentSelectedCharacter.SetEquipment(10, EquipmentElement.Invalid);
			NavalCustomBattleFactionSelectionVM factionSelectionGroup2 = this.FactionSelectionGroup;
			if (((factionSelectionGroup2 != null) ? factionSelectionGroup2.SelectedItem : null) != null)
			{
				this.CurrentSelectedCharacter.ArmorColor1 = this.FactionSelectionGroup.SelectedItem.Faction.Color;
				this.CurrentSelectedCharacter.ArmorColor2 = this.FactionSelectionGroup.SelectedItem.Faction.Color2;
			}
			this.ArmorsList.Clear();
			this.ArmorsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[5].Item));
			this.ArmorsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[9].Item));
			this.ArmorsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[6].Item));
			this.ArmorsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[8].Item));
			this.ArmorsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[7].Item));
			this.WeaponsList.Clear();
			this.WeaponsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[0].Item));
			this.WeaponsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[1].Item));
			this.WeaponsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[2].Item));
			this.WeaponsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[3].Item));
			this.WeaponsList.Add(new CharacterEquipmentItemVM(this.SelectedCharacter.Equipment[4].Item));
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000062B2 File Offset: 0x000044B2
		public void Randomize(int targetDeckSize)
		{
			this.CharacterSelectionGroup.ExecuteRandomize();
			this.FactionSelectionGroup.ExecuteRandomize();
			this.ShipSelectionGroup.ExecuteRandomize(targetDeckSize);
			this.CompositionGroup.ExecuteRandomize();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000062E4 File Offset: 0x000044E4
		public override void OnFinalize()
		{
			base.OnFinalize();
			SelectorVM<NavalCustomBattleCharacterItemVM> characterSelectionGroup = this.CharacterSelectionGroup;
			if (characterSelectionGroup != null)
			{
				characterSelectionGroup.OnFinalize();
			}
			NavalCustomBattleFactionSelectionVM factionSelectionGroup = this.FactionSelectionGroup;
			if (factionSelectionGroup != null)
			{
				factionSelectionGroup.OnFinalize();
			}
			NavalCustomBattleShipSelectionGroupVM shipSelectionGroup = this.ShipSelectionGroup;
			if (shipSelectionGroup != null)
			{
				shipSelectionGroup.OnFinalize();
			}
			NavalCustomBattleArmyCompositionGroupVM compositionGroup = this.CompositionGroup;
			if (compositionGroup == null)
			{
				return;
			}
			compositionGroup.OnFinalize();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000633A File Offset: 0x0000453A
		public void SetCycleTierInputKey(HotKey hotkey)
		{
			this.ShipSelectionGroup.SetCycleTierInputKey(hotkey);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00006348 File Offset: 0x00004548
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00006350 File Offset: 0x00004550
		[DataSourceProperty]
		public CharacterViewModel CurrentSelectedCharacter
		{
			get
			{
				return this._currentSelectedCharacter;
			}
			set
			{
				if (value != this._currentSelectedCharacter)
				{
					this._currentSelectedCharacter = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "CurrentSelectedCharacter");
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000636E File Offset: 0x0000456E
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00006376 File Offset: 0x00004576
		[DataSourceProperty]
		public MBBindingList<CharacterEquipmentItemVM> ArmorsList
		{
			get
			{
				return this._armorsList;
			}
			set
			{
				if (value != this._armorsList)
				{
					this._armorsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<CharacterEquipmentItemVM>>(value, "ArmorsList");
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006394 File Offset: 0x00004594
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000639C File Offset: 0x0000459C
		[DataSourceProperty]
		public MBBindingList<CharacterEquipmentItemVM> WeaponsList
		{
			get
			{
				return this._weaponsList;
			}
			set
			{
				if (value != this._weaponsList)
				{
					this._weaponsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<CharacterEquipmentItemVM>>(value, "WeaponsList");
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000063BA File Offset: 0x000045BA
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000063C2 File Offset: 0x000045C2
		[DataSourceProperty]
		public string FactionText
		{
			get
			{
				return this._factionText;
			}
			set
			{
				if (value != this._factionText)
				{
					this._factionText = value;
					base.OnPropertyChangedWithValue<string>(value, "FactionText");
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000063E5 File Offset: 0x000045E5
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000063ED File Offset: 0x000045ED
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00006410 File Offset: 0x00004610
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00006418 File Offset: 0x00004618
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
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000643B File Offset: 0x0000463B
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00006443 File Offset: 0x00004643
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleCharacterItemVM> CharacterSelectionGroup
		{
			get
			{
				return this._characterSelectionGroup;
			}
			set
			{
				if (value != this._characterSelectionGroup)
				{
					this._characterSelectionGroup = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleCharacterItemVM>>(value, "CharacterSelectionGroup");
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00006461 File Offset: 0x00004661
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00006469 File Offset: 0x00004669
		[DataSourceProperty]
		public NavalCustomBattleArmyCompositionGroupVM CompositionGroup
		{
			get
			{
				return this._compositionGroup;
			}
			set
			{
				if (value != this._compositionGroup)
				{
					this._compositionGroup = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleArmyCompositionGroupVM>(value, "CompositionGroup");
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00006487 File Offset: 0x00004687
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000648F File Offset: 0x0000468F
		[DataSourceProperty]
		public NavalCustomBattleFactionSelectionVM FactionSelectionGroup
		{
			get
			{
				return this._factionSelectionGroup;
			}
			set
			{
				if (value != this._factionSelectionGroup)
				{
					this._factionSelectionGroup = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleFactionSelectionVM>(value, "FactionSelectionGroup");
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000064AD File Offset: 0x000046AD
		// (set) Token: 0x0600012C RID: 300 RVA: 0x000064B5 File Offset: 0x000046B5
		[DataSourceProperty]
		public NavalCustomBattleShipSelectionGroupVM ShipSelectionGroup
		{
			get
			{
				return this._shipSelectionGroup;
			}
			set
			{
				if (value != this._shipSelectionGroup)
				{
					this._shipSelectionGroup = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleShipSelectionGroupVM>(value, "ShipSelectionGroup");
				}
			}
		}

		// Token: 0x0400007D RID: 125
		private readonly TextObject _sideName;

		// Token: 0x0400007E RID: 126
		private readonly bool _isPlayerSide;

		// Token: 0x0400007F RID: 127
		private readonly Action _onCharacterSelected;

		// Token: 0x04000080 RID: 128
		private NavalCustomBattleArmyCompositionGroupVM _compositionGroup;

		// Token: 0x04000081 RID: 129
		private NavalCustomBattleFactionSelectionVM _factionSelectionGroup;

		// Token: 0x04000082 RID: 130
		private SelectorVM<NavalCustomBattleCharacterItemVM> _characterSelectionGroup;

		// Token: 0x04000083 RID: 131
		private NavalCustomBattleShipSelectionGroupVM _shipSelectionGroup;

		// Token: 0x04000084 RID: 132
		private CharacterViewModel _currentSelectedCharacter;

		// Token: 0x04000085 RID: 133
		private MBBindingList<CharacterEquipmentItemVM> _armorsList;

		// Token: 0x04000086 RID: 134
		private MBBindingList<CharacterEquipmentItemVM> _weaponsList;

		// Token: 0x04000087 RID: 135
		private string _name;

		// Token: 0x04000088 RID: 136
		private string _factionText;

		// Token: 0x04000089 RID: 137
		private string _titleText;
	}
}
