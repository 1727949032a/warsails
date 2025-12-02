using System;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A0 RID: 160
	public class ShipFireBallistaSpawner : ShipBallistaSpawner
	{
		// Token: 0x06000BFF RID: 3071 RVA: 0x0005A5C2 File Offset: 0x000587C2
		protected override void OnPreInit()
		{
			this._spawnerMissionHelper = new ShipSpawnerEntityMissionHelper(this, true);
		}
	}
}
