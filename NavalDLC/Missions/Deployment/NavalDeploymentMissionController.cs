using System;
using System.Collections.Generic;
using NavalDLC.Missions.Handlers;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000D0 RID: 208
	public class NavalDeploymentMissionController : DeploymentMissionController
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000FD2 RID: 4050 RVA: 0x00074244 File Offset: 0x00072444
		// (remove) Token: 0x06000FD3 RID: 4051 RVA: 0x0007427C File Offset: 0x0007247C
		public event Action PlayerShipsUpdated;

		// Token: 0x06000FD4 RID: 4052 RVA: 0x000742B1 File Offset: 0x000724B1
		public NavalDeploymentMissionController(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x000742BC File Offset: 0x000724BC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalMissionLogic = base.Mission.GetMissionBehavior<DefaultNavalMissionLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipAgentSpawnLogic = base.Mission.GetMissionBehavior<ShipAgentSpawnLogic>();
			this._shipAgentSpawnLogic.PlayerShipsUpdated += this.OnPlayerShipsUpdated;
			this._navalDeploymentHandler = base.Mission.GetMissionBehavior<NavalDeploymentHandler>();
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0007433C File Offset: 0x0007253C
		protected override void OnAfterStart()
		{
			for (int i = 0; i < 2; i++)
			{
				this._shipAgentSpawnLogic.SetSpawnTroops(i, false, false);
			}
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00074363 File Offset: 0x00072563
		public override void OnMissionStateFinalized()
		{
			this._shipAgentSpawnLogic.PlayerShipsUpdated -= this.OnPlayerShipsUpdated;
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0007437C File Offset: 0x0007257C
		public bool TryAssignShipToFormation(IShipOrigin shipOrigin, Formation formation, bool updateShips = true)
		{
			ShipAssignment shipAssignment = null;
			bool flag = shipOrigin != null && this._navalShipsLogic.FindAssignmentOfShipOrigin(shipOrigin, out shipAssignment);
			if (flag && shipAssignment.Formation == formation)
			{
				return false;
			}
			bool flag2 = this._navalShipsLogic.IsAShipAssignedToFormation(formation);
			if (shipOrigin == null && !flag2)
			{
				return false;
			}
			if (flag2)
			{
				this._navalShipsLogic.RemoveShip(formation);
			}
			if (shipOrigin != null)
			{
				if (flag)
				{
					this._navalShipsLogic.TransferShipToFormation(shipOrigin, shipAssignment.Formation, formation);
				}
				else
				{
					NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
					MatrixFrame zero = MatrixFrame.Zero;
					navalShipsLogic.SpawnShip(shipOrigin, zero, formation.Team, formation, true, 8, true).SetController(ShipControllerType.None, true);
				}
			}
			if (updateShips)
			{
				this.UpdateShips(formation.Team.TeamSide);
			}
			return true;
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00074427 File Offset: 0x00072627
		public void UpdateShips(TeamSideEnum teamSide)
		{
			this._shipAgentSpawnLogic.UpdateShips(teamSide);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00074435 File Offset: 0x00072635
		public bool IsShipAssignedToFormation(Formation formation)
		{
			return this._navalShipsLogic.IsAShipAssignedToFormation(formation);
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00074444 File Offset: 0x00072644
		public bool TryAssignCaptainToFormation(IAgentOriginBase captainOrigin, Formation formation)
		{
			MissionShip missionShip;
			this._navalShipsLogic.GetShip(formation, out missionShip);
			if (captainOrigin != null)
			{
				Agent agent;
				MissionShip captainsCurrentShip;
				bool flag = this._navalAgentsLogic.IsAgentOnAnyShip(captainOrigin, out agent, out captainsCurrentShip, formation.Team.TeamSide);
				if (flag && formation.Captain == agent)
				{
					return false;
				}
				if (!flag)
				{
					this._navalAgentsLogic.SpawnExistingHero(captainOrigin, missionShip, out agent);
				}
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(agent, missionShip, captainsCurrentShip);
				return true;
			}
			else
			{
				if (formation.Captain == null)
				{
					return false;
				}
				this._navalAgentsLogic.UnassignCaptainOfShipForDeploymentMode(missionShip);
				return true;
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000744C8 File Offset: 0x000726C8
		public bool SetTroopClassFilter(TroopTraitsMask troopClassFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopClassFilter(ship, troopClassFilter);
			if (updateShips)
			{
				this.UpdateShips(targetFormation.Team.TeamSide);
			}
			return updateShips;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00074508 File Offset: 0x00072708
		public bool SetTroopTraitsFilter(TroopTraitsMask troopTraitsFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopTraitsFilter(ship, troopTraitsFilter);
			if (updateShips)
			{
				this.UpdateShips(targetFormation.Team.TeamSide);
			}
			return updateShips;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00074546 File Offset: 0x00072746
		public IReadOnlyCollection<IAgentOriginBase> GetAllPlayerTeamHeroes()
		{
			return this._navalAgentsLogic.GetTeamHeroOrigins(0);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00074554 File Offset: 0x00072754
		public MBReadOnlyList<IShipOrigin> GetAllPlayerShips()
		{
			return this._navalMissionLogic.PlayerShips;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00074561 File Offset: 0x00072761
		public MBReadOnlyList<Formation> GetUsableFormations()
		{
			return base.Mission.PlayerTeam.FormationsIncludingEmpty;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00074573 File Offset: 0x00072773
		protected override void OnSetupTeamsOfSide(BattleSideEnum battleSide)
		{
			this._navalMissionLogic.DeployBattleSide(battleSide);
			this._shipAgentSpawnLogic.AllocateAndDeployInitialTroops(battleSide);
			base.SetupAgentAIStatesForSide(battleSide);
			this._shipAgentSpawnLogic.OnSideDeploymentOver(battleSide);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x000745A0 File Offset: 0x000727A0
		protected override void OnSetupTeamsFinished()
		{
			this._navalShipsLogic.SetTeleportShips(true);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x000745B0 File Offset: 0x000727B0
		protected override void SetupAIOfEnemySide(BattleSideEnum enemySide)
		{
			Team team = (enemySide == 1) ? base.Mission.AttackerTeam : base.Mission.DefenderTeam;
			this.SetupAIOfEnemyTeam(team);
			Team team2 = (enemySide == 1) ? base.Mission.AttackerAllyTeam : base.Mission.DefenderAllyTeam;
			if (team2 != null)
			{
				this.SetupAIOfEnemyTeam(team2);
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00074608 File Offset: 0x00072808
		protected override void SetupAIOfEnemyTeam(Team team)
		{
			foreach (Formation formation in team.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.SetControlledByAI(true, false);
				}
			}
			team.QuerySystem.Expire();
			base.Mission.AllowAiTicking = true;
			base.Mission.ForceTickOccasionally = true;
			team.ResetTactic();
			base.Mission.AllowAiTicking = false;
			base.Mission.ForceTickOccasionally = false;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x000746A8 File Offset: 0x000728A8
		protected override void BeforeDeploymentFinished()
		{
			this._navalShipsLogic.SetTeleportShips(false);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x000746B6 File Offset: 0x000728B6
		protected override void AfterDeploymentFinished()
		{
			base.Mission.RemoveMissionBehavior(this._navalDeploymentHandler);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x000746C9 File Offset: 0x000728C9
		internal void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x04000929 RID: 2345
		private ShipAgentSpawnLogic _shipAgentSpawnLogic;

		// Token: 0x0400092A RID: 2346
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400092B RID: 2347
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400092C RID: 2348
		private DefaultNavalMissionLogic _navalMissionLogic;

		// Token: 0x0400092D RID: 2349
		private NavalDeploymentHandler _navalDeploymentHandler;
	}
}
