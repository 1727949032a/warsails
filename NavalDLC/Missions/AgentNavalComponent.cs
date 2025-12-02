using System;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x0200007B RID: 123
	public class AgentNavalComponent : AgentComponent
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00038D36 File Offset: 0x00036F36
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00038D3E File Offset: 0x00036F3E
		public MissionShip SteppedShip { get; private set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00038D47 File Offset: 0x00036F47
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00038D4F File Offset: 0x00036F4F
		public MissionShip FormationShip { get; private set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00038D58 File Offset: 0x00036F58
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00038D60 File Offset: 0x00036F60
		public bool BlockDrowning { get; private set; }

		// Token: 0x06000877 RID: 2167 RVA: 0x00038D6C File Offset: 0x00036F6C
		public AgentNavalComponent(Agent agent) : base(agent)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
			this._lastMovementMode = 0;
			this._lastBreatheTime = agent.Mission.CurrentTime;
			this._lastBreatheCheckTime = agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
			this._lastOffShipCheckTime = agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00038DF2 File Offset: 0x00036FF2
		public override void Initialize()
		{
			this._breatheHoldMaxDurationFinal = MissionGameModels.Current.AgentStatCalculateModel.GetBreatheHoldMaxDuration(this.Agent, 60f) * (MBRandom.RandomFloat + 0.5f);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00038E20 File Offset: 0x00037020
		public override void OnFormationSet()
		{
			base.OnFormationSet();
			if (this.Agent.Formation == null)
			{
				this.FormationShip = null;
				this._parentShipUniqueBitwiseID = 0UL;
				return;
			}
			Team team = this.Agent.Formation.Team;
			this._teamAINavalComponent = (((team != null) ? team.TeamAI : null) as TeamAINavalComponent);
			MissionShip formationShip;
			if (this._navalShipsLogic.GetShip(this.Agent.Team.TeamSide, this.Agent.Formation.FormationIndex, out formationShip))
			{
				this.FormationShip = formationShip;
				this._parentShipUniqueBitwiseID = this.FormationShip.ShipUniqueBitwiseID;
				return;
			}
			this.FormationShip = null;
			this._parentShipUniqueBitwiseID = 0UL;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00038ED0 File Offset: 0x000370D0
		public void OnShipSwapped()
		{
			MissionShip formationShip;
			this._navalShipsLogic.GetShip(this.Agent.Team.TeamSide, this.Agent.Formation.FormationIndex, out formationShip);
			this.FormationShip = formationShip;
			this._parentShipUniqueBitwiseID = this.FormationShip.ShipUniqueBitwiseID;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00038F23 File Offset: 0x00037123
		public void SetCanDrown(bool canDrown)
		{
			this.BlockDrowning = !canDrown;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00038F30 File Offset: 0x00037130
		public float GetBreath()
		{
			float num = (this.Agent.Controller != 1) ? (this._breatheHoldMaxDurationFinal * 2f) : this._breatheHoldMaxDurationFinal;
			return MBMath.ClampFloat((this._lastBreatheTime + 5f + num - this.Agent.Mission.CurrentTime) / num, 0f, 1f);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00038F90 File Offset: 0x00037190
		public override void OnTickParallel(float dt)
		{
			AgentMovementMode agentMovementMode = this.Agent.MovementMode & 3;
			if (agentMovementMode == 2 || agentMovementMode == 3)
			{
				if (this._lastMovementMode != 2 && this._lastMovementMode != 3 && this.Agent.IsHuman)
				{
					this.Agent.SaveEquipmentsOnHand();
					if (this.Agent.GetPrimaryWieldedItemIndex() != -1)
					{
						this.Agent.Mission.AddTickActionMT(0, this.Agent, 0, 1);
					}
					if (this.Agent.GetOffhandWieldedItemIndex() != -1)
					{
						this.Agent.Mission.AddTickActionMT(0, this.Agent, 1, 1);
					}
					this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() & -25);
				}
			}
			else if (this._lastMovementMode != 1 && agentMovementMode == 1 && this.Agent.IsHuman && !Extensions.HasAllFlags<AgentFlag>(this.Agent.GetAgentFlags(), 24))
			{
				this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() | 8 | 16);
			}
			WeakGameEntity steppedEntity = this.Agent.GetSteppedEntity();
			if (steppedEntity != this._steppedEntityCache)
			{
				this._steppedEntityCache = GameEntity.CreateFromWeakEntity(steppedEntity);
				WeakGameEntity root = steppedEntity.Root;
				this.SteppedShip = ((this._steppedEntityCache != null) ? (root.GetFirstScriptWithNameHash(MissionShip.MissionShipScriptNameHash) as MissionShip) : null);
				this._navalAgentsLogic.OnAgentSteppedShipChanged(this.Agent, this.SteppedShip);
				this._steppedNavalPhysicsCached = root.GetFirstScriptOfType<NavalPhysics>();
				this._steppedPlankBridgeSteppedAgentManagerCached = root.GetFirstScriptOfType<PlankBridgeSteppedAgentManager>();
			}
			this._lastMovementMode = agentMovementMode;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0003912C File Offset: 0x0003732C
		public override void OnTick(float dt)
		{
			if (dt > 0f)
			{
				if (this.Agent.IsAIControlled && this._lastOffShipCheckTime + 5f <= this.Agent.Mission.CurrentTime && this._navalAgentsLogic.IsDeploymentFinished)
				{
					this._lastOffShipCheckTime += 5f;
					this.CheckAgentOffShip(false);
				}
				if (!this.BlockDrowning && !this.Agent.Mission.MissionEnded && this._lastBreatheCheckTime + 5f <= this.Agent.Mission.CurrentTime && this._navalAgentsLogic.IsDeploymentFinished)
				{
					this._lastBreatheCheckTime += 5f;
					this.CheckAgentDrown();
				}
				NavalPhysics steppedNavalPhysicsCached = this._steppedNavalPhysicsCached;
				if (steppedNavalPhysicsCached != null)
				{
					steppedNavalPhysicsCached.AddAgentWeightAndPositionInformation(this.Agent);
				}
				PlankBridgeSteppedAgentManager steppedPlankBridgeSteppedAgentManagerCached = this._steppedPlankBridgeSteppedAgentManagerCached;
				if (steppedPlankBridgeSteppedAgentManagerCached == null)
				{
					return;
				}
				steppedPlankBridgeSteppedAgentManagerCached.AddAgentWeightAndPositionInformation(this.Agent);
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00039220 File Offset: 0x00037420
		private void CheckAgentOffShip(bool forceAssumeAgentOnWater = false)
		{
			if (forceAssumeAgentOnWater || this._lastMovementMode == 2 || this._lastMovementMode == 3)
			{
				if (this.FormationShip != null && (this.FormationShip.Physics.NavalSinkingState != NavalPhysics.SinkingState.Floating || this.FormationShip.FireHitPoints <= 0f))
				{
					TeamAINavalComponent teamAINavalComponent = this._teamAINavalComponent;
					Formation formation = (teamAINavalComponent != null) ? teamAINavalComponent.GetNearestAllyShipFormation(this.Agent) : null;
					MissionShip missionShip;
					if (formation != null && this._navalShipsLogic.GetShip(formation, out missionShip) && missionShip != this.FormationShip)
					{
						this._navalAgentsLogic.TransferAgentToShip(this.Agent, missionShip);
						this.FormationShip = missionShip;
						this._parentShipUniqueBitwiseID = missionShip.ShipUniqueBitwiseID;
						return;
					}
					this._navalAgentsLogic.RemoveAgentFromShip(this.Agent, this.FormationShip);
					this.FormationShip = null;
					this._parentShipUniqueBitwiseID = 0UL;
					return;
				}
				else if (this.FormationShip == null)
				{
					TeamAINavalComponent teamAINavalComponent2 = this._teamAINavalComponent;
					Formation formation2 = (teamAINavalComponent2 != null) ? teamAINavalComponent2.GetNearestAllyShipFormation(this.Agent) : null;
					MissionShip missionShip2;
					if (formation2 != null && this._navalShipsLogic.GetShip(formation2, out missionShip2))
					{
						this._navalAgentsLogic.AddAgentToShip(this.Agent, missionShip2);
						this.FormationShip = missionShip2;
						this._parentShipUniqueBitwiseID = missionShip2.ShipUniqueBitwiseID;
						return;
					}
				}
			}
			else if (this.SteppedShip != null && this.SteppedShip.FireHitPoints > 0f && (this._parentShipUniqueBitwiseID & this.SteppedShip.ShipIslandCombinedID) == 0UL)
			{
				TeamAINavalComponent teamAINavalComponent3 = this._teamAINavalComponent;
				Formation formation3 = (teamAINavalComponent3 != null) ? teamAINavalComponent3.GetConnectedAllyFormation(this.SteppedShip.ShipUniqueBitwiseID) : null;
				MissionShip missionShip3;
				if (formation3 != null && this._navalShipsLogic.GetShip(formation3, out missionShip3) && this._parentShipUniqueBitwiseID != missionShip3.ShipUniqueBitwiseID)
				{
					if (this.FormationShip != null)
					{
						this._navalAgentsLogic.TransferAgentToShip(this.Agent, missionShip3);
					}
					else
					{
						this._navalAgentsLogic.AddAgentToShip(this.Agent, missionShip3);
					}
					this.FormationShip = missionShip3;
					this._parentShipUniqueBitwiseID = missionShip3.ShipUniqueBitwiseID;
					return;
				}
				if (this.FormationShip != null)
				{
					this._navalAgentsLogic.RemoveAgentFromShip(this.Agent, this.FormationShip);
					this.FormationShip = null;
					this._parentShipUniqueBitwiseID = 0UL;
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0003944C File Offset: 0x0003764C
		private void CheckAgentDrown()
		{
			AgentMovementMode agentMovementMode = this.Agent.MovementMode & 3;
			if (agentMovementMode != 3 && (this.Agent.Controller != 1 || agentMovementMode != 2))
			{
				this._lastBreatheTime = this.Agent.Mission.CurrentTime;
			}
			if (this.GetBreath() <= 0f)
			{
				this.DrownAgent();
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000394A6 File Offset: 0x000376A6
		public void DrownAgent()
		{
			this.Agent.Mission.AddTickAction(4, this.Agent, 0, 0);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000394C1 File Offset: 0x000376C1
		public void SetupAgentToJumpOffABurningShip()
		{
			if (this.FormationShip != null)
			{
				this.CheckAgentOffShip(true);
			}
			this.SteppedShip = null;
		}

		// Token: 0x040004E2 RID: 1250
		private const float OffShipCheckInterval = 5f;

		// Token: 0x040004E3 RID: 1251
		private const float BreatheCheckInterval = 5f;

		// Token: 0x040004E4 RID: 1252
		private const float BreatheHoldMaxDurationBase = 60f;

		// Token: 0x040004E6 RID: 1254
		private AgentMovementMode _lastMovementMode;

		// Token: 0x040004E7 RID: 1255
		private float _lastBreatheTime;

		// Token: 0x040004E8 RID: 1256
		private float _lastBreatheCheckTime;

		// Token: 0x040004E9 RID: 1257
		private float _lastOffShipCheckTime;

		// Token: 0x040004EA RID: 1258
		private float _breatheHoldMaxDurationFinal;

		// Token: 0x040004EB RID: 1259
		private ulong _parentShipUniqueBitwiseID;

		// Token: 0x040004ED RID: 1261
		private TeamAINavalComponent _teamAINavalComponent;

		// Token: 0x040004EE RID: 1262
		private GameEntity _steppedEntityCache;

		// Token: 0x040004EF RID: 1263
		private NavalPhysics _steppedNavalPhysicsCached;

		// Token: 0x040004F0 RID: 1264
		private PlankBridgeSteppedAgentManager _steppedPlankBridgeSteppedAgentManagerCached;

		// Token: 0x040004F2 RID: 1266
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x040004F3 RID: 1267
		private readonly NavalAgentsLogic _navalAgentsLogic;
	}
}
