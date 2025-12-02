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
	// Token: 0x020000E1 RID: 225
	public sealed class BehaviorNavalApproachInLine : NavalBehaviorComponent
	{
		// Token: 0x060010AE RID: 4270 RVA: 0x000781F4 File Offset: 0x000763F4
		public BehaviorNavalApproachInLine(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			this._formationShipAttachmentMachines = Extensions.ToMBList<ShipAttachmentMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>());
			this._formationShipAttachmentPointMachines = Extensions.ToMBList<ShipAttachmentPointMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentPointMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentPointMachine>());
			this._navalTeamAI = (base.Formation.Team.TeamAI as TeamAINavalComponent);
			this.CalculateCurrentOrder();
			this._boardShipSubtask = new NavalBehaviorBoardShipSubtask(this._formationMainShip);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00078334 File Offset: 0x00076534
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

		// Token: 0x060010B0 RID: 4272 RVA: 0x000783EC File Offset: 0x000765EC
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

		// Token: 0x060010B1 RID: 4273 RVA: 0x00078508 File Offset: 0x00076708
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
			if (this._currentState == BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded)
			{
				base.CurrentOrder = this._formationMainShip.GetMovementOrderToRallyPoint();
				this.CurrentFacingOrder = this._formationMainShip.GetFacingOrderToRallyPoint();
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000785A8 File Offset: 0x000767A8
		private void CalculateAndSetShipOrders()
		{
			MatrixFrame globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 vec = globalFrame.origin.AsVec2;
			globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 vec2 = globalFrame.rotation.f.AsVec2;
			MissionShip boardingTargetShip = null;
			BehaviorNavalApproachInLine.ShipDefenseState currentState = this._currentState;
			if (currentState != BehaviorNavalApproachInLine.ShipDefenseState.StandInLine)
			{
				if (currentState - BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp <= 1)
				{
					this._boardShipSubtask.CalculateShipOrders(out vec, out vec2, out boardingTargetShip);
				}
			}
			else
			{
				Vec2 vec3 = (this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition - this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition).Normalized();
				if (this._isAnchor)
				{
					Vec2 vec4 = this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition * (float)this._navalTeamAI.TeamNavalQuerySystem.TeamShipsWithFormationsInLeftToRightOrder.Count;
					vec4 -= this._formationMainShip.GameEntity.GlobalPosition.AsVec2;
					vec4 /= (float)(this._navalTeamAI.TeamNavalQuerySystem.TeamShipsWithFormationsInLeftToRightOrder.Count - 1);
					Vec2 vec5 = this._formationMainShip.GameEntity.GlobalPosition.AsVec2 - vec4;
					float num = vec3.DotProduct(vec5);
					bool flag = false;
					if (this._navalTeamAI.IsRiverBattle)
					{
						this._navalTeamAI.GetRiverApproachPosition(out vec, out vec2);
						globalFrame = this._formationMainShip.GlobalFrame;
						bool flag2;
						if (globalFrame.origin.AsVec2.DistanceSquared(vec) > 900f)
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							flag2 = (globalFrame.origin.AsVec2.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) - vec.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) >= 50f);
						}
						else
						{
							flag2 = false;
						}
						flag = flag2;
					}
					if (!flag)
					{
						if (this._hasPulledAhead)
						{
							if (num <= 10f)
							{
								this._hasPulledAhead = false;
							}
						}
						else if (num >= 20f)
						{
							this._hasPulledAhead = true;
						}
						vec2 = vec3.Normalized();
						if (this._hasPulledAhead)
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							vec = globalFrame.origin.AsVec2 + vec2 * 15f;
						}
						else
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							vec = globalFrame.origin.AsVec2 + vec2 * 450f;
						}
					}
				}
				else
				{
					(this._formationMainShip.GlobalFrame.origin - this._allyShip.GlobalFrame.origin).Normalize();
					Vec2 vec6;
					if (this._actualRightSide)
					{
						if (!this._navalTeamAI.IsRiverBattle)
						{
							vec6 = vec3.RightVec();
						}
						else
						{
							globalFrame = this._allyShip.GlobalFrame;
							vec6 = globalFrame.rotation.f.AsVec2.RightVec();
						}
					}
					else if (!this._navalTeamAI.IsRiverBattle)
					{
						vec6 = vec3.LeftVec();
					}
					else
					{
						globalFrame = this._allyShip.GlobalFrame;
						vec6 = globalFrame.rotation.f.AsVec2.LeftVec();
					}
					globalFrame = this._allyShip.GlobalFrame;
					vec = globalFrame.origin.AsVec2 + vec3 * 30f + vec6 * 30f;
					Vec2 vec7 = vec;
					globalFrame = this._formationMainShip.GlobalFrame;
					float num2 = (vec7 - globalFrame.origin.AsVec2).DotProduct(vec3);
					if (num2 < 0f)
					{
						vec += num2 * vec3;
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

		// Token: 0x060010B3 RID: 4275 RVA: 0x000789A8 File Offset: 0x00076BA8
		private void CheckAndSwitchState()
		{
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				switch (this._currentState)
				{
				case BehaviorNavalApproachInLine.ShipDefenseState.StandInLine:
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded;
						return;
					}
					if (this._leftAllyShip != null && this._leftAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._leftAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._rightAllyShip != null && this._rightAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._rightAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded:
					if (!this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
						return;
					}
					if (!this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp:
					if (this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFriend;
						return;
					}
					if (this._helpedAllyShip == null || !this._helpedAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						this._helpedAllyShip = null;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.HelpingFriend:
					if (!this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x00078B8C File Offset: 0x00076D8C
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00078BE8 File Offset: 0x00076DE8
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._boardShipSubtask.SetOwnerShip(this._formationMainShip);
			this._boardShipSubtask.SetTargetShipAndSide(null, this._tacticallyOnRightSide);
			this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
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

		// Token: 0x060010B6 RID: 4278 RVA: 0x00078CEC File Offset: 0x00076EEC
		private void CancelPreferredTargetShipForAttachmentMachines()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._formationShipAttachmentMachines)
			{
				shipAttachmentMachine.SetPreferredTargetShip(null);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00078D40 File Offset: 0x00076F40
		public override void OnLostAIControl()
		{
			base.OnLostAIControl();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00078D4E File Offset: 0x00076F4E
		public override void OnBehaviorCanceled()
		{
			base.OnBehaviorCanceled();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00078D5C File Offset: 0x00076F5C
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
			MissionShip formationMainShip;
			if (this._formationMainShip.Formation != base.Formation && this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out formationMainShip))
			{
				this._formationMainShip = formationMainShip;
			}
			this.CheckAndSwitchState();
			this.CalculateAndSetShipOrders();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x00078E04 File Offset: 0x00077004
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
			return ((this._currentState == BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded) ? 0f : 1f) * num * 2f * ((this._currentState != BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded && this._currentState != BehaviorNavalApproachInLine.ShipDefenseState.StandInLine) ? 5f : 1f);
		}

		// Token: 0x0400096B RID: 2411
		private const float DistanceToKeepWithAllyShip = 30f;

		// Token: 0x0400096C RID: 2412
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400096D RID: 2413
		private MissionShip _formationMainShip;

		// Token: 0x0400096E RID: 2414
		private MBReadOnlyList<ShipAttachmentMachine> _formationShipAttachmentMachines;

		// Token: 0x0400096F RID: 2415
		private MBReadOnlyList<ShipAttachmentPointMachine> _formationShipAttachmentPointMachines;

		// Token: 0x04000970 RID: 2416
		private TeamAINavalComponent _navalTeamAI;

		// Token: 0x04000971 RID: 2417
		private BehaviorNavalApproachInLine.ShipDefenseState _currentState;

		// Token: 0x04000972 RID: 2418
		private MissionShip _leftAllyShip;

		// Token: 0x04000973 RID: 2419
		private MissionShip _rightAllyShip;

		// Token: 0x04000974 RID: 2420
		private MissionShip _helpedAllyShip;

		// Token: 0x04000975 RID: 2421
		private int _navalLineOrder;

		// Token: 0x04000976 RID: 2422
		private bool _actualRightSide;

		// Token: 0x04000977 RID: 2423
		private MissionShip _allyShip;

		// Token: 0x04000978 RID: 2424
		private bool _tacticallyOnRightSide;

		// Token: 0x04000979 RID: 2425
		private bool _isAnchor;

		// Token: 0x0400097A RID: 2426
		private bool _hasPulledAhead;

		// Token: 0x0400097B RID: 2427
		private NavalBehaviorBoardShipSubtask _boardShipSubtask;

		// Token: 0x02000238 RID: 568
		private enum ShipDefenseState
		{
			// Token: 0x04000F3C RID: 3900
			StandInLine,
			// Token: 0x04000F3D RID: 3901
			BeingBoarded,
			// Token: 0x04000F3E RID: 3902
			GoingToHelp,
			// Token: 0x04000F3F RID: 3903
			HelpingFriend,
			// Token: 0x04000F40 RID: 3904
			HelpingFinishedStuckBoarded
		}
	}
}
