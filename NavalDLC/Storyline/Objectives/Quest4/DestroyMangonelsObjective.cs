using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000052 RID: 82
	public class DestroyMangonelsObjective : MissionObjective
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001FDD3 File Offset: 0x0001DFD3
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_destroy_targets_objective";
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001FDDA File Offset: 0x0001DFDA
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=ZpuppygP}Destroy the Mangonels", null);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001FDE7 File Offset: 0x0001DFE7
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=OrI07kdd}Steer the Wasp and destroy the mangonels with your ballista without getting hit yourself", null);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001FDF4 File Offset: 0x0001DFF4
		public DestroyMangonelsObjective(Mission mission, MBList<ShipMangonel> targets) : base(mission)
		{
			this._initialTargets = targets.Count;
			this._remainingTargets = targets.Count;
			foreach (ShipMangonel shipMangonel in targets)
			{
				base.AddTarget(new MangonelObjectiveTarget(shipMangonel));
				shipMangonel.DestructionComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnMangonelDestroyed);
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001FE80 File Offset: 0x0001E080
		private void OnMangonelDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			this._remainingTargets--;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001FE90 File Offset: 0x0001E090
		protected override bool IsActivationRequirementsMet()
		{
			return this._remainingTargets > 0;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001FE9B File Offset: 0x0001E09B
		protected override bool IsCompletionRequirementsMet()
		{
			return this._remainingTargets == 0;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			MissionObjectiveProgressInfo result = default(MissionObjectiveProgressInfo);
			result.CurrentProgressAmount = this._initialTargets - this._remainingTargets;
			result.RequiredProgressAmount = this._initialTargets;
			return result;
		}

		// Token: 0x04000293 RID: 659
		private readonly int _initialTargets;

		// Token: 0x04000294 RID: 660
		private int _remainingTargets;
	}
}
