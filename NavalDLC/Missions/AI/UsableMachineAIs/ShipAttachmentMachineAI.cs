using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000D5 RID: 213
	public sealed class ShipAttachmentMachineAI : UsableMachineAIBase
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00075BA8 File Offset: 0x00073DA8
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00075BAB File Offset: 0x00073DAB
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x00075BB2 File Offset: 0x00073DB2
		private ShipAttachmentMachine ShipAttachmentMachine
		{
			get
			{
				return this.UsableMachine as ShipAttachmentMachine;
			}
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00075BBF File Offset: 0x00073DBF
		public ShipAttachmentMachineAI(ShipAttachmentMachine shipAttachmentMachine) : base(shipAttachmentMachine)
		{
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00075BC8 File Offset: 0x00073DC8
		protected override void OnTick(Agent agentToCompareTo, Formation formationToCompareTo, Team potentialUsersTeam, float dt)
		{
			if (!Mission.Current.MissionEnded && this.ShipAttachmentMachine.OwnerShip.FireHitPoints <= 0f && this.ShipAttachmentMachine.CurrentAttachment == null && !this.ShipAttachmentMachine.PilotStandingPoint.HasAIMovingTo && this.ShipAttachmentMachine.PilotAgent == null)
			{
				MBReadOnlyList<IFormationUnit> allUnits = formationToCompareTo.Arrangement.GetAllUnits();
				for (int i = allUnits.Count - 1; i >= 0; i--)
				{
					Agent agent = (Agent)allUnits[i];
					if (agent.IsAIControlled && agent.HumanAIComponent.GetCurrentlyMovingGameObject() == null && !agent.IsUsingGameObject && this.ShipAttachmentMachine.OwnerShip.GetIsAgentOnShip(agent) && !agent.HumanAIComponent.HasTimedScriptedFrame)
					{
						this.ShipAttachmentMachine.AddAgentAtSlotIndex(agent, 0);
						return;
					}
				}
				return;
			}
			if (this.ShipAttachmentMachine.PilotStandingPoint.HasAIMovingTo && this.ShipAttachmentMachine.PilotStandingPoint.MovingAgent.Formation == null)
			{
				base.OnTick(agentToCompareTo, null, potentialUsersTeam, dt);
				return;
			}
			base.OnTick(agentToCompareTo, formationToCompareTo, potentialUsersTeam, dt);
		}
	}
}
