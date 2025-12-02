using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000AA RID: 170
	public class RopePile : ScriptComponentBehavior
	{
		// Token: 0x06000C64 RID: 3172 RVA: 0x000604A7 File Offset: 0x0005E6A7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | 2;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000604B4 File Offset: 0x0005E6B4
		protected override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
			base.GameEntity.GetFirstMesh().SetupAdditionalBoneBuffer(1);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000604E4 File Offset: 0x0005E6E4
		protected override void OnTick(float dt)
		{
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			Mat3 mat = new Mat3(ref this.point0, ref this.point1, ref this.point2);
			MatrixFrame matrixFrame = new MatrixFrame(ref mat, ref this.point3);
			firstMesh.SetAdditionalBoneFrame(0, ref matrixFrame);
			Vec3 vectorArgument = firstMesh.GetVectorArgument();
			vectorArgument.z = this.factor;
			firstMesh.SetVectorArgument(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
		}

		// Token: 0x040007AF RID: 1967
		public Vec3 point0 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x040007B0 RID: 1968
		public Vec3 point1 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x040007B1 RID: 1969
		public Vec3 point2 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x040007B2 RID: 1970
		public Vec3 point3 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x040007B3 RID: 1971
		public float factor;
	}
}
