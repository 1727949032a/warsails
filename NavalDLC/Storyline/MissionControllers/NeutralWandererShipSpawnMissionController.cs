using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.AI.Tactics;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000068 RID: 104
	public class NeutralWandererShipSpawnMissionController : MissionLogic
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x00024A15 File Offset: 0x00022C15
		public override void OnAfterMissionCreated()
		{
			base.OnAfterMissionCreated();
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00024A20 File Offset: 0x00022C20
		public override void AfterStart()
		{
			base.AfterStart();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			Team playerAllyTeam = base.Mission.PlayerAllyTeam;
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(0));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(1));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(2));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(3));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(4));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(5));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(6));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(7));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(8));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(9));
			playerAllyTeam.SetIsEnemyOf(Mission.GetTeam(2), false);
			playerAllyTeam.SetIsEnemyOf(Mission.GetTeam(0), false);
			this.CollectWandererShipData();
			this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnShips;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00024B40 File Offset: 0x00022D40
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			switch (this._currentState)
			{
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.None:
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.End:
				break;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnShips:
				this.SpawnWandererShips();
				this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnTroops;
				return;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnTroops:
				this.SpawnWandererShipTroops();
				this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.MoveShips;
				return;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.MoveShips:
				this.HandleWandererShipMovements();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00024B98 File Offset: 0x00022D98
		private void CollectWandererShipData()
		{
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTagExpression("wanderer_ship(_\\d+)*_spawnpoint"))
			{
				int tagNumber = int.Parse(gameEntity.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				})[2]);
				this._wandererShipData.Add(new NeutralWandererShipSpawnMissionController.WandererShipData(tagNumber, gameEntity));
			}
			Dictionary<int, List<GameEntity>> dictionary = new Dictionary<int, List<GameEntity>>();
			foreach (GameEntity gameEntity2 in Mission.Current.Scene.FindEntitiesWithTagExpression("wanderer_ship(_\\d+)*_target(_\\d+)*"))
			{
				int key = int.Parse(gameEntity2.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				})[2]);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<GameEntity>();
				}
				dictionary[key].Add(gameEntity2);
			}
			using (Dictionary<int, List<GameEntity>>.Enumerator enumerator2 = dictionary.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<int, List<GameEntity>> targetKvp = enumerator2.Current;
					GameEntity[] array = new GameEntity[targetKvp.Value.Count];
					foreach (GameEntity gameEntity3 in targetKvp.Value)
					{
						string[] array2 = gameEntity3.Tags.FirstOrDefault<string>().Split(new char[]
						{
							'_'
						});
						int num = int.Parse(array2[array2.Length - 1]);
						array[num - 1] = gameEntity3;
					}
					NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData = this._wandererShipData.First((NeutralWandererShipSpawnMissionController.WandererShipData d) => d.TagNumber == targetKvp.Key);
					foreach (GameEntity targetPoint in array)
					{
						wandererShipData.AddTargetPoint(targetPoint);
					}
				}
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00024DD0 File Offset: 0x00022FD0
		private void SpawnWandererShips()
		{
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				if (!Extensions.IsEmpty<Formation>(this._availableNeutralFormations))
				{
					MissionShip wandererShip = this.CreateShip(Extensions.GetRandomElement<string>(this._wandererShipIdList), wandererShipData.SpawnPointEntity, this._availableNeutralFormations.Dequeue());
					wandererShipData.SetWandererShip(wandererShip);
				}
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00024E54 File Offset: 0x00023054
		private MissionShip CreateShip(string shipHullId, GameEntity spawnPoint, Formation formation)
		{
			MatrixFrame globalFrame = spawnPoint.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(spawnPoint.GlobalPosition.AsVec2, false, false);
			globalFrame.origin = new Vec3(spawnPoint.GlobalPosition.x, spawnPoint.GlobalPosition.y, waterLevelAtPosition, -1f);
			Ship shipOrigin = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(shipOrigin, globalFrame, formation.Team, formation, false, 8, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00024EEC File Offset: 0x000230EC
		private void SpawnWandererShipTroops()
		{
			Team playerAllyTeam = base.Mission.PlayerAllyTeam;
			TeamAINavalComponent teamAINavalComponent = new TeamAINavalComponent(base.Mission, playerAllyTeam, 5f, 1f);
			playerAllyTeam.AddTeamAI(teamAINavalComponent, false);
			playerAllyTeam.AddTacticOption(new TacticNavalBalancedOffense(playerAllyTeam));
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(Extensions.GetRandomElement<string>(this._wandererShipTroopIdList));
				int num = MBRandom.RandomInt(7, 13);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(wandererShipData.WandererShip, num);
				for (int i = 0; i < num; i++)
				{
					this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor)), wandererShipData.WandererShip);
				}
			}
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0002500C File Offset: 0x0002320C
		private void HandleWandererShipMovements()
		{
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				if (wandererShipData.CurrentTarget == null || wandererShipData.WandererShip.GlobalFrame.origin.Distance(wandererShipData.CurrentTarget.GlobalPosition) <= 100f)
				{
					wandererShipData.ChangeToNextTarget();
				}
				else
				{
					ShipOrder shipOrder = wandererShipData.WandererShip.ShipOrder;
					Vec2 asVec = wandererShipData.CurrentTarget.GlobalPosition.AsVec2;
					shipOrder.SetShipMovementOrder(asVec);
				}
			}
		}

		// Token: 0x04000321 RID: 801
		private const string WandererShipSpawnPointTagExpression = "wanderer_ship(_\\d+)*_spawnpoint";

		// Token: 0x04000322 RID: 802
		private const string WandererShipTargetPointTagExpression = "wanderer_ship(_\\d+)*_target(_\\d+)*";

		// Token: 0x04000323 RID: 803
		private readonly List<string> _wandererShipIdList = new List<string>
		{
			"western_trade_ship_storyline",
			"sturgia_heavy_ship",
			"ship_lodya_storyline",
			"ship_birlinn_storyline"
		};

		// Token: 0x04000324 RID: 804
		private readonly List<string> _wandererShipTroopIdList = new List<string>
		{
			"sea_hounds",
			"gangradirs_kin_melee"
		};

		// Token: 0x04000325 RID: 805
		private readonly List<NeutralWandererShipSpawnMissionController.WandererShipData> _wandererShipData = new List<NeutralWandererShipSpawnMissionController.WandererShipData>();

		// Token: 0x04000326 RID: 806
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000327 RID: 807
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000328 RID: 808
		private Queue<Formation> _availableNeutralFormations = new Queue<Formation>();

		// Token: 0x04000329 RID: 809
		private NeutralWandererShipSpawnMissionController.WandererShipControllerState _currentState;

		// Token: 0x020001B5 RID: 437
		private class WandererShipData
		{
			// Token: 0x170003B3 RID: 947
			// (get) Token: 0x0600181E RID: 6174 RVA: 0x0009F515 File Offset: 0x0009D715
			// (set) Token: 0x0600181F RID: 6175 RVA: 0x0009F51D File Offset: 0x0009D71D
			public MissionShip WandererShip { get; private set; }

			// Token: 0x170003B4 RID: 948
			// (get) Token: 0x06001820 RID: 6176 RVA: 0x0009F526 File Offset: 0x0009D726
			// (set) Token: 0x06001821 RID: 6177 RVA: 0x0009F52E File Offset: 0x0009D72E
			public GameEntity CurrentTarget { get; private set; }

			// Token: 0x06001822 RID: 6178 RVA: 0x0009F537 File Offset: 0x0009D737
			public WandererShipData(int tagNumber, GameEntity spawnPointEntity)
			{
				this.TagNumber = tagNumber;
				this.SpawnPointEntity = spawnPointEntity;
			}

			// Token: 0x06001823 RID: 6179 RVA: 0x0009F558 File Offset: 0x0009D758
			public void AddTargetPoint(GameEntity targetPoint)
			{
				this._targetPoints.Add(targetPoint);
			}

			// Token: 0x06001824 RID: 6180 RVA: 0x0009F566 File Offset: 0x0009D766
			public void SetWandererShip(MissionShip ship)
			{
				this.WandererShip = ship;
			}

			// Token: 0x06001825 RID: 6181 RVA: 0x0009F570 File Offset: 0x0009D770
			public void ChangeToNextTarget()
			{
				if (this.CurrentTarget == null)
				{
					this.CurrentTarget = this._targetPoints[0];
					return;
				}
				if (this._isTargetReversed)
				{
					int i = this._targetPoints.Count - 1;
					while (i >= 0)
					{
						if (this._targetPoints[i] == this.CurrentTarget)
						{
							if (i == 0)
							{
								this._isTargetReversed = false;
								this.CurrentTarget = this._targetPoints[i + 1];
								return;
							}
							this.CurrentTarget = this._targetPoints[i - 1];
							return;
						}
						else
						{
							i--;
						}
					}
					return;
				}
				int j = 0;
				while (j < this._targetPoints.Count)
				{
					if (this._targetPoints[j] == this.CurrentTarget)
					{
						if (j == this._targetPoints.Count - 1)
						{
							this._isTargetReversed = true;
							this.CurrentTarget = this._targetPoints[j - 1];
							return;
						}
						this.CurrentTarget = this._targetPoints[j + 1];
						return;
					}
					else
					{
						j++;
					}
				}
			}

			// Token: 0x04000C4D RID: 3149
			public readonly int TagNumber;

			// Token: 0x04000C4E RID: 3150
			public readonly GameEntity SpawnPointEntity;

			// Token: 0x04000C4F RID: 3151
			private readonly List<GameEntity> _targetPoints = new List<GameEntity>();

			// Token: 0x04000C52 RID: 3154
			private bool _isTargetReversed;
		}

		// Token: 0x020001B6 RID: 438
		private enum WandererShipControllerState
		{
			// Token: 0x04000C54 RID: 3156
			None,
			// Token: 0x04000C55 RID: 3157
			SpawnShips,
			// Token: 0x04000C56 RID: 3158
			SpawnTroops,
			// Token: 0x04000C57 RID: 3159
			MoveShips,
			// Token: 0x04000C58 RID: 3160
			End
		}
	}
}
