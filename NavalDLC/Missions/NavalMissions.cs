using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Handlers;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Storyline;
using NavalDLC.Storyline.MissionControllers;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.TroopSuppliers;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;

namespace NavalDLC.Missions
{
	// Token: 0x0200007F RID: 127
	[MissionManager]
	public static class NavalMissions
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0003CE2C File Offset: 0x0003B02C
		[MissionMethod]
		public static Mission OpenNavalBattleMission(MissionInitializerRecord rec)
		{
			MobileParty mainParty = MobileParty.MainParty;
			MapEvent mapEvent = mainParty.MapEvent;
			bool isPlayerSergeant = mapEvent.IsPlayerSergeant();
			bool isPlayerInArmy = mainParty.Army != null;
			bool isPlayerAttacker = !Extensions.IsEmpty<MapEventParty>(from p in mapEvent.AttackerSide.Parties
			where p.Party == mainParty.Party
			select p);
			Mission mission2 = NavalMissionState.OpenNew("NavalBattle", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = mapEvent.PlayerSide;
				BattleSideEnum otherSide = mapEvent.GetOtherSide(playerSide);
				MBReadOnlyList<MapEventParty> parties = mapEvent.GetMapEventSide(playerSide).Parties;
				MapEventParty playerMapEventParty;
				MBList<MapEventParty> mblist;
				MBList<MapEventParty> mblist2;
				NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetMapEventPartiesOfPlayerTeams(parties, isPlayerSergeant, out playerMapEventParty, out mblist, out mblist2);
				NavalShipDeploymentLimit navalShipDeploymentLimit;
				NavalShipDeploymentLimit navalShipDeploymentLimit2;
				NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetShipDeploymentLimitsOfPlayerTeams(mblist, mblist2, out navalShipDeploymentLimit, out navalShipDeploymentLimit2);
				MBList<IShipOrigin> mblist3 = new MBList<IShipOrigin>();
				Ship suitablePlayerShip = NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetSuitablePlayerShip(playerMapEventParty, mblist);
				mblist3.Add(suitablePlayerShip);
				NavalDLCManager.Instance.GameModels.ShipDeploymentModel.FillShipsOfTeamParties(mblist, navalShipDeploymentLimit, mblist3);
				List<string> charactersInPlayerSideByPriority;
				NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetOrderedCaptainsForPlayerTeamShips(mblist, mblist3, out charactersInPlayerSideByPriority);
				MBList<IShipOrigin> mblist4 = new MBList<IShipOrigin>();
				if (!Extensions.IsEmpty<MapEventParty>(mblist2))
				{
					NavalDLCManager.Instance.GameModels.ShipDeploymentModel.FillShipsOfTeamParties(mblist2, navalShipDeploymentLimit2, mblist4);
				}
				MBList<MapEventParty> teamMapEventParties = Extensions.ToMBList<MapEventParty>(mapEvent.GetMapEventSide(otherSide).Parties);
				NavalShipDeploymentLimit teamShipDeploymentLimit = NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetTeamShipDeploymentLimit(teamMapEventParties);
				MBList<IShipOrigin> mblist5 = new MBList<IShipOrigin>();
				NavalDLCManager.Instance.GameModels.ShipDeploymentModel.FillShipsOfTeamParties(teamMapEventParties, teamShipDeploymentLimit, mblist5);
				int[] maximumDeployableTroopCountPerTeam = NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetMaximumDeployableTroopCountPerTeam(mblist3, mblist4, mblist5);
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new DefaultNavalMissionLogic(mblist3, mblist4, mblist5, navalShipDeploymentLimit, navalShipDeploymentLimit2, teamShipDeploymentLimit),
					new NavalTrajectoryPlanningLogic(),
					new ShipAgentSpawnLogic(suppliers, playerSide, maximumDeployableTroopCountPerTeam),
					new NavalMissionDeploymentPlanningLogic(mission),
					new BattlePowerCalculationLogic(),
					new NavalBattleAgentLogic(),
					new WaveParametersComputerLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new NavalAgentMoraleInteractionLogic(),
					new NavalBattleEndLogic(),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new BattleObserverMissionLogic(),
					new AgentHumanAILogic(),
					new AgentVictoryLogic(),
					new ShipCollisionOutcomeLogic(mission),
					new ShipRetreatLogic(),
					new NavalBoundaryForceFieldLogic(),
					new BattleMissionAgentInteractionLogic(),
					new NavalAssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, isPlayerInArmy, charactersInPlayerSideByPriority),
					new EquipmentControllerLeaveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(30f),
					new HighlightsController(),
					new BattleHighlightsController(),
					new NavalDeploymentMissionController(isPlayerAttacker),
					new NavalDeploymentHandler(isPlayerAttacker)
				};
			}, true, true);
			mission2.SetPlayerCanTakeControlOfAnotherAgentWhenDead();
			return mission2;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0003CED0 File Offset: 0x0003B0D0
		[MissionMethod]
		public static Mission OpenNavalSetPieceBattleMission(MissionInitializerRecord rec, MBList<IShipOrigin> playerShips, MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			bool isPlayerInArmy = MobileParty.MainParty.Army != null;
			List<string> heroesOnPlayerSideByPriority = HeroHelper.OrderHeroesOnPlayerSideByPriority(false, false);
			bool isPlayerAttacker = !Extensions.IsEmpty<MapEventParty>(from p in MobileParty.MainParty.MapEvent.AttackerSide.Parties
			where p.Party == MobileParty.MainParty.Party
			select p);
			return NavalMissionState.OpenNew("NavalBattle", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				NavalShipDeploymentLimit playerTeamShipDeploymentLimit = NavalShipDeploymentLimit.Max();
				NavalShipDeploymentLimit playerAllyTeamShipDeploymentLimit = NavalShipDeploymentLimit.Max();
				NavalShipDeploymentLimit enemyTeamShipDeploymentLimit = NavalShipDeploymentLimit.Max();
				int[] maximumDeployableTroopCountPerTeam = NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetMaximumDeployableTroopCountPerTeam(playerShips, playerAllyShips, enemyShips);
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new DefaultNavalMissionLogic(playerShips, playerAllyShips, enemyShips, playerTeamShipDeploymentLimit, playerAllyTeamShipDeploymentLimit, enemyTeamShipDeploymentLimit),
					new NavalTrajectoryPlanningLogic(),
					new ShipAgentSpawnLogic(suppliers, playerSide, maximumDeployableTroopCountPerTeam),
					new NavalMissionDeploymentPlanningLogic(mission),
					new BattlePowerCalculationLogic(),
					new NavalBattleAgentLogic(),
					new WaveParametersComputerLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new NavalBattleEndLogic(),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new BattleObserverMissionLogic(),
					new AgentHumanAILogic(),
					new AgentVictoryLogic(),
					new ShipCollisionOutcomeLogic(mission),
					new BattleMissionAgentInteractionLogic(),
					new NavalAssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, isPlayerInArmy, heroesOnPlayerSideByPriority),
					new EquipmentControllerLeaveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(30f),
					new HighlightsController(),
					new BattleHighlightsController(),
					new NavalDeploymentMissionController(isPlayerAttacker),
					new NavalDeploymentHandler(isPlayerAttacker)
				};
			}, true, true);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0003CF8C File Offset: 0x0003B18C
		[MissionMethod]
		public static Mission OpenBlockedEstuaryMission(MissionInitializerRecord rec, MobileParty enemyParty, bool startFromCheckPoint)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			bool isPlayerInArmy = MobileParty.MainParty.Army != null;
			List<string> heroesOnPlayerSideByPriority = HeroHelper.OrderHeroesOnPlayerSideByPriority(false, false);
			Extensions.IsEmpty<MapEventParty>(from p in MobileParty.MainParty.MapEvent.AttackerSide.Parties
			where p.Party == MobileParty.MainParty.Party
			select p);
			return NavalMissionState.OpenNew("BlockedEstuary", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new NavalTrajectoryPlanningLogic(),
					new ShipAgentSpawnLogic(suppliers, playerSide, null),
					new BattlePowerCalculationLogic(),
					new NavalBattleAgentLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new BlockedEstuaryMissionController(enemyParty, startFromCheckPoint),
					new BlockedEstuaryBattleEndLogic(),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new BattleObserverMissionLogic(),
					new AgentHumanAILogic(),
					new AgentVictoryLogic(),
					new ShipCollisionOutcomeLogic(mission),
					new MissionObjectiveLogic(),
					new BattleMissionAgentInteractionLogic(),
					new NavalAssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, isPlayerInArmy, heroesOnPlayerSideByPriority),
					new EquipmentControllerLeaveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(30f),
					new HighlightsController(),
					new BattleHighlightsController()
				};
			}, true, true);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0003D03C File Offset: 0x0003B23C
		[MissionMethod]
		public static Mission OpenNavalStorylineCaptivityMission(MissionInitializerRecord rec, CharacterObject allyCharacter, CharacterObject enemyCharacter, CharacterObject crewCharacter)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			Army army = MobileParty.MainParty.Army;
			HeroHelper.OrderHeroesOnPlayerSideByPriority(false, false);
			return NavalMissionState.OpenNew("NavalCaptivityBattle", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] array = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				BattleSideEnum otherSide = MobileParty.MainParty.MapEvent.GetOtherSide(playerSide);
				List<IShipOrigin> list = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist2 = new MBList<IShipOrigin>();
				list.AddRange(MobileParty.MainParty.Ships);
				foreach (MapEventParty mapEventParty in MobileParty.MainParty.MapEvent.GetMapEventSide(playerSide).Parties)
				{
					if (mapEventParty.IsNpcParty)
					{
						mblist.AddRange(mapEventParty.Party.Ships);
					}
				}
				foreach (MapEventParty mapEventParty2 in MobileParty.MainParty.MapEvent.GetMapEventSide(otherSide).Parties)
				{
					mblist2.AddRange(mapEventParty2.Party.Ships);
				}
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new NavalStorylineCaptivityMissionController(allyCharacter, enemyCharacter, crewCharacter),
					new MissionHintLogic(),
					new NavalTrajectoryPlanningLogic(),
					new NavalMissionDeploymentPlanningLogic(mission),
					new NavalBattleAgentLogic(),
					new VisualTrackerMissionBehavior(),
					new MissionFightHandler(),
					new WaveParametersComputerLogic(),
					new MissionObjectiveLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new MissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new AgentHumanAILogic(),
					new BattleMissionAgentInteractionLogic(),
					new EquipmentControllerLeaveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new HighlightsController(),
					new BattleHighlightsController()
				};
			}, true, true);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0003D0A8 File Offset: 0x0003B2A8
		[MissionMethod]
		public static Mission OpenNavalStorylinePirateBattleMission(MissionInitializerRecord rec, MobileParty pirateParty, int pirateTroopCount)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			return NavalMissionState.OpenNew("NavalStorylinePirateBattle", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				BattleSideEnum otherSide = MobileParty.MainParty.MapEvent.GetOtherSide(playerSide);
				List<IShipOrigin> list = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist2 = new MBList<IShipOrigin>();
				list.AddRange(MobileParty.MainParty.Ships);
				foreach (MapEventParty mapEventParty in MobileParty.MainParty.MapEvent.GetMapEventSide(playerSide).Parties)
				{
					if (mapEventParty.IsNpcParty)
					{
						mblist.AddRange(mapEventParty.Party.Ships);
					}
				}
				foreach (MapEventParty mapEventParty2 in MobileParty.MainParty.MapEvent.GetMapEventSide(otherSide).Parties)
				{
					mblist2.AddRange(mapEventParty2.Party.Ships);
				}
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new NavalMissionDeploymentPlanningLogic(mission),
					new NavalTrajectoryPlanningLogic(),
					new PirateBattleMissionController(pirateParty, pirateTroopCount),
					new NavalBattleAgentLogic(),
					new MissionFightHandler(),
					new WaveParametersComputerLogic(),
					new ShipAgentSpawnLogic(suppliers, playerSide, null),
					new BattlePowerCalculationLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new BattleObserverMissionLogic(),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new AgentHumanAILogic(),
					new BattleMissionAgentInteractionLogic(),
					new EquipmentControllerLeaveLogic(),
					new NavalAgentMoraleInteractionLogic(),
					new ShipCollisionOutcomeLogic(mission),
					new MissionObjectiveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(10f),
					new HighlightsController(),
					new BattleHighlightsController()
				};
			}, true, true);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0003D0F8 File Offset: 0x0003B2F8
		[MissionMethod]
		public static Mission OpenNavalStorylineQuest5SetPieceBattleMission(MissionInitializerRecord rec, MobileParty enemyParty, Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState lastHitCheckpoint = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part1)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			return NavalMissionState.OpenNew("NavalStorylineQuest5SetPieceBattleMission", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] array = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				BattleSideEnum otherSide = MobileParty.MainParty.MapEvent.GetOtherSide(playerSide);
				List<IShipOrigin> list = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist = new MBList<IShipOrigin>();
				MBList<IShipOrigin> mblist2 = new MBList<IShipOrigin>();
				list.AddRange(MobileParty.MainParty.Ships);
				foreach (MapEventParty mapEventParty in MobileParty.MainParty.MapEvent.GetMapEventSide(playerSide).Parties)
				{
					if (mapEventParty.IsNpcParty)
					{
						mblist.AddRange(mapEventParty.Party.Ships);
					}
				}
				foreach (MapEventParty mapEventParty2 in MobileParty.MainParty.MapEvent.GetMapEventSide(otherSide).Parties)
				{
					mblist2.AddRange(mapEventParty2.Party.Ships);
				}
				List<MissionBehavior> list2 = new List<MissionBehavior>();
				list2.Add(new NavalShipsLogic());
				list2.Add(new NavalFloatsamLogic());
				list2.Add(new NavalAgentsLogic());
				list2.Add(new MissionObjectiveLogic());
				list2.Add(new NavalTrajectoryPlanningLogic());
				list2.Add(new Quest5NavalMissionDeploymentPlanningLogic(mission));
				list2.Add(new Quest5SetPieceBattleMissionController(lastHitCheckpoint, enemyParty));
				list2.Add(new NavalBattleAgentLogic());
				list2.Add(new MissionFightHandler());
				list2.Add(new CosmeticShipSpawnMissionLogic());
				list2.Add(new LightScriptedFiresMissionController());
				list2.Add(new BattlePowerCalculationLogic());
				list2.Add(new MissionOptionsComponent());
				list2.Add(new CampaignMissionComponent());
				list2.Add(new Quest5BattleObserverMissionLogic());
				list2.Add(new MissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant));
				list2.Add(new AgentHumanAILogic());
				list2.Add(new EquipmentControllerLeaveLogic());
				list2.Add(new MissionConversationLogic());
				list2.Add(new MissionHardBorderPlacer());
				list2.Add(new MissionBoundaryPlacer());
				list2.Add(new MissionBoundaryCrossingHandler(10f));
				list2.Add(new HighlightsController());
				list2.Add(new BattleHighlightsController());
				list2.Add(new StealthPatrolPointMissionLogic());
				if (lastHitCheckpoint != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part1)
				{
					Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState lastHitCheckpoint2 = lastHitCheckpoint;
				}
				return list2;
			}, true, true);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0003D148 File Offset: 0x0003B348
		[MissionMethod]
		public static Mission OpenNavalFinalConversationMission()
		{
			int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
			string civilianUpgradeLevelTag = Campaign.Current.Models.LocationModel.GetCivilianUpgradeLevelTag(wallLevel);
			Location location = Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port");
			List<Ship> townLordShips = new List<Ship>();
			List<Ship> mainPartyShips = MobileParty.MainParty.Ships.ToList<Ship>();
			foreach (MobileParty mobileParty in Settlement.CurrentSettlement.Parties)
			{
				townLordShips.AddRange(mobileParty.Ships);
			}
			return MissionState.OpenNew("NavalFinalConversationMission", SandBoxMissions.CreateSandBoxMissionInitializerRecord(location.GetSceneName(wallLevel), civilianUpgradeLevelTag, true, 3), (Mission mission) => new MissionBehavior[]
			{
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new MissionBasicTeamLogic(),
				new BasicLeaveMissionLogic(),
				new LeaveMissionLogic("settlement_player_unconscious"),
				new SandBoxMissionHandler(),
				new MissionAgentLookHandler(),
				new MissionConversationLogic(),
				new MissionAgentHandler(),
				new MissionLocationLogic(location, null),
				new HeroSkillHandler(),
				new MissionFightHandler(),
				new BattleAgentLogic(),
				new MountAgentLogic(),
				new AgentHumanAILogic(),
				new MissionCrimeHandler(),
				new MissionFacialAnimationHandler(),
				new LocationItemSpawnHandler(),
				new IndoorMissionController(),
				new VisualTrackerMissionBehavior(),
				new EquipmentControllerLeaveLogic(),
				new BattleSurgeonLogic(),
				new CivilianPortShipSpawnMissionLogic(mainPartyShips, townLordShips)
			}, true, true);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0003D240 File Offset: 0x0003B440
		[MissionMethod]
		public static Mission OpenNavalStorylineWoundedBeastBattleMission(MissionInitializerRecord rec)
		{
			bool isPlayerSergeant = true;
			HeroHelper.OrderHeroesOnPlayerSideByPriority(false, false);
			IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[2];
			suppliers[0] = new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null);
			suppliers[1] = new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null);
			BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
			return NavalMissionState.OpenNew("NavalStorylineWoundedBeastBattle", rec, (Mission mission) => new MissionBehavior[]
			{
				new NavalShipsLogic(),
				new NavalFloatsamLogic(),
				new NavalAgentsLogic(),
				new MissionObjectiveLogic(),
				new WoundedBeastMissionController(),
				new BattleAgentLogic(),
				new MissionFightHandler(),
				new WaveParametersComputerLogic(),
				new ShipAgentSpawnLogic(suppliers, playerSide, null),
				new NavalTrajectoryPlanningLogic(),
				new BattlePowerCalculationLogic(),
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new BattleObserverMissionLogic(),
				new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
				new AgentHumanAILogic(),
				new BattleMissionAgentInteractionLogic(),
				new EquipmentControllerLeaveLogic(),
				new NavalAgentMoraleInteractionLogic(),
				new ShipCollisionOutcomeLogic(mission),
				new AgentVictoryLogic(),
				new NavalBattleEndLogic(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(10f),
				new HighlightsController(),
				new BattleHighlightsController()
			}, true, true);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0003D2C8 File Offset: 0x0003B4C8
		[MissionMethod]
		public static Mission OpenHelpingAnAllySetPieceBattleMission(MissionInitializerRecord rec, MobileParty merchantParty, MobileParty seaHoundsParty)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			return NavalMissionState.OpenNew("HelpAnAllySetPieceBattle", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] array = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new MissionObjectiveLogic(),
					new NavalTrajectoryPlanningLogic(),
					new HelpingAnAllySetPieceBattleMissionController(merchantParty, seaHoundsParty),
					new NavalBattleAgentLogic(),
					new BattlePowerCalculationLogic(),
					new MissionFightHandler(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new BattleObserverMissionLogic(),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new AgentHumanAILogic(),
					new BattleMissionAgentInteractionLogic(),
					new EquipmentControllerLeaveLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(10f),
					new HighlightsController(),
					new BattleHighlightsController()
				};
			}, true, true);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0003D318 File Offset: 0x0003B518
		[MissionMethod]
		public static Mission OpenFloatingFortressSetPieceBattleMission(MissionInitializerRecord rec, bool startFromCheckpoint)
		{
			bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
			return NavalMissionState.OpenNew("FloatingFortressSetPieceBattleMission", rec, delegate(Mission mission)
			{
				IMissionTroopSupplier[] suppliers = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 0, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, 1, null, null)
				};
				BattleSideEnum playerSide = MobileParty.MainParty.MapEvent.PlayerSide;
				return new MissionBehavior[]
				{
					new NavalShipsLogic(),
					new NavalFloatsamLogic(),
					new NavalAgentsLogic(),
					new NavalTrajectoryPlanningLogic(),
					new BattlePowerCalculationLogic(),
					new NavalBattleAgentLogic(),
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new BattleObserverMissionLogic(),
					new FloatingFortressSetPieceBattleMissionController(startFromCheckpoint),
					new NavalMissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(0), MobileParty.MainParty.MapEvent.GetLeaderParty(1), 4, isPlayerSergeant),
					new AgentHumanAILogic(),
					new BattleMissionAgentInteractionLogic(),
					new EquipmentControllerLeaveLogic(),
					new ShipAgentSpawnLogic(suppliers, playerSide, null),
					new MissionHintLogic(),
					new MissionObjectiveLogic(),
					new AgentVictoryLogic(),
					new NavalBattleEndLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(10f),
					new HighlightsController(),
					new BattleHighlightsController()
				};
			}, true, true);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0003D360 File Offset: 0x0003B560
		[MissionMethod]
		public static Mission OpenNavalStorylineAlleyFightMission(MissionInitializerRecord rec)
		{
			return MissionState.OpenNew("NavalStorylineAlleyFight", rec, (Mission mission) => new List<MissionBehavior>
			{
				new NavalStorylineAlleyFightMissionController(),
				new NavalStorylineAlleyFightCinematicController(),
				new MissionHintLogic(),
				new MissionOptionsComponent(),
				new AgentHumanAILogic(),
				new BattlePowerCalculationLogic(),
				new CampaignMissionComponent(),
				new BattleObserverMissionLogic(),
				new AgentVictoryLogic(),
				new MissionHardBorderPlacer(),
				new MissionAgentHandler(),
				new MissionFightHandler(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(10f),
				new HighlightsController(),
				new BattleHighlightsController(),
				new EquipmentControllerLeaveLogic()
			}.ToArray(), true, true);
		}
	}
}
