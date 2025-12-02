using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.CustomBattle;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200001B RID: 27
	public class NavalCustomBattleVM : ViewModel
	{
		// Token: 0x06000166 RID: 358 RVA: 0x00006D38 File Offset: 0x00004F38
		public NavalCustomBattleVM()
		{
			this.TroopTypeSelectionPopUp = new NavalCustomBattleTroopTypeSelectionPopUpVM();
			this.ShipSelectionPopUp = new NavalCustomBattleShipSelectionPopUpVM();
			this.PlayerSide = new NavalCustomBattleSideVM(new TextObject("{=BC7n6qxk}PLAYER", null), true, this.TroopTypeSelectionPopUp, this.ShipSelectionPopUp, new Action<NavalCustomBattleShipItemVM>(this.OnShipFocused), new Action(this.OnSelectedCharactersChanged));
			this.EnemySide = new NavalCustomBattleSideVM(new TextObject("{=35IHscBa}ENEMY", null), false, this.TroopTypeSelectionPopUp, this.ShipSelectionPopUp, new Action<NavalCustomBattleShipItemVM>(this.OnShipFocused), new Action(this.OnSelectedCharactersChanged));
			this.OnSelectedCharactersChanged();
			this.MapSelectionGroup = new NavalCustomBattleMapSelectionGroupVM();
			this.GameTypeSelectionGroup = new NavalCustomBattleGameTypeSelectionGroupVM();
			this.CanSwitchMode = (CustomBattleFactory.GetProviderCount() > 1);
			if (this.CanSwitchMode)
			{
				this._nextCustomBattleProvider = CustomBattleFactory.CollectNextProvider(typeof(NavalCustomBattleProvider));
				this.SwitchHint = new HintViewModel(new TextObject("{=Jfe53wbr}Switch to {PROVIDER_NAME}", null).SetTextVariable("PROVIDER_NAME", this._nextCustomBattleProvider.GetName()), null);
			}
			this.RefreshValues();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006E50 File Offset: 0x00005050
		private static NavalCustomBattleCompositionData GetBattleCompositionDataFromCompositionGroup(NavalCustomBattleArmyCompositionGroupVM compositionGroup)
		{
			return new NavalCustomBattleCompositionData((float)compositionGroup.RangedInfantryComposition.CompositionValue / 100f);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006E6C File Offset: 0x0000506C
		private static List<BasicCharacterObject>[] GetTroopSelections(NavalCustomBattleArmyCompositionGroupVM armyComposition)
		{
			List<BasicCharacterObject>[] array = new List<BasicCharacterObject>[2];
			array[0] = (from x in armyComposition.MeleeInfantryComposition.TroopTypes
			where x.IsSelected
			select x.Character).ToList<BasicCharacterObject>();
			array[1] = (from x in armyComposition.RangedInfantryComposition.TroopTypes
			where x.IsSelected
			select x.Character).ToList<BasicCharacterObject>();
			return array;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006F35 File Offset: 0x00005135
		public void SetActiveState(bool isActive)
		{
			if (isActive)
			{
				this.EnemySide.UpdateCharacterVisual();
				this.PlayerSide.UpdateCharacterVisual();
				return;
			}
			this.EnemySide.CurrentSelectedCharacter = null;
			this.PlayerSide.CurrentSelectedCharacter = null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006F6C File Offset: 0x0000516C
		private void OnSelectedCharactersChanged()
		{
			NavalCustomBattleSideVM playerSide = this.PlayerSide;
			if (((playerSide != null) ? playerSide.CharacterSelectionGroup : null) != null)
			{
				NavalCustomBattleSideVM enemySide = this.EnemySide;
				if (((enemySide != null) ? enemySide.CharacterSelectionGroup : null) != null)
				{
					NavalCustomBattleCharacterItemVM selectedItem = this.PlayerSide.CharacterSelectionGroup.SelectedItem;
					BasicCharacterObject basicCharacterObject = (selectedItem != null) ? selectedItem.Character : null;
					NavalCustomBattleCharacterItemVM selectedItem2 = this.EnemySide.CharacterSelectionGroup.SelectedItem;
					BasicCharacterObject basicCharacterObject2 = (selectedItem2 != null) ? selectedItem2.Character : null;
					foreach (NavalCustomBattleCharacterItemVM navalCustomBattleCharacterItemVM in this.PlayerSide.CharacterSelectionGroup.ItemList)
					{
						navalCustomBattleCharacterItemVM.CanBeSelected = (navalCustomBattleCharacterItemVM.Character != basicCharacterObject2);
					}
					foreach (NavalCustomBattleCharacterItemVM navalCustomBattleCharacterItemVM2 in this.EnemySide.CharacterSelectionGroup.ItemList)
					{
						navalCustomBattleCharacterItemVM2.CanBeSelected = (navalCustomBattleCharacterItemVM2.Character != basicCharacterObject);
					}
				}
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007084 File Offset: 0x00005284
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.RandomizeButtonText = GameTexts.FindText("str_randomize", null).ToString();
			this.StartButtonText = GameTexts.FindText("str_start", null).ToString();
			this.BackButtonText = GameTexts.FindText("str_back", null).ToString();
			this.SwitchButtonText = GameTexts.FindText("str_switch", null).ToString();
			this.TitleText = GameTexts.FindText("str_naval_custom_battle", null).ToString();
			this.EnemySide.RefreshValues();
			this.PlayerSide.RefreshValues();
			this.MapSelectionGroup.RefreshValues();
			this.GameTypeSelectionGroup.RefreshValues();
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this.TroopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp != null)
			{
				troopTypeSelectionPopUp.RefreshValues();
			}
			NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp = this.ShipSelectionPopUp;
			if (shipSelectionPopUp == null)
			{
				return;
			}
			shipSelectionPopUp.RefreshValues();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007152 File Offset: 0x00005352
		public void ExecuteBack()
		{
			Game.Current.GameStateManager.PopState(0);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00007164 File Offset: 0x00005364
		private NavalCustomBattleData PrepareBattleData()
		{
			BasicCharacterObject selectedCharacter = this.PlayerSide.SelectedCharacter;
			BasicCharacterObject selectedCharacter2 = this.EnemySide.SelectedCharacter;
			int armySize = this.PlayerSide.CompositionGroup.ArmySize;
			int armySize2 = this.EnemySide.CompositionGroup.ArmySize;
			bool isPlayerAttacker = this.GameTypeSelectionGroup.SelectedPlayerSide == NavalCustomBattlePlayerSide.Attacker;
			BasicCultureObject faction = this.PlayerSide.FactionSelectionGroup.SelectedItem.Faction;
			BasicCultureObject faction2 = this.EnemySide.FactionSelectionGroup.SelectedItem.Faction;
			List<IShipOrigin>[] customBattleShipLists = NavalCustomBattleHelper.GetCustomBattleShipLists(this.PlayerSide.ShipSelectionGroup.GetSelectedShips(), this.EnemySide.ShipSelectionGroup.GetSelectedShips());
			int count = customBattleShipLists[0].Count;
			int count2 = customBattleShipLists[1].Count;
			int[] troopCounts = NavalCustomBattleHelper.GetTroopCounts(armySize, count, NavalCustomBattleVM.GetBattleCompositionDataFromCompositionGroup(this.PlayerSide.CompositionGroup));
			int[] troopCounts2 = NavalCustomBattleHelper.GetTroopCounts(armySize2, count2, NavalCustomBattleVM.GetBattleCompositionDataFromCompositionGroup(this.EnemySide.CompositionGroup));
			List<BasicCharacterObject>[] troopSelections = NavalCustomBattleVM.GetTroopSelections(this.PlayerSide.CompositionGroup);
			List<BasicCharacterObject>[] troopSelections2 = NavalCustomBattleVM.GetTroopSelections(this.EnemySide.CompositionGroup);
			List<BasicCharacterObject> list = new List<BasicCharacterObject>();
			foreach (BasicCharacterObject basicCharacterObject in NavalCustomBattleData.Characters)
			{
				if (basicCharacterObject != selectedCharacter && basicCharacterObject != selectedCharacter2)
				{
					list.Add(basicCharacterObject);
				}
			}
			CustomBattleCombatant[] customBattleParties = NavalCustomBattleHelper.GetCustomBattleParties(selectedCharacter, selectedCharacter2, list, faction, troopCounts, troopSelections, count, faction2, troopCounts2, troopSelections2, count2, isPlayerAttacker);
			BasicCharacterObject playerCharacter = selectedCharacter;
			CustomBattleCombatant playerParty = customBattleParties[0];
			List<IShipOrigin> playerShips = customBattleShipLists[0];
			CustomBattleCombatant enemyParty = customBattleParties[1];
			List<IShipOrigin> enemyShips = customBattleShipLists[1];
			NavalCustomBattleMapItemVM selectedMap = this.MapSelectionGroup.SelectedMap;
			return NavalCustomBattleHelper.PrepareBattleData(playerCharacter, playerParty, playerShips, enemyParty, enemyShips, (selectedMap != null) ? selectedMap.MapId : null, this.MapSelectionGroup.SelectedSeasonId, (float)this.MapSelectionGroup.SelectedTimeOfDay, this.MapSelectionGroup.SelectedWindStrength, this.MapSelectionGroup.SelectedWindDirection, this.MapSelectionGroup.SelectedMap.Terrain);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000735C File Offset: 0x0000555C
		public void ExecuteStart()
		{
			NavalCustomBattleHelper.StartGame(this.PrepareBattleData());
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000736C File Offset: 0x0000556C
		public void ExecuteRandomize()
		{
			int targetDeckSize = MBRandom.RandomInt(40, 500);
			this.MapSelectionGroup.RandomizeAll();
			this.GameTypeSelectionGroup.RandomizeAll();
			this.PlayerSide.Randomize(targetDeckSize);
			this.EnemySide.Randomize(targetDeckSize);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000073B4 File Offset: 0x000055B4
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.StartInputKey.OnFinalize();
			this.CancelInputKey.OnFinalize();
			this.ResetInputKey.OnFinalize();
			this.RandomizeInputKey.OnFinalize();
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this.TroopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp != null)
			{
				troopTypeSelectionPopUp.OnFinalize();
			}
			NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp = this.ShipSelectionPopUp;
			if (shipSelectionPopUp == null)
			{
				return;
			}
			shipSelectionPopUp.OnFinalize();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007414 File Offset: 0x00005614
		public void ExecuteSwitchToNextCustomBattle()
		{
			if (this.CanSwitchMode)
			{
				this.ExecuteBack();
				GameStateManager.Current = Module.CurrentModule.GlobalGameStateManager;
				this._nextCustomBattleProvider.StartCustomBattle();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000743E File Offset: 0x0000563E
		private void OnShipFocused(NavalCustomBattleShipItemVM focusedItem)
		{
			this.FocusedShipItem = focusedItem;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00007447 File Offset: 0x00005647
		// (set) Token: 0x06000174 RID: 372 RVA: 0x0000744F File Offset: 0x0000564F
		[DataSourceProperty]
		public NavalCustomBattleTroopTypeSelectionPopUpVM TroopTypeSelectionPopUp
		{
			get
			{
				return this._troopTypeSelectionPopUp;
			}
			set
			{
				if (value != this._troopTypeSelectionPopUp)
				{
					this._troopTypeSelectionPopUp = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleTroopTypeSelectionPopUpVM>(value, "TroopTypeSelectionPopUp");
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000746D File Offset: 0x0000566D
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00007475 File Offset: 0x00005675
		[DataSourceProperty]
		public NavalCustomBattleShipSelectionPopUpVM ShipSelectionPopUp
		{
			get
			{
				return this._shipSelectionPopUp;
			}
			set
			{
				if (value != this._shipSelectionPopUp)
				{
					this._shipSelectionPopUp = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleShipSelectionPopUpVM>(value, "ShipSelectionPopUp");
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00007493 File Offset: 0x00005693
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000749B File Offset: 0x0000569B
		[DataSourceProperty]
		public string RandomizeButtonText
		{
			get
			{
				return this._randomizeButtonText;
			}
			set
			{
				if (value != this._randomizeButtonText)
				{
					this._randomizeButtonText = value;
					base.OnPropertyChangedWithValue<string>(value, "RandomizeButtonText");
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000179 RID: 377 RVA: 0x000074BE File Offset: 0x000056BE
		// (set) Token: 0x0600017A RID: 378 RVA: 0x000074C6 File Offset: 0x000056C6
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000074E9 File Offset: 0x000056E9
		// (set) Token: 0x0600017C RID: 380 RVA: 0x000074F1 File Offset: 0x000056F1
		[DataSourceProperty]
		public string BackButtonText
		{
			get
			{
				return this._backButtonText;
			}
			set
			{
				if (value != this._backButtonText)
				{
					this._backButtonText = value;
					base.OnPropertyChangedWithValue<string>(value, "BackButtonText");
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00007514 File Offset: 0x00005714
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000751C File Offset: 0x0000571C
		[DataSourceProperty]
		public string StartButtonText
		{
			get
			{
				return this._startButtonText;
			}
			set
			{
				if (value != this._startButtonText)
				{
					this._startButtonText = value;
					base.OnPropertyChangedWithValue<string>(value, "StartButtonText");
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000753F File Offset: 0x0000573F
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00007547 File Offset: 0x00005747
		[DataSourceProperty]
		public string SwitchButtonText
		{
			get
			{
				return this._switchButtonText;
			}
			set
			{
				if (value != this._switchButtonText)
				{
					this._switchButtonText = value;
					base.OnPropertyChangedWithValue<string>(value, "SwitchButtonText");
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000756A File Offset: 0x0000576A
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00007572 File Offset: 0x00005772
		[DataSourceProperty]
		public NavalCustomBattleSideVM EnemySide
		{
			get
			{
				return this._enemySide;
			}
			set
			{
				if (value != this._enemySide)
				{
					this._enemySide = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleSideVM>(value, "EnemySide");
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00007590 File Offset: 0x00005790
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00007598 File Offset: 0x00005798
		[DataSourceProperty]
		public NavalCustomBattleSideVM PlayerSide
		{
			get
			{
				return this._playerSide;
			}
			set
			{
				if (value != this._playerSide)
				{
					this._playerSide = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleSideVM>(value, "PlayerSide");
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000075B6 File Offset: 0x000057B6
		// (set) Token: 0x06000186 RID: 390 RVA: 0x000075BE File Offset: 0x000057BE
		[DataSourceProperty]
		public NavalCustomBattleMapSelectionGroupVM MapSelectionGroup
		{
			get
			{
				return this._mapSelectionGroup;
			}
			set
			{
				if (value != this._mapSelectionGroup)
				{
					this._mapSelectionGroup = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleMapSelectionGroupVM>(value, "MapSelectionGroup");
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000075DC File Offset: 0x000057DC
		// (set) Token: 0x06000188 RID: 392 RVA: 0x000075E4 File Offset: 0x000057E4
		[DataSourceProperty]
		public NavalCustomBattleGameTypeSelectionGroupVM GameTypeSelectionGroup
		{
			get
			{
				return this._gameTypeSelectionGroup;
			}
			set
			{
				if (value != this._gameTypeSelectionGroup)
				{
					this._gameTypeSelectionGroup = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleGameTypeSelectionGroupVM>(value, "GameTypeSelectionGroup");
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00007602 File Offset: 0x00005802
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000760A File Offset: 0x0000580A
		[DataSourceProperty]
		public bool CanSwitchMode
		{
			get
			{
				return this._CanSwitchMode;
			}
			set
			{
				if (value != this._CanSwitchMode)
				{
					this._CanSwitchMode = value;
					base.OnPropertyChangedWithValue(value, "CanSwitchMode");
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007628 File Offset: 0x00005828
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00007630 File Offset: 0x00005830
		[DataSourceProperty]
		public HintViewModel SwitchHint
		{
			get
			{
				return this._switchHint;
			}
			set
			{
				if (value != this._switchHint)
				{
					this._switchHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "SwitchHint");
				}
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000764E File Offset: 0x0000584E
		public void SetStartInputKey(HotKey hotkey)
		{
			this.StartInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000765D File Offset: 0x0000585D
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this.TroopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp != null)
			{
				troopTypeSelectionPopUp.SetCancelInputKey(hotkey);
			}
			NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp = this.ShipSelectionPopUp;
			if (shipSelectionPopUp == null)
			{
				return;
			}
			shipSelectionPopUp.SetCloseInputKey(hotkey);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000768F File Offset: 0x0000588F
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this.TroopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp == null)
			{
				return;
			}
			troopTypeSelectionPopUp.SetResetInputKey(hotkey);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000076AF File Offset: 0x000058AF
		public void SetRandomizeInputKey(HotKey hotkey)
		{
			this.RandomizeInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000076BE File Offset: 0x000058BE
		public void SetCycleTierInputKey(HotKey hotkey)
		{
			this.PlayerSide.SetCycleTierInputKey(hotkey);
			this.EnemySide.SetCycleTierInputKey(hotkey);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000076D8 File Offset: 0x000058D8
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000076E0 File Offset: 0x000058E0
		public InputKeyItemVM StartInputKey
		{
			get
			{
				return this._startInputKey;
			}
			set
			{
				if (value != this._startInputKey)
				{
					this._startInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "StartInputKey");
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000076FE File Offset: 0x000058FE
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00007706 File Offset: 0x00005906
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00007724 File Offset: 0x00005924
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000772C File Offset: 0x0000592C
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000774A File Offset: 0x0000594A
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00007752 File Offset: 0x00005952
		public InputKeyItemVM RandomizeInputKey
		{
			get
			{
				return this._randomizeInputKey;
			}
			set
			{
				if (value != this._randomizeInputKey)
				{
					this._randomizeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "RandomizeInputKey");
				}
			}
		}

		// Token: 0x040000A2 RID: 162
		public NavalCustomBattleShipItemVM FocusedShipItem;

		// Token: 0x040000A3 RID: 163
		private readonly ICustomBattleProvider _nextCustomBattleProvider;

		// Token: 0x040000A4 RID: 164
		private NavalCustomBattleTroopTypeSelectionPopUpVM _troopTypeSelectionPopUp;

		// Token: 0x040000A5 RID: 165
		private NavalCustomBattleShipSelectionPopUpVM _shipSelectionPopUp;

		// Token: 0x040000A6 RID: 166
		private NavalCustomBattleSideVM _enemySide;

		// Token: 0x040000A7 RID: 167
		private NavalCustomBattleSideVM _playerSide;

		// Token: 0x040000A8 RID: 168
		private NavalCustomBattleMapSelectionGroupVM _mapSelectionGroup;

		// Token: 0x040000A9 RID: 169
		private NavalCustomBattleGameTypeSelectionGroupVM _gameTypeSelectionGroup;

		// Token: 0x040000AA RID: 170
		private string _randomizeButtonText;

		// Token: 0x040000AB RID: 171
		private string _backButtonText;

		// Token: 0x040000AC RID: 172
		private string _startButtonText;

		// Token: 0x040000AD RID: 173
		private string _switchButtonText;

		// Token: 0x040000AE RID: 174
		private string _titleText;

		// Token: 0x040000AF RID: 175
		private bool _CanSwitchMode;

		// Token: 0x040000B0 RID: 176
		private HintViewModel _switchHint;

		// Token: 0x040000B1 RID: 177
		private InputKeyItemVM _startInputKey;

		// Token: 0x040000B2 RID: 178
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040000B3 RID: 179
		private InputKeyItemVM _resetInputKey;

		// Token: 0x040000B4 RID: 180
		private InputKeyItemVM _randomizeInputKey;
	}
}
