using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000D4 RID: 212
	public class NavalTeamDeploymentPlan
	{
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00075A5E File Offset: 0x00073C5E
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00075A66 File Offset: 0x00073C66
		public float SpawnPathOffset { get; private set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00075A6F File Offset: 0x00073C6F
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00075A77 File Offset: 0x00073C77
		public float TargetOffset { get; private set; }

		// Token: 0x0600103E RID: 4158 RVA: 0x00075A80 File Offset: 0x00073C80
		internal NavalTeamDeploymentPlan(Mission mission, Team team)
		{
			this._mission = mission;
			this.Team = team;
			this._plan = NavalDeploymentPlan.CreatePlan(this._mission, team);
			this.SpawnPathOffset = 0f;
			this.TargetOffset = 0f;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00075ABE File Offset: 0x00073CBE
		public void MakeDeploymentPlan(float spawnPathOffset, float targetOffset = 0f)
		{
			this.SpawnPathOffset = spawnPathOffset;
			this.TargetOffset = targetOffset;
			if (!this._plan.IsPlanMade)
			{
				this._plan.MakeDeploymentPlan(spawnPathOffset, targetOffset);
			}
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00075AE8 File Offset: 0x00073CE8
		public void ClearPlan()
		{
			this._plan.ClearPlan();
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00075AF5 File Offset: 0x00073CF5
		public void ClearAddedShips()
		{
			this._plan.ClearAddedShips();
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00075B02 File Offset: 0x00073D02
		internal void AddShip(FormationClass formationClass, IShipOrigin shipOrigin)
		{
			this._plan.AddShip(formationClass, shipOrigin);
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00075B11 File Offset: 0x00073D11
		internal bool RemoveShip(FormationClass formationIndex)
		{
			return this._plan.RemoveShip(formationIndex);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x00075B1F File Offset: 0x00073D1F
		public bool IsFirstPlan()
		{
			return this._plan.PlanCount == 1;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00075B2F File Offset: 0x00073D2F
		public bool IsPlanMade()
		{
			return this._plan.IsPlanMade;
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00075B3C File Offset: 0x00073D3C
		public float GetSpawnPathOffset()
		{
			return this._plan.SpawnPathOffset;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00075B49 File Offset: 0x00073D49
		public MatrixFrame GetDeploymentFrame()
		{
			return this._plan.DeploymentFrame;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00075B56 File Offset: 0x00073D56
		public MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries()
		{
			return this._plan.DeploymentBoundaries;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00075B63 File Offset: 0x00073D63
		public bool HasDeploymentBoundaries()
		{
			return this._plan.HasDeploymentBoundaries;
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00075B70 File Offset: 0x00073D70
		public IFormationDeploymentPlan GetFormationPlan(FormationClass fClass)
		{
			return this._plan.GetFormationPlan(fClass);
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x00075B7E File Offset: 0x00073D7E
		public bool IsPositionInsideDeploymentBoundaries(in Vec2 position)
		{
			return this._plan.IsPositionInsideDeploymentBoundaries(position);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00075B8C File Offset: 0x00073D8C
		public Vec2 GetClosestDeploymentBoundaryPosition(in Vec2 position)
		{
			return this._plan.GetClosestBoundaryPosition(position);
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00075B9A File Offset: 0x00073D9A
		public Vec2 GetMeanBoundaryPosition(int boundaryIndex = 0)
		{
			return this._plan.GetMeanBoundaryPosition(boundaryIndex);
		}

		// Token: 0x0400094A RID: 2378
		public readonly Team Team;

		// Token: 0x0400094D RID: 2381
		private readonly Mission _mission;

		// Token: 0x0400094E RID: 2382
		private readonly NavalDeploymentPlan _plan;
	}
}
