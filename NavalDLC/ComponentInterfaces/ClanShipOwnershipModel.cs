using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013A RID: 314
	public abstract class ClanShipOwnershipModel : MBGameModel<ClanShipOwnershipModel>
	{
		// Token: 0x0600143D RID: 5181
		public abstract int GetIdealShipNumberForClan(Clan clan);
	}
}
