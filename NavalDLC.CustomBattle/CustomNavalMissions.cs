using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Handlers;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000003 RID: 3
	[MissionManager]
	public static class CustomNavalMissions
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002ACC File Offset: 0x00000CCC
		public static AtmosphereInfo CreateAtmosphereInfoForMission(string seasonId, int timeOfDay, float windStrength, Vec2 windDirection, TerrainType terrain)
		{
			int season;
			new Dictionary<string, int>
			{
				{
					"spring",
					0
				},
				{
					"summer",
					1
				},
				{
					"fall",
					2
				},
				{
					"winter",
					3
				}
			}.TryGetValue(seasonId, out season);
			if (!windDirection.IsNonZero())
			{
				windDirection = Vec2.Side;
			}
			AtmosphereInfo result = default(AtmosphereInfo);
			TimeInformation timeInfo = default(TimeInformation);
			timeInfo.Season = season;
			timeInfo.TimeOfDay = (float)timeOfDay;
			result.TimeInfo = timeInfo;
			NauticalInformation nauticalInfo = default(NauticalInformation);
			nauticalInfo.WindVector = windStrength * windDirection.Normalized();
			nauticalInfo.CanUseLowAltitudeAtmosphere = 1;
			nauticalInfo.IsRiverBattle = ((terrain == 11) ? 1 : 0);
			result.NauticalInfo = nauticalInfo;
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B90 File Offset: 0x00000D90
		[MissionMethod]
		public static Mission OpenNavalBattleForCustomMission(string scene, BasicCharacterObject playerCharacter, CustomBattleCombatant playerParty, MBList<IShipOrigin> playerTeamShips, CustomBattleCombatant enemyParty, MBList<IShipOrigin> enemyTeamShips, bool isPlayerGeneral, string seasonString, float timeOfDay, float windStrength, NavalCustomBattleWindConfig.Direction windDirection, TerrainType terrain)
		{
			BattleSideEnum playerSide = playerParty.Side;
			bool isPlayerAttacker = playerSide == 1;
			IMissionTroopSupplier[] troopSuppliers = new IMissionTroopSupplier[2];
			CustomBattleTroopSupplier customBattleTroopSupplier = new CustomBattleTroopSupplier(playerParty, true, isPlayerGeneral, false, null);
			troopSuppliers[playerParty.Side] = customBattleTroopSupplier;
			CustomBattleTroopSupplier customBattleTroopSupplier2 = new CustomBattleTroopSupplier(enemyParty, false, false, false, null);
			troopSuppliers[enemyParty.Side] = customBattleTroopSupplier2;
			bool isPlayerSergeant = !isPlayerGeneral;
			MissionInitializerRecord rec;
			rec..ctor(scene);
			TerrainType terrainType = terrain;
			rec.TerrainType = terrainType;
			rec.NeedsRandomTerrain = false;
			rec.PlayingInCampaignMode = false;
			rec.AtmosphereOnCampaign = CustomNavalMissions.CreateAtmosphereInfoForMission(seasonString, (int)timeOfDay, windStrength, new Vec2(0f, 1f), terrain);
			rec.SceneHasMapPatch = false;
			rec.PlayingInCampaignMode = true;
			rec.DecalAtlasGroup = 2;
			int[] maxDeployableTroopCountPerTeam = NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetMaximumDeployableTroopCountPerTeam(playerTeamShips, null, enemyTeamShips);
			Mission mission2 = NavalMissionState.OpenNew("NavalCustomBattle", rec, (Mission mission) => new MissionBehavior[]
			{
				new NavalShipsLogic(),
				new NavalFloatsamLogic(),
				new NavalAgentsLogic(),
				new DefaultNavalMissionLogic(playerTeamShips, null, enemyTeamShips, NavalShipDeploymentLimit.Max(), NavalShipDeploymentLimit.Invalid(), NavalShipDeploymentLimit.Max()),
				new NavalTrajectoryPlanningLogic(),
				new ShipAgentSpawnLogic(troopSuppliers, playerSide, maxDeployableTroopCountPerTeam),
				new NavalMissionDeploymentPlanningLogic(mission),
				new BattlePowerCalculationLogic(),
				new CustomBattleAgentLogic(),
				new WaveParametersComputerLogic(),
				new MissionOptionsComponent(),
				new NavalAgentMoraleInteractionLogic(),
				new NavalBattleEndLogic(),
				new NavalBoundaryForceFieldLogic(),
				new NavalMissionCombatantsLogic(new List<CustomBattleCombatant>
				{
					playerParty,
					enemyParty
				}, playerParty, (!isPlayerAttacker) ? playerParty : enemyParty, isPlayerAttacker ? playerParty : enemyParty, 4, isPlayerSergeant),
				new BattleObserverMissionLogic(),
				new AgentHumanAILogic(),
				new AgentVictoryLogic(),
				new ShipCollisionOutcomeLogic(mission),
				new ShipRetreatLogic(),
				new BattleMissionAgentInteractionLogic(),
				new NavalAssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, false, null),
				new EquipmentControllerLeaveLogic(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(30f),
				new HighlightsController(),
				new BattleHighlightsController(),
				new NavalDeploymentMissionController(isPlayerAttacker),
				new NavalDeploymentHandler(isPlayerAttacker),
				new NavalCustomBattleWindAndWaveLogic(windDirection, terrainType)
			}, true, true);
			mission2.SetPlayerCanTakeControlOfAnotherAgentWhenDead();
			return mission2;
		}
	}
}
