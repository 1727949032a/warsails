using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000059 RID: 89
	internal class ReachShipObjective : MissionObjective
	{
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x000203B6 File Offset: 0x0001E5B6
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_reach_ship_objective";
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x000203BD File Offset: 0x0001E5BD
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=4mQj5K5L}Reach the ship", null);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x000203CA File Offset: 0x0001E5CA
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=fE1Atxa5}Get to the Sturgian ship. There may be enemies nearby.", null);
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000203D8 File Offset: 0x0001E5D8
		internal ReachShipObjective(Mission mission, Agent gangradir, MissionShip ship) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			this._playerShip = ship;
			if (gangradir != null && gangradir.IsActive())
			{
				base.AddTarget(new AgentObjectiveTarget(gangradir));
			}
			List<GameEntity> list = this.CollectCheckpoints();
			if (list != null && list.Count > 0)
			{
				foreach (GameEntity gameEntity in list)
				{
					CheckpointObjectiveTarget checkpointObjectiveTarget = new CheckpointObjectiveTarget(gameEntity);
					base.AddTarget(checkpointObjectiveTarget);
					this._targets.Add(checkpointObjectiveTarget);
				}
				if (this._playerShip != null)
				{
					CheckpointObjectiveTarget checkpointObjectiveTarget2 = new CheckpointObjectiveTarget(GameEntity.CreateFromWeakEntity(this._playerShip.GameEntity));
					checkpointObjectiveTarget2.SetName(this._playerShip.ShipOrigin.Name);
					this._targets.Add(checkpointObjectiveTarget2);
					base.AddTarget(checkpointObjectiveTarget2);
				}
				this._targets[0].SetActive(true);
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000204EC File Offset: 0x0001E6EC
		private List<GameEntity> CollectCheckpoints()
		{
			List<GameEntity> list = new List<GameEntity>();
			int num = 1;
			for (;;)
			{
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_horse_objective_" + num.ToString());
				if (gameEntity == null)
				{
					break;
				}
				list.Add(gameEntity);
				num++;
			}
			return list;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0002053C File Offset: 0x0001E73C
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

		// Token: 0x06000577 RID: 1399 RVA: 0x000205E4 File Offset: 0x0001E7E4
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000205E7 File Offset: 0x0001E7E7
		protected override bool IsCompletionRequirementsMet()
		{
			return this._controller != null && this._controller.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase3;
		}

		// Token: 0x040002A2 RID: 674
		private BlockedEstuaryMissionController _controller;

		// Token: 0x040002A3 RID: 675
		private List<CheckpointObjectiveTarget> _targets = new List<CheckpointObjectiveTarget>();

		// Token: 0x040002A4 RID: 676
		private MissionShip _playerShip;
	}
}
