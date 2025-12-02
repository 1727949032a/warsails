using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x02000140 RID: 320
	public class NavalCustomBattleInitializationModel : BattleInitializationModel
	{
		// Token: 0x06001476 RID: 5238 RVA: 0x0008B274 File Offset: 0x00089474
		public override List<FormationClass> GetAllAvailableTroopTypes()
		{
			return base.BaseModel.GetAllAvailableTroopTypes();
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0008B281 File Offset: 0x00089481
		protected override bool CanPlayerSideDeployWithOrderOfBattleAux()
		{
			return Mission.Current.GetMissionBehavior<IMissionAgentSpawnLogic>().GetNumberOfPlayerControllableTroops() >= 20;
		}
	}
}
