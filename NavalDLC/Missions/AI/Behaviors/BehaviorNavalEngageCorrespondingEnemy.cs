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
	// Token: 0x020000E3 RID: 227
	public sealed class BehaviorNavalEngageCorrespondingEnemy : NavalBehaviorComponent
	{
		// Token: 0x060010C9 RID: 4297 RVA: 0x00079B20 File Offset: 0x00077D20
		public BehaviorNavalEngageCorrespondingEnemy(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			this._formationMainShip.GameEntity.GetChildrenRecursive(ref source);
			this._formationShipAttachmentMachines = Extensions.ToMBList<ShipAttachmentMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>());
			this._formationShipAttachmentPointMachines = Extensions.ToMBList<ShipAttachmentPointMachine>(from ce in source
			where ce.HasScriptOfType<ShipAttachmentPointMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentPointMachine>());
			this._navalTeamAI = (base.Formation.Team.TeamAI as TeamAINavalComponent);
			this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.ApproachFromFarAway;
			this.CalculateCurrentOrder();
			this._boardShipSubtask = new NavalBehaviorBoardShipSubtask(this._formationMainShip);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00079C80 File Offset: 0x00077E80
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this.SetTargetShipSideAndOrder(this._tacticallyOnRightSide, this._navalLineOrder);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x00079CD0 File Offset: 0x00077ED0
		public void SetTargetShipSideAndOrder(bool rightSide, int navalLineOrder)
		{
			this._tacticallyOnRightSide = rightSide;
			this._actualRightSide = rightSide;
			this._navalLineOrder = navalLineOrder;
			this._targetShip = this.FindCorrespondingEnemyShip();
			this._boardShipSubtask.SetTargetShipAndSide(this._targetShip, this._tacticallyOnRightSide);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00079D0C File Offset: 0x00077F0C
		private MissionShip FindCorrespondingEnemyShip()
		{
			if (this._formationMainShip == null || this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count <= 0)
			{
				return null;
			}
			MissionShip result;
			if (this._formationMainShip.GetIsConnectedToEnemy(out result))
			{
				return result;
			}
			float num = ((float)this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count - 1f) * 0.5f;
			float num2 = ((float)this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count - 1f) * 0.5f;
			bool flag = num > num2;
			if ((int)num == this._navalLineOrder && (float)((int)num) + 0.1f > num)
			{
				if (num2 >= (float)((int)num2) + 0.1f)
				{
					this._actualRightSide = flag;
					num2 += (this._actualRightSide ? 0.5f : -0.5f);
				}
				if (num2 < 0f)
				{
					num2 = 0f;
					this._actualRightSide = true;
				}
				else if (num2 >= (float)this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count)
				{
					num2 = (float)(this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count - 1);
					this._actualRightSide = false;
				}
				return this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder[(int)num2];
			}
			int num3;
			int num4;
			float num5;
			float num6;
			if ((float)((int)num) + 0.1f > num)
			{
				num3 = (int)(num - 1f);
				num4 = (int)(num + 1f);
				num5 = num2 + 1f;
				num6 = num2 - 1f;
			}
			else
			{
				num3 = (int)(num - 0.5f);
				num4 = (int)(num + 0.5f);
				num5 = num2 + 0.5f;
				num6 = num2 - 0.5f;
			}
			while (num3 >= 0 || num4 < this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count)
			{
				if (num3 == this._navalLineOrder)
				{
					if (num5 >= (float)((int)num5) + 0.1f)
					{
						num5 += (flag ? -0.5f : 0.5f);
						this._actualRightSide = !flag;
					}
					else
					{
						this._actualRightSide = flag;
					}
					if ((int)num5 >= this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count)
					{
						this._actualRightSide = false;
						num5 = (float)(this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder.Count - 1);
					}
					return this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder[(int)num5];
				}
				if (num4 == this._navalLineOrder)
				{
					if (num6 >= (float)((int)num6) + 0.1f)
					{
						num6 += (flag ? 0.5f : -0.5f);
						this._actualRightSide = flag;
					}
					else
					{
						this._actualRightSide = !flag;
					}
					if (num6 < 0f)
					{
						this._actualRightSide = true;
						num6 = 0f;
					}
					return this._navalTeamAI.TeamNavalQuerySystem.EnemyShipsWithFormationsInLeftToRightOrder[(int)num6];
				}
				num3--;
				num4++;
				num5 += 1f;
				num6 -= 1f;
			}
			return null;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00079FF4 File Offset: 0x000781F4
		private void RefreshTargetShip()
		{
			MissionShip missionShip2;
			MissionShip missionShip = missionShip2 = this._boardShipSubtask.GetCurrentEffectiveTargetShip();
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			Formation formation = (cachedClosestEnemyFormation != null) ? cachedClosestEnemyFormation.Formation : null;
			MissionShip missionShip3 = null;
			if (formation != null)
			{
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip3);
			}
			if (missionShip3 != null)
			{
				float num = missionShip3.GameEntity.GlobalPosition.DistanceSquared(this._formationMainShip.GameEntity.GlobalPosition);
				if (num <= 3600f)
				{
					double num2 = Math.Sqrt((double)num);
					if (this._targetShip == null || ((double)this._targetShip.GameEntity.GlobalPosition.Distance(this._formationMainShip.GameEntity.GlobalPosition) - num2 > 30.0 && (double)this._boardShipSubtask.GetEffectiveDistanceToObjective() - num2 > 30.0))
					{
						missionShip2 = missionShip3;
					}
				}
			}
			if (missionShip != missionShip2 && this._targetShip != missionShip2)
			{
				MissionShip targetShip = this._targetShip;
				if ((targetShip != null && !targetShip.AnyActiveFormationTroopOnShip) || missionShip2 == null)
				{
					this._targetShip = missionShip2;
					return;
				}
				if (this._boardShipSubtask.GetEffectiveDistanceToObjective() > 60f || this._boardShipSubtask.GetEffectiveDistanceToObjective() > this._formationMainShip.GameEntity.GlobalPosition.Distance(missionShip2.GameEntity.GlobalPosition) * 1.2f)
				{
					this._targetShip = missionShip2;
					this._boardShipSubtask.SetTargetShipAndSide(this._targetShip, this._tacticallyOnRightSide);
				}
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0007A198 File Offset: 0x00078398
		protected override void CalculateCurrentOrder()
		{
			if (this._navalShipsLogic == null || base.Formation.CachedClosestEnemyFormation == null || this._targetShip == null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			if (this._formationMainShip != null && (this._formationMainShip.SearchShipConnection(null, true, true, false, false) || this._currentState == BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.Connected))
			{
				base.CurrentOrder = MovementOrder.MovementOrderCharge;
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderStop;
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0007A208 File Offset: 0x00078408
		private void CalculateAndSetShipOrders()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._targetShip != null && this._formationMainShip != null && this._formationMainShip.IsFormationAndShipAIControlled)
			{
				Vec2 targetPosition;
				Vec2 vec;
				MissionShip boardingTargetShip;
				this._boardShipSubtask.CalculateShipOrders(out targetPosition, out vec, out boardingTargetShip);
				this._formationMainShip.ShipOrder.SetShipMovementOrder(targetPosition, vec);
				this._formationMainShip.ShipOrder.SetBoardingTargetShip(boardingTargetShip);
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0007A274 File Offset: 0x00078474
		private void CheckAndRefreshTargetIfNecessary()
		{
			if (this._targetShip == null || !this._targetShip.AnyActiveFormationTroopOnShip)
			{
				this._targetShip = this.FindCorrespondingEnemyShip();
				this._boardShipSubtask.SetTargetShipAndSide(this._targetShip, this._tacticallyOnRightSide);
				return;
			}
			NavalBehaviorBoardShipSubtask.ShipBoardingState state = this._boardShipSubtask.State;
			if (state <= NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose)
			{
				this.RefreshTargetShip();
				return;
			}
			if (state != NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck)
			{
				return;
			}
			MissionShip missionShip = this.FindCorrespondingEnemyShip();
			if (missionShip != this._boardShipSubtask.GetCurrentGivenTarget())
			{
				this._targetShip = missionShip;
				this._boardShipSubtask.SetTargetShipAndSide(this._targetShip, this._tacticallyOnRightSide);
			}
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0007A30C File Offset: 0x0007850C
		private void CheckAndSwitchState()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._targetShip != null && this._targetShip.AnyActiveFormationTroopOnShip && this._formationMainShip != null)
			{
				MatrixFrame globalFrame = this._targetShip.GlobalFrame;
				MatrixFrame globalFrame2 = this._formationMainShip.GlobalFrame;
				Vec2 vec = this._actualRightSide ? globalFrame.rotation.f.AsVec2.LeftVec().Normalized() : globalFrame.rotation.f.AsVec2.RightVec().Normalized();
				switch (this._currentState)
				{
				case BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.ApproachFromFarAway:
					if ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared < 2500f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.GettingClose;
						return;
					}
					break;
				case BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.GettingClose:
					if ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared < 900f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.AdjustingOrientation;
						return;
					}
					break;
				case BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.AdjustingOrientation:
					if ((globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.GettingClose;
						return;
					}
					if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) > 0.8f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.InPosition;
						return;
					}
					break;
				case BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.InPosition:
				{
					bool flag = false;
					using (List<ShipAttachmentMachine>.Enumerator enumerator = this._formationShipAttachmentMachines.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.CurrentAttachment != null)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._formationShipAttachmentPointMachines.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.CurrentAttachment != null)
								{
									flag = true;
									break;
								}
							}
						}
					}
					if (flag)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.Connected;
						return;
					}
					if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) < 0.6f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.AdjustingOrientation;
						return;
					}
					if ((globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.GettingClose;
						return;
					}
					break;
				}
				case BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.Connected:
				{
					bool flag2 = false;
					using (List<ShipAttachmentMachine>.Enumerator enumerator = this._formationShipAttachmentMachines.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.CurrentAttachment != null)
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._formationShipAttachmentPointMachines.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.CurrentAttachment != null)
								{
									flag2 = true;
									break;
								}
							}
						}
					}
					if (!flag2)
					{
						this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.GettingClose;
						return;
					}
					break;
				}
				default:
					return;
				}
			}
			else
			{
				this.RefreshTargetShip();
			}
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0007A738 File Offset: 0x00078938
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.ApproachFromFarAway;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0007A78F File Offset: 0x0007898F
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.ApproachFromFarAway;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0007A7CC File Offset: 0x000789CC
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			this.RefreshTargetShip();
			this._boardShipSubtask.SetOwnerShip(this._formationMainShip);
			this._targetShip = this.FindCorrespondingEnemyShip();
			this._boardShipSubtask.SetTargetShipAndSide(this._targetShip, this._tacticallyOnRightSide);
			this._currentState = BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState.ApproachFromFarAway;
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

		// Token: 0x060010D5 RID: 4309 RVA: 0x0007A8E4 File Offset: 0x00078AE4
		private void CancelPreferredTargetShipForAttachmentMachines()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._formationShipAttachmentMachines)
			{
				shipAttachmentMachine.SetPreferredTargetShip(null);
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0007A938 File Offset: 0x00078B38
		public override void OnLostAIControl()
		{
			base.OnLostAIControl();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0007A946 File Offset: 0x00078B46
		public override void OnBehaviorCanceled()
		{
			base.OnBehaviorCanceled();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0007A954 File Offset: 0x00078B54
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
			this.CheckAndRefreshTargetIfNecessary();
			this.CalculateAndSetShipOrders();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0007A9F8 File Offset: 0x00078BF8
		protected override float GetAiWeight()
		{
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
			return (this._perfectMatch ? 1.5f : 1.25f) * num * base.Formation.QuerySystem.InfantryUnitRatio;
		}

		// Token: 0x0400098C RID: 2444
		private const float IdealBoardingDistance = 12f;

		// Token: 0x0400098D RID: 2445
		private const float MaximumBoardingDistance = 30f;

		// Token: 0x0400098E RID: 2446
		private const float DriftedAwayDistance = 50f;

		// Token: 0x0400098F RID: 2447
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000990 RID: 2448
		private MissionShip _formationMainShip;

		// Token: 0x04000991 RID: 2449
		private MBReadOnlyList<ShipAttachmentMachine> _formationShipAttachmentMachines;

		// Token: 0x04000992 RID: 2450
		private MBReadOnlyList<ShipAttachmentPointMachine> _formationShipAttachmentPointMachines;

		// Token: 0x04000993 RID: 2451
		private TeamAINavalComponent _navalTeamAI;

		// Token: 0x04000994 RID: 2452
		private BehaviorNavalEngageCorrespondingEnemy.ShipBoardingState _currentState;

		// Token: 0x04000995 RID: 2453
		private bool _tacticallyOnRightSide;

		// Token: 0x04000996 RID: 2454
		private MissionShip _targetShip;

		// Token: 0x04000997 RID: 2455
		private int _navalLineOrder;

		// Token: 0x04000998 RID: 2456
		private bool _perfectMatch = true;

		// Token: 0x04000999 RID: 2457
		private bool _actualRightSide;

		// Token: 0x0400099A RID: 2458
		private NavalBehaviorBoardShipSubtask _boardShipSubtask;

		// Token: 0x0200023C RID: 572
		private enum ShipBoardingState
		{
			// Token: 0x04000F52 RID: 3922
			ApproachFromFarAway,
			// Token: 0x04000F53 RID: 3923
			GettingClose,
			// Token: 0x04000F54 RID: 3924
			AdjustingOrientation,
			// Token: 0x04000F55 RID: 3925
			InPosition,
			// Token: 0x04000F56 RID: 3926
			Connected
		}
	}
}
