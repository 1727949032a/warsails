using System;
using NavalDLC.Storyline;
using NavalDLC.Storyline.Quests;
using SandBox.View.Map.Navigation.NavigationElements;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Events;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.View.Permissions
{
	// Token: 0x02000014 RID: 20
	public class NavalPermissionsSystem
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000565C File Offset: 0x0000385C
		private NavalPermissionsSystem()
		{
			this.RegisterEvents();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000566A File Offset: 0x0000386A
		public static void OnInitialize()
		{
			if (NavalPermissionsSystem.Current == null)
			{
				NavalPermissionsSystem.Current = new NavalPermissionsSystem();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000567D File Offset: 0x0000387D
		internal static void OnUnload()
		{
			if (NavalPermissionsSystem.Current != null)
			{
				NavalPermissionsSystem.Current.UnregisterEvents();
				NavalPermissionsSystem.Current = null;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005696 File Offset: 0x00003896
		private void OnClanScreenPermission(ClanScreenPermissionEvent obj)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005698 File Offset: 0x00003898
		private void OnSettlementOverlayTalkPermission(SettlementOverlayTalkPermissionEvent obj)
		{
			if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && obj.HeroToTalkTo == NavalStorylineData.Gangradir && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)))
			{
				obj.IsTalkAvailable(false, new TextObject("{=UjERCi2F}This feature is disabled.", null));
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000056F0 File Offset: 0x000038F0
		private void OnSettlementOverlayQuickTalkPermission(SettlementOverylayQuickTalkPermissionEvent obj)
		{
			if (NavalStorylineData.IsNavalStorylineHero(obj.HeroToTalkTo) && (!NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5) || Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest))))
			{
				obj.IsTalkAvailable(false, new TextObject("{=UjERCi2F}This feature is disabled.", null));
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005744 File Offset: 0x00003944
		private void OnSettlementOverlayLeaveMemberPermission(SettlementOverlayLeaveCharacterPermissionEvent obj)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005746 File Offset: 0x00003946
		private void OnLeaveKingdomPermissionEvent(LeaveKingdomPermissionEvent obj)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005748 File Offset: 0x00003948
		private void RegisterEvents()
		{
			Game.Current.EventManager.RegisterEvent<ClanScreenPermissionEvent>(new Action<ClanScreenPermissionEvent>(this.OnClanScreenPermission));
			Game.Current.EventManager.RegisterEvent<SettlementOverlayTalkPermissionEvent>(new Action<SettlementOverlayTalkPermissionEvent>(this.OnSettlementOverlayTalkPermission));
			Game.Current.EventManager.RegisterEvent<SettlementOverylayQuickTalkPermissionEvent>(new Action<SettlementOverylayQuickTalkPermissionEvent>(this.OnSettlementOverlayQuickTalkPermission));
			Game.Current.EventManager.RegisterEvent<SettlementOverlayLeaveCharacterPermissionEvent>(new Action<SettlementOverlayLeaveCharacterPermissionEvent>(this.OnSettlementOverlayLeaveMemberPermission));
			Game.Current.EventManager.RegisterEvent<LeaveKingdomPermissionEvent>(new Action<LeaveKingdomPermissionEvent>(this.OnLeaveKingdomPermissionEvent));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000057DC File Offset: 0x000039DC
		internal void UnregisterEvents()
		{
			Game.Current.EventManager.UnregisterEvent<ClanScreenPermissionEvent>(new Action<ClanScreenPermissionEvent>(this.OnClanScreenPermission));
			Game.Current.EventManager.UnregisterEvent<SettlementOverlayTalkPermissionEvent>(new Action<SettlementOverlayTalkPermissionEvent>(this.OnSettlementOverlayTalkPermission));
			Game.Current.EventManager.UnregisterEvent<SettlementOverylayQuickTalkPermissionEvent>(new Action<SettlementOverylayQuickTalkPermissionEvent>(this.OnSettlementOverlayQuickTalkPermission));
			Game.Current.EventManager.UnregisterEvent<SettlementOverlayLeaveCharacterPermissionEvent>(new Action<SettlementOverlayLeaveCharacterPermissionEvent>(this.OnSettlementOverlayLeaveMemberPermission));
			Game.Current.EventManager.UnregisterEvent<LeaveKingdomPermissionEvent>(new Action<LeaveKingdomPermissionEvent>(this.OnLeaveKingdomPermissionEvent));
		}

		// Token: 0x04000028 RID: 40
		private static NavalPermissionsSystem Current;
	}
}
