using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000061 RID: 97
	public class CaptivityFreePrisonersObjective : MissionObjective
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x00020AF4 File Offset: 0x0001ECF4
		public CaptivityFreePrisonersObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=57iHCBz9}Set all prisoners on the ship free.", null);
			this._targetName = new TextObject("{=mx9zqEzQ}Unchain", null);
			this._captivityMissionController = captivityMissionController;
			foreach (AgentBindsMachine agentBindMachine in this._captivityMissionController.GetMarkedAgentBinds())
			{
				CaptivityFreePrisonersObjective.CaptivityPrisonerTarget captivityPrisonerTarget = new CaptivityFreePrisonersObjective.CaptivityPrisonerTarget(this._targetName, agentBindMachine);
				base.AddTarget(captivityPrisonerTarget);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00020B9C File Offset: 0x0001ED9C
		public override string UniqueId
		{
			get
			{
				return "CaptivityFreePrisonersObjective";
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00020BA3 File Offset: 0x0001EDA3
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00020BAB File Offset: 0x0001EDAB
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00020BB3 File Offset: 0x0001EDB3
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00020BB6 File Offset: 0x0001EDB6
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00020BD0 File Offset: 0x0001EDD0
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00020BD8 File Offset: 0x0001EDD8
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivityFreePrisonersObjective.CaptivityPrisonerTarget> targetsCopy = base.GetTargetsCopy<CaptivityFreePrisonersObjective.CaptivityPrisonerTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (!targetsCopy[i].Target.HasCaptive)
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002BE RID: 702
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002BF RID: 703
		private readonly TextObject _name;

		// Token: 0x040002C0 RID: 704
		private readonly TextObject _description;

		// Token: 0x040002C1 RID: 705
		private readonly TextObject _targetName;

		// Token: 0x040002C2 RID: 706
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001AD RID: 429
		private class CaptivityPrisonerTarget : MissionObjectiveTarget<AgentBindsMachine>
		{
			// Token: 0x060017EF RID: 6127 RVA: 0x0009EBFA File Offset: 0x0009CDFA
			public CaptivityPrisonerTarget(TextObject name, AgentBindsMachine agentBindMachine) : base(agentBindMachine)
			{
				this._name = name;
			}

			// Token: 0x060017F0 RID: 6128 RVA: 0x0009EC0C File Offset: 0x0009CE0C
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.GameEntity.GlobalPosition + base.Target.GameEntity.GetGlobalFrame().rotation.u * 1.5f;
			}

			// Token: 0x060017F1 RID: 6129 RVA: 0x0009EC65 File Offset: 0x0009CE65
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x060017F2 RID: 6130 RVA: 0x0009EC6D File Offset: 0x0009CE6D
			public override bool IsActive()
			{
				return base.Target.HasCaptive;
			}

			// Token: 0x04000C2C RID: 3116
			private readonly TextObject _name;
		}
	}
}
