using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.WoundedBeast
{
	// Token: 0x02000040 RID: 64
	internal class FinishOffConsortsObjective : MissionObjective
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001F302 File Offset: 0x0001D502
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_2_sink_ship_objective";
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001F309 File Offset: 0x0001D509
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=seOnzgCs}Defeat Fahda's consorts", null);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001F316 File Offset: 0x0001D516
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=3lZywscl}Fahda's flagship is going down. Defeat the rest of her fleet.", null);
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001F324 File Offset: 0x0001D524
		public FinishOffConsortsObjective(Mission mission, List<MissionShip> targetShips) : base(mission)
		{
			this._targets = targetShips;
			foreach (MissionShip targetShip in this._targets)
			{
				base.AddTarget(new FinishOffConsortsObjective.ShipObjectiveTarget(targetShip, new TextObject("{=UaWgrVnN}Fahda's Consort", null)));
			}
			this._cachedProgress.RequiredProgressAmount = targetShips.Count;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001F3A8 File Offset: 0x0001D5A8
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001F3B0 File Offset: 0x0001D5B0
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			int num = 0;
			using (List<MissionShip>.Enumerator enumerator = this._targets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Formation.CountOfUnits == 0)
					{
						num++;
					}
				}
			}
			this._cachedProgress.CurrentProgressAmount = num;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001F420 File Offset: 0x0001D620
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001F423 File Offset: 0x0001D623
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x04000278 RID: 632
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x04000279 RID: 633
		private List<MissionShip> _targets;

		// Token: 0x0200019F RID: 415
		private class ShipObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017B8 RID: 6072 RVA: 0x0009E7FA File Offset: 0x0009C9FA
			public ShipObjectiveTarget(MissionShip targetShip, TextObject name)
			{
				this.TargetShip = targetShip;
				this._name = name;
			}

			// Token: 0x060017B9 RID: 6073 RVA: 0x0009E810 File Offset: 0x0009CA10
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetShip.GameEntity.GlobalPosition;
			}

			// Token: 0x060017BA RID: 6074 RVA: 0x0009E830 File Offset: 0x0009CA30
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x060017BB RID: 6075 RVA: 0x0009E838 File Offset: 0x0009CA38
			public override bool IsActive()
			{
				return this.TargetShip != null && !this.TargetShip.IsDisabled && !this.TargetShip.IsSinking && this.TargetShip.Formation.CountOfUnits > 0;
			}

			// Token: 0x04000C1A RID: 3098
			public readonly MissionShip TargetShip;

			// Token: 0x04000C1B RID: 3099
			private readonly TextObject _name;
		}
	}
}
