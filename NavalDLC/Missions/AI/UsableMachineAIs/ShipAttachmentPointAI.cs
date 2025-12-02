using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000D6 RID: 214
	public sealed class ShipAttachmentPointAI : UsableMachineAIBase
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00075CE8 File Offset: 0x00073EE8
		public override bool HasActionCompleted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00075CEB File Offset: 0x00073EEB
		protected override MovementOrder NextOrder
		{
			get
			{
				return MovementOrder.MovementOrderCharge;
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00075CF2 File Offset: 0x00073EF2
		public ShipAttachmentPointAI(ShipAttachmentPointMachine shipAttachmentPointMachine) : base(shipAttachmentPointMachine)
		{
		}
	}
}
