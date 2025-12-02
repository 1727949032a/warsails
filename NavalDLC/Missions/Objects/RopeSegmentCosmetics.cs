using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009B RID: 155
	[ScriptComponentParams("ship_visual_only", "rope_segment_cosmetics")]
	internal class RopeSegmentCosmetics : ScriptComponentBehavior
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00050DF7 File Offset: 0x0004EFF7
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00050DFF File Offset: 0x0004EFFF
		public bool IsBurningNode { get; private set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00050E08 File Offset: 0x0004F008
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x00050E10 File Offset: 0x0004F010
		public float RopeLocalPosition
		{
			get
			{
				return this._ropeLocalPosition;
			}
			set
			{
				this._ropeLocalPosition = value;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00050E19 File Offset: 0x0004F019
		protected override void OnInit()
		{
			base.OnInit();
			this.FetchEntities();
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00050E27 File Offset: 0x0004F027
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this.FetchEntities();
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00050E35 File Offset: 0x0004F035
		protected override void OnEditorTick(float dt)
		{
			this.FetchEntities();
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00050E40 File Offset: 0x0004F040
		private void FetchEntities()
		{
			this.IsBurningNode = base.GameEntity.HasTag("burning_node");
		}

		// Token: 0x040006A3 RID: 1699
		[EditableScriptComponentVariable(true, "Normalized Location wrt Rope")]
		private float _ropeLocalPosition = 0.5f;
	}
}
