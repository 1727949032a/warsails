using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000050 RID: 80
	public class BoardFloatingFortressObjective : MissionObjective
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001FCE6 File Offset: 0x0001DEE6
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_board_floating_fortress_objective";
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0001FCED File Offset: 0x0001DEED
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=UcZmBaYV}Storm the Floating Fortress", null);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001FCFA File Offset: 0x0001DEFA
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=wCiAvXU6}Lead your fleet in to board Crusas’ lashed-together ships", null);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001FD07 File Offset: 0x0001DF07
		public BoardFloatingFortressObjective(Mission mission, MissionShip playerShip, MBList<MissionShip> enemyShips) : base(mission)
		{
			this._playerShip = playerShip;
			this._enemyShips = enemyShips;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001FD1E File Offset: 0x0001DF1E
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001FD24 File Offset: 0x0001DF24
		protected override bool IsCompletionRequirementsMet()
		{
			foreach (MissionShip item in this._playerShip.GetConnectedShips())
			{
				if (this._enemyShips.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000291 RID: 657
		private readonly MissionShip _playerShip;

		// Token: 0x04000292 RID: 658
		private readonly MBList<MissionShip> _enemyShips;
	}
}
