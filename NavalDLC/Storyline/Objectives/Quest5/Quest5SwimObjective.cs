using System;
using System.Linq;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004E RID: 78
	public class Quest5SwimObjective : MissionObjective
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001FC26 File Offset: 0x0001DE26
		public override string UniqueId
		{
			get
			{
				return "quest_5_swim_objective";
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001FC2D File Offset: 0x0001DE2D
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=zcQhNQ7i}Reach the prisoner ship", null);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001FC3A File Offset: 0x0001DE3A
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=lXv922C6}Swim with Gunnar to the ship where the captives are held.", null);
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001FC47 File Offset: 0x0001DE47
		public Quest5SwimObjective(Mission mission, Agent targetAgent, MissionShip targetShip) : base(mission)
		{
			this._targetShip = targetShip;
			this._target = new Quest5SwimObjective.SwimObjectiveTarget(targetShip);
			base.AddTarget(this._target);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001FC6F File Offset: 0x0001DE6F
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001FC7A File Offset: 0x0001DE7A
		protected override bool IsCompletionRequirementsMet()
		{
			return this._target != null && this._targetShip.GetIsAgentOnShip(Agent.Main);
		}

		// Token: 0x0400028E RID: 654
		private Quest5SwimObjective.SwimObjectiveTarget _target;

		// Token: 0x0400028F RID: 655
		private MissionShip _targetShip;

		// Token: 0x020001AA RID: 426
		private class SwimObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x060017E3 RID: 6115 RVA: 0x0009EB01 File Offset: 0x0009CD01
			public SwimObjectiveTarget(MissionShip target)
			{
				this._target = target;
			}

			// Token: 0x060017E4 RID: 6116 RVA: 0x0009EB10 File Offset: 0x0009CD10
			public override TextObject GetName()
			{
				return new TextObject("{=4hW7wMrj}Prisoner ship", null);
			}

			// Token: 0x060017E5 RID: 6117 RVA: 0x0009EB20 File Offset: 0x0009CD20
			public override Vec3 GetGlobalPosition()
			{
				return this._target.ClimbingMachines.First<ClimbingMachine>().GameEntity.GlobalPosition + Vec3.Up;
			}

			// Token: 0x060017E6 RID: 6118 RVA: 0x0009EB54 File Offset: 0x0009CD54
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000C29 RID: 3113
			private readonly MissionShip _target;
		}
	}
}
