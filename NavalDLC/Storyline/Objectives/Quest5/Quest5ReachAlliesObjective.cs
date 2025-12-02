using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004C RID: 76
	public class Quest5ReachAlliesObjective : MissionObjective
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001FB48 File Offset: 0x0001DD48
		public override string UniqueId
		{
			get
			{
				return "quest_5_reach_allies_objective";
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001FB4F File Offset: 0x0001DD4F
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=LBNwZ3HS}Keep Watch", null);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=araGPQbp}Keep watch for approaching enemy ships.", null);
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001FB69 File Offset: 0x0001DD69
		public Quest5ReachAlliesObjective(Mission mission, VolumeBox targetVolumeBox) : base(mission)
		{
			this._targetVolumeBox = targetVolumeBox;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001FB79 File Offset: 0x0001DD79
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		protected override bool IsCompletionRequirementsMet()
		{
			return this._targetVolumeBox.IsPointIn(Agent.Main.Position);
		}

		// Token: 0x0400028B RID: 651
		private readonly VolumeBox _targetVolumeBox;
	}
}
