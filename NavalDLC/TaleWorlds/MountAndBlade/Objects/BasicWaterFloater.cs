using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x02000010 RID: 16
	internal class BasicWaterFloater : ScriptComponentBehavior
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00005C26 File Offset: 0x00003E26
		protected override void OnInit()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005C28 File Offset: 0x00003E28
		protected override void OnTick(float dt)
		{
			this.Float();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005C30 File Offset: 0x00003E30
		protected override void OnEditorInit()
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005C32 File Offset: 0x00003E32
		protected override void OnEditorTick(float dt)
		{
			this.Float();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005C3C File Offset: 0x00003E3C
		private void Float()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			globalFrame.origin.z = base.Scene.GetWaterLevelAtPosition(globalFrame.origin.AsVec2, true, false);
			base.GameEntity.SetGlobalFrame(ref globalFrame, true);
		}
	}
}
