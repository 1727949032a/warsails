using System;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using NavalDLC.Storyline.MissionControllers;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003E RID: 62
	public class SpeakToTheSailorsQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0001D7AF File Offset: 0x0001B9AF
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=ebFg8V9z}Speak to the Sailors in {SETTLEMENT_NAME}", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", this._settlement.Name);
				return textObject;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001D7D3 File Offset: 0x0001B9D3
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_3_main_party_template";
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0001D7DA File Offset: 0x0001B9DA
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3SpeakToSailors;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0001D7DD File Offset: 0x0001B9DD
		public override bool WillProgressStoryline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001D7E0 File Offset: 0x0001B9E0
		public SpeakToTheSailorsQuest(string questId, Settlement targetSettlement) : base(questId, NavalStorylineData.Gangradir, CampaignTime.Never, 0)
		{
			this._settlement = targetSettlement;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001D7FB File Offset: 0x0001B9FB
		protected override void InitializeQuestOnGameLoadInternal()
		{
			this.InitializeTemplates();
			this.SetDialogs();
			this.AddGameMenus();
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001D80F File Offset: 0x0001BA0F
		protected override void SetDialogs()
		{
			this.AddBjolgurDialogs();
			this.AddBjolgurSecondConversationDialogs();
			this.AddGangradirHorsebackDialogs();
			this.AddBjolgurDialogsEndBattle();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001D82C File Offset: 0x0001BA2C
		protected override void OnStartQuestInternal()
		{
			this.InitializeTemplates();
			this.SetDialogs();
			this.AddGameMenus();
			TextObject textObject = new TextObject("{=ZDDXZcMW}Gunnar has learned that the Sea Hounds will be targeting a ship that sails from the estuary near {SETTLEMENT_LINK}, bringing Sturgian silver to the Skolderbroda.", null);
			textObject.SetTextVariable("SETTLEMENT_LINK", this._settlement.EncyclopediaLinkWithName);
			NavalStorylineData.Bjolgur.ChangeState(1);
			TeleportHeroAction.ApplyImmediateTeleportToSettlement(NavalStorylineData.Bjolgur, this._settlement);
			base.AddLog(textObject, false);
			base.AddTrackedObject(this._settlement);
			base.AddTrackedObject(NavalStorylineData.Bjolgur);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001D8A9 File Offset: 0x0001BAA9
		private void InitializeTemplates()
		{
			this._houndsTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_3_sea_hounds_template");
			this._merchantsTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_3_merchants_template");
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001D8E0 File Offset: 0x0001BAE0
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001D949 File Offset: 0x0001BB49
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty && settlement == NavalStorylineData.Act3Quest3TargetSettlement && !this.HadEncounterWithBjolgur())
			{
				this.StartConversationOnSettlementEntered();
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001D96C File Offset: 0x0001BB6C
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (args.MenuContext.GameMenu.StringId == "naval_storyline_virtualport" && base.IsOngoing && Settlement.CurrentSettlement == this._settlement)
			{
				if (!this.HasTalkedToSailors())
				{
					TextObject textObject = new TextObject("{=4PUz4yQv}You have arrived in {SETTLEMENT_LINK}. As you sail up the estuary into the harbor, you spot several large ships at anchor in a cove. They look like Vlandian craft, probably the pirates that Fahda told you about. They do not try to give chase, however, possibly because they saw you too late to raise sail, or perhaps because they are lying in wait for more lucrative prey.", null);
					textObject.SetTextVariable("SETTLEMENT_LINK", this._settlement.EncyclopediaLinkWithName);
					MBTextManager.SetTextVariable("VIRTUAL_PORT_TEXT", textObject, false);
					return;
				}
				MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
				PlayerEncounter.Finish(true);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001D9FC File Offset: 0x0001BBFC
		private void OnMissionEnded(IMission mission)
		{
			if (PlayerEncounter.Current != null)
			{
				PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
				MobileParty houndsParty = this._houndsParty;
				if (encounteredParty == ((houndsParty != null) ? houndsParty.Party : null))
				{
					if (PlayerEncounter.CampaignBattleResult != null && PlayerEncounter.CampaignBattleResult.BattleResolved)
					{
						if (!PlayerEncounter.CampaignBattleResult.PlayerDefeat && PlayerEncounter.CampaignBattleResult.PlayerVictory)
						{
							base.AddLog(new TextObject("{=bWqvK0iY}You were able to run the Sea Hound blockade.", null), false);
							this.AddState(SpeakToTheSailorsQuest.QuestState.BattleWon);
							return;
						}
					}
					else if (PlayerEncounter.WinningSide != -1)
					{
						Debug.FailedAssert("unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\SpeakToTheSailorsQuest.cs", "OnMissionEnded", 210);
					}
				}
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001DA93 File Offset: 0x0001BC93
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party.IsMainParty && this.HasTalkedToSailors() && NavalStorylineData.IsNavalStoryLineActive() && !this.HasBattleStarted() && MobileParty.MainParty.IsCurrentlyAtSea)
			{
				GameMenu.ActivateGameMenu("hounds_3_intercepted");
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001DACC File Offset: 0x0001BCCC
		private void AddGameMenus()
		{
			base.AddGameMenu("hounds_3_intercepted", new TextObject("{=lbLABNVY}You row out of {SETTLEMENT_LINK} harbor, with the Sturgian merchantmen following close behind you, and make your way toward the sea. But as you reach the estuary mouth, you see several ominous squat shapes blocking your passage to the open sea. Clearly it is the Sea Hounds, and you will either have to defeat them or hold them off long enough for your allies to make good their escape.", null), new OnInitDelegate(this.intercepted_menu_on_init), 0, 0);
			base.AddGameMenuOption("hounds_3_intercepted", "continue", new TextObject("{=1r0tDsrR}Attack!", null), new GameMenuOption.OnConditionDelegate(this.intercepted_menu_on_condition), new GameMenuOption.OnConsequenceDelegate(this.intercepted_menu_on_consequence), false, -1);
			base.AddGameMenu("quest3_encounter_invisible_menu", new TextObject("{=!}{RETRY_DESC}", null), new OnInitDelegate(this.quest3_encounter_invisible_menu_on_init), 0, 0);
			base.AddGameMenuOption("quest3_encounter_invisible_menu", "retry", new TextObject("{=YHMDy3lQ}Try again", null), new GameMenuOption.OnConditionDelegate(this.on_retry_condition), new GameMenuOption.OnConsequenceDelegate(this.on_retry_consequence), false, -1);
			base.AddGameMenuOption("quest3_encounter_invisible_menu", "retry_checkpoint", new TextObject("{=rHlzkNFL}Try again from checkpoint", null), new GameMenuOption.OnConditionDelegate(this.on_retry_from_checkpoint_condition), new GameMenuOption.OnConsequenceDelegate(this.on_retry_from_checkpoint_consequence), false, -1);
			base.AddGameMenuOption("quest3_encounter_invisible_menu", "leave", new TextObject("{=3sRdGQou}Leave", null), new GameMenuOption.OnConditionDelegate(this.on_leave_condition), new GameMenuOption.OnConsequenceDelegate(this.on_leave_consequence), true, -1);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001DBF5 File Offset: 0x0001BDF5
		private void StartConversationOnSettlementEntered()
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("port"), null, NavalStorylineData.Bjolgur.CharacterObject, null);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001DC1D File Offset: 0x0001BE1D
		private void on_leave_consequence(MenuCallbackArgs args)
		{
			base.CompleteQuestWithCancel(null);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001DC26 File Offset: 0x0001BE26
		private bool on_leave_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			return this.HasBattleStarted();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001DC36 File Offset: 0x0001BE36
		private bool on_retry_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return this.HasBattleStarted();
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001DC45 File Offset: 0x0001BE45
		private bool on_retry_from_checkpoint_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return this.HasBattleStarted() && this.CheckPointReached();
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001DC5E File Offset: 0x0001BE5E
		private void on_retry_consequence(MenuCallbackArgs args)
		{
			this.StartBattle(false);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001DC67 File Offset: 0x0001BE67
		private void on_retry_from_checkpoint_consequence(MenuCallbackArgs args)
		{
			this.StartBattle(true);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001DC70 File Offset: 0x0001BE70
		private void quest3_encounter_invisible_menu_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("RETRY_DESC", new TextObject("{=etH1IHNZ}You manage to put some distance between you and your enemies, and you have a moment to consider how to proceed.", null), false);
			this.DestroyParty(ref this._merchantParty);
			if (!this.HasBattleWon())
			{
				this.RefreshParty(this._houndsParty, this._houndsTemplate);
				this.RefreshParty(MobileParty.MainParty, base.Template);
				this.AddBurningTradeShipsToParties();
			}
			if (base.IsOngoing)
			{
				if (NavalStorylineData.IsNavalStoryLineActive() && this.HasBattleWon())
				{
					this.TalkToBjolgur();
					return;
				}
				if (!this.HasBattleStarted())
				{
					this.StartBattle(false);
					return;
				}
			}
			else
			{
				GameMenu.ExitToLast();
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001DD04 File Offset: 0x0001BF04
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
			this.HealShips(mobileParty);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001DDCC File Offset: 0x0001BFCC
		private void HealShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				ship.HitPoints = ship.MaxHitPoints;
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001DE24 File Offset: 0x0001C024
		private void intercepted_menu_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("SETTLEMENT_LINK", this._settlement.EncyclopediaLinkWithName, false);
			if (this._houndsParty == null)
			{
				this.CreateHoundsParty();
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001DE4C File Offset: 0x0001C04C
		[GameMenuInitializationHandler("hounds_3_intercepted")]
		private static void intercepted_menu_background_on_init(MenuCallbackArgs args)
		{
			Settlement settlement = Settlement.CurrentSettlement ?? MobileParty.MainParty.LastVisitedSettlement;
			args.MenuContext.SetBackgroundMeshName(settlement.Culture.StringId + "_port");
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001DE8D File Offset: 0x0001C08D
		[GameMenuInitializationHandler("quest3_encounter_invisible_menu")]
		private static void encounter_menu_background_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001DE9F File Offset: 0x0001C09F
		private void intercepted_menu_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.ActivateGameMenu("quest3_encounter_invisible_menu");
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001DEAC File Offset: 0x0001C0AC
		private void AddBurningTradeShipsToParties()
		{
			ShipHull tradeCogHull = MBObjectManager.Instance.GetObject<ShipHull>("burning_cog_ship");
			ShipHull normalCogHull = MBObjectManager.Instance.GetObject<ShipHull>("ship_trade_cog_q3");
			ShipHull fishingShipHull = MBObjectManager.Instance.GetObject<ShipHull>("burning_fishing_ship");
			if (!MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull == normalCogHull))
			{
				new Ship(normalCogHull).Owner = PartyBase.MainParty;
			}
			if (!MobileParty.MainParty.Ships.Any((Ship x) => x.ShipHull == fishingShipHull))
			{
				new Ship(fishingShipHull).Owner = PartyBase.MainParty;
			}
			if (!this._houndsParty.Ships.Any((Ship x) => x.ShipHull == tradeCogHull))
			{
				Ship ship = new Ship(tradeCogHull);
				ship.SetPieceAtSlot("fore", MBObjectManager.Instance.GetObject<ShipUpgradePiece>("fore_multi_ballista_stone"));
				ship.Owner = this._houndsParty.Party;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001DFB5 File Offset: 0x0001C1B5
		private bool intercepted_menu_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return true;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001DFC0 File Offset: 0x0001C1C0
		protected override void HourlyTick()
		{
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001DFC4 File Offset: 0x0001C1C4
		protected override void OnFinalizeInternal()
		{
			if (base.IsTracked(this._settlement))
			{
				base.RemoveTrackedObject(this._settlement);
			}
			bool flag;
			if (PlayerEncounter.EncounteredParty != null)
			{
				PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
				MobileParty houndsParty = this._houndsParty;
				flag = (encounteredParty == ((houndsParty != null) ? houndsParty.Party : null));
			}
			else
			{
				flag = false;
			}
			this.DestroyParty(ref this._houndsParty);
			this.DestroyParty(ref this._merchantParty);
			if (NavalStorylineData.Bjolgur.IsActive)
			{
				this.RemoveHero(NavalStorylineData.Bjolgur);
			}
			if (flag)
			{
				PlayerEncounter.Finish(true);
			}
			for (int i = MobileParty.MainParty.Ships.Count - 1; i >= 0; i--)
			{
				if (MobileParty.MainParty.Ships[i].ShipHull.StringId == "burning_fishing_ship")
				{
					DestroyShipAction.Apply(MobileParty.MainParty.Ships[i]);
				}
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001E09C File Offset: 0x0001C29C
		protected override void IsNavalQuestPartyInternal(PartyBase party, NavalStorylinePartyData data)
		{
			MobileParty houndsParty = this._houndsParty;
			if (party == ((houndsParty != null) ? houndsParty.Party : null))
			{
				data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(this._houndsTemplate).ResultNumber;
				data.Template = this._houndsTemplate;
				data.IsQuestParty = true;
				return;
			}
			MobileParty merchantParty = this._merchantParty;
			if (party == ((merchantParty != null) ? merchantParty.Party : null))
			{
				data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(this._merchantsTemplate).ResultNumber;
				data.Template = this._merchantsTemplate;
				data.IsQuestParty = true;
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001E130 File Offset: 0x0001C330
		private void AddBjolgurSecondConversationDialogs()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1300).NpcLine("{=GkaEhSwJ}{PLAYER.NAME}...", null, null, null, null).Condition(() => base.IsOngoing && this.HadEncounterWithBjolgur() && Hero.OneToOneConversationHero != null && Hero.OneToOneConversationHero == NavalStorylineData.Bjolgur && !this.HasTalkedToSailors()).NpcLine("{=zNaWTBin}Are you ready to take command of the fireship and break the blockade?", null, null, null, null).BeginPlayerOptions(null, false).PlayerOption("{=anANUCFV}I am as ready as I will ever be, I suppose.", null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.OnTalkedToSailors)).CloseDialog().PlayerOption("{=6c2bHHHj}No, not yet.", null, null, null).CloseDialog(), this);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		private void AddBjolgurDialogs()
		{
			string text;
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1300).NpcLine("{=J6QLFwbb}Welcome to {SETTLEMENT_LINK}, friend. Is that grizzled fellow with you, coming up now, is that my old comrade Gunnar of Lagshofn? A bit greyer than I remember from the days when we stood together in the shield wall facing Volbjorn's host, but, well, aren't we all…", null, null, null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				bool flag = base.IsOngoing && !this.HadEncounterWithBjolgur() && Hero.OneToOneConversationHero != null && Hero.OneToOneConversationHero == NavalStorylineData.Bjolgur && !this.HasTalkedToSailors();
				if (flag)
				{
					Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Character == NavalStorylineData.Gangradir.CharacterObject);
					if (!Campaign.Current.ConversationManager.ConversationAgents.Contains(agent))
					{
						this.AddGangradirToConversation(true);
					}
					agent.TeleportToPosition(this.GetGangradirTeleportPosition());
				}
				return flag;
			}).Consequence(delegate()
			{
				this.AddState(SpeakToTheSailorsQuest.QuestState.HadEncounterWithBjolgor);
			}).NpcLine("{=KYqqVZh1}We received his letter a while back, about your run-in with Purig. Hah! That worm must have cursed like an old woman when he learned that his captives stole his ship. You two are making quite a name for yourselves.", null, null, null, null).NpcLine("{=4bsY9noo}Bjolgur of Gauksdal! Well met! Are the Skolderbroda working for the merchants of {SETTLEMENT_LINK} now?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return true;
			}).NpcLine("{=lTjvOdoX}Not yet. As you know, our brotherhood does not fight before it's paid.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null).NpcLine("{=iSKIBXnj}See, the {SETTLEMENT_LINK} merchants promised us a hoard of silver to protect their ships from the Sea Hounds, but it never arrived. I was sent down to learn what was going on, and I find the silver just sitting here, loaded onto a ship in the harbor, and the Sturgians are burning through it paying their men double wages not to run off. Some Vlandian pirates were sighted in the estuary, and the Sturgians refuse to venture out.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return true;
			}).GenerateToken(ref text).BeginPlayerOptions(null, false).PlayerOption("{=325GxBag}With so much wealth at stake, the Sturgians are right to be cautious.", null, null, null).GotoDialogState(text).PlayerOption("{=2YEmSZq1}Pirates are scum. Let's just sail out and crush them.", null, null, null).GotoDialogState(text).EndPlayerOptions().NpcLine("{=kbug6MQB}Much as I would like to simply sail forth and bathe my sword in Sea Hound blood, my brotherhood has commanded me to do my best to ensure that the silver gets through safely.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text, null).NpcLine("{=rlpVWadN}Listen. I've been watching these Vlandian blockaders, and mulling over a plan. Their flagship has a lofty deck and it would be hard to board, but it doesn't seem very maneuverable. I think we can hit them with a trick that can be deadly in estuaries.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).NpcLine("{=K3B52zD6}We will be upstream of them. I'll have the merchants here donate some leaky old vessel that they are about to scrap. We load it up with oil and pitch. Then we steer it towards the pirates, throw a torch in the hull, and jump.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).NpcLine("{=8PmocyQy}Good, very good. With luck, the current shall carry it right into them, and they shall all merrily blaze up like a bonfire at a midwinter feast. The silver ship will make for the open sea, while the rest of us can have it out with any surviving Sea Hounds.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).NpcLine("{=867iaibq}Listen, though… We need someone to steer the fireship. I'd do it myself, but my order wants me to stay close to the silver. I'd found a few volunteers who've offered to do it, but they keep sobering up.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).BeginPlayerOptions(null, false).PlayerOption("{=ybDSa8Xr}I'll steer the fireship. Let us sail forth.", null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.OnTalkedToSailors)).CloseDialog().PlayerOption("{=brMsnacx}I need a little while here in port first.", null, null, null).CloseDialog().EndPlayerOptions().CloseDialog(), this);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001E41C File Offset: 0x0001C61C
		private void AddGangradirHorsebackDialogs()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1300).NpcLine("{=GkaEhSwJ}{PLAYER.NAME}...", null, null, null, null).Condition(new ConversationSentence.OnConditionDelegate(this.gangradir_horseback_dialog_on_condition)).NpcLine("{=ypTUg9xC}There may be some Hound patrols about. Keep a wary eye.", null, null, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.gangradir_horseback_dialog_on_consequence;
			}).CloseDialog(), this);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001E48C File Offset: 0x0001C68C
		private bool gangradir_horseback_dialog_on_condition()
		{
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
			if (base.IsOngoing && Mission.Current != null && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir)
			{
				BlockedEstuaryMissionController missionBehavior = Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>();
				if (missionBehavior != null && missionBehavior.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001E4E0 File Offset: 0x0001C6E0
		private void gangradir_horseback_dialog_on_consequence()
		{
			Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>().OnTalkedToGangradirPhase2();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001E4F4 File Offset: 0x0001C6F4
		private void AddBjolgurDialogsEndBattle()
		{
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			string text6;
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1300).NpcLine("{=8OtmPWCK}So! {PLAYER.NAME}... You did well with that fireship! The silver is on its way to my order, and that bastard Purig will no doubt be much discomfitted. You helped me out there, so let me see if I can now help you.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Condition(new ConversationSentence.OnConditionDelegate(this.MultiAgentConversationCondition)).NpcLine("{=5GMbKn4x}Just before I set sail for {SETTLEMENT_LINK}, my brothers and I had a visitor, a merchant named Salautas Crusas who said he was acting as an “ambassador” for Purig. He wanted us to break our contract with Balgard and ally with the Sea Hounds instead. He offered a great deal of money, too, and more - we could share in Purig's grand plan of conquest.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Condition(delegate()
			{
				MBTextManager.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest3TargetSettlement.EncyclopediaLinkWithName, false);
				return true;
			}).GenerateToken(ref text).GenerateToken(ref text2).GenerateToken(ref text3).GenerateToken(ref text4).GenerateToken(ref text5).GenerateToken(ref text6).BeginPlayerOptions(null, false).PlayerOption("{=0EVkbp01}What grand plans?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).GotoDialogState(text).PlayerOption("{=jce9rAAu}I'm not interested in Purig's lies, just how to find him.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).GotoDialogState(text2).EndPlayerOptions().NpcLine("{=n4bIAwNN}Well, first we would join the Sea Hounds in ravaging the coasts of Sturgia and Vlandia, so that no ship would dare sail on the Byalic Sea without paying us our due. Then Purig would raise an army out of the king's old enemies and take the Nordvyg, and crown himself in Thronderlag, and shower upon us lands, and titles, and anything else we might want.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text, null).NpcLine("{=2oEhDTjU}Well, some of the brothers listened to him, men who had fought against Volbjorn to whom a fine meal of wealth seasoned with revenge sounded rather tasty. But the rest of us… We'd heard such promises before, and we had no wish to serve any king. Better to fight for gold… and if you want the gold to flow, you honor your contracts, even if some fancy Calradian merchant comes along offering you the riches of the seven seas.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, text3).NpcLine("{=3mxtyo2y}Here's the detail that would interest you…. In addition to all the other delights that Crusas dangled before us, he also offered to build us ships. Purig was going to construct them in some northern anchorage called Angranfjord, where he had brought a large number of captives to work in a shipyard.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text2, text3).NpcLine("{=GlV3EsEv}This must be the slave colony that Fahda mentioned. Pirates value safe havens to build new ships. With an anchorage like that, Purig can have the Sea Hounds out of his hands.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text3, text4).NpcLine("{=GlV3EsEv}This must be the slave colony that Fahda mentioned. Pirates value safe havens to build new ships. With an anchorage like that, Purig can have the Sea Hounds out of his hands.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text4, null).BeginPlayerOptions(null, false).PlayerOption("{=WtODG7Mc}You've known this for some time, you say?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).GotoDialogState(text5).PlayerOption("{=X14bPFvN}Why didn't you tell us this before the battle?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).GotoDialogState(text6).EndPlayerOptions().NpcLine("{=7UNOf0DZ}Come now, I couldn't have you dash off to hunt Crusas before the silver got past the Sea Hounds. My brothers named me their emissary, you see, and we diplomats need to be crafty.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text5, null).PlayerLine("{=l8Rbjazw}It sounds as though, if we find Crusas, we can find Purig.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).NpcLine("{=vhr55efV}So… I need to get this silver safely to harbor, but after that, I shall request permission from my order to fit out a ship and sail to Ostican to join your hunt. I'm not saying I owe you anything, mind you - but those bastards did try to take our money, and all Crusas' talk about gold and riches made me think that I wouldn't mind taking one of his ships and having a rummage through his holds.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).PlayerLine("{=JEpBDamz}We are grateful for your help. We shall meet you back in Ostican.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).NpcLine("{=Sl45Pmxg}I shall see you shortly in Ostican, then.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.FinishQuest;
			}).CloseDialog().NpcLine("{=7UNOf0DZ}Come now, I couldn't have you dash off to hunt Crusas before the silver got past the Sea Hounds. My brothers named me their emissary, you see, and we diplomats need to be crafty.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), text6, null).PlayerLine("{=U9e7WbOS}I piloted a fireship. I think you owe us more than just information.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).NpcLine("{=vhr55efV}So… I need to get this silver safely to harbor, but after that, I shall request permission from my order to fit out a ship and sail to Ostican to join your hunt. I'm not saying I owe you anything, mind you - but those bastards did try to take our money, and all Crusas' talk about gold and riches made me think that I wouldn't mind taking one of his ships and having a rummage through his holds.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).PlayerLine("{=8zxLaxKn}You'll get your share of Crusas' ill-gained wealth, never fear.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), null, null).NpcLine("{=Sl45Pmxg}I shall see you shortly in Ostican, then.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsBjolgur), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.FinishQuest;
			}).CloseDialog().CloseDialog(), this);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001E878 File Offset: 0x0001CA78
		private void TalkToBjolgur()
		{
			Campaign.Current.CampaignMissionManager.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, true, false, false, false, true), new ConversationCharacterData(NavalStorylineData.Bjolgur.CharacterObject, PartyBase.MainParty, true, true, false, false, false, true), "conversation_scene_sea_multi_agent", "", true);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001E8D0 File Offset: 0x0001CAD0
		private bool MultiAgentConversationCondition()
		{
			if (base.IsOngoing && Hero.OneToOneConversationHero != null && Hero.OneToOneConversationHero == NavalStorylineData.Bjolgur && this.HasBattleWon() && this.HasTalkedToSailors())
			{
				this.AddGangradirToConversation(false);
				StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
				return true;
			}
			return false;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001E924 File Offset: 0x0001CB24
		private Vec3 GetGangradirTeleportPosition()
		{
			Vec3 randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(Agent.Main.Position + Agent.Main.LookRotation.s * 3f, 1f, 1.5f, false);
			int num = 20;
			while (Mission.Current.Scene.GetNavigationMeshForPosition(ref randomPositionAroundPoint) == UIntPtr.Zero && num > 0)
			{
				randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(Agent.Main.Position + Agent.Main.LookRotation.s * 3f, 1f, 1.5f, false);
				num--;
			}
			return randomPositionAroundPoint;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001E9D8 File Offset: 0x0001CBD8
		private void AddGangradirToConversation(bool isAgentSpawned)
		{
			Agent item;
			if (!isAgentSpawned)
			{
				AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gangradir.CharacterObject);
				agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
				Vec3 globalPosition = Mission.Current.Scene.FindEntityWithName("free_infantry_spawn_point_0").GlobalPosition;
				agentBuildData.InitialPosition(ref globalPosition);
				AgentBuildData agentBuildData2 = agentBuildData;
				Vec2 vec = Agent.Main.LookDirection.AsVec2;
				vec = vec.Normalized();
				agentBuildData2.InitialDirection(ref vec);
				agentBuildData.NoHorses(true);
				item = Mission.Current.SpawnAgent(agentBuildData, false);
			}
			else
			{
				item = Mission.Current.Agents.FirstOrDefault((Agent x) => this.IsGangradir(x));
				this.RemoveWalkingBehavior(NavalStorylineData.Gangradir.CharacterObject);
				this.RemoveWalkingBehavior(NavalStorylineData.Bjolgur.CharacterObject);
			}
			ConversationManager conversationManager = Campaign.Current.ConversationManager;
			MBList<IAgent> mblist = new MBList<IAgent>();
			mblist.Add(item);
			conversationManager.AddConversationAgents(mblist, true);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
		private void RemoveWalkingBehavior(CharacterObject character)
		{
			Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Character == character);
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			agent.ClearTargetFrame();
			AgentNavigator agentNavigator = component.AgentNavigator;
			if (agentNavigator == null)
			{
				return;
			}
			DailyBehaviorGroup behaviorGroup = agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>();
			if (behaviorGroup == null)
			{
				return;
			}
			behaviorGroup.RemoveBehavior<WalkingBehavior>();
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001EB2F File Offset: 0x0001CD2F
		private void FinishQuest()
		{
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001EB37 File Offset: 0x0001CD37
		private bool IsGangradir(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gangradir.CharacterObject;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001EB4B File Offset: 0x0001CD4B
		private bool IsBjolgur(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Bjolgur.CharacterObject;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001EB5F File Offset: 0x0001CD5F
		private bool IsMainAgent(IAgent agent)
		{
			return agent == Agent.Main;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001EB69 File Offset: 0x0001CD69
		private void RemoveHero(Hero hero)
		{
			hero.ChangeState(6);
			LocationComplex locationComplex = LocationComplex.Current;
			if (locationComplex != null)
			{
				locationComplex.RemoveCharacterIfExists(hero);
			}
			LeaveSettlementAction.ApplyForCharacterOnly(hero);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001EB8C File Offset: 0x0001CD8C
		private void OnTalkedToSailors()
		{
			this.AddState(SpeakToTheSailorsQuest.QuestState.TalkedToSailors);
			TextObject textObject = new TextObject("{=FOQ5YOWH}You talked to {HERO.NAME}, and agreed to pilot a fireship and help the Sturgians run the Sea Hound blockade.", null);
			TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.Bjolgur.CharacterObject, false);
			base.AddLog(textObject, false);
			Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
			{
				this.RemoveHero(NavalStorylineData.Bjolgur);
				Mission.Current.EndMission();
			};
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
		private void CreateHoundsParty()
		{
			CampaignVec2 campaignVec = NavigationHelper.FindPointAroundPosition(MobileParty.MainParty.Position, 2, 3f, 1f, true, false);
			TextObject textObject = new TextObject("{=27QTvW27}Vlandian Pirates", null);
			this._houndsParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(campaignVec, 1f, this._settlement, textObject, Clan.FindFirst((Clan x) => x.StringId == "northern_pirates"), this._houndsTemplate, null, "", "", 0f, false);
			this._houndsParty.SetPartyUsedByQuest(true);
			this._houndsParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			this._houndsParty.Party.SetCustomBanner(NavalStorylineData.CorsairBanner);
			ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>("fore_heavy_ballista_pot");
			ShipUpgradePiece object2 = MBObjectManager.Instance.GetObject<ShipUpgradePiece>("sails_lvl2");
			ShipUpgradePiece object3 = MBObjectManager.Instance.GetObject<ShipUpgradePiece>("fore_heavy_ballista_pot");
			foreach (Ship ship in this._houndsParty.Ships)
			{
				if (ship.HasSlot("fore"))
				{
					if (ship.ShipHull.StringId == "burning_cog_ship")
					{
						ship.SetPieceAtSlot("fore", object3);
					}
					else
					{
						ship.SetPieceAtSlot("fore", @object);
					}
				}
				if (ship.HasSlot("sail") && ship.ShipHull.StringId != "burning_cog_ship")
				{
					ship.SetPieceAtSlot("sail", object2);
				}
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001ED94 File Offset: 0x0001CF94
		private void CreateMerchantsParty()
		{
			CampaignVec2 campaignVec = NavigationHelper.FindPointAroundPosition(MobileParty.MainParty.Position, 2, 3f, 1f, true, false);
			TextObject textObject = new TextObject("{=CElcGl2R}Sturgian Merchants", null);
			this._merchantParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(campaignVec, 3f, this._settlement, textObject, this._settlement.OwnerClan, this._merchantsTemplate, null, "", "", 0f, false);
			this._merchantParty.SetPartyUsedByQuest(true);
			this._merchantParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001EE20 File Offset: 0x0001D020
		private void StartBattle(bool fromCheckPoint)
		{
			this.AddState(SpeakToTheSailorsQuest.QuestState.BattleStarted);
			if (PartyBase.MainParty.MapEventSide == null)
			{
				PlayerEncounter.Start();
				PlayerEncounter.Current.SetupFields(this._houndsParty.Party, PartyBase.MainParty);
				PlayerEncounter.StartBattle();
			}
			this.CreateMerchantsParty();
			this._merchantParty.MapEventSide = PartyBase.MainParty.MapEventSide;
			NavalMissions.OpenBlockedEstuaryMission(this.GetMissionInitializerRecord(), this._houndsParty, fromCheckPoint);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001EE93 File Offset: 0x0001D093
		public void OnCheckPointReached()
		{
			this.AddState(SpeakToTheSailorsQuest.QuestState.CheckpointReached);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001EE9C File Offset: 0x0001D09C
		private MissionInitializerRecord GetMissionInitializerRecord()
		{
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_3_quest_3");
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
			navalMissionInitializerTemplate.TerrainType = faceTerrainType;
			navalMissionInitializerTemplate.NeedsRandomTerrain = false;
			navalMissionInitializerTemplate.PlayingInCampaignMode = true;
			navalMissionInitializerTemplate.RandomTerrainSeed = MBRandom.RandomInt(10000);
			navalMissionInitializerTemplate.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			navalMissionInitializerTemplate.SceneHasMapPatch = false;
			return navalMissionInitializerTemplate;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001EF25 File Offset: 0x0001D125
		private void DestroyParty(ref MobileParty mobileParty)
		{
			if (mobileParty != null && mobileParty.IsActive)
			{
				if (mobileParty.MapEventSide != null)
				{
					mobileParty.MapEventSide = null;
				}
				DestroyPartyAction.Apply(null, mobileParty);
				mobileParty = null;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001EF50 File Offset: 0x0001D150
		private bool HasTalkedToSailors()
		{
			return (this._state & SpeakToTheSailorsQuest.QuestState.TalkedToSailors) == SpeakToTheSailorsQuest.QuestState.TalkedToSailors;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001EF5D File Offset: 0x0001D15D
		private bool HasBattleStarted()
		{
			return (this._state & SpeakToTheSailorsQuest.QuestState.BattleStarted) == SpeakToTheSailorsQuest.QuestState.BattleStarted;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001EF6A File Offset: 0x0001D16A
		private bool HasBattleWon()
		{
			return (this._state & SpeakToTheSailorsQuest.QuestState.BattleWon) == SpeakToTheSailorsQuest.QuestState.BattleWon;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001EF77 File Offset: 0x0001D177
		private bool CheckPointReached()
		{
			return (this._state & SpeakToTheSailorsQuest.QuestState.CheckpointReached) == SpeakToTheSailorsQuest.QuestState.CheckpointReached;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001EF84 File Offset: 0x0001D184
		private bool HadEncounterWithBjolgur()
		{
			return (this._state & SpeakToTheSailorsQuest.QuestState.HadEncounterWithBjolgor) == SpeakToTheSailorsQuest.QuestState.HadEncounterWithBjolgor;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001EF93 File Offset: 0x0001D193
		private void AddState(SpeakToTheSailorsQuest.QuestState state)
		{
			this._state |= state;
		}

		// Token: 0x0400025E RID: 606
		private const string SeaHoundsTemplateStringId = "storyline_act3_quest_3_sea_hounds_template";

		// Token: 0x0400025F RID: 607
		private const string MerchantsTemplateStringId = "storyline_act3_quest_3_merchants_template";

		// Token: 0x04000260 RID: 608
		private const string InterceptedMenuId = "hounds_3_intercepted";

		// Token: 0x04000261 RID: 609
		private const string EncounterMenuId = "quest3_encounter_invisible_menu";

		// Token: 0x04000262 RID: 610
		private const string BattleScene = "naval_storyline_act_3_quest_3";

		// Token: 0x04000263 RID: 611
		private const string ShipBallistaSlotId = "fore";

		// Token: 0x04000264 RID: 612
		private const string ShipSailSlotId = "sail";

		// Token: 0x04000265 RID: 613
		private const string BurningShipBallistaId = "fore_heavy_ballista_pot";

		// Token: 0x04000266 RID: 614
		private const string ExplosiveShipBallistaId = "fore_multi_ballista_stone";

		// Token: 0x04000267 RID: 615
		private const string GalleySailId = "sails_lvl2";

		// Token: 0x04000268 RID: 616
		public const string FishingShipId = "burning_fishing_ship";

		// Token: 0x04000269 RID: 617
		public const string BurningTradeCogId = "burning_cog_ship";

		// Token: 0x0400026A RID: 618
		public const string TradeCogId = "ship_trade_cog_q3";

		// Token: 0x0400026B RID: 619
		private PartyTemplateObject _houndsTemplate;

		// Token: 0x0400026C RID: 620
		private PartyTemplateObject _merchantsTemplate;

		// Token: 0x0400026D RID: 621
		[SaveableField(0)]
		private Settlement _settlement;

		// Token: 0x0400026E RID: 622
		[SaveableField(1)]
		private MobileParty _houndsParty;

		// Token: 0x0400026F RID: 623
		private MobileParty _merchantParty;

		// Token: 0x04000270 RID: 624
		[SaveableField(2)]
		private SpeakToTheSailorsQuest.QuestState _state;

		// Token: 0x0200019A RID: 410
		public class SpeakToTheSailorsQuestTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x060017A8 RID: 6056 RVA: 0x0009E704 File Offset: 0x0009C904
			public SpeakToTheSailorsQuestTypeDefiner() : base(312250)
			{
			}

			// Token: 0x060017A9 RID: 6057 RVA: 0x0009E711 File Offset: 0x0009C911
			protected override void DefineClassTypes()
			{
			}

			// Token: 0x060017AA RID: 6058 RVA: 0x0009E713 File Offset: 0x0009C913
			protected override void DefineEnumTypes()
			{
				base.AddEnumDefinition(typeof(SpeakToTheSailorsQuest.QuestState), 100, null);
			}
		}

		// Token: 0x0200019B RID: 411
		[Flags]
		private enum QuestState
		{
			// Token: 0x04000C0A RID: 3082
			None = 0,
			// Token: 0x04000C0B RID: 3083
			TalkedToSailors = 1,
			// Token: 0x04000C0C RID: 3084
			BattleStarted = 2,
			// Token: 0x04000C0D RID: 3085
			BattleWon = 4,
			// Token: 0x04000C0E RID: 3086
			CheckpointReached = 8,
			// Token: 0x04000C0F RID: 3087
			HadEncounterWithBjolgor = 16
		}
	}
}
