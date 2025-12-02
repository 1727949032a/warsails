using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NetworkMessages.FromClient;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000DB RID: 219
	internal class NavalOrderController : OrderController
	{
		// Token: 0x06001067 RID: 4199 RVA: 0x00075DCA File Offset: 0x00073FCA
		public NavalOrderController(Mission mission, Team team, Agent owner) : base(mission, team, owner)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00075DE8 File Offset: 0x00073FE8
		protected override void SelectAllFormations(Agent selectorAgent, bool uiFeedback)
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new SelectAllFormations());
				GameNetwork.EndModuleEventAsClient();
			}
			if (uiFeedback && selectorAgent != null && base.AreGesturesEnabled())
			{
				selectorAgent.MakeVoice(SkinVoiceManager.VoiceType.Everyone, 2);
			}
			this._selectedFormations.Clear();
			IEnumerable<Formation> enumerable = from f in this.Team.FormationsIncludingEmpty
			where this.IsFormationSelectable(f, selectorAgent)
			select f;
			if (enumerable.Count<Formation>() == 1)
			{
				this._selectedFormations.Add(enumerable.First<Formation>());
			}
			else
			{
				foreach (Formation formation in enumerable)
				{
					if (!NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, formation))
					{
						this._selectedFormations.Add(formation);
					}
				}
			}
			base.OnSelectedFormationsCollectionChanged();
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00075EE0 File Offset: 0x000740E0
		protected override void SelectFormation(Formation formation, Agent selectorAgent)
		{
			if (!this._selectedFormations.Contains(formation) && base.IsFormationSelectable(formation, selectorAgent))
			{
				if (GameNetwork.IsClient)
				{
					GameNetwork.BeginModuleEventAsClient();
					GameNetwork.WriteMessage(new SelectFormation(formation.Index));
					GameNetwork.EndModuleEventAsClient();
				}
				if (selectorAgent != null && base.AreGesturesEnabled())
				{
					OrderController.PlayFormationSelectedGesture(formation, selectorAgent);
				}
				if (NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, formation))
				{
					this._selectedFormations.Clear();
				}
				else
				{
					this._selectedFormations.RemoveAll((Formation x) => NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, x));
				}
				this._selectedFormations.Add(formation);
				base.OnSelectedFormationsCollectionChanged();
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00075F9F File Offset: 0x0007419F
		public override void SetOrderWithTwoPositions(OrderType orderType, WorldPosition position1, WorldPosition position2)
		{
			this.SetOrderWithPosition(orderType, position1);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00075FAC File Offset: 0x000741AC
		public override void SetOrderWithPosition(OrderType orderType, WorldPosition position)
		{
			base.BeforeSetOrder(orderType);
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
			MBList<Formation> mblist = Extensions.ToMBList<Formation>(from sf in (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder
			where base.SelectedFormations.Contains(sf)
			select sf);
			for (int i = 0; i < mblist.Count; i++)
			{
				Formation formation = mblist[i];
				float num = (-(((float)mblist.Count - 1f) * 0.5f) + (float)i) * 20f;
				Vec2 vec = position.AsVec2 + num * ((base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.AverageEnemyShipPosition - (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.AverageShipPosition).RightVec().Normalized();
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (!missionShip.IsPlayerControlled)
				{
					missionShip.ShipOrder.SetShipMovementOrder(vec);
				}
			}
			base.FireOnOrderIssued(orderType, mblist, this, Array.Empty<object>());
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00076100 File Offset: 0x00074300
		public override void SetOrder(OrderType orderType)
		{
			switch (orderType)
			{
			case 6:
				base.BeforeSetOrder(orderType);
				this.SetNavalStop();
				goto IL_CC;
			case 7:
				base.BeforeSetOrder(orderType);
				this.SetNavalFollowMeOrder();
				this.SetSkirmishState(false);
				this.SetDefensiveState(false);
				goto IL_CC;
			case 8:
			case 10:
			case 11:
			case 13:
				break;
			case 9:
				base.BeforeSetOrder(orderType);
				this.SetNavalRetreat();
				goto IL_CC;
			case 12:
				base.BeforeSetOrder(orderType);
				this.SetNavalEngageWithTargetFormation(null);
				goto IL_CC;
			case 14:
			case 15:
				goto IL_CC;
			default:
				if (orderType == 34)
				{
					base.BeforeSetOrder(orderType);
					this.SetNavalTroopsDefensive();
					this.SetSkirmishState(false);
					this.SetDefensiveState(true);
					goto IL_CC;
				}
				if (orderType == 35)
				{
					base.BeforeSetOrder(orderType);
					this.SetNavalSkirmishWithTargetFormation(null);
					this.SetSkirmishState(true);
					this.SetDefensiveState(false);
					goto IL_CC;
				}
				break;
			}
			base.SetOrder(orderType);
			IL_CC:
			base.FireOnOrderIssued(orderType, base.SelectedFormations, this, Array.Empty<object>());
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000761EC File Offset: 0x000743EC
		public override void SetOrderWithAgent(OrderType orderType, Agent agent)
		{
			base.SetOrderWithAgent(orderType, agent);
			if (!NavalDLCHelpers.IsShipOrdersAvailable())
			{
				this.SetSkirmishState(false);
				this.SetDefensiveState(false);
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0007620C File Offset: 0x0007440C
		private void SetSkirmishState(bool isSkirmishing)
		{
			for (int i = 0; i < base.SelectedFormations.Count; i++)
			{
				base.SelectedFormations[i].SetRidingOrder(isSkirmishing ? RidingOrder.RidingOrderDismount : RidingOrder.RidingOrderFree);
			}
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00076250 File Offset: 0x00074450
		private void SetDefensiveState(bool isDefensive)
		{
			for (int i = 0; i < base.SelectedFormations.Count; i++)
			{
				base.SelectedFormations[i].SetRidingOrder(isDefensive ? RidingOrder.RidingOrderMount : RidingOrder.RidingOrderFree);
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00076293 File Offset: 0x00074493
		public override void SetOrderWithFormation(OrderType orderType, Formation orderFormation)
		{
			if (orderType == 12)
			{
				base.BeforeSetOrder(orderType);
				this.SetNavalEngageWithTargetFormation(orderFormation);
				base.FireOnOrderIssued(orderType, base.SelectedFormations, this, Array.Empty<object>());
			}
			else
			{
				base.SetOrderWithFormation(orderType, orderFormation);
			}
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000762D3 File Offset: 0x000744D3
		public override void SetOrderWithOrderableObject(IOrderable target)
		{
			base.BeforeSetOrder(7);
			this.SetNavalFollowOrder(target as MissionShip);
			base.FireOnOrderIssued(7, base.SelectedFormations, this, Array.Empty<object>());
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0007630C File Offset: 0x0007450C
		private void SetNavalFollowOrder(MissionShip targetShip)
		{
			MBList<Formation> mblist = Extensions.ToMBList<Formation>(from sf in (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder
			where base.SelectedFormations.Contains(sf)
			select sf);
			for (int i = 0; i < mblist.Count; i++)
			{
				Formation formation = base.SelectedFormations[i];
				float offsetDistance = (-(((float)mblist.Count - 1f) * 0.5f) + (float)i) * 20f;
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (missionShip != targetShip)
				{
					missionShip.ShipOrder.SetShipFollowOrder(targetShip, offsetDistance);
					missionShip.ShipOrder.SetCutLoose(true);
				}
			}
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000763D0 File Offset: 0x000745D0
		private void SetNavalFollowMeOrder()
		{
			MissionShip formationShip = Agent.Main.GetComponent<AgentNavalComponent>().FormationShip;
			this.SetNavalFollowOrder(formationShip);
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000763F4 File Offset: 0x000745F4
		private void SetNavalEngageWithTargetFormation(Formation targetFormation)
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				if (targetFormation != null || formation.CachedClosestEnemyFormation != null)
				{
					bool flag = targetFormation != null;
					MissionShip missionShip;
					this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
					if (flag)
					{
						MissionShip missionShip2;
						this._navalShipsLogic.GetShip(targetFormation.Team.TeamSide, targetFormation.FormationIndex, out missionShip2);
						missionShip.ShipOrder.SetShipEngageOrder(missionShip2);
						missionShip.ShipOrder.SetBoardingTargetShip(missionShip2);
					}
					else
					{
						missionShip.ShipOrder.SetShipEngageOrder(true);
						if (missionShip.ShipOrder.TargetShip != null)
						{
							missionShip.ShipOrder.SetBoardingTargetShip(missionShip.ShipOrder.TargetShip);
						}
					}
				}
			}
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000764E4 File Offset: 0x000746E4
		private void SetNavalSkirmishWithTargetFormation(Formation targetFormation)
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				if (targetFormation != null || formation.CachedClosestEnemyFormation != null)
				{
					MissionShip missionShip;
					this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
					MissionShip shipSkirmishOrder;
					this._navalShipsLogic.GetShip((targetFormation ?? formation.CachedClosestEnemyFormation.Formation).Team.TeamSide, (targetFormation ?? formation.CachedClosestEnemyFormation.Formation).FormationIndex, out shipSkirmishOrder);
					missionShip.ShipOrder.SetShipSkirmishOrder(shipSkirmishOrder);
					missionShip.ShipOrder.SetCutLoose(true);
				}
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x000765B8 File Offset: 0x000747B8
		private void SetNavalStop()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				missionShip.ShipOrder.SetShipStopOrder();
				missionShip.ShipOrder.SetBoardingTargetShip(null);
				missionShip.ShipOrder.SetCutLoose(false);
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00076648 File Offset: 0x00074848
		private void SetNavalRetreat()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				missionShip.ShipOrder.SetShipRetreatOrder();
				missionShip.ShipOrder.SetCutLoose(true);
			}
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000766CC File Offset: 0x000748CC
		private void SetNavalTroopsAggressive()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
				formation.SetRidingOrder(RidingOrder.RidingOrderDismount);
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0007672C File Offset: 0x0007492C
		public static MovementOrder GetNavalDefensiveMovementOrder(MissionShip missionShip)
		{
			WorldPosition worldPosition;
			missionShip.GetWorldPositionOnDeck(out worldPosition);
			return MovementOrder.MovementOrderMove(worldPosition);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00076748 File Offset: 0x00074948
		private void SetNavalTroopsDefensive()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (missionShip != null)
				{
					missionShip.SetPositioningOrdersToRallyPoint(true, true);
				}
				formation.SetRidingOrder(RidingOrder.RidingOrderMount);
			}
		}

		// Token: 0x04000951 RID: 2385
		private readonly NavalShipsLogic _navalShipsLogic;
	}
}
