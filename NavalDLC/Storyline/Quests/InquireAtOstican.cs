using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000035 RID: 53
	public class InquireAtOstican : QuestBase
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001A13F File Offset: 0x0001833F
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=GOYpy4gI}Inquire at {SETTLEMENT}", null);
				textObject.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0001A162 File Offset: 0x00018362
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0001A165 File Offset: 0x00018365
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0001A168 File Offset: 0x00018368
		private TextObject _questStartLog
		{
			get
			{
				TextObject textObject = new TextObject("{=JFNtXUF2}You have heard that bandits might be selling captives to pirates on the Vlandian coast, and the port of {SETTLEMENT} might be a good place to start.", null);
				textObject.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001A18C File Offset: 0x0001838C
		private TextObject _gangradirIsSavedLog
		{
			get
			{
				TextObject textObject = new TextObject("{=Rynxrlis}You met {GANGRADIR.LINK} after helping him fight off some attackers. He suggested you come on a voyage north with him. Go to the tavern at {SETTLEMENT} and talk to his comrade {NORTHERNER.LINK}.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "GANGRADIR", NavalStorylineData.Gangradir.CharacterObject, false);
				TextObjectExtensions.SetCharacterProperties(textObject, "NORTHERNER", NavalStorylineData.Purig.CharacterObject, false);
				textObject.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0001A1E6 File Offset: 0x000183E6
		private TextObject _tutorialSkippedLog
		{
			get
			{
				TextObject textObject = new TextObject("{=3mvfEsqk}You declined to join {GANGRADIR.LINK} on his voyage, but may be able to find him later at {SETTLEMENT}.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "GANGRADIR", NavalStorylineData.Gangradir.CharacterObject, false);
				textObject.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001A21F File Offset: 0x0001841F
		private TextObject _cancelQuestLog
		{
			get
			{
				TextObject textObject = new TextObject("{=nHc1jonU}You decided to stop searching for your sister.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "NORTHERNER", NavalStorylineData.Purig.CharacterObject, false);
				textObject.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001A258 File Offset: 0x00018458
		public InquireAtOstican() : base("inquire_at_ostican", null, CampaignTime.Never, 0)
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001A26C File Offset: 0x0001846C
		protected override void OnStartQuest()
		{
			base.OnStartQuest();
			base.AddLog(this._questStartLog, false);
			base.AddTrackedObject(NavalStorylineData.HomeSettlement);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001A28D File Offset: 0x0001848D
		protected override void SetDialogs()
		{
			this.AddNorthernerDialog();
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001A295 File Offset: 0x00018495
		protected override void InitializeQuestOnGameLoad()
		{
			if (this._isGangradirSaved)
			{
				this.SetDialogs();
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001A2A8 File Offset: 0x000184A8
		protected override void RegisterEvents()
		{
			NavalDLCEvents.OnGangradirSavedEvent.AddNonSerializedListener(this, new Action(this.OnGangradirSaved));
			NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			NavalDLCEvents.OnNavalStorylineTutorialSkippedEvent.AddNonSerializedListener(this, new Action(this.OnNavalTutorialSkipped));
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001A328 File Offset: 0x00018528
		private void OnGangradirSaved()
		{
			this._isGangradirSaved = true;
			this.SetDialogs();
			base.AddLog(this._gangradirIsSavedLog, false);
			base.AddTrackedObject(NavalStorylineData.Purig);
			NavalStorylineData.Gangradir.SetPersonalRelation(Hero.MainHero, 15);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001A361 File Offset: 0x00018561
		private void OnNavalTutorialSkipped()
		{
			base.AddLog(this._tutorialSkippedLog, false);
			base.CompleteQuestWithSuccess();
			NavalStorylineData.Gangradir.SetPersonalRelation(Hero.MainHero, 10);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001A388 File Offset: 0x00018588
		private void OnNavalStorylineCanceled()
		{
			if (NavalStorylineData.Gangradir.IsActive)
			{
				DisableHeroAction.Apply(NavalStorylineData.Gangradir);
				LocationComplex locationComplex = Settlement.CurrentSettlement.LocationComplex;
				Location location = (locationComplex != null) ? locationComplex.GetLocationOfCharacter(NavalStorylineData.Gangradir) : null;
				if (location != null && location.GetLocationCharacter(NavalStorylineData.Gangradir) != null)
				{
					Settlement.CurrentSettlement.LocationComplex.RemoveCharacterIfExists(NavalStorylineData.Gangradir);
					LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
					if (locationEncounter != null)
					{
						locationEncounter.RemoveAccompanyingCharacter(NavalStorylineData.Gangradir);
					}
				}
			}
			base.CompleteQuestWithFail(this._cancelQuestLog);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001A40C File Offset: 0x0001860C
		protected override void HourlyTick()
		{
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001A410 File Offset: 0x00018610
		public override GameMenuOption.IssueQuestFlags IsLocationTrackedByQuest(Location location)
		{
			if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement)
			{
				if (this._isGangradirSaved)
				{
					if (location.StringId == "tavern" && !location.ContainsCharacter(NavalStorylineData.Purig))
					{
						return 16;
					}
				}
				else if (location.StringId == "port")
				{
					return 4;
				}
			}
			return 0;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001A468 File Offset: 0x00018668
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedUsablePointCount)
		{
			Settlement settlement = PlayerEncounter.LocationEncounter.Settlement;
			if (NavalStorylineData.HomeSettlement == settlement && settlement.IsTown && CampaignMission.Current != null)
			{
				Location location = CampaignMission.Current.Location;
				if (location != null && location.StringId == "tavern" && !NavalStorylineData.Purig.IsDead && this._isGangradirSaved)
				{
					location.AddLocationCharacters(new CreateLocationCharacterDelegate(this.CreateNortherner), settlement.Culture, 0, 1);
				}
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001A4E8 File Offset: 0x000186E8
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (this._playCutscene && GameStateManager.Current.ActiveState is MapState)
			{
				this._playCutscene = false;
				VideoPlaybackState videoPlaybackState = Game.Current.GameStateManager.CreateState<VideoPlaybackState>();
				string str = ModuleHelper.GetModuleFullPath("NavalDLC") + "Videos/Storyline/";
				string text = str + "naval_storyline_intro";
				float num = 24f;
				string text2 = str + "naval_storyline_intro_cinematic.ivf";
				string text3 = str + "naval_storyline_intro_cinematic.ogg";
				videoPlaybackState.SetStartingParameters(text2, text3, text, num, true);
				videoPlaybackState.SetOnVideoFinisedDelegate(new Action(this.OnCinematicCompleted));
				Game.Current.GameStateManager.PushState(videoPlaybackState, 0);
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001A598 File Offset: 0x00018798
		private LocationCharacter CreateNortherner(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject characterObject = NavalStorylineData.Purig.CharacterObject;
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(characterObject.Race, "_settlement");
			AgentData agentData = new AgentData(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix);
			return new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddCompanionBehaviors), "sp_storyline_npc", true, relation, ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, agentData.AgentIsFemale, "_villager"), true, false, null, false, false, true, null, false);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001A620 File Offset: 0x00018820
		private void AddNorthernerDialog()
		{
			DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("start", 1200);
			dialogFlow.AddDialogLine("northerner_meet_dialog_start_before_met", "start", "northerner_meet_dialog_player_options", "{=ay0tHozl}Aye? So who're you, then?", new ConversationSentence.OnConditionDelegate(this.northerner_meet_dialog_start_before_met_on_condition), null, this, 1200, null, null, null);
			dialogFlow.AddDialogLine("northerner_meet_dialog_start_after_met", "start", "northerner_quest_options", "{=HI6wKXbH}All is good? Packed your bag, kissed your mother and your sweetheart good-bye? Of course my lads and I won't mind if you want to tarry here a little longer. Oh no. There's no hurry at all.", new ConversationSentence.OnConditionDelegate(this.northerner_meet_dialog_came_back_on_condition), null, this, 1200, null, null, null);
			dialogFlow.AddPlayerLine("northerner_meet_dialog_player_options_1", "northerner_meet_dialog_player_options", "northerner_meet_dialog_continue", "{=HXnni7no}I am {PLAYER.NAME}. Gunnar sent me. We were in a fight.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddPlayerLine("northerner_meet_dialog_player_options_2", "northerner_meet_dialog_player_options", "northerner_meet_dialog_continue", "{=O4kwRlyY}I helped out Gunnar in a fight. He said he planned to sail with you.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddDialogLine("northerner_meet_dialog_continue_1_line", "northerner_meet_dialog_continue", "northerner_meet_dialogue_continue_2", "{=4K9ycbC8}A fight, you say… I take it that Gunnar and you won?", null, null, this, 100, null, null, null);
			dialogFlow.AddPlayerLine("northerner_meet_dialog_continue_2_line", "northerner_meet_dialogue_continue_2", "northerner_meet_dialog_aftermath", "{=uyWWPIxA}Yes, we defeated three Sea Hounds. Now I wish to sail with you.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddPlayerLine("northerner_meet_dialog_continue_3_line", "northerner_meet_dialogue_continue_2", "northerner_meet_dialog_aftermath", "{=Ic4e9HVF}We won, and now I wish to join you against our common enemy.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddDialogLine("northerner_meet_dialog_aftermath_line_1", "northerner_meet_dialog_aftermath", "northerner_meet_dialog_aftermath_2", "{=Ni7ienXY}Well... Good for you two! Gunnar is a tough old goat and rather hard to kill. I shall have to ask him all about it when I get the chance. So... Yes, I agreed to help him in his little feud with the Sea Hounds, for old time's sake. I've got my ship and men ready to sail.", null, null, this, 100, null, null, null);
			dialogFlow.AddDialogLine("northerner_meet_dialog_aftermath_line_2", "northerner_meet_dialog_aftermath_2", "northerner_quest_options", "{=0JNfhDrT}If you're indeed of a mind to go with us, I'm happy to take you. But I've got room for only you. So if you've got any traveling companions, you'll need to leave them in this port. I'm sure you'll be back soon to rejoin them, safe and sound.", null, null, this, 100, null, null, null);
			dialogFlow.AddPlayerLine("northerner_quest_options_1_line", "northerner_quest_options", "northerner_quest_options_1", "{=S1ES8FFM}I'd feel better if my men could come along as well...", null, null, this, 100, null, null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_1_line_continue", "northerner_quest_options_1", "northerner_quest_options", "{=MjIfvPk9}The northern seas aren't for everyone! Even if you had your own ship, it would just slow us down. Don't worry, me and my boys know those waters like the back of our hands. We won't let you slip overboard.", null, null, this, 100, null, null, null);
			dialogFlow.AddPlayerLine("northerner_quest_options_2_line", "northerner_quest_options", "northerner_quest_options_2_answer_1", "{=R6CH1xOc}Did you also fight in this rebellion with Gunnar?", null, null, this, 100, null, null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_2_continue_1", "northerner_quest_options_2_answer_1", "northerner_quest_options_2_answer_2", "{=sfuFR9fr}I did, I did. We started out as young men with nothing but our swords, our sweet mistress the sea whispering promises of wealth and glory in our ears... We served no kings and had no lords. Those were fine times!", null, null, this, 100, null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_2_continue_2", "northerner_quest_options_2_answer_2", "northerner_quest_options_2_answer_3", "{=pGeYLxkL}Then old Volbjorn brought down the full weight of the north on our brotherhood. Against those odds we could not fight. But some of our old comrades weren't quite ready to abandon that life, and they  turned pirate and became the Sea Hounds...", null, null, this, 100, null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_2_continue_3", "northerner_quest_options_2_answer_3", "northerner_quest_options", "{=06hn50KS}Now Gunnar says they are even worse than the king and the jarls we fought, preying upon the farmers and fishermen of the coast. There's no honor in attacking the weak, he told me so many times. And he's right, of course - it's just that it's so much easier to take their wealth!", null, null, this, 100, null, null, null);
			dialogFlow.AddPlayerLine("northerner_quest_options_3_line", "northerner_quest_options", "northerner_quest_options_3_answer", "{=roU1EPwp}Very well. I'll make ready to sail.", null, null, this, 100, new ConversationSentence.OnClickableConditionDelegate(this.CanSetSailWithNortherner), null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_3_continue", "northerner_quest_options_3_answer", "close_window", "{=5LbipyXT}Come down to the ship with me, then! Wind and tide are with us, and I won't tarry long.", null, new ConversationSentence.OnConsequenceDelegate(this.northerner_quest_options_3_continue_on_consequence), this, 100, null, null, null);
			dialogFlow.AddPlayerLine("northerner_quest_options_4_line", "northerner_quest_options", "northerner_quest_options_4_answer", "{=18bzzaFH}I'm not ready to sail just yet.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddDialogLine("northerner_quest_options_4_continue", "northerner_quest_options_4_answer", "close_window", "{=s9Rz14CU}Are you sure you're cut out for a life at sea? Make haste when wind and tide are with you, friend! Anyway, come back when you're ready.", null, null, this, 100, null, null, null);
			dialogFlow.AddDialogLine("northerner_meet_dialog_start_after_met", "start", "northerner_returned_options", "{=b9hRGOhC}All is good? Packed your bag, kissed your mother and your sweetheart good-bye? Of course my lads and I won't mind if you want to tarry here a little longer. Oh no. There's no hurry at all.", new ConversationSentence.OnConditionDelegate(this.northerner_meet_dialog_start_after_met_on_condition), null, this, 1200, null, null, null);
			dialogFlow.AddPlayerLine("northerner_returned_options_1", "northerner_returned_options", "northerner_quest_options_3_answer", "{=nLM7Lu2m}All is good. I am ready to sail.", null, null, this, 100, null, null, null, null);
			dialogFlow.AddPlayerLine("northerner_returned_options_2", "northerner_returned_options", "northerner_quest_options_4_answer", "{=18bzzaFH}I'm not ready to sail just yet.", null, null, this, 100, null, null, null, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, null);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001A99A File Offset: 0x00018B9A
		private bool CanSetSailWithNortherner(out TextObject reasonText)
		{
			reasonText = null;
			bool flag = NavalStorylineData.IsStorylineActivationPossible();
			if (!flag)
			{
				reasonText = new TextObject("{=H6F5BxgB}This isn't the right time.", null);
			}
			return flag;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001A9B4 File Offset: 0x00018BB4
		private bool northerner_meet_dialog_came_back_on_condition()
		{
			return Hero.OneToOneConversationHero == NavalStorylineData.Purig && Hero.OneToOneConversationHero.HasMet;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001A9CE File Offset: 0x00018BCE
		private bool northerner_meet_dialog_start_before_met_on_condition()
		{
			StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
			return Hero.OneToOneConversationHero == NavalStorylineData.Purig && !Hero.OneToOneConversationHero.HasMet && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.None);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001AA07 File Offset: 0x00018C07
		private bool northerner_meet_dialog_start_after_met_on_condition()
		{
			StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
			return Hero.OneToOneConversationHero == NavalStorylineData.Purig && Hero.OneToOneConversationHero.HasMet && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.None);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001AA40 File Offset: 0x00018C40
		private void northerner_quest_options_3_continue_on_consequence()
		{
			Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnDialogueEnded;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001AA5D File Offset: 0x00018C5D
		private void OnDialogueEnded()
		{
			this._playCutscene = true;
			Mission mission = Mission.Current;
			if (mission == null)
			{
				return;
			}
			mission.EndMission();
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001AA75 File Offset: 0x00018C75
		private void OnCinematicCompleted()
		{
			GameStateManager.Current.PopState(0);
			Settlement.CurrentSettlement.LocationComplex.RemoveCharacterIfExists(NavalStorylineData.Purig);
			base.CompleteQuestWithSuccess();
			new DefeatTheCaptorsQuest("naval_storyline_defeat_the_captors_quest").StartQuest();
		}

		// Token: 0x04000231 RID: 561
		[SaveableField(1)]
		private bool _isGangradirSaved;

		// Token: 0x04000232 RID: 562
		private bool _playCutscene;
	}
}
