using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000034 RID: 52
	public class HuntDownTheEmiraAlFahdaAndTheCorsairsQuest : NavalStorylineQuestBase
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00018520 File Offset: 0x00016720
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00018528 File Offset: 0x00016728
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=kEyCQWh1}Hunt Down {HERO.NAME}", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0001854B File Offset: 0x0001674B
		private TextObject DescriptionLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=ezctGj6M}Find the corsair {HERO.NAME} and defeat her.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0001856E File Offset: 0x0001676E
		private TextObject MainCorsairShipSpawnedLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=BKlHaMZ6}Overtake and defeat {HERO.NAME} and her fleet.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00018591 File Offset: 0x00016791
		private TextObject QuestSucceededWithRansomLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=UvFN0bf1}You decided to accept {HERO.NAME}'s ransom money. ({GOLD_REWARD}{GOLD_ICON}).", null);
				textObject.SetTextVariable("GOLD_REWARD", 1000);
				return textObject;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000185AF File Offset: 0x000167AF
		private TextObject QuestSucceededWithReturnOfEmiraLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=DKA4tOwq}You decided to return {HERO.NAME} to her uncles alive.(+{RELATIONSHIP_REWARD} relationship with all notables in {SETTLEMENT_LINK}).", null);
				textObject.SetTextVariable("RELATIONSHIP_REWARD", 10);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest2TargetSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000185E0 File Offset: 0x000167E0
		private TextObject PlayerStartsQuestLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=pfIWdGnV}The corsairs appear to be scattered. Find them and take them, until you sight {HERO.NAME}.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00018603 File Offset: 0x00016803
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest2;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00018606 File Offset: 0x00016806
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_2_main_party_template";
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00018610 File Offset: 0x00016810
		public HuntDownTheEmiraAlFahdaAndTheCorsairsQuest(string questId, Hero questGiver, CampaignVec2 corsairSpawnPosition) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._willProgressStoryline = false;
			this._numberOfDefeatedCorsairParties = 0;
			this._corsairParties = new List<MobileParty>();
			this._bossCorsairParty = null;
			this._corsairSpawnPosition = corsairSpawnPosition;
			this._corsairHuntingGroundMarker = Campaign.Current.MapMarkerManager.CreateMapMarker(NavalStorylineData.CorsairBanner, new TextObject("{=QLrwlirp}Corsair Hunting Grounds", null), this._corsairSpawnPosition.AsVec3(), false, base.StringId);
			base.AddLog(this.DescriptionLogText, false);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00018697 File Offset: 0x00016897
		protected override void OnFinalizeInternal()
		{
			this.DestroyCorsairParties();
			GameEntity stormEntity = this._stormEntity;
			if (stormEntity == null)
			{
				return;
			}
			stormEntity.Remove(111);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000186B1 File Offset: 0x000168B1
		protected override void InitializeQuestOnGameLoadInternal()
		{
			this.SetDialogs();
			this.AddGameMenus();
			if (this._numberOfDefeatedCorsairParties == 2)
			{
				this.SpawnStormEntity();
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000186CE File Offset: 0x000168CE
		protected override void SetDialogs()
		{
			this.AddDialogsForFinalFight();
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000186D8 File Offset: 0x000168D8
		protected override void OnStartQuestInternal()
		{
			this.SetDialogs();
			this.AddGameMenus();
			this.SpawnCorsairParties();
			this._playerStartsQuestLog = base.AddDiscreteLog(this.PlayerStartsQuestLogText, new TextObject("{=87lAY6fw}Defeated corsair parties", null), this._numberOfDefeatedCorsairParties, 2, null, false);
			this._willProgressStoryline = true;
			base.AddTrackedObject(this._corsairHuntingGroundMarker);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00018730 File Offset: 0x00016930
		protected override void HourlyTick()
		{
			if (this._corsairHuntingGroundMarker.Position.Distance(MobileParty.MainParty.Position.AsVec3()) > 15f)
			{
				this._corsairHuntingGroundMarker.IsVisibleOnMap = true;
			}
			else
			{
				this._corsairHuntingGroundMarker.IsVisibleOnMap = false;
			}
			foreach (MobileParty mobileParty in this._corsairParties)
			{
				if (MBRandom.RandomFloat < 0.25f && mobileParty.IsActive && !mobileParty.IsMoving && !mobileParty.Ai.IsDisabled)
				{
					CampaignVec2 campaignVec = NavigationHelper.FindReachablePointAroundPosition(this._corsairSpawnPosition, 2, 10f, 3f, false);
					mobileParty.SetMoveGoToPoint(campaignVec, 2);
				}
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00018810 File Offset: 0x00016A10
		protected override void IsNavalQuestPartyInternal(PartyBase party, NavalStorylinePartyData data)
		{
			if (this._corsairParties.Any((MobileParty c) => c.Party == party))
			{
				PartyTemplateObject @object = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_2_corsair_generic_template_" + (party.Id.Contains("0") ? 0 : 1));
				data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(@object).ResultNumber;
				data.IsQuestParty = true;
			}
			else if (this._bossCorsairParty != null && this._bossCorsairParty.Party == party)
			{
				PartyTemplateObject object2 = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_2_boss_corsair_template");
				data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(object2).ResultNumber + 1;
				data.IsQuestParty = true;
			}
			if (party == PartyBase.MainParty)
			{
				data.PartySize++;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00018904 File Offset: 0x00016B04
		protected override void OnCompleteWithSuccessInternal()
		{
			MobileParty.MainParty.MemberRoster.RemoveTroop(NavalStorylineData.Lahar.CharacterObject, 1, default(UniqueTroopDescriptor), 0);
			NavalStorylineData.Lahar.ChangeState(6);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00018940 File Offset: 0x00016B40
		protected override void OnFailedInternal()
		{
			MobileParty.MainParty.MemberRoster.RemoveTroop(NavalStorylineData.Lahar.CharacterObject, 1, default(UniqueTroopDescriptor), 0);
			NavalStorylineData.Lahar.ChangeState(6);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0001897C File Offset: 0x00016B7C
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.MapEventStarted.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, PartyBase>(this.OnMapEventStarted));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.BeforeGameMenuOpenedEvent.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnBeforeGameMenuOpened));
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00018A14 File Offset: 0x00016C14
		private void OnMapEventStarted(MapEvent mapEvent, PartyBase partyBase1, PartyBase partyBase2)
		{
			if (partyBase1.IsNavalStorylineQuestParty())
			{
				foreach (Ship ship in partyBase1.Ships)
				{
					ship.IsInvulnerable = false;
				}
			}
			if (partyBase2.IsNavalStorylineQuestParty())
			{
				foreach (Ship ship2 in partyBase2.Ships)
				{
					ship2.IsInvulnerable = false;
				}
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00018AB8 File Offset: 0x00016CB8
		private void OnShipOwnerChanged(Ship ship, PartyBase partyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail detail)
		{
			if (partyBase == PartyBase.MainParty && ship.IsInvulnerable)
			{
				ship.IsInvulnerable = false;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00018AD4 File Offset: 0x00016CD4
		private void AddGameMenus()
		{
			base.AddGameMenu("naval_storyline_act_3_quest_2_encounter_menu", new TextObject("{=YjcPI4pT}An east wind sweeps across the sea, bearing desert dust, and briefly obscures your vision. Soon after it lifts, you hear your lookouts shouting excitedly to you. They have spotted Fahda’s fleet, which appears to have been damaged by the gale. If you attack now, you may be able to sink the flagship before it can escape.", null), new OnInitDelegate(this.naval_storyline_act_3_quest_2_set_piece_encounter_menu_on_init), 4, 0);
			base.AddGameMenuOption("naval_storyline_act_3_quest_2_encounter_menu", "naval_storyline_act_3_quest_2_encounter_menu_continue", new TextObject("{=1r0tDsrR}Attack!", null), new GameMenuOption.OnConditionDelegate(this.naval_storyline_act_3_quest_2_set_piece_encounter_menu_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_act_3_quest_2_set_piece_encounter_menu_attack_on_consequence), false, -1);
			base.AddGameMenu("naval_storyline_act_3_quest_2_retry_menu", new TextObject("{=etH1IHNZ}You manage to put some distance between you and your enemies, and you have a moment to consider how to proceed.", null), new OnInitDelegate(this.naval_storyline_act_3_quest_2_set_piece_retry_menu_on_init), 0, 0);
			base.AddGameMenuOption("naval_storyline_act_3_quest_2_retry_menu", "try_again_option", new TextObject("{=YHMDy3lQ}Try again", null), new GameMenuOption.OnConditionDelegate(this.naval_storyline_act_3_quest_2_set_piece_retry_menu_retry_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_act_3_quest_2_set_piece_retry_menu_retry_on_consequence), false, -1);
			base.AddGameMenuOption("naval_storyline_act_3_quest_2_retry_menu", "leave_option", new TextObject("{=3sRdGQou}Leave", null), new GameMenuOption.OnConditionDelegate(this.naval_storyline_act_3_quest_2_set_piece_retry_menu_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_act_3_quest_2_set_piece_retry_menu_leave_on_consequence), true, -1);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00018BC8 File Offset: 0x00016DC8
		private void naval_storyline_act_3_quest_2_set_piece_retry_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			if (this._battleWon)
			{
				PlayerEncounter.Finish(true);
				this.RefreshShips(MobileParty.MainParty, Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>(this.MainPartyTemplateStringId));
				this.AddShipUpgradesForMainParty();
				NavalStorylineData.EmiraAlFahda.SetHasMet();
				NavalStorylineData.EmiraAlFahda.MakeWounded(null, 0);
				ConversationCharacterData conversationCharacterData = new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, true);
				ConversationCharacterData conversationCharacterData2;
				conversationCharacterData2..ctor(NavalStorylineData.EmiraAlFahda.CharacterObject, null, true, true, true, false, false, true);
				CampaignMission.OpenConversationMission(conversationCharacterData, conversationCharacterData2, "conversation_scene_sea_multi_agent", "", true);
				return;
			}
			this.RefreshParty(this._bossCorsairParty, Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_2_boss_corsair_template"));
			this.AddShipUpgradesForMainCorsairParty();
			this.RefreshParty(MobileParty.MainParty, Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>(this.MainPartyTemplateStringId));
			this.AddShipUpgradesForMainParty();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00018CBE File Offset: 0x00016EBE
		private void naval_storyline_act_3_quest_2_set_piece_retry_menu_leave_on_consequence(MenuCallbackArgs args)
		{
			base.CompleteQuestWithCancel(null);
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00018CCC File Offset: 0x00016ECC
		private bool naval_storyline_act_3_quest_2_set_piece_retry_menu_leave_on_condition(MenuCallbackArgs args)
		{
			args.Tooltip = new TextObject("{=wmTjX28f}This will exit story mode and return you to the Sandbox. You can continue the storyline later by talking to Gunnar in the port again.", null);
			args.optionLeaveType = 16;
			return !this._battleWon && this._battleStarted;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00018CF7 File Offset: 0x00016EF7
		private void naval_storyline_act_3_quest_2_set_piece_retry_menu_retry_on_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00018CFF File Offset: 0x00016EFF
		private bool naval_storyline_act_3_quest_2_set_piece_retry_menu_retry_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return !this._battleWon && this._battleStarted;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00018D18 File Offset: 0x00016F18
		private void naval_storyline_act_3_quest_2_set_piece_encounter_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00018D2A File Offset: 0x00016F2A
		private bool naval_storyline_act_3_quest_2_set_piece_encounter_menu_attack_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return !this._battleStarted && !this._battleWon;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00018D47 File Offset: 0x00016F47
		private void naval_storyline_act_3_quest_2_set_piece_encounter_menu_attack_on_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00018D50 File Offset: 0x00016F50
		private void OnBeforeGameMenuOpened(MenuCallbackArgs args)
		{
			MenuContext menuContext = args.MenuContext;
			string a;
			if (menuContext == null)
			{
				a = null;
			}
			else
			{
				GameMenu gameMenu = menuContext.GameMenu;
				a = ((gameMenu != null) ? gameMenu.StringId : null);
			}
			if (a == "naval_storyline_encounter_meeting" && NavalStorylineData.IsNavalStoryLineActive() && PlayerEncounter.EncounteredParty != null && PlayerEncounter.EncounteredParty.IsNavalStorylineQuestParty())
			{
				PlayerEncounter.SetMeetingDone();
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00018DA8 File Offset: 0x00016FA8
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (NavalStorylineData.IsNavalStoryLineActive() && PlayerEncounter.EncounteredParty != null && PlayerEncounter.EncounteredParty.IsNavalStorylineQuestParty())
			{
				MenuContext menuContext = args.MenuContext;
				string text;
				if (menuContext == null)
				{
					text = null;
				}
				else
				{
					GameMenu gameMenu = menuContext.GameMenu;
					text = ((gameMenu != null) ? gameMenu.StringId : null);
				}
				string a = text;
				MobileParty bossCorsairParty = this._bossCorsairParty;
				if (((bossCorsairParty != null) ? bossCorsairParty.Party : null) == PlayerEncounter.EncounteredParty)
				{
					if (a == "naval_storyline_encounter")
					{
						GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_2_encounter_menu");
						return;
					}
				}
				else
				{
					MBTextManager.SetTextVariable("ENCOUNTER_TEXT", new TextObject("{=XVCdua8m}One of your sharper-eyed sailors thinks he sees a ship. You stare at the horizon, and though at first it's hard to make out shapes against the choppy waves of the gulf, you eventually distinguish the unmistakable outline of a lateen sail. It's a corsair, and it's heading directly towards you. ", null), true);
				}
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00018E38 File Offset: 0x00017038
		private void OnMissionEnded(IMission mission)
		{
			if (Mission.Current.IsNavalBattle && PlayerEncounter.Current != null && PlayerEncounter.EncounteredParty != null)
			{
				MobileParty bossCorsairParty = this._bossCorsairParty;
				if (((bossCorsairParty != null) ? bossCorsairParty.Party : null) == PlayerEncounter.EncounteredParty)
				{
					if (PlayerEncounter.CampaignBattleResult != null && PlayerEncounter.CampaignBattleResult.BattleResolved)
					{
						if (PlayerEncounter.CampaignBattleResult.PlayerDefeat)
						{
							this._battleWon = false;
							return;
						}
						if (PlayerEncounter.CampaignBattleResult.PlayerVictory)
						{
							MobileParty bossCorsairParty2 = this._bossCorsairParty;
							if (((bossCorsairParty2 != null) ? bossCorsairParty2.Party : null) == PlayerEncounter.EncounteredParty)
							{
								this._battleWon = true;
								return;
							}
						}
					}
					else
					{
						if (PlayerEncounter.WinningSide == -1)
						{
							this._battleWon = false;
							return;
						}
						Debug.FailedAssert("unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.cs", "OnMissionEnded", 463);
					}
				}
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00018F00 File Offset: 0x00017100
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase partyBase)
		{
			if (NavalStorylineData.IsNavalStoryLineActive() && this._corsairParties.Contains(party) && partyBase == PartyBase.MainParty)
			{
				MBInformationManager.AddQuickInformation(new TextObject("{=MRX4gImP}So far so good, but there are still enemies about.", null), 0, NavalStorylineData.Gangradir.CharacterObject, null, "");
				this._numberOfDefeatedCorsairParties++;
				this._corsairParties.Remove(party);
				base.UpdateQuestTaskStage(this._playerStartsQuestLog, this._numberOfDefeatedCorsairParties);
				if (2 == this._numberOfDefeatedCorsairParties)
				{
					this.SpawnStormEntity();
					this.SpawnMainCorsairParty();
					base.AddLog(this.MainCorsairShipSpawnedLogText, false);
				}
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00018FA0 File Offset: 0x000171A0
		private void AddDialogsForFinalFight()
		{
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine(new TextObject("{=unOIbuqz}What have you done? Do you know who I am? I have allies who'll unthread your entrails from your guts and hang you with them from your own yardarm. I am queen of these waters, you fools, and those who practice piracy here without my permission end up chum to attract the sharks.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).Condition(new ConversationSentence.OnConditionDelegate(this.MultiAgentConversationCondition)).GenerateToken(ref text).GenerateToken(ref text2).GenerateToken(ref text3).GenerateToken(ref text4).GenerateToken(ref text5).NpcLine(new TextObject("{=xQunuNT9}My lady, we are not pirates. Rather, I am a man who has done many services for families such as your own in Quyaz. At present I am working for your uncles. I do not know what they intend to do with you, although I do not expect that a town that lives on trade will deal leniently with piracy.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).NpcLine(new TextObject("{=nyOUdUQI}Before we sail, however, I would like you to have a chat with my friend here. He wishes to know more about the Sea Hounds. He is seeking his kin who have been taken captive.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).NpcLine(new TextObject("{=LFLn7SJc}So you are on contract to deliver me alive to Quyaz, are you? I can tell you this, then - my lineage goes back to the founding of that city, and if you spill so much as a drop of my blood, your own shall be drained from your body like that of a horse-fish. As for the Sea Hounds, they are my allies and servants, and I shall not betray them to you.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(new TextObject("{=C88poDCA}How much are my uncles paying you, anyway? I have a chest of silver set aside for occasions such as this, and I suspect I could pay you more than they will. They are stingy men.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(new TextObject("{=C88poDCA}How much are my uncles paying you, anyway? I have a chest of silver set aside for occasions such as this, and I suspect I could pay you more than they will. They are stingy men.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).GotoDialogState(text).BeginPlayerOptions(text, true).PlayerOption(new TextObject("{=q3uOXLEO}I am here too, and I have no contract to deliver you anywhere alive.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).GotoDialogState(text2).PlayerOption(new TextObject("{=XfIbjoH8}You tell me all you know about the Sea Hounds and their dealings in slaves.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).GotoDialogState(text2).EndPlayerOptions().NpcLine(new TextObject("{=06AGZvSg}Are you threatening me? You won't get a single coin from my uncles if you harm me.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), text2, null).NpcLine(new TextObject("{=T0a3QpjV}Unlike Lahar, here, we have not shed our blood today merely for a part-share of a ransom, or to boost our standing with the merchants of Quyaz. You are an ally of the Sea Hounds, and it serves us well to make an example of you. Your life is forfeit unless you tell us something we can use.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).NpcLine(new TextObject("{=IPq1hnUG}How do I know that telling you about the Sea Hounds will save my life?", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, text3).BeginPlayerOptions(text3, false).PlayerOption(new TextObject("{=Su0h3ZMC}If you speak truthfully, you will live.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).GotoDialogState(text4).PlayerOption(new TextObject("{=9tmYkhb1}You'll just have to try and see.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), null, null).GotoDialogState(text4).EndPlayerOptions().NpcLine(new TextObject("{=w5GbjHDG}Purig, a leader among the Sea Hounds! I'll speak straight here - it gnaws at my gut to hear that he is prospering from his treachery.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), text4, null).NpcLine(new TextObject("{=C2OtgWn0}He acts as though the Sea Hounds have already crowned him their king. He demanded that I hunt for captives here in the south and sell them to him, promising to pay me with a huge store of silver that some new partners of his, a vile-looking gang of Vlandian pirates, hoped to steal from the merchants of Omor.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(new TextObject("{=Ex5CzHBt}We should get more information on this Omor silver. If we can stop these Vlandians it would deal a great blow to Purig, and we could possibly find out more about this northern anchorage, his captives, and maybe your sister.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(new TextObject("{=2bzElv6k}So that information is worth something to you, is it not? If we add in that ransom I mentioned, is it enough to buy my life and my freedom?", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsEmiraAlFahda), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(new TextObject("{=M24S1pEI}You know my preference, {PLAYER.NAME}. If I bring her back to Quyaz, I will ensure that you get some of the credit, but perhaps you prefer good cold silver to goodwill.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, text5).BeginPlayerOptions(text5, false).PlayerOption(new TextObject("{=VHbGnf4W}Return her to her uncles alive, as per your original understanding.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(new TextObject("{=7f9yXAvI}I accept your decision. Very well then…", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Consequence(delegate()
			{
				this.OnPlayerSelectsOption1();
			}).CloseDialog().PlayerOption(new TextObject("{=xpz9JFGK}The lady offers a fair ransom. Let us accept.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(new TextObject("{=7f9yXAvI}I accept your decision. Very well then…", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(new TextObject("{=cxG2qhbv}Listen. I have enjoyed our excursion, and hunting pirates is always good business. Though I must depart now to Quyaz, I would like to go hunting with you again. Gunnar tells me that you will be sailing from Ostican once you locate your next quarry. Hopefully I will see you there soon.", null), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Consequence(delegate()
			{
				this.OnPlayerSelectsOption2();
			}).CloseDialog().EndPlayerOptions().CloseDialog(), this);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000193F4 File Offset: 0x000175F4
		private void OnPlayerSelectsOption1()
		{
			foreach (Hero hero in NavalStorylineData.Act3Quest2TargetSettlement.Notables)
			{
				ChangeRelationAction.ApplyRelationChangeBetweenHeroes(Hero.MainHero, hero, 10, true);
			}
			base.AddLog(this.QuestSucceededWithReturnOfEmiraLogText, false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00019468 File Offset: 0x00017668
		private void OnPlayerSelectsOption2()
		{
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, 1000, false);
			base.AddLog(this.QuestSucceededWithRansomLogText, false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001948F File Offset: 0x0001768F
		private bool IsLahar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Lahar.CharacterObject;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000194A3 File Offset: 0x000176A3
		private bool IsGangradir(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gangradir.CharacterObject;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000194B7 File Offset: 0x000176B7
		private bool IsMainHero(IAgent agent)
		{
			return agent.Character == CharacterObject.PlayerCharacter;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000194C6 File Offset: 0x000176C6
		private bool IsEmiraAlFahda(IAgent agent)
		{
			return agent.Character == NavalStorylineData.EmiraAlFahda.CharacterObject;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000194DC File Offset: 0x000176DC
		private Agent SpawnGangradir()
		{
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gangradir.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Vec3 globalPosition = Mission.Current.Scene.FindEntityWithName("free_infantry_spawn_point_1").GlobalPosition;
			agentBuildData.InitialPosition(ref globalPosition);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec = Agent.Main.LookDirection.AsVec2;
			vec = vec.Normalized();
			agentBuildData2.InitialDirection(ref vec);
			agentBuildData.NoHorses(true);
			return Mission.Current.SpawnAgent(agentBuildData, false);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00019574 File Offset: 0x00017774
		private bool MultiAgentConversationCondition()
		{
			if (Hero.OneToOneConversationHero == NavalStorylineData.EmiraAlFahda && MobileParty.MainParty.IsCurrentlyAtSea && Mission.Current != null)
			{
				foreach (Agent agent in Mission.Current.GetNearbyAgents(Agent.Main.Position.AsVec2, 100f, new MBList<Agent>()))
				{
					if (agent.Character == NavalStorylineData.EmiraAlFahda.CharacterObject)
					{
						break;
					}
				}
				Agent item = this.SpawnLahar();
				Agent item2 = this.SpawnGangradir();
				Campaign.Current.ConversationManager.AddConversationAgents(new List<Agent>
				{
					item,
					item2
				}, true);
				return true;
			}
			return false;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00019654 File Offset: 0x00017854
		private Agent SpawnLahar()
		{
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Lahar.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Vec3 globalPosition = Mission.Current.Scene.FindEntityWithName("free_infantry_spawn_point_0").GlobalPosition;
			agentBuildData.InitialPosition(ref globalPosition);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec = Agent.Main.LookDirection.AsVec2;
			vec = vec.Normalized();
			agentBuildData2.InitialDirection(ref vec);
			agentBuildData.NoHorses(true);
			return Mission.Current.SpawnAgent(agentBuildData, false);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000196EC File Offset: 0x000178EC
		private void StartBattle()
		{
			this._battleWon = false;
			this._battleStarted = true;
			foreach (TroopRosterElement troopRosterElement in from troop in PartyBase.MainParty.MemberRoster.GetTroopRoster()
			where troop.Character.IsHero && troop.Character.HeroObject.IsWounded
			select troop)
			{
				troopRosterElement.Character.HeroObject.Heal(troopRosterElement.Character.HeroObject.WoundedHealthLimit - troopRosterElement.Character.HeroObject.HitPoints + 1, false);
			}
			PlayerEncounter.Finish(true);
			PlayerEncounter.Start();
			PlayerEncounter.Current.SetupFields(this._bossCorsairParty.Party, PartyBase.MainParty);
			PlayerEncounter.StartBattle();
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_3_quest_2");
			navalMissionInitializerTemplate.NeedsRandomTerrain = false;
			navalMissionInitializerTemplate.PlayingInCampaignMode = false;
			navalMissionInitializerTemplate.SceneHasMapPatch = false;
			NavalMissions.OpenNavalStorylineWoundedBeastBattleMission(navalMissionInitializerTemplate);
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_2_retry_menu");
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00019800 File Offset: 0x00017A00
		private void SpawnCorsairParties()
		{
			Clan clan = Clan.BanditFactions.FirstOrDefault((Clan x) => x.StringId == "southern_pirates");
			for (int i = 0; i < 2; i++)
			{
				PartyTemplateObject @object = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_2_corsair_generic_template_" + i);
				CampaignVec2 campaignVec = NavigationHelper.FindReachablePointAroundPosition(this._corsairSpawnPosition, 2, 5f, 3f, false);
				MobileParty mobileParty = BanditPartyComponent.CreateLooterParty("naval_corsair_" + i, clan, NavalStorylineData.Act3Quest2TargetSettlement, false, @object, campaignVec);
				mobileParty.Party.SetCustomName(new TextObject("{=H9MSGaRu}Corsairs", null));
				foreach (Ship ship in mobileParty.Ships)
				{
					this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.GenericEnemyShipUpgradePieces);
				}
				this.SetupCorsairParty(mobileParty);
				this._corsairParties.Add(mobileParty);
				mobileParty.RecentEventsMorale += 20f;
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00019930 File Offset: 0x00017B30
		private void SpawnMainCorsairParty()
		{
			NavalStorylineData.EmiraAlFahda.ChangeState(1);
			this._bossCorsairParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(this._corsairSpawnPosition, 1f, NavalStorylineData.HomeSettlement, new TextObject("{=j7h8QfsE}Fahda's Corsairs", null), Clan.BanditFactions.FirstOrDefault((Clan x) => x.StringId == "southern_pirates"), Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_2_boss_corsair_template"), NavalStorylineData.EmiraAlFahda, NavalStorylineData.EmiraAlFahda, "", "", 1f, false);
			this.AddShipUpgradesForMainCorsairParty();
			this.SetupCorsairParty(this._bossCorsairParty);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000199D8 File Offset: 0x00017BD8
		private void AddShipUpgradesForMainCorsairParty()
		{
			bool flag = false;
			foreach (Ship ship in this._bossCorsairParty.Ships)
			{
				if (ship.ShipHull.StringId == "ship_meditheavy_storyline")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Viper);
					this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.FahdaShipUpgradePieces);
				}
				else if (ship.ShipHull.StringId == "ship_liburna_storyline")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Hawk);
					this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.MediumReinforcementShipUpgradePieces);
				}
				else if (ship.ShipHull.StringId == "ship_meditlight_storyline")
				{
					if (flag)
					{
						this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.SecondLightReinforcementShipUpgradePieces);
					}
					else
					{
						this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.FirstLightReinforcementShipUpgradePieces);
						flag = true;
					}
				}
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00019AC8 File Offset: 0x00017CC8
		private void AddShipUpgradesForMainParty()
		{
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.ShipHull.StringId == "ship_liburna_q2_storyline")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Hawk);
					this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.LaharShipUpgradePieces);
				}
				else if (ship.ShipHull.StringId == "northern_medium_ship")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Dragon);
					this.AddShipUpgradePieces(ship, HuntDownTheEmiraAlFahdaAndTheCorsairsQuest.GunnarShipUpgradePieces);
				}
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00019B78 File Offset: 0x00017D78
		private void SetupCorsairParty(MobileParty corsairParty)
		{
			corsairParty.SetPartyUsedByQuest(true);
			base.AddTrackedObject(corsairParty);
			corsairParty.IsCurrentlyAtSea = true;
			corsairParty.IsVisible = true;
			corsairParty.Party.SetCustomBanner(NavalStorylineData.CorsairBanner);
			foreach (Ship ship in corsairParty.Ships)
			{
				ship.IsInvulnerable = true;
			}
			corsairParty.Ai.SetDoNotMakeNewDecisions(true);
			corsairParty.Ai.DisableForHours(3);
			corsairParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			corsairParty.Party.SetVisualAsDirty();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00019C24 File Offset: 0x00017E24
		private void DestroyCorsairParties()
		{
			foreach (MobileParty mobileParty in this._corsairParties.ToList<MobileParty>())
			{
				if (mobileParty != null && mobileParty.IsActive)
				{
					DestroyPartyAction.Apply(null, mobileParty);
				}
			}
			if (this._bossCorsairParty != null && this._bossCorsairParty.IsActive)
			{
				DestroyPartyAction.Apply(null, this._bossCorsairParty);
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00019CA8 File Offset: 0x00017EA8
		private void SpawnStormEntity()
		{
			if (this._stormEntity == null)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = new Vec3(this._corsairSpawnPosition.X, this._corsairSpawnPosition.Y, 0f, -1f);
				identity.rotation.f = identity.rotation.f * 0.4f;
				identity.rotation.s = identity.rotation.s * 0.4f;
				this._stormEntity = GameEntity.Instantiate(((MapScene)Campaign.Current.MapSceneWrapper).Scene, "psys_mapicon_darkclouds", identity, true, "");
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00019D68 File Offset: 0x00017F68
		private void RefreshParty(MobileParty mobileParty, PartyTemplateObject pt)
		{
			MBList<TroopRosterElement> troopRoster = mobileParty.MemberRoster.GetTroopRoster();
			for (int i = 0; i < troopRoster.Count; i++)
			{
				if (troopRoster[i].Character.IsHero)
				{
					troopRoster[i].Character.HeroObject.Heal(troopRoster[i].Character.HeroObject.MaxHitPoints, false);
				}
				else
				{
					mobileParty.MemberRoster.RemoveTroop(troopRoster[i].Character, troopRoster[i].Number, default(UniqueTroopDescriptor), 0);
				}
			}
			TroopRoster troopRoster2 = Campaign.Current.Models.PartySizeLimitModel.FindAppropriateInitialRosterForMobileParty(mobileParty, pt);
			mobileParty.MemberRoster.Add(troopRoster2);
			this.RefreshShips(mobileParty, pt);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00019E30 File Offset: 0x00018030
		private void RefreshShips(MobileParty mobileParty, PartyTemplateObject pt)
		{
			foreach (Ship ship4 in mobileParty.Ships)
			{
				ship4.HitPoints = ship4.MaxHitPoints;
			}
			List<Ship> list = Campaign.Current.Models.PartySizeLimitModel.FindAppropriateInitialShipsForMobileParty(mobileParty, pt);
			if (mobileParty.Ships.Count != list.Count)
			{
				using (List<Ship>.Enumerator enumerator = mobileParty.Ships.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Ship ship = enumerator.Current;
						Ship ship2 = list.FirstOrDefault((Ship x) => x.ShipHull == ship.ShipHull);
						if (ship2 != null)
						{
							list.Remove(ship2);
						}
					}
				}
				if (list.Count > 0)
				{
					foreach (Ship ship3 in list)
					{
						ChangeShipOwnerAction.ApplyByMobilePartyCreation(mobileParty.Party, ship3);
						if (mobileParty != MobileParty.MainParty)
						{
							ship3.IsInvulnerable = true;
						}
					}
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00019F74 File Offset: 0x00018174
		private void AddShipUpgradePieces(Ship ship, Dictionary<string, string> upgradePieces)
		{
			using (Dictionary<string, string>.Enumerator enumerator = upgradePieces.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> kv = enumerator.Current;
					ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(kv.Value);
					if (ship.ShipHull.AvailableSlots.Any((KeyValuePair<string, ShipSlot> slot) => slot.Key == kv.Key))
					{
						ship.SetPieceAtSlot(kv.Key, @object);
					}
				}
			}
		}

		// Token: 0x04000213 RID: 531
		private const int NumberOfCorsairParties = 2;

		// Token: 0x04000214 RID: 532
		private const int GoldReward = 1000;

		// Token: 0x04000215 RID: 533
		private const int RelationshipReward = 10;

		// Token: 0x04000216 RID: 534
		private const int CorsairShipAiDisableTime = 3;

		// Token: 0x04000217 RID: 535
		private const string QuestSetPieceEncounterMenuId = "naval_storyline_act_3_quest_2_encounter_menu";

		// Token: 0x04000218 RID: 536
		private const string QuestSetPieceRetryMenuId = "naval_storyline_act_3_quest_2_retry_menu";

		// Token: 0x04000219 RID: 537
		private const string Act3Quest2CorsairPartyTemplateStringIdBase = "storyline_act3_quest_2_corsair_generic_template_";

		// Token: 0x0400021A RID: 538
		private const string Act3Quest2BossCorsairPartyTemplateStringId = "storyline_act3_quest_2_boss_corsair_template";

		// Token: 0x0400021B RID: 539
		private const string FahdaShipHullId = "ship_meditheavy_storyline";

		// Token: 0x0400021C RID: 540
		private const string MediumReinforcementShipHullId = "ship_liburna_storyline";

		// Token: 0x0400021D RID: 541
		private const string LightReinforcementShipHullId = "ship_meditlight_storyline";

		// Token: 0x0400021E RID: 542
		private static readonly Dictionary<string, string> FahdaShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			}
		};

		// Token: 0x0400021F RID: 543
		private static readonly Dictionary<string, string> MediumReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000220 RID: 544
		private static readonly Dictionary<string, string> FirstLightReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000221 RID: 545
		private static readonly Dictionary<string, string> SecondLightReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000222 RID: 546
		private static readonly Dictionary<string, string> GenericEnemyShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000223 RID: 547
		private const string LaharShipHullId = "ship_liburna_q2_storyline";

		// Token: 0x04000224 RID: 548
		private static readonly Dictionary<string, string> LaharShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			},
			{
				"bow",
				"bow_northern_reinforced_ram_lvl3"
			}
		};

		// Token: 0x04000225 RID: 549
		private const string GunnarShipHullId = "northern_medium_ship";

		// Token: 0x04000226 RID: 550
		private static readonly Dictionary<string, string> GunnarShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000227 RID: 551
		private GameEntity _stormEntity;

		// Token: 0x04000228 RID: 552
		[SaveableField(1)]
		private List<MobileParty> _corsairParties;

		// Token: 0x04000229 RID: 553
		[SaveableField(2)]
		private JournalLog _playerStartsQuestLog;

		// Token: 0x0400022A RID: 554
		[SaveableField(3)]
		private CampaignVec2 _corsairSpawnPosition;

		// Token: 0x0400022B RID: 555
		[SaveableField(4)]
		private int _numberOfDefeatedCorsairParties;

		// Token: 0x0400022C RID: 556
		[SaveableField(5)]
		private MobileParty _bossCorsairParty;

		// Token: 0x0400022D RID: 557
		[SaveableField(6)]
		private bool _battleWon;

		// Token: 0x0400022E RID: 558
		[SaveableField(7)]
		private bool _willProgressStoryline;

		// Token: 0x0400022F RID: 559
		[SaveableField(8)]
		private bool _battleStarted;

		// Token: 0x04000230 RID: 560
		[SaveableField(9)]
		private readonly MapMarker _corsairHuntingGroundMarker;
	}
}
