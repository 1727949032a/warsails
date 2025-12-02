using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000DA RID: 218
	public sealed class ShipPullingMachineAI : UsableMachineAIBase
	{
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x00075DAA File Offset: 0x00073FAA
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00075DAD File Offset: 0x00073FAD
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00075DB4 File Offset: 0x00073FB4
		private ShipPullingMachine ShipPullingMachine
		{
			get
			{
				return this.UsableMachine as ShipPullingMachine;
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00075DC1 File Offset: 0x00073FC1
		public ShipPullingMachineAI(ShipPullingMachine shipPullingMachine) : base(shipPullingMachine)
		{
		}
	}
}
