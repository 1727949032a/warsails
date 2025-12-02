using System;
using TaleWorlds.Core;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013B RID: 315
	public abstract class ShipPhysicsParametersModel : MBGameModel<ShipPhysicsParametersModel>
	{
		// Token: 0x0600143F RID: 5183
		public abstract float GetWaterDensity();

		// Token: 0x06001440 RID: 5184
		public abstract float GetAirDensity();
	}
}
