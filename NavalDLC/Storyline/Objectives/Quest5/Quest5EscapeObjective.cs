using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000049 RID: 73
	public class Quest5EscapeObjective : MissionObjective
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001FA7E File Offset: 0x0001DC7E
		public override string UniqueId
		{
			get
			{
				return "quest_5_escape_objective";
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001FA85 File Offset: 0x0001DC85
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=BkIpqqTD}Hold Off Sea Hounds", null);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001FA92 File Offset: 0x0001DC92
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=ZTiHqbi9}Fight off any Sea Hound pursuers until Gunnar can steer the ship to safety.", null);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001FA9F File Offset: 0x0001DC9F
		public Quest5EscapeObjective(Mission mission, TextObject description) : base(mission)
		{
			this._description = description;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001FAAF File Offset: 0x0001DCAF
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001FAB2 File Offset: 0x0001DCB2
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x04000289 RID: 649
		private readonly TextObject _description;
	}
}
