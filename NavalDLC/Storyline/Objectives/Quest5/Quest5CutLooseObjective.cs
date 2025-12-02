using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000045 RID: 69
	public class Quest5CutLooseObjective : MissionObjective
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001F6D7 File Offset: 0x0001D8D7
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_5_cut_loose_objective";
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001F6DE File Offset: 0x0001D8DE
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=1IpNoNL4}Cut Loose", null);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001F6EB File Offset: 0x0001D8EB
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=2cCuu7kv}Cut the prisoner ship loose, so you can sail it to safety.", null);
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001F6F8 File Offset: 0x0001D8F8
		public Quest5CutLooseObjective(Mission mission, List<ShipAttachmentMachine> attachmentMachines, List<ShipAttachmentPointMachine> attachmentPointMachines) : base(mission)
		{
			this._attachmentMachines = attachmentMachines;
			this._attachmentPointMachines = attachmentPointMachines;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null)
				{
					Quest5CutLooseObjective.CutLooseObjectiveTarget cutLooseObjectiveTarget = new Quest5CutLooseObjective.CutLooseObjectiveTarget(shipAttachmentMachine);
					base.AddTarget(cutLooseObjectiveTarget);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					Quest5CutLooseObjective.CutLooseObjectiveTarget cutLooseObjectiveTarget2 = new Quest5CutLooseObjective.CutLooseObjectiveTarget(shipAttachmentPointMachine);
					base.AddTarget(cutLooseObjectiveTarget2);
				}
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001F7C8 File Offset: 0x0001D9C8
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment == null)
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = true;
					}
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment == null)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = true;
					}
				}
			}
			MBReadOnlyList<Quest5CutLooseObjective.CutLooseObjectiveTarget> targetsCopy = base.GetTargetsCopy<Quest5CutLooseObjective.CutLooseObjectiveTarget>();
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			this._cachedProgress.CurrentProgressAmount = targetsCopy.Count((Quest5CutLooseObjective.CutLooseObjectiveTarget t) => t.IsCutLoose());
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001F934 File Offset: 0x0001DB34
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001F93C File Offset: 0x0001DB3C
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001F93F File Offset: 0x0001DB3F
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x04000283 RID: 643
		private readonly List<ShipAttachmentMachine> _attachmentMachines;

		// Token: 0x04000284 RID: 644
		private readonly List<ShipAttachmentPointMachine> _attachmentPointMachines;

		// Token: 0x04000285 RID: 645
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001A5 RID: 421
		private class CutLooseObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017CF RID: 6095 RVA: 0x0009E99B File Offset: 0x0009CB9B
			public CutLooseObjectiveTarget(ShipAttachmentMachine attachmentMachine)
			{
				this._attachmentMachine = attachmentMachine;
			}

			// Token: 0x060017D0 RID: 6096 RVA: 0x0009E9AA File Offset: 0x0009CBAA
			public CutLooseObjectiveTarget(ShipAttachmentPointMachine attachmentPointMachine)
			{
				this._attachmentPointMachine = attachmentPointMachine;
			}

			// Token: 0x060017D1 RID: 6097 RVA: 0x0009E9B9 File Offset: 0x0009CBB9
			public override bool IsActive()
			{
				return !this.IsCutLoose();
			}

			// Token: 0x060017D2 RID: 6098 RVA: 0x0009E9C4 File Offset: 0x0009CBC4
			public bool IsCutLoose()
			{
				if (this._attachmentMachine != null)
				{
					return this._attachmentMachine.CurrentAttachment == null;
				}
				return this._attachmentPointMachine == null || this._attachmentPointMachine.CurrentAttachment == null;
			}

			// Token: 0x060017D3 RID: 6099 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
			public override Vec3 GetGlobalPosition()
			{
				if (this._attachmentMachine != null)
				{
					return this._attachmentMachine.GameEntity.GlobalPosition;
				}
				if (this._attachmentPointMachine != null)
				{
					return this._attachmentPointMachine.GameEntity.GlobalPosition;
				}
				return Vec3.Zero;
			}

			// Token: 0x060017D4 RID: 6100 RVA: 0x0009EA42 File Offset: 0x0009CC42
			public override TextObject GetName()
			{
				return new TextObject("{=Cx5qU2jG}Ties", null);
			}

			// Token: 0x04000C22 RID: 3106
			private readonly ShipAttachmentMachine _attachmentMachine;

			// Token: 0x04000C23 RID: 3107
			private readonly ShipAttachmentPointMachine _attachmentPointMachine;
		}
	}
}
