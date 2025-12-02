using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x0200007D RID: 125
	public class NavalAssignPlayerRoleInTeamMissionController : AssignPlayerRoleInTeamMissionController
	{
		// Token: 0x060008C5 RID: 2245 RVA: 0x0003CA94 File Offset: 0x0003AC94
		public NavalAssignPlayerRoleInTeamMissionController(bool isPlayerGeneral, bool isPlayerSergeant, bool isPlayerInArmy, List<string> charactersInPlayerSideByPriority = null) : base(isPlayerGeneral, isPlayerSergeant, isPlayerInArmy, charactersInPlayerSideByPriority)
		{
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0003CAA1 File Offset: 0x0003ACA1
		public override void OnPlayerChoiceMade(int chosenIndex)
		{
			Debug.FailedAssert("Player cannot make a choice in naval battles as its decision is fixed by design", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\NavalAssignPlayerRoleInTeamMissionController.cs", "OnPlayerChoiceMade", 25);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0003CABC File Offset: 0x0003ACBC
		public override void OnPlayerTeamDeployed()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipAgentSpawnLogic = base.Mission.GetMissionBehavior<ShipAgentSpawnLogic>();
			base.PlayerChosenIndex = 0;
			if (MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
			{
				Team playerTeam = Mission.Current.PlayerTeam;
				this.FormationsLockedWithSergeants = new Dictionary<int, Agent>();
				this.FormationsWithLooselyChosenSergeants = new Dictionary<int, Agent>();
				if (playerTeam.IsPlayerGeneral)
				{
					this.CharacterNamesInPlayerSideByPriorityQueue = new Queue<string>();
					this.RemainingFormationsToAssignSergeantsTo = new List<Formation>();
					return;
				}
				this.CharacterNamesInPlayerSideByPriorityQueue = ((this.CharactersInPlayerSideByPriority != null) ? new Queue<string>(this.CharactersInPlayerSideByPriority) : new Queue<string>());
				this.RemainingFormationsToAssignSergeantsTo = LinQuick.WhereQ<Formation>(playerTeam.FormationsIncludingSpecialAndEmpty, (Formation f) => f.CountOfUnits > 0).ToList<Formation>();
				while (this.CharacterNamesInPlayerSideByPriorityQueue.Count > 0 && this.RemainingFormationsToAssignSergeantsTo.Count > 0)
				{
					string nextAgentNameToProcess = this.CharacterNamesInPlayerSideByPriorityQueue.Dequeue();
					Agent agent = playerTeam.ActiveAgents.FirstOrDefault((Agent aa) => aa.Character.StringId.Equals(nextAgentNameToProcess));
					if (agent != null)
					{
						Formation formation = this.RemainingFormationsToAssignSergeantsTo[0];
						this.FormationsLockedWithSergeants.Add(formation.Index, agent);
						this.RemainingFormationsToAssignSergeantsTo.Remove(formation);
					}
				}
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0003CC28 File Offset: 0x0003AE28
		protected override void AssignSergeant(Formation formationToLead, Agent sergeant)
		{
			MissionShip targetShip;
			this._navalShipsLogic.GetShip(formationToLead, out targetShip);
			if (formationToLead.Captain != sergeant)
			{
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(sergeant, targetShip, null);
			}
			if (!sergeant.IsAIControlled || sergeant == Agent.Main)
			{
				formationToLead.PlayerOwner = sergeant;
			}
		}

		// Token: 0x04000513 RID: 1299
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000514 RID: 1300
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000515 RID: 1301
		private ShipAgentSpawnLogic _shipAgentSpawnLogic;
	}
}
