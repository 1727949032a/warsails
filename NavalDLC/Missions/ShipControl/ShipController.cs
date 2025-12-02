using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x0200008A RID: 138
	public abstract class ShipController
	{
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0003ED73 File Offset: 0x0003CF73
		public bool IsPlayerControlled
		{
			get
			{
				return this._controllerType == ShipControllerType.Player;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0003ED7E File Offset: 0x0003CF7E
		public bool IsAIControlled
		{
			get
			{
				return this._controllerType == ShipControllerType.AI;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0003ED89 File Offset: 0x0003CF89
		public ShipControllerType ControllerType
		{
			get
			{
				return this._controllerType;
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0003ED91 File Offset: 0x0003CF91
		public ShipController(MissionShip ownerShip)
		{
			this._ownerShip = ownerShip;
			this._controllerType = ShipControllerType.None;
		}

		// Token: 0x0600095A RID: 2394
		public abstract ShipInputRecord Update(float dt);

		// Token: 0x0600095B RID: 2395 RVA: 0x0003EDA7 File Offset: 0x0003CFA7
		public virtual void Deallocate()
		{
			this._ownerShip = null;
			this._controllerType = ShipControllerType.None;
		}

		// Token: 0x04000555 RID: 1365
		protected MissionShip _ownerShip;

		// Token: 0x04000556 RID: 1366
		protected ShipControllerType _controllerType;
	}
}
