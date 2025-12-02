using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Deployment;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006A RID: 106
	public class Quest5NavalMissionDeploymentPlanningLogic : NavalMissionDeploymentPlanningLogic
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x0002511B File Offset: 0x0002331B
		public Quest5NavalMissionDeploymentPlanningLogic(Mission mission) : base(mission)
		{
			this._mission = mission;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00025138 File Offset: 0x00023338
		public override void Initialize()
		{
			this._teamDeploymentPlans.Clear();
			foreach (Team team in this._mission.Teams)
			{
				DefaultDeploymentPlan item = DefaultDeploymentPlan.CreateInitialPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, DefaultDeploymentPlan>(team, item));
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000251B4 File Offset: 0x000233B4
		public override void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan();
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000251C2 File Offset: 0x000233C2
		public override bool SupportsReinforcements()
		{
			return false;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000251C5 File Offset: 0x000233C5
		public override bool SupportsNavmesh()
		{
			return false;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000251C8 File Offset: 0x000233C8
		public override bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return false;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000251CB File Offset: 0x000233CB
		public override bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000251E4 File Offset: 0x000233E4
		public new void ClearAddedShips(Team team)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000251E8 File Offset: 0x000233E8
		public override void ClearAll()
		{
			foreach (ValueTuple<Team, DefaultDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				valueTuple.Item2.ClearPlan();
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00025240 File Offset: 0x00023440
		public new void AddShip(Team team, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00025242 File Offset: 0x00023442
		public new bool RemoveShip(Team team, FormationClass formationIndex)
		{
			return true;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00025245 File Offset: 0x00023445
		public override void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00025247 File Offset: 0x00023447
		public override bool RemakeDeploymentPlan(Team team)
		{
			return true;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0002524A File Offset: 0x0002344A
		public override bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			return true;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0002524D File Offset: 0x0002344D
		public override Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			return position;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00025255 File Offset: 0x00023455
		public override void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position)
		{
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00025257 File Offset: 0x00023457
		public override bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			intersection = WorldPosition.Invalid;
			return true;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00025266 File Offset: 0x00023466
		public override float GetSpawnPathOffset(Team team)
		{
			return 1f;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0002526D File Offset: 0x0002346D
		public override MatrixFrame GetZoomFocusFrame(Team team)
		{
			return MatrixFrame.Identity;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00025274 File Offset: 0x00023474
		public override float GetZoomOffset(Team team, float fovAngle)
		{
			return 1f;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0002527B File Offset: 0x0002347B
		public override IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			if (!isReinforcement)
			{
				return this.GetTeamPlan(team).GetFormationPlan(fClass);
			}
			Debug.FailedAssert("Reinforcement plans are not supported by naval deployment plans", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\Quest5NavalMissionDeploymentPlanningLogic.cs", "GetFormationPlan", 149);
			return null;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000252A8 File Offset: 0x000234A8
		public override bool IsPlanMade(Team team)
		{
			return this.GetTeamPlan(team) != null;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000252B4 File Offset: 0x000234B4
		public override bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			isFirstPlan = false;
			if (this.GetTeamPlan(team) != null)
			{
				isFirstPlan = true;
				return true;
			}
			return false;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000252C8 File Offset: 0x000234C8
		public override bool HasDeploymentBoundaries(Team team)
		{
			return false;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000252CB File Offset: 0x000234CB
		public override MatrixFrame GetDeploymentFrame(Team team)
		{
			return MatrixFrame.Identity;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x000252D2 File Offset: 0x000234D2
		public new float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan(team).TargetOffset;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000252E0 File Offset: 0x000234E0
		public override MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			return null;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000252E3 File Offset: 0x000234E3
		public override bool GetMeanBoundaryPosition(Team team, out Vec2 meanPosition, int boundaryIndex = 0)
		{
			meanPosition = Vec2.Invalid;
			return true;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000252F4 File Offset: 0x000234F4
		private DefaultDeploymentPlan GetTeamPlan(Team team)
		{
			DefaultDeploymentPlan defaultDeploymentPlan = this._teamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"plan"
			})] ValueTuple<Team, DefaultDeploymentPlan> t) => t.Item1 == team).Item2;
			if (defaultDeploymentPlan == null)
			{
				defaultDeploymentPlan = DefaultDeploymentPlan.CreateInitialPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, DefaultDeploymentPlan>(team, defaultDeploymentPlan));
			}
			return defaultDeploymentPlan;
		}

		// Token: 0x0400032B RID: 811
		private Mission _mission;

		// Token: 0x0400032C RID: 812
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private List<ValueTuple<Team, DefaultDeploymentPlan>> _teamDeploymentPlans = new List<ValueTuple<Team, DefaultDeploymentPlan>>();
	}
}
