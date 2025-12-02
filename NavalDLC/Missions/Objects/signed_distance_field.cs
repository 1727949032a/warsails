using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A5 RID: 165
	[ScriptComponentParams("ship_visual_only", "")]
	public class signed_distance_field : ScriptComponentBehavior
	{
		// Token: 0x06000C27 RID: 3111 RVA: 0x0005C25B File Offset: 0x0005A45B
		public void DummyFunc()
		{
			Debug.Print(this._visualizeSDF.ToString(), 0, 12, 17592186044416UL);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0005C279 File Offset: 0x0005A479
		private signed_distance_field()
		{
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0005C288 File Offset: 0x0005A488
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 4;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0005C28C File Offset: 0x0005A48C
		protected override void OnInit()
		{
			if (base.GameEntity.IsGhostObject())
			{
				return;
			}
			this._sdfIndex = base.GameEntity.RegisterWaterSDFClip(this._sdfTexture);
			this.SetSDFParams();
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0005C2CC File Offset: 0x0005A4CC
		protected override void OnEditorInit()
		{
			if (base.GameEntity.IsGhostObject())
			{
				return;
			}
			this._sdfIndex = base.GameEntity.RegisterWaterSDFClip(this._sdfTexture);
			this.SetSDFParams();
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0005C30A File Offset: 0x0005A50A
		protected override void OnTickParallel(float dt)
		{
			this.SetSDFParams();
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0005C312 File Offset: 0x0005A512
		protected override void OnEditorVariableChanged(string variableName)
		{
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0005C314 File Offset: 0x0005A514
		protected override void OnRemoved(int removeReason)
		{
			if (this._sdfIndex != -1)
			{
				base.GameEntity.DeRegisterWaterSDFClip(this._sdfIndex);
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0005C340 File Offset: 0x0005A540
		private MatrixFrame ComputeBBOXFrame(ref Vec3 sdfBBExtend)
		{
			Vec3 vec = default(Vec3);
			Vec3 vec2 = default(Vec3);
			this._sdfTexture.GetSDFBoundingBoxData(ref vec, ref vec2);
			BoundingBox boundingBox = default(BoundingBox);
			boundingBox.BeginRelaxation();
			boundingBox.RelaxMinMaxWithPoint(ref vec);
			boundingBox.RelaxMinMaxWithPoint(ref vec2);
			boundingBox.RecomputeRadius();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = boundingBox.center;
			sdfBBExtend = boundingBox.max - boundingBox.min;
			identity.rotation.s = identity.rotation.s * (sdfBBExtend.x * 0.5f);
			identity.rotation.f = identity.rotation.f * (sdfBBExtend.y * 0.5f);
			identity.rotation.u = identity.rotation.u * (sdfBBExtend.z * 0.5f);
			return identity;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0005C438 File Offset: 0x0005A638
		private void SetSDFParams()
		{
			if (this._sdfTexture != null && this._sdfIndex != -1)
			{
				Vec3 vec = default(Vec3);
				MatrixFrame matrixFrame = this.ComputeBBOXFrame(ref vec);
				matrixFrame = base.GameEntity.GetGlobalFrame().TransformToParent(ref matrixFrame);
				matrixFrame.Fill();
				MatrixFrame matrixFrame2 = matrixFrame.Inverse();
				matrixFrame2.Fill();
				base.GameEntity.SetWaterSDFClipData(this._sdfIndex, ref matrixFrame2, base.GameEntity.IsVisibleIncludeParents());
			}
		}

		// Token: 0x04000761 RID: 1889
		[EditableScriptComponentVariable(true, "SDF Texture")]
		private Texture _sdfTexture;

		// Token: 0x04000762 RID: 1890
		[EditableScriptComponentVariable(true, "Visualize SDF")]
		private bool _visualizeSDF;

		// Token: 0x04000763 RID: 1891
		private int _sdfIndex = -1;
	}
}
