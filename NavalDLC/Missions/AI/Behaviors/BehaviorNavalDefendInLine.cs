using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E2 RID: 226
	public sealed class BehaviorNavalDefendInLine : NavalBehaviorComponent
	{
		// Token: 0x060010BB RID: 4283 RVA: 0x00078EE4 File Offset: 0x000770E4
		public BehaviorNavalDefendInLine(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			this._formationShipAttachmentMachines = Extensions.ToMBList<ShipAttachmentMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>());
			Extensions.ToMBList<ShipAttachmentPointMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentPointMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentPointMachine>());
			this._navalTeamAI = (base.Formation.Team.TeamAI as TeamAINavalComponent);
			this.CalculateCurrentOrder();
			this._boardShipSubtask = new NavalBehaviorBoardShipSubtask(this._formationMainShip);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x00079020 File Offset: 0x00077220
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._leftAllyShip = null;
			this._rightAllyShip = null;
			if (this._navalLineOrder >= this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count || this._navalLineOrder < 0)
			{
				this._navalLineOrder = 0;
			}
			this.SetTargetShipSideAndOrder(this._tacticallyOnRightSide, this._navalLineOrder, this._isAnchor);
			if (this._helpedAllyShip != null)
			{
				this._helpedAllyShip = (this._tacticallyOnRightSide ? this._leftAllyShip : this._rightAllyShip);
			}
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x000790D8 File Offset: 0x000772D8
		public void SetTargetShipSideAndOrder(bool rightSide, int navalLineOrder, bool isAnchor)
		{
			if (this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count > 0)
			{
				this._isAnchor = isAnchor;
				this._tacticallyOnRightSide = rightSide;
				this._actualRightSide = rightSide;
				this._navalLineOrder = navalLineOrder;
				Formation formation = (navalLineOrder > 0) ? this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.ElementAt(this._navalLineOrder - 1) : null;
				Formation formation2 = (navalLineOrder < this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count - 1) ? this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.ElementAt(this._navalLineOrder + 1) : null;
				if (formation != null)
				{
					this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, formation.FormationIndex, out this._leftAllyShip);
				}
				if (formation2 != null)
				{
					this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, formation2.FormationIndex, out this._rightAllyShip);
				}
				if (this._tacticallyOnRightSide)
				{
					this._allyShip = this._leftAllyShip;
					return;
				}
				this._allyShip = this._rightAllyShip;
			}
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x000791F4 File Offset: 0x000773F4
		protected override void CalculateCurrentOrder()
		{
			if (this._navalShipsLogic == null || base.Formation.CachedClosestEnemyFormation == null || this._allyShip == null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			if (this._formationMainShip == null || !this._formationMainShip.SearchShipConnection(null, true, true, true, false))
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			if (this._currentState == BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded)
			{
				base.CurrentOrder = this._formationMainShip.GetMovementOrderToRallyPoint();
				this.CurrentFacingOrder = this._formationMainShip.GetFacingOrderToRallyPoint();
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x00079294 File Offset: 0x00077494
		private void CalculateAndSetShipOrders()
		{
			MatrixFrame globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 vec = globalFrame.origin.AsVec2;
			Vec2 vec2 = globalFrame.rotation.f.AsVec2.Normalized();
			MissionShip boardingTargetShip = null;
			BehaviorNavalDefendInLine.ShipDefenseState currentState = this._currentState;
			if (currentState != BehaviorNavalDefendInLine.ShipDefenseState.StandInLine)
			{
				if (currentState - BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp <= 1)
				{
					this._boardShipSubtask.CalculateShipOrders(out vec, out vec2, out boardingTargetShip);
				}
			}
			else
			{
				Vec2 vec3 = (this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition - this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition).Normalized();
				if (this._isAnchor)
				{
					bool flag = false;
					if (this._navalTeamAI.IsRiverBattle)
					{
						this._navalTeamAI.GetRiverApproachPosition(out vec, out vec2);
						MatrixFrame globalFrame2 = this._formationMainShip.GlobalFrame;
						bool flag2;
						if (globalFrame2.origin.AsVec2.DistanceSquared(vec) > 900f)
						{
							globalFrame2 = this._formationMainShip.GlobalFrame;
							flag2 = (globalFrame2.origin.AsVec2.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) - vec.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) >= 50f);
						}
						else
						{
							flag2 = false;
						}
						flag = flag2;
					}
					if (!flag)
					{
						vec2 = vec3;
						vec = globalFrame.origin.AsVec2 + vec2 * 15f;
					}
				}
				else
				{
					MatrixFrame globalFrame3 = this._allyShip.GlobalFrame;
					(globalFrame.origin - globalFrame3.origin).Normalize();
					MatrixFrame globalFrame2;
					Vec2 vec4;
					if (this._actualRightSide)
					{
						if (!this._navalTeamAI.IsRiverBattle)
						{
							vec4 = vec3.RightVec();
						}
						else
						{
							globalFrame2 = this._allyShip.GlobalFrame;
							vec4 = globalFrame2.rotation.f.AsVec2.RightVec();
						}
					}
					else if (!this._navalTeamAI.IsRiverBattle)
					{
						vec4 = vec3.LeftVec();
					}
					else
					{
						globalFrame2 = this._allyShip.GlobalFrame;
						vec4 = globalFrame2.rotation.f.AsVec2.LeftVec();
					}
					globalFrame2 = this._allyShip.GlobalFrame;
					vec = globalFrame2.origin.AsVec2 + vec3 * 10f + vec4 * 30f;
					Vec2 vec5 = vec;
					globalFrame2 = this._formationMainShip.GlobalFrame;
					float num = (vec5 - globalFrame2.origin.AsVec2).DotProduct(vec3);
					if (num < 0f)
					{
						vec += num * vec3;
					}
					vec2 = vec3;
				}
			}
			if (this._formationMainShip.IsFormationAndShipAIControlled)
			{
				this._formationMainShip.ShipOrder.SetShipMovementOrder(vec, vec2);
				this._formationMainShip.ShipOrder.SetBoardingTargetShip(boardingTargetShip);
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0007957C File Offset: 0x0007777C
		private void CheckAndSwitchState()
		{
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				switch (this._currentState)
				{
				case BehaviorNavalDefendInLine.ShipDefenseState.StandInLine:
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded;
						return;
					}
					if (this._leftAllyShip != null && this._leftAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._leftAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._rightAllyShip != null && this._rightAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._rightAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded:
					if (!this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
						return;
					}
					if (!this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					if (!this._formationMainShip.ShipOrder.IsEnemyOnShip)
					{
						this._formationMainShip.SearchShipConnection(null, true, false, true, true);
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp:
					if (this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFriend;
						return;
					}
					if (this._helpedAllyShip == null || !this._helpedAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						this._helpedAllyShip = null;
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.HelpingFriend:
					if (!this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x00079784 File Offset: 0x00077984
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x000797DF File Offset: 0x000779DF
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00079820 File Offset: 0x00077A20
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._boardShipSubtask.SetOwnerShip(this._formationMainShip);
			this._boardShipSubtask.SetTargetShipAndSide(null, this._tacticallyOnRightSide ^ this._swapSide);
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
			this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
			this._formationMainShip.ShipOrder.SetCutLoose(false);
			this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0007992C File Offset: 0x00077B2C
		private void CancelPreferredTargetShipForAttachmentMachines()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._formationShipAttachmentMachines)
			{
				shipAttachmentMachine.SetPreferredTargetShip(null);
			}
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00079980 File Offset: 0x00077B80
		public override void OnLostAIControl()
		{
			base.OnLostAIControl();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0007998E File Offset: 0x00077B8E
		public override void OnBehaviorCanceled()
		{
			base.OnBehaviorCanceled();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0007999C File Offset: 0x00077B9C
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
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			this.CheckAndSwitchState();
			this.CalculateAndSetShipOrders();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00079A40 File Offset: 0x00077C40
		protected override float GetAiWeight()
		{
			float num = 1f;
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				if (base.Formation.QuerySystem.FormationMeleeFightingPower > 0f)
				{
					float num2 = base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower / base.Formation.QuerySystem.FormationMeleeFightingPower;
					num *= ((num2 >= 1f) ? num2 : 1f);
				}
				else
				{
					num = 2f;
				}
			}
			float num3 = 1f / base.Formation.Team.QuerySystem.TotalPowerRatio;
			num *= ((num3 >= 1f) ? num3 : 1f);
			return ((this._currentState == BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded) ? 0f : 1f) * num * 2f * ((this._currentState != BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded && this._currentState != BehaviorNavalDefendInLine.ShipDefenseState.StandInLine) ? 5f : 1f);
		}

		// Token: 0x0400097C RID: 2428
		private const float DistanceToKeepWithAllyShip = 30f;

		// Token: 0x0400097D RID: 2429
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400097E RID: 2430
		private MissionShip _formationMainShip;

		// Token: 0x0400097F RID: 2431
		private MBReadOnlyList<ShipAttachmentMachine> _formationShipAttachmentMachines;

		// Token: 0x04000980 RID: 2432
		private TeamAINavalComponent _navalTeamAI;

		// Token: 0x04000981 RID: 2433
		private BehaviorNavalDefendInLine.ShipDefenseState _currentState;

		// Token: 0x04000982 RID: 2434
		private MissionShip _leftAllyShip;

		// Token: 0x04000983 RID: 2435
		private MissionShip _rightAllyShip;

		// Token: 0x04000984 RID: 2436
		private MissionShip _helpedAllyShip;

		// Token: 0x04000985 RID: 2437
		private int _navalLineOrder;

		// Token: 0x04000986 RID: 2438
		private bool _swapSide;

		// Token: 0x04000987 RID: 2439
		private bool _actualRightSide;

		// Token: 0x04000988 RID: 2440
		private MissionShip _allyShip;

		// Token: 0x04000989 RID: 2441
		private bool _tacticallyOnRightSide;

		// Token: 0x0400098A RID: 2442
		private bool _isAnchor;

		// Token: 0x0400098B RID: 2443
		private NavalBehaviorBoardShipSubtask _boardShipSubtask;

		// Token: 0x0200023A RID: 570
		private enum ShipDefenseState
		{
			// Token: 0x04000F47 RID: 3911
			StandInLine,
			// Token: 0x04000F48 RID: 3912
			BeingBoarded,
			// Token: 0x04000F49 RID: 3913
			GoingToHelp,
			// Token: 0x04000F4A RID: 3914
			HelpingFriend,
			// Token: 0x04000F4B RID: 3915
			HelpingFinishedStuckBoarded
		}
	}
}
