using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000E4 RID: 228
	public sealed class BehaviorNavalRamming : NavalBehaviorComponent
	{
		// Token: 0x060010DA RID: 4314 RVA: 0x0007AA80 File Offset: 0x00078C80
		public BehaviorNavalRamming(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		private void CalculateAndSetShipOrders()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._formationMainShip.IsFormationAndShipAIControlled)
			{
				MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip;
				Vec3 origin = missionShip.GlobalFrame.origin;
				ShipOrder shipOrder = this._formationMainShip.ShipOrder;
				Vec2 asVec = (origin + (origin - this._formationMainShip.GlobalFrame.origin) * 2f).AsVec2;
				shipOrder.SetShipMovementOrder(asVec);
				if (this._ignoredShip != missionShip)
				{
					if (this._ignoredShip != null)
					{
						this._formationMainShip.AIController.RemoveShipFromCollisionIgnoreListOnAccountOfRamming(this._ignoredShip);
					}
					this._formationMainShip.AIController.AddShipToCollisionIgnoreListOnAccountOfRamming(missionShip);
					this._ignoredShip = missionShip;
				}
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0007ABDC File Offset: 0x00078DDC
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0007AC30 File Offset: 0x00078E30
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0007AC63 File Offset: 0x00078E63
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0007AC9C File Offset: 0x00078E9C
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
			this._isRammingActive = true;
			this._ignoredShip = null;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0007AD7E File Offset: 0x00078F7E
		public override void OnBehaviorCanceled()
		{
			this._isRammingActive = false;
			if (this._ignoredShip != null)
			{
				this._formationMainShip.AIController.RemoveShipFromCollisionIgnoreListOnAccountOfRamming(this._ignoredShip);
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0007ADA5 File Offset: 0x00078FA5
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

		// Token: 0x060010E2 RID: 4322 RVA: 0x0007ADD0 File Offset: 0x00078FD0
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				MatrixFrame globalFrame = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip.GlobalFrame;
				Vec3 vec = globalFrame.origin - this._formationMainShip.GlobalFrame.origin;
				float num = vec.AsVec2.Normalized().DotProduct(this._formationMainShip.Physics.LinearVelocity.AsVec2.Normalized());
				if (num > 0.9f * (this._isRammingActive ? 0.5f : 1f))
				{
					float num2 = num * 1.5f;
					num = Math.Abs(this._formationMainShip.Physics.LinearVelocity.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized()));
					if (num <= 0.1f * (this._isRammingActive ? 2f : 1f))
					{
						float length = this._formationMainShip.Physics.LinearVelocity.Length;
						if (length > 3f * (this._isRammingActive ? 0.5f : 1f))
						{
							float num3 = vec.AsVec2.Length / length;
							if (num3 < 30f * (this._isRammingActive ? 2f : 1f))
							{
								if (num3 <= 10f)
								{
									num3 = 10f;
								}
								float num4 = 1.5f - num;
								float num5 = length / 3f;
								float num6 = 30f / num3;
								return num2 * num4 * num5 * num6;
							}
						}
					}
				}
			}
			return 0f;
		}

		// Token: 0x0400099B RID: 2459
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400099C RID: 2460
		private MissionShip _formationMainShip;

		// Token: 0x0400099D RID: 2461
		private MissionShip _ignoredShip;

		// Token: 0x0400099E RID: 2462
		private bool _isRammingActive;
	}
}
