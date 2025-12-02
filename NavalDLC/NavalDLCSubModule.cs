using System;
using NavalDLC.CampaignBehaviors;
using NavalDLC.ComponentInterfaces;
using NavalDLC.GameComponents;
using NavalDLC.Missions;
using NavalDLC.Storyline;
using NavalDLC.Storyline.CampaignBehaviors;
using SandBox.GameComponents;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.ObjectSystem;

namespace NavalDLC
{
	// Token: 0x0200001D RID: 29
	public class NavalDLCSubModule : MBSubModuleBase
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00007921 File Offset: 0x00005B21
		protected override void OnSubModuleLoad()
		{
			TauntUsageManager.Initialize();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007929 File Offset: 0x00005B29
		protected override void RegisterSubModuleTypes()
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000792C File Offset: 0x00005B2C
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			game.AddGameHandler<NavalDLCManager>();
			NavalDLCManager.Instance = Game.Current.GetGameHandler<NavalDLCManager>();
			NavalDLCManager.Instance.OnGameStart(game, gameStarterObject);
			string applicationVersionBuildNumber = NavalVersion.GetApplicationVersionBuildNumber();
			Utilities.SetWatchdogValue("crash_tags.txt", "ModuleVersion", "NavalDLC", applicationVersionBuildNumber);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007976 File Offset: 0x00005B76
		public override void OnGameEnd(Game game)
		{
			NavalDLCManager.Instance.OnGameEnd(game);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007983 File Offset: 0x00005B83
		public override void InitializeSubModuleGameObjects(Game game)
		{
			NavalDLCManager.Instance.InitializeNavalGameObjects(game);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007990 File Offset: 0x00005B90
		public override void RegisterSubModuleObjects(bool isSavedCampaign)
		{
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "ShipUpgradePieces", false);
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "ShipSlots", false);
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "ShipHulls", false);
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "ShipPhysicsReferences", false);
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "MissionShips", false);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000079F0 File Offset: 0x00005BF0
		protected override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
		{
			if (game.GameType is Campaign)
			{
				CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
				this.AddBehaviors(campaignGameStarter, game);
				this.AddModels(campaignGameStarter);
				return;
			}
			if (game.GameType is EditorGame)
			{
				gameStarterObject.AddModel<ShipPhysicsParametersModel>(new NavalDLCShipPhysicsParametersModel());
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007A3C File Offset: 0x00005C3C
		public override void OnAfterGameInitializationFinished(Game game, object starterObject)
		{
			Campaign campaign = game.GameType as Campaign;
			if (campaign != null)
			{
				campaign.CampaignMissionManager = new NavalMissionManager(campaign.CampaignMissionManager);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007A69 File Offset: 0x00005C69
		public override void OnGameInitializationFinished(Game game)
		{
			if (game.GameType is Campaign && game.GameType is CampaignStoryMode && StoryModeManager.Current != null)
			{
				NavalDLCManager.Instance.NavalStorylineData.Initialize();
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007A9C File Offset: 0x00005C9C
		private void AddBehaviors(CampaignGameStarter gameStarter, Game game)
		{
			gameStarter.AddBehavior(new NavalTransitionCampaignBehavior());
			gameStarter.AddBehavior(new NavalCharacterCreationCampaignBehavior());
			gameStarter.AddBehavior(new SeaDamageCampaignBehavior());
			gameStarter.AddBehavior(new ShipProductionCampaignBehavior());
			gameStarter.AddBehavior(new ShipTradeCampaignBehavior());
			gameStarter.AddBehavior(new ShipRepairCampaignBehavior());
			gameStarter.AddBehavior(new RaftStateCampaignBehavior());
			gameStarter.AddBehavior(new ShipUpgradeCampaignBehavior());
			gameStarter.AddBehavior(new PortCharactersCampaignBehavior());
			gameStarter.AddBehavior(new ClanFleetManagementCampaignBehavior());
			gameStarter.AddBehavior(new NavalPatrolPartiesCampaignBehavior());
			gameStarter.AddBehavior(new NavalVeteransWisdomCampaignBehaviour());
			gameStarter.AddBehavior(new NavalFishingCampaignBehaviour());
			gameStarter.AddBehavior(new NavalNimbleSurgeCampaignBehaviour());
			gameStarter.AddBehavior(new NavalStormriderCampaignBehaviour());
			gameStarter.AddBehavior(new NavalOrderOfBattleCampaignBehavior());
			gameStarter.AddBehavior(new NavalDLCTutorialBoxCampaignBehavior());
			gameStarter.AddBehavior(new PiratesCampaignBehavior());
			gameStarter.AddBehavior(new NavalKingdomPolicyCampaignBehaviour());
			gameStarter.AddBehavior(new FishingPartyCampaignBehavior());
			gameStarter.AddBehavior(new StormCampaignBehavior());
			gameStarter.AddBehavior(new NavalDLCFigureheadCampaignBehavior());
			gameStarter.AddBehavior(new NavalShipDistributionCampaignBehavior());
			gameStarter.AddBehavior(new ShipNameCampaignBehavior());
			gameStarter.AddBehavior(new NavalInitializationCampaignBehavior());
			if (game.GameType is CampaignStoryMode && StoryModeManager.Current != null)
			{
				gameStarter.AddBehavior(new NavalStorylineCampaignBehavior());
				gameStarter.AddBehavior(new NavalStorylineFirstActCampaignBehavior());
				gameStarter.AddBehavior(new NavalStorylineSecondActCampaignBehavior());
				gameStarter.AddBehavior(new NavalStorylineThirdActSecondQuestBehavior());
				gameStarter.AddBehavior(new NavalStorylineThirdActThirdQuestBehavior());
				gameStarter.AddBehavior(new NavalStorylinePlayerTownVisitCampaignBehavior());
				gameStarter.AddBehavior(new NavalStorylineHeroAgentSpawnBehavior());
				gameStarter.AddBehavior(new NavalStorylineThirdActFirstQuestBehavior());
				gameStarter.AddBehavior(new NavalStorylineThirdActFourthQuestBehavior());
				gameStarter.AddBehavior(new DefeatTheCaptorsQuestBehavior());
				gameStarter.AddBehavior(new NavalStorylineThirdActFifthQuestBehaviour());
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007C4C File Offset: 0x00005E4C
		private void AddModels(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddModel<PartyNavigationModel>(new NavalPartyNavigationModel(campaignGameStarter.GetModel<PartyNavigationModel>()));
			campaignGameStarter.AddModel<BanditDensityModel>(new NavalDLCBanditDensityModel());
			campaignGameStarter.AddModel<CampaignShipDamageModel>(new NavalDLCCampaignShipDamageModel());
			campaignGameStarter.AddModel<CampaignShipParametersModel>(new NavalDLCCampaignShipParametersModel());
			campaignGameStarter.AddModel<ShipDeploymentModel>(new NavalDLCShipDeploymentModel());
			campaignGameStarter.AddModel<ArmyManagementCalculationModel>(new NavalDLCArmyManagementCalculationModel());
			campaignGameStarter.AddModel<PartySpeedModel>(new NavalDLCPartySpeedCalculationModel());
			campaignGameStarter.AddModel<RaidModel>(new NavalDLCRaidModel());
			campaignGameStarter.AddModel<BuildingModel>(new NavalDLCBuildingModel());
			campaignGameStarter.AddModel<BattleRewardModel>(new NavalDLCBattleRewardModel());
			campaignGameStarter.AddModel<MilitaryPowerModel>(new NavalDLCMilitaryPowerModel());
			campaignGameStarter.AddModel<ShipCostModel>(new NavalDLCShipCostModel());
			campaignGameStarter.AddModel<CombatSimulationModel>(new NavalDLCCombatSimulationModel());
			campaignGameStarter.AddModel<IncidentModel>(new NavalDLCIncidentModel());
			campaignGameStarter.AddModel<EncounterGameMenuModel>(new NavalEncounterMenuModel());
			campaignGameStarter.AddModel<CaravanModel>(new NavalDLCCaravanModel());
			campaignGameStarter.AddModel<PartyShipLimitModel>(new NavalDLCShipLimitModel());
			campaignGameStarter.AddModel<PartySizeLimitModel>(new NavalDLCPartySizeLimitModel());
			campaignGameStarter.AddModel<MobilePartyAIModel>(new NavalDLCMobilePartyAIModel());
			campaignGameStarter.AddModel<EncounterModel>(new NavalDLCEncounterModel());
			campaignGameStarter.AddModel<VoiceOverModel>(new NavalDLCVoiceOverModel());
			campaignGameStarter.AddModel<HeroAgentLocationModel>(new NavalDLCHeroAgentLocationModel());
			campaignGameStarter.AddModel<TournamentModel>(new NavalDLCTournamentModel());
			campaignGameStarter.AddModel<SettlementAccessModel>(new NavalDLCSettlementAccessModel());
			campaignGameStarter.AddModel<FleetManagementModel>(new NavalDLCFleetManagementModel());
			campaignGameStarter.AddModel<TroopSacrificeModel>(new NavalDLCTroopSacrificeModel());
			campaignGameStarter.AddModel<CombatXpModel>(new NavalDLCCombatXpModel());
			campaignGameStarter.AddModel<InventoryCapacityModel>(new NavalDLCInventoryCapacityModel());
			campaignGameStarter.AddModel<MobilePartyFoodConsumptionModel>(new NavalDLCMobilePartyFoodConsumptionModel());
			campaignGameStarter.AddModel<PartyHealingModel>(new NavalDLCPartyHealingModel());
			campaignGameStarter.AddModel<PartyMoraleModel>(new NavalDLCPartyMoraleModel());
			campaignGameStarter.AddModel<PartyTrainingModel>(new NavalDLCPartyTrainingModel());
			campaignGameStarter.AddModel<PartyTroopUpgradeModel>(new NavalDLCPartyTroopUpgradeModel());
			campaignGameStarter.AddModel<PartyWageModel>(new NavalDLCPartyWageModel());
			campaignGameStarter.AddModel<PrisonerRecruitmentCalculationModel>(new NavalDLCPrisonerRecruitmentCalculationModel());
			campaignGameStarter.AddModel<SettlementGarrisonModel>(new NavalDLCSettlementGarrisonModel());
			campaignGameStarter.AddModel<SettlementMilitiaModel>(new NavalDLCSettlementMilitiaModel());
			campaignGameStarter.AddModel<VillageProductionCalculatorModel>(new NavalDLCVillageProductionCalculatorModel());
			campaignGameStarter.AddModel<TroopSacrificeModel>(new NavalDLCTroopSacrificeModel());
			campaignGameStarter.AddModel<MapDistanceModel>(new NavalDLCMapDistanceModel());
			campaignGameStarter.AddModel<MapVisibilityModel>(new NavalDLCMapVisibilityModel());
			campaignGameStarter.AddModel<PartyImpairmentModel>(new NavalDLCPartyImpairmentModel());
			campaignGameStarter.AddModel<PartyTransitionModel>(new NavalDLCPartyTransitionModel());
			campaignGameStarter.AddModel<SettlementProsperityModel>(new NavalDLCSettlementProsperityModel());
			campaignGameStarter.AddModel<WorkshopModel>(new NavalDLCWorkshopModel());
			campaignGameStarter.AddModel<BuildingConstructionModel>(new NavalDLCBuildingConstructionModel());
			campaignGameStarter.AddModel<SettlementSecurityModel>(new NavalDLCSettlementSecurityModel());
			campaignGameStarter.AddModel<ClanFinanceModel>(new NavalDLCClanFinanceModel());
			campaignGameStarter.AddModel<ClanPoliticsModel>(new NavalDLCClanPoliticsModel());
			campaignGameStarter.AddModel<ShipStatModel>(new NavalDLCShipStatModel());
			campaignGameStarter.AddModel<MapStormModel>(new NavalDLCStormModel());
			campaignGameStarter.AddModel<ShipPhysicsParametersModel>(new NavalDLCShipPhysicsParametersModel());
			campaignGameStarter.AddModel<ClanShipOwnershipModel>(new NavalDLCClanShipOwnershipModel());
			campaignGameStarter.AddModel<SettlementPatrolModel>(new NavalSettlementPatrolModel());
			campaignGameStarter.AddModel<AgentStatCalculateModel>(new NavalAgentStatCalculateModel());
			campaignGameStarter.AddModel<AgentApplyDamageModel>(new NavalAgentApplyDamageModel());
			campaignGameStarter.AddModel<StrikeMagnitudeCalculationModel>(new NavalStrikeMagnitudeModel());
			campaignGameStarter.AddModel<BattleMoraleModel>(new NavalBattleMoraleModel());
			campaignGameStarter.AddModel<MissionShipParametersModel>(new NavalMissionShipParametersModel());
			campaignGameStarter.AddModel<MissionSiegeEngineCalculationModel>(new NavalMissionSiegeEngineCalculationModel());
			campaignGameStarter.AddModel<BattleInitializationModel>(new NavalBattleInitializationModel());
			campaignGameStarter.AddModel<ShipDistributionModel>(new NavalDLCShipDistributionModel());
			if (Game.Current.GameType is Campaign)
			{
				campaignGameStarter.AddModel<MapWeatherModel>(new NavalDLCMapWeatherModel());
			}
		}

		// Token: 0x0400008A RID: 138
		public const string ShipPhysicsReferencesXMLPath = "ShipPhysicsReferences";

		// Token: 0x0400008B RID: 139
		public const string MissionShipsXMLPath = "MissionShips";

		// Token: 0x0400008C RID: 140
		public const string ModuleName = "NavalDLC";

		// Token: 0x0400008D RID: 141
		public const string FigureheadSlotTag = "figurehead";
	}
}
