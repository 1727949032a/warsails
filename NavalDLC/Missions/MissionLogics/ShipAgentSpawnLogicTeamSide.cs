using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CD RID: 205
	internal class ShipAgentSpawnLogicTeamSide
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00073078 File Offset: 0x00071278
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x00073080 File Offset: 0x00071280
		public BattleSideEnum BattleSide { get; private set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00073089 File Offset: 0x00071289
		public TeamSideEnum TeamSide { get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00073091 File Offset: 0x00071291
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x00073099 File Offset: 0x00071299
		public bool TroopSpawningActive
		{
			get
			{
				return this._troopSpawningActive;
			}
			private set
			{
				this._troopSpawningActive = value;
				if (this._agentsLogic.IsDeploymentFinished)
				{
					this._agentsLogic.SetSpawnReinforcementsOnTick(this._troopSpawningActive, true);
				}
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000730C4 File Offset: 0x000712C4
		public ShipAgentSpawnLogicTeamSide(ShipAgentSpawnLogic spawnLogic, BattleSideEnum battleSide, TeamSideEnum teamSide, MBList<IAgentOriginBase> troopOrigins)
		{
			this._agentSpawnLogic = spawnLogic;
			this.BattleSide = battleSide;
			this.TeamSide = teamSide;
			this._agentsLogic = this._agentSpawnLogic.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipsLogic = this._agentSpawnLogic.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._agentsLogic.SetSpawnReinforcementsOnTick(teamSide, this.TroopSpawningActive, true);
			this._agentsLogic.AddTroopOrigins(teamSide, troopOrigins);
			this._agentsLogic.SetRestrictRecentlySwappedAgentTransfers(teamSide, true);
			this._pendingCaptainAssignments = new MBQueue<ValueTuple<Formation, IAgentOriginBase>>();
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00073151 File Offset: 0x00071351
		public void OnDeploymentFinished()
		{
			this._agentsLogic.SetRestrictRecentlySwappedAgentTransfers(this.TeamSide, false);
			this._agentsLogic.SetSpawnReinforcementsOnTick(this.TroopSpawningActive, true);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00073178 File Offset: 0x00071378
		public void OnDeploymentTick(float dt, Mission mission)
		{
			this._agentsLogic.ClearRecentlySwappedAgentsData(this.TeamSide);
			if (this._updateShipsOnNextTick)
			{
				this._updateShipsOnNextTick = false;
				this._agentsLogic.AssignTroops(this.TeamSide, false);
				this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
				this.ReassignPendingCaptains();
				this.CheckSpawnNextBatch();
				this._agentsLogic.AssignAndTeleportCrewToShipMachines(this.TeamSide);
				if (this.TeamSide == null)
				{
					this._agentSpawnLogic.OnPlayerShipsUpdated();
				}
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x000731FB File Offset: 0x000713FB
		public void AllocateAndDeployInitialTroops(Mission mission)
		{
			this._agentsLogic.AutoComputeDesiredTroopCountsPerShip(this.TeamSide, true);
			if (this.TeamSide == null)
			{
				this.AllocateAndDeployInitialTroopsOfPlayerTeam();
				return;
			}
			this.AllocateAndDeployInitialTroopsOfTeam();
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00073224 File Offset: 0x00071424
		public void UpdateShips()
		{
			this._agentsLogic.AutoComputeDesiredTroopCountsPerShip(this.TeamSide, true);
			this._agentsLogic.UnassignTroops(this.TeamSide);
			this._updateShipsOnNextTick = true;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00073250 File Offset: 0x00071450
		public void SetSpawnTroops(bool spawnTroops, bool enforceSpawn = false)
		{
			this.TroopSpawningActive = spawnTroops;
			if (enforceSpawn)
			{
				this.CheckSpawnNextBatch();
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00073264 File Offset: 0x00071464
		public bool HasPendingCaptainAssignment(Formation formation)
		{
			return this._pendingCaptainAssignments.Any(([TupleElementNames(new string[]
			{
				"formation",
				"captainOrigin"
			})] ValueTuple<Formation, IAgentOriginBase> pca) => pca.Item1 == formation);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00073298 File Offset: 0x00071498
		private void ReassignPendingCaptains()
		{
			while (!Extensions.IsEmpty<ValueTuple<Formation, IAgentOriginBase>>(this._pendingCaptainAssignments))
			{
				ValueTuple<Formation, IAgentOriginBase> valueTuple = this._pendingCaptainAssignments.Dequeue();
				IAgentOriginBase item = valueTuple.Item2;
				Formation item2 = valueTuple.Item1;
				MissionShip missionShip;
				if (this._shipsLogic.GetShip(item2, out missionShip))
				{
					Agent agent;
					MissionShip captainsCurrentShip;
					if (!this._agentsLogic.IsAgentOnAnyShip(item, out agent, out captainsCurrentShip, this.TeamSide))
					{
						this._agentsLogic.SpawnExistingHero(item, missionShip, out agent);
						captainsCurrentShip = missionShip;
					}
					this._agentsLogic.AssignCaptainToShipForDeploymentMode(agent, missionShip, captainsCurrentShip);
				}
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00073318 File Offset: 0x00071518
		public void OnBeforeShipRemoved(MissionShip ship)
		{
			if (!this._shipsLogic.IsMissionEnding && this._agentSpawnLogic.ReassignCaptainsOfRemovedShips && ship.Formation.Captain != null)
			{
				this._pendingCaptainAssignments.Enqueue(new ValueTuple<Formation, IAgentOriginBase>(ship.Formation, ship.Formation.Captain.Origin));
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00073374 File Offset: 0x00071574
		private void AllocateAndDeployInitialTroopsOfPlayerTeam()
		{
			IAgentOriginBase troopOrigin = this._agentsLogic.FindTroopOrigin(this.TeamSide, (IAgentOriginBase origin) => origin.Troop.IsPlayerCharacter);
			MissionShip missionShip = this._shipsLogic.GetShipAssignment(0, 0).MissionShip;
			this._agentsLogic.AddReservedTroopToShip(troopOrigin, missionShip);
			this._agentsLogic.AssignTroops(this.TeamSide, false);
			this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
			this.CheckSpawnNextBatch();
			Agent agent2 = this._agentsLogic.GetActiveHeroesOfShip(missionShip).FirstOrDefault((Agent agent) => agent.IsPlayerTroop);
			if (missionShip.Formation.Captain != agent2)
			{
				this._agentsLogic.AssignCaptainToShipForDeploymentMode(agent2, missionShip, missionShip);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0007344C File Offset: 0x0007164C
		private void AllocateAndDeployInitialTroopsOfTeam()
		{
			this._agentsLogic.AssignTroops(this.TeamSide, false);
			this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
			this.CheckSpawnNextBatch();
			this._agentsLogic.AssignAndTeleportCrewToShipMachines(this.TeamSide);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0007348C File Offset: 0x0007168C
		private int CheckSpawnNextBatch()
		{
			int num = 0;
			if (this.TroopSpawningActive)
			{
				num += this._agentsLogic.SpawnNextBatch(this.TeamSide, false, null);
			}
			return num;
		}

		// Token: 0x04000918 RID: 2328
		private readonly ShipAgentSpawnLogic _agentSpawnLogic;

		// Token: 0x04000919 RID: 2329
		private readonly NavalShipsLogic _shipsLogic;

		// Token: 0x0400091A RID: 2330
		private readonly NavalAgentsLogic _agentsLogic;

		// Token: 0x0400091B RID: 2331
		[TupleElementNames(new string[]
		{
			"formation",
			"captainOrigin"
		})]
		private readonly MBQueue<ValueTuple<Formation, IAgentOriginBase>> _pendingCaptainAssignments;

		// Token: 0x0400091C RID: 2332
		private bool _updateShipsOnNextTick;

		// Token: 0x0400091D RID: 2333
		private bool _troopSpawningActive;
	}
}
