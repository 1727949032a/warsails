using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Tactics
{
	// Token: 0x020000DE RID: 222
	public abstract class NavalTacticComponent : TacticComponent
	{
		// Token: 0x0600109D RID: 4253 RVA: 0x0007745C File Offset: 0x0007565C
		public NavalTacticComponent(Team team) : base(team)
		{
			this.TeamAINavalComponent = (team.TeamAI as TeamAINavalComponent);
			this._shipOrderCached = new MBReadOnlyList<Formation>();
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00077481 File Offset: 0x00075681
		public static void SetDefaultNavalBehaviorWeights(Formation f)
		{
			f.AI.SetBehaviorWeight<BehaviorNavalRemoveConnection>(1f);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00077494 File Offset: 0x00075694
		protected void NavalApproach()
		{
			int num = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count / 2;
			int num2 = num - 1;
			int count = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count;
			int count2 = this.TeamAINavalComponent.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count;
			Formation formation = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[num];
			formation.AI.ResetBehaviorWeights();
			NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation);
			formation.AI.SetBehaviorWeight<BehaviorNavalApproachInLine>(1f).SetTargetShipSideAndOrder(true, num, true);
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			for (int i = num + 1; i < this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count; i++)
			{
				Formation formation2 = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[i];
				formation2.AI.ResetBehaviorWeights();
				NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation2);
				BehaviorNavalApproachInLine behaviorNavalApproachInLine = formation2.AI.SetBehaviorWeight<BehaviorNavalApproachInLine>(1f);
				MissionShip missionShip;
				missionBehavior.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				behaviorNavalApproachInLine.SetTargetShipSideAndOrder(true, i, false);
				formation = formation2;
			}
			if (num2 >= 0 && num2 < this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count)
			{
				formation = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[num2];
				formation.AI.ResetBehaviorWeights();
				NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation);
				formation.AI.SetBehaviorWeight<BehaviorNavalApproachInLine>(1f).SetTargetShipSideAndOrder(false, num2, false);
				for (int j = num2 - 1; j >= 0; j--)
				{
					Formation formation3 = this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[j];
					formation3.AI.ResetBehaviorWeights();
					NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation3);
					BehaviorNavalApproachInLine behaviorNavalApproachInLine2 = formation3.AI.SetBehaviorWeight<BehaviorNavalApproachInLine>(1f);
					MissionShip missionShip2;
					missionBehavior.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip2);
					behaviorNavalApproachInLine2.SetTargetShipSideAndOrder(false, j, false);
					formation = formation3;
				}
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00077688 File Offset: 0x00075888
		protected void CheckAndSetHasBattleBeenJoined()
		{
			if (this.TeamAINavalComponent.TeamNavalQuerySystem.ClosestDistanceSquaredToEnemyShip <= 40000f || base.Team.QuerySystem.DeathByRangedCount > 10 || (float)base.Team.QuerySystem.DeathByRangedCount > (float)base.Team.QuerySystem.AllyUnitCount * 0.1f)
			{
				this.HasBattleBeenJoined = true;
				return;
			}
			using (List<MissionShip>.Enumerator enumerator = this.TeamAINavalComponent.TeamNavalQuerySystem.TeamShipsWithFormationsInLeftToRightOrder.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetIsConnectedToEnemy())
					{
						this.HasBattleBeenJoined = true;
						break;
					}
				}
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0007774C File Offset: 0x0007594C
		protected bool HasShipOrderChanged()
		{
			int num = 0;
			while (num < this._shipOrderCached.Count && num < this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count)
			{
				if (this._shipOrderCached[num] != this.TeamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[num])
				{
					return true;
				}
				num++;
			}
			return false;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000777AE File Offset: 0x000759AE
		protected override void ManageFormationCounts()
		{
			base.ManageFormationCounts();
			this.TeamAINavalComponent.TeamNavalQuerySystem.ForceExpireSameSideShipLists();
		}

		// Token: 0x04000963 RID: 2403
		private const float EngagementDistanceSquared = 40000f;

		// Token: 0x04000964 RID: 2404
		protected readonly TeamAINavalComponent TeamAINavalComponent;

		// Token: 0x04000965 RID: 2405
		protected bool HasBattleBeenJoined;

		// Token: 0x04000966 RID: 2406
		protected MBReadOnlyList<Formation> _shipOrderCached;
	}
}
