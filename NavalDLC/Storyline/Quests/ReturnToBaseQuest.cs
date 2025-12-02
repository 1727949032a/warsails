using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000037 RID: 55
	public class ReturnToBaseQuest : QuestBase
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001ABE1 File Offset: 0x00018DE1
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=B9l3S9qh}Return to {SETTLEMENT_NAME}", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", NavalStorylineData.HomeSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0001AC07 File Offset: 0x00018E07
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0001AC0A File Offset: 0x00018E0A
		private TextObject _descriptionLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=vmWnfbJb}Sail back to {SETTLEMENT_LINK} and prepare for your next move.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0001AC2D File Offset: 0x00018E2D
		private TextObject _successLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=NJcCXXu9}You have returned to {SETTLEMENT_LINK} and agreed to meet with Gunnar in the port after getting some much-needed rest.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001AC50 File Offset: 0x00018E50
		public ReturnToBaseQuest(string questId, Hero questGiver) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			base.AddLog(this._descriptionLogText, false);
			base.AddTrackedObject(NavalStorylineData.HomeSettlement);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0001AC79 File Offset: 0x00018E79
		protected override void SetDialogs()
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001AC7B File Offset: 0x00018E7B
		protected override void InitializeQuestOnGameLoad()
		{
			this.AddGameMenus();
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001AC84 File Offset: 0x00018E84
		protected override void OnStartQuest()
		{
			this.AddGameMenus();
			this._popupShown = (NavalStorylineData.GetStorylineStage() < NavalStorylineData.NavalStorylineStage.Act2 || this.GetDistanceToOstican() < Campaign.Current.EstimatedAverageLordPartySpeed * 0.8f * (float)CampaignTime.HoursInDay);
			if (!this._popupShown)
			{
				Campaign.Current.GameMenuManager.SetNextMenu("return_to_base_placeholder");
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001ACE4 File Offset: 0x00018EE4
		private void ShowReturnPopUp()
		{
			object obj = new TextObject("{=VxcduBO7}Return to Ostican", null);
			TextObject textObject = new TextObject("{=g1ZFrb3E}Do you want to go to Ostican right away?", null);
			TextObject textObject2 = new TextObject("{=7Hj13O18}Yes, take me to Ostican", null);
			TextObject textObject3 = new TextObject("{=l3eSbQJM}No, I will go there myself", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, true, textObject2.ToString(), textObject3.ToString(), new Action(this.FinishQuest), null, "", 0f, null, null, null), true, false);
			if (Campaign.Current.CurrentMenuContext != null)
			{
				GameMenu.ExitToLast();
			}
			this._popupShown = true;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001AD77 File Offset: 0x00018F77
		private void AddGameMenus()
		{
			base.AddGameMenu("return_to_base_placeholder", new TextObject("{=!}TEMP", null), new OnInitDelegate(this.return_to_ostican_menu_on_init), 4, 0);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001AD9D File Offset: 0x00018F9D
		private void return_to_ostican_menu_on_init(MenuCallbackArgs args)
		{
			this.ShowReturnPopUp();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001ADA5 File Offset: 0x00018FA5
		protected override void HourlyTick()
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001ADA7 File Offset: 0x00018FA7
		protected override void RegisterEvents()
		{
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001ADD7 File Offset: 0x00018FD7
		private void Tick(float dt)
		{
			if (!this._popupShown)
			{
				this.ShowReturnPopUp();
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0001ADE8 File Offset: 0x00018FE8
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (MobileParty.MainParty.CurrentSettlement == NavalStorylineData.HomeSettlement && base.IsOngoing)
			{
				this.FinishQuest();
				return;
			}
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			if (((playerEncounter != null) ? playerEncounter.EncounterSettlementAux : null) == NavalStorylineData.HomeSettlement && base.IsOngoing)
			{
				this.FinishQuest();
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0001AE3B File Offset: 0x0001903B
		private void FinishQuest()
		{
			base.CompleteQuestWithSuccess();
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0001AE48 File Offset: 0x00019048
		protected override void OnCompleteWithSuccess()
		{
			base.AddLog(this._successLogText, false);
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(ScourgeoftheSeasQuest)))
			{
				new ScourgeoftheSeasQuest().StartQuest();
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0001AE80 File Offset: 0x00019080
		private float GetDistanceToOstican()
		{
			return MobileParty.MainParty.Position.Distance(NavalStorylineData.HomeSettlement.PortPosition);
		}

		// Token: 0x04000233 RID: 563
		private const string QuestFinishInvisibleMenuId = "return_to_base_placeholder";

		// Token: 0x04000234 RID: 564
		[SaveableField(0)]
		private bool _popupShown;
	}
}
