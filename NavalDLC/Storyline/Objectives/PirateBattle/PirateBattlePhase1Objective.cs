using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x0200005D RID: 93
	public class PirateBattlePhase1Objective : MissionObjective
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00020820 File Offset: 0x0001EA20
		public PirateBattlePhase1Objective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=wKBtraSp}Defeat the Sea Hounds", null);
			this._description = new TextObject("{=uPJWFjM8}Board the enemy ship and defeat their troops.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00020875 File Offset: 0x0001EA75
		public override string UniqueId
		{
			get
			{
				return "PirateBattlePhase1Objective";
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0002087C File Offset: 0x0001EA7C
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00020884 File Offset: 0x0001EA84
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0002088C File Offset: 0x0001EA8C
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0002088F File Offset: 0x0001EA8F
		protected override bool IsCompletionRequirementsMet()
		{
			return this._missionController.IsFirstShipCleared;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002089C File Offset: 0x0001EA9C
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002AD RID: 685
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002AE RID: 686
		private readonly TextObject _name;

		// Token: 0x040002AF RID: 687
		private readonly TextObject _description;

		// Token: 0x040002B0 RID: 688
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
