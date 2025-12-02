using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;

namespace NavalDLC.ViewModelCollection.ClanManagement
{
	// Token: 0x02000039 RID: 57
	public class NavalClanManagementVM : ClanManagementVM
	{
		// Token: 0x0600040E RID: 1038 RVA: 0x0001318A File Offset: 0x0001138A
		public NavalClanManagementVM(Action onClose, Action<Hero> showHeroOnMap, Action<Hero> openPartyAsManage, Action openBannerEditor) : base(onClose, showHeroOnMap, openPartyAsManage, openBannerEditor)
		{
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00013197 File Offset: 0x00011397
		protected override ClanFiefsVM CreateFiefsDataSource(Action onRefresh, Action<ClanCardSelectionInfo> openCardSelectionPopup)
		{
			return new NavalClanFiefsVM(onRefresh, openCardSelectionPopup);
		}
	}
}
