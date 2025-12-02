using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011F RID: 287
	public class NavalDLCShipLimitModel : PartyShipLimitModel
	{
		// Token: 0x06001317 RID: 4887 RVA: 0x0008627C File Offset: 0x0008447C
		public override int GetIdealShipNumber(MobileParty mobileParty)
		{
			if (mobileParty.IsCaravan)
			{
				return 3;
			}
			if (mobileParty.IsLordParty)
			{
				return 3;
			}
			if (mobileParty.IsBandit)
			{
				return 3;
			}
			Debug.FailedAssert("Unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCShipLimitModel.cs", "GetIdealShipNumber", 34);
			return base.BaseModel.GetIdealShipNumber(mobileParty);
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000862C9 File Offset: 0x000844C9
		public override int GetIdealShipNumber(Clan clan)
		{
			return clan.WarPartyComponents.Count * 3;
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x000862D8 File Offset: 0x000844D8
		public override float GetShipPriority(MobileParty mobileParty, Ship ship, bool isSelling)
		{
			if (mobileParty.IsBandit)
			{
				return MBMath.ClampFloat(ship.HitPoints / ship.MaxHitPoints, 0f, 1f);
			}
			if (!mobileParty.IsCaravan)
			{
				return 1f;
			}
			if (ship.ShipHull.Type != 2 && (ship.ShipHull.Type != 1 || mobileParty.CaravanPartyComponent.IsElite))
			{
				float baseSpeed = ship.ShipHull.BaseSpeed;
				float inventoryCapacity = ship.InventoryCapacity;
				float num = (float)ship.SeaWorthiness;
				float maxHitPoints = ship.MaxHitPoints;
				return inventoryCapacity * 2f + baseSpeed * 10f + num + maxHitPoints * 0.1f;
			}
			if (!isSelling)
			{
				return float.MinValue;
			}
			return float.MaxValue;
		}

		// Token: 0x04000A1F RID: 2591
		private const int LordPartyShipBaseLimit = 3;

		// Token: 0x04000A20 RID: 2592
		private const int ConvoyPartyShipBaseLimit = 3;

		// Token: 0x04000A21 RID: 2593
		private const int BanditPartyShipBaseLimit = 3;

		// Token: 0x04000A22 RID: 2594
		private const float MustSellPriorityValue = 3.4028235E+38f;

		// Token: 0x04000A23 RID: 2595
		private const float MustDiscardPriorityValue = -3.4028235E+38f;
	}
}
