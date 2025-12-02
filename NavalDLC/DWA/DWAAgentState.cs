using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x0200012F RID: 303
	public struct DWAAgentState
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x00088B88 File Offset: 0x00086D88
		public Vec2 ShapeCenter
		{
			get
			{
				return this.Position + this.Direction * this.ShapeOffset.Y - this.Direction.LeftVec() * this.ShapeOffset.X * this.ShapeHalfSize.X;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x00088BE6 File Offset: 0x00086DE6
		public float MaxExtent
		{
			get
			{
				return MathF.Max(this.ShapeHalfSize.x, this.ShapeHalfSize.y);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x00088C03 File Offset: 0x00086E03
		public float MinExtent
		{
			get
			{
				return MathF.Min(this.ShapeHalfSize.x, this.ShapeHalfSize.y);
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00088C20 File Offset: 0x00086E20
		public Vec3 Position3D
		{
			get
			{
				return this.Position.ToVec3(this.PositionZ);
			}
		}

		// Token: 0x04000A33 RID: 2611
		public Vec2 Position;

		// Token: 0x04000A34 RID: 2612
		public float PositionZ;

		// Token: 0x04000A35 RID: 2613
		public Vec2 Direction;

		// Token: 0x04000A36 RID: 2614
		public Vec2 LinearVelocity;

		// Token: 0x04000A37 RID: 2615
		public float AngularVelocity;

		// Token: 0x04000A38 RID: 2616
		public float LinearAcceleration;

		// Token: 0x04000A39 RID: 2617
		public float AngularAcceleration;

		// Token: 0x04000A3A RID: 2618
		public Vec2 ShapeOffset;

		// Token: 0x04000A3B RID: 2619
		public Vec2 ShapeHalfSize;
	}
}
