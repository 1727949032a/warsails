using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.Storyline.Quests;
using SandBox.GameComponents;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x0200006E RID: 110
	public class NavalStorylineCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000766 RID: 1894 RVA: 0x00033658 File Offset: 0x00031858
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			if (NavalStorylineData.Gangradir.IsDisabled || NavalStorylineData.Gangradir.IsNotSpawned)
			{
				NavalStorylineData.Gangradir.ChangeState(1);
			}
			if (NavalStorylineData.Gangradir.PartyBelongedTo == null && NavalStorylineData.Gangradir.StayingInSettlement == null)
			{
				EnterSettlementAction.ApplyForCharacterOnly(NavalStorylineData.Gangradir, NavalStorylineData.HomeSettlement);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000336B0 File Offset: 0x000318B0
		public override void RegisterEvents()
		{
			if (!this._isNavalStorylineCanceled)
			{
				CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				CampaignEvents.OnHeirSelectionOverEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeirSelectionOver));
				CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.CanHeroDie));
				CampaignEvents.CanHeroBecomePrisonerEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHeroBecomePrisoner));
				CampaignEvents.CanHaveCampaignIssuesEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHaveCampaignIssues));
				CampaignEvents.OnMobilePartyNavigationStateChangedEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyNavigationStateChanged));
				CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
				CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
				CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
				CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
				NavalDLCEvents.OnNavalStorylineTutorialSkippedEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineSkipped));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
				CampaignEvents.AfterMissionStarted.AddNonSerializedListener(this, new Action<IMission>(this.AfterMissionStarted));
				CampaignEvents.MissionTickEvent.AddNonSerializedListener(this, new Action<float>(this.MissionTickEvent));
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00033821 File Offset: 0x00031A21
		private void MissionTickEvent(float dt)
		{
			if (this._removeCrimeHandler)
			{
				this.RemoveCrimeHandler(Mission.Current);
				this._removeCrimeHandler = false;
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00033840 File Offset: 0x00031A40
		private void AfterMissionStarted(IMission mission)
		{
			if (this._isNavalStorylineActive && LocationComplex.Current != null && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && Campaign.Current.Models.CrimeModel.IsPlayerCrimeRatingSevere(Settlement.CurrentSettlement.MapFaction))
			{
				this._removeCrimeHandler = true;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00033896 File Offset: 0x00031A96
		private void OnNavalStorylineCanceled()
		{
			this._isNavalStorylineCanceled = true;
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000338AC File Offset: 0x00031AAC
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty && NavalStorylineData.Gangradir.StayingInSettlement == settlement && settlement.StringId.Equals("castle_village_N7_2"))
			{
				Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(NavalStorylineData.Gangradir.CharacterObject.Race, "_settlement");
				ValueTuple<string, Monster> valueTuple = new ValueTuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, NavalStorylineData.Gangradir.CharacterObject.IsFemale, "_lord"), monsterWithSuffix);
				IFaction mapFaction = NavalStorylineData.Gangradir.MapFaction;
				uint num = (mapFaction != null) ? mapFaction.Color : 4291609515U;
				IFaction mapFaction2 = NavalStorylineData.Gangradir.MapFaction;
				uint num2 = (mapFaction2 != null) ? mapFaction2.Color : 4291609515U;
				AgentData agentData = new AgentData(new SimpleAgentOrigin(NavalStorylineData.Gangradir.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(valueTuple.Item2).NoHorses(true).ClothingColor1(num).ClothingColor2(num2);
				LocationComplex.Current.GetLocationWithId("village_center").AddCharacter(new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_notable", true, 1, valueTuple.Item1, true, false, null, false, false, true, null, false));
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000339E0 File Offset: 0x00031BE0
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails details)
		{
			NavalStorylineQuestBase navalStorylineQuestBase;
			if ((navalStorylineQuestBase = (quest as NavalStorylineQuestBase)) != null && navalStorylineQuestBase.WillProgressStoryline)
			{
				if (details == 2)
				{
					this.ChangeNavalStorylineActivity(false);
					return;
				}
				new ReturnToBaseQuest("naval_storyline_return_to_base", NavalStorylineData.Gangradir).StartQuest();
				this._lastCompletedStorylineStage = navalStorylineQuestBase.Stage;
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00033A2B File Offset: 0x00031C2B
		private void CanHeroBecomePrisoner(Hero hero, ref bool result)
		{
			if (this._isNavalStorylineActive && NavalStorylineData.IsNavalStorylineHero(hero))
			{
				result = false;
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00033A40 File Offset: 0x00031C40
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party == MobileParty.MainParty && this._isNavalStorylineActive && !MobileParty.MainParty.IsCurrentlyAtSea)
			{
				this.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00033A65 File Offset: 0x00031C65
		private void OnMobilePartyNavigationStateChanged(MobileParty mobileParty)
		{
			if (this._isNavalStorylineActive && mobileParty.IsMainParty && !mobileParty.IsCurrentlyAtSea && PlayerEncounter.EncounterSettlement == null)
			{
				this.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00033A8D File Offset: 0x00031C8D
		private void OnHeirSelectionOver(Hero hero)
		{
			if (this._isNavalStorylineActive)
			{
				this.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00033A9E File Offset: 0x00031C9E
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
			this.AddDialogues();
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00033AAD File Offset: 0x00031CAD
		private void AddDialogues()
		{
			this.AddGangradirSeaDefaultConversations();
			this.AddGangradirTownDefaultConversations();
			this.AddGangradirStorylineActivationNotPossibleConversation();
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00033AC4 File Offset: 0x00031CC4
		private void AddGangradirSeaDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=0zTShzbi}Keep an eye on the horizon, and look for sails.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && Settlement.CurrentSettlement == null && MobileParty.MainParty.IsCurrentlyAtSea && Hero.OneToOneConversationHero.PartyBelongedTo == MobileParty.MainParty).CloseDialog(), null);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00033B28 File Offset: 0x00031D28
		private void AddGangradirTownDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=Si6F4bdz}I'm waiting for more news. Soon, I may have more to tell you.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && Settlement.CurrentSettlement != null).CloseDialog(), null);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00033B8C File Offset: 0x00031D8C
		private void AddGangradirStorylineActivationNotPossibleConversation()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 30000).NpcLine("{=njVdva7h}This isn't the right time to pursue our war against the Sea Hounds, but believe me, I am not about to abandon it.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !NavalStorylineData.IsStorylineActivationPossible()).PlayerLine("{=KrsZJv1e}I shall return, hopefully under better circumstances.", null, null, null).CloseDialog(), null);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00033BFC File Offset: 0x00031DFC
		private void home_settlement_encounter_init(MenuCallbackArgs args)
		{
			TextObject textObject = new TextObject("{=lqy3wHWi}You have returned to Ostican harbor. Gunnar takes his leave to see if any new information about the Sea Hounds has arrived, or any new allies to join you in your fight. He tells you to look for him in the harbor when you are ready to proceed.", null);
			if (this._isFirstReturnToOstican)
			{
				textObject = new TextObject("{=7UmbvMKi}You return to Ostican harbor, and tie your ship up at the pier. Besides the Vlandian traders and fishing vessels lies a small Nordic longship. Gunnar tells you that some of his comrades have responded to his call to hunt the Sea Hounds. He tells you he needs to dictate a letter to some others, and asks you to meet him later in the port.", null);
			}
			MBTextManager.SetTextVariable("MENU_TEXT", textObject, false);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00033C38 File Offset: 0x00031E38
		private void leave_on_consequence(MenuCallbackArgs args)
		{
			if (this._isFirstReturnToOstican)
			{
				this._isFirstReturnToOstican = false;
			}
			Settlement settlement = Settlement.CurrentSettlement ?? PlayerEncounter.EncounterSettlement;
			bool flag;
			bool flag2;
			GameMenu.SwitchToMenu(MobileParty.MainParty.HasNavalNavigationCapability ? "naval_town_outside" : Campaign.Current.Models.EncounterGameMenuModel.GetEncounterMenu(PartyBase.MainParty, settlement.Party, ref flag, ref flag2));
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00033C9E File Offset: 0x00031E9E
		private bool leave_on_condition(MenuCallbackArgs args)
		{
			args.Tooltip = new TextObject("{=wmTjX28f}This will exit story mode and return you to the Sandbox. You can continue the storyline later by talking to Gunnar in the port again.", null);
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00033CBC File Offset: 0x00031EBC
		private void AddGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("naval_storyline_encounter_blocking", "{=LptlZGpR}The seas are rough, and it is difficult to bring your ship within hailing distance. Gunnar urges you not to waste time here, as you are in some haste.", new OnInitDelegate(this.virtual_encounter_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter_blocking", "continue", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_encounter_end_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_outside_town", "{MENU_TEXT}", new OnInitDelegate(this.home_settlement_encounter_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_outside_town", "talk_to_gunnar", "{=fJP8DJcB}Talk to Gunnar in port", new GameMenuOption.OnConditionDelegate(this.talk_to_gunnar_on_condition), new GameMenuOption.OnConsequenceDelegate(this.talk_to_gunnar_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_outside_town", "continue", "{=qusdJ7nu}Return to your party", new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.leave_on_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_encounter_meeting", "{=!}.", new OnInitDelegate(this.game_menu_naval_storyline_encounter_meeting_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenu("naval_storyline_encounter", "{=!}{ENCOUNTER_TEXT}", new OnInitDelegate(this.game_menu_naval_storyline_encounter_on_init), 4, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter", "attack", "{=zxMOqlhs}Attack", new GameMenuOption.OnConditionDelegate(this.game_menu_naval_storyline_encounter_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_naval_storyline_encounter_attack_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter", "leave", "{=2YYRyrOO}Leave...", new GameMenuOption.OnConditionDelegate(this.game_menu_naval_storyline_encounter_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_naval_storyline_encounter_leave_on_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_join_encounter", "{=jKWJpIES}{JOIN_ENCOUNTER_TEXT}. You decide to...", new OnInitDelegate(this.game_menu_join_naval_storyline_encounter_on_init), 0, 0, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_help_attackers", "{=h3yEHb4U}Help {ATTACKER}.", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_help_attackers_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_help_attackers_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_help_defenders", "{=FwIgakj8}Help {DEFENDER}.", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_help_defenders_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_help_defenders_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_leave", "{=!}{LEAVE_TEXT}", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_leave_no_army_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_leave_on_condition), false, -1, false, null);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00033EEC File Offset: 0x000320EC
		private void game_menu_naval_storyline_encounter_meeting_on_init(MenuCallbackArgs args)
		{
			if (PlayerEncounter.Current == null || ((PlayerEncounter.Battle == null || PlayerEncounter.Battle.AttackerSide.LeaderParty == PartyBase.MainParty || PlayerEncounter.Battle.DefenderSide.LeaderParty == PartyBase.MainParty) && !PlayerEncounter.MeetingDone))
			{
				PlayerEncounter.DoMeeting();
				return;
			}
			if (PlayerEncounter.LeaveEncounter)
			{
				PlayerEncounter.Finish(true);
				return;
			}
			if (PlayerEncounter.Battle == null)
			{
				PlayerEncounter.StartBattle();
			}
			if (PlayerEncounter.BattleChallenge)
			{
				GameMenu.SwitchToMenu("duel_starter_menu");
				return;
			}
			MBTextManager.SetTextVariable("ENCOUNTER_TEXT", GameTexts.FindText("str_you_have_encountered_PARTY", null), false);
			GameMenu.SwitchToMenu("naval_storyline_encounter");
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00033F90 File Offset: 0x00032190
		private void game_menu_naval_storyline_encounter_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetPanelSound("event:/ui/panels/battle/slide_in");
			if (PlayerEncounter.Battle == null)
			{
				if (MobileParty.MainParty.MapEvent != null)
				{
					PlayerEncounter.Init();
				}
				else
				{
					PlayerEncounter.StartBattle();
				}
			}
			PlayerEncounter.Update();
			if (PlayerEncounter.Current == null)
			{
				Campaign.Current.SaveHandler.SignalAutoSave();
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00033FE8 File Offset: 0x000321E8
		private bool game_menu_naval_storyline_encounter_attack_on_condition(MenuCallbackArgs args)
		{
			MenuCallbackArgs menuCallbackArgs = new MenuCallbackArgs(args.MapState, TextObject.GetEmpty());
			CampaignBattleResult campaignBattleResult = PlayerEncounter.CampaignBattleResult;
			if (campaignBattleResult != null && !campaignBattleResult.PlayerVictory && Hero.MainHero.IsWounded && !PlayerEncounter.PlayerSurrender)
			{
				PlayerEncounter.PlayerSurrender = true;
				PlayerEncounter.Update();
				return false;
			}
			if (MenuHelper.EncounterOrderAttackCondition(menuCallbackArgs) && Hero.MainHero.HitPoints < Hero.MainHero.WoundedHealthLimit + 1)
			{
				Hero.MainHero.HitPoints = Hero.MainHero.WoundedHealthLimit + 1;
			}
			MenuHelper.CheckEnemyAttackableHonorably(args);
			return MenuHelper.EncounterAttackCondition(args);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0003407E File Offset: 0x0003227E
		private void game_menu_naval_storyline_encounter_attack_on_consequence(MenuCallbackArgs args)
		{
			MenuHelper.EncounterAttackConsequence(args);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00034086 File Offset: 0x00032286
		private bool game_menu_naval_storyline_encounter_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00034091 File Offset: 0x00032291
		private void game_menu_naval_storyline_encounter_leave_on_consequence(MenuCallbackArgs args)
		{
			MenuHelper.EncounterLeaveConsequence();
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00034098 File Offset: 0x00032298
		private void game_menu_join_naval_storyline_encounter_on_init(MenuCallbackArgs args)
		{
			MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
			PartyBase leaderParty = encounteredBattle.GetLeaderParty(1);
			PartyBase leaderParty2 = encounteredBattle.GetLeaderParty(0);
			if (leaderParty.IsMobile && leaderParty.MobileParty.Army != null)
			{
				MBTextManager.SetTextVariable("ATTACKER", leaderParty.MobileParty.ArmyName, false);
			}
			else
			{
				MBTextManager.SetTextVariable("ATTACKER", leaderParty.Name, false);
			}
			if (leaderParty2.IsMobile && leaderParty2.MobileParty.Army != null)
			{
				MBTextManager.SetTextVariable("DEFENDER", leaderParty2.MobileParty.ArmyName, false);
			}
			else
			{
				MBTextManager.SetTextVariable("DEFENDER", leaderParty2.Name, false);
			}
			MBTextManager.SetTextVariable("JOIN_ENCOUNTER_TEXT", GameTexts.FindText("str_come_across_battle", null), false);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0003414B File Offset: 0x0003234B
		private void game_menu_join_naval_storyline_encounter_leave_on_condition(MenuCallbackArgs args)
		{
			PlayerEncounter.Finish(true);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00034153 File Offset: 0x00032353
		private bool game_menu_join_naval_storyline_encounter_help_attackers_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 23;
			return PlayerEncounter.EncounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 1);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0003416D File Offset: 0x0003236D
		private void game_menu_join_naval_storyline_encounter_help_attackers_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.JoinBattle(1);
			GameMenu.SwitchToMenu("naval_storyline_encounter");
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0003417F File Offset: 0x0003237F
		private bool game_menu_join_naval_storyline_encounter_help_defenders_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 23;
			return PlayerEncounter.EncounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, 0);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00034199 File Offset: 0x00032399
		private void game_menu_join_naval_storyline_encounter_help_defenders_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.JoinBattle(0);
			GameMenu.ActivateGameMenu("naval_storyline_encounter");
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000341AB File Offset: 0x000323AB
		private bool game_menu_join_naval_storyline_encounter_leave_no_army_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			MBTextManager.SetTextVariable("LEAVE_TEXT", "{=ebUwP3Q3}Don't get involved.", false);
			return true;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000341C6 File Offset: 0x000323C6
		[GameMenuInitializationHandler("naval_storyline_encounter")]
		private static void game_menu_naval_storyline_encounter_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000341D8 File Offset: 0x000323D8
		[GameMenuInitializationHandler("naval_storyline_encounter_meeting")]
		private static void game_menu_naval_storyline_encounter_meeting_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000341EC File Offset: 0x000323EC
		[GameMenuInitializationHandler("naval_storyline_join_encounter")]
		private static void game_menu_naval_storyline_join_encounter_on_init_background(MenuCallbackArgs args)
		{
			string encounterCultureBackgroundMesh = MenuHelper.GetEncounterCultureBackgroundMesh(PlayerEncounter.EncounteredParty.MapFaction.Culture);
			args.MenuContext.SetBackgroundMeshName(encounterCultureBackgroundMesh);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0003421C File Offset: 0x0003241C
		private void talk_to_gunnar_on_consequence(MenuCallbackArgs args)
		{
			this.leave_on_consequence(args);
			Mission mission;
			if (LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null)
			{
				mission = (Mission)PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("port"), null, NavalStorylineData.Gangradir.CharacterObject, null);
			}
			else
			{
				Location locationWithId = NavalStorylineData.HomeSettlement.LocationComplex.GetLocationWithId("port");
				mission = (Mission)CampaignMission.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, true, false, false, false, true), new ConversationCharacterData(NavalStorylineData.Gangradir.CharacterObject, PartyBase.MainParty, true, true, false, false, false, true), locationWithId.GetSceneName(NavalStorylineData.HomeSettlement.Town.GetWallLevel()), "", false);
			}
			this.RemoveCrimeHandler(mission);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000342DE File Offset: 0x000324DE
		[GameMenuInitializationHandler("naval_storyline_encounter_blocking")]
		private static void naval_storyline_encounter_meeting_blocking_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName(SettlementHelper.FindNearestHideoutToMobileParty(MobileParty.MainParty, 3, null).WaitMeshName);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000342FC File Offset: 0x000324FC
		private void RemoveCrimeHandler(Mission mission)
		{
			MissionCrimeHandler missionBehavior = mission.GetMissionBehavior<MissionCrimeHandler>();
			if (missionBehavior != null)
			{
				mission.RemoveMissionBehavior(missionBehavior);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0003431A File Offset: 0x0003251A
		[GameMenuInitializationHandler("naval_storyline_outside_town")]
		private static void naval_storyline_outside_town_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName(NavalStorylineData.HomeSettlement.SettlementComponent.WaitMeshName);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00034336 File Offset: 0x00032536
		private bool talk_to_gunnar_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return true;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00034340 File Offset: 0x00032540
		private void virtual_encounter_end_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Finish(true);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00034348 File Offset: 0x00032548
		private void virtual_encounter_init(MenuCallbackArgs args)
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0003434A File Offset: 0x0003254A
		private void CanHaveCampaignIssues(Hero hero, ref bool result)
		{
			if (NavalStorylineData.IsNavalStorylineHero(hero))
			{
				result = false;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00034357 File Offset: 0x00032557
		private void OnNavalStorylineSkipped()
		{
			this._lastCompletedStorylineStage = NavalStorylineData.NavalStorylineStage.Act2;
			this._isTutorialSkipped = true;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00034368 File Offset: 0x00032568
		private void Tick(float dt)
		{
			if (!this._inquiryFired && !MobileParty.MainParty.IsInRaftState && this._isNavalStorylineActive && MobileParty.MainParty.IsCurrentlyAtSea && MobileParty.MainParty.IsTransitionInProgress)
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=461jcc87}Leaving Story Mode", null).ToString(), new TextObject("{=dV92VE8i}When you leave story mode, you will be returned to Ostican. You can speak to Gunnar in port to try again later. Do you wish to continue?", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.OnAcceptDeactivatingNavalStoryline), new Action(this.OnRejectDeactivatingNavalStoryline), "", 0f, null, null, null), true, false);
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00034425 File Offset: 0x00032625
		private void OnAcceptDeactivatingNavalStoryline()
		{
			this._inquiryFired = true;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0003442E File Offset: 0x0003262E
		private void OnRejectDeactivatingNavalStoryline()
		{
			MobileParty.MainParty.SetMoveModeHold();
			MobileParty.MainParty.CancelNavigationTransition();
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00034444 File Offset: 0x00032644
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_isActive", ref this._isNavalStorylineActive);
			dataStore.SyncData<TroopRoster>("_troops", ref this._troops);
			dataStore.SyncData<List<Ship>>("_ships", ref this._ships);
			dataStore.SyncData<TroopRoster>("_prisoners", ref this._prisoners);
			dataStore.SyncData<bool>("_inquiryFired", ref this._inquiryFired);
			dataStore.SyncData<AnchorPoint>("_cachedAnchor", ref this._cachedAnchor);
			dataStore.SyncData<NavalStorylineData.NavalStorylineStage>("_storylineStage", ref this._lastCompletedStorylineStage);
			dataStore.SyncData<bool>("_isNavalStorylineCanceled", ref this._isNavalStorylineCanceled);
			dataStore.SyncData<bool>("_isFirstReturnToOstican", ref this._isFirstReturnToOstican);
			dataStore.SyncData<bool>("_isTutorialSkipped", ref this._isTutorialSkipped);
			dataStore.SyncData<int>("_foodStage", ref this._foodStage);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00034517 File Offset: 0x00032717
		public bool IsNavalStorylineActive()
		{
			return this._isNavalStorylineActive;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0003451F File Offset: 0x0003271F
		private void CanHeroDie(Hero hero, KillCharacterAction.KillCharacterActionDetail causeOfDeath, ref bool result)
		{
			if (!this._isNavalStorylineCanceled && NavalStorylineData.IsNavalStorylineHero(hero) && !NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5))
			{
				result = false;
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0003453C File Offset: 0x0003273C
		public NavalStorylineData.NavalStorylineStage GetNavalStorylineStage()
		{
			return this._lastCompletedStorylineStage;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00034544 File Offset: 0x00032744
		public bool GetIsNavalStorylineCanceled()
		{
			return this._isNavalStorylineCanceled;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0003454C File Offset: 0x0003274C
		public bool IsTutorialSkipped()
		{
			return this._isTutorialSkipped;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00034554 File Offset: 0x00032754
		public void ChangeNavalStorylineActivity(bool activity)
		{
			if (this._isNavalStorylineActive != activity)
			{
				this._isNavalStorylineActive = activity;
				this.OnActivityChanged(this._isNavalStorylineActive);
			}
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00034574 File Offset: 0x00032774
		private void OnActivityChanged(bool newState)
		{
			this._inquiryFired = false;
			if (newState)
			{
				this.CacheTroopsAndShips();
			}
			else
			{
				this.ClearRosters();
				this.GetTroopsAndShipsFromCache();
				NavalStorylineData.TeleportMainHeroAndGangradirBackToBase();
			}
			MobileParty.MainParty.MemberRoster.UpdateVersion();
			NavalDLCEvents.Instance.OnNavalStorylineActivityChanged(newState);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x000345B4 File Offset: 0x000327B4
		public void GiveProvisionsToPlayer()
		{
			int num = (int)(this._lastCompletedStorylineStage + 1);
			if (this._foodStage < num)
			{
				this.GiveProvisionsToPlayerInternal();
				this._foodStage = (int)(this._lastCompletedStorylineStage + 1);
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000345E8 File Offset: 0x000327E8
		private void GiveProvisionsToPlayerInternal()
		{
			float num = (float)MobileParty.MainParty.ItemRoster.TotalFood / MathF.Abs(MobileParty.MainParty.FoodChange);
			float num2 = 3.5f;
			int num3 = (int)(num2 * MathF.Abs(MobileParty.MainParty.FoodChange));
			if (num3 > 0)
			{
				ItemRosterElement itemRosterElement;
				itemRosterElement..ctor(DefaultItems.Grain, num3, null);
				MobileParty.MainParty.ItemRoster.Add(itemRosterElement);
			}
			int num4 = (int)((float)MobileParty.MainParty.TotalWage * num2);
			num4 = (int)(Math.Round((double)((float)num4 / 100f)) * 100.0);
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, num4, false);
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=wJefidrb}Gunnar has secured some provisions for the journey.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x000346BC File Offset: 0x000328BC
		private void GetTroopsAndShipsFromCache()
		{
			MBList<TroopRosterElement> troopRoster = this._troops.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character.IsHero)
				{
					troopRosterElement.Character.HeroObject.ChangeState(1);
				}
				MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, troopRosterElement.Number, false, troopRosterElement.WoundedNumber, 0, true, -1);
			}
			MBList<TroopRosterElement> troopRoster2 = this._prisoners.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				if (troopRosterElement2.Character.IsHero)
				{
					troopRosterElement2.Character.HeroObject.ChangeState(3);
				}
				MobileParty.MainParty.PrisonRoster.AddToCounts(troopRosterElement2.Character, troopRosterElement2.Number, false, troopRosterElement2.WoundedNumber, 0, true, -1);
			}
			this._troops.Clear();
			this._prisoners.Clear();
			for (int k = this._ships.Count - 1; k >= 0; k--)
			{
				Ship ship = this._ships[k];
				ChangeShipOwnerAction.ApplyByTransferring(PartyBase.MainParty, ship);
			}
			if (this._cachedAnchor != null)
			{
				MobileParty.MainParty.SetAnchor(this._cachedAnchor);
				this._cachedAnchor = null;
			}
			else
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
			this._ships.Clear();
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00034834 File Offset: 0x00032A34
		private void ClearRosters()
		{
			MBList<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character != CharacterObject.PlayerCharacter)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, -troopRosterElement.Number, false, -troopRosterElement.WoundedNumber, 0, true, -1);
				}
				if (troopRosterElement.Character.IsHero)
				{
					foreach (IMissionPlayerFollowerHandler missionPlayerFollowerHandler in Campaign.Current.CampaignBehaviorManager.GetBehaviors<IMissionPlayerFollowerHandler>())
					{
						missionPlayerFollowerHandler.RemoveFollowingHero(troopRosterElement.Character.HeroObject);
					}
				}
			}
			MBList<TroopRosterElement> troopRoster2 = MobileParty.MainParty.PrisonRoster.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				MobileParty.MainParty.PrisonRoster.AddToCounts(troopRosterElement2.Character, -troopRosterElement2.Number, false, -troopRosterElement2.WoundedNumber, 0, true, -1);
			}
			for (int k = PartyBase.MainParty.Ships.Count - 1; k >= 0; k--)
			{
				DestroyShipAction.Apply(PartyBase.MainParty.Ships[k]);
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000349A0 File Offset: 0x00032BA0
		private void CacheTroopsAndShips()
		{
			MBList<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character != CharacterObject.PlayerCharacter)
				{
					this._troops.Add(troopRosterElement);
					if (troopRosterElement.Character.IsHero)
					{
						troopRosterElement.Character.HeroObject.ChangeState(6);
					}
					MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(i, -troopRosterElement.Number, -troopRosterElement.WoundedNumber, 0, true);
				}
			}
			MBList<TroopRosterElement> troopRoster2 = MobileParty.MainParty.PrisonRoster.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				this._prisoners.Add(troopRosterElement2);
				if (troopRosterElement2.Character.IsHero)
				{
					troopRosterElement2.Character.HeroObject.ChangeState(6);
				}
				MobileParty.MainParty.PrisonRoster.AddToCountsAtIndex(j, -troopRosterElement2.Number, -troopRosterElement2.WoundedNumber, 0, true);
			}
			this._cachedAnchor = (MobileParty.MainParty.Anchor.IsValid ? new AnchorPoint(MobileParty.MainParty.Anchor) : null);
			for (int k = MobileParty.MainParty.Ships.Count - 1; k >= 0; k--)
			{
				Ship ship = MobileParty.MainParty.Ships[k];
				ship.Owner = null;
				this._ships.Add(ship);
			}
			MobileParty.MainParty.Anchor.ResetPosition();
		}

		// Token: 0x040004A2 RID: 1186
		private bool _isNavalStorylineActive;

		// Token: 0x040004A3 RID: 1187
		private bool _isNavalStorylineCanceled;

		// Token: 0x040004A4 RID: 1188
		private TroopRoster _troops = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x040004A5 RID: 1189
		private TroopRoster _prisoners = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x040004A6 RID: 1190
		private List<Ship> _ships = new List<Ship>();

		// Token: 0x040004A7 RID: 1191
		private bool _inquiryFired;

		// Token: 0x040004A8 RID: 1192
		private AnchorPoint _cachedAnchor;

		// Token: 0x040004A9 RID: 1193
		private NavalStorylineData.NavalStorylineStage _lastCompletedStorylineStage = NavalStorylineData.NavalStorylineStage.None;

		// Token: 0x040004AA RID: 1194
		private bool _isFirstReturnToOstican = true;

		// Token: 0x040004AB RID: 1195
		private bool _isTutorialSkipped;

		// Token: 0x040004AC RID: 1196
		private bool _removeCrimeHandler;

		// Token: 0x040004AD RID: 1197
		private int _foodStage = 1;
	}
}
