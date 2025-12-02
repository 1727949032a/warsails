using System;
using NavalDLC.Missions.AI.UsableMachineAIs;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009D RID: 157
	public class ShipBallistaSpawner : BallistaSpawner
	{
		// Token: 0x06000BD1 RID: 3025 RVA: 0x0005977D File Offset: 0x0005797D
		protected override void OnPreInit()
		{
			this._spawnerMissionHelper = new ShipSpawnerEntityMissionHelper(this, false);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0005978C File Offset: 0x0005798C
		public override void AssignParameters(SpawnerEntityMissionHelper _spawnerMissionHelper)
		{
			base.AssignParameters(_spawnerMissionHelper);
			if (Mission.Current != null)
			{
				Ballista firstScriptOfType = _spawnerMissionHelper.SpawnedEntity.GetFirstScriptOfType<Ballista>();
				firstScriptOfType.SetAI(new ShipBallistaAI(firstScriptOfType));
			}
		}
	}
}
