using System;
using System.Collections.Generic;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010F RID: 271
	public class NavalDLCPartySizeLimitModel : PartySizeLimitModel
	{
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x000839A6 File Offset: 0x00081BA6
		public override int MinimumNumberOfVillagersAtVillagerParty
		{
			get
			{
				return base.BaseModel.MinimumNumberOfVillagersAtVillagerParty;
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000839B3 File Offset: 0x00081BB3
		public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000839C2 File Offset: 0x00081BC2
		public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			return base.BaseModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000839D1 File Offset: 0x00081BD1
		public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			return base.BaseModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000839E0 File Offset: 0x00081BE0
		public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
		{
			return base.BaseModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000839F0 File Offset: 0x00081BF0
		public override int GetClanTierPartySizeEffectForHero(Hero hero)
		{
			return base.BaseModel.GetClanTierPartySizeEffectForHero(hero);
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000839FE File Offset: 0x00081BFE
		public override int GetIdealVillagerPartySize(Village village)
		{
			return base.BaseModel.GetIdealVillagerPartySize(village);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00083A0C File Offset: 0x00081C0C
		public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero)
		{
			return base.BaseModel.GetNextClanTierPartySizeEffectChangeForHero(hero);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00083A1C File Offset: 0x00081C1C
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			if (party.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData.IsQuestParty)
			{
				return new ExplainedNumber((float)navalStorylinePartyData.PartySize, false, null);
			}
			if (party.IsMobile && party.MobileParty.ActualClan != null && party.MobileParty.ActualClan.IsBanditFaction && !party.MobileParty.IsCurrentlyUsedByAQuest && party.MobileParty.HasNavalNavigationCapability)
			{
				return new ExplainedNumber((float)party.MobileParty.ActualClan.DefaultPartyTemplate.GetUpperTroopLimit(), false, null);
			}
			if (party.IsMobile && party.MobileParty.IsPatrolParty && party.MobileParty.PatrolPartyComponent.IsNaval)
			{
				return this.CalculatePatrolPartySizeLimit(party.MobileParty, includeDescriptions);
			}
			return base.BaseModel.GetPartyMemberSizeLimit(party, includeDescriptions);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00083AEB File Offset: 0x00081CEB
		private ExplainedNumber CalculatePatrolPartySizeLimit(MobileParty mobileParty, bool includeDescriptions)
		{
			return new ExplainedNumber((float)mobileParty.HomeSettlement.Culture.SettlementPatrolPartyTemplateNaval.GetUpperTroopLimit(), includeDescriptions, null);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00083B0A File Offset: 0x00081D0A
		public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			return base.BaseModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);
		}
	}
}
