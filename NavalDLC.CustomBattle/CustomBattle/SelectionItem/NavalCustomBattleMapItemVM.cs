using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x0200001E RID: 30
	public class NavalCustomBattleMapItemVM : SelectorItemVM
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000786B File Offset: 0x00005A6B
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00007873 File Offset: 0x00005A73
		public string MapName { get; private set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000787C File Offset: 0x00005A7C
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00007884 File Offset: 0x00005A84
		public string MapId { get; private set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000788D File Offset: 0x00005A8D
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00007895 File Offset: 0x00005A95
		public TerrainType Terrain { get; private set; }

		// Token: 0x060001AC RID: 428 RVA: 0x0000789E File Offset: 0x00005A9E
		public NavalCustomBattleMapItemVM(string mapName, string mapId, TerrainType terrain) : base(mapName)
		{
			this.MapName = mapName;
			this.MapId = mapId;
			this.NameText = mapName;
			this.Terrain = terrain;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000078C4 File Offset: 0x00005AC4
		public void UpdateSearchedText(string searchedText)
		{
			this._searchedText = searchedText;
			string text = null;
			if (this.MapName.IndexOf(this._searchedText, StringComparison.OrdinalIgnoreCase) != -1)
			{
				text = this.MapName.Substring(this.MapName.IndexOf(this._searchedText, StringComparison.OrdinalIgnoreCase), this._searchedText.Length);
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.NameText = this.MapName.Replace(text, "<a>" + text + "</a>");
				return;
			}
			this.NameText = this.MapName;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000794F File Offset: 0x00005B4F
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00007957 File Offset: 0x00005B57
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (this._nameText != value)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x040000BB RID: 187
		private string _searchedText;

		// Token: 0x040000BF RID: 191
		public string _nameText;
	}
}
