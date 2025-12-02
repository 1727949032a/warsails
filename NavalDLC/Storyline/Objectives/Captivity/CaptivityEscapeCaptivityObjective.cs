using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000060 RID: 96
	public class CaptivityEscapeCaptivityObjective : MissionObjective
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x00020A70 File Offset: 0x0001EC70
		public CaptivityEscapeCaptivityObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=3Tvyyz7p}Unchain yourself from the oar bench.", null);
			this._captivityMissionController = captivityMissionController;
			this._cachedProgress.RequiredProgressAmount = 0;
			this._cachedProgress.CurrentProgressAmount = 0;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00020AC5 File Offset: 0x0001ECC5
		public override string UniqueId
		{
			get
			{
				return "CaptivityEscapeCaptivityObjective";
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00020ACC File Offset: 0x0001ECCC
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00020AD4 File Offset: 0x0001ECD4
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00020ADC File Offset: 0x0001ECDC
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00020ADF File Offset: 0x0001ECDF
		protected override bool IsCompletionRequirementsMet()
		{
			return this._captivityMissionController.IsPlayerFree;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00020AEC File Offset: 0x0001ECEC
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002BA RID: 698
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002BB RID: 699
		private readonly TextObject _name;

		// Token: 0x040002BC RID: 700
		private readonly TextObject _description;

		// Token: 0x040002BD RID: 701
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
