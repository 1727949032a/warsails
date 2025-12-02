using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004A RID: 74
	public class Quest5GunnarUsesShipObjective : MissionObjective
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001FAB5 File Offset: 0x0001DCB5
		public override string UniqueId
		{
			get
			{
				return "quest_5_gunnar_uses_ship_objective";
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001FABC File Offset: 0x0001DCBC
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=LBNwZ3HS}Keep Watch", null);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001FAC9 File Offset: 0x0001DCC9
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=araGPQbp}Keep watch for approaching enemy ships.", null);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001FAD6 File Offset: 0x0001DCD6
		public Quest5GunnarUsesShipObjective(Mission mission) : base(mission)
		{
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001FADF File Offset: 0x0001DCDF
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001FAE2 File Offset: 0x0001DCE2
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}
	}
}
