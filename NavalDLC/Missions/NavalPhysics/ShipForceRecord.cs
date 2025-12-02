using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000BC RID: 188
	public struct ShipForceRecord
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00069D57 File Offset: 0x00067F57
		public bool HasLeftOarForces
		{
			get
			{
				return this.LeftOarForces != null && this.LeftOarForces.Count > 0;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00069D71 File Offset: 0x00067F71
		public bool HasRightOarForces
		{
			get
			{
				return this.RightOarForces != null && this.RightOarForces.Count > 0;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00069D8B File Offset: 0x00067F8B
		public bool HasSailForces
		{
			get
			{
				return this.SailForces != null && this.SailForces.Count > 0;
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00069DA5 File Offset: 0x00067FA5
		public ShipForceRecord(MBReadOnlyList<ShipForce> leftOarForces, MBReadOnlyList<ShipForce> rightOarForces, in MBReadOnlyList<ShipForce> sailForces, in ShipForce rudderForce)
		{
			this.LeftOarForces = leftOarForces;
			this.RightOarForces = rightOarForces;
			this.SailForces = sailForces;
			this.RudderForce = rudderForce;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00069DCC File Offset: 0x00067FCC
		public static ShipForceRecord None()
		{
			MBReadOnlyList<ShipForce> leftOarForces = null;
			MBReadOnlyList<ShipForce> rightOarForces = null;
			MBReadOnlyList<ShipForce> mbreadOnlyList = null;
			ShipForce shipForce = ShipForce.None(ShipForce.SourceType.Rudder);
			return new ShipForceRecord(leftOarForces, rightOarForces, ref mbreadOnlyList, ref shipForce);
		}

		// Token: 0x04000896 RID: 2198
		public readonly MBReadOnlyList<ShipForce> LeftOarForces;

		// Token: 0x04000897 RID: 2199
		public readonly MBReadOnlyList<ShipForce> RightOarForces;

		// Token: 0x04000898 RID: 2200
		public readonly MBReadOnlyList<ShipForce> SailForces;

		// Token: 0x04000899 RID: 2201
		public readonly ShipForce RudderForce;
	}
}
