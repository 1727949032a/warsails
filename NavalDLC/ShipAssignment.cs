using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC
{
	// Token: 0x02000023 RID: 35
	public class ShipAssignment
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000087CF File Offset: 0x000069CF
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000087D7 File Offset: 0x000069D7
		public TeamSideEnum TeamSide { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000087E0 File Offset: 0x000069E0
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000087E8 File Offset: 0x000069E8
		public FormationClass FormationIndex { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000087F1 File Offset: 0x000069F1
		public MissionShipObject MissionShipObject
		{
			get
			{
				return this._missionShipObject;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000087F9 File Offset: 0x000069F9
		public IShipOrigin ShipOrigin
		{
			get
			{
				return this._shipOrigin;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00008801 File Offset: 0x00006A01
		public MissionShip MissionShip
		{
			get
			{
				return this._missionShip;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00008809 File Offset: 0x00006A09
		public Formation Formation
		{
			get
			{
				if (this._missionShip == null)
				{
					return null;
				}
				return this._missionShip.Formation;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00008820 File Offset: 0x00006A20
		public bool IsSet
		{
			get
			{
				return this._shipOrigin != null && this._missionShipObject != null;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00008835 File Offset: 0x00006A35
		public bool HasMissionShip
		{
			get
			{
				return this.IsSet && this.MissionShip != null;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000884C File Offset: 0x00006A4C
		internal void Set(IShipOrigin shipOrigin)
		{
			this._shipOrigin = shipOrigin;
			IShipOrigin shipOrigin2 = this._shipOrigin;
			if (!string.IsNullOrEmpty((shipOrigin2 != null) ? shipOrigin2.OriginShipId : null))
			{
				this._missionShipObject = MBObjectManager.Instance.GetObject<MissionShipObject>(this._shipOrigin.OriginShipId);
			}
			this._missionShip = null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000889B File Offset: 0x00006A9B
		internal void RemoveShip()
		{
			this._missionShip = null;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000088A4 File Offset: 0x00006AA4
		internal void Clear()
		{
			this._shipOrigin = null;
			this._missionShipObject = null;
			this._missionShip = null;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000088BB File Offset: 0x00006ABB
		internal void SetMissionShip(MissionShip missionShip)
		{
			this._missionShip = missionShip;
			this._shipOrigin = missionShip.ShipOrigin;
			this._missionShipObject = missionShip.MissionShipObject;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000088DC File Offset: 0x00006ADC
		internal static ShipAssignment Create(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin = null)
		{
			return new ShipAssignment(teamSide, formationIndex, shipOrigin);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000088E6 File Offset: 0x00006AE6
		private ShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin = null)
		{
			this._shipOrigin = shipOrigin;
			this.TeamSide = teamSide;
			this.FormationIndex = formationIndex;
			if (shipOrigin != null)
			{
				this.Set(shipOrigin);
				return;
			}
			this._shipOrigin = null;
			this._missionShipObject = null;
			this._missionShip = null;
		}

		// Token: 0x0400009D RID: 157
		private MissionShip _missionShip;

		// Token: 0x0400009E RID: 158
		private MissionShipObject _missionShipObject;

		// Token: 0x0400009F RID: 159
		private IShipOrigin _shipOrigin;
	}
}
