using System;
using NavalDLC;
using NavalDLC.Map;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x02000011 RID: 17
	internal class CampaignMapAmbientOccluder : ScriptComponentBehavior
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00005C98 File Offset: 0x00003E98
		protected override void OnInit()
		{
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			int num = MathF.Max(NavalDLCManager.Instance.GameModels.MapStormModel.MaximumNumberOfStorms, 16);
			firstMesh.SetupAdditionalBoneBuffer(num);
			for (int i = 0; i < num; i++)
			{
				MatrixFrame zero = MatrixFrame.Zero;
				firstMesh.SetAdditionalBoneFrame(i, ref zero);
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005CF4 File Offset: 0x00003EF4
		protected override void OnTick(float dt)
		{
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			int i = 0;
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				Vec3 vec = new Vec3(60f, 0f, 0f, -1f);
				identity.Scale(ref vec);
				identity.origin = storm.CurrentPosition.ToVec3(0f);
				firstMesh.SetAdditionalBoneFrame(i, ref identity);
				i++;
			}
			int num = MathF.Max(NavalDLCManager.Instance.GameModels.MapStormModel.MaximumNumberOfStorms, 16);
			while (i < num)
			{
				MatrixFrame zero = MatrixFrame.Zero;
				firstMesh.SetAdditionalBoneFrame(i, ref zero);
				i++;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005DE8 File Offset: 0x00003FE8
		protected override void OnEditorInit()
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005DEA File Offset: 0x00003FEA
		protected override void OnEditorTick(float dt)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005DEC File Offset: 0x00003FEC
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}
	}
}
