using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B5 RID: 181
	public class ShipShieldComponent : DestructableComponent
	{
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0006654B File Offset: 0x0006474B
		public override bool IsFocusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0006654E File Offset: 0x0006474E
		private ShipShieldComponent()
		{
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00066561 File Offset: 0x00064761
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00066578 File Offset: 0x00064778
		public void RegisterRampEntityDisablingShield(GameEntity connectionEntity)
		{
			if (this._disablingConnectionEntities.Count == 0)
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
			}
			this._disablingConnectionEntities.Add(connectionEntity);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000665B0 File Offset: 0x000647B0
		public void DeregisterRampEntityDisablingShield(GameEntity connectionEntity)
		{
			if (this._disablingConnectionEntities.Remove(connectionEntity) && this._disablingConnectionEntities.Count == 0)
			{
				base.GameEntity.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x04000855 RID: 2133
		private List<GameEntity> _disablingConnectionEntities = new List<GameEntity>();
	}
}
