using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E5 RID: 229
	public sealed class BehaviorNavalRemoveConnection : NavalBehaviorComponent
	{
		// Token: 0x060010E3 RID: 4323 RVA: 0x0007B004 File Offset: 0x00079204
		public BehaviorNavalRemoveConnection(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			this.CalculateCurrentOrder();
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0007B066 File Offset: 0x00079266
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0007B099 File Offset: 0x00079299
		protected override void CalculateCurrentOrder()
		{
			base.CurrentOrder = ((this._formationMainShip != null) ? NavalOrderController.GetNavalDefensiveMovementOrder(this._formationMainShip) : MovementOrder.MovementOrderStop);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0007B0BB File Offset: 0x000792BB
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0007B0F0 File Offset: 0x000792F0
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0007B128 File Offset: 0x00079328
		protected override void OnBehaviorActivatedAux()
		{
			this._readyToSeparate = false;
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			if (this._formationMainShip != null)
			{
				this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
				this._formationMainShip.ShipOrder.SetCutLoose(false);
				this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
				this._formationMainShip.ShipOrder.SetShipStopOrder();
			}
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0007B210 File Offset: 0x00079410
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			if (!this._readyToSeparate && this._formationMainShip != null)
			{
				int num = 0;
				using (List<IFormationUnit>.Enumerator enumerator = base.Formation.UnitsWithoutLooseDetachedOnes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Agent agent;
						if ((agent = (enumerator.Current as Agent)) != null)
						{
							int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
							if (currentNavigationFaceId >= 0 && !this._formationMainShip.IsAgentOnShipNavmesh(currentNavigationFaceId))
							{
								num++;
							}
						}
					}
				}
				if ((float)num <= (float)base.Formation.CountOfUnitsWithoutLooseDetachedOnes * 0.2f)
				{
					this._readyToSeparate = true;
				}
			}
			if (this._readyToSeparate)
			{
				this._formationMainShip.ShipOrder.SetCutLoose(true);
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0007B2E8 File Offset: 0x000794E8
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			if (!this._formationMainShip.GetIsConnected() || this._formationMainShip.SearchShipConnection(null, true, true, true, true))
			{
				return 0f;
			}
			return 50f;
		}

		// Token: 0x0400099F RID: 2463
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040009A0 RID: 2464
		private MissionShip _formationMainShip;

		// Token: 0x040009A1 RID: 2465
		private bool _readyToSeparate;
	}
}
