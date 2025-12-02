using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000055 RID: 85
	internal class BurnShipObjective : MissionObjective
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001FFC0 File Offset: 0x0001E1C0
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_burn_ship_objective";
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001FFC7 File Offset: 0x0001E1C7
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=Ry0xZCO2}Ram Enemy Ship", null);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001FFD4 File Offset: 0x0001E1D4
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=BHR7DWsG}Destroy the enemy ship by ramming it with your fireship.", null);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001FFE1 File Offset: 0x0001E1E1
		internal BurnShipObjective(Mission mission, MissionShip targetShip) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			this._targetShip = targetShip;
			base.AddTarget(new ShipObjectiveTarget(this._targetShip, new TextObject("{=EBLRhSsY}Target Ship", null), false));
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002001F File Offset: 0x0001E21F
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetShip != null;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002002A File Offset: 0x0001E22A
		protected override bool IsCompletionRequirementsMet()
		{
			return this._controller.ShipsCollided;
		}

		// Token: 0x04000297 RID: 663
		private BlockedEstuaryMissionController _controller;

		// Token: 0x04000298 RID: 664
		private MissionShip _targetShip;
	}
}
