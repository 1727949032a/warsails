using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000D3 RID: 211
	public class NavalMissionDeploymentPlanningLogic : MissionDeploymentPlanningLogic
	{
		// Token: 0x0600101D RID: 4125 RVA: 0x00075469 File Offset: 0x00073669
		public NavalMissionDeploymentPlanningLogic(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00075484 File Offset: 0x00073684
		public override void Initialize()
		{
			this._teamDeploymentPlans.Clear();
			foreach (Team team in this._mission.Teams)
			{
				NavalTeamDeploymentPlan item = new NavalTeamDeploymentPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, NavalTeamDeploymentPlan>(team, item));
			}
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00075500 File Offset: 0x00073700
		public override void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan();
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0007550E File Offset: 0x0007370E
		public override bool SupportsReinforcements()
		{
			return false;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00075511 File Offset: 0x00073711
		public override bool SupportsNavmesh()
		{
			return false;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00075514 File Offset: 0x00073714
		public override bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return false;
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00075517 File Offset: 0x00073717
		public override bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00075530 File Offset: 0x00073730
		public void ClearAddedShips(Team team)
		{
			this.GetTeamPlan(team).ClearAddedShips();
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00075540 File Offset: 0x00073740
		public override void ClearAll()
		{
			foreach (ValueTuple<Team, NavalTeamDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				valueTuple.Item2.ClearAddedShips();
				valueTuple.Item2.ClearPlan();
			}
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000755A0 File Offset: 0x000737A0
		public void AddShip(Team team, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
			this.GetTeamPlan(team).AddShip(formationIndex, shipOrigin);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x000755B0 File Offset: 0x000737B0
		public bool RemoveShip(Team team, FormationClass formationIndex)
		{
			return this.GetTeamPlan(team).RemoveShip(formationIndex);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x000755C0 File Offset: 0x000737C0
		public override void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (!this.IsPlanMade(team))
			{
				teamPlan.MakeDeploymentPlan(spawnPathOffset, targetOffset);
				bool flag;
				if (this.IsPlanMade(team, ref flag))
				{
					this._mission.OnDeploymentPlanMade(team, flag);
				}
			}
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00075600 File Offset: 0x00073800
		public override bool RemakeDeploymentPlan(Team team)
		{
			if (this.IsPlanMade(team))
			{
				float spawnPathOffset = this.GetSpawnPathOffset(team);
				float targetOffset = this.GetTargetOffset(team);
				this.ClearAddedShips(team);
				this.ClearDeploymentPlan(team);
				NavalShipsLogic missionBehavior = this._mission.GetMissionBehavior<NavalShipsLogic>();
				for (int i = 0; i < 11; i++)
				{
					FormationClass formationIndex = i;
					ShipAssignment shipAssignment = missionBehavior.GetShipAssignment(team.TeamSide, formationIndex);
					if (shipAssignment.IsSet)
					{
						this.AddShip(team, formationIndex, shipAssignment.ShipOrigin);
					}
				}
				this.MakeDeploymentPlan(team, spawnPathOffset, targetOffset);
				return this.IsPlanMade(team);
			}
			return false;
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0007568C File Offset: 0x0007388C
		public override bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan.HasDeploymentBoundaries())
			{
				return teamPlan.IsPositionInsideDeploymentBoundaries(position);
			}
			Debug.FailedAssert("Cannot check if position is within deployment boundaries as requested team (index: " + team.TeamIndex + ") does not have deployment boundaries.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "IsPositionInsideDeploymentBoundaries", 157);
			return false;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x000756E0 File Offset: 0x000738E0
		public override Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan.HasDeploymentBoundaries())
			{
				return teamPlan.GetClosestDeploymentBoundaryPosition(position);
			}
			Debug.FailedAssert("Cannot retrieve closest deployment boundary position as requested team (index: " + team.TeamIndex + ") does not have deployment boundaries.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetClosestDeploymentBoundaryPosition", 170);
			return position;
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x00075739 File Offset: 0x00073939
		public override void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position)
		{
			Debug.FailedAssert("Naval deployment plan does not support projection of position to deployment boundaries as it does not support a navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "ProjectPositionToDeploymentBoundaries", 177);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x00075754 File Offset: 0x00073954
		public override bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			Debug.FailedAssert("Naval deployment plan does not support finding boundary intersection between positions as it does not support a navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetPathDeploymentBoundaryIntersection", 183);
			intersection = WorldPosition.Invalid;
			return false;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0007577C File Offset: 0x0007397C
		public override float GetSpawnPathOffset(Team team)
		{
			return this.GetTeamPlan(team).GetSpawnPathOffset();
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0007578C File Offset: 0x0007398C
		public override MatrixFrame GetZoomFocusFrame(Team team)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			MatrixFrame deploymentFrame = teamPlan.GetDeploymentFrame();
			Vec3 vec = Vec3.Zero;
			int num = 0;
			for (int i = 0; i < 11; i++)
			{
				IFormationDeploymentPlan formationPlan = teamPlan.GetFormationPlan(i);
				if (formationPlan.HasFrame())
				{
					MatrixFrame frame = formationPlan.GetFrame();
					vec += frame.origin;
					num++;
				}
			}
			vec /= (float)num;
			deploymentFrame.origin = vec;
			return deploymentFrame;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00075804 File Offset: 0x00073A04
		public override float GetZoomOffset(Team team, float fovAngle)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			MatrixFrame deploymentFrame = teamPlan.GetDeploymentFrame();
			float num = float.MinValue;
			for (int i = 0; i < 11; i++)
			{
				IFormationDeploymentPlan formationPlan = teamPlan.GetFormationPlan(i);
				if (formationPlan.HasFrame())
				{
					float num2 = formationPlan.GetFrame().origin.AsVec2.DistanceSquared(deploymentFrame.origin.AsVec2);
					num = MathF.Max(num, num2);
				}
			}
			return (MathF.Sqrt(num) + 20f) / MathF.Max(MathF.Tan(fovAngle / 2f), 0.01f);
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0007589D File Offset: 0x00073A9D
		public override IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			if (!isReinforcement)
			{
				return this.GetTeamPlan(team).GetFormationPlan(fClass);
			}
			Debug.FailedAssert("Reinforcement plans are not supported by naval deployment plans", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetFormationPlan", 265);
			return null;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x000758CC File Offset: 0x00073ACC
		public override bool IsPlanMade(Team team)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			return teamPlan != null && teamPlan.IsPlanMade();
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x000758EC File Offset: 0x00073AEC
		public override bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			isFirstPlan = false;
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan != null && teamPlan.IsPlanMade())
			{
				isFirstPlan = teamPlan.IsFirstPlan();
				return true;
			}
			return false;
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0007591C File Offset: 0x00073B1C
		public override bool HasDeploymentBoundaries(Team team)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			return teamPlan != null && teamPlan.HasDeploymentBoundaries();
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0007593C File Offset: 0x00073B3C
		public override MatrixFrame GetDeploymentFrame(Team team)
		{
			if (this.IsPlanMade(team))
			{
				return this.GetTeamPlan(team).GetDeploymentFrame();
			}
			Debug.FailedAssert("Cannot retrieve formation deployment frame as deployment plan is not made for team " + team.TeamIndex, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetDeploymentFrame", 313);
			return MatrixFrame.Identity;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0007598D File Offset: 0x00073B8D
		public float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan(team).TargetOffset;
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0007599C File Offset: 0x00073B9C
		public override MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			if (this.HasDeploymentBoundaries(team))
			{
				return this.GetTeamPlan(team).GetDeploymentBoundaries();
			}
			Debug.FailedAssert("Cannot retrieve deployment boundaries as they are not available for team " + team.TeamIndex, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetDeploymentBoundaries", 333);
			return null;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x000759EC File Offset: 0x00073BEC
		public virtual bool GetMeanBoundaryPosition(Team team, out Vec2 meanPosition, int boundaryIndex = 0)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan != null && teamPlan.HasDeploymentBoundaries())
			{
				meanPosition = teamPlan.GetMeanBoundaryPosition(boundaryIndex);
				return true;
			}
			meanPosition = Vec2.Invalid;
			return false;
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00075A28 File Offset: 0x00073C28
		private NavalTeamDeploymentPlan GetTeamPlan(Team team)
		{
			return this._teamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"plan"
			})] ValueTuple<Team, NavalTeamDeploymentPlan> t) => t.Item1 == team).Item2;
		}

		// Token: 0x04000948 RID: 2376
		private Mission _mission;

		// Token: 0x04000949 RID: 2377
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private MBList<ValueTuple<Team, NavalTeamDeploymentPlan>> _teamDeploymentPlans = new MBList<ValueTuple<Team, NavalTeamDeploymentPlan>>();
	}
}
