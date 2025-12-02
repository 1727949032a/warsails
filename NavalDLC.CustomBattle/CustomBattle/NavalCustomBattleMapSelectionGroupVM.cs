using System;
using System.Collections.Generic;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000013 RID: 19
	public class NavalCustomBattleMapSelectionGroupVM : ViewModel
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004A2F File Offset: 0x00002C2F
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004A37 File Offset: 0x00002C37
		public int SelectedTimeOfDay { get; private set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004A40 File Offset: 0x00002C40
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004A48 File Offset: 0x00002C48
		public float SelectedWindStrength { get; private set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004A51 File Offset: 0x00002C51
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00004A59 File Offset: 0x00002C59
		public NavalCustomBattleWindConfig.Direction SelectedWindDirection { get; private set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004A62 File Offset: 0x00002C62
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00004A6A File Offset: 0x00002C6A
		public string SelectedSeasonId { get; private set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004A73 File Offset: 0x00002C73
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00004A7B File Offset: 0x00002C7B
		public NavalCustomBattleMapItemVM SelectedMap { get; private set; }

		// Token: 0x060000AF RID: 175 RVA: 0x00004A84 File Offset: 0x00002C84
		public NavalCustomBattleMapSelectionGroupVM()
		{
			this.MapSelection = new SelectorVM<NavalCustomBattleMapItemVM>(0, new Action<SelectorVM<NavalCustomBattleMapItemVM>>(this.OnMapSelection));
			this.SeasonSelection = new SelectorVM<NavalCustomBattleSeasonItemVM>(0, new Action<SelectorVM<NavalCustomBattleSeasonItemVM>>(this.OnSeasonSelection));
			this.TimeOfDaySelection = new SelectorVM<NavalCustomBattleTimeOfDayItemVM>(0, new Action<SelectorVM<NavalCustomBattleTimeOfDayItemVM>>(this.OnTimeOfDaySelection));
			this.WindStrengthSelection = new SelectorVM<NavalCustomBattleWindStrengthItemVM>(0, new Action<SelectorVM<NavalCustomBattleWindStrengthItemVM>>(this.OnWindStrengthSelection));
			this.WindDirectionSelection = new SelectorVM<NavalCustomBattleWindDirectionItemVM>(0, new Action<SelectorVM<NavalCustomBattleWindDirectionItemVM>>(this.OnWindDirectionSelection));
			this.RefreshValues();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004B18 File Offset: 0x00002D18
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=customgametitle}Map", null).ToString();
			this.MapText = new TextObject("{=customgamemapname}Map", null).ToString();
			this.SeasonText = new TextObject("{=xTzDM5XE}Season", null).ToString();
			this.TimeOfDayText = new TextObject("{=DszSWnc3}Time of Day", null).ToString();
			this.WindStrengthText = new TextObject("{=bbwr1vdO}Wind Strength", null).ToString();
			this.WindDirectionText = new TextObject("{=CFUowjPd}Wind Direction", null).ToString();
			this.MapSelection.ItemList.Clear();
			this.SeasonSelection.ItemList.Clear();
			this.TimeOfDaySelection.ItemList.Clear();
			this.WindStrengthSelection.ItemList.Clear();
			this.WindDirectionSelection.ItemList.Clear();
			foreach (NavalCustomBattleMapItemVM navalCustomBattleMapItemVM in this.GetAvailableMaps())
			{
				this.MapSelection.AddItem(new NavalCustomBattleMapItemVM(navalCustomBattleMapItemVM.MapName, navalCustomBattleMapItemVM.MapId, navalCustomBattleMapItemVM.Terrain));
			}
			foreach (Tuple<string, string> tuple in NavalCustomBattleData.Seasons)
			{
				this.SeasonSelection.AddItem(new NavalCustomBattleSeasonItemVM(tuple.Item1, tuple.Item2));
			}
			foreach (Tuple<string, NavalCustomBattleTimeOfDay> tuple2 in NavalCustomBattleData.TimesOfDay)
			{
				this.TimeOfDaySelection.AddItem(new NavalCustomBattleTimeOfDayItemVM(tuple2.Item1, (int)tuple2.Item2));
			}
			foreach (Tuple<string, float> tuple3 in NavalCustomBattleData.WindStrengths)
			{
				this.WindStrengthSelection.AddItem(new NavalCustomBattleWindStrengthItemVM(tuple3.Item1, tuple3.Item2));
			}
			foreach (Tuple<string, NavalCustomBattleWindConfig.Direction> tuple4 in NavalCustomBattleData.WindDirections)
			{
				this.WindDirectionSelection.AddItem(new NavalCustomBattleWindDirectionItemVM(tuple4.Item1, tuple4.Item2));
			}
			this.MapSelection.SelectedIndex = 0;
			this.SeasonSelection.SelectedIndex = 0;
			this.TimeOfDaySelection.SelectedIndex = 0;
			this.WindStrengthSelection.SelectedIndex = 0;
			this.WindDirectionSelection.SelectedIndex = 0;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004DF8 File Offset: 0x00002FF8
		private List<NavalCustomBattleMapItemVM> GetAvailableMaps()
		{
			List<NavalCustomBattleMapItemVM> list = new List<NavalCustomBattleMapItemVM>();
			if (NavalCustomGame.Current != null)
			{
				foreach (NavalCustomBattleSceneData navalCustomBattleSceneData in NavalCustomGame.Current.CustomBattleScenes)
				{
					NavalCustomBattleMapItemVM item = new NavalCustomBattleMapItemVM(navalCustomBattleSceneData.Name.ToString(), navalCustomBattleSceneData.SceneID, navalCustomBattleSceneData.Terrain);
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004E78 File Offset: 0x00003078
		private void OnMapSelection(SelectorVM<NavalCustomBattleMapItemVM> selector)
		{
			this.SelectedMap = selector.SelectedItem;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004E86 File Offset: 0x00003086
		private void OnSeasonSelection(SelectorVM<NavalCustomBattleSeasonItemVM> selector)
		{
			this.SelectedSeasonId = selector.SelectedItem.SeasonId;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004E99 File Offset: 0x00003099
		private void OnTimeOfDaySelection(SelectorVM<NavalCustomBattleTimeOfDayItemVM> selector)
		{
			this.SelectedTimeOfDay = selector.SelectedItem.TimeOfDay;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004EAC File Offset: 0x000030AC
		private void OnWindStrengthSelection(SelectorVM<NavalCustomBattleWindStrengthItemVM> selector)
		{
			this.SelectedWindStrength = selector.SelectedItem.WindStrength;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004EBF File Offset: 0x000030BF
		private void OnWindDirectionSelection(SelectorVM<NavalCustomBattleWindDirectionItemVM> selector)
		{
			this.SelectedWindDirection = selector.SelectedItem.WindDirection;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004ED2 File Offset: 0x000030D2
		public void RandomizeAll()
		{
			this.MapSelection.ExecuteRandomize();
			this.SeasonSelection.ExecuteRandomize();
			this.TimeOfDaySelection.ExecuteRandomize();
			this.WindStrengthSelection.ExecuteRandomize();
			this.WindDirectionSelection.ExecuteRandomize();
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004F0B File Offset: 0x0000310B
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004F13 File Offset: 0x00003113
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleMapItemVM> MapSelection
		{
			get
			{
				return this._mapSelection;
			}
			set
			{
				if (value != this._mapSelection)
				{
					this._mapSelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleMapItemVM>>(value, "MapSelection");
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004F31 File Offset: 0x00003131
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004F39 File Offset: 0x00003139
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleSeasonItemVM> SeasonSelection
		{
			get
			{
				return this._seasonSelection;
			}
			set
			{
				if (value != this._seasonSelection)
				{
					this._seasonSelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleSeasonItemVM>>(value, "SeasonSelection");
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004F57 File Offset: 0x00003157
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00004F5F File Offset: 0x0000315F
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleTimeOfDayItemVM> TimeOfDaySelection
		{
			get
			{
				return this._timeOfDaySelection;
			}
			set
			{
				if (value != this._timeOfDaySelection)
				{
					this._timeOfDaySelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleTimeOfDayItemVM>>(value, "TimeOfDaySelection");
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00004F7D File Offset: 0x0000317D
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00004F85 File Offset: 0x00003185
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleWindStrengthItemVM> WindStrengthSelection
		{
			get
			{
				return this._windStrengthSelection;
			}
			set
			{
				if (value != this._windStrengthSelection)
				{
					this._windStrengthSelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleWindStrengthItemVM>>(value, "WindStrengthSelection");
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004FA3 File Offset: 0x000031A3
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004FAB File Offset: 0x000031AB
		[DataSourceProperty]
		public SelectorVM<NavalCustomBattleWindDirectionItemVM> WindDirectionSelection
		{
			get
			{
				return this._windDirectionSelection;
			}
			set
			{
				if (value != this._windDirectionSelection)
				{
					this._windDirectionSelection = value;
					base.OnPropertyChangedWithValue<SelectorVM<NavalCustomBattleWindDirectionItemVM>>(value, "WindDirectionSelection");
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00004FC9 File Offset: 0x000031C9
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00004FD1 File Offset: 0x000031D1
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004FF4 File Offset: 0x000031F4
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00004FFC File Offset: 0x000031FC
		[DataSourceProperty]
		public string MapText
		{
			get
			{
				return this._mapText;
			}
			set
			{
				if (value != this._mapText)
				{
					this._mapText = value;
					base.OnPropertyChangedWithValue<string>(value, "MapText");
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000501F File Offset: 0x0000321F
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005027 File Offset: 0x00003227
		[DataSourceProperty]
		public string SeasonText
		{
			get
			{
				return this._seasonText;
			}
			set
			{
				if (value != this._seasonText)
				{
					this._seasonText = value;
					base.OnPropertyChangedWithValue<string>(value, "SeasonText");
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000504A File Offset: 0x0000324A
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005052 File Offset: 0x00003252
		[DataSourceProperty]
		public string TimeOfDayText
		{
			get
			{
				return this._timeOfDayText;
			}
			set
			{
				if (value != this._timeOfDayText)
				{
					this._timeOfDayText = value;
					base.OnPropertyChangedWithValue<string>(value, "TimeOfDayText");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00005075 File Offset: 0x00003275
		// (set) Token: 0x060000CB RID: 203 RVA: 0x0000507D File Offset: 0x0000327D
		[DataSourceProperty]
		public string WindStrengthText
		{
			get
			{
				return this._windStrengthText;
			}
			set
			{
				if (value != this._windStrengthText)
				{
					this._windStrengthText = value;
					base.OnPropertyChangedWithValue<string>(value, "WindStrengthText");
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000050A0 File Offset: 0x000032A0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000050A8 File Offset: 0x000032A8
		[DataSourceProperty]
		public string WindDirectionText
		{
			get
			{
				return this._windDirectionText;
			}
			set
			{
				if (value != this._windDirectionText)
				{
					this._windDirectionText = value;
					base.OnPropertyChangedWithValue<string>(value, "WindDirectionText");
				}
			}
		}

		// Token: 0x04000059 RID: 89
		private SelectorVM<NavalCustomBattleMapItemVM> _mapSelection;

		// Token: 0x0400005A RID: 90
		private SelectorVM<NavalCustomBattleSeasonItemVM> _seasonSelection;

		// Token: 0x0400005B RID: 91
		private SelectorVM<NavalCustomBattleTimeOfDayItemVM> _timeOfDaySelection;

		// Token: 0x0400005C RID: 92
		private SelectorVM<NavalCustomBattleWindStrengthItemVM> _windStrengthSelection;

		// Token: 0x0400005D RID: 93
		private SelectorVM<NavalCustomBattleWindDirectionItemVM> _windDirectionSelection;

		// Token: 0x0400005E RID: 94
		private string _titleText;

		// Token: 0x0400005F RID: 95
		private string _mapText;

		// Token: 0x04000060 RID: 96
		private string _seasonText;

		// Token: 0x04000061 RID: 97
		private string _timeOfDayText;

		// Token: 0x04000062 RID: 98
		private string _windStrengthText;

		// Token: 0x04000063 RID: 99
		private string _windDirectionText;
	}
}
