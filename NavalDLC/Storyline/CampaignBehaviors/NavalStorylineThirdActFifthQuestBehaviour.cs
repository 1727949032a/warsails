using System;
using NavalDLC.Storyline.MissionControllers;
using NavalDLC.Storyline.Quests;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000072 RID: 114
	public class NavalStorylineThirdActFifthQuestBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060007DE RID: 2014 RVA: 0x00035DAC File Offset: 0x00033FAC
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
				CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
				CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00035E08 File Offset: 0x00034008
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (this._hasSavedSister && args.MenuContext.GameMenu.StringId == "naval_storyline_outside_town")
			{
				GameMenu.SwitchToMenu("naval_storyline_finalize_menu");
			}
			if (!this._hasSavedSister && NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest4) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(FreeTheSeaHoundsCaptivesQuest)) && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && !Campaign.Current.VisualTrackerManager.CheckTracked(NavalStorylineData.Gangradir))
			{
				Campaign.Current.VisualTrackerManager.RegisterObject(NavalStorylineData.Gangradir);
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00035EAB File Offset: 0x000340AB
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails detail)
		{
			if (detail == 1 && quest is FreeTheSeaHoundsCaptivesQuest)
			{
				this._hasSavedSister = true;
				this._bossFightOutCome = ((FreeTheSeaHoundsCaptivesQuest)quest).BossFightOutCome;
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00035ED1 File Offset: 0x000340D1
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			if (StoryModeManager.Current != null)
			{
				this.AddDialogs();
				this.AddGameMenus(campaignGameStarter);
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00035EE8 File Offset: 0x000340E8
		private void AddDialogs()
		{
			DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(new TextObject("{=jWDBinsb}Well... Here we are. Ready to set sail for Angranfjord and settle accounts with our enemies, once and for all. Lahar will sail with us, and Bjolgur, and more of his brothers may join us at our destination. We have Crusas' ship – and Crusas too of course, much as he might not like it – and hopefully the element of surprise. We just need to consider how to turn this best to our advantage.", null), null, null, null, null).Condition(() => !this._hasTalkedEarlier && this.Quest5ConversationStartCondition()).Consequence(delegate()
			{
				this._hasTalkedEarlier = true;
			}).BeginPlayerOptions(null, false).PlayerOption(new TextObject("{=el44RZG4}Let us set out, then.", null), null, null, null).Consequence(delegate()
			{
				if (Mission.Current == null)
				{
					Campaign.Current.ConversationManager.ConversationEndOneShot += this.ActivateQuest5;
					return;
				}
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption(new TextObject("{=a0j86F9C}I need a bit more time.", null), null, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog();
			DialogFlow dialogFlow2 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(new TextObject("{=0Y3S817q}Are you ready to sail to the Angranfjord to carry out our plan? Purig may not be waiting there for much longer.", null), null, null, null, null).Condition(() => this._hasTalkedEarlier && this.Quest5ConversationStartCondition()).BeginPlayerOptions(null, false).PlayerOption(new TextObject("{=qcYkbX2a}Let us sail.", null), null, null, null).Consequence(delegate()
			{
				if (Mission.Current == null)
				{
					Campaign.Current.ConversationManager.ConversationEndOneShot += this.ActivateQuest5;
					return;
				}
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption(new TextObject("{=4LhjHfSY}I am still not ready.", null), null, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog();
			TextObject textObject = new TextObject("{=7SzwQ5NK}{PLAYER.NAME}, welcome! I've been entertaining the village with tales of our adventurers. If you're looking for recruits, then I doubt you'll find a more promising batch than the lads of Lagsholfn. You always have a place by my hearth, old friend.", null);
			TextObjectExtensions.SetCharacterProperties(textObject, "PLAYER", CharacterObject.PlayerCharacter, false);
			TextObject textObject2 = new TextObject("{=dV5ai0PF}Well, {PLAYER.NAME}... Alas, you appear to have made some enemies here. I do not know if what they say is true, and at any rate, I will never raise a hand against you. But I do not think it is good for you to stay here just now.", null);
			TextObjectExtensions.SetCharacterProperties(textObject2, "PLAYER", CharacterObject.PlayerCharacter, false);
			DialogFlow dialogFlow3 = DialogFlow.CreateDialogFlow("start", 1200).BeginNpcOptions(null, false).NpcOption(textObject, delegate()
			{
				if (!this.GunnarNotableConditions())
				{
					return false;
				}
				Settlement currentSettlement = NavalStorylineData.Gangradir.CurrentSettlement;
				if (currentSettlement == null)
				{
					return false;
				}
				Hero owner = currentSettlement.Owner;
				float? num = (owner != null) ? new float?(owner.GetRelationWithPlayer()) : null;
				float num2 = 0f;
				return num.GetValueOrDefault() >= num2 & num != null;
			}, null, null, null, null).GotoDialogState("lord_start").NpcOption(textObject2, delegate()
			{
				if (!this.GunnarNotableConditions())
				{
					return false;
				}
				Settlement currentSettlement = NavalStorylineData.Gangradir.CurrentSettlement;
				if (currentSettlement == null)
				{
					return false;
				}
				Hero owner = currentSettlement.Owner;
				float? num = (owner != null) ? new float?(owner.GetRelationWithPlayer()) : null;
				float num2 = 0f;
				return num.GetValueOrDefault() < num2 & num != null;
			}, null, null, null, null).GotoDialogState("lord_start").EndNpcOptions();
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow2, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow3, null);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00036101 File Offset: 0x00034301
		private void OnPlayerAcceptsQuestThroughMission()
		{
			this._isQuestAcceptedThroughMission = true;
			this.OpenQuestMenu();
			Mission.Current.EndMission();
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0003611A File Offset: 0x0003431A
		private void OpenQuestMenu()
		{
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_5_conversation_menu");
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00036128 File Offset: 0x00034328
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("naval_storyline_act_3_quest_5_conversation_menu", string.Empty, new OnInitDelegate(this.naval_storyline_act_3_quest_5_conversation_menu_on_init), 0, 0, null);
			starter.AddGameMenu("naval_storyline_finalize_menu", "{=l1VpTx3x}You have returned to Ostican harbor. Word spreads fast among seafolk, and a trading ship leaving the harbor dips its oars in salute to your victory. As the crews of your ships come ashore, they are clapped on the back by the local fishermen and dock workers and taken to the taverns to drink to the demise of the Sea Hounds.", new OnInitDelegate(this.naval_storyline_finalize_menu_on_init), 0, 0, null);
			starter.AddGameMenuOption("naval_storyline_finalize_menu", "naval_storyline_finalize_menu_continue_option", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.naval_storyline_finalize_menu_continue_option_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_finalize_menu_continue_option_on_consequence), false, -1, false, null);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000361A4 File Offset: 0x000343A4
		private void naval_storyline_act_3_quest_5_conversation_menu_on_init(MenuCallbackArgs args)
		{
			if (this._isQuestAcceptedThroughMission && Mission.Current == null)
			{
				this.ActivateQuest5();
				this._isQuestAcceptedThroughMission = false;
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x000361C2 File Offset: 0x000343C2
		private void naval_storyline_finalize_menu_on_init(MenuCallbackArgs args)
		{
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000361C4 File Offset: 0x000343C4
		private bool naval_storyline_finalize_menu_continue_option_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 41;
			return true;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x000361CF File Offset: 0x000343CF
		private void naval_storyline_finalize_menu_continue_option_on_consequence(MenuCallbackArgs args)
		{
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)))
			{
				new SpeakToGunnarAndSisterQuest(this._bossFightOutCome).StartQuest();
			}
			GameMenu.SwitchToMenu("naval_town_outside");
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00036208 File Offset: 0x00034408
		private void ActivateQuest5()
		{
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(FreeTheSeaHoundsCaptivesQuest)))
			{
				Campaign.Current.VisualTrackerManager.RemoveTrackedObject(NavalStorylineData.Gangradir, false);
				new FreeTheSeaHoundsCaptivesQuest("naval_storyline_act3_quest5_1", this._strengthModifier).StartQuest();
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0003625C File Offset: 0x0003445C
		private bool Quest5ConversationStartCondition()
		{
			return NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest4) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(FreeTheSeaHoundsCaptivesQuest)) && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x000362AD File Offset: 0x000344AD
		private bool GunnarNotableConditions()
		{
			return Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !NavalStorylineData.IsNavalStoryLineActive() && !NavalStorylineData.IsNavalStorylineCanceled() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000362D1 File Offset: 0x000344D1
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_hasTalkedEarlier", ref this._hasTalkedEarlier);
			dataStore.SyncData<bool>("_hasSavedSister", ref this._hasSavedSister);
			dataStore.SyncData<Quest5SetPieceBattleMissionController.BossFightOutComeEnum>("_bossFightOutCome", ref this._bossFightOutCome);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00036309 File Offset: 0x00034509
		public Quest5SetPieceBattleMissionController.BossFightOutComeEnum GetBossFightOutcome()
		{
			return this._bossFightOutCome;
		}

		// Token: 0x040004B4 RID: 1204
		private const string QuestConversationMenuId = "naval_storyline_act_3_quest_5_conversation_menu";

		// Token: 0x040004B5 RID: 1205
		private bool _hasTalkedEarlier;

		// Token: 0x040004B6 RID: 1206
		private bool _hasSavedSister;

		// Token: 0x040004B7 RID: 1207
		private Quest5SetPieceBattleMissionController.BossFightOutComeEnum _bossFightOutCome;

		// Token: 0x040004B8 RID: 1208
		private bool _isQuestAcceptedThroughMission;

		// Token: 0x040004B9 RID: 1209
		private readonly float _strengthModifier = 1f;
	}
}
