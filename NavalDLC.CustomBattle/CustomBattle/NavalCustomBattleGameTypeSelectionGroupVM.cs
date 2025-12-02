using System;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000011 RID: 17
	public class NavalCustomBattleGameTypeSelectionGroupVM : ViewModel
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000041F9 File Offset: 0x000023F9
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004201 File Offset: 0x00002401
		public NavalCustomBattlePlayerSide SelectedPlayerSide { get; private set; }

		// Token: 0x06000095 RID: 149 RVA: 0x0000420A File Offset: 0x0000240A
		public NavalCustomBattleGameTypeSelectionGroupVM()
		{
			this.PlayerSideSelection = new SelectorVM<NavalCustomBattlePlayerSideItemVM>(0, new Action<SelectorVM<NavalCustomBattlePlayerSideItemVM>>(this.OnPlayerSideSelection));
			this.RefreshValues();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004230 File Offset: 0x00002430
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.PlayerSideText = new TextObject("{=P3rMg4uZ}Player Side", null).ToString();
			this.PlayerSideSelection.ItemList.Clear();
			foreach (Tuple<string, NavalCustomBattlePlayerSide> tuple in NavalCustomBattleData.PlayerSides)
			{
				this.PlayerSideSelection.AddItem(new NavalCustomBattlePlayerSideItemVM(tuple.Item1, tuple.Item2));
			}
			this.PlayerSideSelection.SelectedIndex = 0;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000042CC File Offset: 0x000024CC
		public void RandomizeAll()
		{
			this.PlayerSideSelection.ExecuteRandomize();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000042D9 File Offset: 0x000024D9
		private void OnPlayerSideSelection(SelectorVM<NavalCustomBattlePlayerSideItemVM> selector)
		{
			this.SelectedPlayerSide = selector.SelectedItem.PlayerSide;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000042EC File Offset: 0x000024EC
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000042F4 File Offset: 0x000024F4
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattlePlayerSideItemVM> PlayerSideSelection
		{
			get
			{
				return this._playerSideSelection;
			}
			set
			{
				if (value != this._playerSideSelection)
				{
					this._playerSideSelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattlePlayerSideItemVM>>(value, "PlayerSideSelection");
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004312 File Offset: 0x00002512
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000431A File Offset: 0x0000251A
		[DataSourceProperty]
		public string PlayerSideText
		{
			get
			{
				return this._playerSideText;
			}
			set
			{
				if (value != this._playerSideText)
				{
					this._playerSideText = value;
					base.OnPropertyChangedWithValue<string>(value, "PlayerSideText");
				}
			}
		}

		// Token: 0x04000044 RID: 68
		private SelectorVM<NavalCustomBattlePlayerSideItemVM> _playerSideSelection;

		// Token: 0x04000045 RID: 69
		private string _playerSideText;
	}
}
