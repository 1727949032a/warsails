using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000031 RID: 49
	public class DefeatThePiratesQuest : NavalStorylineQuestBase
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00015A42 File Offset: 0x00013C42
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act2;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00015A45 File Offset: 0x00013C45
		public override bool WillProgressStoryline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00015A48 File Offset: 0x00013C48
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act_2_main_party_template";
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00015A4F File Offset: 0x00013C4F
		public int PirateTroopCount
		{
			get
			{
				return this._pirateTemplate.Stacks.Sum((PartyTemplateStack t) => t.MaxValue);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00015A80 File Offset: 0x00013C80
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=wKBtraSp}Defeat the Sea Hounds", null);
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00015A8D File Offset: 0x00013C8D
		public DefeatThePiratesQuest(string questId, Hero questGiver) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._pirateTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act_2_sea_hounds_template");
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00015AC5 File Offset: 0x00013CC5
		private TextObject _descriptionLogText
		{
			get
			{
				return new TextObject("{=VWK3jIqG}Defeat the two Sea Hound vessels that are lying in wait outside of Ostican.", null);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00015AD4 File Offset: 0x00013CD4
		protected override void SetDialogs()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=NW5vE1xa}That's one Sea Hound defeated, but the other can't be too far away. We've captured a second ship, though. It's a snekkja - it should be quick and nimble. How about you cross over and take the helm? I'll keep command of our old knarr.", null, null, null, null).Condition(delegate()
			{
				Mission mission = Mission.Current;
				PirateBattleMissionController pirateBattleMissionController = (mission != null) ? mission.GetMissionBehavior<PirateBattleMissionController>() : null;
				return Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && pirateBattleMissionController != null && pirateBattleMissionController.IsFirstShipCleared;
			}).BeginPlayerOptions(null, false).PlayerOption("{=alDwmQtB}I'll go do that.", null, null, null).Consequence(delegate()
			{
				PirateBattleMissionController missionBehavior = Mission.Current.GetMissionBehavior<PirateBattleMissionController>();
				Campaign.Current.ConversationManager.ConversationEndOneShot += missionBehavior.OnPlayerSelectedSecondShipToCommand;
			}).NpcLine("{=qauwgx3r}Splendid. Let's go chase down that second Sea Hound.", null, null, null, null).CloseDialog().PlayerOption("{=cnjTiMmv}Very good. I'll keep command of our old knarr. You captain this agile snekkja.", null, null, null).Consequence(delegate()
			{
				PirateBattleMissionController missionBehavior = Mission.Current.GetMissionBehavior<PirateBattleMissionController>();
				Campaign.Current.ConversationManager.ConversationEndOneShot += missionBehavior.OnPlayerSelectedFirstShipToCommand;
			}).NpcLine("{=qauwgx3r}Splendid. Let's go chase down that second Sea Hound.", null, null, null, null).CloseDialog().EndPlayerOptions().CloseDialog(), this);
			string text = "";
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=dF7jeK5a}I'm new at this, my {?PLAYER.GENDER}lady{?}lord{\\?}! I'm just a farmer who fell on hard times. I signed on with this ship in Varcheg a month ago. They told me we'd be trading grain and ivory across the Byalic. I didn't know we'd be attacking honest folk like yourselves![ib:weary]", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(delegate()
			{
				StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				MobileParty pirateParty = this._pirateParty;
				return oneToOneConversationCharacter == ConversationHelper.GetConversationCharacterPartyLeader((pirateParty != null) ? pirateParty.Party : null);
			}).Consequence(delegate()
			{
				AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gangradir.CharacterObject);
				agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
				Vec3 globalPosition = Mission.Current.Scene.FindEntityWithName("free_infantry_spawn_point_0").GlobalPosition;
				agentBuildData.InitialPosition(ref globalPosition);
				AgentBuildData agentBuildData2 = agentBuildData;
				Vec2 vec = Agent.Main.LookDirection.AsVec2;
				vec = vec.Normalized();
				agentBuildData2.InitialDirection(ref vec);
				if (Mission.Current != null)
				{
					Agent item = Mission.Current.SpawnAgent(agentBuildData, false);
					Campaign.Current.ConversationManager.AddConversationAgents(new List<IAgent>
					{
						item
					}, true);
				}
			}).NpcLine("{=GsPj9ptT}Listen - these Sea Hounds are trolls and demons, not men! I want no part of this any more! Spare me, and I promise I'll go back to my old life.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).BeginPlayerOptions(null, false).PlayerOption("{=LBoq4sXI}Tell me the truth, and I'll let you live.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, text).PlayerOption("{=wTEbf3gc}I am looking for my sister. Let me know how to find her, and we will spare your life.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, text).EndPlayerOptions().GenerateToken(ref text).NpcLine("{=Q3bpobtL}We purchased some slaves from some bandits in Ostican. We were planning on selling them onward to another buyer further south along the coast. Perhaps your sister was one of them? Will you spare me?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null, null).NpcLine("{=b1saAIdA}Are you really a farmer, now? Callouses such as those on your hands are made by oars, not ploughs. And I see a scar on your sword-arm that doesn't look like it came from the kick of a mule. Indeed, I might even recall your name. Hralgar Eel-Nose, is it not?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null, null).NpcLine("{=tiHQafDb}[if:convo_predatory][ib:warrior]Gunnar of Langshofn… Three of your old shipmates have we visited while reeving. One died well. The others… It's said that your people are mean and stingy hosts, but those two gave us some fine entertainment.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null, null).NpcLine("{=yhEKOBfT}As for you, friend of Gunnar... I told you where to seek your sister. Best rescue her quick, or she may take a liking to one of our brave lads and give you a litter of Sea Puppies. So there you have it… I fulfilled my end of the bargain. Put me ashore.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null, null).BeginPlayerOptions(null, false).PlayerOption("{=00iNZpwG}You lied. The bargain is void. Gunnar, do what you will with him.", null, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption1Chosen;
			}).CloseDialog().PlayerOption("{=RSBjrwHG}We will spare your life, but the sea may have other plans for you. Over the side you go.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption2Chosen;
			}).CloseDialog().PlayerOption("{=KfQHGUID}I keep my bargains, however loathsome they may be. We shall put you ashore.", null, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption3Chosen;
			}).CloseDialog().EndPlayerOptions().CloseDialog(), this);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00015D9C File Offset: 0x00013F9C
		private void AddGameMenus()
		{
			base.AddGameMenu("quest3_retry_menu", new TextObject("{=etH1IHNZ}You manage to put some distance between you and your enemies, and you have a moment to consider how to proceed.", null), new OnInitDelegate(this.retry_menu_on_init), 0, 0);
			base.AddGameMenuOption("quest3_retry_menu", "try_again_option", new TextObject("{=YHMDy3lQ}Try again", null), new GameMenuOption.OnConditionDelegate(this.retry_menu_try_again_on_condition), new GameMenuOption.OnConsequenceDelegate(this.retry_menu_try_again_on_consequence), false, -1);
			base.AddGameMenuOption("quest3_retry_menu", "leave_option", new TextObject("{=3sRdGQou}Leave", null), new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.leave_on_consequence), true, -1);
			base.AddGameMenu("quest3_encounter_menu", new TextObject("{=Mv2qMTmx}As you sail out of Ostican harbor you spot a single ship, anchored just offshore. As soon as it sights you it runs out its oars and steers to intercept your course. It is not waiting for its partner, and is probably not expecting you to put up much of a fight.", null), new OnInitDelegate(this.encounter_menu_on_init), 0, 0);
			base.AddGameMenuOption("quest3_encounter_menu", "fight_option", new TextObject("{=Ky03jg94}Fight", null), new GameMenuOption.OnConditionDelegate(this.encounter_menu_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.encounter_menu_attack_on_consequence), false, -1);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00015E90 File Offset: 0x00014090
		private bool retry_menu_try_again_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 12;
			return this._battleFinished && !this._battleWon;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00015EAD File Offset: 0x000140AD
		private void retry_menu_try_again_on_consequence(MenuCallbackArgs args)
		{
			this.OnRetry();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00015EB5 File Offset: 0x000140B5
		private bool leave_on_condition(MenuCallbackArgs args)
		{
			args.Tooltip = new TextObject("{=wmTjX28f}This will exit story mode and return you to the Sandbox. You can continue the storyline later by talking to Gunnar in the port again.", null);
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00015ED1 File Offset: 0x000140D1
		private void leave_on_consequence(MenuCallbackArgs args)
		{
			base.CompleteQuestWithCancel(null);
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00015EDF File Offset: 0x000140DF
		private void retry_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			if (this._battleFinished && this._battleWon)
			{
				this.OnPlayerWon();
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00015F07 File Offset: 0x00014107
		private void encounter_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			MobileParty.MainParty.SetMoveModeHold();
			MobileParty pirateParty = this._pirateParty;
			if (pirateParty == null)
			{
				return;
			}
			pirateParty.SetMoveModeHold();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00015F33 File Offset: 0x00014133
		private bool encounter_menu_attack_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 12;
			return true;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00015F3E File Offset: 0x0001413E
		private void encounter_menu_attack_on_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00015F46 File Offset: 0x00014146
		private bool IsGangradir(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gangradir.CharacterObject;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00015F5A File Offset: 0x0001415A
		private bool IsPirate(IAgent agent)
		{
			return agent.Character.StringId == "sea_hounds";
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00015F71 File Offset: 0x00014171
		private bool IsMainHero(IAgent agent)
		{
			return agent.Character == CharacterObject.PlayerCharacter;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00015F80 File Offset: 0x00014180
		private void OnOption1Chosen()
		{
			GainRenownAction.Apply(Hero.MainHero, 30f, false);
			TraitLevelingHelper.OnIssueSolvedThroughQuest(Hero.MainHero, DefaultTraits.Honor, -5);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00015FA9 File Offset: 0x000141A9
		private void OnOption2Chosen()
		{
			GainRenownAction.Apply(Hero.MainHero, 20f, false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00015FC1 File Offset: 0x000141C1
		private void OnOption3Chosen()
		{
			TraitLevelingHelper.OnIssueSolvedThroughQuest(Hero.MainHero, DefaultTraits.Honor, 20);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00015FDA File Offset: 0x000141DA
		protected override void InitializeQuestOnGameLoadInternal()
		{
			this._pirateTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act_2_sea_hounds_template");
			this.AddGameMenus();
			this.SetDialogs();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00016002 File Offset: 0x00014202
		protected override void OnStartQuestInternal()
		{
			this.SetDialogs();
			this.AddGameMenus();
			this.SpawnPirates(NavalStorylineData.HomeSettlement);
			MobileParty.MainParty.IgnoreByOtherPartiesTill(base.QuestDueTime);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0001602C File Offset: 0x0001422C
		protected override void HourlyTick()
		{
			if (this._pirateParty != null && MobileParty.MainParty.Position.DistanceSquared(this._pirateParty.Position) <= Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius * Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius * 1.5f)
			{
				GameMenu.ActivateGameMenu("quest3_encounter_menu");
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0001609C File Offset: 0x0001429C
		private void StartBattle()
		{
			foreach (Ship ship in this._pirateParty.Ships)
			{
				ship.IsInvulnerable = false;
			}
			PlayerEncounter.RestartPlayerEncounter(PartyBase.MainParty, this._pirateParty.Party, false);
			PlayerEncounter.StartBattle();
			GameMenu.ActivateGameMenu("quest3_retry_menu");
			this.OpenPirateBattleMission();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00016120 File Offset: 0x00014320
		private void OpenPirateBattleMission()
		{
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_2_tutorial");
			navalMissionInitializerTemplate.PlayingInCampaignMode = true;
			navalMissionInitializerTemplate.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			NavalMissions.OpenNavalStorylinePirateBattleMission(navalMissionInitializerTemplate, this._pirateParty, this.PirateTroopCount);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00016178 File Offset: 0x00014378
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000161CC File Offset: 0x000143CC
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party == MobileParty.MainParty && this._pirateParty != null)
			{
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(false);
				this._pirateParty.SetMoveEngageParty(MobileParty.MainParty, 2);
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001621C File Offset: 0x0001441C
		private void OnMissionEnded(IMission mission)
		{
			if (PlayerEncounter.Current != null)
			{
				PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
				MobileParty pirateParty = this._pirateParty;
				if (encounteredParty == ((pirateParty != null) ? pirateParty.Party : null))
				{
					this._battleFinished = true;
					this._battleWon = false;
					if (PlayerEncounter.Battle != null && PlayerEncounter.BattleState == 1)
					{
						this._battleWon = true;
					}
					Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
				}
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00016284 File Offset: 0x00014484
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty && this._pirateParty != null)
			{
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(false);
				this._pirateParty.SetMovePatrolAroundPoint(settlement.PortPosition, 2);
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000162D8 File Offset: 0x000144D8
		protected override void OnFinalizeInternal()
		{
			if (PlayerEncounter.Battle != null && PlayerEncounter.Battle.InvolvedParties.Contains(this._pirateParty.Party))
			{
				PlayerEncounter.Finish(true);
			}
			if (this._pirateParty != null)
			{
				if (this._pirateParty.IsActive)
				{
					this._pirateParty.Ai.DisableAi();
					DestroyPartyAction.Apply(null, this._pirateParty);
				}
				this._pirateParty = null;
			}
			MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Now);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00016355 File Offset: 0x00014555
		private void OnPlayerWon()
		{
			this.StartConversationWithPirate();
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00016360 File Offset: 0x00014560
		private void StartConversationWithPirate()
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("sea_hounds");
			this._pirateParty.Party.AddElementToMemberRoster(@object, 1, false);
			CharacterObject conversationCharacterPartyLeader = ConversationHelper.GetConversationCharacterPartyLeader(this._pirateParty.Party);
			ConversationCharacterData conversationCharacterData = new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, true);
			ConversationCharacterData conversationCharacterData2;
			conversationCharacterData2..ctor(conversationCharacterPartyLeader, this._pirateParty.Party, true, false, false, false, false, true);
			CampaignMission.OpenConversationMission(conversationCharacterData, conversationCharacterData2, "conversation_scene_sea_multi_agent", "", true);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000163E7 File Offset: 0x000145E7
		private void OnRetry()
		{
			this.RefreshPiratePartyForces();
			this._battleFinished = false;
			this._battleWon = false;
			this.OpenPirateBattleMission();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00016404 File Offset: 0x00014604
		private void SpawnPirates(Settlement settlement)
		{
			Clan clan = Clan.All.FirstOrDefault((Clan t) => t.StringId == "northern_pirates");
			CampaignVec2 campaignVec = NavigationHelper.FindReachablePointAroundPosition(settlement.PortPosition, 2, 20f, 10f, false);
			TextObject textObject = new TextObject("{=SKC3FeGR}Sea Hounds", null);
			this._pirateParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(campaignVec, 0.5f, SettlementHelper.FindRandomHideout((Settlement t) => t.IsHideout), textObject, clan, this._pirateTemplate, NavalStorylineData.Purig, "", "", 0f, false);
			this._pirateParty.Party.SetCustomName(textObject);
			this._pirateParty.InitializeMobilePartyAtPosition(campaignVec);
			this._pirateParty.SetLandNavigationAccess(false);
			this._pirateParty.Party.SetVisualAsDirty();
			this._pirateParty.ActualClan = clan;
			(this._pirateParty.PartyComponent as CustomPartyComponent).CustomPartyBaseSpeed = 4f;
			this._pirateParty.SetPartyUsedByQuest(true);
			this._pirateParty.Party.SetCustomBanner(NavalStorylineData.CorsairBanner);
			this._pirateParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			this._pirateParty.SetMoveEngageParty(MobileParty.MainParty, 2);
			this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			Ship ship = this._pirateParty.Ships.FirstOrDefault<Ship>();
			if (ship != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in DefeatThePiratesQuest.PirateShipUpgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
			}
			Ship ship2 = MobileParty.MainParty.Ships.FirstOrDefault<Ship>();
			if (ship2 != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair2 in DefeatThePiratesQuest.PlayerShipUpgradePieces)
				{
					if (ship2.HasSlot(keyValuePair2.Key))
					{
						ship2.SetPieceAtSlot(keyValuePair2.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair2.Value));
					}
				}
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00016664 File Offset: 0x00014864
		private void RefreshPiratePartyForces()
		{
			this._pirateParty.MemberRoster.Clear();
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("sea_hounds");
			this._pirateParty.AddElementToMemberRoster(@object, this.PirateTroopCount * 2, false);
			foreach (Ship ship in this._pirateParty.Ships.ToList<Ship>())
			{
				ship.Owner = null;
			}
			foreach (ShipTemplateStack shipTemplateStack in this._pirateTemplate.ShipHulls)
			{
				Ship ship2 = new Ship(shipTemplateStack.ShipHull);
				ship2.Owner = this._pirateParty.Party;
				ship2.IsInvulnerable = true;
			}
		}

		// Token: 0x040001EF RID: 495
		private const string EncounterMenuId = "quest3_encounter_menu";

		// Token: 0x040001F0 RID: 496
		private const string RetryMenuId = "quest3_retry_menu";

		// Token: 0x040001F1 RID: 497
		private const string PiratePartyTemplateStringId = "storyline_act_2_sea_hounds_template";

		// Token: 0x040001F2 RID: 498
		private const string PirateConversationCharacterId = "sea_hounds";

		// Token: 0x040001F3 RID: 499
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x040001F4 RID: 500
		private static readonly Dictionary<string, string> PirateShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x040001F5 RID: 501
		[SaveableField(1)]
		private MobileParty _pirateParty;

		// Token: 0x040001F6 RID: 502
		[SaveableField(2)]
		private bool _battleWon;

		// Token: 0x040001F7 RID: 503
		[SaveableField(3)]
		private bool _battleFinished;

		// Token: 0x040001F8 RID: 504
		private PartyTemplateObject _pirateTemplate;
	}
}
