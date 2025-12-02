using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000048 RID: 72
	public class Quest5DefeatPurigsShipObjective : MissionObjective
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001FA0C File Offset: 0x0001DC0C
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_purigs_ship_objective";
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0001FA13 File Offset: 0x0001DC13
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=CedcuMUS}Defeat Purig's crew", null);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001FA20 File Offset: 0x0001DC20
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=YDPv1Nsm}Board Purig's ship and defeat his crew.", null);
			}
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001FA2D File Offset: 0x0001DC2D
		public Quest5DefeatPurigsShipObjective(Mission mission, List<Agent> purigShipAgents) : base(mission)
		{
			this._purigShipAgents = purigShipAgents;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001FA3D File Offset: 0x0001DC3D
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001FA40 File Offset: 0x0001DC40
		protected override bool IsCompletionRequirementsMet()
		{
			if (!Extensions.IsEmpty<Agent>(this._purigShipAgents))
			{
				return !this._purigShipAgents.Any((Agent a) => a.IsActive());
			}
			return true;
		}

		// Token: 0x04000288 RID: 648
		private readonly List<Agent> _purigShipAgents;
	}
}
