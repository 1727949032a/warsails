using System;
using Helpers;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000030 RID: 48
	public class DefeatTheCaptorsQuest : NavalStorylineQuestBase
	{
		// Token: 0x060002EB RID: 747 RVA: 0x000156C0 File Offset: 0x000138C0
		public DefeatTheCaptorsQuest(string questId) : base(questId, Hero.MainHero, CampaignTime.Never, 0)
		{
			this.SetDialogs();
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002EC RID: 748 RVA: 0x000156E8 File Offset: 0x000138E8
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=pyPqiRwR}Break Free of Captivity", null);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000156F5 File Offset: 0x000138F5
		private TextObject _descriptionLogText
		{
			get
			{
				return new TextObject("{=l315rexF}Defeat your captors, then free Gunnar and the others.", null);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00015702 File Offset: 0x00013902
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act1;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00015705 File Offset: 0x00013905
		public override bool WillProgressStoryline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00015708 File Offset: 0x00013908
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act1_captivity_template";
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0001570F File Offset: 0x0001390F
		protected override void SetDialogs()
		{
			this.AddAllyDialog();
			this.AddPlayerUnconsciousAllyDialog();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0001571D File Offset: 0x0001391D
		protected override void InitializeQuestOnGameLoadInternal()
		{
			base.InitializeQuestOnGameLoadInternal();
			this.SetDialogs();
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001572C File Offset: 0x0001392C
		protected override void OnStartQuestInternal()
		{
			base.OnStartQuestInternal();
			TextObject textObject = new TextObject("{=ATA1PShK}Purig's Party", null);
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(Clan.BanditFactions);
			MobileParty mobileParty = CustomPartyComponent.CreateCustomPartyWithTroopRoster(NavalStorylineData.HomeSettlement.GatePosition, 4f, NavalStorylineData.HomeSettlement, textObject, randomElementInefficiently, TroopRoster.CreateDummyTroopRoster(), TroopRoster.CreateDummyTroopRoster(), null, "", "", 0f, false);
			Ship ship = new Ship(MBObjectManager.Instance.GetObject<ShipHull>("nord_medium_ship"));
			ChangeShipOwnerAction.ApplyByMobilePartyCreation(mobileParty.Party, ship);
			CampaignVec2 sailAtPosition;
			sailAtPosition..ctor(new Vec2(188f, 600f), false);
			mobileParty.SetSailAtPosition(sailAtPosition);
			MobileParty.MainParty.SetSailAtPosition(sailAtPosition);
			PlayerEncounter.RestartPlayerEncounter(mobileParty.Party, PartyBase.MainParty, false);
			PlayerEncounter.StartBattle();
			GameMenu.ActivateGameMenu("defeat_the_captors_after_fight");
			this.StartMission();
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000157FC File Offset: 0x000139FC
		public void StartMission()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sea_hound_captivity");
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("captivity_troops");
			NavalMissions.OpenNavalStorylineCaptivityMission(NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_1_phase_03"), NavalStorylineData.Gangradir.CharacterObject, @object, object2);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00015845 File Offset: 0x00013A45
		protected override void HourlyTick()
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00015847 File Offset: 0x00013A47
		protected override void RegisterEventsInternal()
		{
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001584C File Offset: 0x00013A4C
		private void AddAllyDialog()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=qtQXIguv}Well done, {PLAYER.NAME}! That's twice now you've gotten me out of a bad spot.", null, null, null, null).Condition(delegate()
			{
				StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
				Mission mission = Mission.Current;
				NavalStorylineCaptivityMissionController navalStorylineCaptivityMissionController = (mission != null) ? mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>() : null;
				return Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && NavalStorylineData.Gangradir.HasMet && navalStorylineCaptivityMissionController != null && !navalStorylineCaptivityMissionController.WasPlayerKnockedOut;
			}).NpcLine("{=utFgkzhx}Well… Normally I'd say we put as much distance between us and Purig as quickly as we can, but those merchants are still out there floundering in the waves. We can't leave them there. I can get the sail up. Take the steering oar. Let's see if we can  get them out of the water.", null, null, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnDialogueEnded;
			}).CloseDialog(), this);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000158D0 File Offset: 0x00013AD0
		private void AddPlayerUnconsciousAllyDialog()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=nQJohWdO}Are you all right, {PLAYER.NAME}? Don't worry, the rest of us managed to break free and took care of those bastards.", null, null, null, null).Condition(delegate()
			{
				StringHelpers.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, null, false);
				Mission mission = Mission.Current;
				NavalStorylineCaptivityMissionController navalStorylineCaptivityMissionController = (mission != null) ? mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>() : null;
				return Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && NavalStorylineData.Gangradir.HasMet && navalStorylineCaptivityMissionController != null && navalStorylineCaptivityMissionController.WasPlayerKnockedOut;
			}).NpcLine("{=evfMsY6h}Well… Normally I'd say we put as much distance between us and Purig as quickly as we can, but those merchants are still out there floundering in the waves. We can't leave them there. I can get the sail up. Take the steering oar. Let's see if we can't get them out of the water.", null, null, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnDialogueEnded;
			}).CloseDialog(), this);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00015954 File Offset: 0x00013B54
		private void OnDialogueEnded()
		{
			Mission.Current.GetMissionBehavior<NavalStorylineCaptivityMissionController>().OnShipCaptured();
			base.CompleteQuestWithSuccess();
			MobileParty.MainParty.MemberRoster.Clear();
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("captivity_troops");
			MobileParty.MainParty.AddElementToMemberRoster(@object, 7, false);
			MobileParty.MainParty.AddElementToMemberRoster(Hero.MainHero.CharacterObject, 1, true);
			MobileParty.MainParty.AddElementToMemberRoster(NavalStorylineData.Gangradir.CharacterObject, 1, false);
			MobileParty.MainParty.PartyComponent.ChangePartyLeader(Hero.MainHero);
			MobileParty.MainParty.IgnoreForHours(16f);
			new SaveTheCrewmenQuest("naval_storyline_save_the_crewmen_quest", NavalStorylineData.Gangradir).StartQuest();
		}

		// Token: 0x040001EB RID: 491
		private const string EnemyCharacterStringId = "sea_hound_captivity";

		// Token: 0x040001EC RID: 492
		private const string CrewCharacterStringId = "captivity_troops";

		// Token: 0x040001ED RID: 493
		private const float EncounterPositionX = 188f;

		// Token: 0x040001EE RID: 494
		private const float EncounterPositionY = 600f;
	}
}
