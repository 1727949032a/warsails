using System;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000010 RID: 16
	public class NavalCustomBattleFactionSelectionVM : ViewModel
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00003FE0 File Offset: 0x000021E0
		public NavalCustomBattleFactionSelectionVM(Action<BasicCultureObject> onSelectionChanged)
		{
			this._onSelectionChanged = onSelectionChanged;
			this.Factions = new MBBindingList<NavalCustomBattleFactionItemVM>();
			foreach (BasicCultureObject faction in NavalCustomBattleData.Factions)
			{
				this.Factions.Add(new NavalCustomBattleFactionItemVM(faction, new Action<NavalCustomBattleFactionItemVM>(this.OnFactionSelected)));
			}
			this.SelectFaction(0);
			this.RefreshValues();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004068 File Offset: 0x00002268
		public override void RefreshValues()
		{
			base.RefreshValues();
			NavalCustomBattleFactionItemVM selectedItem = this.SelectedItem;
			this.SelectedFactionName = ((selectedItem != null) ? selectedItem.Faction.Name.ToString() : null);
			this.Factions.ApplyActionOnAllItems(delegate(NavalCustomBattleFactionItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000040C7 File Offset: 0x000022C7
		public void SelectFaction(int index)
		{
			if (index >= 0 && index < this.Factions.Count)
			{
				this.SelectedItem = this.Factions[index];
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000040F4 File Offset: 0x000022F4
		public void ExecuteRandomize()
		{
			int index = MBRandom.RandomInt(this.Factions.Count);
			this.SelectFaction(index);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004119 File Offset: 0x00002319
		private void OnFactionSelected(NavalCustomBattleFactionItemVM faction)
		{
			this.SelectedItem = faction;
			this._onSelectionChanged(faction.Faction);
			this.SelectedFactionName = this.SelectedItem.Faction.Name.ToString();
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000414E File Offset: 0x0000234E
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00004156 File Offset: 0x00002356
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleFactionItemVM> Factions
		{
			get
			{
				return this._factions;
			}
			set
			{
				if (value != this._factions)
				{
					this._factions = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleFactionItemVM>>(value, "Factions");
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004174 File Offset: 0x00002374
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000417C File Offset: 0x0000237C
		[DataSourceProperty]
		public string SelectedFactionName
		{
			get
			{
				return this._selectedFactionName;
			}
			set
			{
				if (value != this._selectedFactionName)
				{
					this._selectedFactionName = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectedFactionName");
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000419F File Offset: 0x0000239F
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000041A8 File Offset: 0x000023A8
		[DataSourceProperty]
		public NavalCustomBattleFactionItemVM SelectedItem
		{
			get
			{
				return this._selectedItem;
			}
			set
			{
				if (value != this._selectedItem)
				{
					if (this._selectedItem != null)
					{
						this._selectedItem.IsSelected = false;
					}
					this._selectedItem = value;
					base.OnPropertyChangedWithValue<NavalCustomBattleFactionItemVM>(value, "SelectedItem");
					if (this._selectedItem != null)
					{
						this._selectedItem.IsSelected = true;
					}
				}
			}
		}

		// Token: 0x0400003F RID: 63
		private Action<BasicCultureObject> _onSelectionChanged;

		// Token: 0x04000040 RID: 64
		private MBBindingList<NavalCustomBattleFactionItemVM> _factions;

		// Token: 0x04000041 RID: 65
		private string _selectedFactionName;

		// Token: 0x04000042 RID: 66
		private NavalCustomBattleFactionItemVM _selectedItem;
	}
}
