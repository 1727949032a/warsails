using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x0200005F RID: 95
	public class CaptivityDefeatCaptorsObjective : MissionObjective
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x00020920 File Offset: 0x0001EB20
		public CaptivityDefeatCaptorsObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=sHQ5b9fV}Defeat your captors.", null);
			this._targetName = new TextObject("{=F6dUDgg3}Defeat", null);
			this._captivityMissionController = captivityMissionController;
			foreach (Agent agent in this._captivityMissionController.GetCaptorAgents())
			{
				CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget captivityEnemyTarget = new CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget(this._targetName, agent);
				base.AddTarget(captivityEnemyTarget);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x000209C8 File Offset: 0x0001EBC8
		public override string UniqueId
		{
			get
			{
				return "CaptivityDefeatCaptorsObjective";
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000209CF File Offset: 0x0001EBCF
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000209D7 File Offset: 0x0001EBD7
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000209DF File Offset: 0x0001EBDF
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000209E2 File Offset: 0x0001EBE2
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000209FC File Offset: 0x0001EBFC
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00020A04 File Offset: 0x0001EC04
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget> targetsCopy = base.GetTargetsCopy<CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (!targetsCopy[i].Target.IsActive())
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002B5 RID: 693
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002B6 RID: 694
		private readonly TextObject _name;

		// Token: 0x040002B7 RID: 695
		private readonly TextObject _description;

		// Token: 0x040002B8 RID: 696
		private readonly TextObject _targetName;

		// Token: 0x040002B9 RID: 697
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001AC RID: 428
		private class CaptivityEnemyTarget : MissionObjectiveTarget<Agent>
		{
			// Token: 0x060017EB RID: 6123 RVA: 0x0009EB97 File Offset: 0x0009CD97
			public CaptivityEnemyTarget(TextObject name, Agent agent) : base(agent)
			{
				this._name = name;
			}

			// Token: 0x060017EC RID: 6124 RVA: 0x0009EBA7 File Offset: 0x0009CDA7
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.Position + base.Target.Frame.rotation.u * 1.5f;
			}

			// Token: 0x060017ED RID: 6125 RVA: 0x0009EBE5 File Offset: 0x0009CDE5
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x060017EE RID: 6126 RVA: 0x0009EBED File Offset: 0x0009CDED
			public override bool IsActive()
			{
				return base.Target.IsActive();
			}

			// Token: 0x04000C2B RID: 3115
			private readonly TextObject _name;
		}
	}
}
