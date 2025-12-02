using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000051 RID: 81
	public class DefeatTheEnemyCrewObjective : MissionObjective
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001FD8C File Offset: 0x0001DF8C
		public DefeatTheEnemyCrewObjective(Mission mission) : base(mission)
		{
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001FD95 File Offset: 0x0001DF95
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_defeat_the_enemy_crew_objective";
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001FD9C File Offset: 0x0001DF9C
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=7OeuYDQS}Defeat the Enemy Crew", null);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001FDA9 File Offset: 0x0001DFA9
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=aImP2qRA}Defeat Crusas’ men in the battle aboard the floating fortress", null);
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001FDB6 File Offset: 0x0001DFB6
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001FDB9 File Offset: 0x0001DFB9
		protected override bool IsCompletionRequirementsMet()
		{
			return base.Mission.PlayerEnemyTeam.ActiveAgents.Count == 0;
		}
	}
}
