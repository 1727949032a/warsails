using System;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000035 RID: 53
	public class NavalKingdomSettlementItemVM : KingdomSettlementItemVM
	{
		// Token: 0x060003DB RID: 987 RVA: 0x00012779 File Offset: 0x00010979
		public NavalKingdomSettlementItemVM(Settlement settlement, Action<KingdomSettlementItemVM> onSelect) : base(settlement, onSelect)
		{
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00012784 File Offset: 0x00010984
		protected override void UpdateProperties()
		{
			base.UpdateProperties();
			Town town = this.Settlement.Town;
			Building building = (town != null) ? town.GetShipyard() : null;
			if (building != null)
			{
				BasicTooltipViewModel basicTooltipViewModel = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this.Settlement.Town));
				int currentLevel = building.CurrentLevel;
				base.ItemProperties.Insert(1, new SelectableFiefItemPropertyVM(GameTexts.FindText("str_shipyard", null).ToString(), currentLevel.ToString(), 0, 8, basicTooltipViewModel, false));
			}
			if (this.Settlement.IsTown && this.Settlement.HasPort)
			{
				BasicTooltipViewModel basicTooltipViewModel2 = new BasicTooltipViewModel(() => NavalUIHelper.GetTownCoastalPatrolTooltip(this.Settlement.Town));
				base.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_coastal_patrol", null).ToString(), Campaign.Current.GetCampaignBehavior<INavalPatrolPartiesCampaignBehavior>().GetSettlementPatrolStatus(this.Settlement).ToString(), 0, 10, basicTooltipViewModel2, false));
			}
		}
	}
}
