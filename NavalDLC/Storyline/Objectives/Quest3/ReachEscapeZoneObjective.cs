using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000057 RID: 87
	internal class ReachEscapeZoneObjective : MissionObjective
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00020157 File Offset: 0x0001E357
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_reach_position_objective";
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0002015E File Offset: 0x0001E35E
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=nGpnbplB}Escape Zone", null);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0002016B File Offset: 0x0001E36B
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=4YtHaWFC}Reach the open seas by avoiding enemy ships.", null);
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00020178 File Offset: 0x0001E378
		internal ReachEscapeZoneObjective(Mission mission, MissionShip ship, Vec3 position) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			base.AddTarget(new ShipObjectiveTarget(ship, ship.ShipOrigin.Name, true));
			List<GameEntity> list = this.CollectCheckpoints();
			if (list != null && list.Count > 0)
			{
				foreach (GameEntity gameEntity in list)
				{
					CheckpointObjectiveTarget checkpointObjectiveTarget = new CheckpointObjectiveTarget(gameEntity);
					base.AddTarget(checkpointObjectiveTarget);
					this._targets.Add(checkpointObjectiveTarget);
				}
				this._targets[0].SetActive(true);
				this._targets[this._targets.Count - 1].SetName(new TextObject("{=nGpnbplB}Escape Zone", null));
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00020264 File Offset: 0x0001E464
		private List<GameEntity> CollectCheckpoints()
		{
			List<GameEntity> list = new List<GameEntity>();
			int num = 1;
			for (;;)
			{
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_escape_objective_" + num.ToString());
				if (gameEntity == null)
				{
					break;
				}
				list.Add(gameEntity);
				num++;
			}
			return list;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000202B4 File Offset: 0x0001E4B4
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (Agent.Main == null || !Agent.Main.IsActive())
			{
				return;
			}
			for (int i = 0; i < this._targets.Count; i++)
			{
				CheckpointObjectiveTarget checkpointObjectiveTarget = this._targets[i];
				if (checkpointObjectiveTarget.IsInside(Agent.Main.Position))
				{
					checkpointObjectiveTarget.SetActive(false);
					for (int j = i - 1; j >= 0; j--)
					{
						this._targets[j].SetActive(false);
					}
					if (i < this._targets.Count - 1)
					{
						this._targets[i + 1].SetActive(true);
					}
				}
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002035C File Offset: 0x0001E55C
		protected override bool IsActivationRequirementsMet()
		{
			return this._controller != null && this._controller.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase3;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00020376 File Offset: 0x0001E576
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x0400029E RID: 670
		private BlockedEstuaryMissionController _controller;

		// Token: 0x0400029F RID: 671
		private List<CheckpointObjectiveTarget> _targets = new List<CheckpointObjectiveTarget>();
	}
}
