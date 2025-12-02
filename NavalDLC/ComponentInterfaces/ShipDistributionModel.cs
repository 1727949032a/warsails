using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013D RID: 317
	public abstract class ShipDistributionModel : MBGameModel<ShipDistributionModel>
	{
		// Token: 0x0600144C RID: 5196
		public abstract float GetScoreForPartyShipComposition(MobileParty party, MBReadOnlyList<Ship> shipsToConsider);

		// Token: 0x0600144D RID: 5197
		public abstract bool CanPartyTakeShip(PartyBase party, Ship ship);

		// Token: 0x0600144E RID: 5198
		public abstract bool CanSendShipToParty(Ship ship, MobileParty mobileParty);
	}
}
