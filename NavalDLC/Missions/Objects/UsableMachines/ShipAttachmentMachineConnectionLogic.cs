using System;
using TaleWorlds.Engine;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000AD RID: 173
	public class ShipAttachmentMachineConnectionLogic : ScriptComponentBehavior
	{
		// Token: 0x06000CC7 RID: 3271 RVA: 0x0006352C File Offset: 0x0006172C
		private void FillAttachmentMachinesList()
		{
			this._ownerShip = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00063555 File Offset: 0x00061755
		protected override void OnInit()
		{
			base.OnInit();
			this.FillAttachmentMachinesList();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00063563 File Offset: 0x00061763
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00063568 File Offset: 0x00061768
		protected override void OnTick(float dt)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling && shipAttachmentMachine.CurrentAttachment.ShouldLookForBetterConnections())
				{
					ShipAttachmentPointMachine attachmentTarget = shipAttachmentMachine.CurrentAttachment.AttachmentTarget;
					MissionShip ownerShip = attachmentTarget.OwnerShip;
					float num = ShipAttachmentMachine.ComputePotentialAttachmentValue(shipAttachmentMachine, attachmentTarget, false, false, true) * 1.2f;
					ShipAttachmentPointMachine shipAttachmentPointMachine = null;
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip.AttachmentPointMachines)
					{
						if (attachmentTarget != shipAttachmentPointMachine2 && shipAttachmentPointMachine2.CurrentAttachment == null)
						{
							ShipAttachmentMachine linkedAttachmentMachine = shipAttachmentPointMachine2.LinkedAttachmentMachine;
							if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
							{
								float num2 = ShipAttachmentMachine.ComputePotentialAttachmentValue(shipAttachmentMachine, attachmentTarget, true, true, false);
								if (num2 > num)
								{
									num = num2;
									shipAttachmentPointMachine = shipAttachmentPointMachine2;
								}
							}
						}
					}
					if (shipAttachmentPointMachine != null)
					{
						shipAttachmentMachine.CurrentAttachment.Destroy();
						shipAttachmentMachine.ConnectWithAttachmentPointMachine(shipAttachmentPointMachine, false, false);
					}
				}
			}
		}

		// Token: 0x04000808 RID: 2056
		private MissionShip _ownerShip;
	}
}
