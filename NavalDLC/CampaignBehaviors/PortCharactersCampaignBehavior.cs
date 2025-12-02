using System;
using System.Collections.Generic;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000158 RID: 344
	public class PortCharactersCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x00096457 File Offset: 0x00094657
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x00096487 File Offset: 0x00094687
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00096489 File Offset: 0x00094689
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddDialogs(campaignGameSystemStarter);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00096494 File Offset: 0x00094694
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedUsablePointCount)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			Location location = (currentSettlement != null) ? currentSettlement.LocationComplex.GetLocationWithId("port") : null;
			if (location != null && !NavalStorylineData.IsNavalStoryLineActive())
			{
				int num;
				if (unusedUsablePointCount.TryGetValue("sp_shipwright", out num))
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateShipWright), Settlement.CurrentSettlement.Culture, 0, 1);
				}
				if (unusedUsablePointCount.TryGetValue("merchant_carpenter", out num))
				{
					int num2 = 1 + (int)((float)num * 0.35f);
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateCarpenter), Settlement.CurrentSettlement.Culture, 0, num2);
				}
				if (unusedUsablePointCount.TryGetValue("npc_common", out num))
				{
					float num3 = (float)num * 0.2f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsPeopleMale), Settlement.CurrentSettlement.Culture, 0, (int)num3);
					float num4 = (float)num * 0.1f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsPeopleFemale), Settlement.CurrentSettlement.Culture, 0, (int)num4);
				}
				if (unusedUsablePointCount.TryGetValue("npc_common_limited", out num))
				{
					float num5 = (float)num * 0.6f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateTownsManCarryingStuff), Settlement.CurrentSettlement.Culture, 0, (int)num5);
				}
				if (unusedUsablePointCount.TryGetValue("shipyard_worker", out num))
				{
					float num6 = (float)num * 1f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateShipyardWorker), Settlement.CurrentSettlement.Culture, 0, (int)num6);
				}
				if (unusedUsablePointCount.TryGetValue("market_worker", out num))
				{
					float num7 = (float)num * 0.75f;
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreatePortMarketWorker), Settlement.CurrentSettlement.Culture, 0, (int)num7);
				}
				if (unusedUsablePointCount.TryGetValue("static_npc", out num))
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateStaticTownsPeopleMale), Settlement.CurrentSettlement.Culture, 0, num);
				}
				if (unusedUsablePointCount.TryGetValue("musician", out num) && num > 0)
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(PortCharactersCampaignBehavior.CreateMusician), Settlement.CurrentSettlement.Culture, 0, num);
				}
			}
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x000966A0 File Offset: 0x000948A0
		private static LocationCharacter CreateTownsManCarryingStuff(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			ValueTuple<string, string, bool> randomActionSetSuffixAndItem = PortCharactersCampaignBehavior.GetRandomActionSetSuffixAndItem();
			string item = randomActionSetSuffixAndItem.Item1;
			string item2 = randomActionSetSuffixAndItem.Item2;
			bool item3 = randomActionSetSuffixAndItem.Item3;
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, ref num, ref num2, "TownsfolkCarryingStuff");
			AgentData agentData = new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(num, num2));
			ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(item2);
			LocationCharacter locationCharacter = new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common_limited", false, relation, ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, townsman.IsFemale, item), true, false, @object, false, false, true, null, false);
			if (@object == null)
			{
				locationCharacter.PrefabNamesForBones.Add(item3 ? agentData.AgentMonster.MainHandItemBoneIndex : agentData.AgentMonster.OffHandItemBoneIndex, item2);
			}
			return locationCharacter;
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x000967B0 File Offset: 0x000949B0
		private static LocationCharacter CreateTownsPeopleMale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "npc_common", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x00096868 File Offset: 0x00094A68
		private static LocationCharacter CreateStaticTownsPeopleMale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "static_npc", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00096920 File Offset: 0x00094B20
		private static LocationCharacter CreateTownsPeopleFemale(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(townsman.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, true, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)).IsFemale(true), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "npc_common", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000969DC File Offset: 0x00094BDC
		private static LocationCharacter CreateShipyardWorker(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shopWorker = culture.ShopWorker;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shopWorker.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shopWorker, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shopWorker, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "shipyard_worker", true, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x00096A94 File Offset: 0x00094C94
		private static LocationCharacter CreatePortMarketWorker(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shopWorker = culture.ShopWorker;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shopWorker.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shopWorker, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shopWorker, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddIndoorWandererBehaviors), "market_worker", true, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00096B4C File Offset: 0x00094D4C
		private LocationCharacter CreateCarpenter(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject merchant = culture.Merchant;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(merchant.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(merchant, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(merchant, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "merchant_carpenter", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00096C04 File Offset: 0x00094E04
		private static LocationCharacter CreateMusician(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject musician = culture.Musician;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(musician.Race, "_settlement");
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(musician, ref num, ref num2, "");
			AgentData agentData = new AgentData(new SimpleAgentOrigin(musician, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(num, num2));
			return new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "musician", true, relation, ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, agentData.AgentIsFemale, "_musician"), true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x00096CB8 File Offset: 0x00094EB8
		private LocationCharacter CreateShipWright(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject shipwright = culture.Shipwright;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(shipwright.Race, "_settlement_slow");
			Tuple<string, Monster> tuple = new Tuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, false, "_villager_2"), monsterWithSuffix);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(shipwright, ref num, ref num2, "");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(shipwright, -1, null, default(UniqueTroopDescriptor))).Monster(tuple.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "npc_common", false, relation, tuple.Item1, true, false, null, false, false, true, null, false);
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x00096D70 File Offset: 0x00094F70
		private void AddDialogs(CampaignGameStarter campaignGameSystemStarter)
		{
			campaignGameSystemStarter.AddDialogLine("shipwright_dialog_start", "start", "close_window", "{=PZk5f99h}Greetings, {?PLAYER.GENDER}madam{?}sir{\\?}. This is where we lay the keels, fit the planks, and nail them all together.", new ConversationSentence.OnConditionDelegate(this.shipwright_default_dialog_start), null, 100, null);
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00096DA8 File Offset: 0x00094FA8
		private bool shipwright_default_dialog_start()
		{
			return CharacterObject.OneToOneConversationCharacter == CharacterObject.OneToOneConversationCharacter.Culture.Shipwright;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x00096DC0 File Offset: 0x00094FC0
		public static ValueTuple<string, string, bool> GetRandomActionSetSuffixAndItem()
		{
			string item = Extensions.GetRandomElement<ValueTuple<string, bool>>(PortCharactersCampaignBehavior._itemToCarryAndIsMainHandData).Item1;
			if (item == "wood_load")
			{
				return new ValueTuple<string, string, bool>("_worker_carry_wood_on_shoulder", item, true);
			}
			if (item == "bucket_filled")
			{
				return new ValueTuple<string, string, bool>("_villager_carry_bucket_on_lefthand", item, false);
			}
			if (!(item == "carry_fish_stick"))
			{
				return new ValueTuple<string, string, bool>("_worker_carry_wood_on_shoulder", item, true);
			}
			return new ValueTuple<string, string, bool>("_villager_carry_fish_buckets", item, false);
		}

		// Token: 0x04000B06 RID: 2822
		public const float PortTownsmanCarryingStuffSpawnPercentage = 0.6f;

		// Token: 0x04000B07 RID: 2823
		public const float PortTownsmanSpawnPercentageMale = 0.2f;

		// Token: 0x04000B08 RID: 2824
		public const float PortTownsmanSpawnPercentageFemale = 0.1f;

		// Token: 0x04000B09 RID: 2825
		public const float ShipyardWorkerSpawnPercentage = 1f;

		// Token: 0x04000B0A RID: 2826
		public const float MarketWorkerSpawnPercentage = 0.75f;

		// Token: 0x04000B0B RID: 2827
		public const float CarpenterSpawnPercentage = 0.35f;

		// Token: 0x04000B0C RID: 2828
		private static List<ValueTuple<string, bool>> _itemToCarryAndIsMainHandData = new List<ValueTuple<string, bool>>
		{
			new ValueTuple<string, bool>("wood_load", true),
			new ValueTuple<string, bool>("bucket_filled", false),
			new ValueTuple<string, bool>("carry_fish_stick", false)
		};
	}
}
