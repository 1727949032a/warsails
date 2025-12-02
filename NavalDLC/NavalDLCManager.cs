using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Map;
using NavalDLC.Settlements;
using NavalDLC.Settlements.Building;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x0200001C RID: 28
	public class NavalDLCManager : GameHandler
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000076C6 File Offset: 0x000058C6
		// (set) Token: 0x06000117 RID: 279 RVA: 0x000076CE File Offset: 0x000058CE
		public GameModels GameModels { get; private set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000076D7 File Offset: 0x000058D7
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000076DF File Offset: 0x000058DF
		public NavalCulturalFeats NavalCulturalFeats { get; private set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000076E8 File Offset: 0x000058E8
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000076F0 File Offset: 0x000058F0
		public NavalBuildingTypes NavalBuildingTypes { get; private set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000076F9 File Offset: 0x000058F9
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007701 File Offset: 0x00005901
		public NavalVillageTypes NavalVillageTypes { get; private set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000770A File Offset: 0x0000590A
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00007712 File Offset: 0x00005912
		public NavalSkills NavalSkills { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000771B File Offset: 0x0000591B
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007723 File Offset: 0x00005923
		public NavalSkillEffects NavalSkillEffects { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000772C File Offset: 0x0000592C
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007734 File Offset: 0x00005934
		public NavalPerks NavalPerks { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000773D File Offset: 0x0000593D
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00007745 File Offset: 0x00005945
		public NavalPolicies NavalPolicies { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000774E File Offset: 0x0000594E
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007756 File Offset: 0x00005956
		public NavalStorylineData NavalStorylineData { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000775F File Offset: 0x0000595F
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00007767 File Offset: 0x00005967
		public NavalDLCEvents NavalDLCEvents { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00007770 File Offset: 0x00005970
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007778 File Offset: 0x00005978
		public NavalItemCategories NavalItemCategories { get; private set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00007781 File Offset: 0x00005981
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007789 File Offset: 0x00005989
		public INavalMapSceneWrapper NavalMapSceneWrapper { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007792 File Offset: 0x00005992
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000779A File Offset: 0x0000599A
		public Dictionary<Village, List<FishingPartyComponent>> FishingParties { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000077A3 File Offset: 0x000059A3
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000077AB File Offset: 0x000059AB
		public StormManager StormManager { get; internal set; }

		// Token: 0x06000132 RID: 306 RVA: 0x000077B4 File Offset: 0x000059B4
		public override void OnAfterSave()
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000077B6 File Offset: 0x000059B6
		public override void OnBeforeSave()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000077B8 File Offset: 0x000059B8
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000077BA File Offset: 0x000059BA
		protected override void OnTick(float dt)
		{
			INavalMapSceneWrapper navalMapSceneWrapper = this.NavalMapSceneWrapper;
			if (navalMapSceneWrapper == null)
			{
				return;
			}
			navalMapSceneWrapper.Tick(dt);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000077D0 File Offset: 0x000059D0
		public void OnGameStart(Game game, IGameStarter gameStarter)
		{
			this.GameModels = game.AddGameModelsManager<GameModels>(gameStarter.Models);
			if (game.GameType is Campaign)
			{
				this.NavalDLCEvents = new NavalDLCEvents();
				Campaign.Current.AddCampaignEventReceiver(this.NavalDLCEvents);
				if (Campaign.Current.CampaignGameLoadingType == 1 || Campaign.Current.CampaignGameLoadingType == null)
				{
					Campaign.Current.AddCustomManager<StormManager>();
					this.StormManager = Campaign.Current.GetCustomManager<StormManager>();
					return;
				}
				if (Campaign.Current.CampaignGameLoadingType == 2)
				{
					this.StormManager = Campaign.Current.GetCustomManager<StormManager>();
					this.StormManager.OnAfterLoad();
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007873 File Offset: 0x00005A73
		public void OnGameEnd(Game game)
		{
			this.NavalMapSceneWrapper = null;
			NavalDLCManager.Instance = null;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007884 File Offset: 0x00005A84
		public void InitializeNavalGameObjects(Game game)
		{
			Campaign campaign;
			if ((campaign = (game.GameType as Campaign)) != null)
			{
				this.NavalBuildingTypes = new NavalBuildingTypes();
				this.NavalCulturalFeats = new NavalCulturalFeats();
				this.NavalItemCategories = new NavalItemCategories();
				this.NavalVillageTypes = new NavalVillageTypes();
				this.NavalStorylineData = new NavalStorylineData();
				this.NavalSkills = new NavalSkills();
				this.NavalSkillEffects = new NavalSkillEffects();
				this.NavalPerks = new NavalPerks();
				this.NavalPolicies = new NavalPolicies();
				campaign.SkillLevelingManager = new NavalSkillLevellingManager();
				this.FishingParties = new Dictionary<Village, List<FishingPartyComponent>>();
			}
		}

		// Token: 0x0400007B RID: 123
		public static NavalDLCManager Instance;
	}
}
