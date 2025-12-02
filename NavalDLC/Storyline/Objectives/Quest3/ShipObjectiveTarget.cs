using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005A RID: 90
	internal class ShipObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x00020601 File Offset: 0x0001E801
		internal ShipObjectiveTarget(MissionShip ship, TextObject name, bool showController = false)
		{
			this._ship = ship;
			this._name = name;
			this._showController = showController;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00020620 File Offset: 0x0001E820
		public override Vec3 GetGlobalPosition()
		{
			if (this._showController)
			{
				return this._ship.ShipControllerMachine.GameEntity.GlobalPosition + Vec3.Up;
			}
			return this._ship.GameEntity.GlobalPosition + Vec3.Up * 3f;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0002067F File Offset: 0x0001E87F
		public override TextObject GetName()
		{
			return this._name;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00020687 File Offset: 0x0001E887
		public override bool IsActive()
		{
			return this._ship != null && !this._ship.IsDisabled && (!this._showController || !this._ship.IsPlayerControlled);
		}

		// Token: 0x040002A5 RID: 677
		private readonly MissionShip _ship;

		// Token: 0x040002A6 RID: 678
		private readonly TextObject _name;

		// Token: 0x040002A7 RID: 679
		private readonly bool _showController;
	}
}
