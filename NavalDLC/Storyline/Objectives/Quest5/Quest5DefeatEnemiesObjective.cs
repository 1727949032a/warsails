using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000046 RID: 70
	public class Quest5DefeatEnemiesObjective : MissionObjective
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001F959 File Offset: 0x0001DB59
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_enemies_objective";
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001F960 File Offset: 0x0001DB60
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=camyYPvf}Defeat the Sea Hound fleet", null);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001F96D File Offset: 0x0001DB6D
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=fgshYPOw}Lead your fleet into battle and defeat your foes.", null);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001F97A File Offset: 0x0001DB7A
		public Quest5DefeatEnemiesObjective(Mission mission, int phase3TotalEnemyCount) : base(mission)
		{
			this._phase3TotalEnemyCount = phase3TotalEnemyCount;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001F98A File Offset: 0x0001DB8A
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001F98D File Offset: 0x0001DB8D
		protected override bool IsCompletionRequirementsMet()
		{
			return (float)Mission.Current.PlayerEnemyTeam.ActiveAgents.Count <= (float)this._phase3TotalEnemyCount * 0.01f;
		}

		// Token: 0x04000286 RID: 646
		private readonly int _phase3TotalEnemyCount;
	}
}
