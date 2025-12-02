using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.Tactics;
using NavalDLC.Missions.AI.TeamAI;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C5 RID: 197
	public class NavalMissionCombatantsLogic : MissionCombatantsLogic
	{
		// Token: 0x06000E65 RID: 3685 RVA: 0x0006C87C File Offset: 0x0006AA7C
		public NavalMissionCombatantsLogic(IEnumerable<IBattleCombatant> battleCombatants, IBattleCombatant playerBattleCombatant, IBattleCombatant defenderLeaderBattleCombatant, IBattleCombatant attackerLeaderBattleCombatant, Mission.MissionTeamAITypeEnum teamAIType, bool isPlayerSergeant) : base(battleCombatants, playerBattleCombatant, defenderLeaderBattleCombatant, attackerLeaderBattleCombatant, teamAIType, isPlayerSergeant)
		{
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0006C890 File Offset: 0x0006AA90
		public override void EarlyStart()
		{
			Mission.Current.MissionTeamAIType = this.TeamAIType;
			foreach (Team team in Mission.Current.Teams)
			{
				team.AddTeamAI(new TeamAINavalComponent(base.Mission, team, 5f, 1f), false);
			}
			if (Mission.Current.Teams.Count > 0)
			{
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (team2.HasTeamAi)
					{
						team2.AddTacticOption(new TacticNavalBalancedOffense(team2));
						if (team2.Side == null)
						{
							team2.AddTacticOption(new TacticNavalLineDefense(team2));
						}
					}
				}
				foreach (Team team3 in base.Mission.Teams)
				{
					team3.QuerySystem.Expire();
					team3.ResetTactic();
				}
			}
		}
	}
}
