using System;

namespace NavalDLC.DWA
{
	// Token: 0x02000131 RID: 305
	internal struct DWAFloatPair
	{
		// Token: 0x060013A2 RID: 5026 RVA: 0x00088C33 File Offset: 0x00086E33
		internal DWAFloatPair(float a, float b)
		{
			this._a = a;
			this._b = b;
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00088C43 File Offset: 0x00086E43
		public static bool operator <(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return pair1._a < pair2._a || (pair2._a >= pair1._a && pair1._b < pair2._b);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00088C73 File Offset: 0x00086E73
		public static bool operator <=(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return (pair1._a == pair2._a && pair1._b == pair2._b) || pair1 < pair2;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x00088C9A File Offset: 0x00086E9A
		public static bool operator >(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return !(pair1 <= pair2);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00088CA6 File Offset: 0x00086EA6
		public static bool operator >=(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return !(pair1 < pair2);
		}

		// Token: 0x04000A44 RID: 2628
		private float _a;

		// Token: 0x04000A45 RID: 2629
		private float _b;
	}
}
