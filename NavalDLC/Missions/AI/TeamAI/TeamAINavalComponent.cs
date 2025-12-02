using System;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000DD RID: 221
	public class TeamAINavalComponent : TeamAIComponent
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x000771F8 File Offset: 0x000753F8
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x00077200 File Offset: 0x00075400
		public NavalQuerySystem TeamNavalQuerySystem { get; protected set; }

		// Token: 0x06001097 RID: 4247 RVA: 0x0007720C File Offset: 0x0007540C
		public TeamAINavalComponent(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.TeamNavalQuerySystem = new NavalQuerySystem(currentTeam);
			NavalOrderController navalOrderController = new NavalOrderController(this.Mission, this.Team, null);
			NavalOrderController navalOrderController2 = new NavalOrderController(this.Mission, this.Team, (this.Team.IsPlayerTeam && this.Team.IsPlayerGeneral) ? Mission.Current.MainAgent : null);
			this.Team.SetCustomOrderController(navalOrderController, navalOrderController2);
			this.Team.DisableDetachmentTicking();
			this.IsRiverBattle = (Mission.Current.Scene.GetNavmeshFaceCountBetweenTwoIds(1, 1) > 0);
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x000772B0 File Offset: 0x000754B0
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			if (formation.AI.GetBehavior<BehaviorNavalRemoveConnection>() == null)
			{
				formation.ForceCalculateCaches();
				formation.AI.AddAiBehavior(new BehaviorNavalRemoveConnection(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalEngageCorrespondingEnemy(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalDefendInLine(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalSkirmish(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalRamming(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalApproachInLine(formation));
			}
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00077338 File Offset: 0x00075538
		public override void OnDeploymentFinished()
		{
			foreach (Formation formation in this.Team.FormationsIncludingEmpty)
			{
				formation.OnDeploymentFinished();
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._spawnPathData = Mission.Current.GetInitialSpawnPathData(this.Team.Side);
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x000773B8 File Offset: 0x000755B8
		public Formation GetConnectedAllyFormation(ulong shipUniqueBitwiseID)
		{
			MissionShip connectedTeamShip = this._navalShipsLogic.GetConnectedTeamShip(this.Team.TeamSide, shipUniqueBitwiseID);
			if (connectedTeamShip == null)
			{
				return null;
			}
			return connectedTeamShip.Formation;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x000773DC File Offset: 0x000755DC
		public Formation GetNearestAllyShipFormation(Agent agent)
		{
			Vec3 origin = agent.Frame.origin;
			MissionShip nearestTeamShip = this._navalShipsLogic.GetNearestTeamShip(this.Team.TeamSide, origin, float.MaxValue, (MissionShip ship) => ship.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating && ship.FireHitPoints > 0f);
			if (nearestTeamShip == null)
			{
				return null;
			}
			return nearestTeamShip.Formation;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0007743C File Offset: 0x0007563C
		public void GetRiverApproachPosition(out Vec2 position, out Vec2 direction)
		{
			this._spawnPathData.GetSpawnPathFrameFacingTarget(0f, 1f, false, ref position, ref direction, false, 0.2f);
		}

		// Token: 0x0400095F RID: 2399
		public readonly bool IsRiverBattle;

		// Token: 0x04000960 RID: 2400
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000961 RID: 2401
		private SpawnPathData _spawnPathData;
	}
}
