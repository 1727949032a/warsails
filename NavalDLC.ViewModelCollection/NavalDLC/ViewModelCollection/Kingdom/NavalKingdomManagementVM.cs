using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000033 RID: 51
	public class NavalKingdomManagementVM : KingdomManagementVM
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x00012752 File Offset: 0x00010952
		public NavalKingdomManagementVM(Action onClose, Action onManageArmy, Action<Army> onShowArmyOnMap) : base(onClose, onManageArmy, onShowArmyOnMap)
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001275D File Offset: 0x0001095D
		protected override KingdomSettlementVM CreateSettlementVM(Action<KingdomDecision> forceDecision, Action<Settlement> onGrantFief)
		{
			return new NavalKingdomSettlementVM(forceDecision, onGrantFief);
		}
	}
}
