using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C6 RID: 198
	internal class NavalShipAgents
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0006C9D8 File Offset: 0x0006ABD8
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x0006C9E0 File Offset: 0x0006ABE0
		public TroopTraitsMask TroopClassFilter { get; private set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0006C9E9 File Offset: 0x0006ABE9
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0006C9F1 File Offset: 0x0006ABF1
		public TroopTraitsMask TroopTraitsFilter { get; private set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x0006C9FA File Offset: 0x0006ABFA
		internal MBReadOnlyList<Agent> ActiveAgents
		{
			get
			{
				return this._activeAgents;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0006CA02 File Offset: 0x0006AC02
		internal MBReadOnlyList<Agent> ActiveHeroAgents
		{
			get
			{
				return this._activeHeroAgents;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0006CA0A File Offset: 0x0006AC0A
		internal MBReadOnlyList<Agent> ActiveNonHeroAgents
		{
			get
			{
				return this._activeNonHeroAgents;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0006CA12 File Offset: 0x0006AC12
		internal MBSortedMultiList<int, NavalTroopAssignment> ReservedTroops
		{
			get
			{
				return this._reservedOrderedTroops;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x0006CA1A File Offset: 0x0006AC1A
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x0006CA22 File Offset: 0x0006AC22
		internal int ReservedHeroesCount { get; private set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x0006CA2B File Offset: 0x0006AC2B
		internal int ReservedNonHeroesCount
		{
			get
			{
				return this._reservedTroops.Count - this.ReservedHeroesCount;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x0006CA3F File Offset: 0x0006AC3F
		internal int ReservedTroopsCount
		{
			get
			{
				return this._reservedTroops.Count;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0006CA4C File Offset: 0x0006AC4C
		internal int AllTroopsCount
		{
			get
			{
				return this._reservedTroops.Count + this._activeAgents.Count;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0006CA65 File Offset: 0x0006AC65
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x0006CA6D File Offset: 0x0006AC6D
		internal MissionShip Ship { get; private set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x0006CA76 File Offset: 0x0006AC76
		internal bool CanAddMoreReserves
		{
			get
			{
				return this.IgnoreCapacityChecks || this.HasMissingTroops;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x0006CA88 File Offset: 0x0006AC88
		internal bool CanAddMoreAgents
		{
			get
			{
				return this.IgnoreCapacityChecks || (this.HasMissingAgentsOnMainDeck && this.HasMissingTroops);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x0006CAA4 File Offset: 0x0006ACA4
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x0006CAAC File Offset: 0x0006ACAC
		internal bool SpawnReinforcements { get; private set; } = true;

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x0006CAB5 File Offset: 0x0006ACB5
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x0006CABD File Offset: 0x0006ACBD
		internal bool IgnoreCapacityChecks { get; private set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x0006CAC6 File Offset: 0x0006ACC6
		internal bool HasPlayerAgent
		{
			get
			{
				return Agent.Main != null && this._activeHeroAgents.Contains(Agent.Main);
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0006CAE1 File Offset: 0x0006ACE1
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x0006CAE9 File Offset: 0x0006ACE9
		internal int DesiredTroopCount { get; private set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0006CAF2 File Offset: 0x0006ACF2
		internal bool HasMissingTroops
		{
			get
			{
				return this.MissingTroopCount > 0;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0006CAFD File Offset: 0x0006ACFD
		internal int MissingTroopCount
		{
			get
			{
				return MathF.Max(0, MathF.Min(this.DesiredTroopCount, this.Ship.TotalCrewCapacity) - this.AllTroopsCount);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0006CB22 File Offset: 0x0006AD22
		internal int MissingAgentCountOnMainDeck
		{
			get
			{
				return MathF.Max(0, MathF.Min(this.DesiredTroopCount, this.Ship.CrewSizeOnMainDeck) - this.ActiveAgents.Count);
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x0006CB4C File Offset: 0x0006AD4C
		internal bool HasMissingAgentsOnMainDeck
		{
			get
			{
				return this.MissingAgentCountOnMainDeck > 0;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x0006CB57 File Offset: 0x0006AD57
		internal float TroopFillRatio
		{
			get
			{
				if (this.DesiredTroopCount > 0)
				{
					return (float)this.AllTroopsCount / (float)this.DesiredTroopCount;
				}
				if (this.AllTroopsCount != 0)
				{
					return float.MaxValue;
				}
				return 0f;
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0006CB88 File Offset: 0x0006AD88
		internal NavalShipAgents(MissionShip ship, NavalTeamAgents teamAgents)
		{
			this.Ship = ship;
			this._teamAgents = teamAgents;
			this.DesiredTroopCount = this.Ship.TotalCrewCapacity;
			this._reinforcementTimer = new MissionTimer(0f);
			this.SetTroopClassFilter(3);
			this.SetTroopTraitsFilter(0);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0006CC17 File Offset: 0x0006AE17
		internal void InitializeReinforcementTimer(bool randomizeTimers)
		{
			if (randomizeTimers)
			{
				this._reinforcementTimer.Set(MBRandom.RandomFloat * this._reinforcementTimer.GetTimerDuration());
				return;
			}
			this._reinforcementTimer.Reset();
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0006CC44 File Offset: 0x0006AE44
		internal void SetReinforcementSpawnDuration(float duration = 0f)
		{
			if (duration <= 0f)
			{
				duration = NavalAgentsLogic.ComputeReinforcementSpawnDuration(this.ReservedTroopsCount);
			}
			this._reinforcementTimer.SetDuration(duration);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0006CC67 File Offset: 0x0006AE67
		internal void SetIgnoreCapacityChecks(bool value)
		{
			this.IgnoreCapacityChecks = value;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0006CC70 File Offset: 0x0006AE70
		internal void SetSpawnReinforcements(bool value)
		{
			this.SpawnReinforcements = value;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0006CC79 File Offset: 0x0006AE79
		internal void SetTroopClassFilter(TroopTraitsMask troopClassFilter)
		{
			this.TroopClassFilter = troopClassFilter;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0006CC82 File Offset: 0x0006AE82
		internal void SetTroopTraitsFilter(TroopTraitsMask troopTraitsFilter)
		{
			this.TroopTraitsFilter = troopTraitsFilter;
			this._compatibilityTraitsFilter = (troopTraitsFilter & 65151);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0006CC98 File Offset: 0x0006AE98
		internal bool IsAgentCompatibleWithShip(Agent agent, bool checkDynamicCompatibility = false)
		{
			if (agent == this.Ship.Captain || agent.IsPlayerTroop)
			{
				return true;
			}
			TroopTraitsMask troopTraitsMask = checkDynamicCompatibility ? agent.GetTraitsMask() : agent.Origin.GetTraitsMask();
			return this.IsTroopCompatibleWithClassFilter(troopTraitsMask) && this.IsTroopCompatibleWithTraitsFilter(troopTraitsMask, agent.Character.GetBattleTier());
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0006CCF4 File Offset: 0x0006AEF4
		internal bool IsTroopCompatibleWithShip(IAgentOriginBase troopOrigin)
		{
			if (troopOrigin.Troop.IsPlayerCharacter)
			{
				return true;
			}
			TroopTraitsMask traitsMask = troopOrigin.GetTraitsMask();
			bool flag = this.IsTroopCompatibleWithClassFilter(traitsMask);
			bool flag2 = this.IsTroopCompatibleWithTraitsFilter(traitsMask, troopOrigin.Troop.GetBattleTier());
			return flag && flag2;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0006CD34 File Offset: 0x0006AF34
		internal int GetTraitsFilterPriority(NavalTroopAssignment troopAssignment, bool checkDynamicCompatibility = false)
		{
			int troopPriority;
			if (troopAssignment.Agent != null && checkDynamicCompatibility)
			{
				Agent agent = troopAssignment.Agent;
				troopPriority = TroopFilteringUtilities.GetTroopPriority(agent.GetTraitsMask(), agent.Origin.Troop.GetBattleTier(), this.TroopTraitsFilter);
			}
			else
			{
				IAgentOriginBase origin = troopAssignment.Origin;
				troopPriority = TroopFilteringUtilities.GetTroopPriority(origin.GetTraitsMask(), origin.Troop.GetBattleTier(), this.TroopTraitsFilter);
			}
			return troopPriority;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0006CD9E File Offset: 0x0006AF9E
		internal bool IsTroopCompatibleWithClassFilter(TroopTraitsMask troopClassMask)
		{
			return (troopClassMask & this.TroopClassFilter) > 0;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0006CDAC File Offset: 0x0006AFAC
		internal bool IsTroopCompatibleWithTraitsFilter(TroopTraitsMask troopTraitsMask, int troopBattleTier)
		{
			if (this.TroopTraitsFilter == null)
			{
				return true;
			}
			if ((troopTraitsMask & this._compatibilityTraitsFilter) == this._compatibilityTraitsFilter)
			{
				float num = (float)troopBattleTier;
				float num2 = 3.5f;
				if ((this.TroopTraitsFilter & 256) != null && num >= num2)
				{
					return true;
				}
				if ((this.TroopTraitsFilter & 128) != null && num <= num2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0006CE08 File Offset: 0x0006B008
		public void OnShipSwapped(MissionShip newShip)
		{
			this.DesiredTroopCount = ((this.DesiredTroopCount == this.Ship.TotalCrewCapacity) ? newShip.TotalCrewCapacity : Math.Min(this.DesiredTroopCount, newShip.TotalCrewCapacity));
			this.Ship = newShip;
			int num = this.Ship.TotalCrewCapacity - this.Ship.CrewSizeOnMainDeck;
			while (this.ReservedTroopsCount > num)
			{
				NavalTroopAssignment navalTroopAssignment;
				this.DequeueReservedTroop(out navalTroopAssignment);
				this._teamAgents.RemoveTroopOriginAux(navalTroopAssignment.Origin);
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0006CE8B File Offset: 0x0006B08B
		internal void SetDesiredTroopCount(int value)
		{
			this.DesiredTroopCount = value;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0006CE94 File Offset: 0x0006B094
		internal bool IsOriginInReserves(IAgentOriginBase origin)
		{
			return this._reservedTroops.ContainsKey(origin);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0006CEA4 File Offset: 0x0006B0A4
		internal void EnqueueReservedTroop(in NavalTroopAssignment troop)
		{
			MBSortedMultiList<int, NavalTroopAssignment> reservedOrderedTroops = this._reservedOrderedTroops;
			NavalTroopAssignment navalTroopAssignment = troop;
			reservedOrderedTroops.Add(navalTroopAssignment.Priority, troop);
			this._reservedTroops.Add(troop.Origin, troop);
			if (troop.Origin.Troop.IsHero)
			{
				int reservedHeroesCount = this.ReservedHeroesCount;
				this.ReservedHeroesCount = reservedHeroesCount + 1;
			}
			this._teamAgents.AgentsLogic.InvokeTroopAddedToReserves(troop.Origin, this.Ship);
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0006CF28 File Offset: 0x0006B128
		internal bool DequeueReservedTroop(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._reservedOrderedTroops.Count > 0)
			{
				dequeuedTroop = this._reservedOrderedTroops.LastValue;
				this._reservedOrderedTroops.RemoveLast();
				this._reservedTroops.Remove(dequeuedTroop.Origin);
				if (dequeuedTroop.Origin.Troop.IsHero)
				{
					int reservedHeroesCount = this.ReservedHeroesCount;
					this.ReservedHeroesCount = reservedHeroesCount - 1;
				}
			}
			if (dequeuedTroop.IsValid)
			{
				this._teamAgents.AgentsLogic.InvokeTroopRemovedFromReserves(dequeuedTroop.Origin, this.Ship);
			}
			return dequeuedTroop.IsValid;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0006CFC8 File Offset: 0x0006B1C8
		internal bool DequeueReservedTroop(IAgentOriginBase origin, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._reservedTroops.TryGetValue(origin, out dequeuedTroop))
			{
				int priority = NavalTroopAssignment.GetPriority(dequeuedTroop.Origin, dequeuedTroop.Agent);
				int i = this._reservedOrderedTroops.FirstIndexOf(priority);
				while (i <= this._reservedOrderedTroops.Count)
				{
					if (this._reservedOrderedTroops[i].Origin == origin)
					{
						this._reservedOrderedTroops.RemoveAt(i);
						this._reservedTroops.Remove(origin);
						if (origin.Troop.IsHero)
						{
							int reservedHeroesCount = this.ReservedHeroesCount;
							this.ReservedHeroesCount = reservedHeroesCount - 1;
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
			if (dequeuedTroop.IsValid)
			{
				this._teamAgents.AgentsLogic.InvokeTroopRemovedFromReserves(origin, this.Ship);
			}
			return dequeuedTroop.IsValid;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0006D094 File Offset: 0x0006B294
		internal void FillReservedTroops(MBList<IAgentOriginBase> reservedTroops)
		{
			foreach (KeyValuePair<IAgentOriginBase, NavalTroopAssignment> keyValuePair in this._reservedTroops)
			{
				reservedTroops.Add(keyValuePair.Key);
			}
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0006D0F0 File Offset: 0x0006B2F0
		internal void AddAgent(Agent agent)
		{
			this._teamAgents.SetManagedAgentFormation(agent, this.Ship.Formation);
			this._activeAgents.Add(agent);
			if (agent.IsHero)
			{
				this._activeHeroAgents.Add(agent);
			}
			else
			{
				this._activeNonHeroAgents.Add(agent);
			}
			this._teamAgents.AgentsLogic.InvokeAgentAddedToShip(agent, this.Ship);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0006D15C File Offset: 0x0006B35C
		internal void RemoveAgent(Agent agent)
		{
			NavalAgentsLogic.TryStopMachineUseAndReattachAgent(agent);
			agent.TryRemoveAllDetachmentScores();
			if (agent.IsHero)
			{
				this._activeHeroAgents.Remove(agent);
			}
			else
			{
				this._activeNonHeroAgents.Remove(agent);
			}
			this._activeAgents.Remove(agent);
			this._teamAgents.SetManagedAgentFormation(agent, null);
			this._teamAgents.AgentsLogic.InvokeAgentRemovedFromShip(agent, this.Ship);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0006D1CC File Offset: 0x0006B3CC
		[return: TupleElementNames(new string[]
		{
			"spawnedCount",
			"reassignedCount"
		})]
		internal ValueTuple<int, int> SpawnNextBatch(bool isReinforcement, MBList<Agent> spawnedAgents)
		{
			int i = 0;
			int num = 0;
			int num2 = MathF.Min(this.ReservedTroopsCount, this.MissingAgentCountOnMainDeck);
			if (isReinforcement && num2 > 0)
			{
				num2 = Math.Min(this.Ship.CrewSpawnLocalFrames.Count, num2);
			}
			if (num2 > 0)
			{
				while (i < num2)
				{
					NavalTroopAssignment navalTroopAssignment;
					this.DequeueReservedTroop(out navalTroopAssignment);
					Agent item;
					if (navalTroopAssignment.Agent != null)
					{
						item = this.ReassignFromUnassignedReserves(navalTroopAssignment);
					}
					else
					{
						item = this.SpawnAgentAux(navalTroopAssignment.Origin, isReinforcement);
						num++;
					}
					i++;
					spawnedAgents.Add(item);
				}
			}
			int item2 = i - num;
			return new ValueTuple<int, int>(num, item2);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0006D260 File Offset: 0x0006B460
		internal int CheckSpawnReinforcements(MBList<Agent> spawnedAgents)
		{
			int num = 0;
			if (this._reinforcementTimer.Check(true))
			{
				MissionShip ship = this.Ship;
				if (((ship != null) ? ship.Team : null) != null && this.Ship.Formation != null)
				{
					num = this.SpawnNextBatch(true, spawnedAgents).Item1;
					if (num > 0)
					{
						float duration = NavalAgentsLogic.ComputeReinforcementSpawnDuration(this.ReservedTroopsCount);
						this._reinforcementTimer.SetDuration(duration);
					}
				}
			}
			return num;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0006D2CC File Offset: 0x0006B4CC
		internal Agent SpawnHeroFromReserve(IAgentOriginBase heroOrigin, out bool isReassigned)
		{
			NavalTroopAssignment navalTroopAssignment;
			this.DequeueReservedTroop(heroOrigin, out navalTroopAssignment);
			isReassigned = false;
			Agent result;
			if (navalTroopAssignment.Agent != null)
			{
				result = this.ReassignFromUnassignedReserves(navalTroopAssignment);
				isReassigned = true;
			}
			else
			{
				result = this.SpawnAgentAux(heroOrigin, false);
			}
			return result;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0006D308 File Offset: 0x0006B508
		internal void AssignAndTeleportCrewToShipMachines()
		{
			Mission mission = this._teamAgents.AgentsLogic.Mission;
			ShipControllerMachine shipControllerMachine = this.Ship.ShipControllerMachine;
			this.Ship.ShipOrder.ManageShipDetachments();
			if (this.Ship.ShipPlacementDetachment.IsUsedByFormation(this.Ship.Formation))
			{
				do
				{
					this.Ship.ShipPlacementDetachment.Tick();
				}
				while (this.Ship.ShipPlacementDetachment.IsTickRequired);
			}
			bool isTeleportingAgents = mission.IsTeleportingAgents;
			mission.IsTeleportingAgents = true;
			if (shipControllerMachine.PilotStandingPoint.HasAIMovingTo)
			{
				shipControllerMachine.PilotStandingPoint.MovingAgent.UseGameObject(shipControllerMachine.PilotStandingPoint, -1);
				shipControllerMachine.OnPilotAssignedDuringSpawn();
			}
			if (this.Ship.Captain != null && shipControllerMachine.PilotAgent != this.Ship.Captain && (!this.Ship.Captain.IsAIControlled || !shipControllerMachine.IsDisabledForAI))
			{
				this.Ship.Captain.UseGameObject(shipControllerMachine.PilotStandingPoint, -1);
				shipControllerMachine.OnPilotAssignedDuringSpawn();
			}
			foreach (ShipOarMachine shipOarMachine in this.Ship.ShipOarMachines)
			{
				if (shipOarMachine.PilotStandingPoint.HasAIMovingTo)
				{
					shipOarMachine.PilotStandingPoint.MovingAgent.UseGameObject(shipOarMachine.PilotStandingPoint, -1);
					shipOarMachine.OnPilotAssignedDuringSpawn();
				}
			}
			if (this.Ship.ShipSiegeWeapon != null)
			{
				RangedSiegeWeapon shipSiegeWeapon = this.Ship.ShipSiegeWeapon;
				if (shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo)
				{
					shipSiegeWeapon.PilotStandingPoint.MovingAgent.UseGameObject(shipSiegeWeapon.PilotStandingPoint, -1);
					shipSiegeWeapon.OnPilotAssignedDuringSpawn();
				}
			}
			foreach (Agent agent in this._activeAgents)
			{
				if (agent.IsAIControlled && !agent.InteractingWithAnyGameObject())
				{
					agent.ForceUpdateCachedAndFormationValues(true, false);
				}
			}
			mission.IsTeleportingAgents = isTeleportingAgents;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0006D52C File Offset: 0x0006B72C
		internal void OnEndDeploymentMode()
		{
			List<KeyValuePair<int, NavalTroopAssignment>> list = new List<KeyValuePair<int, NavalTroopAssignment>>();
			foreach (NavalTroopAssignment navalTroopAssignment in this._reservedOrderedTroops)
			{
				if (navalTroopAssignment.HasAgent)
				{
					KeyValuePair<int, NavalTroopAssignment> item = new KeyValuePair<int, NavalTroopAssignment>(navalTroopAssignment.Priority, NavalTroopAssignment.Create(navalTroopAssignment.Origin, null));
					list.Add(item);
				}
			}
			this._reservedOrderedTroops.RemoveAll((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.HasAgent);
			this._reservedOrderedTroops.AddRange(list);
			foreach (KeyValuePair<int, NavalTroopAssignment> keyValuePair in list)
			{
				IAgentOriginBase origin = keyValuePair.Value.Origin;
				this._reservedTroops[origin] = NavalTroopAssignment.Create(origin, null);
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0006D634 File Offset: 0x0006B834
		private Agent SpawnAgentAux(IAgentOriginBase agentOrigin, bool isReinforcement)
		{
			MatrixFrame nextOuterInnerSpawnGlobalFrame;
			if (isReinforcement)
			{
				this.Ship.GetNextCrewSpawnGlobalFrame(out nextOuterInnerSpawnGlobalFrame);
			}
			else
			{
				nextOuterInnerSpawnGlobalFrame = this.Ship.GetNextOuterInnerSpawnGlobalFrame();
			}
			Vec2 value = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2.Normalized();
			bool flag = this.Ship.Team.Side == Mission.Current.PlayerTeam.Side;
			Agent agent = Mission.Current.SpawnTroop(agentOrigin, flag, true, false, false, 0, 0, true, true, true, new Vec3?(nextOuterInnerSpawnGlobalFrame.origin), new Vec2?(value), null, null, this.Ship.FormationIndex, false);
			bool flag2 = false;
			foreach (ShipVisualSlotInfo shipVisualSlotInfo in this.Ship.ShipOrigin.GetShipVisualSlotInfos())
			{
				if (shipVisualSlotInfo.VisualSlotTag == "side" && shipVisualSlotInfo.VisualPieceId == "brazier")
				{
					flag2 = true;
				}
			}
			if (agent != null && flag2)
			{
				for (EquipmentIndex equipmentIndex = 0; equipmentIndex < 4; equipmentIndex++)
				{
					EquipmentElement equipmentElement = agent.SpawnEquipment[equipmentIndex];
					ItemObject item = equipmentElement.Item;
					if (item != null && item.ItemType == 5)
					{
						ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("burning_arrows");
						EquipmentElement equipmentElement2;
						equipmentElement2..ctor(@object, null, null, false);
						agent.SpawnEquipment[equipmentIndex] = equipmentElement2;
						MissionWeapon missionWeapon;
						missionWeapon..ctor(equipmentElement2.Item, equipmentElement2.ItemModifier, agentOrigin.Banner);
						agent.RemoveEquippedWeapon(equipmentIndex);
						agent.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon);
					}
					else
					{
						ItemObject item2 = equipmentElement.Item;
						if (item2 != null && item2.ItemType == 6)
						{
							ItemObject object2 = Game.Current.ObjectManager.GetObject<ItemObject>("burning_bolts");
							EquipmentElement equipmentElement3;
							equipmentElement3..ctor(object2, null, null, false);
							agent.SpawnEquipment[equipmentIndex] = equipmentElement3;
							MissionWeapon missionWeapon2;
							missionWeapon2..ctor(equipmentElement3.Item, equipmentElement3.ItemModifier, agentOrigin.Banner);
							agent.RemoveEquippedWeapon(equipmentIndex);
							agent.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon2);
						}
					}
				}
			}
			HumanAIComponent component = agent.GetComponent<HumanAIComponent>();
			if (component != null)
			{
				component.ForceDisablePickUpForAgent();
			}
			this.AddAgent(agent);
			return agent;
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0006D880 File Offset: 0x0006BA80
		private Agent ReassignFromUnassignedReserves(NavalTroopAssignment suppliedTroop)
		{
			this._teamAgents.ReassignAgentAux(this, suppliedTroop.Agent);
			return suppliedTroop.Agent;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0006D89C File Offset: 0x0006BA9C
		internal Agent GetMinimumPriorityActiveAgent(MBList<Agent> agentsToIgnore = null)
		{
			Agent result = null;
			float num = float.MaxValue;
			bool flag = agentsToIgnore != null && agentsToIgnore.Count > 0;
			foreach (Agent agent in this.ActiveAgents)
			{
				if (!flag || !agentsToIgnore.Contains(agent))
				{
					float agentPriority = NavalAgentsLogic.GetAgentPriority(agent);
					if (agentPriority <= num)
					{
						result = agent;
						num = agentPriority;
					}
				}
			}
			return result;
		}

		// Token: 0x040008B8 RID: 2232
		private readonly MBList<Agent> _activeAgents = new MBList<Agent>();

		// Token: 0x040008B9 RID: 2233
		private readonly MBList<Agent> _activeHeroAgents = new MBList<Agent>();

		// Token: 0x040008BA RID: 2234
		private readonly MBList<Agent> _activeNonHeroAgents = new MBList<Agent>();

		// Token: 0x040008BB RID: 2235
		private readonly MBSortedMultiList<int, NavalTroopAssignment> _reservedOrderedTroops = new MBSortedMultiList<int, NavalTroopAssignment>(true);

		// Token: 0x040008BC RID: 2236
		private readonly Dictionary<IAgentOriginBase, NavalTroopAssignment> _reservedTroops = new Dictionary<IAgentOriginBase, NavalTroopAssignment>();

		// Token: 0x040008BD RID: 2237
		private readonly MissionTimer _reinforcementTimer;

		// Token: 0x040008BE RID: 2238
		private readonly NavalTeamAgents _teamAgents;

		// Token: 0x040008BF RID: 2239
		private TroopTraitsMask _compatibilityTraitsFilter;
	}
}
