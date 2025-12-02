using System;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A3 RID: 163
	internal class ShipSpawnerEntityMissionHelper : SpawnerEntityMissionHelper
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x0005C0F9 File Offset: 0x0005A2F9
		public ShipSpawnerEntityMissionHelper(SpawnerBase spawner, bool fireVersion = false) : base(spawner, fireVersion)
		{
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0005C103 File Offset: 0x0005A303
		protected override void InstantiateEntity(GameEntity parent, string entityName)
		{
			this.SpawnedEntity = GameEntity.Instantiate(parent.Scene, entityName, true, true, "");
		}
	}
}
