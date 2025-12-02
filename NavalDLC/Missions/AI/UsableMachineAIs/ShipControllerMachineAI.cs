using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000D8 RID: 216
	public sealed class ShipControllerMachineAI : UsableMachineAIBase
	{
		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00075D3E File Offset: 0x00073F3E
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00075D41 File Offset: 0x00073F41
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00075D48 File Offset: 0x00073F48
		private ShipControllerMachine ShipControllerMachine
		{
			get
			{
				return this.UsableMachine as ShipControllerMachine;
			}
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00075D55 File Offset: 0x00073F55
		public ShipControllerMachineAI(ShipControllerMachine shipControllerMachine) : base(shipControllerMachine)
		{
		}
	}
}
