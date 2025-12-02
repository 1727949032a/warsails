using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000034 RID: 52
	public class NavalKingdomSettlementVM : KingdomSettlementVM
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00012766 File Offset: 0x00010966
		public NavalKingdomSettlementVM(Action<KingdomDecision> forceDecision, Action<Settlement> onGrantFief) : base(forceDecision, onGrantFief)
		{
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00012770 File Offset: 0x00010970
		protected override KingdomSettlementItemVM CreateSettlementItemVM(Settlement settlement, Action<KingdomSettlementItemVM> onSelect)
		{
			return new NavalKingdomSettlementItemVM(settlement, onSelect);
		}
	}
}
