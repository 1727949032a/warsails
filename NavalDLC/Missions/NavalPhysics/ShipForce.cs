using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000BB RID: 187
	public struct ShipForce
	{
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00069C98 File Offset: 0x00067E98
		public bool IsApplicable
		{
			get
			{
				return this.Force.IsValid && this.Force.IsNonZero;
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00069CB4 File Offset: 0x00067EB4
		public ShipForce(in Vec3 localPosition, in Vec3 force, ShipForce.SourceType source, float gamifiedForceMultiplier)
		{
			this.LocalPosition = localPosition;
			this.Force = new Vec3(force, 0f);
			this.Source = source;
			this.GamifiedForceMultiplier = gamifiedForceMultiplier;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00069CE7 File Offset: 0x00067EE7
		public ShipForce(ShipForce.SourceType source)
		{
			this.LocalPosition = Vec3.Zero;
			this.Force = Vec3.Zero;
			this.Source = source;
			this.GamifiedForceMultiplier = 1f;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00069D11 File Offset: 0x00067F11
		public void ComputeRealisticAndGamifiedForceComponents(out Vec3 realisticForce, out Vec3 gamifiedForce)
		{
			realisticForce = this.Force / this.GamifiedForceMultiplier;
			gamifiedForce = realisticForce * (this.GamifiedForceMultiplier - 1f);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00069D47 File Offset: 0x00067F47
		public static ShipForce None()
		{
			return new ShipForce(ShipForce.SourceType.None);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00069D4F File Offset: 0x00067F4F
		public static ShipForce None(ShipForce.SourceType source)
		{
			return new ShipForce(source);
		}

		// Token: 0x04000892 RID: 2194
		public readonly Vec3 LocalPosition;

		// Token: 0x04000893 RID: 2195
		public Vec3 Force;

		// Token: 0x04000894 RID: 2196
		public readonly ShipForce.SourceType Source;

		// Token: 0x04000895 RID: 2197
		public readonly float GamifiedForceMultiplier;

		// Token: 0x02000218 RID: 536
		public enum SourceType
		{
			// Token: 0x04000EF6 RID: 3830
			None,
			// Token: 0x04000EF7 RID: 3831
			Sail,
			// Token: 0x04000EF8 RID: 3832
			Oar,
			// Token: 0x04000EF9 RID: 3833
			Rudder
		}
	}
}
