using System;
using System.Collections.Generic;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000093 RID: 147
	[ScriptComponentParams("ship_visual_only", "")]
	public class CosmeticRopeManager : ScriptComponentBehavior
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x00045C84 File Offset: 0x00043E84
		protected override void OnEditorInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00045C8C File Offset: 0x00043E8C
		protected override void OnInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00045C94 File Offset: 0x00043E94
		protected override void OnEditorTick(float dt)
		{
			this.FetchEntities();
			this.HandleLOD();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00045CA2 File Offset: 0x00043EA2
		protected override void OnTickParallel(float dt)
		{
			this.HandleLOD();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00045CAA File Offset: 0x00043EAA
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 4;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00045CB0 File Offset: 0x00043EB0
		private void FetchEntities()
		{
			if (!base.GameEntity.IsInEditorScene())
			{
				base.GameEntity.SetEntityFlags(base.GameEntity.EntityFlags | 536870912);
			}
			this._cosmeticsRopeSegments.Clear();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				WeakGameEntity firstChildEntityWithTag = weakGameEntity.GetFirstChildEntityWithTag("simple_rope_start");
				if (firstChildEntityWithTag.IsValid)
				{
					RopeSegment firstScriptOfType = firstChildEntityWithTag.GetFirstScriptOfType<RopeSegment>();
					if (firstScriptOfType != null)
					{
						this._cosmeticsRopeSegments.Add(firstScriptOfType);
					}
				}
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00045D6C File Offset: 0x00043F6C
		private void HandleLOD()
		{
			Vec3 lastFinalRenderCameraPositionOfScene = base.GameEntity.GetLastFinalRenderCameraPositionOfScene();
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			float num = lastFinalRenderCameraPositionOfScene.DistanceSquared(origin);
			bool flag = num > 10000f;
			bool flag2 = num > 2025f;
			if (this._ropesWereInvisibleLastFrame != flag || this._lodCheckFirstFrame)
			{
				base.GameEntity.SetVisibilityExcludeParents(!flag);
			}
			if (this._ropesWereLinearLastFrame != flag2 || this._lodCheckFirstFrame)
			{
				foreach (RopeSegment ropeSegment in this._cosmeticsRopeSegments)
				{
					ropeSegment.SetLinearMode(flag2);
				}
			}
			this._ropesWereInvisibleLastFrame = flag;
			this._ropesWereLinearLastFrame = flag2;
			this._lodCheckFirstFrame = false;
		}

		// Token: 0x040005E7 RID: 1511
		private const string RopeScriptEntityTag = "simple_rope_start";

		// Token: 0x040005E8 RID: 1512
		private const float InvisibleDistanceSquared = 10000f;

		// Token: 0x040005E9 RID: 1513
		private const float LinearDistanceSquared = 2025f;

		// Token: 0x040005EA RID: 1514
		private List<RopeSegment> _cosmeticsRopeSegments = new List<RopeSegment>();

		// Token: 0x040005EB RID: 1515
		private bool _ropesWereInvisibleLastFrame;

		// Token: 0x040005EC RID: 1516
		private bool _ropesWereLinearLastFrame;

		// Token: 0x040005ED RID: 1517
		private bool _lodCheckFirstFrame = true;
	}
}
