using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C9 RID: 201
	internal class NavalTeamAgents
	{
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0006FCF2 File Offset: 0x0006DEF2
		internal IReadOnlyCollection<IAgentOriginBase> AllTroopOrigins
		{
			get
			{
				return this._allTroopOrigins;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0006FCFA File Offset: 0x0006DEFA
		internal IReadOnlyCollection<IAgentOriginBase> AllHeroOrigins
		{
			get
			{
				return this._allHeroOrigins;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0006FD02 File Offset: 0x0006DF02
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x0006FD0A File Offset: 0x0006DF0A
		internal int NumberOfSpawnedAgents { get; private set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0006FD13 File Offset: 0x0006DF13
		internal int NumberOfActiveTroops
		{
			get
			{
				return this._agentToShipAgents.Count;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0006FD20 File Offset: 0x0006DF20
		internal int NumberOfUnassignedTroops
		{
			get
			{
				return this._unassignedTroops.Count;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0006FD2D File Offset: 0x0006DF2D
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x0006FD35 File Offset: 0x0006DF35
		internal bool SpawnReinforcementsOnTick { get; private set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0006FD3E File Offset: 0x0006DF3E
		// (set) Token: 0x06000F32 RID: 3890 RVA: 0x0006FD46 File Offset: 0x0006DF46
		public bool RestrictRecentlySwappedAgentTransfers { get; private set; }

		// Token: 0x06000F33 RID: 3891 RVA: 0x0006FD50 File Offset: 0x0006DF50
		internal NavalTeamAgents(NavalAgentsLogic agentsLogic, BattleSideEnum battleSide, TeamSideEnum teamSide)
		{
			this.AgentsLogic = agentsLogic;
			this.BattleSide = battleSide;
			this.TeamSide = teamSide;
			this._allTroopOrigins = new HashSet<IAgentOriginBase>();
			this._allHeroOrigins = new HashSet<IAgentOriginBase>();
			this._unassignedTroops = new Dictionary<IAgentOriginBase, NavalTroopAssignment>();
			this._unassignedOrderedTroops = new MBSortedMultiList<int, NavalTroopAssignment>(true);
			this._unassignedTroopCountData = default(NavalTeamAgents.TroopCountData);
			this._unassignedReservedAgents = new Dictionary<Agent, MissionShip>();
			this._allShipAgents = new MBList<NavalShipAgents>();
			this._agentToShipAgents = new Dictionary<Agent, NavalShipAgents>();
			this._tempSpawnedAgentsList = new MBList<Agent>();
			this._tempShipsWithMissingTroops = new MBList<NavalShipAgents>();
			this._tempUnassignedTroops = new MBList<NavalTroopAssignment>();
			this._tempAgentsNotUsingMachines = new MBList<Agent>();
			this._tempIncompatibleAgentsList = new MBList<Agent>();
			this._tempIncompatibleReservesList = new MBList<IAgentOriginBase>();
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0006FE20 File Offset: 0x0006E020
		internal void AddAgentToShip(Agent agent, MissionShip targetShip)
		{
			MissionShip missionShip;
			bool flag = this.IsAgentOnAnyShip(agent, out missionShip);
			bool flag2 = this._unassignedTroops.ContainsKey(agent.Origin);
			if (!flag && !flag2)
			{
				NavalShipAgents shipAgentsData;
				this.TryGetShipAgents(targetShip, out shipAgentsData);
				this.AddTroopOriginAux(agent.Origin);
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.MakeSpaceForOneAgent(shipAgentsData, true);
				}
				this.AddAgentAux(agent, shipAgentsData);
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0006FE80 File Offset: 0x0006E080
		internal void RemoveAgentFromShip(Agent agent, MissionShip ship)
		{
			MissionShip missionShip;
			this.IsAgentOnAnyShip(agent, out missionShip);
			NavalShipAgents targetShipAgentsData;
			this.TryGetShipAgents(ship, out targetShipAgentsData);
			this.RemoveAgentAux(agent, targetShipAgentsData);
			this.RemoveTroopOriginAux(agent.Origin);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0006FEB8 File Offset: 0x0006E0B8
		internal bool AddReservedTroopToShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			return this.AddReservedTroopToShipAux(troopOrigin, shipAgentsData);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0006FED8 File Offset: 0x0006E0D8
		internal int AddReservedTroopsToShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			int num = 0;
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			foreach (IAgentOriginBase agentOrigin in troopOrigins)
			{
				if (this.AddReservedTroopToShipAux(agentOrigin, shipAgentsData))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0006FF3C File Offset: 0x0006E13C
		internal void RemoveReservedTroopFromShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			this.RemoveReservedTroopFromShipAux(troopOrigin, shipAgentsData);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0006FF5C File Offset: 0x0006E15C
		internal void RemoveReservedTroopsFromShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			foreach (IAgentOriginBase troopOrigin in troopOrigins)
			{
				this.RemoveReservedTroopFromShipAux(troopOrigin, shipAgentsData);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0006FFB8 File Offset: 0x0006E1B8
		internal int RemoveReservedTroopsFromShip(MissionShip ship, int count)
		{
			int num = 0;
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (count <= 0)
			{
				count = navalShipAgents.ReservedTroopsCount;
			}
			else
			{
				count = MathF.Min(navalShipAgents.ReservedTroopsCount, count);
			}
			while (num < count && this.RemoveReservedTroopFromShipAux(navalShipAgents))
			{
				num++;
			}
			return num;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00070004 File Offset: 0x0006E204
		internal void RemoveAllReservedTroopsFromShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			int reservedTroopsCount = navalShipAgents.ReservedTroopsCount;
			this.RemoveReservedTroopsFromShip(ship, reservedTroopsCount);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0007002C File Offset: 0x0006E22C
		internal bool TransferAgentToShip(Agent agent, MissionShip targetShip, bool swapAgents)
		{
			NavalShipAgents navalShipAgents;
			this._agentToShipAgents.TryGetValue(agent, out navalShipAgents);
			NavalShipAgents navalShipAgents2;
			this.TryGetShipAgents(targetShip, out navalShipAgents2);
			bool flag = false;
			if (navalShipAgents == navalShipAgents2)
			{
				flag = true;
			}
			else
			{
				if (swapAgents && this.AgentsLogic.IsDeploymentMode && navalShipAgents2.ActiveAgents.Count > 0)
				{
					Agent minimumPriorityActiveAgent = navalShipAgents2.GetMinimumPriorityActiveAgent(this._recentlySwappedAgents);
					this.RemoveAgentAux(minimumPriorityActiveAgent, navalShipAgents2);
					this.MakeSpaceForOneAgent(navalShipAgents2, true);
					this.TransferAgentAux(agent, navalShipAgents, navalShipAgents2);
					this.AddAgentAux(minimumPriorityActiveAgent, navalShipAgents);
					if (this.RestrictRecentlySwappedAgentTransfers && !this._recentlySwappedAgents.Contains(minimumPriorityActiveAgent))
					{
						this._recentlySwappedAgents.Add(minimumPriorityActiveAgent);
					}
					flag = true;
				}
				else if (navalShipAgents2.CanAddMoreAgents || this.AgentsLogic.IsDeploymentMode)
				{
					if (this.AgentsLogic.IsDeploymentMode)
					{
						this.MakeSpaceForOneAgent(navalShipAgents2, true);
					}
					this.TransferAgentAux(agent, navalShipAgents, navalShipAgents2);
					flag = true;
				}
				if (flag)
				{
					Formation formation = navalShipAgents.Ship.Formation;
					if (((formation != null) ? formation.Captain : null) == agent)
					{
						this.SetManagedCaptainOfFormation(null, navalShipAgents.Ship.Formation);
					}
				}
			}
			return flag;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0007013C File Offset: 0x0006E33C
		internal void AssignCaptainToShip(Agent captainAgent, MissionShip targetShip, bool swapOnTransfer, MissionShip captainsCurrentShip)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(targetShip, out navalShipAgents);
			Formation formation = navalShipAgents.Ship.Formation;
			if (targetShip.Captain != captainAgent)
			{
				if (targetShip.Captain != null)
				{
					this.UnassignCaptainOfShip(targetShip);
				}
				if (captainAgent != null)
				{
					if (captainsCurrentShip == null)
					{
						this.IsAgentOnAnyShip(captainAgent, out captainsCurrentShip);
					}
					if (captainsCurrentShip != targetShip)
					{
						this.TransferAgentToShip(captainAgent, targetShip, swapOnTransfer);
					}
					this.SetManagedCaptainOfFormation(captainAgent, formation);
				}
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000701A0 File Offset: 0x0006E3A0
		internal void UnassignCaptainOfShip(MissionShip targetShip)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(targetShip, out navalShipAgents);
			Formation formation = navalShipAgents.Ship.Formation;
			Agent captain = formation.Captain;
			this.SetManagedCaptainOfFormation(null, formation);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000701D4 File Offset: 0x0006E3D4
		internal IAgentOriginBase FindTroopOrigin(Predicate<IAgentOriginBase> predicate)
		{
			foreach (IAgentOriginBase agentOriginBase in this._allTroopOrigins)
			{
				if (predicate(agentOriginBase))
				{
					return agentOriginBase;
				}
			}
			return null;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00070230 File Offset: 0x0006E430
		internal int FindTroopOrigins(Predicate<IAgentOriginBase> predicate, ref MBList<IAgentOriginBase> foundOrigins)
		{
			if (foundOrigins == null)
			{
				foundOrigins = new MBList<IAgentOriginBase>();
			}
			foundOrigins.Clear();
			foreach (IAgentOriginBase agentOriginBase in this._allTroopOrigins)
			{
				if (predicate(agentOriginBase))
				{
					foundOrigins.Add(agentOriginBase);
				}
			}
			return foundOrigins.Count;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000702A8 File Offset: 0x0006E4A8
		internal bool IsTroopUnassigned(IAgentOriginBase troopOrigin)
		{
			return this._unassignedTroops.ContainsKey(troopOrigin);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000702B8 File Offset: 0x0006E4B8
		internal bool IsTroopInShipReserves(IAgentOriginBase origin, out MissionShip ship)
		{
			ship = null;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.IsOriginInReserves(origin))
				{
					ship = navalShipAgents.Ship;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00070320 File Offset: 0x0006E520
		internal bool IsAgentOnAnyShip(IAgentOriginBase origin, out Agent agent, out MissionShip ship)
		{
			agent = null;
			ship = null;
			Func<Agent, bool> <>9__0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				MBReadOnlyList<Agent> mbreadOnlyList = origin.Troop.IsHero ? navalShipAgents.ActiveHeroAgents : navalShipAgents.ActiveNonHeroAgents;
				IEnumerable<Agent> source = mbreadOnlyList;
				Func<Agent, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((Agent agnt) => agnt.Origin == origin));
				}
				agent = source.FirstOrDefault(predicate);
				if (agent != null)
				{
					ship = navalShipAgents.Ship;
					break;
				}
			}
			return agent != null;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000703DC File Offset: 0x0006E5DC
		internal bool IsAgentOnAnyShip(Agent agent, out MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			if (this._agentToShipAgents.TryGetValue(agent, out navalShipAgents))
			{
				ship = navalShipAgents.Ship;
				return true;
			}
			ship = null;
			return false;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00070408 File Offset: 0x0006E608
		internal bool IsAgentOnShip(Agent agent, MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			return this._agentToShipAgents.TryGetValue(agent, out navalShipAgents) && navalShipAgents.Ship == ship;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00070430 File Offset: 0x0006E630
		internal MBReadOnlyList<Agent> GetActiveAgents()
		{
			MBList<Agent> mblist = new MBList<Agent>();
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				mblist.AddRange(navalShipAgents.ActiveAgents);
			}
			return mblist;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00070490 File Offset: 0x0006E690
		internal int GetActiveTroopsCountOfShip(MissionShip ship)
		{
			return this.GetActiveAgentsOfShip(ship).Count;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000704A0 File Offset: 0x0006E6A0
		internal MBReadOnlyList<Agent> GetActiveAgentsOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (navalShipAgents == null)
			{
				return null;
			}
			return navalShipAgents.ActiveAgents;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x000704C4 File Offset: 0x0006E6C4
		internal int GetReservedTroopsCountOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.ReservedTroopsCount;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000704E4 File Offset: 0x0006E6E4
		internal void FillReservedTroopsOfShip(MissionShip ship, MBList<IAgentOriginBase> reservedTroops)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.FillReservedTroops(reservedTroops);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00070504 File Offset: 0x0006E704
		internal MBReadOnlyList<Agent> GetActiveHeroesOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.ActiveHeroAgents;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00070524 File Offset: 0x0006E724
		internal void AutoComputeDesiredTroopCountsPerShip(bool loadBalanceShips, int troopLimitFromBattleSize)
		{
			if (loadBalanceShips)
			{
				int num = 0;
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					num += navalShipAgents.Ship.TotalCrewCapacity;
				}
				int num2 = Math.Min(troopLimitFromBattleSize, this._allTroopOrigins.Count);
				float num3 = (float)num2 / (float)num;
				float num4 = (float)troopLimitFromBattleSize / (float)this._allShipAgents.Count;
				int num5 = 0;
				foreach (NavalShipAgents navalShipAgents2 in this._allShipAgents)
				{
					float num6 = MathF.Min((float)navalShipAgents2.Ship.TotalCrewCapacity * num3, (float)navalShipAgents2.Ship.TotalCrewCapacity);
					if (num6 < (float)navalShipAgents2.Ship.ShipOrigin.SkeletalCrewCapacity)
					{
						num6 = (float)navalShipAgents2.Ship.ShipOrigin.SkeletalCrewCapacity;
					}
					if (num6 > num4)
					{
						num6 = num4;
					}
					int num7 = (int)num6;
					navalShipAgents2.SetDesiredTroopCount(num7);
					num5 += num7;
				}
				int num8 = Math.Min(num2, num) - num5;
				bool flag = true;
				while (flag)
				{
					if (num8 <= 0)
					{
						return;
					}
					flag = false;
					float num9 = float.MaxValue;
					int num10 = -1;
					for (int i = 0; i < this._allShipAgents.Count; i++)
					{
						NavalShipAgents navalShipAgents3 = this._allShipAgents[i];
						if (navalShipAgents3.DesiredTroopCount < navalShipAgents3.Ship.TotalCrewCapacity)
						{
							float num11 = (float)navalShipAgents3.DesiredTroopCount / (float)navalShipAgents3.Ship.ShipOrigin.SkeletalCrewCapacity;
							if (num9 > num11)
							{
								num9 = num11;
								num10 = i;
							}
						}
					}
					if (num10 != -1)
					{
						NavalShipAgents navalShipAgents4 = this._allShipAgents[num10];
						navalShipAgents4.SetDesiredTroopCount(navalShipAgents4.DesiredTroopCount + 1);
						num5++;
						num8--;
						flag = true;
					}
				}
			}
			else
			{
				foreach (NavalShipAgents navalShipAgents5 in this._allShipAgents)
				{
					navalShipAgents5.SetDesiredTroopCount(navalShipAgents5.Ship.TotalCrewCapacity);
				}
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0007076C File Offset: 0x0006E96C
		internal void SetDesiredTroopCountOfShip(MissionShip ship, int desiredTroopCount)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetDesiredTroopCount(desiredTroopCount);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0007078C File Offset: 0x0006E98C
		internal int GetDesiredTroopCountOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.DesiredTroopCount;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000707AC File Offset: 0x0006E9AC
		internal void SetIgnoreTroopCapacities(bool value)
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.SetIgnoreCapacityChecks(value);
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00070800 File Offset: 0x0006EA00
		internal void SetIgnoreTroopCapacities(MissionShip ship, bool value)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetIgnoreCapacityChecks(value);
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00070820 File Offset: 0x0006EA20
		internal int SpawnNextBatch(bool isReinforcement, MBList<Agent> spawnedAgents = null)
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				ValueTuple<int, int> valueTuple = navalShipAgents.SpawnNextBatch(isReinforcement, this._tempSpawnedAgentsList);
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				num += item + item2;
				this.NumberOfSpawnedAgents += item;
				foreach (Agent key in this._tempSpawnedAgentsList)
				{
					this._agentToShipAgents[key] = navalShipAgents;
				}
				if (spawnedAgents != null)
				{
					spawnedAgents.AddRange(this._tempSpawnedAgentsList);
				}
				this._tempSpawnedAgentsList.Clear();
			}
			return num;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0007090C File Offset: 0x0006EB0C
		internal void SetSpawnReinforcementsOnTick(bool value, bool resetShips)
		{
			this.SpawnReinforcementsOnTick = value;
			if (resetShips)
			{
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					navalShipAgents.SetSpawnReinforcements(value);
				}
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00070968 File Offset: 0x0006EB68
		internal void SetSpawnReinforcementsForShip(MissionShip ship, bool value)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetSpawnReinforcements(value);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00070988 File Offset: 0x0006EB88
		internal bool GetSpawnReinforcementsForShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.SpawnReinforcements;
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000709A8 File Offset: 0x0006EBA8
		internal int CheckSpawnReinforcements(MBList<Agent> spawnedAgents = null)
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.SpawnReinforcements)
				{
					int num2 = navalShipAgents.CheckSpawnReinforcements(this._tempSpawnedAgentsList);
					num += num2;
					this.NumberOfSpawnedAgents += num2;
					foreach (Agent key in this._tempSpawnedAgentsList)
					{
						this._agentToShipAgents[key] = navalShipAgents;
					}
					if (spawnedAgents != null)
					{
						spawnedAgents.AddRange(this._tempSpawnedAgentsList);
					}
					this._tempSpawnedAgentsList.Clear();
				}
			}
			return num;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00070A8C File Offset: 0x0006EC8C
		internal void InitializeReinforcementTimers(bool randomizeTimers, bool autoComputeDurations)
		{
			if (autoComputeDurations)
			{
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					navalShipAgents.SetReinforcementSpawnDuration(0f);
				}
			}
			foreach (NavalShipAgents navalShipAgents2 in this._allShipAgents)
			{
				navalShipAgents2.InitializeReinforcementTimer(randomizeTimers);
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00070B24 File Offset: 0x0006ED24
		internal void SetReinforcementSpawnDurationOfShip(MissionShip ship, float duration)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetReinforcementSpawnDuration(duration);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00070B44 File Offset: 0x0006ED44
		internal void AutoComputeReinforcementSpawnDurations()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.SetReinforcementSpawnDuration(0f);
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00070B9C File Offset: 0x0006ED9C
		internal void ClearRecentlySwappedAgents()
		{
			this._recentlySwappedAgents.Clear();
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00070BAC File Offset: 0x0006EDAC
		internal void OnAgentRemoved(Agent agent)
		{
			NavalShipAgents targetShipAgentsData;
			if (this._agentToShipAgents.TryGetValue(agent, out targetShipAgentsData))
			{
				this.RemoveAgentAux(agent, targetShipAgentsData);
				this.RemoveTroopOriginAux(agent.Origin);
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00070BE0 File Offset: 0x0006EDE0
		internal void OnShipSpawned(MissionShip ship, bool ignoreTroopCapacities)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents = new NavalShipAgents(ship, this);
			navalShipAgents.SetIgnoreCapacityChecks(ignoreTroopCapacities);
			this._allShipAgents.Add(navalShipAgents);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00070C14 File Offset: 0x0006EE14
		internal void OnShipRemoved(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			if (this.TryGetShipAgents(ship, out navalShipAgents))
			{
				if (this.AgentsLogic.IsDeploymentMode && !this.AgentsLogic.IsMissionEnding)
				{
					while (navalShipAgents.ActiveAgents.Count > 0)
					{
						Agent agent = navalShipAgents.ActiveAgents.Last<Agent>();
						this.UnassignAgentAux(navalShipAgents, agent);
					}
					while (navalShipAgents.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(navalShipAgents);
						this.EnqueueUnassignedTroop(navalTroopAssignment);
					}
				}
				else
				{
					while (navalShipAgents.ActiveAgents.Count > 0)
					{
						Agent agent2 = navalShipAgents.ActiveAgents.Last<Agent>();
						this.RemoveAgentAux(agent2, navalShipAgents);
						this.RemoveTroopOriginAux(agent2.Origin);
						if (agent2 != Agent.Main)
						{
							agent2.FadeOut(true, true);
						}
					}
					while (navalShipAgents.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment2 = this.DequeueReservedTroop(navalShipAgents);
						this.RemoveTroopOriginAux(navalTroopAssignment2.Origin);
					}
				}
				this._allShipAgents.RemoveAll((NavalShipAgents sAgentsData) => sAgentsData.Ship == ship);
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00070D1C File Offset: 0x0006EF1C
		internal void OnShipsSwapped(MissionShip ship, MissionShip ship2)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.OnShipSwapped(ship2);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00070D3C File Offset: 0x0006EF3C
		internal void OnShipTransferredToFormation(MissionShip ship, Formation oldFormation)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			foreach (Agent agent in navalShipAgents.ActiveAgents)
			{
				bool flag = agent == oldFormation.Captain;
				this.SetManagedAgentFormation(agent, ship.Formation);
				if (flag)
				{
					this.SetManagedCaptainOfFormation(agent, ship.Formation);
				}
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00070DB8 File Offset: 0x0006EFB8
		internal void OnEndDeploymentMode()
		{
			int num = 0;
			while (this.NumberOfUnassignedTroops > 0)
			{
				NavalTroopAssignment navalTroopAssignment;
				this.DequeueUnassignedTroop(out navalTroopAssignment);
				IAgentOriginBase origin = navalTroopAssignment.Origin;
				if (navalTroopAssignment.HasAgent)
				{
					navalTroopAssignment.Agent.FadeOut(true, true);
					num++;
				}
				this.RemoveTroopOriginAux(origin);
			}
			foreach (KeyValuePair<Agent, MissionShip> keyValuePair in this._unassignedReservedAgents)
			{
				keyValuePair.Key.FadeOut(true, true);
				num++;
			}
			this._unassignedReservedAgents.Clear();
			this.NumberOfSpawnedAgents -= num;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.OnEndDeploymentMode();
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00070EB0 File Offset: 0x0006F0B0
		internal void SetManagedAgentFormation(Agent agent, Formation formation)
		{
			Formation formation2 = agent.Formation;
			if (formation2 != formation)
			{
				if (formation2 != null && formation2.Captain == agent)
				{
					this.SetManagedCaptainOfFormation(null, formation2);
				}
				agent.Formation = formation;
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00070EE3 File Offset: 0x0006F0E3
		internal void SetManagedCaptainOfFormation(Agent captain, Formation formation)
		{
			if (formation.Captain != captain)
			{
				formation.Captain = captain;
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00070EF8 File Offset: 0x0006F0F8
		internal void AddTroopOrigin(IAgentOriginBase origin)
		{
			this.AddTroopOriginAux(origin);
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Create(origin, null);
			this.EnqueueUnassignedTroop(navalTroopAssignment);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00070F1C File Offset: 0x0006F11C
		internal bool SpawnExistingHero(IAgentOriginBase heroOrigin, MissionShip ship, out Agent spawnedHero)
		{
			spawnedHero = null;
			Agent agent;
			MissionShip missionShip;
			if (this.IsAgentOnAnyShip(heroOrigin, out agent, out missionShip))
			{
				return false;
			}
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (this.AgentsLogic.IsDeploymentMode)
			{
				this.MakeSpaceForOneAgent(navalShipAgents, true);
			}
			NavalTroopAssignment navalTroopAssignment;
			bool flag = this._unassignedTroops.TryGetValue(heroOrigin, out navalTroopAssignment);
			if (flag && navalTroopAssignment.HasAgent)
			{
				spawnedHero = this.ReassignAgentAux(navalShipAgents, navalTroopAssignment.Agent);
			}
			else
			{
				NavalTroopAssignment navalTroopAssignment2 = NavalTroopAssignment.Invalid();
				bool flag2;
				if (flag)
				{
					this.DequeueUnassignedTroop(navalTroopAssignment.Origin, out navalTroopAssignment2);
					flag2 = true;
				}
				else
				{
					NavalShipAgents navalShipAgents2 = null;
					foreach (NavalShipAgents navalShipAgents3 in this._allShipAgents)
					{
						if (navalShipAgents3.IsOriginInReserves(heroOrigin))
						{
							navalShipAgents2 = navalShipAgents3;
							break;
						}
					}
					this.DequeueReservedTroop(heroOrigin, navalShipAgents2, out navalTroopAssignment2);
					if (navalShipAgents2 != navalShipAgents)
					{
						NavalTroopAssignment navalTroopAssignment3;
						if (navalShipAgents.ReservedTroopsCount > 0)
						{
							this.TransferReservedTroop(navalShipAgents, navalShipAgents2, null);
						}
						else if (this.AgentsLogic.IsDeploymentMode && this.DequeueUnassignedTroop(out navalTroopAssignment3))
						{
							this.EnqueueReservedTroop(navalTroopAssignment3, navalShipAgents2);
						}
					}
					flag2 = true;
				}
				if (flag2)
				{
					this.EnqueueReservedTroop(navalTroopAssignment2, navalShipAgents);
					bool flag3;
					spawnedHero = navalShipAgents.SpawnHeroFromReserve(heroOrigin, out flag3);
					this._agentToShipAgents[spawnedHero] = navalShipAgents;
					if (!flag3)
					{
						int numberOfSpawnedAgents = this.NumberOfSpawnedAgents;
						this.NumberOfSpawnedAgents = numberOfSpawnedAgents + 1;
					}
				}
			}
			return spawnedHero != null;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0007108C File Offset: 0x0006F28C
		internal void AssignAndTeleportCrewToShipMachines(MissionShip targetShip)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(targetShip, out navalShipAgents);
			navalShipAgents.AssignAndTeleportCrewToShipMachines();
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000710AC File Offset: 0x0006F2AC
		internal void AssignAndTeleportCrewToShipMachines()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.AssignAndTeleportCrewToShipMachines();
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000710FC File Offset: 0x0006F2FC
		internal void UnassignTroops()
		{
			this.UnassignIncompatibleTroops();
			this.UnassignExcessTroopsFromShips();
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x0007110C File Offset: 0x0006F30C
		internal void SetTroopTraitsFilter(MissionShip ship, TroopTraitsMask troopTraitsFilter)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetTroopTraitsFilter(troopTraitsFilter);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0007112C File Offset: 0x0006F32C
		private void UnassignIncompatibleTroops()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				foreach (Agent agent in navalShipAgents.ActiveAgents)
				{
					if (!navalShipAgents.IsAgentCompatibleWithShip(agent, false))
					{
						this._tempIncompatibleAgentsList.Add(agent);
						agent.Formation.OnBatchUnitRemovalStart();
					}
				}
				foreach (Agent agent2 in this._tempIncompatibleAgentsList)
				{
					this.UnassignAgentAux(navalShipAgents, agent2);
				}
				foreach (Team team in Mission.Current.Teams)
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						formation.OnBatchUnitRemovalEnd();
					}
				}
				this._tempIncompatibleAgentsList.Clear();
				foreach (NavalTroopAssignment navalTroopAssignment in navalShipAgents.ReservedTroops)
				{
					IAgentOriginBase origin = navalTroopAssignment.Origin;
					if (!navalShipAgents.IsTroopCompatibleWithShip(origin))
					{
						this._tempIncompatibleReservesList.Add(origin);
					}
				}
				foreach (IAgentOriginBase troopOrigin in this._tempIncompatibleReservesList)
				{
					NavalTroopAssignment navalTroopAssignment2;
					this.DequeueReservedTroop(troopOrigin, navalShipAgents, out navalTroopAssignment2);
					this.EnqueueUnassignedTroop(navalTroopAssignment2);
				}
				this._tempIncompatibleReservesList.Clear();
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000713B0 File Offset: 0x0006F5B0
		private void UnassignExcessTroopsFromShips()
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				num += navalShipAgents.MissingTroopCount;
			}
			int num2 = 0;
			bool flag = true;
			while (num2 < num && flag)
			{
				flag = false;
				float num3 = 0f;
				NavalShipAgents navalShipAgents2 = null;
				foreach (NavalShipAgents navalShipAgents3 in this._allShipAgents)
				{
					if (navalShipAgents3.TroopFillRatio >= num3)
					{
						num3 = navalShipAgents3.TroopFillRatio;
						navalShipAgents2 = navalShipAgents3;
					}
				}
				if (navalShipAgents2 != null)
				{
					if (navalShipAgents2.ActiveAgents.Count > 0)
					{
						Agent agent = null;
						if (!Extensions.IsEmpty<Agent>(navalShipAgents2.ActiveNonHeroAgents))
						{
							agent = Extensions.MinBy<Agent, float>(navalShipAgents2.ActiveNonHeroAgents, (Agent a2) => NavalAgentsLogic.GetAgentPriority(a2));
						}
						if (agent == null)
						{
							agent = Extensions.MinBy<Agent, float>(navalShipAgents2.ActiveHeroAgents, (Agent a) => NavalAgentsLogic.GetAgentPriority(a));
						}
						if (!agent.IsMainAgent && !agent.IsPlayerTroop && agent != navalShipAgents2.Ship.Formation.Captain)
						{
							this.UnassignAgentAux(navalShipAgents2, agent);
							num2++;
							flag = true;
						}
					}
					if (!flag && navalShipAgents2.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(navalShipAgents2);
						this.EnqueueUnassignedTroop(navalTroopAssignment);
						num2++;
						flag = true;
					}
				}
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00071564 File Offset: 0x0006F764
		internal void SetTroopClassFilter(MissionShip ship, TroopTraitsMask troopClassFilter)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetTroopClassFilter(troopClassFilter);
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00071582 File Offset: 0x0006F782
		private void AddTroopOriginAux(IAgentOriginBase troopOrigin)
		{
			this._allTroopOrigins.Add(troopOrigin);
			if (troopOrigin.Troop.IsHero)
			{
				this._allHeroOrigins.Add(troopOrigin);
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000715AB File Offset: 0x0006F7AB
		public void RemoveTroopOriginAux(IAgentOriginBase troopOrigin)
		{
			this._allTroopOrigins.Remove(troopOrigin);
			if (troopOrigin.Troop.IsHero)
			{
				this._allHeroOrigins.Remove(troopOrigin);
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000715D4 File Offset: 0x0006F7D4
		private bool AddReservedTroopToShipAux(IAgentOriginBase agentOrigin, NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.IsOriginInReserves(agentOrigin))
			{
				return true;
			}
			if (this.AgentsLogic.IsDeploymentMode || shipAgentsData.CanAddMoreReserves)
			{
				NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
				if (shipAgentsData.CanAddMoreReserves && !this._allTroopOrigins.Contains(agentOrigin))
				{
					this.AddTroopOriginAux(agentOrigin);
					navalTroopAssignment = NavalTroopAssignment.Create(agentOrigin, null);
				}
				else if (this.AgentsLogic.IsDeploymentMode)
				{
					this.DequeueUnassignedTroop(agentOrigin, out navalTroopAssignment);
				}
				if (navalTroopAssignment.IsValid)
				{
					this.EnqueueReservedTroop(navalTroopAssignment, shipAgentsData);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0007165C File Offset: 0x0006F85C
		private bool RemoveReservedTroopFromShipAux(NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.ReservedTroopsCount > 0)
			{
				NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(shipAgentsData);
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.EnqueueUnassignedTroop(navalTroopAssignment);
				}
				else
				{
					this.RemoveTroopOriginAux(navalTroopAssignment.Origin);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000716A0 File Offset: 0x0006F8A0
		private void UpdateTemporaryShipsWithMissingTroopsAux(int shipIndex, NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.HasMissingTroops)
			{
				int num = shipIndex;
				while (num > 0 && this._tempShipsWithMissingTroops[num - 1].TroopFillRatio < shipAgentsData.TroopFillRatio)
				{
					this._tempShipsWithMissingTroops[num] = this._tempShipsWithMissingTroops[num - 1];
					num--;
				}
				if (num != shipIndex)
				{
					this._tempShipsWithMissingTroops[num] = shipAgentsData;
					return;
				}
			}
			else
			{
				this._tempShipsWithMissingTroops.RemoveAt(shipIndex);
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00071714 File Offset: 0x0006F914
		private bool TryGetShipAgents(MissionShip ship, out NavalShipAgents shipAgents)
		{
			shipAgents = null;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.Ship == ship)
				{
					shipAgents = navalShipAgents;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00071778 File Offset: 0x0006F978
		private void EnqueueUnassignedTroop(in NavalTroopAssignment troop)
		{
			this._unassignedTroops.Add(troop.Origin, troop);
			MBSortedMultiList<int, NavalTroopAssignment> unassignedOrderedTroops = this._unassignedOrderedTroops;
			NavalTroopAssignment navalTroopAssignment = troop;
			unassignedOrderedTroops.Add(navalTroopAssignment.Priority, troop);
			this._unassignedTroopCountData.Add(troop);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x000717C8 File Offset: 0x0006F9C8
		private bool DequeueUnassignedTroop(IAgentOriginBase troopOrigin, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				int num = this._unassignedOrderedTroops.FindIndex((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.Origin == troopOrigin, !troopOrigin.Troop.IsHero);
				if (num >= 0)
				{
					dequeuedTroop = this._unassignedOrderedTroops[num];
					this._unassignedOrderedTroops.RemoveAt(num);
					this._unassignedTroops.Remove(dequeuedTroop.Origin);
					this._unassignedTroopCountData.Remove(dequeuedTroop);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0007186C File Offset: 0x0006FA6C
		private bool DequeueUnassignedTroop(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				dequeuedTroop = this._unassignedOrderedTroops.LastValue;
				this._unassignedOrderedTroops.RemoveLast();
				this._unassignedTroops.Remove(dequeuedTroop.Origin);
				this._unassignedTroopCountData.Remove(dequeuedTroop);
				return true;
			}
			return false;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000718D0 File Offset: 0x0006FAD0
		internal void AssignTroops(bool useDynamicTroopTraits = false)
		{
			this._tempShipsWithMissingTroops.Clear();
			using (List<NavalShipAgents>.Enumerator enumerator = this._allShipAgents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NavalShipAgents navalShipAgents = enumerator.Current;
					if (navalShipAgents.HasMissingTroops)
					{
						int num = 0;
						while (num < this._tempShipsWithMissingTroops.Count && navalShipAgents.TroopFillRatio < this._tempShipsWithMissingTroops[num].TroopFillRatio)
						{
							num++;
						}
						this._tempShipsWithMissingTroops.Insert(num, navalShipAgents);
					}
				}
				goto IL_141;
			}
			IL_81:
			int num2 = -1;
			int num3 = -1;
			NavalTroopAssignment navalTroopAssignment;
			this.DequeueUnassignedTroop(out navalTroopAssignment);
			TroopTraitsMask traitsMask;
			if (useDynamicTroopTraits && navalTroopAssignment.Agent != null)
			{
				traitsMask = navalTroopAssignment.Agent.GetTraitsMask();
			}
			else
			{
				traitsMask = navalTroopAssignment.Origin.GetTraitsMask();
			}
			for (int i = this._tempShipsWithMissingTroops.Count - 1; i >= 0; i--)
			{
				NavalShipAgents navalShipAgents2 = this._tempShipsWithMissingTroops[i];
				if (navalShipAgents2.IsTroopCompatibleWithClassFilter(traitsMask))
				{
					int traitsFilterPriority = navalShipAgents2.GetTraitsFilterPriority(navalTroopAssignment, false);
					if (traitsFilterPriority > num2)
					{
						num2 = traitsFilterPriority;
						num3 = i;
					}
				}
			}
			if (num3 >= 0)
			{
				NavalShipAgents shipAgentsData = this._tempShipsWithMissingTroops[num3];
				this.EnqueueReservedTroop(navalTroopAssignment, shipAgentsData);
				this.UpdateTemporaryShipsWithMissingTroopsAux(num3, shipAgentsData);
			}
			else
			{
				this._tempUnassignedTroops.Add(navalTroopAssignment);
			}
			IL_141:
			if (this.NumberOfUnassignedTroops <= 0)
			{
				int num4 = 0;
				while (num4 < this._tempUnassignedTroops.Count && this._tempShipsWithMissingTroops.Count > 0)
				{
					NavalTroopAssignment navalTroopAssignment2 = this._tempUnassignedTroops[num4];
					int num5 = this._tempShipsWithMissingTroops.Count - 1;
					NavalShipAgents shipAgentsData2 = this._tempShipsWithMissingTroops[num5];
					this.EnqueueReservedTroop(navalTroopAssignment2, shipAgentsData2);
					this.UpdateTemporaryShipsWithMissingTroopsAux(num5, shipAgentsData2);
					this._tempUnassignedTroops[num4] = NavalTroopAssignment.Invalid();
					num4++;
				}
				if (this._tempUnassignedTroops.Count > 0)
				{
					foreach (NavalTroopAssignment navalTroopAssignment3 in this._tempUnassignedTroops)
					{
						if (navalTroopAssignment3.IsValid)
						{
							this.EnqueueUnassignedTroop(navalTroopAssignment3);
						}
					}
					this._tempUnassignedTroops.Clear();
				}
				return;
			}
			goto IL_81;
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00071B1C File Offset: 0x0006FD1C
		private bool DequeueUnassignedAgent(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				int num = this._unassignedOrderedTroops.FindIndex((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.HasAgent, false);
				if (num >= 0)
				{
					dequeuedTroop = this._unassignedOrderedTroops[num];
					this._unassignedOrderedTroops.RemoveAt(num);
					this._unassignedTroops.Remove(dequeuedTroop.Origin);
					this._unassignedTroopCountData.Remove(dequeuedTroop);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00071BB4 File Offset: 0x0006FDB4
		private void EnqueueReservedTroop(in NavalTroopAssignment troop, NavalShipAgents shipAgentsData)
		{
			shipAgentsData.EnqueueReservedTroop(troop);
			NavalTroopAssignment navalTroopAssignment = troop;
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents.Add(troop.Agent, shipAgentsData.Ship);
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00071BF0 File Offset: 0x0006FDF0
		private bool RemoveReservedTroopFromShipAux(IAgentOriginBase troopOrigin, NavalShipAgents shipAgentsData)
		{
			NavalTroopAssignment navalTroopAssignment;
			if (shipAgentsData.ReservedTroopsCount > 0 && this.DequeueReservedTroop(troopOrigin, shipAgentsData, out navalTroopAssignment))
			{
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.EnqueueUnassignedTroop(navalTroopAssignment);
				}
				else
				{
					this.RemoveTroopOriginAux(navalTroopAssignment.Origin);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00071C38 File Offset: 0x0006FE38
		private NavalTroopAssignment DequeueReservedTroop(NavalShipAgents shipAgentsData)
		{
			NavalTroopAssignment navalTroopAssignment;
			shipAgentsData.DequeueReservedTroop(out navalTroopAssignment);
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents.Remove(navalTroopAssignment.Agent);
			}
			return navalTroopAssignment;
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00071C6A File Offset: 0x0006FE6A
		private bool DequeueReservedTroop(IAgentOriginBase troopOrigin, NavalShipAgents shipAgentsData, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (shipAgentsData.DequeueReservedTroop(troopOrigin, out dequeuedTroop))
			{
				if (dequeuedTroop.HasAgent)
				{
					this._unassignedReservedAgents.Remove(dequeuedTroop.Agent);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00071CA0 File Offset: 0x0006FEA0
		private void TransferReservedTroop(NavalShipAgents fromShipAgentsData, NavalShipAgents toShipAgentsData, IAgentOriginBase troopOrigin = null)
		{
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
			if (troopOrigin != null)
			{
				fromShipAgentsData.DequeueReservedTroop(troopOrigin, out navalTroopAssignment);
			}
			else
			{
				fromShipAgentsData.DequeueReservedTroop(out navalTroopAssignment);
			}
			toShipAgentsData.EnqueueReservedTroop(navalTroopAssignment);
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents[navalTroopAssignment.Agent] = toShipAgentsData.Ship;
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00071CF4 File Offset: 0x0006FEF4
		private void UnassignAgentAux(NavalShipAgents shipAgentsData, Agent agent)
		{
			this.RemoveAgentAux(agent, shipAgentsData);
			MissionShip ship = shipAgentsData.Ship;
			agent.SetDetachableFromFormation(false);
			agent.SetRenderCheckEnabled(false);
			agent.AgentVisuals.SetVisible(false);
			agent.SetIsPhysicsForceClosed(true);
			AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
			agent.RemoveComponent(component);
			AgentNavalAIComponent component2 = agent.GetComponent<AgentNavalAIComponent>();
			agent.RemoveComponent(component2);
			NavalMissionDeploymentPlanningLogic navalMissionDeploymentPlanningLogic;
			Mission.Current.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(ref navalMissionDeploymentPlanningLogic);
			Vec2 vec;
			navalMissionDeploymentPlanningLogic.GetMeanBoundaryPosition(agent.Team, out vec, 0);
			agent.TeleportToPosition(vec.ToVec3(500f));
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Create(agent.Origin, agent);
			this.EnqueueUnassignedTroop(navalTroopAssignment);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00071D94 File Offset: 0x0006FF94
		internal Agent ReassignAgentAux(NavalShipAgents shipAgentsData, Agent agent = null)
		{
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
			if (agent == null)
			{
				this.DequeueUnassignedAgent(out navalTroopAssignment);
			}
			else if (this._unassignedReservedAgents.ContainsKey(agent))
			{
				this._unassignedReservedAgents.Remove(agent);
				navalTroopAssignment = NavalTroopAssignment.Create(agent.Origin, agent);
			}
			else
			{
				this.DequeueUnassignedTroop(agent.Origin, out navalTroopAssignment);
			}
			agent = navalTroopAssignment.Agent;
			AgentNavalComponent agentNavalComponent = agent.GetComponent<AgentNavalComponent>();
			AgentNavalAIComponent agentNavalAIComponent = agent.GetComponent<AgentNavalAIComponent>();
			agentNavalComponent = new AgentNavalComponent(agent);
			agent.AddComponent(agentNavalComponent);
			agentNavalAIComponent = new AgentNavalAIComponent(agent);
			agent.AddComponent(agentNavalAIComponent);
			agentNavalComponent.Initialize();
			agent.AgentVisuals.SetVisible(true);
			agent.SetRenderCheckEnabled(true);
			agent.SetIsPhysicsForceClosed(false);
			if (!agent.IsPlayerTroop)
			{
				agent.SetDetachableFromFormation(true);
			}
			this.AddAgentAux(agent, shipAgentsData);
			return agent;
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00071E58 File Offset: 0x00070058
		internal void SetRestrictRecentlySwappedAgentTransfers(bool value)
		{
			if (this.RestrictRecentlySwappedAgentTransfers && !value)
			{
				this.ClearRecentlySwappedAgents();
			}
			this.RestrictRecentlySwappedAgentTransfers = value;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00071E72 File Offset: 0x00070072
		private void AddAgentAux(Agent agent, NavalShipAgents shipAgentsData)
		{
			shipAgentsData.AddAgent(agent);
			this._agentToShipAgents[agent] = shipAgentsData;
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00071E88 File Offset: 0x00070088
		private void RemoveAgentAux(Agent agent, NavalShipAgents targetShipAgentsData)
		{
			targetShipAgentsData.RemoveAgent(agent);
			this._agentToShipAgents.Remove(agent);
			if (this._recentlySwappedAgents.Count > 0)
			{
				this._recentlySwappedAgents.Remove(agent);
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00071EB9 File Offset: 0x000700B9
		private void TransferAgentAux(Agent agent, NavalShipAgents originShipAgentsData, NavalShipAgents targetShipAgentsData)
		{
			if (originShipAgentsData != null)
			{
				originShipAgentsData.RemoveAgent(agent);
			}
			targetShipAgentsData.AddAgent(agent);
			this._agentToShipAgents[agent] = targetShipAgentsData;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00071EDC File Offset: 0x000700DC
		private void MakeSpaceForOneAgent(NavalShipAgents shipAgentsData, bool ignorePlayerTroop = true)
		{
			while (shipAgentsData.MissingAgentCountOnMainDeck == 0 && shipAgentsData.ActiveAgents.Count > 0)
			{
				Agent minimumPriorityActiveAgent = shipAgentsData.GetMinimumPriorityActiveAgent(null);
				if (ignorePlayerTroop && minimumPriorityActiveAgent.IsPlayerTroop)
				{
					break;
				}
				this.UnassignAgentAux(shipAgentsData, minimumPriorityActiveAgent);
			}
			this.MakeSpaceInReserves(shipAgentsData);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00071F23 File Offset: 0x00070123
		private void MakeSpaceInReserves(NavalShipAgents shipAgentsData)
		{
			while (shipAgentsData.MissingTroopCount == 0 && shipAgentsData.ReservedTroopsCount > 0)
			{
				this.RemoveReservedTroopFromShipAux(shipAgentsData);
			}
		}

		// Token: 0x040008F2 RID: 2290
		internal readonly BattleSideEnum BattleSide;

		// Token: 0x040008F3 RID: 2291
		internal readonly TeamSideEnum TeamSide;

		// Token: 0x040008F4 RID: 2292
		internal readonly NavalAgentsLogic AgentsLogic;

		// Token: 0x040008F8 RID: 2296
		private readonly HashSet<IAgentOriginBase> _allTroopOrigins;

		// Token: 0x040008F9 RID: 2297
		private readonly HashSet<IAgentOriginBase> _allHeroOrigins;

		// Token: 0x040008FA RID: 2298
		private readonly MBList<NavalShipAgents> _allShipAgents;

		// Token: 0x040008FB RID: 2299
		private readonly Dictionary<IAgentOriginBase, NavalTroopAssignment> _unassignedTroops;

		// Token: 0x040008FC RID: 2300
		private readonly Dictionary<Agent, NavalShipAgents> _agentToShipAgents;

		// Token: 0x040008FD RID: 2301
		private readonly MBSortedMultiList<int, NavalTroopAssignment> _unassignedOrderedTroops;

		// Token: 0x040008FE RID: 2302
		private NavalTeamAgents.TroopCountData _unassignedTroopCountData;

		// Token: 0x040008FF RID: 2303
		private readonly Dictionary<Agent, MissionShip> _unassignedReservedAgents;

		// Token: 0x04000900 RID: 2304
		private MBList<Agent> _tempSpawnedAgentsList;

		// Token: 0x04000901 RID: 2305
		private MBList<NavalTroopAssignment> _tempUnassignedTroops;

		// Token: 0x04000902 RID: 2306
		private MBList<NavalShipAgents> _tempShipsWithMissingTroops;

		// Token: 0x04000903 RID: 2307
		private MBList<Agent> _tempIncompatibleAgentsList;

		// Token: 0x04000904 RID: 2308
		private MBList<IAgentOriginBase> _tempIncompatibleReservesList;

		// Token: 0x04000905 RID: 2309
		private MBList<Agent> _tempAgentsNotUsingMachines;

		// Token: 0x04000906 RID: 2310
		private MBList<Agent> _recentlySwappedAgents = new MBList<Agent>();

		// Token: 0x02000225 RID: 549
		private struct TroopCountData
		{
			// Token: 0x170003CB RID: 971
			// (get) Token: 0x06001947 RID: 6471 RVA: 0x000A815C File Offset: 0x000A635C
			public int NonHeroOriginsCount
			{
				get
				{
					return this._nonHeroOriginsCount;
				}
			}

			// Token: 0x170003CC RID: 972
			// (get) Token: 0x06001948 RID: 6472 RVA: 0x000A8164 File Offset: 0x000A6364
			public int HeroOriginsCount
			{
				get
				{
					return this._heroOriginsCount;
				}
			}

			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06001949 RID: 6473 RVA: 0x000A816C File Offset: 0x000A636C
			public int NonHeroAgentsCount
			{
				get
				{
					return this._nonHeroAgentsCount;
				}
			}

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x0600194A RID: 6474 RVA: 0x000A8174 File Offset: 0x000A6374
			public int HeroAgentsCount
			{
				get
				{
					return this._heroAgentsCount;
				}
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x0600194B RID: 6475 RVA: 0x000A817C File Offset: 0x000A637C
			public int OriginsCount
			{
				get
				{
					return this._nonHeroOriginsCount + this._heroOriginsCount;
				}
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x0600194C RID: 6476 RVA: 0x000A818B File Offset: 0x000A638B
			public int AgentsCount
			{
				get
				{
					return this._nonHeroAgentsCount + this._heroAgentsCount;
				}
			}

			// Token: 0x0600194D RID: 6477 RVA: 0x000A819C File Offset: 0x000A639C
			public void Add(in NavalTroopAssignment troop)
			{
				NavalTroopAssignment navalTroopAssignment = troop;
				if (navalTroopAssignment.HasAgent)
				{
					if (troop.Agent.IsHero)
					{
						this._heroAgentsCount++;
						return;
					}
					this._nonHeroAgentsCount++;
					return;
				}
				else
				{
					if (troop.Origin.Troop.IsHero)
					{
						this._heroOriginsCount++;
						return;
					}
					this._nonHeroOriginsCount++;
					return;
				}
			}

			// Token: 0x0600194E RID: 6478 RVA: 0x000A8214 File Offset: 0x000A6414
			public void Remove(in NavalTroopAssignment troop)
			{
				NavalTroopAssignment navalTroopAssignment = troop;
				if (navalTroopAssignment.HasAgent)
				{
					if (troop.Agent.IsHero)
					{
						this._heroAgentsCount--;
						return;
					}
					this._nonHeroAgentsCount--;
					return;
				}
				else
				{
					if (troop.Origin.Troop.IsHero)
					{
						this._heroOriginsCount--;
						return;
					}
					this._nonHeroOriginsCount--;
					return;
				}
			}

			// Token: 0x0600194F RID: 6479 RVA: 0x000A828C File Offset: 0x000A648C
			public bool Equals(in NavalTeamAgents.TroopCountData other)
			{
				int heroOriginsCount = this._heroOriginsCount;
				NavalTeamAgents.TroopCountData troopCountData = other;
				if (heroOriginsCount == troopCountData.HeroOriginsCount)
				{
					int nonHeroOriginsCount = this._nonHeroOriginsCount;
					troopCountData = other;
					if (nonHeroOriginsCount == troopCountData.NonHeroOriginsCount)
					{
						int heroAgentsCount = this._heroAgentsCount;
						troopCountData = other;
						if (heroAgentsCount == troopCountData.HeroAgentsCount)
						{
							int nonHeroAgentsCount = this._nonHeroAgentsCount;
							troopCountData = other;
							return nonHeroAgentsCount == troopCountData.NonHeroAgentsCount;
						}
					}
				}
				return false;
			}

			// Token: 0x04000F12 RID: 3858
			private int _nonHeroOriginsCount;

			// Token: 0x04000F13 RID: 3859
			private int _heroOriginsCount;

			// Token: 0x04000F14 RID: 3860
			private int _nonHeroAgentsCount;

			// Token: 0x04000F15 RID: 3861
			private int _heroAgentsCount;
		}
	}
}
