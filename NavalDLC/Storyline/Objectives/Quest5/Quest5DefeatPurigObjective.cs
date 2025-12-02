using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000047 RID: 71
	public class Quest5DefeatPurigObjective : MissionObjective
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001F9B6 File Offset: 0x0001DBB6
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_purig_objective";
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0001F9BD File Offset: 0x0001DBBD
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=lJ5BA3k4}Defeat Purig - Duel", null);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001F9CA File Offset: 0x0001DBCA
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=oNBSZp8H}Defeat Purig in a duel.", null);
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001F9D7 File Offset: 0x0001DBD7
		public Quest5DefeatPurigObjective(Mission mission, Agent purigAgent) : base(mission)
		{
			this._purigAgent = purigAgent;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001F9E7 File Offset: 0x0001DBE7
		protected override bool IsActivationRequirementsMet()
		{
			return this._purigAgent != null;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001F9F2 File Offset: 0x0001DBF2
		protected override bool IsCompletionRequirementsMet()
		{
			return this._purigAgent == null || !this._purigAgent.IsActive();
		}

		// Token: 0x04000287 RID: 647
		private readonly Agent _purigAgent;
	}
}
