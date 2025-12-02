using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.View
{
	// Token: 0x0200000D RID: 13
	public class PirateSpawnPoint : ScriptComponentBehavior
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00004E74 File Offset: 0x00003074
		public Vec2 GetPosition()
		{
			return base.GameEntity.GlobalPosition.AsVec2;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004E97 File Offset: 0x00003097
		protected override void OnInit()
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004E99 File Offset: 0x00003099
		protected override void OnEditorInit()
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004E9B File Offset: 0x0000309B
		protected override void OnSceneSave(string saveFolder)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004EA0 File Offset: 0x000030A0
		protected override void OnEditorTick(float dt)
		{
			if (this.ToggleDebugRadius || MBEditor.IsEntitySelected(base.GameEntity))
			{
				Scene scene = base.Scene;
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				float radius = this.Radius;
				Color red = Colors.Red;
				DebugExtensions.RenderDebugCircleOnTerrain(scene, globalFrame, radius, red.ToUnsignedInteger(), true, false);
			}
		}

		// Token: 0x0400001C RID: 28
		public string ClanStringId;

		// Token: 0x0400001D RID: 29
		public bool ToggleDebugRadius;

		// Token: 0x0400001E RID: 30
		public float Radius = 10f;
	}
}
