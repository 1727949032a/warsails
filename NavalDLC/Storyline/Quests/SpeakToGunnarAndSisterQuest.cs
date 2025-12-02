using System;
using System.Linq;
using Helpers;
using NavalDLC.Storyline.CampaignBehaviors;
using NavalDLC.Storyline.MissionControllers;
using SandBox.Conversation.MissionLogics;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003D RID: 61
	public class SpeakToGunnarAndSisterQuest : QuestBase
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0001D15D File Offset: 0x0001B35D
		private TextObject _startLog
		{
			get
			{
				TextObject textObject = new TextObject("{=vhqRTs5p}Look for {GUNNAR.NAME} and your sister in Ostican harbor.", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "GUNNAR", NavalStorylineData.Gangradir.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0001D180 File Offset: 0x0001B380
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=9VzikXB0}Speak to Gunnar and Your Sister", null);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001D18D File Offset: 0x0001B38D
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001D190 File Offset: 0x0001B390
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001D193 File Offset: 0x0001B393
		public SpeakToGunnarAndSisterQuest(Quest5SetPieceBattleMissionController.BossFightOutComeEnum bossFightOutcome) : base("naval_storyline_act3_quest5_end", NavalStorylineData.Gangradir, CampaignTime.Never, 0)
		{
			this._bossFightOutcome = bossFightOutcome;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001D1B2 File Offset: 0x0001B3B2
		protected override void OnStartQuest()
		{
			this.InitializeDialogues();
			base.AddLog(this._startLog, false);
			StoryModeHeroes.LittleSister.HitPoints = StoryModeHeroes.LittleSister.MaxHitPoints;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001D1DE File Offset: 0x0001B3DE
		protected override void InitializeQuestOnGameLoad()
		{
			if (this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.None || this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerDefeatedWaitingForConversation)
			{
				this._bossFightOutcome = Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel;
			}
			this.InitializeDialogues();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001D1FE File Offset: 0x0001B3FE
		protected override void OnCompleteWithSuccess()
		{
			this.MakeGunnarNotable();
			this.AddSisterToClan();
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			if (campaignBehavior == null)
			{
				return;
			}
			campaignBehavior.GiveProvisionsToPlayer();
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001D220 File Offset: 0x0001B420
		private void InitializeDialogues()
		{
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
			this.DecideGunnarDialogue();
			DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("start", 1500).NpcLine("{=!}{GUNNAR_FINAL_DIALOG_LINE_1}", null, null, null, null).Condition(() => Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)) && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement).Consequence(delegate()
			{
				MissionConversationLogic missionBehavior = Mission.Current.GetMissionBehavior<MissionConversationLogic>();
				if (missionBehavior == null)
				{
					return;
				}
				missionBehavior.DisableStartConversation(true);
			}).NpcLine("{=!}{GUNNAR_FINAL_DIALOG_LINE_2}", null, null, null, null).NpcLine("{=xxxjoDxM}My men, though... Well, some of them have been quite impressed by your leadership. They want to follow you, if you'll have them. And as I mentioned, they prefer to sail on our ship here, the Wave-Steed, so I guess that's yours too, if you'll have it. She'll carry you well, especially in the rough seas of the north.", null, null, null, null).BeginPlayerOptions(null, false).PlayerOption("{=qatVcvrX}I welcome your ship and crew.", null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.OnPlayerWelcomedGunnarsCrew)).GotoDialogState("gunnar_final_dialog_token_1").PlayerOption("{=FaZ1dSuh}I am honored, but I cannot take on your companions.", null, null, null).GotoDialogState("gunnar_final_dialog_token_1").EndPlayerOptions().NpcLine("{=!}{GUNNAR_FINAL_DIALOG_LINE_3}", null, null, "gunnar_final_dialog_token_1", null).BeginPlayerOptions(null, false).PlayerOption("{=uh2W7Jh3}Farewell. Perhaps I will take you up on your reputation.", null, null, null).GotoDialogState("gunnar_final_dialog_token_2").PlayerOption("{=C94hXQp3}Farewell, and good hunting.", null, null, null).GotoDialogState("gunnar_final_dialog_token_2").EndPlayerOptions().NpcLine("{=Vcr7BYxJ}Farewell, {PLAYER.NAME}.", null, null, "gunnar_final_dialog_token_2", null).CloseDialog();
			DialogFlow dialogFlow2 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=L3NhSRHr}{PLAYER.NAME}... It's good to be free, and back on land. Things have changed so much though. Men follow you, and jump to their feet to obey your orders, and speak of your deeds...", null, null, null, null).Condition(delegate()
			{
				bool flag = Hero.OneToOneConversationHero == StoryModeHeroes.LittleSister && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest));
				if (flag)
				{
					StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
					StringHelpers.SetCharacterProperties("BROTHER", StoryModeHeroes.ElderBrother.CharacterObject, null, false);
					StringHelpers.SetCharacterProperties("SISTER", StoryModeHeroes.LittleSister.CharacterObject, null, false);
					MBTextManager.SetTextVariable("CLAN_NAME", Clan.PlayerClan.Name, false);
				}
				return flag;
			}).NpcLine("{=bqNHSlsb}One moment I am a slave and the next I seem to be some sort of noble lady... I need some time to rest. I will seek out our brother {BROTHER.NAME}.", null, null, null, null).BeginPlayerOptions(null, false).PlayerOption("{=VNEiqDzI}Of course, {SISTER.NAME}. Join {BROTHER.NAME}, and take all the time you need.", null, null, null).GotoDialogState("sister_end_conversation_token").PlayerOption("{=cESGiaPI}Things have indeed changed. Rest now, but remember that you are of the {CLAN_NAME}, and you must learn to command respect.", null, null, null).GotoDialogState("sister_end_conversation_token").EndPlayerOptions().NpcLine("{=WFFv3fyb}Thank you again, {PLAYER.NAME}. I will pray nightly to Heaven for your safety.", null, null, "sister_end_conversation_token", null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.SisterFinalConversationConsequence)).CloseDialog();
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow2, null);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001D44C File Offset: 0x0001B64C
		private void DecideGunnarDialogue()
		{
			TextObject textObject;
			TextObject textObject2;
			if (this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel)
			{
				textObject = new TextObject("{=JoBwweim}Well, {PLAYER.NAME}... Your sister is free, thank the gods. You gave Purig the death he deserved. None will mourn him.", null);
				textObject2 = new TextObject("{=bTCuEZW9}As for the Sea Hounds, I hear, they've mostly scattered. It's time for me to return to my home in Beinland. I've settled what I wish to settle, and all this rowing and ramming and climbing and jostling and fighting is hard on my old bones.", null);
			}
			else if (this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedAndWonTheDuel)
			{
				textObject = new TextObject("{=AmwwLMvJ}Well, {PLAYER.NAME}... Your sister is free, thank the gods. You gave Purig a far more honorable death than he deserved. Men will speak well of you.", null);
				textObject2 = new TextObject("{=bTCuEZW9}As for the Sea Hounds, I hear, they've mostly scattered. It's time for me to return to my home in Beinland. I've settled what I wish to settle, and all this rowing and ramming and climbing and jostling and fighting is hard on my old bones.", null);
			}
			else if (this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndLetPurigGo)
			{
				textObject = new TextObject("{=4rXR7jR9}Well, {PLAYER.NAME}... Your sister is free, thank the gods. Purig may have gotten away, but I doubt the Sea Hounds will be troubling us much more.", null);
				textObject2 = new TextObject("{=GqHo4JE2}It was an honorable thing, to duel him, and I am glad you kept your word to him, though he did not deserve it. For my part, though, I owe him nothing. I will continue to hunt him, and as it is much easier for him to evade a large group than a single hunter, I will do so alone.", null);
			}
			else
			{
				textObject = new TextObject("{=qGZZRhKj}Well, {PLAYER.NAME}... Your sister is free, thank the gods.  Purig is dead, and none will mourn him. I might that wish his death could have come some other way, but I will not dwell on it.", null);
				textObject2 = new TextObject("{=aJ8bK4oo}The Sea Hounds, I hear, they've mostly scattered. It's time for me to return to my home in Beinland. I've settled what I wish to settle, and all this rowing and ramming and climbing and jostling and fighting is hard on my old bones.", null);
			}
			TextObject textObject3;
			if (this._bossFightOutcome == Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndLetPurigGo)
			{
				textObject3 = new TextObject("{=1PPiv2ns}I suspect Purig will try to travel as far from these parts as possible. Perhaps deep into the south, or to the east... Perhaps I will take years to find him, or perhaps my old age will finally catch up to me on the road or on the seas. I do not know if we will meet again.", null);
			}
			else
			{
				textObject3 = new TextObject("{=IGnbxJHn}You should come see me in my village, Lagshofn. It's on the east coast of Beinland. It's not much, not for a {?PLAYER.GENDER}warrior{?}man{\\?} like you, who's no doubt seen all the wonders of the Empire and the lands beyond, but we can pass a summer's night on the beach and drink to our deeds.", null);
			}
			MBTextManager.SetTextVariable("GUNNAR_FINAL_DIALOG_LINE_1", textObject, false);
			MBTextManager.SetTextVariable("GUNNAR_FINAL_DIALOG_LINE_2", textObject2, false);
			MBTextManager.SetTextVariable("GUNNAR_FINAL_DIALOG_LINE_3", textObject3, false);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001D524 File Offset: 0x0001B724
		private void MakeGunnarNotable()
		{
			Village village = Village.All.FirstOrDefault((Village x) => x.Settlement.StringId == "castle_village_N7_2");
			if (village != null)
			{
				TeleportHeroAction.ApplyImmediateTeleportToSettlement(NavalStorylineData.Gangradir, village.Settlement);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001D570 File Offset: 0x0001B770
		private void OnPlayerWelcomedGunnarsCrew()
		{
			Ship ship = new Ship(MBObjectManager.Instance.GetObject<ShipHull>("northern_medium_ship"));
			ship.SetName(new TextObject("{=EUAsSTeT}Wave-Steed", null));
			ChangeShipOwnerAction.ApplyByLooting(PartyBase.MainParty, ship);
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("nord_spear_warrior");
			MobileParty.MainParty.MemberRoster.AddToCounts(@object, 10, false, 0, 0, true, -1);
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("nord_vargr");
			MobileParty.MainParty.MemberRoster.AddToCounts(object2, 10, false, 0, 0, true, -1);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001D600 File Offset: 0x0001B800
		private void AddSisterToClan()
		{
			StoryModeHeroes.LittleSister.Clan = Clan.PlayerClan;
			if (StoryModeHeroes.LittleSister.Age >= (float)Campaign.Current.Models.AgeModel.HeroComesOfAge)
			{
				Town town = SettlementHelper.FindNearestTownToMobileParty(MobileParty.MainParty, 3, (Settlement s) => s.OwnerClan.MapFaction == Clan.PlayerClan.MapFaction);
				Settlement settlement = (town != null) ? town.Settlement : null;
				if (settlement == null)
				{
					Town town2 = SettlementHelper.FindNearestTownToMobileParty(MobileParty.MainParty, 3, (Settlement s) => !Clan.PlayerClan.MapFaction.IsAtWarWith(s.OwnerClan.MapFaction));
					settlement = ((town2 != null) ? town2.Settlement : null);
				}
				if (settlement == null)
				{
					settlement = SettlementHelper.FindRandomSettlement((Settlement s) => s.IsTown);
				}
				if (Settlement.CurrentSettlement == settlement)
				{
					TeleportHeroAction.ApplyImmediateTeleportToSettlement(StoryModeHeroes.LittleSister, settlement);
				}
				else
				{
					TeleportHeroAction.ApplyDelayedTeleportToSettlement(StoryModeHeroes.LittleSister, settlement);
				}
			}
			else
			{
				StoryModeHeroes.LittleSister.ChangeState(0);
			}
			StoryModeHeroes.LittleSister.UpdateLastKnownClosestSettlement(NavalStorylineData.HomeSettlement);
			TextObject textObject = new TextObject("{=7XTkTi9B}{PLAYER_LITTLE_SISTER.NAME} is the little sister of {PLAYER.LINK}.", null);
			StringHelpers.SetCharacterProperties("PLAYER_LITTLE_SISTER", StoryModeHeroes.LittleSister.CharacterObject, textObject, false);
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, textObject, false);
			StoryModeHeroes.LittleSister.EncyclopediaText = textObject;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001D758 File Offset: 0x0001B958
		private void SisterFinalConversationConsequence()
		{
			base.CompleteQuestWithSuccess();
			MissionConversationLogic missionBehavior = Mission.Current.GetMissionBehavior<MissionConversationLogic>();
			if (missionBehavior != null)
			{
				missionBehavior.DisableStartConversation(false);
			}
			Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
			{
				CampaignMission.Current.EndMission();
			};
		}

		// Token: 0x04000258 RID: 600
		private const string GunnarsLongshipStringId = "northern_medium_ship";

		// Token: 0x04000259 RID: 601
		private const string Tier3NordInfantryStringId = "nord_spear_warrior";

		// Token: 0x0400025A RID: 602
		private const string Tier4NordInfantryStringId = "nord_vargr";

		// Token: 0x0400025B RID: 603
		private const int Tier3NordInfantryCount = 10;

		// Token: 0x0400025C RID: 604
		private const int Tier4NordInfantryCount = 10;

		// Token: 0x0400025D RID: 605
		[SaveableField(1)]
		private Quest5SetPieceBattleMissionController.BossFightOutComeEnum _bossFightOutcome;
	}
}
