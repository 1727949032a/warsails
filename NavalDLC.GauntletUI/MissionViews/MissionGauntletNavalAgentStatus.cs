using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.ViewModelCollection;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000015 RID: 21
	[OverrideView(typeof(MissionAgentStatusUIHandler))]
	internal class MissionGauntletNavalAgentStatus : MissionGauntletAgentStatus
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00006137 File Offset: 0x00004337
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006150 File Offset: 0x00004350
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			MissionAgentStatusVM dataSource = this._dataSource;
			NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
			dataSource.IsAgentStatusPrioritized = (((navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null) == null);
		}

		// Token: 0x04000041 RID: 65
		private NavalShipsLogic _navalShipsLogic;
	}
}
