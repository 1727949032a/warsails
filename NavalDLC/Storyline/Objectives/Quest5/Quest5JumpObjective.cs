using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004B RID: 75
	public class Quest5JumpObjective : MissionObjective
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001FAE5 File Offset: 0x0001DCE5
		public override string UniqueId
		{
			get
			{
				return "quest_5_jump_objective";
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001FAEC File Offset: 0x0001DCEC
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=tbHD7j4G}Follow Gunnar into the water", null);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001FAF9 File Offset: 0x0001DCF9
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=bNX3b3Ry}Jump off the ship, following Gunnar into the water.", null);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001FB06 File Offset: 0x0001DD06
		public Quest5JumpObjective(Mission mission, Agent targetAgent) : base(mission)
		{
			this._target = new Quest5JumpObjective.JumpObjectiveTarget(targetAgent);
			base.AddTarget(this._target);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001FB27 File Offset: 0x0001DD27
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001FB32 File Offset: 0x0001DD32
		protected override bool IsCompletionRequirementsMet()
		{
			return this._target != null && Agent.Main.IsInWater();
		}

		// Token: 0x0400028A RID: 650
		private Quest5JumpObjective.JumpObjectiveTarget _target;

		// Token: 0x020001A8 RID: 424
		private class JumpObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017DB RID: 6107 RVA: 0x0009EA87 File Offset: 0x0009CC87
			public JumpObjectiveTarget(Agent target)
			{
				this._target = target;
			}

			// Token: 0x060017DC RID: 6108 RVA: 0x0009EA96 File Offset: 0x0009CC96
			public override TextObject GetName()
			{
				return this._target.Character.Name;
			}

			// Token: 0x060017DD RID: 6109 RVA: 0x0009EAA8 File Offset: 0x0009CCA8
			public override Vec3 GetGlobalPosition()
			{
				return this._target.Position + Vec3.Up * 2f;
			}

			// Token: 0x060017DE RID: 6110 RVA: 0x0009EAC9 File Offset: 0x0009CCC9
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000C28 RID: 3112
			private readonly Agent _target;
		}
	}
}
