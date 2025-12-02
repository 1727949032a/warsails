using System;
using System.Collections.Generic;
using System.Xml;
using NavalDLC.ComponentInterfaces;
using NavalDLC.CustomBattle.CustomBattleObjects;
using NavalDLC.GameComponents;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000007 RID: 7
	public class NavalCustomGame : GameType
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002D74 File Offset: 0x00000F74
		public IEnumerable<NavalCustomBattleSceneData> CustomBattleScenes
		{
			get
			{
				return this._customBattleScenes;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002D7C File Offset: 0x00000F7C
		public override string GameTypeStringId
		{
			get
			{
				return "CustomGame";
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002D83 File Offset: 0x00000F83
		public override bool IsCoreOnlyGameMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002D86 File Offset: 0x00000F86
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002D8E File Offset: 0x00000F8E
		public NavalCustomBattleBannerEffects NavalCustomBattleBannerEffects { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002D97 File Offset: 0x00000F97
		public static NavalCustomGame Current
		{
			get
			{
				return Game.Current.GameType as NavalCustomGame;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002DA8 File Offset: 0x00000FA8
		public NavalCustomGame()
		{
			this._customBattleScenes = new List<NavalCustomBattleSceneData>();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002DBC File Offset: 0x00000FBC
		protected override void OnInitialize()
		{
			this.InitializeScenes();
			Game currentGame = base.CurrentGame;
			IGameStarter gameStarter = new BasicGameStarter();
			this.InitializeGameModels(gameStarter);
			base.GameManager.InitializeGameStarter(currentGame, gameStarter);
			base.GameManager.OnGameStart(base.CurrentGame, gameStarter);
			MBObjectManager objectManager = currentGame.ObjectManager;
			currentGame.SetBasicModels(gameStarter.Models);
			currentGame.CreateGameManager();
			base.GameManager.BeginGameStart(base.CurrentGame);
			currentGame.InitializeDefaultGameObjects();
			currentGame.LoadBasicFiles();
			this.LoadCustomGameXmls();
			objectManager.UnregisterNonReadyObjects();
			currentGame.SetDefaultEquipments(new Dictionary<string, Equipment>());
			objectManager.UnregisterNonReadyObjects();
			base.GameManager.OnNewCampaignStart(base.CurrentGame, null);
			base.GameManager.OnAfterCampaignStart(base.CurrentGame);
			base.GameManager.OnGameInitializationFinished(base.CurrentGame);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002E88 File Offset: 0x00001088
		private void InitializeGameModels(IGameStarter basicGameStarter)
		{
			basicGameStarter.AddModel<AgentStatCalculateModel>(new CustomBattleAgentStatCalculateModel());
			basicGameStarter.AddModel<AgentStatCalculateModel>(new NavalCustomBattleAgentStatCalculateModel());
			basicGameStarter.AddModel<AgentApplyDamageModel>(new CustomAgentApplyDamageModel());
			basicGameStarter.AddModel<ApplyWeatherEffectsModel>(new CustomBattleApplyWeatherEffectsModel());
			basicGameStarter.AddModel<AutoBlockModel>(new CustomBattleAutoBlockModel());
			basicGameStarter.AddModel<BattleMoraleModel>(new CustomBattleMoraleModel());
			basicGameStarter.AddModel<BattleInitializationModel>(new CustomBattleInitializationModel());
			basicGameStarter.AddModel<BattleSpawnModel>(new CustomBattleSpawnModel());
			basicGameStarter.AddModel<AgentDecideKilledOrUnconsciousModel>(new DefaultAgentDecideKilledOrUnconsciousModel());
			basicGameStarter.AddModel<MissionDifficultyModel>(new DefaultMissionDifficultyModel());
			basicGameStarter.AddModel<RidingModel>(new DefaultRidingModel());
			basicGameStarter.AddModel<StrikeMagnitudeCalculationModel>(new DefaultStrikeMagnitudeModel());
			basicGameStarter.AddModel<BattleBannerBearersModel>(new CustomBattleBannerBearersModel());
			basicGameStarter.AddModel<FormationArrangementModel>(new DefaultFormationArrangementModel());
			basicGameStarter.AddModel<DamageParticleModel>(new DefaultDamageParticleModel());
			basicGameStarter.AddModel<ItemPickupModel>(new DefaultItemPickupModel());
			basicGameStarter.AddModel<ItemValueModel>(new DefaultItemValueModel());
			basicGameStarter.AddModel<MissionSiegeEngineCalculationModel>(new DefaultSiegeEngineCalculationModel());
			basicGameStarter.AddModel<CampaignShipParametersModel>(new NavalDLCCampaignShipParametersModel());
			basicGameStarter.AddModel<ShipPhysicsParametersModel>(new NavalDLCShipPhysicsParametersModel());
			basicGameStarter.AddModel<ClanShipOwnershipModel>(new NavalDLCClanShipOwnershipModel());
			basicGameStarter.AddModel<ShipDistributionModel>(new NavalDLCShipDistributionModel());
			basicGameStarter.AddModel<ShipDeploymentModel>(new NavalDLCShipDeploymentModel());
			basicGameStarter.AddModel<MissionShipParametersModel>(new NavalMissionShipParametersModel());
			basicGameStarter.AddModel<BattleInitializationModel>(new NavalCustomBattleInitializationModel());
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002FA8 File Offset: 0x000011A8
		private void InitializeScenes()
		{
			XmlDocument mergedXmlForManaged = MBObjectManager.GetMergedXmlForManaged("CustomBattleScenes", true, true, "");
			this.LoadCustomBattleScenes(mergedXmlForManaged);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002FD0 File Offset: 0x000011D0
		private void LoadCustomGameXmls()
		{
			this.NavalCustomBattleBannerEffects = new NavalCustomBattleBannerEffects();
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "Items", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "EquipmentRosters", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "NPCCharacters", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "SPCultures", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "ShipUpgradePieces", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "ShipSlots", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "ShipHulls", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "ShipPhysicsReferences", false);
			MBObjectManagerExtensions.LoadXML(base.ObjectManager, "MissionShips", false);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003081 File Offset: 0x00001281
		protected override void BeforeRegisterTypes(MBObjectManager objectManager)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003084 File Offset: 0x00001284
		protected override void OnRegisterTypes(MBObjectManager objectManager)
		{
			objectManager.RegisterType<BasicCharacterObject>("NPCCharacter", "NPCCharacters", 43U, true, false);
			objectManager.RegisterType<BasicCultureObject>("Culture", "SPCultures", 17U, true, false);
			objectManager.RegisterType<ShipUpgradePiece>("ShipUpgradePiece", "ShipUpgradePieces", 60U, true, false);
			objectManager.RegisterType<ShipSlot>("ShipSlot", "ShipSlots", 59U, true, false);
			objectManager.RegisterType<ShipHull>("ShipHull", "ShipHulls", 58U, true, false);
			objectManager.RegisterType<ShipPhysicsReference>("ShipPhysicsReference", "ShipPhysicsReferences", 64U, true, false);
			objectManager.RegisterType<MissionShipObject>("MissionShip", "MissionShips", 57U, true, false);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000311D File Offset: 0x0000131D
		protected override void DoLoadingForGameType(GameTypeLoadingStates gameTypeLoadingState, out GameTypeLoadingStates nextState)
		{
			nextState = -1;
			switch (gameTypeLoadingState)
			{
			case 0:
				base.CurrentGame.Initialize();
				nextState = 1;
				return;
			case 1:
				nextState = 2;
				return;
			case 2:
				nextState = 3;
				break;
			case 3:
				break;
			default:
				return;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000314F File Offset: 0x0000134F
		public override void OnDestroy()
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003154 File Offset: 0x00001354
		private void LoadCustomBattleScenes(XmlDocument doc)
		{
			if (doc.ChildNodes.Count == 0)
			{
				throw new TWXmlLoadException("Incorrect XML document format. XML document has no nodes.");
			}
			bool flag = doc.ChildNodes[0].Name.ToLower().Equals("xml");
			if (flag && doc.ChildNodes.Count == 1)
			{
				throw new TWXmlLoadException("Incorrect XML document format. XML document must have at least one child node");
			}
			XmlNode xmlNode = flag ? doc.ChildNodes[1] : doc.ChildNodes[0];
			if (xmlNode.Name != "CustomBattleScenes")
			{
				throw new TWXmlLoadException("Incorrect XML document format. Root node's name must be CustomBattleScenes.");
			}
			if (xmlNode.Name == "CustomBattleScenes")
			{
				foreach (object obj in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					if (xmlNode2.NodeType != XmlNodeType.Comment)
					{
						bool flag2 = false;
						string sceneID = null;
						TextObject name = null;
						TerrainType terrain = 19;
						for (int i = 0; i < xmlNode2.Attributes.Count; i++)
						{
							if (xmlNode2.Attributes[i].Name == "id")
							{
								sceneID = xmlNode2.Attributes[i].InnerText;
							}
							else if (xmlNode2.Attributes[i].Name == "name")
							{
								name = new TextObject(xmlNode2.Attributes[i].InnerText, null);
							}
							else if (xmlNode2.Attributes[i].Name == "is_naval_map")
							{
								bool.TryParse(xmlNode2.Attributes[i].InnerText, out flag2);
							}
							else if (xmlNode2.Attributes[i].Name == "terrain" && !Enum.TryParse<TerrainType>(xmlNode2.Attributes[i].InnerText, out terrain))
							{
								terrain = 19;
							}
						}
						if (flag2)
						{
							this._customBattleScenes.Add(new NavalCustomBattleSceneData(sceneID, name, terrain));
						}
					}
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003398 File Offset: 0x00001598
		public override void OnStateChanged(GameState oldState)
		{
		}

		// Token: 0x0400000A RID: 10
		private List<NavalCustomBattleSceneData> _customBattleScenes;

		// Token: 0x0400000B RID: 11
		private const TerrainType DefaultTerrain = 19;
	}
}
