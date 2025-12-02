using System;
using NavalDLC.Storyline;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200014F RID: 335
	public class NavalInitializationCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060015AA RID: 5546 RVA: 0x000935DC File Offset: 0x000917DC
		public override void RegisterEvents()
		{
			if (Campaign.Current.CurrentGame.GameType is CampaignStoryMode)
			{
				StoryModeEvents.OnStealthTutorialActivatedEvent.AddNonSerializedListener(this, new Action(this.OnStealthTutorialActivated));
				return;
			}
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, new Action(this.OnCharacterCreationIsOver));
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00093630 File Offset: 0x00091830
		private void OnCharacterCreationIsOver()
		{
			if (!this._hasIntroductionPopUpBeenShown)
			{
				object obj = new TextObject("{=SJT8Nl5a}Call of the Oceans", null);
				TextObject textObject = new TextObject("{=XcaoQSjv}Often, when you were growing up, you wondered if your destiny might lie upon the sea. You listened closely to old sailors telling their tales of daring and peril: steering longships through the icy storms of the north, outfoxing corsairs along the pirate-infested coasts of the south, or standing in the forecastle of a dromon as it crashed through the enemy battle-line. You wonder what opportunities lie for you to seize on the seas of Calradia: a fortune made in the commerce and intrigues of a bustling port, or glory won on the bloodied deck of a foe's flagship.", null);
				TextObject textObject2 = new TextObject("{=DM6luo3c}Continue", null);
				InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, false, textObject2.ToString(), null, null, null, "", 0f, null, null, null), false, false);
			}
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00093697 File Offset: 0x00091897
		private void OnStealthTutorialActivated()
		{
			this.ShowIntroductionPopUp();
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x000936A0 File Offset: 0x000918A0
		private void ShowIntroductionPopUp()
		{
			this._hasIntroductionPopUpBeenShown = true;
			object obj = new TextObject("{=F6qA5Mmo}Troubled Waters", null);
			TextObject textObject = new TextObject("{=Iq2YN7o3}Throughout your travels, you overheard hushed conversations about a new menace, a pirate confederacy terrorizing the coasts of Calradia. These northern corsairs have built a reputation for trading in captives from bandits and raiders such as the ones who attacked your family. Do you want to go to Ostican now to try to pick up your sister's trail and embark on an hunt across the seas of Calradia?", null);
			TextObject textObject2 = new TextObject("{=0aD2pdmB}Take me to Ostican now", null);
			TextObject textObject3 = new TextObject("{=fRRkHsZR}I'll go there myself", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, true, textObject2.ToString(), textObject3.ToString(), new Action(this.OnStorylinePopUpAccepted), new Action(this.OnStorylinePopUpDeclined), "", 0f, null, null, null), true, false);
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00093730 File Offset: 0x00091930
		private void OnStorylinePopUpAccepted()
		{
			NavalStorylineData.StartNavalStoryline();
			MapState mapState = Game.Current.GameStateManager.ActiveState as MapState;
			if (mapState != null)
			{
				mapState.OnFadeInAndOut(0.1f, 0.5f, 0.35f);
			}
			Settlement homeSettlement = NavalStorylineData.HomeSettlement;
			if (MobileParty.MainParty.CurrentSettlement != homeSettlement)
			{
				MobileParty.MainParty.Position = (MobileParty.MainParty.HasNavalNavigationCapability ? homeSettlement.PortPosition : homeSettlement.GatePosition);
				MobileParty.MainParty.IsCurrentlyAtSea = MobileParty.MainParty.HasNavalNavigationCapability;
				if (PlayerEncounter.Current != null)
				{
					PlayerEncounter.Finish(true);
				}
				if (MobileParty.MainParty.IsInRaftState)
				{
					RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
				}
				if (Hero.MainHero.IsPrisoner)
				{
					EndCaptivityAction.ApplyByReleasedAfterBattle(Hero.MainHero);
				}
				if (MobileParty.MainParty.Anchor.IsValid)
				{
					MobileParty.MainParty.Anchor.SetPosition(new CampaignVec2(Vec2.Invalid, false));
				}
				EncounterManager.StartSettlementEncounter(MobileParty.MainParty, homeSettlement);
			}
			if (mapState != null)
			{
				mapState.Handler.TeleportCameraToMainParty();
			}
			MobileParty.MainParty.SetMoveModeHold();
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00093844 File Offset: 0x00091A44
		private void OnStorylinePopUpDeclined()
		{
			NavalStorylineData.StartNavalStoryline();
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0009384B File Offset: 0x00091A4B
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_hasIntroductionPopUpBeenShown", ref this._hasIntroductionPopUpBeenShown);
		}

		// Token: 0x04000AF8 RID: 2808
		private bool _hasIntroductionPopUpBeenShown;
	}
}
