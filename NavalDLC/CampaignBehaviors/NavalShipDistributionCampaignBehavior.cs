using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000153 RID: 339
	public class NavalShipDistributionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060015CA RID: 5578 RVA: 0x0009422F File Offset: 0x0009242F
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x00094231 File Offset: 0x00092431
		public override void RegisterEvents()
		{
			CampaignEvents.OnPartyDisbandedEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyDisbanded));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x00094261 File Offset: 0x00092461
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase destroyerParty)
		{
			if (party.ActualClan != null && !party.IsCurrentlyAtSea)
			{
				this.DistributeShips(party);
				NavalShipDistributionCampaignBehavior.RecoverGoldFromRemainingShipsBeforePartyDestroy(party);
			}
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x00094280 File Offset: 0x00092480
		private static void RecoverGoldFromRemainingShipsBeforePartyDestroy(MobileParty party)
		{
			if (LinQuick.AnyQ<Ship>(party.Ships) && party.ActualClan != null && !party.ActualClan.IsBanditFaction && party.ActualClan.Leader != null && party.ActualClan.Leader.IsActive)
			{
				int num = (int)LinQuick.SumQ<Ship>(party.Ships, (Ship x) => Campaign.Current.Models.ShipCostModel.GetShipTradeValue(x, party.Party, null));
				if (party.ActualClan == Clan.PlayerClan)
				{
					float shipSellingPenalty = Campaign.Current.Models.ShipCostModel.GetShipSellingPenalty();
					num = (int)((float)num * shipSellingPenalty);
					MBTextManager.SetTextVariable("GOLD_AMOUNT", num);
					MBTextManager.SetTextVariable("LEADER_NAME", party.Owner.Name, false);
					MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">", false);
					MBInformationManager.AddQuickInformation(new TextObject("{=YaSnA9j0}{LEADER_NAME}'s party has disbanded. You recovered {GOLD_AMOUNT}{GOLD_ICON} from its ships.", null), 0, null, null, "");
				}
				GiveGoldAction.ApplyBetweenCharacters(null, party.ActualClan.Leader, num, false);
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000943B4 File Offset: 0x000925B4
		private void OnPartyDisbanded(MobileParty disbandParty, Settlement relatedSettlement)
		{
			if (disbandParty.ActualClan != null)
			{
				this.DistributeShips(disbandParty);
			}
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x000943C8 File Offset: 0x000925C8
		private void DistributeShips(MobileParty party)
		{
			for (int i = 0; i < party.Ships.Count; i++)
			{
				Ship shipToSend = party.Ships[i];
				if (LinQuick.AnyQ<WarPartyComponent>(party.ActualClan.WarPartyComponents, (WarPartyComponent x) => x.MobileParty != party && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanSendShipToParty(shipToSend, x.MobileParty)))
				{
					MobileParty clanPartyToGetShipOfDisbandingParty = NavalShipDistributionCampaignBehavior.GetClanPartyToGetShipOfDisbandingParty(shipToSend, party.ActualClan);
					if (clanPartyToGetShipOfDisbandingParty != null && clanPartyToGetShipOfDisbandingParty != party)
					{
						ChangeShipOwnerAction.ApplyByTransferring(clanPartyToGetShipOfDisbandingParty.Party, shipToSend);
					}
				}
			}
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x00094494 File Offset: 0x00092694
		private static MobileParty GetClanPartyToGetShipOfDisbandingParty(Ship ship, Clan clan)
		{
			MobileParty mobileParty = null;
			float num = float.MinValue;
			MBList<Ship> mblist = new MBList<Ship>();
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
			{
				if (warPartyComponent.Party != ship.Owner && NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanSendShipToParty(ship, warPartyComponent.MobileParty) && (mobileParty == null || mobileParty.Ships.Count >= warPartyComponent.Party.Ships.Count))
				{
					mblist.Clear();
					mblist.AddRange(warPartyComponent.Party.Ships);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, mblist);
					mblist.Add(ship);
					float num2 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, mblist) - scoreForPartyShipComposition;
					if (num2 > num)
					{
						mobileParty = warPartyComponent.MobileParty;
						num = num2;
					}
				}
			}
			return mobileParty;
		}
	}
}
