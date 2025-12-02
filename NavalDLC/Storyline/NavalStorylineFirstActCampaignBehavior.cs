using System;
using NavalDLC.Missions;
using NavalDLC.Storyline.Quests;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x02000026 RID: 38
	public class NavalStorylineFirstActCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00008A98 File Offset: 0x00006C98
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
				CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
				CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
				CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00008B1F File Offset: 0x00006D1F
		private void OnNavalStorylineCanceled()
		{
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00008B2C File Offset: 0x00006D2C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<NavalStorylineFirstActCampaignBehavior.PortFightState>("_portFightState", ref this._portFightState);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00008B40 File Offset: 0x00006D40
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			if (StoryModeManager.Current == null)
			{
				this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.ReadyToBeFinalized;
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00008B50 File Offset: 0x00006D50
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (this._portFightState != NavalStorylineFirstActCampaignBehavior.PortFightState.ReadyToBeFinalized && args.MenuContext.GameMenu.StringId == "port_menu" && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(InquireAtOstican)))
			{
				if (this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionWon)
				{
					GameMenu.ActivateGameMenu("naval_storyline_after_port_fight");
					return;
				}
				GameMenu.ActivateGameMenu("naval_storyline_port_fight");
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008BC7 File Offset: 0x00006DC7
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddGameMenus(campaignGameStarter);
			this.AddPortFightOnSuccessDialogFlow(campaignGameStarter);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00008BD7 File Offset: 0x00006DD7
		private void OnMissionEnded(IMission mission)
		{
			if (this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionStarted)
			{
				MissionResult missionResult = (mission as Mission).MissionResult;
				if (missionResult != null && missionResult.PlayerVictory)
				{
					this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionWon;
					return;
				}
				this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.FightShouldContinue;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00008C0C File Offset: 0x00006E0C
		private void AddGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("naval_storyline_port_fight", "{=GhTjvwpl}You're strolling through {SETTLEMENT}{.o} streets when you hear raised voices coming from a side alley. You turn to look, and see three rough-looking men accosting an older man in a cloak. His gaze shifts quickly from one to the other and his body is tensed, as though he is going to spring into action. You sense a fight is about to start.", new OnInitDelegate(this.port_fight_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_port_fight", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.port_fight_condition), new GameMenuOption.OnConsequenceDelegate(this.port_fight_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_after_port_fight", "{=!}{AFTER_PORT_FIGHT_MENU_TEXT}", new OnInitDelegate(this.after_port_fight_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_after_port_fight", "continue_to_dialog", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.naval_storyline_after_port_fight_continue_to_dialog_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_after_port_fight_continue_to_dialog_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_after_port_fight", "return_to_fight", "{=inC6Ia5s}Return to the fight", new GameMenuOption.OnConditionDelegate(this.naval_storyline_after_port_fight_return_to_fight_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_after_port_fight_return_to_fight_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_after_port_fight", "escape", "{=qqjRkMy9}Make good your escape", new GameMenuOption.OnConditionDelegate(this.naval_storyline_after_port_fight_escape_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_after_port_fight_escape_on_consequence), true, -1, false, null);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008D1C File Offset: 0x00006F1C
		[GameMenuInitializationHandler("naval_storyline_port_fight")]
		[GameMenuInitializationHandler("naval_storyline_after_port_fight")]
		public static void port_menu_on_init(MenuCallbackArgs args)
		{
			string backgroundMeshName = Settlement.CurrentSettlement.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
			args.MenuContext.SetAmbientSound("event:/map/ambient/node/settlements/2d/port");
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008D5F File Offset: 0x00006F5F
		private void port_fight_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("SETTLEMENT", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName, false);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008D76 File Offset: 0x00006F76
		private bool port_fight_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return true;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00008D80 File Offset: 0x00006F80
		private void port_fight_consequence(MenuCallbackArgs args)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			troopRoster.AddToCounts(CharacterObject.PlayerCharacter, 1, true, 0, 0, true, -1);
			troopRoster.AddToCounts(NavalStorylineData.Gangradir.CharacterObject, 1, false, 0, 0, true, -1);
			TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("gangster_3");
			troopRoster2.AddToCounts(@object, 3, false, 0, 0, true, -1);
			int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
			Settlement.CurrentSettlement.LocationComplex.GetScene("center", wallLevel);
			LocationComplex.Current.GetLocationWithId("center");
			GameMenu.ActivateGameMenu("naval_storyline_after_port_fight");
			this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionStarted;
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("storyline_shipyard_alley");
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
			navalMissionInitializerTemplate.TerrainType = faceTerrainType;
			navalMissionInitializerTemplate.NeedsRandomTerrain = false;
			navalMissionInitializerTemplate.PlayingInCampaignMode = true;
			navalMissionInitializerTemplate.RandomTerrainSeed = MBRandom.RandomInt(10000);
			navalMissionInitializerTemplate.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			navalMissionInitializerTemplate.SceneHasMapPatch = false;
			NavalMissions.OpenNavalStorylineAlleyFightMission(navalMissionInitializerTemplate);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00008EA8 File Offset: 0x000070A8
		private void after_port_fight_on_init(MenuCallbackArgs args)
		{
			if (this._portFightState != NavalStorylineFirstActCampaignBehavior.PortFightState.None)
			{
				if (this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionWon)
				{
					if (NavalStorylineData.Gangradir.IsWounded)
					{
						MBTextManager.SetTextVariable("AFTER_PORT_FIGHT_MENU_TEXT", new TextObject("{=3V80vvSz}You make quick work of the alley thugs, and help their victim to his feet. He seems dazed, but grateful.", null), false);
						return;
					}
					if (Hero.MainHero.IsWounded)
					{
						MBTextManager.SetTextVariable("AFTER_PORT_FIGHT_MENU_TEXT", new TextObject("{=5NoZgdqr}The alley thugs are too many for you, and knock you to the ground. Before they can finish you off, however, you hear a rush of feet and cries of alarm. The town watch must have heard the commotion, and your assailants make a quick retreat. The watch helps you to your feet and tells you to be more careful. The thugs' victim, dazed but apparently unhurt, introduces himself.", null), false);
						return;
					}
					this.OnFightMissionFinalized();
					return;
				}
				else
				{
					if (this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightShouldContinue)
					{
						MBTextManager.SetTextVariable("AFTER_PORT_FIGHT_MENU_TEXT", new TextObject("{=7C4JYwZp}You back out of the alley. You could easily escape, but you sense that the thugs will kill the old man.", null), false);
						return;
					}
					this.OnFightMissionFinalized();
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008F39 File Offset: 0x00007139
		private void OnFightMissionFinalized()
		{
			this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.ReadyToBeFinalized;
			GameMenu.SwitchToMenu("town");
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008F4C File Offset: 0x0000714C
		private void OpenConversationWithGangradir()
		{
			this.SpawnPortQuestGiver();
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationOfCharacter(NavalStorylineData.Gangradir), null, NavalStorylineData.Gangradir.CharacterObject, null);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008F7A File Offset: 0x0000717A
		private bool naval_storyline_after_port_fight_continue_to_dialog_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 12;
			return this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightMissionWon;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00008F8D File Offset: 0x0000718D
		private void naval_storyline_after_port_fight_continue_to_dialog_on_consequence(MenuCallbackArgs args)
		{
			this.OpenConversationWithGangradir();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008F95 File Offset: 0x00007195
		private bool naval_storyline_after_port_fight_return_to_fight_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 12;
			return this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightShouldContinue;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00008FA8 File Offset: 0x000071A8
		private void naval_storyline_after_port_fight_return_to_fight_on_consequence(MenuCallbackArgs args)
		{
			this.port_fight_consequence(args);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00008FB1 File Offset: 0x000071B1
		private bool naval_storyline_after_port_fight_escape_on_condition(MenuCallbackArgs args)
		{
			args.Tooltip = new TextObject("{=SpZEO1Rx}This option will abandon the storyline.", null);
			args.optionLeaveType = 16;
			return this._portFightState == NavalStorylineFirstActCampaignBehavior.PortFightState.FightShouldContinue;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008FD5 File Offset: 0x000071D5
		private void naval_storyline_after_port_fight_escape_on_consequence(MenuCallbackArgs args)
		{
			this._portFightState = NavalStorylineFirstActCampaignBehavior.PortFightState.ReadyToBeFinalized;
			NavalDLCEvents.Instance.OnNavalStorylineCanceled();
			GameMenu.SwitchToMenu("town_outside");
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00008FF4 File Offset: 0x000071F4
		private void AddPortFightOnSuccessDialogFlow(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("initial_port_fight_success_dialog_start", "start", "gangradir_introduction_1", "{=!}{START_LINE}", new ConversationSentence.OnConditionDelegate(this.initial_port_fight_success_dialog_start_on_condition), null, 50000, null);
			campaignGameStarter.AddDialogLine("gangradir_introduction_1_line", "gangradir_introduction_1", "gangradir_introduction_2", "{=rbpBs3bZ}I am Gunnar of Lagshofn, from the Nordvyg lands.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("gangradir_introduction_2_line", "gangradir_introduction_2", "gangradir_introduction_3", "{=8kUr3LUi}I've come to this port seeking warriors and a ship. These men we fought were allies of a pirate gang who call themselves the Sea Hounds. They have been raiding and slaving along the Nordvyg’s shores, and I intend to go to war with them.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("gangradir_introduction_3_line", "gangradir_introduction_3", "initial_port_fight_success_dialog_player_options", "{=enXch5l7}The sea hounds and I have history, and nowadays they hate my guts as fiercely as I hate theirs. Somebody must have sent word of my whereabouts to their local friends as these lowlifes had a mind to do me in. Again, you have my thanks for evening the odds.", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("initial_port_fight_success_dialog_player_options_1", "initial_port_fight_success_dialog_player_options", "initial_port_fight_success_dialog_player_options_1_answer", "{=Z39CjlP7}Did you say slave raids? My brother and sister were taken in one.", new ConversationSentence.OnConditionDelegate(this.initial_port_fight_success_dialog_player_options_1_condition), new ConversationSentence.OnConsequenceDelegate(this.initial_port_fight_success_dialog_player_options_1_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(this.initial_port_fight_success_dialog_player_options_1_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("initial_port_fight_success_dialog_player_options_2", "initial_port_fight_success_dialog_player_options", "initial_port_fight_success_dialog_player_options_2_answer", "{=tIxXxFQU}Who are these Sea Hounds?", new ConversationSentence.OnConditionDelegate(this.initial_port_fight_success_dialog_player_options_2_condition), new ConversationSentence.OnConsequenceDelegate(this.initial_port_fight_success_dialog_player_options_2_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(this.initial_port_fight_success_dialog_player_options_2_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("initial_port_fight_success_dialog_player_options_3", "initial_port_fight_success_dialog_player_options", "initial_port_fight_success_dialog_player_options_3_answer", "{=XP7g0Kiq}Why do you risk so much to hunt them?", new ConversationSentence.OnConditionDelegate(this.initial_port_fight_success_dialog_player_options_3_condition), new ConversationSentence.OnConsequenceDelegate(this.initial_port_fight_success_dialog_player_options_3_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(this.initial_port_fight_success_dialog_player_options_3_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("initial_port_fight_success_dialog_player_options_4", "initial_port_fight_success_dialog_player_options", "initial_port_fight_success_dialog_player_options_4_answer", "{=ac5oq0pt}What are you doing now?", new ConversationSentence.OnConditionDelegate(this.initial_port_fight_success_dialog_continue_condition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("initial_port_fight_success_dialog_player_options_1_answer_line", "initial_port_fight_success_dialog_player_options_1_answer", "initial_port_fight_success_dialog_player_options", "{=zTr3dBd7}I know what it's like to lose family to slavers. If you're still searching, look to the Sea Hounds. They've got their hands in most of the slaving that happens along these coasts.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("initial_port_fight_success_dialog_player_options_2_answer_line", "initial_port_fight_success_dialog_player_options_2_answer", "initial_port_fight_success_dialog_player_options", "{=Vs5cNhfI}It’s hard to believe now, but they were once my brothers-in-arms. . Years ago we fought side-by-side in the last great rebellion in the north. Most of the clans and many freemen like myself refused to bow to Volbjorn the usurper, as he was then called. But Volbjorn knew how to speak to men’s desires. He won over the bigger clans with promises of land and silver, and when summer came and he brought a fleet to give us battle, he had with him so many long ships that their sails covered the horizon. We still fought them of course, but their numbers were too many to beat.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("initial_port_fight_success_dialog_player_options_3_answer_line", "initial_port_fight_success_dialog_player_options_3_answer", "initial_port_fight_success_dialog_player_options", "{=lIpAlkH2}They dishonor what we fought for. I'm no stranger to battle - I'll kill when I must. But they murder for pleasure, thinking the All-Father rewards bloodthirst. He wants warriors, not hounds.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("initial_port_fight_success_dialog_player_options_4_answer_line", "initial_port_fight_success_dialog_player_options_4_answer", "next_move_explanation_1", "{=RQ0qIqGH}I mean to gather up with some of my kins and friends to go against the sea hounds. Just a few days ago, I ran into an old comrade of mine here in Ostican. He is called Purig and he happens to own a fast ship. He promised to help me capture a sea hound ship and put together a crew.", null, null, 100, null);
			campaignGameStarter.AddDialogLine("next_move_explanation_1_line", "next_move_explanation_1", "next_move_explanation_player_options", "{=okfrRTb4}So, I'm going to make you a proposal. Perhaps you'd like to come with us? I can't guarantee we'll find your kin, but I can promise a good fight and, if we win, a bit of fine loot. And, well, if you'd ever had an interest in learning how to handle a ship, you won't find any better school than these northern seas.", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("next_move_explanation_player_option_1_line", "next_move_explanation_player_options", "player_joins_gangradir_answer", "{=9buEaTHt}I will join you, and we can hunt together.", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("next_move_explanation_player_option_2_line", "next_move_explanation_player_options", "player_waits_answer", "{=qFFYyNeR}Let me think this over.", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("next_move_explanation_player_option_3_line", "next_move_explanation_player_options", "player_skips_tutorial", "{=JAuDUFkG}I have other obligations, and I already know how to handle a ship. (Skip tutorial)", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("player_joins_gangradir_answer_line", "player_joins_gangradir_answer", "close_window", "{=nu5vuTvX}You can find Purig in the tavern and introduce yourself. I should go get myself cleaned up and get ready to travel.", null, delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnQuestGiverSaved;
			}, 100, null);
			campaignGameStarter.AddDialogLine("player_waits_answer_line", "player_waits_answer", "close_window", "{=nyQhfz0B}The decision is of course yours. I expect you can find Purig in the tavern for the next few days, if you change your mind.", null, delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnQuestGiverSaved;
			}, 100, null);
			campaignGameStarter.AddDialogLine("player_skips_tutorial_line", "player_skips_tutorial", "skip_naval_tutorial_confirmation", "{=2biaAIpM}Very well. I hope you find your kin some day. Listen, whatever I manage to do near Hvalvik, I will return here and try to find other warriors to help me. If you ever reconsider, look for me here in Ostican.", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("skip_tutorial_confirmation_option_1_line", "skip_naval_tutorial_confirmation", "player_joins_gangradir_answer", "{=58CsRmug}Wait, I changed my mind.", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("skip_tutorial_confirmation_option_2_line", "skip_naval_tutorial_confirmation", "close_window", "{=1zleX968}Farewell to you too, and good luck.", null, delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnNavalTutorialSkipped;
			}, 100, null, null);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009348 File Offset: 0x00007548
		private bool initial_port_fight_success_dialog_start_on_condition()
		{
			bool flag = Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !NavalStorylineData.Gangradir.HasMet;
			if (flag)
			{
				TextObject textObject;
				if (!Hero.MainHero.IsWounded)
				{
					textObject = new TextObject("{=CvcV0DWt}By my blood… Damn, that hurts. I think I'm all right, though. Thank you.", null);
				}
				else
				{
					textObject = new TextObject("{=h46iGLj0}Are you all right? One on three aren't the worst odds I've faced, but even so, that could have gone either way. I owe you my thanks.", null);
				}
				TextObjectExtensions.SetCharacterProperties(textObject, "QUEST_GIVER", NavalStorylineData.Gangradir.CharacterObject, false);
				TextObjectExtensions.SetCharacterProperties(textObject, "PLAYER", Hero.MainHero.CharacterObject, false);
				MBTextManager.SetTextVariable("START_LINE", textObject, false);
			}
			return flag;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000093D2 File Offset: 0x000075D2
		private bool initial_port_fight_success_dialog_player_options_1_condition()
		{
			return true;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000093D5 File Offset: 0x000075D5
		private bool initial_port_fight_success_dialog_player_options_1_clickable_condition(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			return !this._initialPortFightSuccessDialogPlayerOption1Selected;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000093E7 File Offset: 0x000075E7
		private void initial_port_fight_success_dialog_player_options_1_on_consequence()
		{
			this._initialPortFightSuccessDialogPlayerOption1Selected = true;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000093F0 File Offset: 0x000075F0
		private bool initial_port_fight_success_dialog_player_options_2_condition()
		{
			return true;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000093F3 File Offset: 0x000075F3
		private bool initial_port_fight_success_dialog_player_options_2_clickable_condition(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			return !this._initialPortFightSuccessDialogPlayerOption2Selected;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00009405 File Offset: 0x00007605
		private void initial_port_fight_success_dialog_player_options_2_on_consequence()
		{
			this._initialPortFightSuccessDialogPlayerOption2Selected = true;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000940E File Offset: 0x0000760E
		private bool initial_port_fight_success_dialog_player_options_3_condition()
		{
			return this._initialPortFightSuccessDialogPlayerOption2Selected;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00009416 File Offset: 0x00007616
		private bool initial_port_fight_success_dialog_player_options_3_clickable_condition(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			return !this._initialPortFightSuccessDialogPlayerOption4Selected;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00009428 File Offset: 0x00007628
		private void initial_port_fight_success_dialog_player_options_3_on_consequence()
		{
			this._initialPortFightSuccessDialogPlayerOption4Selected = true;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009431 File Offset: 0x00007631
		private bool initial_port_fight_success_dialog_continue_condition()
		{
			return this._initialPortFightSuccessDialogPlayerOption1Selected && this._initialPortFightSuccessDialogPlayerOption2Selected && this._initialPortFightSuccessDialogPlayerOption4Selected;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000944C File Offset: 0x0000764C
		private void SpawnPortQuestGiver()
		{
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(NavalStorylineData.Gangradir.CharacterObject.Race, "_settlement");
			LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(NavalStorylineData.Gangradir.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, 0, null, true, false, null, false, false, true, null, false);
			LocationComplex.Current.GetLocationWithId("center").AddCharacter(locationCharacter);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000094D9 File Offset: 0x000076D9
		private void OnQuestGiverSaved()
		{
			Mission.Current.GetMissionBehavior<NavalStorylineAlleyFightMissionController>().OnConversationEnded();
			LocationComplex.Current.RemoveCharacterIfExists(NavalStorylineData.Gangradir);
			NavalDLCEvents.Instance.OnGangradirSaved();
			NavalStorylineData.Gangradir.SetHasMet();
			this.OnFightMissionFinalized();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009513 File Offset: 0x00007713
		private void OnNavalTutorialSkipped()
		{
			Mission mission = Mission.Current;
			if (mission != null)
			{
				NavalStorylineAlleyFightMissionController missionBehavior = mission.GetMissionBehavior<NavalStorylineAlleyFightMissionController>();
				if (missionBehavior != null)
				{
					missionBehavior.OnConversationEnded();
				}
			}
			NavalStorylineData.Gangradir.SetHasMet();
			this.OnFightMissionFinalized();
			NavalDLCEvents.Instance.OnNavalStorylineTutorialSkipped();
		}

		// Token: 0x040000A1 RID: 161
		private const string PortFightEnemyTroopStringId = "gangster_3";

		// Token: 0x040000A2 RID: 162
		private NavalStorylineFirstActCampaignBehavior.PortFightState _portFightState;

		// Token: 0x040000A3 RID: 163
		private bool _initialPortFightSuccessDialogPlayerOption1Selected;

		// Token: 0x040000A4 RID: 164
		private bool _initialPortFightSuccessDialogPlayerOption2Selected;

		// Token: 0x040000A5 RID: 165
		private bool _initialPortFightSuccessDialogPlayerOption4Selected;

		// Token: 0x0200016F RID: 367
		private enum PortFightState
		{
			// Token: 0x04000B46 RID: 2886
			None,
			// Token: 0x04000B47 RID: 2887
			FightMissionStarted,
			// Token: 0x04000B48 RID: 2888
			FightMissionWon,
			// Token: 0x04000B49 RID: 2889
			FightShouldContinue,
			// Token: 0x04000B4A RID: 2890
			ReadyToBeFinalized
		}

		// Token: 0x02000170 RID: 368
		public class NavalStorylineFirstActCampaignBehaviorTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x060016DD RID: 5853 RVA: 0x0009D4E2 File Offset: 0x0009B6E2
			public NavalStorylineFirstActCampaignBehaviorTypeDefiner() : base(370000)
			{
			}

			// Token: 0x060016DE RID: 5854 RVA: 0x0009D4EF File Offset: 0x0009B6EF
			protected override void DefineEnumTypes()
			{
				base.AddEnumDefinition(typeof(NavalStorylineFirstActCampaignBehavior.PortFightState), 1, null);
			}
		}
	}
}
