using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013C RID: 316
	public abstract class ShipDeploymentModel : MBGameModel<ShipDeploymentModel>
	{
		// Token: 0x06001442 RID: 5186
		public abstract int GetShipDeploymentLimit(MobileParty party);

		// Token: 0x06001443 RID: 5187
		public abstract void GetMapEventPartiesOfPlayerTeams(MBReadOnlyList<MapEventParty> playerSideMapEventParties, bool isPlayerSergeant, out MapEventParty playerMapEventParty, out MBList<MapEventParty> playerTeamMapEventParties, out MBList<MapEventParty> playerAllyTeamMapEventParties);

		// Token: 0x06001444 RID: 5188
		public abstract void GetShipDeploymentLimitsOfPlayerTeams(MBList<MapEventParty> playerTeamMapEventParties, MBList<MapEventParty> playerAllyTeamMapEventParties, out NavalShipDeploymentLimit playerTeamDeploymentLimit, out NavalShipDeploymentLimit playerAllyTeamDeploymentLimit);

		// Token: 0x06001445 RID: 5189
		public abstract NavalShipDeploymentLimit GetTeamShipDeploymentLimit(MBReadOnlyList<MapEventParty> teamMapEventParties);

		// Token: 0x06001446 RID: 5190
		public abstract Ship GetSuitablePlayerShip(MapEventParty playerMapEventParty, MBList<MapEventParty> playerTeamMapEventParties);

		// Token: 0x06001447 RID: 5191
		public abstract void FillShipsOfTeamParties(MBReadOnlyList<MapEventParty> teamMapEventParties, NavalShipDeploymentLimit shipDeploymentLimit, MBList<IShipOrigin> teamShips);

		// Token: 0x06001448 RID: 5192
		public abstract void GetOrderedCaptainsForPlayerTeamShips(MBReadOnlyList<MapEventParty> playerTeamMapEventParties, MBReadOnlyList<IShipOrigin> playerTeamShips, out List<string> playerTeamCaptainsByPriority);

		// Token: 0x06001449 RID: 5193
		public abstract int[] GetMaximumDeployableTroopCountPerTeam(MBList<IShipOrigin> playerTeamShips, MBList<IShipOrigin> playerAllyTeamShips, MBList<IShipOrigin> enemyTeamShips);

		// Token: 0x04000A84 RID: 2692
		internal static bool IgnoreDeploymentLimits;
	}
}
