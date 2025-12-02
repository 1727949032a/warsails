using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC
{
	// Token: 0x0200001B RID: 27
	public static class NavalDLCHelpers
	{
		// Token: 0x06000110 RID: 272 RVA: 0x000073B8 File Offset: 0x000055B8
		public static ExplainedNumber GetAveragePartySizeLimitFromTemplate(PartyTemplateObject templateObject)
		{
			int num = 0;
			foreach (PartyTemplateStack partyTemplateStack in templateObject.Stacks)
			{
				num += (partyTemplateStack.MaxValue + partyTemplateStack.MinValue) / 2;
			}
			return new ExplainedNumber((float)num, false, null);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00007424 File Offset: 0x00005624
		public static ExplainedNumber GetMaxPartySizeLimitFromTemplate(PartyTemplateObject templateObject)
		{
			int num = 0;
			foreach (PartyTemplateStack partyTemplateStack in templateObject.Stacks)
			{
				num += partyTemplateStack.MaxValue;
			}
			return new ExplainedNumber((float)num, false, null);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007484 File Offset: 0x00005684
		public static List<Ship> GetSetPieceBattleShips(PartyTemplateObject template, PartyBase party)
		{
			List<Ship> list = (from s in party.Ships
			where s.IsUsedByQuest
			select s).ToList<Ship>();
			int num = 0;
			foreach (ShipTemplateStack shipTemplateStack in template.ShipHulls)
			{
				num += shipTemplateStack.MaxValue;
			}
			int num2 = num - list.Count<Ship>();
			if (num2 > 0)
			{
				foreach (Ship item in (from s in party.Ships
				where !s.IsUsedByQuest
				orderby s.FlagshipScore descending
				select s).ToList<Ship>())
				{
					if (num2 <= 0)
					{
						break;
					}
					list.Add(item);
					num2--;
				}
			}
			return list;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000075B8 File Offset: 0x000057B8
		public static bool IsShipOrdersAvailable()
		{
			if (Mission.Current == null || !Mission.Current.IsNavalBattle)
			{
				return false;
			}
			Team playerTeam = Mission.Current.PlayerTeam;
			if (((playerTeam != null) ? playerTeam.PlayerOrderController : null) == null)
			{
				return false;
			}
			if (Mission.Current.GetMissionBehavior<NavalShipsLogic>() == null)
			{
				return false;
			}
			MBReadOnlyList<Formation> selectedFormations = Mission.Current.PlayerTeam.PlayerOrderController.SelectedFormations;
			if (selectedFormations == null)
			{
				return false;
			}
			for (int i = 0; i < selectedFormations.Count; i++)
			{
				if (NavalDLCHelpers.IsPlayerCaptainOfFormationShip(selectedFormations[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000763E File Offset: 0x0000583E
		public static bool IsPlayerCaptainOfFormationShip(Formation formation)
		{
			return NavalDLCHelpers.IsAgentCaptainOfFormationShip(Agent.Main, formation);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000764C File Offset: 0x0000584C
		public static bool IsAgentCaptainOfFormationShip(Agent agent, Formation formation)
		{
			Mission mission = Mission.Current;
			NavalShipsLogic navalShipsLogic = (mission != null) ? mission.GetMissionBehavior<NavalShipsLogic>() : null;
			MissionShip missionShip;
			return navalShipsLogic != null && navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip) && ((agent != null && missionShip.Captain == agent) || (agent != null && agent.IsMainAgent && missionShip.Formation.Team.IsPlayerTeam && missionShip.Formation.Index == 0));
		}
	}
}
