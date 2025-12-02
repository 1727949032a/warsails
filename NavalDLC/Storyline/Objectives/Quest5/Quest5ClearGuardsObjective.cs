using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000044 RID: 68
	public class Quest5ClearGuardsObjective : MissionObjective
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001F5FA File Offset: 0x0001D7FA
		public override string UniqueId
		{
			get
			{
				return "quest_5_clear_guards_objective";
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001F601 File Offset: 0x0001D801
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=qc5Ymr0P}Take out the guards", null);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0001F60E File Offset: 0x0001D80E
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=12lWaxfF}Take out the guards as stealthily as possible.", null);
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001F61B File Offset: 0x0001D81B
		public Quest5ClearGuardsObjective(Mission mission, List<Agent> stealthAgents) : base(mission)
		{
			this._stealthAgents = stealthAgents;
			this._requiredProgressAmount = this._stealthAgents.Count;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001F63C File Offset: 0x0001D83C
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			MissionObjectiveProgressInfo result = default(MissionObjectiveProgressInfo);
			result.CurrentProgressAmount = this._requiredProgressAmount - this._stealthAgents.Count;
			result.RequiredProgressAmount = this._requiredProgressAmount;
			return result;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001F678 File Offset: 0x0001D878
		protected override bool IsActivationRequirementsMet()
		{
			return this._stealthAgents != null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001F684 File Offset: 0x0001D884
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._stealthAgents == null)
			{
				return false;
			}
			if (!Extensions.IsEmpty<Agent>(this._stealthAgents))
			{
				return !LinQuick.AnyQ<Agent>(this._stealthAgents, (Agent a) => a.IsActive());
			}
			return true;
		}

		// Token: 0x04000281 RID: 641
		private readonly List<Agent> _stealthAgents;

		// Token: 0x04000282 RID: 642
		private readonly int _requiredProgressAmount;

		// Token: 0x020001A3 RID: 419
		private class ClearGuardObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017C8 RID: 6088 RVA: 0x0009E92B File Offset: 0x0009CB2B
			public ClearGuardObjectiveTarget(Agent target)
			{
				this._target = target;
			}

			// Token: 0x060017C9 RID: 6089 RVA: 0x0009E93A File Offset: 0x0009CB3A
			public override TextObject GetName()
			{
				return new TextObject("{=1sJcKkVP}Guard", null);
			}

			// Token: 0x060017CA RID: 6090 RVA: 0x0009E947 File Offset: 0x0009CB47
			public override Vec3 GetGlobalPosition()
			{
				return this._target.Position + Vec3.Up * 2f;
			}

			// Token: 0x060017CB RID: 6091 RVA: 0x0009E968 File Offset: 0x0009CB68
			public override bool IsActive()
			{
				return this._target != null && this._target.IsActive();
			}

			// Token: 0x04000C1F RID: 3103
			private readonly Agent _target;
		}
	}
}
