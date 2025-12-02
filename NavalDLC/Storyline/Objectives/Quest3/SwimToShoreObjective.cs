using System;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005B RID: 91
	internal class SwimToShoreObjective : MissionObjective
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x000206B8 File Offset: 0x0001E8B8
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_reach_horses_objective";
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x000206BF File Offset: 0x0001E8BF
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=h8HcPYjn}Swim to shore", null);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000206CC File Offset: 0x0001E8CC
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=dBQj9VSX}Swim to shore and reach your horses.", null);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000206DC File Offset: 0x0001E8DC
		internal SwimToShoreObjective(Mission mission, Agent gangradir) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			foreach (Agent agent in base.Mission.AllAgents)
			{
				if (agent.IsActive() && agent.IsMount)
				{
					base.AddTarget(new AgentObjectiveTarget(agent));
				}
			}
			if (gangradir != null && gangradir.IsActive())
			{
				base.AddTarget(new AgentObjectiveTarget(gangradir));
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00020778 File Offset: 0x0001E978
		protected override bool IsActivationRequirementsMet()
		{
			return this._controller.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00020788 File Offset: 0x0001E988
		protected override bool IsCompletionRequirementsMet()
		{
			return this._controller.CurrentPhase != BlockedEstuaryMissionController.BattlePhase.Phase2;
		}

		// Token: 0x040002A8 RID: 680
		private BlockedEstuaryMissionController _controller;
	}
}
