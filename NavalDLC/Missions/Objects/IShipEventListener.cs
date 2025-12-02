using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000096 RID: 150
	internal interface IShipEventListener
	{
		// Token: 0x06000A1E RID: 2590
		void OnShipSpawned(MissionShip ship);

		// Token: 0x06000A1F RID: 2591
		void OnShipRemoved(MissionShip ship);

		// Token: 0x06000A20 RID: 2592
		void OnShipTransferred(MissionShip ship, Formation oldFormation);
	}
}
