using System;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000091 RID: 145
	public struct ShipActuatorRecord
	{
		// Token: 0x060009EF RID: 2543 RVA: 0x000431D2 File Offset: 0x000413D2
		public ShipActuatorRecord(float rowerThrust, float rowerThrustDoubleTap, float rowerRotation, float rudderRotation, float squareSailSetting, float lateenSailSetting)
		{
			this.RowerThrust = rowerThrust;
			this.RowerThrustDoubleTap = rowerThrustDoubleTap;
			this.RowerRotation = rowerRotation;
			this.RudderRotation = rudderRotation;
			this.SquareSailSetting = squareSailSetting;
			this.LateenSailSetting = lateenSailSetting;
		}

		// Token: 0x040005B5 RID: 1461
		public readonly float RowerThrust;

		// Token: 0x040005B6 RID: 1462
		public readonly float RowerThrustDoubleTap;

		// Token: 0x040005B7 RID: 1463
		public readonly float RowerRotation;

		// Token: 0x040005B8 RID: 1464
		public readonly float RudderRotation;

		// Token: 0x040005B9 RID: 1465
		public readonly float SquareSailSetting;

		// Token: 0x040005BA RID: 1466
		public readonly float LateenSailSetting;
	}
}
