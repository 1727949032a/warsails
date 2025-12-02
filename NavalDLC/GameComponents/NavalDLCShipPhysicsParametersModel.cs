using System;
using NavalDLC.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000120 RID: 288
	public class NavalDLCShipPhysicsParametersModel : ShipPhysicsParametersModel
	{
		// Token: 0x0600131B RID: 4891 RVA: 0x00086391 File Offset: 0x00084591
		public override float GetWaterDensity()
		{
			return 1020f;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00086398 File Offset: 0x00084598
		public override float GetAirDensity()
		{
			return 1.225f;
		}
	}
}
