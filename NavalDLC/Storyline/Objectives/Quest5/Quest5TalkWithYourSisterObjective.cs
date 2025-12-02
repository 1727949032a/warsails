using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004F RID: 79
	public class Quest5TalkWithYourSisterObjective : MissionObjective
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001FC96 File Offset: 0x0001DE96
		public override string UniqueId
		{
			get
			{
				return "quest_5_talk_with_your_sister_objective";
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001FC9D File Offset: 0x0001DE9D
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=btfAQ47G}Find your sister", null);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001FCAA File Offset: 0x0001DEAA
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=VTjKuGYw}Find your sister in the hold of the prisoner ship.", null);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001FCB7 File Offset: 0x0001DEB7
		public Quest5TalkWithYourSisterObjective(Mission mission, Agent sister) : base(mission)
		{
			this._target = new Quest5TalkWithYourSisterObjective.TalkWithYourSisterObjectiveTarget(sister);
			base.AddTarget(this._target);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001FCD8 File Offset: 0x0001DED8
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001FCE3 File Offset: 0x0001DEE3
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x04000290 RID: 656
		private Quest5TalkWithYourSisterObjective.TalkWithYourSisterObjectiveTarget _target;

		// Token: 0x020001AB RID: 427
		private class TalkWithYourSisterObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017E7 RID: 6119 RVA: 0x0009EB57 File Offset: 0x0009CD57
			public TalkWithYourSisterObjectiveTarget(Agent sister)
			{
				this.TargetAgent = sister;
			}

			// Token: 0x060017E8 RID: 6120 RVA: 0x0009EB66 File Offset: 0x0009CD66
			public override TextObject GetName()
			{
				return new TextObject("{=pY5bft0t}Cage for prisoners", null);
			}

			// Token: 0x060017E9 RID: 6121 RVA: 0x0009EB73 File Offset: 0x0009CD73
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetAgent.GetEyeGlobalPosition();
			}

			// Token: 0x060017EA RID: 6122 RVA: 0x0009EB80 File Offset: 0x0009CD80
			public override bool IsActive()
			{
				return this.TargetAgent != null && this.TargetAgent.IsActive();
			}

			// Token: 0x04000C2A RID: 3114
			public readonly Agent TargetAgent;
		}
	}
}
