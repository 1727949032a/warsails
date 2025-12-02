using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000062 RID: 98
	public class CaptivitySaveTheCrewmenObjective : MissionObjective
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x00020C44 File Offset: 0x0001EE44
		public CaptivitySaveTheCrewmenObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=tvGCC1BF}Save the Crewmen", null);
			this._description = new TextObject("{=Ed0TIDfv}Steer the ship to save the crewmen in the water.", null);
			this._targetName = new TextObject("{=i0ELqRca}Rescue", null);
			this._captivityMissionController = captivityMissionController;
			foreach (Agent agent in this._captivityMissionController.GetScatteredCrewmen())
			{
				CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget captivityCrewmenTarget = new CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget(this._targetName, agent);
				base.AddTarget(captivityCrewmenTarget);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00020CEC File Offset: 0x0001EEEC
		public override string UniqueId
		{
			get
			{
				return "CaptivitySaveTheCrewmenObjective";
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00020CF3 File Offset: 0x0001EEF3
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00020CFB File Offset: 0x0001EEFB
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00020D03 File Offset: 0x0001EF03
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00020D06 File Offset: 0x0001EF06
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00020D20 File Offset: 0x0001EF20
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00020D28 File Offset: 0x0001EF28
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget> targetsCopy = base.GetTargetsCopy<CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (targetsCopy[i].Target.IsOnLand())
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002C3 RID: 707
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002C4 RID: 708
		private readonly TextObject _name;

		// Token: 0x040002C5 RID: 709
		private readonly TextObject _description;

		// Token: 0x040002C6 RID: 710
		private readonly TextObject _targetName;

		// Token: 0x040002C7 RID: 711
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001AE RID: 430
		private class CaptivityCrewmenTarget : MissionObjectiveTarget<Agent>
		{
			// Token: 0x060017F3 RID: 6131 RVA: 0x0009EC7A File Offset: 0x0009CE7A
			public CaptivityCrewmenTarget(TextObject name, Agent agent) : base(agent)
			{
				this._name = name;
			}

			// Token: 0x060017F4 RID: 6132 RVA: 0x0009EC8A File Offset: 0x0009CE8A
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.Position + base.Target.Frame.rotation.u * 1.5f;
			}

			// Token: 0x060017F5 RID: 6133 RVA: 0x0009ECC8 File Offset: 0x0009CEC8
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x060017F6 RID: 6134 RVA: 0x0009ECD0 File Offset: 0x0009CED0
			public override bool IsActive()
			{
				return !base.Target.IsOnLand();
			}

			// Token: 0x04000C2D RID: 3117
			private readonly TextObject _name;
		}
	}
}
