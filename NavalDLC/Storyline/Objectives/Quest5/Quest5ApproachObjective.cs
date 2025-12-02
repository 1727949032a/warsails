using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000042 RID: 66
	public class Quest5ApproachObjective : MissionObjective
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001F4B5 File Offset: 0x0001D6B5
		public override string UniqueId
		{
			get
			{
				return "quest_5_approach_objective";
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0001F4BC File Offset: 0x0001D6BC
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=s8t5kclT}Approach the meeting zone", null);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0001F4C9 File Offset: 0x0001D6C9
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=EmIS3tfC}Sail to within hailing distance of the Sea Hound ship.", null);
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001F4D6 File Offset: 0x0001D6D6
		public Quest5ApproachObjective(Mission mission, MissionShip playerShip, MatrixFrame approachTargetFrame, float completionDistance) : base(mission)
		{
			this._playerShip = playerShip;
			this._completionDistance = completionDistance;
			this._target = new Quest5ApproachObjective.ApproachObjectiveTarget(approachTargetFrame);
			base.AddTarget(this._target);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001F506 File Offset: 0x0001D706
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001F514 File Offset: 0x0001D714
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._target != null)
			{
				Vec3 origin = this._target.ApproachTargetFrame.origin;
				return origin.Distance(this._playerShip.GameEntity.GetGlobalFrame().origin) <= this._completionDistance;
			}
			return false;
		}

		// Token: 0x0400027C RID: 636
		private readonly MissionShip _playerShip;

		// Token: 0x0400027D RID: 637
		private readonly float _completionDistance;

		// Token: 0x0400027E RID: 638
		private Quest5ApproachObjective.ApproachObjectiveTarget _target;

		// Token: 0x020001A1 RID: 417
		private class ApproachObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017C0 RID: 6080 RVA: 0x0009E8CA File Offset: 0x0009CACA
			public ApproachObjectiveTarget(MatrixFrame approachTargetFrame)
			{
				this.ApproachTargetFrame = approachTargetFrame;
			}

			// Token: 0x060017C1 RID: 6081 RVA: 0x0009E8D9 File Offset: 0x0009CAD9
			public override TextObject GetName()
			{
				return new TextObject("{=9pyEoT2i}Hailing point", null);
			}

			// Token: 0x060017C2 RID: 6082 RVA: 0x0009E8E6 File Offset: 0x0009CAE6
			public override Vec3 GetGlobalPosition()
			{
				return this.ApproachTargetFrame.origin;
			}

			// Token: 0x060017C3 RID: 6083 RVA: 0x0009E8F3 File Offset: 0x0009CAF3
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000C1E RID: 3102
			public readonly MatrixFrame ApproachTargetFrame;
		}
	}
}
