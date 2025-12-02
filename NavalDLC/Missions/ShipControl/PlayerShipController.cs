using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x02000089 RID: 137
	public class PlayerShipController : ShipController
	{
		// Token: 0x06000953 RID: 2387 RVA: 0x0003ED4D File Offset: 0x0003CF4D
		public PlayerShipController(MissionShip ownerShip) : base(ownerShip)
		{
			this._controllerType = ShipControllerType.Player;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0003ED5D File Offset: 0x0003CF5D
		public void SetInput(in ShipInputRecord inputRecord)
		{
			this._inputRecord = inputRecord;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0003ED6B File Offset: 0x0003CF6B
		public override ShipInputRecord Update(float dt)
		{
			return this._inputRecord;
		}

		// Token: 0x04000554 RID: 1364
		private ShipInputRecord _inputRecord;
	}
}
