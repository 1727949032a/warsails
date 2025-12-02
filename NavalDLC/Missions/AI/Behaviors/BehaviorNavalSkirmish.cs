using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E6 RID: 230
	public sealed class BehaviorNavalSkirmish : NavalBehaviorComponent
	{
		// Token: 0x060010EB RID: 4331 RVA: 0x0007B360 File Offset: 0x00079560
		public BehaviorNavalSkirmish(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0007B3C0 File Offset: 0x000795C0
		private void CalculateAndSetShipOrders()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._formationMainShip.IsFormationAndShipAIControlled)
			{
				MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip;
				this._formationMainShip.ShipOrder.SetShipSkirmishOrder(missionShip);
			}
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0007B438 File Offset: 0x00079638
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0007B46C File Offset: 0x0007966C
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0007B4C0 File Offset: 0x000796C0
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0007B4FC File Offset: 0x000796FC
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
			this._formationMainShip.ShipOrder.SetCutLoose(false);
			this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0007B5D0 File Offset: 0x000797D0
		public override void TickOccasionally()
		{
			if (this._navalShipsLogic == null)
			{
				this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				if (this._navalShipsLogic == null)
				{
					return;
				}
			}
			this.CalculateAndSetShipOrders();
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0007B5FC File Offset: 0x000797FC
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			float num = 0f;
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				if (base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower > 0f)
				{
					num = base.Formation.QuerySystem.FormationMeleeFightingPower / base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower;
				}
				else
				{
					num = 20f;
				}
			}
			return ((this._formationMainShip == null || this._formationMainShip.GetIsConnected()) ? 0f : 1.5f) * MathF.Clamp(num, 0f, 5f) * base.Formation.QuerySystem.RangedUnitRatio;
		}

		// Token: 0x040009A2 RID: 2466
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040009A3 RID: 2467
		private MissionShip _formationMainShip;
	}
}
