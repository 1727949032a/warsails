using System;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000076 RID: 118
	public class NavalStorylineThirdActThirdQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000835 RID: 2101 RVA: 0x00037E72 File Offset: 0x00036072
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00037EA9 File Offset: 0x000360A9
		private void OnNavalStorylineCanceled()
		{
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00037EB6 File Offset: 0x000360B6
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_isIntroGiven", ref this._isIntroGiven);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00037ECA File Offset: 0x000360CA
		private void OnSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddDialogs();
			this.AddGameMenus(campaignGameSystemStarter);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00037ED9 File Offset: 0x000360D9
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("naval_storyline_act_3_quest_3_conversation_menu", string.Empty, new OnInitDelegate(this.naval_storyline_act_3_quest_3_conversation_menu_on_init), 0, 0, null);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00037EFA File Offset: 0x000360FA
		private void naval_storyline_act_3_quest_3_conversation_menu_on_init(MenuCallbackArgs args)
		{
			if (this._isQuestAcceptedThroughMission && Mission.Current == null)
			{
				this.StartQuest();
				this._isQuestAcceptedThroughMission = false;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00037F18 File Offset: 0x00036118
		private void AddDialogs()
		{
			this.AddGangradirInitialDialogFlow();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00037F20 File Offset: 0x00036120
		private void AddGangradirInitialDialogFlow()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1500).NpcLine("{=0xymiaMQ}{PLAYER.NAME}... So… I have been making inquiries into what Fahda told us, about these Vlandian pirates in Purig's employ and their plan to steal the Sturgian silver. Several large warships have been sighted patrolling near {SETTLEMENT_LINK}. I suspect that these are the Vlandians.", null, null, null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest2) && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToTheSailorsQuest)) && !this._isIntroGiven;
			}).NpcLine("{=Jjm2hpCl}{SETTLEMENT_LINK} is linked to the Byalic Sea by a wide estuary. It would be easy for the pirates to sit there, like spiders in a web, and wait until the Sturgians despair of losing all their commerce and try to run the blockade. Then the Vlandians will snap up the ships and their treasure.", null, null, null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return true;
			}).NpcLine("{=jFhkURpP}I'm sure Purig could wreak a great deal of wickedness with this silver in his hands, and I would very much like to foil this plan of his.", null, null, null, null).Consequence(delegate()
			{
				this._isIntroGiven = true;
			}).BeginPlayerOptions(null, false).PlayerOption("{=el44RZG4}Let us set out, then.", null, null, null).Consequence(delegate()
			{
				if (Mission.Current == null)
				{
					Campaign.Current.ConversationManager.ConversationEndOneShot += this.StartQuest;
					return;
				}
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption("{=a0j86F9C}I need a bit more time.", null, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog(), null);
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1500).NpcLine("{=LnqHcu5S}Are we ready to sail for {SETTLEMENT_LINK}? The tide and winds are right.", null, null, null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest2) && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToTheSailorsQuest)) && this._isIntroGiven;
			}).BeginPlayerOptions(null, false).PlayerOption("{=EjnrlsjX}Get the men to their ships. We sail at once.", null, null, null).Consequence(delegate()
			{
				if (Mission.Current == null)
				{
					Campaign.Current.ConversationManager.ConversationEndOneShot += this.StartQuest;
					return;
				}
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption("{=Ebk8s9s1}I am not yet ready.", null, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog(), null);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x000380A8 File Offset: 0x000362A8
		private void OnPlayerAcceptsQuestThroughMission()
		{
			this._isQuestAcceptedThroughMission = true;
			this.OpenQuestMenu();
			Mission.Current.EndMission();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000380C1 File Offset: 0x000362C1
		private void OpenQuestMenu()
		{
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_3_conversation_menu");
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000380CD File Offset: 0x000362CD
		private void StartQuest()
		{
			new SpeakToTheSailorsQuest("speak_to_the_sailors_quest", NavalStorylineData.Act3Quest3TargetSettlement).StartQuest();
		}

		// Token: 0x040004C4 RID: 1220
		private const string _questConversationMenuId = "naval_storyline_act_3_quest_3_conversation_menu";

		// Token: 0x040004C5 RID: 1221
		private bool _isQuestAcceptedThroughMission;

		// Token: 0x040004C6 RID: 1222
		private bool _isIntroGiven;
	}
}
