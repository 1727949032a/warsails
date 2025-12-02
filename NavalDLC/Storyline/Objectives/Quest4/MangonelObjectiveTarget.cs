using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000053 RID: 83
	public class MangonelObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x0001FEDF File Offset: 0x0001E0DF
		public MangonelObjectiveTarget(ShipMangonel shipMangonel)
		{
			this._shipMangonel = shipMangonel;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001FEF0 File Offset: 0x0001E0F0
		public override bool IsActive()
		{
			ShipMangonel shipMangonel = this._shipMangonel;
			if (shipMangonel == null)
			{
				return false;
			}
			DestructableComponent destructionComponent = shipMangonel.DestructionComponent;
			bool? flag = (destructionComponent != null) ? new bool?(destructionComponent.IsDestroyed) : null;
			bool flag2 = false;
			return flag.GetValueOrDefault() == flag2 & flag != null;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001FF3C File Offset: 0x0001E13C
		public override TextObject GetName()
		{
			return new TextObject("{=NbpcDXtJ}Mangonel", null);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001FF4C File Offset: 0x0001E14C
		public override Vec3 GetGlobalPosition()
		{
			return this._shipMangonel.GameEntity.GlobalPosition + Vec3.Up * 7f;
		}

		// Token: 0x04000295 RID: 661
		private readonly ShipMangonel _shipMangonel;
	}
}
