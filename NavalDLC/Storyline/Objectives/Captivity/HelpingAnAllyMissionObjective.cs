using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000063 RID: 99
	public class HelpingAnAllyMissionObjective : MissionObjective
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x00020D94 File Offset: 0x0001EF94
		public HelpingAnAllyMissionObjective(Mission mission) : base(mission)
		{
			this._name = new TextObject("{=J9ruJTIQ}Protect the Merchants", null);
			this._description = new TextObject("{=u2q4PdaI}Defeat all Sea Hounds before they capture the Vlandian merchantman", null);
			this._cachedProgress = default(MissionObjectiveProgressInfo);
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00020DCB File Offset: 0x0001EFCB
		public override string UniqueId
		{
			get
			{
				return "HelpingAnAllyMissionObjective";
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00020DD2 File Offset: 0x0001EFD2
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00020DDA File Offset: 0x0001EFDA
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00020DE2 File Offset: 0x0001EFE2
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00020DE5 File Offset: 0x0001EFE5
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00020DE8 File Offset: 0x0001EFE8
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002C8 RID: 712
		private readonly TextObject _name;

		// Token: 0x040002C9 RID: 713
		private readonly TextObject _description;

		// Token: 0x040002CA RID: 714
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
