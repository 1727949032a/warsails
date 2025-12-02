using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Handlers
{
	// Token: 0x020000BE RID: 190
	public class NavalDeploymentHandler : DeploymentHandler
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x00069E74 File Offset: 0x00068074
		public NavalDeploymentHandler(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00069E7D File Offset: 0x0006807D
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			base.Mission.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(ref this._navalDeploymentPlan);
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00069EA8 File Offset: 0x000680A8
		public override void AfterStart()
		{
			base.AfterStart();
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00069EB0 File Offset: 0x000680B0
		public override void AutoDeployTeamUsingDeploymentPlan(Team team)
		{
			this._navalDeploymentPlan.RemakeDeploymentPlan(base.Mission.PlayerTeam);
			List<Formation> list = team.FormationsIncludingEmpty.ToList<Formation>();
			if (list.Count > 0)
			{
				bool isTeleportingShips = this._navalShipsLogic.IsTeleportingShips;
				this._navalShipsLogic.SetTeleportShips(true);
				MBQueue<ValueTuple<MissionShip, Oriented2DArea>> mbqueue = new MBQueue<ValueTuple<MissionShip, Oriented2DArea>>();
				foreach (Formation formation in list)
				{
					FormationClass formationIndex = formation.FormationIndex;
					ShipAssignment shipAssignment = this._navalShipsLogic.GetShipAssignment(team.TeamSide, formationIndex);
					IFormationDeploymentPlan formationPlan = this._navalDeploymentPlan.GetFormationPlan(team, formationIndex, false);
					MissionShip missionShip = shipAssignment.MissionShip;
					if (missionShip != null && formationPlan != null && formationPlan.HasFrame())
					{
						MatrixFrame frame = formationPlan.GetFrame();
						Vec2 asVec = frame.origin.AsVec2;
						Vec2 vec = frame.rotation.f.AsVec2;
						Vec2 vec2 = vec.Normalized();
						vec = missionShip.MissionShipObject.DeploymentArea;
						Oriented2DArea item = new Oriented2DArea(ref asVec, ref vec2, ref vec);
						mbqueue.Enqueue(new ValueTuple<MissionShip, Oriented2DArea>(missionShip, item));
					}
				}
				int num = 0;
				int num2 = mbqueue.Count * 5;
				while (!Extensions.IsEmpty<ValueTuple<MissionShip, Oriented2DArea>>(mbqueue))
				{
					if (num >= num2)
					{
						break;
					}
					ValueTuple<MissionShip, Oriented2DArea> valueTuple = mbqueue.Dequeue();
					MissionShip item2 = valueTuple.Item1;
					Oriented2DArea item3 = valueTuple.Item2;
					if (this._navalShipsLogic.IsAreaFreeOfShipCollision(item3, 1f, item2.Index))
					{
						ShipOrder shipOrder = item2.ShipOrder;
						Vec2 globalCenter = item3.GlobalCenter;
						Vec2 vec = item3.GlobalForward;
						shipOrder.SetShipMovementOrder(globalCenter, vec);
					}
					else
					{
						mbqueue.Enqueue(new ValueTuple<MissionShip, Oriented2DArea>(item2, item3));
					}
					num++;
				}
				while (!Extensions.IsEmpty<ValueTuple<MissionShip, Oriented2DArea>>(mbqueue))
				{
					ValueTuple<MissionShip, Oriented2DArea> valueTuple2 = mbqueue.Dequeue();
					MissionShip item4 = valueTuple2.Item1;
					Oriented2DArea item5 = valueTuple2.Item2;
					ShipOrder shipOrder2 = item4.ShipOrder;
					Vec2 globalCenter2 = item5.GlobalCenter;
					Vec2 vec = item5.GlobalForward;
					shipOrder2.SetShipMovementOrder(globalCenter2, vec);
				}
				NavalOrderController navalOrderController;
				if ((navalOrderController = ((team.IsPlayerTeam ? team.PlayerOrderController : team.MasterOrderController) as NavalOrderController)) != null)
				{
					navalOrderController.SelectAllFormations(false);
					navalOrderController.SetOrder(37);
					navalOrderController.SetFormationUpdateEnabledAfterSetOrder(false);
					navalOrderController.SetOrder(34);
					navalOrderController.SetOrder(32);
					navalOrderController.SetOrder(6);
					navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
					navalOrderController.ClearSelectedFormations();
					Formation formation2 = team.FormationsIncludingEmpty.FirstOrDefault((Formation x) => NavalDLCHelpers.IsPlayerCaptainOfFormationShip(x));
					if (formation2 != null)
					{
						navalOrderController.SelectFormation(formation2);
						navalOrderController.SetOrder(34);
						navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
						navalOrderController.ClearSelectedFormations();
					}
				}
				else
				{
					Debug.FailedAssert("Team order controller is not of type naval order controller", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\MissionLogics\\NavalDeploymentHandler.cs", "AutoDeployTeamUsingDeploymentPlan", 146);
				}
				this._navalShipsLogic.SetTeleportShips(isTeleportingShips);
			}
			NavalDeploymentMissionController navalDeploymentMissionController;
			if (team.IsPlayerTeam && (navalDeploymentMissionController = (this._deploymentMissionController as NavalDeploymentMissionController)) != null)
			{
				navalDeploymentMissionController.OnPlayerShipsUpdated();
			}
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0006A1A4 File Offset: 0x000683A4
		public override void ForceUpdateAllUnits()
		{
		}

		// Token: 0x0400089A RID: 2202
		private NavalMissionDeploymentPlanningLogic _navalDeploymentPlan;

		// Token: 0x0400089B RID: 2203
		private NavalShipsLogic _navalShipsLogic;
	}
}
