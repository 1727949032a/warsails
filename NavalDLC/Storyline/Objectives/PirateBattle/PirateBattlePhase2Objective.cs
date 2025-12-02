using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x0200005E RID: 94
	public class PirateBattlePhase2Objective : MissionObjective
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x000208A4 File Offset: 0x0001EAA4
		public PirateBattlePhase2Objective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=0uxtZE36}Defeat the Reinforcements", null);
			this._description = new TextObject("{=rqhEyQ5L}Attack the second Sea Hounds ship with your allies.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x000208F9 File Offset: 0x0001EAF9
		public override string UniqueId
		{
			get
			{
				return "PirateBattlePhase2Objective";
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00020900 File Offset: 0x0001EB00
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00020908 File Offset: 0x0001EB08
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00020910 File Offset: 0x0001EB10
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00020913 File Offset: 0x0001EB13
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00020916 File Offset: 0x0001EB16
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002B1 RID: 689
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002B2 RID: 690
		private readonly TextObject _name;

		// Token: 0x040002B3 RID: 691
		private readonly TextObject _description;

		// Token: 0x040002B4 RID: 692
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
