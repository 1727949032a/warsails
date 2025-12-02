using System;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Core.ViewModelCollection.Information;

namespace NavalDLC.ViewModelCollection.Map
{
	// Token: 0x0200002F RID: 47
	[MenuOverlay("SettlementMenuOverlay")]
	public class NavalSettlementMenuOverlayVM : SettlementMenuOverlayVM
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001239A File Offset: 0x0001059A
		public NavalSettlementMenuOverlayVM(GameMenu.MenuOverlayType type) : base(type)
		{
			base.ShipyardHint = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this._settlement.Town));
			this.RefreshValues();
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000123C0 File Offset: 0x000105C0
		public override void RefreshValues()
		{
			base.RefreshValues();
			Town town = this._settlement.Town;
			Building building = (town != null) ? town.GetShipyard() : null;
			base.IsShipyardEnabled = (building != null);
			base.ShipyardLbl = (base.IsShipyardEnabled ? building.CurrentLevel.ToString() : string.Empty);
		}
	}
}
