using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipControl;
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
	// Token: 0x0200006C RID: 108
	public class Quest5WanderingShipsMissionLogic : MissionLogic
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x00030EDC File Offset: 0x0002F0DC
		public override void EarlyStart()
		{
			base.Mission.Teams.Add(0, Clan.PlayerClan.Color, Clan.PlayerClan.Color2, Clan.PlayerClan.Banner, true, false, true);
			base.Mission.PlayerTeam = base.Mission.DefenderTeam;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00030F32 File Offset: 0x0002F132
		public override void AfterStart()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalAgentsLogic.UpdateTeamAgentsData();
			this.SetupPropShips();
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00030F67 File Offset: 0x0002F167
		private void SetupPropShips()
		{
			this.InitializeWaypoints();
			this.SpawnPropShips();
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00030F78 File Offset: 0x0002F178
		private void InitializeWaypoints()
		{
			for (int i = 1; i <= 6; i++)
			{
				GameEntity item = Mission.Current.Scene.FindEntityWithTag("propship_1_waypoint_" + i);
				this._wayPoints1.Add(item);
			}
			for (int j = 1; j <= 6; j++)
			{
				GameEntity item2 = Mission.Current.Scene.FindEntityWithTag("propship_2_waypoint_" + j);
				this._wayPoints2.Add(item2);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00030FF8 File Offset: 0x0002F1F8
		private void SpawnPropShips()
		{
			this._propShip1 = this.CreateShip("nord_medium_ship", "propship_1_waypoint_1", base.Mission.PlayerAllyTeam.GetFormation(0), false, null, null);
			this._propShip1.SetController(ShipControllerType.AI, true);
			this.SpawnPropShipAgents(this._propShip1, "gangster_1");
			this._propShip2 = this.CreateShip("eastern_heavy_ship", "propship_2_waypoint_1", base.Mission.PlayerAllyTeam.GetFormation(2), false, null, null);
			this._propShip2.SetController(ShipControllerType.AI, true);
			this.SpawnPropShipAgents(this._propShip2, "gangster_1");
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00031098 File Offset: 0x0002F298
		private MissionShip CreateShip(string shipHullId, string spawnPointId, Formation formation, bool spawnAnchored = false, List<KeyValuePair<string, string>> additionalUpgradePieces = null, Figurehead figurehead = null)
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(spawnPointId);
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, false, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			Ship ship = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			if (additionalUpgradePieces != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in additionalUpgradePieces)
				{
					ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value);
					ship.SetPieceAtSlot(keyValuePair.Key, @object);
				}
			}
			if (figurehead != null)
			{
				ship.ChangeFigurehead(figurehead);
			}
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(ship, globalFrame, formation.Team, formation, spawnAnchored, 8, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000311B0 File Offset: 0x0002F3B0
		private void SpawnPropShipAgents(MissionShip ship, string troopType)
		{
			int num = ship.CrewSizeOnMainDeck / 2;
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, num);
			BasicCharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>(troopType);
			List<MatrixFrame> list = ship.OuterDeckLocalFrames.Concat(ship.InnerDeckLocalFrames).ToList<MatrixFrame>();
			int num2 = 0;
			while (num2 < list.Count<MatrixFrame>() && num2 < num)
			{
				MatrixFrame matrixFrame = list[num2];
				Vec3 origin = matrixFrame.origin;
				Vec2 asVec = matrixFrame.rotation.f.AsVec2;
				AgentBuildData agentBuildData = new AgentBuildData(@object).TroopOrigin(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Team(ship.Team).InitialPosition(ref origin).InitialDirection(ref asVec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData, false);
				missionBehavior.AddAgentToShip(agent, ship);
				agent.SetAgentFlags(agent.GetAgentFlags() & -65537);
				agent.ToggleInvulnerable();
				num2++;
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000312C2 File Offset: 0x0002F4C2
		public override void OnMissionTick(float dt)
		{
			this.HandlePropShipOrders();
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000312CC File Offset: 0x0002F4CC
		private void HandlePropShipOrders()
		{
			if (!Extensions.IsEmpty<GameEntity>(this._wayPoints1))
			{
				GameEntity gameEntity = this._wayPoints1[this._currentWaypointIndex1];
				if ((gameEntity.GlobalPosition - this._propShip1.GlobalFrame.origin).LengthSquared <= 100f)
				{
					this._currentWaypointIndex1 = (this._currentWaypointIndex1 + 1) % 6;
					gameEntity = this._wayPoints1[this._currentWaypointIndex1];
				}
				ShipOrder shipOrder = this._propShip1.ShipOrder;
				Vec2 asVec = gameEntity.GlobalPosition.AsVec2;
				shipOrder.SetShipMovementOrder(asVec);
			}
			if (!Extensions.IsEmpty<GameEntity>(this._wayPoints2))
			{
				GameEntity gameEntity2 = this._wayPoints2[this._currentWaypointIndex2];
				if ((gameEntity2.GlobalPosition - this._propShip2.GlobalFrame.origin).LengthSquared <= 100f)
				{
					this._currentWaypointIndex2 = (this._currentWaypointIndex2 + 1) % 6;
					gameEntity2 = this._wayPoints2[this._currentWaypointIndex2];
				}
				ShipOrder shipOrder2 = this._propShip2.ShipOrder;
				Vec2 asVec = gameEntity2.GlobalPosition.AsVec2;
				shipOrder2.SetShipMovementOrder(asVec);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000313F1 File Offset: 0x0002F5F1
		public void OnPhase2Started()
		{
			if (this._propShip1 != null)
			{
				this._navalShipsLogic.RemoveShip(this._propShip1);
			}
			if (this._propShip2 != null)
			{
				this._navalShipsLogic.RemoveShip(this._propShip2);
			}
		}

		// Token: 0x0400044F RID: 1103
		private const string PropShip1StringId = "nord_medium_ship";

		// Token: 0x04000450 RID: 1104
		private const string PropShip2StringId = "eastern_heavy_ship";

		// Token: 0x04000451 RID: 1105
		private const string PropShipTroopStringId = "gangster_1";

		// Token: 0x04000452 RID: 1106
		private const int WayPoint1Count = 6;

		// Token: 0x04000453 RID: 1107
		private const int WayPoint2Count = 6;

		// Token: 0x04000454 RID: 1108
		private const float WayPointSuccessDistance = 10f;

		// Token: 0x04000455 RID: 1109
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000456 RID: 1110
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000457 RID: 1111
		private MissionShip _propShip1;

		// Token: 0x04000458 RID: 1112
		private MissionShip _propShip2;

		// Token: 0x04000459 RID: 1113
		private List<GameEntity> _wayPoints1 = new List<GameEntity>();

		// Token: 0x0400045A RID: 1114
		private List<GameEntity> _wayPoints2 = new List<GameEntity>();

		// Token: 0x0400045B RID: 1115
		private int _currentWaypointIndex1;

		// Token: 0x0400045C RID: 1116
		private int _currentWaypointIndex2;
	}
}
