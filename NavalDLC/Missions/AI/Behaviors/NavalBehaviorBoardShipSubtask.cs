using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E7 RID: 231
	internal class NavalBehaviorBoardShipSubtask
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0007B6E0 File Offset: 0x000798E0
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0007B6E8 File Offset: 0x000798E8
		public NavalBehaviorBoardShipSubtask.ShipBoardingState State { get; private set; }

		// Token: 0x060010F5 RID: 4341 RVA: 0x0007B6F1 File Offset: 0x000798F1
		public NavalBehaviorBoardShipSubtask(MissionShip selfShip)
		{
			this._selfShip = selfShip;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0007B70B File Offset: 0x0007990B
		public void OnBehaviorActivatedAux()
		{
			this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0007B714 File Offset: 0x00079914
		public void SetOwnerShip(MissionShip selfShip)
		{
			this._selfShip = selfShip;
			this.SetTargetShipAndSide(this._givenTargetToBoard, this._givenSideToBoardIsRight);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0007B730 File Offset: 0x00079930
		public void SetTargetShipAndSide(MissionShip targetShip, bool rightSide)
		{
			if (this._givenTargetToBoard != targetShip || this._effectiveTarget != targetShip || this._givenSideToBoardIsRight != rightSide || this._effectiveSideToBoardIsRight != rightSide || this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck)
			{
				this._givenTargetToBoard = targetShip;
				this._effectiveTarget = targetShip;
				this._givenSideToBoardIsRight = rightSide;
				this._effectiveSideToBoardIsRight = rightSide;
				this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0007B78D File Offset: 0x0007998D
		public MissionShip GetCurrentGivenTarget()
		{
			return this._givenTargetToBoard;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0007B795 File Offset: 0x00079995
		public MissionShip GetCurrentEffectiveTargetShip()
		{
			return this._effectiveTarget;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0007B79D File Offset: 0x0007999D
		public float GetEffectiveDistanceToObjective()
		{
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected)
			{
				return 0f;
			}
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck)
			{
				return float.MaxValue;
			}
			return this._cachedEffectiveDistance;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0007B7C4 File Offset: 0x000799C4
		private void CheckAndSwitchState()
		{
			if (this._givenTargetToBoard != null && this._effectiveTarget != null)
			{
				if (this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected && this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck && this._selfShip.GetIsConnected())
				{
					if (this._selfShip.SearchShipConnection(this._givenTargetToBoard, true, false, false, true))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected;
						return;
					}
					this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck;
					return;
				}
				else
				{
					MatrixFrame globalFrame = this._effectiveTarget.GlobalFrame;
					MatrixFrame globalFrame2 = this._selfShip.GlobalFrame;
					Vec2 vec = this._effectiveSideToBoardIsRight ? globalFrame.rotation.f.AsVec2.LeftVec().Normalized() : globalFrame.rotation.f.AsVec2.RightVec().Normalized();
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway && ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared < 2500f))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose && ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared < 900f))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation;
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation)
					{
						if ((globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
						else if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) > 0.8f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition)
					{
						if (this._selfShip.GetIsConnected())
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected;
						}
						else if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) < 0.6f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation;
						}
						else if ((globalFrame.origin.AsVec2 + vec * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected)
					{
						if (!this._selfShip.GetIsConnected())
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
						else if (!this._selfShip.SearchShipConnection(this._givenTargetToBoard, true, false, false, true))
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck && !this._selfShip.GetIsConnected())
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
					}
				}
			}
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0007BB34 File Offset: 0x00079D34
		private bool IsEffectivelyRightSide()
		{
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway)
			{
				return this._givenSideToBoardIsRight;
			}
			return (this._selfShip.GameEntity.GlobalPosition.AsVec2 - this._givenTargetToBoard.GameEntity.GlobalPosition.AsVec2).DotProduct(this._givenTargetToBoard.GlobalFrame.rotation.f.AsVec2.LeftVec()) >= 0f;
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0007BBC4 File Offset: 0x00079DC4
		private bool IsRelevantSideOfEnemyShipRight(MissionShip testedShip)
		{
			Vec2 vec;
			MatrixFrame globalFrame;
			if (this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway)
			{
				vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - testedShip.GameEntity.GlobalPosition.AsVec2;
				globalFrame = testedShip.GlobalFrame;
				return vec.DotProduct(globalFrame.rotation.f.AsVec2.RightVec()) >= 0f;
			}
			vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - testedShip.GameEntity.GlobalPosition.AsVec2;
			globalFrame = testedShip.GlobalFrame;
			if (vec.DotProduct(globalFrame.rotation.f.AsVec2) < 0f)
			{
				return this._givenSideToBoardIsRight;
			}
			return !this._givenSideToBoardIsRight;
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0007BCB0 File Offset: 0x00079EB0
		private void DetermineEffectiveTargetShip()
		{
			this._effectiveSideToBoardIsRight = this.IsRelevantSideOfEnemyShipRight(this._givenTargetToBoard);
			this._effectiveTarget = this._givenTargetToBoard.GetOutermostConnectedShipFromSide(this._effectiveSideToBoardIsRight, out this._effectiveSideToBoardIsRight, 0UL);
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0007BCE4 File Offset: 0x00079EE4
		private void ApproachFromDistance(MissionShip enemyShip, out Vec2 desiredPosition)
		{
			Vec2 vec = (enemyShip.GameEntity.GlobalPosition.AsVec2 - this._selfShip.GameEntity.GlobalPosition.AsVec2).Normalized();
			desiredPosition = enemyShip.GlobalFrame.origin.AsVec2 + (this._effectiveSideToBoardIsRight ? vec.RightVec().Normalized() : vec.LeftVec().Normalized()) * 12f;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0007BD84 File Offset: 0x00079F84
		private void GettingCloseCase(MissionShip enemyShip, out Vec2 desiredPosition, out Vec2 desiredDirection)
		{
			Vec2 vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - enemyShip.GameEntity.GlobalPosition.AsVec2;
			if (enemyShip == this._givenTargetToBoard)
			{
				MatrixFrame globalFrame = enemyShip.GlobalFrame;
				desiredPosition = globalFrame.origin.AsVec2 + ((vec.DotProduct(globalFrame.rotation.f.AsVec2.LeftVec()) >= 0f) ? globalFrame.rotation.f.AsVec2.LeftVec().Normalized() : globalFrame.rotation.f.AsVec2.RightVec().Normalized()) * 12f;
			}
			else
			{
				this.ApproachFromDistance(enemyShip, out desiredPosition);
			}
			enemyShip.GlobalFrame.origin - this._selfShip.GlobalFrame.origin;
			MatrixFrame globalFrame2 = enemyShip.GlobalFrame;
			Vec2 asVec = globalFrame2.rotation.f.AsVec2;
			globalFrame2 = this._selfShip.GlobalFrame;
			if (asVec.DotProduct(globalFrame2.rotation.f.AsVec2) >= 0f)
			{
				globalFrame2 = enemyShip.GlobalFrame;
				desiredDirection = globalFrame2.rotation.f.AsVec2.Normalized();
				return;
			}
			globalFrame2 = enemyShip.GlobalFrame;
			desiredDirection = -globalFrame2.rotation.f.AsVec2.Normalized();
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0007BF34 File Offset: 0x0007A134
		public void CalculateShipOrders(out Vec2 desiredPosition, out Vec2 desiredDirection, out MissionShip boardingTargetShip)
		{
			this.CheckAndSwitchState();
			MatrixFrame globalFrame = this._selfShip.GlobalFrame;
			desiredPosition = globalFrame.origin.AsVec2;
			desiredDirection = this._selfShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			boardingTargetShip = null;
			if (this._givenTargetToBoard != null && this._effectiveTarget != null)
			{
				this.DetermineEffectiveTargetShip();
				switch (this.State)
				{
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway:
					this.ApproachFromDistance(this._effectiveTarget, out desiredPosition);
					boardingTargetShip = null;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose:
					this.GettingCloseCase(this._effectiveTarget, out desiredPosition, out desiredDirection);
					boardingTargetShip = null;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation:
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition:
					this.GettingCloseCase(this._effectiveTarget, out desiredPosition, out desiredDirection);
					boardingTargetShip = this._effectiveTarget;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected:
					boardingTargetShip = this._givenTargetToBoard;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck:
					boardingTargetShip = null;
					break;
				}
				this._cachedEffectiveDistance = desiredPosition.Distance(globalFrame.origin.AsVec2);
			}
		}

		// Token: 0x040009A4 RID: 2468
		private const float MinimumBoardingDistance = 3f;

		// Token: 0x040009A5 RID: 2469
		private const float IdealBoardingDistance = 12f;

		// Token: 0x040009A6 RID: 2470
		private const float MaximumBoardingDistance = 30f;

		// Token: 0x040009A7 RID: 2471
		private const float DriftedAwayDistance = 50f;

		// Token: 0x040009A8 RID: 2472
		private MissionShip _selfShip;

		// Token: 0x040009A9 RID: 2473
		private MissionShip _givenTargetToBoard;

		// Token: 0x040009AA RID: 2474
		private MissionShip _effectiveTarget;

		// Token: 0x040009AB RID: 2475
		private bool _givenSideToBoardIsRight;

		// Token: 0x040009AC RID: 2476
		private bool _effectiveSideToBoardIsRight;

		// Token: 0x040009AD RID: 2477
		private float _cachedEffectiveDistance = float.MaxValue;

		// Token: 0x0200023E RID: 574
		public enum ShipBoardingState
		{
			// Token: 0x04000F5D RID: 3933
			ApproachFromFarAway,
			// Token: 0x04000F5E RID: 3934
			GettingClose,
			// Token: 0x04000F5F RID: 3935
			AdjustingOrientation,
			// Token: 0x04000F60 RID: 3936
			InPosition,
			// Token: 0x04000F61 RID: 3937
			Connected,
			// Token: 0x04000F62 RID: 3938
			InactiveStuck
		}
	}
}
