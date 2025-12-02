using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000D9 RID: 217
	public sealed class ShipOarMachineAI : UsableMachineAIBase
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00075D5E File Offset: 0x00073F5E
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x00075D61 File Offset: 0x00073F61
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00075D68 File Offset: 0x00073F68
		private ShipOarMachine ShipOarMachine
		{
			get
			{
				return this.UsableMachine as ShipOarMachine;
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00075D75 File Offset: 0x00073F75
		public ShipOarMachineAI(ShipOarMachine shipOarMachine) : base(shipOarMachine)
		{
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00075D7E File Offset: 0x00073F7E
		protected override void HandleAgentStopUsingStandingPoint(Agent agent, StandingPoint standingPoint)
		{
			if (agent == this.ShipOarMachine.PilotAgent)
			{
				this.ShipOarMachine.StartDelayedPilotRemoval(base.GetStopUsingStandingPointFlags(agent, standingPoint));
				return;
			}
			base.HandleAgentStopUsingStandingPoint(agent, standingPoint);
		}
	}
}
