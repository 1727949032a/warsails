using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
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
	// Token: 0x0200003B RID: 59
	public class SetSailAndEscortTheFortuneSeekersQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001B75E File Offset: 0x0001995E
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001B766 File Offset: 0x00019966
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest1;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0001B769 File Offset: 0x00019969
		public bool HasMetMerchants
		{
			get
			{
				return this._hasMetMerchantParty;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001B771 File Offset: 0x00019971
		public bool HasSavedMerchants
		{
			get
			{
				return this._isMerchantPartySaved;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0001B779 File Offset: 0x00019979
		public bool IsConversationHeroTheMerchant
		{
			get
			{
				return CharacterObject.OneToOneConversationCharacter == this._merchantCharacter;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0001B788 File Offset: 0x00019988
		private TextObject QuestSecondPhaseStartLog
		{
			get
			{
				TextObject textObject = new TextObject("{=ycq46riU}Escort the Vlandian merchants the rest of the way to {SETTLEMENT_LINK}.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0001B7AB File Offset: 0x000199AB
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_1_main_party_template";
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0001B7B2 File Offset: 0x000199B2
		private TextObject MerchantPartyArrivedToHomeSettlementNotification
		{
			get
			{
				TextObject textObject = new TextObject("{=7ZFbP4TO}You have successfully escorted the Vlandian merchants to {SETTLEMENT_LINK}.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0001B7D5 File Offset: 0x000199D5
		private TextObject FailLogText
		{
			get
			{
				return new TextObject("{=F0bGPXyz}You failed to defend the Vlandian merchants.", null);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0001B7E2 File Offset: 0x000199E2
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=ntIGLPdc}Escort the Vlandian Merchants", null);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001B7EF File Offset: 0x000199EF
		private TextObject _descriptionLogText
		{
			get
			{
				return new TextObject("{=ik68yVRc}Guard a Vlandian merchant ship sailing home from Beinland.", null);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001B7FC File Offset: 0x000199FC
		private TextObject _allyDefeatedText
		{
			get
			{
				return new TextObject("{=9sfcVI0Q}Your allies were defeated. You will have to try again.", null);
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001B809 File Offset: 0x00019A09
		public SetSailAndEscortTheFortuneSeekersQuest(string questId, Hero questGiver, Settlement targetSettlement) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._willProgressStoryline = false;
			this._targetSettlement = targetSettlement;
			this.SetMerchantCharacterReference();
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001B83B File Offset: 0x00019A3B
		protected override void SetDialogs()
		{
			this.AddMerchantDialogue();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001B843 File Offset: 0x00019A43
		protected override void InitializeQuestOnGameLoadInternal()
		{
			this.SetMerchantCharacterReference();
			this.AddGameMenus();
			this.SetDialogs();
			this.SetBanditSpawnPositions();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001B85D File Offset: 0x00019A5D
		private void SetMerchantCharacterReference()
		{
			this._merchantCharacter = MBObjectManager.Instance.GetObject<CharacterObject>("vlandian_fortune_seekers");
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001B874 File Offset: 0x00019A74
		protected override void OnStartQuestInternal()
		{
			this.AddGameMenus();
			this.SetDialogs();
			this.SpawnMerchantParty();
			this.SetBanditSpawnPositions();
			CampaignVec2 banditSpawnPosition = this.GetBanditSpawnPosition(0);
			this._initialBanditParty = this.SpawnBanditParty("set_sail_and_escort_generic_party_1", Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_generic_party_template"), false, banditSpawnPosition);
			this._willProgressStoryline = true;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001B8D0 File Offset: 0x00019AD0
		private void SetBanditSpawnPositions()
		{
			this._banditSpawnPositions = new List<Vec2>
			{
				new Vec2(200f, 655f),
				new Vec2(202f, 615f),
				new Vec2(210f, 595f)
			};
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001B928 File Offset: 0x00019B28
		private CampaignVec2 GetBanditSpawnPosition(int index)
		{
			Vec2 vec = this._banditSpawnPositions[index];
			return NavigationHelper.FindReachablePointAroundPosition(new CampaignVec2(vec, false), 2, 5f, 0f, false);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001B95C File Offset: 0x00019B5C
		protected override void IsNavalQuestPartyInternal(PartyBase party, NavalStorylinePartyData data)
		{
			MobileParty initialBanditParty = this._initialBanditParty;
			if (((initialBanditParty != null) ? initialBanditParty.Party : null) != party)
			{
				MobileParty secondBanditParty = this._secondBanditParty;
				if (((secondBanditParty != null) ? secondBanditParty.Party : null) != party)
				{
					MobileParty merchantParty = this._merchantParty;
					if (((merchantParty != null) ? merchantParty.Party : null) == party)
					{
						PartyTemplateObject @object = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_caravan_party_template");
						data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(@object).ResultNumber;
						data.IsQuestParty = true;
						return;
					}
					MobileParty specialBanditParty = this._specialBanditParty;
					if (((specialBanditParty != null) ? specialBanditParty.Party : null) == party)
					{
						PartyTemplateObject object2 = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_special_party_template");
						data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(object2).ResultNumber;
						data.IsQuestParty = true;
					}
					return;
				}
			}
			PartyTemplateObject object3 = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_generic_party_template");
			data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(object3).ResultNumber;
			data.IsQuestParty = true;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001BA54 File Offset: 0x00019C54
		private void AddMerchantDialogue()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 100).NpcLine("{=6QkMVCgz}Ahoy! It's good to have you with us. We've seen sails, and I reckon that there are still pirates about.", null, null, null, null).Condition(() => this._hasMetMerchantParty && !this._isMerchantPartySaved && CharacterObject.OneToOneConversationCharacter == this._merchantCharacter).CloseDialog(), this);
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 100).NpcLine("{=acz9UxsD}Thank the Heavens. And thank you. Those Sea Hound vessels would have torn us to pieces. You came just in time.", null, null, null, null).Condition(() => this._isMerchantPartySaved && !this._isAfterFightDialogDone && CharacterObject.OneToOneConversationCharacter == this._merchantCharacter).NpcLine("{=CowdyMzB}We would still wish to show you our gratitude. I took a collection among the men whose lives you saved today. We wish to offer you a barrel of oil and a bundle of ivory. These are the rewards of our labor over the past months, but they would mean nothing to us if our ship were seized by pirates.", null, null, null, null).Consequence(delegate()
			{
				base.AddLog(this.QuestSecondPhaseStartLog, false);
				this._isAfterFightDialogDone = true;
			}).BeginPlayerOptions(null, false).PlayerOption("{=e69pk8m2}I accept your gift. Let us return to Ostican.", null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.AcceptGifts)).CloseDialog().PlayerOption("{=sacjGtbK}You risked much for those goods. Keep them.", null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.RejectGifts)).CloseDialog().EndPlayerOptions().CloseDialog(), this);
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 100).NpcLine("{=acz9UxsD}Thank the Heavens. And thank you. Those Sea Hound vessels would have torn us to pieces. You came just in time.", null, null, null, null).Condition(() => this._isMerchantPartySaved && this._isAfterFightDialogDone && CharacterObject.OneToOneConversationCharacter == this._merchantCharacter).CloseDialog(), this);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001BB92 File Offset: 0x00019D92
		public void OnMerchantsMet()
		{
			this._hasMetMerchantParty = true;
			this.DirectMerchantPartyToBase();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001BBA4 File Offset: 0x00019DA4
		private void AcceptGifts()
		{
			ItemRosterElement itemRosterElement;
			itemRosterElement..ctor(Extensions.GetRandomElementWithPredicate<ItemObject>(Items.All, (ItemObject x) => x.IsTradeGood && x.ItemCategory == DefaultItemCategories.Oil), 1, null);
			PartyBase.MainParty.ItemRoster.AddToCounts(itemRosterElement.EquipmentElement, itemRosterElement.Amount);
			ItemRosterElement itemRosterElement2;
			itemRosterElement2..ctor(Extensions.GetRandomElementWithPredicate<ItemObject>(Items.All, (ItemObject x) => x.IsTradeGood && x.ItemCategory == NavalItemCategories.WalrusTusk), 1, null);
			PartyBase.MainParty.ItemRoster.AddToCounts(itemRosterElement2.EquipmentElement, itemRosterElement2.Amount);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001BC51 File Offset: 0x00019E51
		private void RejectGifts()
		{
			TraitLevelingHelper.OnIssueSolvedThroughQuest(Hero.MainHero, new Tuple<TraitObject, int>[]
			{
				new Tuple<TraitObject, int>(DefaultTraits.Generosity, 50)
			});
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001BC74 File Offset: 0x00019E74
		protected override void HourlyTick()
		{
			if (this._merchantParty != null && this._merchantParty.IsActive && base.IsOngoing)
			{
				if (this._merchantParty.MapEvent == null)
				{
					float getEncounterJoiningRadius = Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius;
					if (!this._hasMetMerchantParty && this._merchantParty.Position.DistanceSquared(MobileParty.MainParty.Position) <= getEncounterJoiningRadius * getEncounterJoiningRadius)
					{
						EncounterManager.StartPartyEncounter(MobileParty.MainParty.Party, this._merchantParty.Party);
					}
					if (!this._isMerchantPartySaved && this.GetActiveBanditParty() != null && this._merchantParty.Position.DistanceSquared(this.GetActiveBanditParty().Position) <= getEncounterJoiningRadius * getEncounterJoiningRadius)
					{
						MBInformationManager.AddQuickInformation(new TextObject("{=cjkHktxl}The merchant party is under attack.", null), 0, null, null, "event:/ui/notification/quest_update");
						EncounterManager.StartPartyEncounter(this.GetActiveBanditParty().Party, this._merchantParty.Party);
						return;
					}
					if (this._merchantParty.Position.DistanceSquared(NavalStorylineData.HomeSettlement.PortPosition) <= 100f)
					{
						MBInformationManager.AddQuickInformation(this.MerchantPartyArrivedToHomeSettlementNotification, 0, null, null, "");
						base.CompleteQuestWithSuccess();
						return;
					}
					SetSailAndEscortTheFortuneSeekersQuest.UtilizePartyEscortBehavior(this._merchantParty, MobileParty.MainParty, ref this._isMerchantPartyWaitingForEscort, 7f, 11f, new MobilePartyHelper.ResumePartyEscortBehaviorDelegate(this.DirectMerchantPartyToBase), false);
					MobileParty activeBanditParty = this.GetActiveBanditParty();
					if (activeBanditParty != null && PlayerCaptivity.CaptorParty != activeBanditParty.Party)
					{
						if (!base.IsTracked(activeBanditParty) && activeBanditParty.Position.Distance(MobileParty.MainParty.Position) < MobileParty.MainParty.SeeingRange)
						{
							base.AddTrackedObject(activeBanditParty);
						}
						SetPartyAiAction.GetActionForEngagingParty(activeBanditParty, this._merchantParty, 2, false);
						activeBanditParty.Ai.SetDoNotMakeNewDecisions(true);
					}
					this.AdjustMerchantPartySpeed();
					return;
				}
				else if (this._merchantParty.MapEvent.IsInvulnerable && this._merchantParty.MapEvent.BattleStartTime.ElapsedHoursUntilNow > 8f)
				{
					this._merchantParty.MapEvent.IsInvulnerable = false;
				}
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001BE90 File Offset: 0x0001A090
		private MobileParty GetActiveBanditParty()
		{
			MobileParty result;
			if ((result = this._initialBanditParty) == null)
			{
				result = (this._secondBanditParty ?? this._specialBanditParty);
			}
			return result;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001BEAC File Offset: 0x0001A0AC
		private void DirectMerchantPartyToBase()
		{
			SetPartyAiAction.GetActionForVisitingSettlement(this._merchantParty, NavalStorylineData.HomeSettlement, 2, false, true);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001BEC4 File Offset: 0x0001A0C4
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			CampaignEvents.MapEventStarted.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, PartyBase>(this.MapEventStarted));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.BeforeGameMenuOpenedEvent.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnBeforeGameMenuOpened));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001BF44 File Offset: 0x0001A144
		private void OnBeforeGameMenuOpened(MenuCallbackArgs args)
		{
			if (NavalStorylineData.IsNavalStoryLineActive() && PlayerEncounter.Current != null && PlayerEncounter.EncounteredParty != null && PlayerEncounter.EncounteredParty.IsNavalStorylineQuestParty())
			{
				MenuContext menuContext = args.MenuContext;
				object obj;
				if (menuContext == null)
				{
					obj = null;
				}
				else
				{
					GameMenu gameMenu = menuContext.GameMenu;
					obj = ((gameMenu != null) ? gameMenu.StringId : null);
				}
				object a = obj;
				if (a == "naval_storyline_encounter_meeting")
				{
					if (PlayerEncounter.EncounteredParty == this._merchantParty.Party)
					{
						if (PlayerEncounter.MeetingDone)
						{
							PlayerEncounter.LeaveEncounter = true;
						}
					}
					else
					{
						PlayerEncounter.SetMeetingDone();
					}
				}
				if (a == "naval_storyline_encounter" && this.GetActiveBanditParty() != null)
				{
					MobileParty initialBanditParty = this._initialBanditParty;
					if (((initialBanditParty != null) ? initialBanditParty.Party : null) != PlayerEncounter.EncounteredParty)
					{
						MobileParty secondBanditParty = this._secondBanditParty;
						if (((secondBanditParty != null) ? secondBanditParty.Party : null) != PlayerEncounter.EncounteredParty)
						{
							return;
						}
					}
					if (PlayerEncounter.EncounteredBattle == null || !PlayerEncounter.EncounteredBattle.HasWinner)
					{
						MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
						if (encounteredBattle == null || !encounteredBattle.InvolvedParties.Contains(this._merchantParty.Party))
						{
							MBTextManager.SetTextVariable("ENCOUNTER_TEXT", new TextObject("{=Iu7TkxZo}“A ship! A ship!” calls out one of your lookouts. You can see it too - a square sail, outlined against the steel-gray northern sky. One the Sea Hounds has spotted you, and thinks to make you its prey.", null), false);
							return;
						}
						MBTextManager.SetTextVariable("ENCOUNTER_TEXT", new TextObject("{=XfqPvVDc}“A ship! A ship!” calls out one of your lookouts. You can see it too - a square sail, outlined against the steel-gray northern sky. One of the Sea Hounds stalking the merchant seems to be closing in on its prey.", null), false);
					}
				}
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001C084 File Offset: 0x0001A284
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (args.MenuContext.GameMenu.StringId == "naval_storyline_encounter" && this.GetActiveBanditParty() != null && PlayerEncounter.Current != null)
			{
				IEnumerable<PartyBase> involvedParties = PlayerEncounter.EncounteredBattle.InvolvedParties;
				MobileParty specialBanditParty = this._specialBanditParty;
				if (involvedParties.Contains((specialBanditParty != null) ? specialBanditParty.Party : null) || PlayerEncounter.EncounteredMobileParty == this._specialBanditParty)
				{
					GameMenu.SwitchToMenu("naval_storyline_act3_quest1_setpiece_menu");
				}
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		private void OnMissionEnded(IMission mission)
		{
			if (Mission.Current.IsNavalBattle && PlayerEncounter.Current != null && PlayerEncounter.EncounteredParty != null)
			{
				MobileParty specialBanditParty = this._specialBanditParty;
				if (((specialBanditParty != null) ? specialBanditParty.Party : null) == PlayerEncounter.EncounteredParty && PlayerEncounter.Battle != null && PlayerEncounter.Battle.BattleState == 1)
				{
					this._specialBattleWon = true;
					this._isMerchantPartySaved = true;
				}
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001C15C File Offset: 0x0001A35C
		private void SpawnMerchantParty()
		{
			TextObject textObject = new TextObject("{=FyfpoKvX}Vlandian Merchants", null);
			CampaignVec2 portPosition = this._targetSettlement.PortPosition;
			PartyTemplateObject @object = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_caravan_party_template");
			this._merchantParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(portPosition, 0.1f, NavalStorylineData.HomeSettlement, textObject, Clan.PlayerClan, @object, null, "camel", "camel_saddle_b", MobileParty.MainParty.Speed * 1.5f, false);
			Ship ship = this._merchantParty.Ships.FirstOrDefault<Ship>();
			if (ship != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in SetSailAndEscortTheFortuneSeekersQuest.MerchantShipUpgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
			}
			foreach (Ship ship2 in this._merchantParty.Ships)
			{
				ship2.IsInvulnerable = true;
			}
			this._merchantParty.MemberRoster.AddToCounts(this._merchantCharacter, 1, false, 0, 0, true, -1);
			this._merchantParty.ItemRoster.AddToCounts(DefaultItems.Grain, 40);
			this._merchantParty.IgnoreByOtherPartiesTill(base.QuestDueTime);
			SetPartyAiAction.GetActionForEngagingParty(this._merchantParty, MobileParty.MainParty, 2, false);
			this._merchantParty.Ai.SetDoNotMakeNewDecisions(true);
			this._merchantParty.SetPartyUsedByQuest(true);
			base.AddTrackedObject(this._merchantParty);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001C318 File Offset: 0x0001A518
		private void AdjustMerchantPartySpeed()
		{
			if (!this._hasMetMerchantParty)
			{
				return;
			}
			MobileParty activeBanditParty = this.GetActiveBanditParty();
			MobileParty mobileParty = MobileParty.MainParty;
			if (!mobileParty.IsActive || activeBanditParty == null || !activeBanditParty.IsActive)
			{
				return;
			}
			float num = Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius * 2.5f;
			if (activeBanditParty.Position.DistanceSquared(this._merchantParty.Position) <= num * num)
			{
				mobileParty = activeBanditParty;
			}
			float referencePartySpeed = this.GetReferencePartySpeed(mobileParty);
			float speed = this._merchantParty.Speed;
			CustomPartyComponent customPartyComponent = this._merchantParty.PartyComponent as CustomPartyComponent;
			while (referencePartySpeed < speed || this.ShouldMerchantPartyCatchUpWithParty(mobileParty, referencePartySpeed, speed))
			{
				referencePartySpeed = this.GetReferencePartySpeed(mobileParty);
				if (speed > referencePartySpeed || MBMath.ApproximatelyEqualsTo(referencePartySpeed, speed, 1E-05f))
				{
					customPartyComponent.SetBaseSpeed(customPartyComponent.BaseSpeed - 0.05f);
				}
				else if (this.ShouldMerchantPartyCatchUpWithParty(mobileParty, referencePartySpeed, speed))
				{
					customPartyComponent.SetBaseSpeed(customPartyComponent.BaseSpeed + 0.05f);
				}
				speed = this._merchantParty.Speed;
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001C424 File Offset: 0x0001A624
		private bool ShouldMerchantPartyCatchUpWithParty(MobileParty referenceParty, float cachedReferencePartySpeed, float cachedMerchantPartySpeed)
		{
			return referenceParty.IsMainParty && cachedMerchantPartySpeed <= 4.5f && MathF.Abs(cachedMerchantPartySpeed - cachedReferencePartySpeed) > 1f;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001C448 File Offset: 0x0001A648
		private float GetReferencePartySpeed(MobileParty referenceParty)
		{
			float num = 1f;
			if (referenceParty.IsActive)
			{
				num = referenceParty.Speed;
				if (referenceParty == this.GetActiveBanditParty())
				{
					num -= 0.5f;
				}
			}
			return num;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001C47C File Offset: 0x0001A67C
		private MobileParty SpawnBanditParty(string stringId, PartyTemplateObject partyTemplate, bool isSpecialParty, CampaignVec2 banditPartyPosition)
		{
			Hideout hideout = SettlementHelper.FindNearestHideoutToMobileParty(MobileParty.MainParty, 3, (Settlement x) => x.IsActive);
			Clan clan = Clan.All.FirstOrDefault((Clan x) => x.StringId == "northern_pirates");
			MobileParty mobileParty = BanditPartyComponent.CreateBanditParty(stringId, clan, hideout.Settlement.Hideout, false, partyTemplate, banditPartyPosition);
			mobileParty.Party.SetCustomName(new TextObject("{=SKC3FeGR}Sea Hounds", null));
			mobileParty.SetPartyUsedByQuest(true);
			mobileParty.SetLandNavigationAccess(false);
			foreach (Ship ship in mobileParty.Ships)
			{
				ship.IsInvulnerable = true;
				if (isSpecialParty)
				{
					ship.IsTradeable = false;
					ship.IsUsedByQuest = true;
				}
			}
			Ship ship2 = mobileParty.Ships.FirstOrDefault<Ship>();
			if (ship2 != null)
			{
				if (isSpecialParty)
				{
					using (Dictionary<string, string>.Enumerator enumerator2 = SetSailAndEscortTheFortuneSeekersQuest.SpecialBanditShipUpgradePieces.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<string, string> keyValuePair = enumerator2.Current;
							if (ship2.HasSlot(keyValuePair.Key))
							{
								ship2.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
							}
						}
						goto IL_1AB;
					}
				}
				foreach (KeyValuePair<string, string> keyValuePair2 in SetSailAndEscortTheFortuneSeekersQuest.RegularBanditShipUpgradePieces)
				{
					if (ship2.HasSlot(keyValuePair2.Key))
					{
						ship2.SetPieceAtSlot(keyValuePair2.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair2.Value));
					}
				}
			}
			IL_1AB:
			mobileParty.IgnoreByOtherPartiesTill(base.QuestDueTime);
			mobileParty.Ai.SetDoNotMakeNewDecisions(true);
			mobileParty.Party.SetCustomBanner(NavalStorylineData.CorsairBanner);
			return mobileParty;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001C688 File Offset: 0x0001A888
		private void MapEventStarted(MapEvent mapEvent, PartyBase attackerParty, PartyBase defenderParty)
		{
			if (attackerParty.IsNavalStorylineQuestParty())
			{
				foreach (Ship ship in attackerParty.Ships)
				{
					ship.IsInvulnerable = false;
				}
			}
			if (defenderParty.IsNavalStorylineQuestParty())
			{
				foreach (Ship ship2 in defenderParty.Ships)
				{
					ship2.IsInvulnerable = false;
				}
			}
			if (defenderParty.MobileParty == this._merchantParty && attackerParty.MobileParty == this.GetActiveBanditParty())
			{
				mapEvent.IsInvulnerable = true;
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001C74C File Offset: 0x0001A94C
		private void MapEventEnded(MapEvent mapEvent)
		{
			if (!this._isMerchantPartySaved && mapEvent.WinningSide != -1 && mapEvent.DefeatedSide != -1)
			{
				MapEventSide mapEventSide = mapEvent.GetMapEventSide(mapEvent.WinningSide);
				MapEventSide mapEventSide2 = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
				MobileParty banditParty = this.GetActiveBanditParty();
				if (mapEventSide2.Parties.Any((MapEventParty t) => t.Party == this._merchantParty.Party) && !mapEventSide2.IsMainPartyAmongParties())
				{
					this.OnMerchantPartyDestroyed();
				}
				else if (mapEventSide2.Parties.Any(delegate(MapEventParty t)
				{
					PartyBase party = t.Party;
					MobileParty banditParty = banditParty;
					return party == ((banditParty != null) ? banditParty.Party : null);
				}))
				{
					if (mapEventSide.IsMainPartyAmongParties())
					{
						if (this._merchantParty.IsActive)
						{
							this.OnBanditPartyDestroyed();
							if (this._merchantParty.MemberRoster.TotalHealthyCount == 0 && mapEvent.InvolvedParties.Contains(this._merchantParty.Party))
							{
								this._merchantParty.MemberRoster.Clear();
								this._merchantParty.MemberRoster.AddToCounts(this._merchantCharacter, 11, false, 0, 0, true, -1);
							}
						}
						else
						{
							this.OnMerchantPartyDestroyed();
						}
					}
					else
					{
						this.OnMerchantSurvivedWithoutHelp();
					}
				}
				if (banditParty != null && banditParty.IsActive && mapEvent.InvolvedParties.Contains(banditParty.Party) && banditParty.NavigationCapability.HasFlag(2))
				{
					banditParty.SetMovePatrolAroundSettlement(NavalStorylineData.HomeSettlement, 2, true);
				}
			}
			if (this._merchantParty != null && this._merchantParty.IsActive && mapEvent.InvolvedParties.Contains(this._merchantParty.Party) && !this._isMerchantPartySaved && this._merchantParty.MemberRoster.TotalHealthyCount > 0)
			{
				this.DirectMerchantPartyToBase();
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001C920 File Offset: 0x0001AB20
		private void OnBanditPartyDestroyed()
		{
			if (this.GetActiveBanditParty() == this._initialBanditParty)
			{
				CampaignVec2 banditSpawnPosition = this.GetBanditSpawnPosition(1);
				this._secondBanditParty = this.SpawnBanditParty("set_sail_and_escort_generic_party_1", Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_generic_party_template"), false, banditSpawnPosition);
				this._initialBanditParty = null;
				return;
			}
			if (this.GetActiveBanditParty() == this._secondBanditParty)
			{
				CampaignVec2 banditSpawnPosition2 = this.GetBanditSpawnPosition(2);
				this._specialBanditParty = this.SpawnBanditParty("set_sail_and_escort_special_party", Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_special_party_template"), true, banditSpawnPosition2);
				this._secondBanditParty = null;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001C9B8 File Offset: 0x0001ABB8
		private void OpenConversationWithMerchants()
		{
			ConversationCharacterData conversationCharacterData = new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, false);
			ConversationCharacterData conversationCharacterData2;
			conversationCharacterData2..ctor(this._merchantCharacter, this._merchantParty.Party, true, false, false, false, false, false);
			CampaignMission.OpenConversationMission(conversationCharacterData, conversationCharacterData2, "", "", false);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001CA0A File Offset: 0x0001AC0A
		private void OnMerchantPartyDestroyed()
		{
			this.ShowAllyDefeatedPopUp();
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001CA12 File Offset: 0x0001AC12
		private void OnMerchantSurvivedWithoutHelp()
		{
			this.CancelQuest(null);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001CA1B File Offset: 0x0001AC1B
		private void CancelQuest(TextObject logText = null)
		{
			base.CompleteQuestWithCancel(logText);
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001CA2C File Offset: 0x0001AC2C
		protected override void OnFinalizeInternal()
		{
			MobileParty activeBanditParty = this.GetActiveBanditParty();
			if (activeBanditParty != null && activeBanditParty.IsActive)
			{
				DestroyPartyAction.Apply(null, activeBanditParty);
			}
			if (this._merchantParty.IsActive)
			{
				if (this._merchantParty.MapEventSide != null)
				{
					this._merchantParty.MapEventSide = null;
				}
				DestroyPartyAction.ApplyForDisbanding(this._merchantParty, NavalStorylineData.HomeSettlement);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001CA88 File Offset: 0x0001AC88
		private void ShowAllyDefeatedPopUp()
		{
			object obj = new TextObject("{=cH3Kpkwg}Ally Defeated", null);
			TextObject textObject = new TextObject("{=DM6luo3c}Continue", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), this._allyDefeatedText.ToString(), true, false, textObject.ToString(), null, new Action(this.OnAllyDefeatedPopUpClosed), null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001CAEB File Offset: 0x0001ACEB
		private void OnAllyDefeatedPopUpClosed()
		{
			this.CancelQuest(this._allyDefeatedText);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		public static void UtilizePartyEscortBehavior(MobileParty escortedParty, MobileParty escortParty, ref bool isWaitingForEscortParty, float innerRadius, float outerRadius, MobilePartyHelper.ResumePartyEscortBehaviorDelegate onPartyEscortBehaviorResumed, bool showDebugSpheres = false)
		{
			if (!isWaitingForEscortParty)
			{
				if (escortParty.Position.DistanceSquared(escortedParty.Position) >= outerRadius * outerRadius)
				{
					escortedParty.SetMoveGoToPoint(escortedParty.Position, 3);
					escortedParty.Ai.CheckPartyNeedsUpdate();
					isWaitingForEscortParty = true;
					return;
				}
			}
			else if (escortParty.Position.DistanceSquared(escortedParty.Position) <= innerRadius * innerRadius)
			{
				onPartyEscortBehaviorResumed.Invoke();
				escortedParty.Ai.CheckPartyNeedsUpdate();
				isWaitingForEscortParty = false;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001CB74 File Offset: 0x0001AD74
		private void AddGameMenus()
		{
			base.AddGameMenu("naval_storyline_act3_quest1_setpiece_menu", new TextObject("{=tcfyZUb8}A brief squall cuts visibility to a few bowshots, and when it clears, you see that two Sea Hound vessels have snuck up upon the merchant’s ship and are in hot pursuit. They are much faster, so unless you can close and defeat them or draw them off, it is likely that your ally will be taken.", null), new OnInitDelegate(this.naval_storyline_act_3_quest_1_setpiece_menu_on_init), 4, 0);
			base.AddGameMenuOption("naval_storyline_act3_quest1_setpiece_menu", "naval_storyline_act3_quest1_setpiece_attack", new TextObject("{=DM6luo3c}Continue", null), new GameMenuOption.OnConditionDelegate(this.naval_storyline_act3_quest1_setpiece_attack_condition), new GameMenuOption.OnConsequenceDelegate(this.naval_storyline_act3_quest1_setpiece_attack_consequence), false, -1);
			base.AddGameMenu("set_piece_retry_menu", new TextObject("{=etH1IHNZ}You manage to put some distance between you and your enemies, and you have a moment to consider how to proceed.", null), new OnInitDelegate(this.set_piece_retry_menu_on_init), 0, 0);
			base.AddGameMenuOption("set_piece_retry_menu", "try_again_option", new TextObject("{=YHMDy3lQ}Try again", null), new GameMenuOption.OnConditionDelegate(this.set_piece_retry_menu_try_again_on_condition), new GameMenuOption.OnConsequenceDelegate(this.encounter_menu_try_again_on_consequence), false, -1);
			base.AddGameMenuOption("set_piece_retry_menu", "leave_option", new TextObject("{=3sRdGQou}Leave", null), new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.leave_on_consequence), true, -1);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001CC68 File Offset: 0x0001AE68
		private void naval_storyline_act_3_quest_1_setpiece_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001CC7A File Offset: 0x0001AE7A
		private bool naval_storyline_act3_quest1_setpiece_attack_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return true;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001CC85 File Offset: 0x0001AE85
		private void naval_storyline_act3_quest1_setpiece_attack_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001CC90 File Offset: 0x0001AE90
		private void set_piece_retry_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			if (this._specialBattleWon)
			{
				DestroyPartyAction.Apply(null, this._specialBanditParty);
				this._merchantParty.Ai.SetDoNotMakeNewDecisions(true);
				this.DirectMerchantPartyToBase();
				PlayerEncounter.Finish(true);
				this.OpenConversationWithMerchants();
				this._specialBanditParty = null;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001CCEB File Offset: 0x0001AEEB
		private bool set_piece_retry_menu_try_again_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 1;
			return true;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001CCF5 File Offset: 0x0001AEF5
		private void encounter_menu_try_again_on_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001CCFD File Offset: 0x0001AEFD
		private bool leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001CD08 File Offset: 0x0001AF08
		private void leave_on_consequence(MenuCallbackArgs args)
		{
			this.CancelQuest(this.FailLogText);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001CD18 File Offset: 0x0001AF18
		private void StartBattle()
		{
			this._specialBattleWon = false;
			if (Hero.MainHero.IsWounded)
			{
				Hero.MainHero.Heal(Hero.MainHero.WoundedHealthLimit - Hero.MainHero.HitPoints + 1, false);
			}
			PlayerEncounter.Finish(true);
			PlayerEncounter.Start();
			PlayerEncounter.Current.SetupFields(this._specialBanditParty.Party, PartyBase.MainParty);
			PlayerEncounter.StartBattle();
			this._merchantParty.MapEventSide = PlayerEncounter.Battle.GetMapEventSide(PlayerEncounter.Battle.PlayerSide);
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_3_quest_1");
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
			navalMissionInitializerTemplate.TerrainType = faceTerrainType;
			navalMissionInitializerTemplate.NeedsRandomTerrain = false;
			navalMissionInitializerTemplate.PlayingInCampaignMode = true;
			navalMissionInitializerTemplate.RandomTerrainSeed = MBRandom.RandomInt(10000);
			navalMissionInitializerTemplate.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			navalMissionInitializerTemplate.SceneHasMapPatch = false;
			PartyTemplateObject @object = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act3_quest_1_caravan_party_template");
			new MBList<Ship>(NavalDLCHelpers.GetSetPieceBattleShips(base.Template, PartyBase.MainParty));
			new MBList<Ship>(NavalDLCHelpers.GetSetPieceBattleShips(@object, this._merchantParty.Party));
			new MBList<Ship>(this._specialBanditParty.Ships);
			NavalMissions.OpenHelpingAnAllySetPieceBattleMission(navalMissionInitializerTemplate, this._merchantParty, this._specialBanditParty);
			GameMenu.ActivateGameMenu("set_piece_retry_menu");
		}

		// Token: 0x0400023E RID: 574
		private const string MerchantCharacterStringId = "vlandian_fortune_seekers";

		// Token: 0x0400023F RID: 575
		private const string Act3Quest1CaravanPartyTemplateStringId = "storyline_act3_quest_1_caravan_party_template";

		// Token: 0x04000240 RID: 576
		private const string Act3Quest1GenericPartyTemplateStringId = "storyline_act3_quest_1_generic_party_template";

		// Token: 0x04000241 RID: 577
		private const string Act3Quest1SpecialPartyTemplateStringId = "storyline_act3_quest_1_special_party_template";

		// Token: 0x04000242 RID: 578
		private const int TargetSettlementArrivalRadius = 10;

		// Token: 0x04000243 RID: 579
		private const float MapEventInvulnerabilityDurationInHours = 8f;

		// Token: 0x04000244 RID: 580
		private static readonly Dictionary<string, string> MerchantShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000245 RID: 581
		private static readonly Dictionary<string, string> RegularBanditShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl1"
			}
		};

		// Token: 0x04000246 RID: 582
		private static readonly Dictionary<string, string> SpecialBanditShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl1"
			}
		};

		// Token: 0x04000247 RID: 583
		private CharacterObject _merchantCharacter;

		// Token: 0x04000248 RID: 584
		[SaveableField(1)]
		private bool _isMerchantPartyWaitingForEscort;

		// Token: 0x04000249 RID: 585
		[SaveableField(2)]
		private bool _isMerchantPartySaved;

		// Token: 0x0400024A RID: 586
		[SaveableField(3)]
		private bool _isAfterFightDialogDone;

		// Token: 0x0400024B RID: 587
		[SaveableField(4)]
		private bool _specialBattleWon;

		// Token: 0x0400024C RID: 588
		[SaveableField(5)]
		private MobileParty _merchantParty;

		// Token: 0x0400024D RID: 589
		[SaveableField(6)]
		private MobileParty _initialBanditParty;

		// Token: 0x0400024E RID: 590
		[SaveableField(7)]
		private MobileParty _secondBanditParty;

		// Token: 0x0400024F RID: 591
		[SaveableField(8)]
		private MobileParty _specialBanditParty;

		// Token: 0x04000250 RID: 592
		[SaveableField(9)]
		private Settlement _targetSettlement;

		// Token: 0x04000251 RID: 593
		[SaveableField(10)]
		private bool _willProgressStoryline;

		// Token: 0x04000252 RID: 594
		[SaveableField(11)]
		private bool _hasMetMerchantParty;

		// Token: 0x04000253 RID: 595
		private List<Vec2> _banditSpawnPositions;
	}
}
