using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000005 RID: 5
	public struct NavalCustomBattleSceneData
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002D17 File Offset: 0x00000F17
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002D1F File Offset: 0x00000F1F
		public string SceneID { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002D28 File Offset: 0x00000F28
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002D30 File Offset: 0x00000F30
		public TextObject Name { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002D39 File Offset: 0x00000F39
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002D41 File Offset: 0x00000F41
		public TerrainType Terrain { get; private set; }

		// Token: 0x06000032 RID: 50 RVA: 0x00002D4A File Offset: 0x00000F4A
		public NavalCustomBattleSceneData(string sceneID, TextObject name, TerrainType terrain)
		{
			this.SceneID = sceneID;
			this.Name = name;
			this.Terrain = terrain;
		}
	}
}
