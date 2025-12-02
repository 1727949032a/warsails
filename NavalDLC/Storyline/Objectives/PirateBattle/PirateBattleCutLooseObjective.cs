using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x0200005C RID: 92
	public class PirateBattleCutLooseObjective : MissionObjective
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x0002079C File Offset: 0x0001E99C
		public PirateBattleCutLooseObjective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=KVmdmC4B}Cut Ships Loose", null);
			this._description = new TextObject("{=Sx9IRFbl}Sever the ties between your ships.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000207F1 File Offset: 0x0001E9F1
		public override string UniqueId
		{
			get
			{
				return "PirateBattleCutLooseObjective";
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x000207F8 File Offset: 0x0001E9F8
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00020800 File Offset: 0x0001EA00
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00020808 File Offset: 0x0001EA08
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0002080B File Offset: 0x0001EA0B
		protected override bool IsCompletionRequirementsMet()
		{
			return this._missionController.HaveAllyShipsBeenCutLoose();
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00020818 File Offset: 0x0001EA18
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002A9 RID: 681
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002AA RID: 682
		private readonly TextObject _name;

		// Token: 0x040002AB RID: 683
		private readonly TextObject _description;

		// Token: 0x040002AC RID: 684
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
