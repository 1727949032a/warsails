using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011C RID: 284
	public class NavalDLCShipCostModel : ShipCostModel
	{
		// Token: 0x06001300 RID: 4864 RVA: 0x00084C50 File Offset: 0x00082E50
		public override float GetShipTradeValue(Ship ship, PartyBase seller, PartyBase buyer)
		{
			bool applyAiDiscount = buyer != null && buyer.IsMobile && buyer.MobileParty.ActualClan != Clan.PlayerClan && seller.IsSettlement;
			float num = NavalDLCShipCostModel.GetShipBaseValue(ship, applyAiDiscount, seller) * 1.5f;
			if (buyer != null)
			{
				Clan clan = null;
				Kingdom kingdom = null;
				if (buyer.IsMobile)
				{
					clan = buyer.MobileParty.ActualClan;
					kingdom = ((clan != null) ? clan.Kingdom : null);
				}
				else if (buyer.IsSettlement)
				{
					clan = buyer.Settlement.OwnerClan;
					kingdom = ((clan != null) ? clan.Kingdom : null);
				}
				if (kingdom != null)
				{
					if (kingdom.HasPolicy(NavalPolicies.RoyalNavyPrerogative) && kingdom.RulingClan == clan)
					{
						num *= 0.9f;
					}
					if (ship.Owner.IsSettlement && ship.Owner.Settlement.OwnerClan.Kingdom != null && ship.Owner.Settlement.OwnerClan.Kingdom == kingdom && kingdom.HasPolicy(NavalPolicies.ArsenalDepositoryAct))
					{
						num *= 0.85f;
					}
				}
				if (seller.IsMobile && buyer.IsSettlement)
				{
					num = num * 0.3f - Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, ship.Owner);
				}
			}
			return num;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00084D88 File Offset: 0x00082F88
		public override float GetShipRepairCost(Ship ship, PartyBase owner)
		{
			float num = (ship.MaxHitPoints - ship.HitPoints) / ship.MaxHitPoints;
			Clan clan;
			if (owner == null)
			{
				clan = null;
			}
			else
			{
				MobileParty mobileParty = owner.MobileParty;
				clan = ((mobileParty != null) ? mobileParty.ActualClan : null);
			}
			bool applyAiDiscount = clan != Clan.PlayerClan;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(NavalDLCShipCostModel.GetShipBaseValue(ship, applyAiDiscount, owner) * num * 0.25f, false, null);
			if (owner != null && owner.MobileParty != null)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.MerchantPrince, owner.MobileParty, true, ref explainedNumber, false);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00084E0C File Offset: 0x0008300C
		public override int GetShipUpgradeCost(Ship ship, ShipUpgradePiece piece, PartyBase owner)
		{
			int num = 0;
			switch (ship.ShipHull.Type)
			{
			case 0:
				num = piece.LightValue;
				break;
			case 1:
				num = piece.MediumValue;
				break;
			case 2:
				num = piece.HeavyValue;
				break;
			}
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)num, false, null);
			if (owner != null && owner.MobileParty != null)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.MasterShipwright, owner.MobileParty, true, ref explainedNumber, false);
			}
			float num2 = explainedNumber.ResultNumber;
			if (owner != null && owner.MobileParty != null)
			{
				MobileParty mobileParty = owner.MobileParty;
				Clan clan = (mobileParty != null) ? mobileParty.ActualClan : null;
				Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
				if (kingdom != null && kingdom.RulingClan == clan && kingdom.HasPolicy(NavalPolicies.RoyalNavyPrerogative))
				{
					num2 *= 0.9f;
				}
				if (clan != Clan.PlayerClan)
				{
					num2 *= 0.01f;
				}
			}
			return MathF.Round(num2);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00084EF4 File Offset: 0x000830F4
		private static float GetShipBaseValue(Ship ship, bool applyAiDiscount, PartyBase owner)
		{
			float num = (float)ship.ShipHull.Value;
			if (applyAiDiscount)
			{
				num *= 0.01f;
			}
			int num2 = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num2 += Campaign.Current.Models.ShipCostModel.GetShipUpgradeCost(ship, pieceAtSlot, owner);
				}
			}
			num += (float)num2 * 0.3f;
			return num;
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00084F9C File Offset: 0x0008319C
		public override float GetShipSellingPenalty()
		{
			return 0.3f;
		}

		// Token: 0x04000A17 RID: 2583
		private const float BuyPenalty = 1.5f;

		// Token: 0x04000A18 RID: 2584
		private const float RepairPenalty = 0.25f;

		// Token: 0x04000A19 RID: 2585
		private const float SellPenalty = 0.3f;

		// Token: 0x04000A1A RID: 2586
		private const float UpgradePiecePenalty = 0.3f;

		// Token: 0x04000A1B RID: 2587
		private const float AIClansShipValueDiscountRatio = 0.01f;
	}
}
