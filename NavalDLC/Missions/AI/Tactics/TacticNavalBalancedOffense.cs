using System;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Tactics
{
	// Token: 0x020000DF RID: 223
	public class TacticNavalBalancedOffense : NavalTacticComponent
	{
		// Token: 0x060010A3 RID: 4259 RVA: 0x000777C6 File Offset: 0x000759C6
		public TacticNavalBalancedOffense(Team team) : base(team)
		{
			this._teamAINavalComponent = (team.TeamAI as TeamAINavalComponent);
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x000777F0 File Offset: 0x000759F0
		protected override bool CheckAndSetAvailableFormationsChanged()
		{
			int aicontrolledFormationCount = base.Team.GetAIControlledFormationCount();
			bool flag = aicontrolledFormationCount != this._AIControlledFormationCount;
			if (flag)
			{
				this._AIControlledFormationCount = aicontrolledFormationCount;
				this.IsTacticReapplyNeeded = true;
			}
			return flag;
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00077828 File Offset: 0x00075A28
		private void NavalEngage()
		{
			int num = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count / 2;
			int num2 = num - 1;
			bool flag = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count > this._teamAINavalComponent.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count;
			Formation formation = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[num];
			formation.AI.ResetBehaviorWeights();
			NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation);
			formation.AI.SetBehaviorWeight<BehaviorNavalEngageCorrespondingEnemy>(1f).SetTargetShipSideAndOrder(!flag, num);
			formation.AI.SetBehaviorWeight<BehaviorNavalSkirmish>(1f);
			formation.AI.SetBehaviorWeight<BehaviorNavalRamming>(1f);
			for (int i = num + 1; i < this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count; i++)
			{
				Formation formation2 = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[i];
				formation2.AI.ResetBehaviorWeights();
				NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation2);
				formation2.AI.SetBehaviorWeight<BehaviorNavalEngageCorrespondingEnemy>(1f).SetTargetShipSideAndOrder(!flag, i);
				formation2.AI.SetBehaviorWeight<BehaviorNavalSkirmish>(1f);
				formation2.AI.SetBehaviorWeight<BehaviorNavalRamming>(1f);
			}
			if (num2 >= 0 && num2 < this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count)
			{
				Formation formation3 = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[num2];
				formation3.AI.ResetBehaviorWeights();
				NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation3);
				formation3.AI.SetBehaviorWeight<BehaviorNavalEngageCorrespondingEnemy>(1f).SetTargetShipSideAndOrder(flag, num2);
				formation3.AI.SetBehaviorWeight<BehaviorNavalSkirmish>(1f);
				formation3.AI.SetBehaviorWeight<BehaviorNavalRamming>(1f);
				for (int j = num2 - 1; j >= 0; j--)
				{
					Formation formation4 = this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder[j];
					formation4.AI.ResetBehaviorWeights();
					NavalTacticComponent.SetDefaultNavalBehaviorWeights(formation4);
					formation4.AI.SetBehaviorWeight<BehaviorNavalEngageCorrespondingEnemy>(1f).SetTargetShipSideAndOrder(flag, j);
					formation4.AI.SetBehaviorWeight<BehaviorNavalSkirmish>(1f);
					formation4.AI.SetBehaviorWeight<BehaviorNavalRamming>(1f);
				}
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00077A5C File Offset: 0x00075C5C
		public override void TickOccasionally()
		{
			if (base.AreFormationsCreated && this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count > 0 && this._teamAINavalComponent.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count > 0)
			{
				bool flag = this.CheckAndSetAvailableFormationsChanged();
				bool flag2 = flag || base.HasShipOrderChanged();
				if (!this.HasBattleBeenJoined)
				{
					base.CheckAndSetHasBattleBeenJoined();
					this.IsTacticReapplyNeeded |= this.HasBattleBeenJoined;
				}
				if (flag || flag2 || this.IsTacticReapplyNeeded)
				{
					if (flag)
					{
						this.ManageFormationCounts();
					}
					if (flag2)
					{
						this._shipOrderCached = Extensions.ToMBList<Formation>(this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder);
					}
					if (this._teamAINavalComponent.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count > 0)
					{
						if (this.HasBattleBeenJoined)
						{
							this.NavalEngage();
						}
						else if (!this._teamAINavalComponent.IsRiverBattle || flag || this.IsTacticReapplyNeeded)
						{
							base.NavalApproach();
						}
					}
					this.IsTacticReapplyNeeded = false;
				}
			}
			base.TickOccasionally();
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00077B68 File Offset: 0x00075D68
		protected override float GetTacticWeight()
		{
			return MathF.Max(base.Team.QuerySystem.TotalPowerRatio, 0.1f);
		}

		// Token: 0x04000967 RID: 2407
		private readonly TeamAINavalComponent _teamAINavalComponent;

		// Token: 0x04000968 RID: 2408
		private readonly NavalShipsLogic _navalShipsLogic;
	}
}
