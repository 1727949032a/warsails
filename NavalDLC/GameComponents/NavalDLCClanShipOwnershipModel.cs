using System;
using NavalDLC.ComponentInterfaces;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FE RID: 254
	public class NavalDLCClanShipOwnershipModel : ClanShipOwnershipModel
	{
		// Token: 0x060011FF RID: 4607 RVA: 0x000811D2 File Offset: 0x0007F3D2
		public override int GetIdealShipNumberForClan(Clan clan)
		{
			return Campaign.Current.Models.ClanTierModel.GetPartyLimitForTier(clan, clan.Tier) * 3;
		}
	}
}
