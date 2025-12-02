using System;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;

namespace NavalDLC.ViewModelCollection.ClanManagement
{
	// Token: 0x0200003A RID: 58
	public class NavalClanFiefsVM : ClanFiefsVM
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x000131A0 File Offset: 0x000113A0
		public NavalClanFiefsVM(Action onRefresh, Action<ClanCardSelectionInfo> openCardSelectionPopup) : base(onRefresh, openCardSelectionPopup)
		{
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000131AA File Offset: 0x000113AA
		protected override ClanSettlementItemVM CreateSettlementItem(Settlement settlement, Action<ClanSettlementItemVM> onSelection, Action onShowSendMembers, ITeleportationCampaignBehavior teleportationBehavior)
		{
			return new NavalClanSettlementItemVM(settlement, onSelection, onShowSendMembers, teleportationBehavior);
		}
	}
}
