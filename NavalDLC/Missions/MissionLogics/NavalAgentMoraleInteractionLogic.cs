using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C0 RID: 192
	public class NavalAgentMoraleInteractionLogic : MissionLogic
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x0006AACB File Offset: 0x00068CCB
		public override void OnBehaviorInitialize()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipsConnectedEvent += this.OnShipConnected;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0006AAF4 File Offset: 0x00068CF4
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipsConnectedEvent -= this.OnShipConnected;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0006AB14 File Offset: 0x00068D14
		private void OnShipConnected(MissionShip ownerShip, MissionShip targetShip)
		{
			int num = 0;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.ShipAttachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				if (currentAttachment != null && currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					num++;
				}
				if (num > 1)
				{
					break;
				}
			}
			if (num == 1 && ownerShip != null && ownerShip.Team != null && targetShip != null && targetShip.Team != null && ownerShip.Team.IsEnemyOf(targetShip.Team))
			{
				foreach (Agent agent in targetShip.Formation.GetUnitsWithoutDetachedOnes())
				{
					if (agent.IsAIControlled)
					{
						float num2 = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleOnShipsConnected(agent, ownerShip.ShipOrigin, targetShip.ShipOrigin);
						AgentComponentExtensions.ChangeMorale(agent, num2);
					}
				}
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0006AC1C File Offset: 0x00068E1C
		public void OnShipSunk(MissionShip ship)
		{
			float num = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleChangeOnShipSunk(ship.ShipOrigin);
			Formation formation = ship.Formation;
			List<Agent> list;
			if (formation == null)
			{
				list = null;
			}
			else
			{
				Team team = formation.Team;
				list = ((team != null) ? team.ActiveAgents : null);
			}
			foreach (Agent agent in list)
			{
				if (agent.IsAIControlled)
				{
					AgentComponentExtensions.ChangeMorale(agent, num);
				}
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0006ACA8 File Offset: 0x00068EA8
		public void OnShipRammed(MissionShip rammingShip, MissionShip rammedShip)
		{
			if (rammingShip != null && rammingShip.Team != null && rammedShip.Team != null && rammingShip.Team.IsEnemyOf(rammedShip.Team))
			{
				foreach (Agent agent in rammingShip.Formation.Team.ActiveAgents)
				{
					if (agent.IsAIControlled)
					{
						float num = MissionGameModels.Current.BattleMoraleModel.CalculateMoraleOnRamming(agent, rammingShip.ShipOrigin, rammedShip.ShipOrigin);
						AgentComponentExtensions.ChangeMorale(agent, num);
					}
				}
			}
		}

		// Token: 0x040008A4 RID: 2212
		private NavalShipsLogic _navalShipsLogic;
	}
}
