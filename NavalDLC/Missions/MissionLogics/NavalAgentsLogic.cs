using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C1 RID: 193
	public class NavalAgentsLogic : MissionLogic
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000DEF RID: 3567 RVA: 0x0006AD58 File Offset: 0x00068F58
		// (remove) Token: 0x06000DF0 RID: 3568 RVA: 0x0006AD90 File Offset: 0x00068F90
		public event Action<IAgentOriginBase, MissionShip> TroopAddedToReserves;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000DF1 RID: 3569 RVA: 0x0006ADC8 File Offset: 0x00068FC8
		// (remove) Token: 0x06000DF2 RID: 3570 RVA: 0x0006AE00 File Offset: 0x00069000
		public event Action<IAgentOriginBase, MissionShip> TroopRemovedFromReserves;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000DF3 RID: 3571 RVA: 0x0006AE38 File Offset: 0x00069038
		// (remove) Token: 0x06000DF4 RID: 3572 RVA: 0x0006AE70 File Offset: 0x00069070
		public event Action<Agent, MissionShip> AgentAddedToShip;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000DF5 RID: 3573 RVA: 0x0006AEA8 File Offset: 0x000690A8
		// (remove) Token: 0x06000DF6 RID: 3574 RVA: 0x0006AEE0 File Offset: 0x000690E0
		public event Action<Agent, MissionShip> AgentRemovedFromShip;

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0006AF15 File Offset: 0x00069115
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0006AF1D File Offset: 0x0006911D
		public NavalShipsLogic NavalShipsLogic { get; private set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0006AF26 File Offset: 0x00069126
		public bool IsDeploymentMode
		{
			get
			{
				return this._isDeploymentMode;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0006AF2E File Offset: 0x0006912E
		public bool IsDeploymentFinished
		{
			get
			{
				return base.Mission.IsDeploymentFinished;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0006AF3B File Offset: 0x0006913B
		public bool IsMissionEnding
		{
			get
			{
				return this.NavalShipsLogic.IsMissionEnding;
			}
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0006AF48 File Offset: 0x00069148
		public NavalAgentsLogic()
		{
			this._teamAgentsData = new MBList<NavalTeamAgents>();
			this._ignoreTroopCapacities = new bool[3];
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0006AF68 File Offset: 0x00069168
		public override void OnBehaviorInitialize()
		{
			this.NavalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			base.Mission.GetAgentTroopClass_Override += this.GetNavalMissionTroopClass;
			this.NavalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this.NavalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this.NavalShipsLogic.ShipTransferredToFormationEvent += this.OnShipTransferredToFormation;
			this.NavalShipsLogic.ShipTransferredToTeamEvent += this.OnShipTransferredToTeam;
			this.NavalShipsLogic.ShipsSwappedBetweenFormationsEvent += this.OnShipsSwappedBetweenFormations;
			this.NavalShipsLogic.ShipTeleportedEvent += this.OnShipTeleported;
			this.NavalShipsLogic.MissionEndEvent += this.OnMissionEnd;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0006B03E File Offset: 0x0006923E
		public override void OnAgentCreated(Agent agent)
		{
			base.OnAgentCreated(agent);
			agent.AddComponent(new AgentNavalComponent(agent));
			if (agent.IsHuman)
			{
				agent.AddComponent(new AgentNavalAIComponent(agent));
			}
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0006B068 File Offset: 0x00069268
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			NavalTeamAgents navalTeamAgents;
			if (affectedAgent.IsHuman && this.GetTeamAgents(affectedAgent.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnAgentRemoved(affectedAgent);
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0006B099 File Offset: 0x00069299
		public override void EarlyStart()
		{
			this.UpdateTeamAgentsData();
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0006B0A4 File Offset: 0x000692A4
		public void UpdateTeamAgentsData()
		{
			this._teamAgentsData.Clear();
			foreach (Team team in base.Mission.Teams)
			{
				this._teamAgentsData.Add(new NavalTeamAgents(this, team.Side, team.TeamSide));
			}
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0006B120 File Offset: 0x00069320
		public override void OnMissionTick(float dt)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.SpawnReinforcementsOnTick)
				{
					navalTeamAgents.CheckSpawnReinforcements(null);
				}
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0006B17C File Offset: 0x0006937C
		public void SetSpawnReinforcementsOnTick(bool value, bool resetShips = true)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				navalTeamAgents.SetSpawnReinforcementsOnTick(value, resetShips);
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0006B1D0 File Offset: 0x000693D0
		public override void OnMissionStateFinalized()
		{
			base.Mission.GetAgentTroopClass_Override -= this.GetNavalMissionTroopClass;
			this.NavalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this.NavalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
			this.NavalShipsLogic.ShipTransferredToFormationEvent -= this.OnShipTransferredToFormation;
			this.NavalShipsLogic.ShipTransferredToTeamEvent -= this.OnShipTransferredToTeam;
			this.NavalShipsLogic.ShipsSwappedBetweenFormationsEvent -= this.OnShipsSwappedBetweenFormations;
			this.NavalShipsLogic.MissionEndEvent -= this.OnMissionEnd;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0006B280 File Offset: 0x00069480
		public void SetSpawnReinforcementsOnTick(TeamSideEnum teamSide, bool value, bool resetShips = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.SetSpawnReinforcementsOnTick(value, resetShips);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0006B2A0 File Offset: 0x000694A0
		public void SetSpawnReinforcementsForShip(MissionShip ship, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetSpawnReinforcementsForShip(ship, value);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0006B2CC File Offset: 0x000694CC
		public bool GetSpawnReinforcementsOnTick(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnReinforcementsOnTick;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0006B2EC File Offset: 0x000694EC
		public bool GetSpawnReinforcementsForShip(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			return navalTeamAgents.GetSpawnReinforcementsForShip(ship);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0006B314 File Offset: 0x00069514
		public void SetIgnoreTroopCapacities(bool value)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				this._ignoreTroopCapacities[navalTeamAgents.TeamSide] = value;
				navalTeamAgents.SetIgnoreTroopCapacities(value);
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0006B378 File Offset: 0x00069578
		public void SetIgnoreTroopCapacities(TeamSideEnum teamSide, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			this._ignoreTroopCapacities[navalTeamAgents.TeamSide] = value;
			navalTeamAgents.SetIgnoreTroopCapacities(value);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0006B3A4 File Offset: 0x000695A4
		public void SetIgnoreTroopCapacities(MissionShip ship, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetIgnoreTroopCapacities(ship, value);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0006B3D0 File Offset: 0x000695D0
		public void SetRestrictRecentlySwappedAgentTransfers(TeamSideEnum teamSide, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.SetRestrictRecentlySwappedAgentTransfers(value);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0006B3F0 File Offset: 0x000695F0
		public bool GetRestrictRecentlySwappedAgentTransfers(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.RestrictRecentlySwappedAgentTransfers;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0006B410 File Offset: 0x00069610
		public void ClearRecentlySwappedAgentsData(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.ClearRecentlySwappedAgents();
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0006B430 File Offset: 0x00069630
		public IAgentOriginBase FindTroopOrigin(TeamSideEnum teamSide, Predicate<IAgentOriginBase> predicate)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.FindTroopOrigin(predicate);
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0006B450 File Offset: 0x00069650
		public int FindTroopOrigins(TeamSideEnum teamSide, Predicate<IAgentOriginBase> predicate, ref MBList<IAgentOriginBase> foundOrigins)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.FindTroopOrigins(predicate, ref foundOrigins);
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0006B470 File Offset: 0x00069670
		public IReadOnlyCollection<IAgentOriginBase> GetTeamTroopOrigins(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AllTroopOrigins;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0006B490 File Offset: 0x00069690
		public IReadOnlyCollection<IAgentOriginBase> GetTeamHeroOrigins(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AllHeroOrigins;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0006B4B0 File Offset: 0x000696B0
		public int GetNumberOfSpawnedAgents(BattleSideEnum side)
		{
			int num = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.BattleSide == side)
				{
					num += navalTeamAgents.NumberOfSpawnedAgents;
				}
			}
			return num;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0006B514 File Offset: 0x00069714
		public int GetNumberOfActiveAgents(BattleSideEnum side)
		{
			int num = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.BattleSide == side)
				{
					num += navalTeamAgents.NumberOfActiveTroops;
				}
			}
			return num;
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0006B578 File Offset: 0x00069778
		public MBReadOnlyList<Agent> GetActiveAgentsOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveAgentsOfShip(ship);
			}
			return new MBReadOnlyList<Agent>();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0006B5B0 File Offset: 0x000697B0
		public int GetReservedTroopsCountOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetReservedTroopsCountOfShip(ship);
			}
			return 0;
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0006B5E2 File Offset: 0x000697E2
		public FormationClass GetNavalMissionTroopClass(BattleSideEnum battleSide, BasicCharacterObject agentCharacter)
		{
			return TroopClassExtensions.DismountedClass(agentCharacter.GetFormationClass());
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0006B5F0 File Offset: 0x000697F0
		public void FillReservedTroopsOfShip(MissionShip ship, MBList<IAgentOriginBase> reservedTroops)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				navalTeamAgents.FillReservedTroopsOfShip(ship, reservedTroops);
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0006B624 File Offset: 0x00069824
		public MBReadOnlyList<Agent> GetActiveHeroesOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveHeroesOfShip(ship);
			}
			return new MBReadOnlyList<Agent>();
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0006B65C File Offset: 0x0006985C
		public bool IsAgentAssignedToShip(Agent agent, MissionShip ship)
		{
			if (ship.Team == null)
			{
				return false;
			}
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			bool result;
			if (agent.IsHero)
			{
				result = LinQuick.ContainsQ<Agent>(navalTeamAgents.GetActiveHeroesOfShip(ship), agent);
			}
			else
			{
				result = LinQuick.ContainsQ<Agent>(navalTeamAgents.GetActiveAgentsOfShip(ship), agent);
			}
			return result;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0006B6B4 File Offset: 0x000698B4
		public bool IsAgentOnAnyShip(Agent agent, out MissionShip onShip, TeamSideEnum teamSide = -1)
		{
			if (teamSide == -1)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsAgentOnAnyShip(agent, out onShip))
						{
							return true;
						}
					}
				}
				onShip = null;
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsAgentOnAnyShip(agent, out onShip);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0006B72C File Offset: 0x0006992C
		public int GetActiveHeroCountOfShip(MissionShip ship)
		{
			return this.GetActiveHeroesOfShip(ship).Count;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0006B73C File Offset: 0x0006993C
		public bool IsTroopOriginInShipReserves(TeamSideEnum teamSide, IAgentOriginBase troopOrigin, out MissionShip onShip)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsTroopInShipReserves(troopOrigin, out onShip);
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0006B75C File Offset: 0x0006995C
		public void AddAgentToShip(Agent agent, MissionShip targetShip)
		{
			if (targetShip.Team != null)
			{
				TeamSideEnum teamSide = targetShip.Team.TeamSide;
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(teamSide, out navalTeamAgents);
				navalTeamAgents.AddAgentToShip(agent, targetShip);
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0006B790 File Offset: 0x00069990
		public int GetReservedTroopCountOfShip(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			return navalTeamAgents.GetReservedTroopsCountOfShip(ship);
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0006B7B8 File Offset: 0x000699B8
		public void RemoveAgentFromShip(Agent agent, MissionShip ship)
		{
			if (ship.Team != null)
			{
				TeamSideEnum teamSide = ship.Team.TeamSide;
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(teamSide, out navalTeamAgents);
				navalTeamAgents.RemoveAgentFromShip(agent, ship);
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0006B7EC File Offset: 0x000699EC
		public bool AddReservedTroopToShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			if (ship.Team != null)
			{
				TeamSideEnum teamSide = ship.Team.TeamSide;
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(teamSide, out navalTeamAgents);
				return navalTeamAgents.AddReservedTroopToShip(troopOrigin, ship);
			}
			return false;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0006B824 File Offset: 0x00069A24
		public bool IsAgentOnAnyShip(IAgentOriginBase agentOrigin, out Agent foundAgent, out MissionShip onShip, TeamSideEnum teamSide = -1)
		{
			if (teamSide == -1)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsAgentOnAnyShip(agentOrigin, out foundAgent, out onShip))
						{
							return true;
						}
					}
				}
				foundAgent = null;
				onShip = null;
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsAgentOnAnyShip(agentOrigin, out foundAgent, out onShip);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0006B8A0 File Offset: 0x00069AA0
		public int AddReservedTroopsToShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AddReservedTroopsToShip(troopOrigins, ship);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0006B8CC File Offset: 0x00069ACC
		public void RemoveReservedTroopFromShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.RemoveReservedTroopFromShip(troopOrigin, ship);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0006B8F8 File Offset: 0x00069AF8
		public int GetActiveAgentCountOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveTroopsCountOfShip(ship);
			}
			return 0;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0006B92C File Offset: 0x00069B2C
		public void RemoveReservedTroopsFromShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.RemoveReservedTroopsFromShip(troopOrigins, ship);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0006B958 File Offset: 0x00069B58
		public int RemoveReservedTroopsFromShip(MissionShip ship, int count)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.RemoveReservedTroopsFromShip(ship, count);
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0006B984 File Offset: 0x00069B84
		public void RemoveAllReservedTroopsFromShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				TeamSideEnum teamSide = ship.Team.TeamSide;
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(teamSide, out navalTeamAgents);
				navalTeamAgents.RemoveAllReservedTroopsFromShip(ship);
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0006B9B8 File Offset: 0x00069BB8
		public bool TransferAgentToShip(Agent agent, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.TransferAgentToShip(agent, ship, false);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0006B9E4 File Offset: 0x00069BE4
		public int SpawnNextBatch(TeamSideEnum teamSide, bool isReinforcement = false, MBList<Agent> spawnedAgents = null)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnNextBatch(isReinforcement, spawnedAgents);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0006BA04 File Offset: 0x00069C04
		public int CheckSpawnReinforcements(TeamSideEnum teamSide, MBList<Agent> spawnedAgents = null)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.CheckSpawnReinforcements(spawnedAgents);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0006BA24 File Offset: 0x00069C24
		public void InitializeReinforcementTimers(TeamSideEnum teamSide, bool randomizeTimers = true, bool autoComputeDurations = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.InitializeReinforcementTimers(randomizeTimers, autoComputeDurations);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0006BA44 File Offset: 0x00069C44
		public void SetReinforcementSpawnDurationOfShip(MissionShip ship, float duration = 0f)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetReinforcementSpawnDurationOfShip(ship, duration);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0006BA70 File Offset: 0x00069C70
		internal void AssignCaptainToShip(Agent agent, MissionShip ship, MissionShip captainsCurrentShip = null)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignCaptainToShip(agent, ship, false, captainsCurrentShip);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0006BAA0 File Offset: 0x00069CA0
		internal void AssignCaptainToShipForDeploymentMode(Agent agent, MissionShip targetShip, MissionShip captainsCurrentShip = null)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			MissionShip formationShip = agent.GetComponent<AgentNavalComponent>().FormationShip;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignCaptainToShip(agent, targetShip, true, captainsCurrentShip);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(targetShip);
			if (formationShip != targetShip)
			{
				navalTeamAgents.AssignAndTeleportCrewToShipMachines(formationShip);
			}
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0006BAEC File Offset: 0x00069CEC
		internal void UnassignCaptainOfShip(MissionShip targetShip)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignCaptainOfShip(targetShip);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0006BB18 File Offset: 0x00069D18
		public void AutoComputeReinforcementSpawnDurations(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AutoComputeReinforcementSpawnDurations();
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0006BB38 File Offset: 0x00069D38
		internal void UnassignCaptainOfShipForDeploymentMode(MissionShip targetShip)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignCaptainOfShip(targetShip);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(targetShip);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0006BB6C File Offset: 0x00069D6C
		public void SetDeploymentMode(bool value)
		{
			if (this._isDeploymentMode != value)
			{
				if (!value)
				{
					foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
					{
						navalTeamAgents.OnEndDeploymentMode();
					}
				}
				this._isDeploymentMode = value;
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0006BBD0 File Offset: 0x00069DD0
		public void AddTroopOrigin(TeamSideEnum teamSide, IAgentOriginBase troopOrigin)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AddTroopOrigin(troopOrigin);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0006BBF0 File Offset: 0x00069DF0
		public void AddTroopOrigins(TeamSideEnum teamSide, MBList<IAgentOriginBase> troopOrigins)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			foreach (IAgentOriginBase origin in troopOrigins)
			{
				navalTeamAgents.AddTroopOrigin(origin);
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0006BC48 File Offset: 0x00069E48
		public void UnassignTroops(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignTroops();
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0006BC68 File Offset: 0x00069E68
		public bool SpawnExistingHero(IAgentOriginBase heroOrigin, MissionShip ship, out Agent spawnedHero)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnExistingHero(heroOrigin, ship, out spawnedHero);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0006BC94 File Offset: 0x00069E94
		public void AutoComputeDesiredTroopCountsPerShip(TeamSideEnum teamSide, bool loadBalanceShips = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			int troopLimitFromBattleSize = this.ComputeTeamTroopLimitAccordingToBattleSize(teamSide);
			navalTeamAgents.AutoComputeDesiredTroopCountsPerShip(loadBalanceShips, troopLimitFromBattleSize);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0006BCBC File Offset: 0x00069EBC
		public void AssignTroops(TeamSideEnum teamSide, bool useDynamicTroopTraits = false)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignTroops(useDynamicTroopTraits);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0006BCDA File Offset: 0x00069EDA
		internal void InvokeAgentRemovedFromShip(Agent agent, MissionShip ship)
		{
			ship.ResetActiveFormationTroopOnShipCache();
			Action<Agent, MissionShip> agentRemovedFromShip = this.AgentRemovedFromShip;
			if (agentRemovedFromShip == null)
			{
				return;
			}
			agentRemovedFromShip(agent, ship);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0006BCF4 File Offset: 0x00069EF4
		public bool IsAgentUnassigned(Agent agent, TeamSideEnum teamSide = -1)
		{
			if (teamSide == -1)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsTroopUnassigned(agent.Origin))
						{
							return true;
						}
					}
				}
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsTroopUnassigned(agent.Origin);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0006BD70 File Offset: 0x00069F70
		public int GetDesiredTroopCountOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetDesiredTroopCountOfShip(ship);
			}
			return 0;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0006BDA4 File Offset: 0x00069FA4
		private int ComputeTeamTroopLimitAccordingToBattleSize(TeamSideEnum teamSide)
		{
			int realBattleSizeForNaval = BannerlordConfig.GetRealBattleSizeForNaval();
			int num = 0;
			int num2 = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				num += navalTeamAgents.AllTroopOrigins.Count;
				if (navalTeamAgents.TeamSide == teamSide)
				{
					num2 = navalTeamAgents.AllTroopOrigins.Count;
				}
			}
			float num3 = (float)num2 * (float)realBattleSizeForNaval / (float)num;
			int num4 = (int)num3;
			float num5 = (float)(num - num2) * (float)realBattleSizeForNaval / (float)num;
			int num6 = (int)num5;
			if (num4 + num6 < realBattleSizeForNaval)
			{
				float num7 = num3 - (float)num4;
				float num8 = num5 - (float)num6;
				if (num7 > num8)
				{
					num4++;
				}
			}
			return num4;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0006BE64 File Offset: 0x0006A064
		public void SetDesiredTroopCountOfShip(MissionShip ship, int desiredTroopCount)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				navalTeamAgents.SetDesiredTroopCountOfShip(ship, desiredTroopCount);
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0006BE98 File Offset: 0x0006A098
		public void SetTroopClassFilter(MissionShip ship, TroopTraitsMask troopClassFilter)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetTroopClassFilter(ship, troopClassFilter);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0006BEC1 File Offset: 0x0006A0C1
		internal void InvokeAgentAddedToShip(Agent agent, MissionShip ship)
		{
			ship.ResetActiveFormationTroopOnShipCache();
			Action<Agent, MissionShip> agentAddedToShip = this.AgentAddedToShip;
			if (agentAddedToShip == null)
			{
				return;
			}
			agentAddedToShip(agent, ship);
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0006BEDC File Offset: 0x0006A0DC
		public void SetTroopTraitsFilter(MissionShip ship, TroopTraitsMask troopTraitsFilter)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetTroopTraitsFilter(ship, troopTraitsFilter);
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0006BF08 File Offset: 0x0006A108
		internal void AssignAndTeleportCrewToShipMachines(MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(ship);
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0006BF34 File Offset: 0x0006A134
		internal void AssignAndTeleportCrewToShipMachines(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines();
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0006BF54 File Offset: 0x0006A154
		private bool GetTeamAgents(TeamSideEnum teamSide, out NavalTeamAgents teamAgents)
		{
			teamAgents = this._teamAgentsData.FirstOrDefault((NavalTeamAgents mts) => mts.TeamSide == teamSide);
			return teamAgents != null;
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0006BF8C File Offset: 0x0006A18C
		internal void InvokeTroopRemovedFromReserves(IAgentOriginBase troop, MissionShip ship)
		{
			Action<IAgentOriginBase, MissionShip> troopRemovedFromReserves = this.TroopRemovedFromReserves;
			if (troopRemovedFromReserves == null)
			{
				return;
			}
			troopRemovedFromReserves(troop, ship);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0006BFA0 File Offset: 0x0006A1A0
		internal void InvokeTroopAddedToReserves(IAgentOriginBase troop, MissionShip ship)
		{
			Action<IAgentOriginBase, MissionShip> troopAddedToReserves = this.TroopAddedToReserves;
			if (troopAddedToReserves == null)
			{
				return;
			}
			troopAddedToReserves(troop, ship);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0006BFB4 File Offset: 0x0006A1B4
		internal void OnAgentSteppedShipChanged(Agent agent, MissionShip newShip)
		{
			agent.UpdateAgentStats();
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0006BFBC File Offset: 0x0006A1BC
		private void OnShipSpawned(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			if (this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnShipSpawned(ship, this._ignoreTroopCapacities[navalTeamAgents.TeamSide]);
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0006BFF2 File Offset: 0x0006A1F2
		public static float ComputeReinforcementSpawnDuration(int reservedTroopCount)
		{
			return 0.5f + 2.5f / (float)(1 + reservedTroopCount / 50);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0006C008 File Offset: 0x0006A208
		private void OnShipRemoved(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			if (ship.Team != null && this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnShipRemoved(ship);
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0006C03C File Offset: 0x0006A23C
		private void OnShipTransferredToFormation(MissionShip ship, Formation oldFormation)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				navalTeamAgents.OnShipTransferredToFormation(ship, oldFormation);
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0006C070 File Offset: 0x0006A270
		private void OnShipTransferredToTeam(MissionShip ship, Team oldTeam, Formation oldFormation)
		{
			if (oldTeam != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(oldTeam.TeamSide, out navalTeamAgents);
				navalTeamAgents.OnShipRemoved(ship);
			}
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents2;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents2);
				navalTeamAgents2.OnShipSpawned(ship, this._ignoreTroopCapacities[navalTeamAgents2.TeamSide]);
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0006C0C8 File Offset: 0x0006A2C8
		private void OnShipsSwappedBetweenFormations(MissionShip ship, MissionShip ship2, Formation formation, Formation formation2)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(formation.Team.TeamSide, out navalTeamAgents);
			NavalTeamAgents navalTeamAgents2;
			this.GetTeamAgents(formation2.Team.TeamSide, out navalTeamAgents2);
			navalTeamAgents.OnShipsSwapped(ship, ship2);
			navalTeamAgents2.OnShipsSwapped(ship2, ship);
			formation.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.GetComponent<AgentNavalComponent>().OnShipSwapped();
			}, null);
			formation2.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.GetComponent<AgentNavalComponent>().OnShipSwapped();
			}, null);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0006C15C File Offset: 0x0006A35C
		private void OnShipTeleported(MissionShip ship, MatrixFrame oldFrame, MatrixFrame targetFrame)
		{
			MBReadOnlyList<Agent> activeAgentsOfShip = this.GetActiveAgentsOfShip(ship);
			if (activeAgentsOfShip != null)
			{
				foreach (Agent agent in activeAgentsOfShip)
				{
					MatrixFrame matrixFrame = agent.GetWorldFrame().ToGroundMatrixFrame();
					MatrixFrame matrixFrame2 = oldFrame.TransformToLocal(ref matrixFrame);
					MatrixFrame matrixFrame3 = targetFrame.TransformToParent(ref matrixFrame2);
					NavalAgentsLogic.TeleportAgentToFrame(agent, matrixFrame3);
				}
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0006C1DC File Offset: 0x0006A3DC
		internal static float GetAgentPriority(Agent agent)
		{
			if (agent.IsMainAgent)
			{
				return 500f;
			}
			if (agent.IsPlayerTroop)
			{
				return 400f;
			}
			if (agent.Formation != null && agent == agent.Formation.Captain)
			{
				return 300f;
			}
			return (agent.IsHero ? 100f : 0f) + agent.Origin.Troop.GetPower();
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0006C246 File Offset: 0x0006A446
		private void OnMissionEnd()
		{
			this.SetDeploymentMode(false);
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0006C250 File Offset: 0x0006A450
		internal static void TeleportAgentToFrame(Agent agent, in MatrixFrame teleportFrame)
		{
			Vec2 vec;
			Vec3 f;
			if (agent.Position.NearlyEquals(ref teleportFrame.origin, 0.001f))
			{
				vec = agent.GetMovementDirection();
				f = teleportFrame.rotation.f;
				if (vec.NearlyEquals(f.AsVec2, 0.001f))
				{
					return;
				}
			}
			agent.TeleportToPosition(teleportFrame.origin);
			agent.LookDirection = teleportFrame.rotation.f;
			f = teleportFrame.rotation.f;
			vec = f.AsVec2;
			vec = vec.Normalized();
			agent.SetMovementDirection(ref vec);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0006C2E4 File Offset: 0x0006A4E4
		internal static void TeleportAndAssignAgentToMachine(Agent agent, NavalShipAgents agentShip, UsableMachine shipMachine)
		{
			NavalAgentsLogic.TryStopMachineUseAndReattachAgent(agent);
			bool flag;
			NavalAgentsLogic.TryUseMachineAndDetachAgent(agent, agentShip, shipMachine, true, out flag);
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0006C303 File Offset: 0x0006A503
		internal static void TryStopMachineUseAndReattachAgent(Agent agent)
		{
			if (agent.IsDetachedFromFormation)
			{
				agent.TryAttachToFormation();
			}
			if (agent.InteractingWithAnyGameObject() && !(agent.CurrentlyUsedGameObject is SpawnedItemEntity))
			{
				agent.StopUsingGameObjectMT(true, 1);
			}
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0006C334 File Offset: 0x0006A534
		internal static bool TryUseMachineAndDetachAgent(Agent agent, NavalShipAgents ownerShipAgents, UsableMachine machine, bool teleportAndUseInstantly, out bool isDetached)
		{
			isDetached = false;
			if (machine.PilotAgent == null && !machine.PilotStandingPoint.IsAIMovingTo(agent))
			{
				if (agent.IsAIControlled && agent.IsDetachableFromFormation && ownerShipAgents.Ship.Formation == agent.Formation)
				{
					machine.AddAgentAtSlotIndex(agent, 0);
					isDetached = true;
				}
				agent.UseGameObject(machine.PilotStandingPoint, -1);
				if (teleportAndUseInstantly)
				{
					machine.OnPilotAssignedDuringSpawn();
				}
				return true;
			}
			return false;
		}

		// Token: 0x040008A5 RID: 2213
		public const float MinReinforcementsDuration = 0.5f;

		// Token: 0x040008A6 RID: 2214
		public const float MaxReinforcementsDuration = 3f;

		// Token: 0x040008AB RID: 2219
		private readonly bool[] _ignoreTroopCapacities;

		// Token: 0x040008AD RID: 2221
		private readonly MBList<NavalTeamAgents> _teamAgentsData;

		// Token: 0x040008AE RID: 2222
		private bool _isDeploymentMode;
	}
}
