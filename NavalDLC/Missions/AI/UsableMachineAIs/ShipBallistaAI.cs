using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000D7 RID: 215
	public sealed class ShipBallistaAI : BallistaAI
	{
		// Token: 0x06001056 RID: 4182 RVA: 0x00075CFB File Offset: 0x00073EFB
		public ShipBallistaAI(Ballista ballista) : base(ballista)
		{
			this._isUnderDirectControl = false;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00075D12 File Offset: 0x00073F12
		protected override void UpdateAim(RangedSiegeWeapon rangedSiegeWeapon, float dt)
		{
			if (!this._isUnderDirectControl && this._canAiUpdateAim)
			{
				base.UpdateAim(rangedSiegeWeapon, dt);
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00075D2C File Offset: 0x00073F2C
		public void SetCanAiUpdateAim(bool canAiUpdateAim)
		{
			this._canAiUpdateAim = canAiUpdateAim;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00075D35 File Offset: 0x00073F35
		public void SetIsUnderDirectControl(bool value)
		{
			this._isUnderDirectControl = value;
		}

		// Token: 0x0400094F RID: 2383
		private bool _canAiUpdateAim = true;

		// Token: 0x04000950 RID: 2384
		private bool _isUnderDirectControl;
	}
}
