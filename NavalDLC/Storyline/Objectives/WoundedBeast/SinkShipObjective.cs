using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.WoundedBeast
{
	// Token: 0x02000041 RID: 65
	internal class SinkShipObjective : MissionObjective
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001F426 File Offset: 0x0001D626
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_2_sink_ship_objective";
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0001F42D File Offset: 0x0001D62D
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=VMVbnNau}Sink Fahda's Flagship", null);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001F43A File Offset: 0x0001D63A
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=rlEJ3pC8}Fahda's flagship was crippled by the storm. Ram it until it sinks!", null);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001F447 File Offset: 0x0001D647
		public SinkShipObjective(Mission mission, MissionShip targetShip) : base(mission)
		{
			this._targetShip = targetShip;
			this._sinkShipObjectiveTarget = new SinkShipObjective.SinkShipObjectiveTarget(this._targetShip, new TextObject("{=gCWSOyLJ}Fahda's Ship", null));
			base.AddTarget(this._sinkShipObjectiveTarget);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001F47F File Offset: 0x0001D67F
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetShip != null;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001F48A File Offset: 0x0001D68A
		protected override bool IsCompletionRequirementsMet()
		{
			return this._targetShip != null && (this._targetShip.HitPoints <= 0f || this._targetShip.IsSinking);
		}

		// Token: 0x0400027A RID: 634
		private readonly MissionShip _targetShip;

		// Token: 0x0400027B RID: 635
		private SinkShipObjective.SinkShipObjectiveTarget _sinkShipObjectiveTarget;

		// Token: 0x020001A0 RID: 416
		private class SinkShipObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017BC RID: 6076 RVA: 0x0009E871 File Offset: 0x0009CA71
			public SinkShipObjectiveTarget(MissionShip targetShip, TextObject name)
			{
				this.TargetShip = targetShip;
				this._name = name;
			}

			// Token: 0x060017BD RID: 6077 RVA: 0x0009E888 File Offset: 0x0009CA88
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetShip.GameEntity.GlobalPosition;
			}

			// Token: 0x060017BE RID: 6078 RVA: 0x0009E8A8 File Offset: 0x0009CAA8
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x060017BF RID: 6079 RVA: 0x0009E8B0 File Offset: 0x0009CAB0
			public override bool IsActive()
			{
				return this.TargetShip != null && !this.TargetShip.IsSinking;
			}

			// Token: 0x04000C1C RID: 3100
			public readonly MissionShip TargetShip;

			// Token: 0x04000C1D RID: 3101
			private readonly TextObject _name;
		}
	}
}
