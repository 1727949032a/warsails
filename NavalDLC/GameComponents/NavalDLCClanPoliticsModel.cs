using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Naval;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FD RID: 253
	public class NavalDLCClanPoliticsModel : ClanPoliticsModel
	{
		// Token: 0x060011F9 RID: 4601 RVA: 0x00081080 File Offset: 0x0007F280
		public override ExplainedNumber CalculateInfluenceChange(Clan clan, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateInfluenceChange(clan, includeDescriptions);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.NavalConjoiningStatute))
			{
				List<Ship> source = (from x in clan.AliveLords
				where x.PartyBelongedTo != null
				select x).SelectMany((Hero x) => x.PartyBelongedTo.Ships).ToList<Ship>();
				if (source.Any((Ship x) => x.ShipHull.Type == 2))
				{
					result.Add(1f, NavalPolicies.NavalConjoiningStatute.Name, null);
				}
				else if (source.All((Ship x) => x.ShipHull.Type == 0))
				{
					result.Add(-1f, NavalPolicies.NavalConjoiningStatute.Name, null);
				}
			}
			return result;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x0008118E File Offset: 0x0007F38E
		public override float CalculateSupportForPolicyInClan(Clan clan, PolicyObject policy)
		{
			return base.BaseModel.CalculateSupportForPolicyInClan(clan, policy);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x0008119D File Offset: 0x0007F39D
		public override float CalculateRelationshipChangeWithSponsor(Clan clan, Clan sponsorClan)
		{
			return base.BaseModel.CalculateRelationshipChangeWithSponsor(clan, sponsorClan);
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000811AC File Offset: 0x0007F3AC
		public override int GetInfluenceRequiredToOverrideKingdomDecision(DecisionOutcome popularOption, DecisionOutcome overridingOption, KingdomDecision decision)
		{
			return base.BaseModel.GetInfluenceRequiredToOverrideKingdomDecision(popularOption, overridingOption, decision);
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000811BC File Offset: 0x0007F3BC
		public override bool CanHeroBeGovernor(Hero hero)
		{
			return base.BaseModel.CanHeroBeGovernor(hero);
		}
	}
}
