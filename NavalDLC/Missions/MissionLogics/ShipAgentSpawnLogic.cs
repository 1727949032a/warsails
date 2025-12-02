using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Objects;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CC RID: 204
	public class ShipAgentSpawnLogic : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000F98 RID: 3992 RVA: 0x000726F8 File Offset: 0x000708F8
		// (remove) Token: 0x06000F99 RID: 3993 RVA: 0x00072730 File Offset: 0x00070930
		public event Action PlayerShipsUpdated;

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00072765 File Offset: 0x00070965
		public bool IsDeploymentFinished
		{
			get
			{
				return base.Mission.IsDeploymentFinished;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x00072772 File Offset: 0x00070972
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0007277A File Offset: 0x0007097A
		public bool ReassignCaptainsOfRemovedShips { get; private set; } = true;

		// Token: 0x06000F9D RID: 3997 RVA: 0x00072784 File Offset: 0x00070984
		public ShipAgentSpawnLogic(IMissionTroopSupplier[] suppliers, BattleSideEnum playerSide, int[] maxDeployableTroopCountPerTeam = null)
		{
			this._missionTeamSides = new MBList<ShipAgentSpawnLogicTeamSide>();
			int num = 3;
			this._maxDeployableTroopCountPerTeam = new int[num];
			if (maxDeployableTroopCountPerTeam == null)
			{
				for (int i = 0; i < num; i++)
				{
					this._maxDeployableTroopCountPerTeam[i] = int.MaxValue;
				}
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					int num2 = maxDeployableTroopCountPerTeam[j];
					this._maxDeployableTroopCountPerTeam[j] = num2;
				}
			}
			this._battleSideTroopSuppliers = suppliers;
			this._playerSide = playerSide;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x000727FC File Offset: 0x000709FC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._agentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._agentsLogic.SetDeploymentMode(true);
			this._shipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipsLogic.BeforeShipRemovedEvent += this.OnBeforeShipRemoved;
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00072863 File Offset: 0x00070A63
		public override void OnMissionStateFinalized()
		{
			this._shipsLogic.BeforeShipRemovedEvent -= this.OnBeforeShipRemoved;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0007287C File Offset: 0x00070A7C
		public override void EarlyStart()
		{
			base.EarlyStart();
			this.InitializeMissionTeamSides();
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0007288C File Offset: 0x00070A8C
		public override void OnDeploymentFinished()
		{
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				shipAgentSpawnLogicTeamSide.OnDeploymentFinished();
			}
			this._agentsLogic.SetIgnoreTroopCapacities(true);
			this._agentsLogic.SetDeploymentMode(false);
			BattleAgentLogic missionBehavior = base.Mission.GetMissionBehavior<BattleAgentLogic>();
			if (missionBehavior != null)
			{
				foreach (Agent agent in base.Mission.AllAgents)
				{
					if (agent.IsActive())
					{
						missionBehavior.OnAgentBuild(agent, null);
					}
				}
			}
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00072954 File Offset: 0x00070B54
		public override void OnMissionTick(float dt)
		{
			if (!this.IsDeploymentFinished)
			{
				foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
				{
					shipAgentSpawnLogicTeamSide.OnDeploymentTick(dt, base.Mission);
				}
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x000729B4 File Offset: 0x00070BB4
		public void StartSpawner(BattleSideEnum side)
		{
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				if (shipAgentSpawnLogicTeamSide.BattleSide == side)
				{
					shipAgentSpawnLogicTeamSide.SetSpawnTroops(true, false);
				}
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00072A14 File Offset: 0x00070C14
		public void StopSpawner(BattleSideEnum side)
		{
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				if (shipAgentSpawnLogicTeamSide.BattleSide == side)
				{
					shipAgentSpawnLogicTeamSide.SetSpawnTroops(false, false);
				}
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00072A74 File Offset: 0x00070C74
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			bool flag = false;
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				if (shipAgentSpawnLogicTeamSide.BattleSide == side)
				{
					flag = (flag || shipAgentSpawnLogicTeamSide.TroopSpawningActive);
				}
			}
			return flag;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00072ADC File Offset: 0x00070CDC
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return this._agentsLogic.GetNumberOfActiveAgents(side) == 0;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00072AED File Offset: 0x00070CED
		public float GetReinforcementInterval()
		{
			return 0f;
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00072AF4 File Offset: 0x00070CF4
		public int GetNumberOfPlayerControllableTroops()
		{
			return this._numTroopsControllableByPlayer;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00072AFC File Offset: 0x00070CFC
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return this._battleSideTroopSuppliers[side].GetAllTroops();
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00072B18 File Offset: 0x00070D18
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00072B1C File Offset: 0x00070D1C
		internal void AllocateAndDeployInitialTroops(BattleSideEnum battleSide)
		{
			this.SetSpawnTroops(battleSide, true, false);
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				if (shipAgentSpawnLogicTeamSide.BattleSide == battleSide)
				{
					shipAgentSpawnLogicTeamSide.AllocateAndDeployInitialTroops(base.Mission);
				}
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00072B88 File Offset: 0x00070D88
		internal void UpdateShips(TeamSideEnum teamSide)
		{
			ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide;
			this.GetMissionTeamSide(teamSide, out shipAgentSpawnLogicTeamSide);
			shipAgentSpawnLogicTeamSide.UpdateShips();
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00072BA8 File Offset: 0x00070DA8
		internal void SetSpawnTroops(BattleSideEnum battleSide, bool spawnTroops, bool enforceSpawning = false)
		{
			foreach (ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide in this._missionTeamSides)
			{
				if (shipAgentSpawnLogicTeamSide.BattleSide == battleSide)
				{
					shipAgentSpawnLogicTeamSide.SetSpawnTroops(spawnTroops, enforceSpawning);
				}
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00072C08 File Offset: 0x00070E08
		internal bool HasPendingCaptainAssignment(Formation formation)
		{
			ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide;
			this.GetMissionTeamSide(formation.Team.TeamSide, out shipAgentSpawnLogicTeamSide);
			return shipAgentSpawnLogicTeamSide.HasPendingCaptainAssignment(formation);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00072C30 File Offset: 0x00070E30
		internal void OnSideDeploymentOver(BattleSideEnum side)
		{
			IEnumerable<Team> teamsOfSide = Mission.GetTeamsOfSide(side);
			foreach (Team team in teamsOfSide)
			{
				base.Mission.OnTeamDeployed(team);
			}
			base.Mission.OnBattleSideDeployed(side);
			foreach (Team team2 in teamsOfSide)
			{
				foreach (Formation formation in team2.FormationsIncludingEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						formation.QuerySystem.EvaluateAllPreliminaryQueryData();
					}
				}
			}
			Team playerTeam = base.Mission.PlayerTeam;
			Formation formation2 = (playerTeam != null) ? playerTeam.FormationsIncludingEmpty.FirstOrDefault(new Func<Formation, bool>(NavalDLCHelpers.IsPlayerCaptainOfFormationShip)) : null;
			NavalOrderController navalOrderController;
			if (formation2 != null && (navalOrderController = (base.Mission.PlayerTeam.PlayerOrderController as NavalOrderController)) != null)
			{
				navalOrderController.SelectFormation(formation2);
				navalOrderController.SetOrder(34);
				navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
				navalOrderController.ClearSelectedFormations();
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00072D74 File Offset: 0x00070F74
		private void InitializeMissionTeamSides()
		{
			MBList<ValueTuple<Team, MBList<IAgentOriginBase>>> mblist = new MBList<ValueTuple<Team, MBList<IAgentOriginBase>>>();
			foreach (Team item in base.Mission.Teams)
			{
				mblist.Add(new ValueTuple<Team, MBList<IAgentOriginBase>>(item, new MBList<IAgentOriginBase>()));
			}
			for (int i = 0; i < 2; i++)
			{
				IMissionTroopSupplier missionTroopSupplier = this._battleSideTroopSuppliers[i];
				BattleSideEnum battleSideEnum = i;
				bool flag = battleSideEnum == this._playerSide;
				if (flag)
				{
					this._numTroopsControllableByPlayer = missionTroopSupplier.GetNumberOfPlayerControllableTroops();
				}
				bool flag2 = true;
				while (missionTroopSupplier.AnyTroopRemainsToBeSupplied && (flag2 || ShipAgentSpawnLogic.IsAnyTeamsUnfilled(battleSideEnum, mblist, this._maxDeployableTroopCountPerTeam)))
				{
					flag2 = false;
					IAgentOriginBase agentOriginBase = missionTroopSupplier.SupplyOneTroop();
					if (agentOriginBase != null)
					{
						Team troopTeam = Mission.GetAgentTeam(agentOriginBase, flag);
						MBList<IAgentOriginBase> item2 = mblist.FirstOrDefault(([TupleElementNames(new string[]
						{
							"team",
							"troopOrigins"
						})] ValueTuple<Team, MBList<IAgentOriginBase>> tuple) => tuple.Item1 == troopTeam).Item2;
						if (item2.Count < this._maxDeployableTroopCountPerTeam[troopTeam.TeamSide])
						{
							item2.Add(agentOriginBase);
							flag2 = true;
						}
					}
				}
			}
			ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple = mblist.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"troopOrigins"
			})] ValueTuple<Team, MBList<IAgentOriginBase>> tuple) => tuple.Item1.TeamSide == 0);
			this._numTroopsControllableByPlayer = MathF.Min(this._numTroopsControllableByPlayer, valueTuple.Item2.Count);
			foreach (ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple2 in mblist)
			{
				BattleSideEnum side = valueTuple2.Item1.Side;
				TeamSideEnum teamSide = valueTuple2.Item1.TeamSide;
				MBList<IAgentOriginBase> item3 = valueTuple2.Item2;
				BattleSideEnum playerSide = this._playerSide;
				ShipAgentSpawnLogicTeamSide item4 = new ShipAgentSpawnLogicTeamSide(this, side, teamSide, item3);
				this._missionTeamSides.Add(item4);
				item3.Clear();
			}
			mblist.Clear();
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00072F74 File Offset: 0x00071174
		internal void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00072F88 File Offset: 0x00071188
		private void OnBeforeShipRemoved(MissionShip ship)
		{
			ShipAgentSpawnLogicTeamSide shipAgentSpawnLogicTeamSide;
			if (ship.Formation != null && this.GetMissionTeamSide(ship.Formation.Team.TeamSide, out shipAgentSpawnLogicTeamSide))
			{
				shipAgentSpawnLogicTeamSide.OnBeforeShipRemoved(ship);
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00072FC0 File Offset: 0x000711C0
		private bool GetMissionTeamSide(TeamSideEnum teamSide, out ShipAgentSpawnLogicTeamSide missionTeamSide)
		{
			missionTeamSide = this._missionTeamSides.FirstOrDefault((ShipAgentSpawnLogicTeamSide mts) => mts.TeamSide == teamSide);
			return missionTeamSide != null;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00072FF8 File Offset: 0x000711F8
		private static bool IsAnyTeamsUnfilled(BattleSideEnum battleSide, [TupleElementNames(new string[]
		{
			"team",
			"troopOrigins"
		})] MBList<ValueTuple<Team, MBList<IAgentOriginBase>>> troopOriginsPerTeam, int[] maxDeployableTroopCountPerTeam)
		{
			foreach (ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple in troopOriginsPerTeam)
			{
				if (valueTuple.Item1.Side == battleSide)
				{
					MBList<IAgentOriginBase> item = valueTuple.Item2;
					if (((item != null) ? item.Count : 0) < maxDeployableTroopCountPerTeam[valueTuple.Item1.TeamSide])
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0400090F RID: 2319
		private NavalAgentsLogic _agentsLogic;

		// Token: 0x04000910 RID: 2320
		private NavalShipsLogic _shipsLogic;

		// Token: 0x04000911 RID: 2321
		private readonly MBList<ShipAgentSpawnLogicTeamSide> _missionTeamSides;

		// Token: 0x04000912 RID: 2322
		private IMissionTroopSupplier[] _battleSideTroopSuppliers;

		// Token: 0x04000913 RID: 2323
		private readonly int[] _maxDeployableTroopCountPerTeam;

		// Token: 0x04000914 RID: 2324
		private BattleSideEnum _playerSide;

		// Token: 0x04000915 RID: 2325
		private int _numTroopsControllableByPlayer;
	}
}
