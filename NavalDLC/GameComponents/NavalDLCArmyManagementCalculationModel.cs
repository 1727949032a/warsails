using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F4 RID: 244
	public class NavalDLCArmyManagementCalculationModel : ArmyManagementCalculationModel
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0007EF93 File Offset: 0x0007D193
		public override float AIMobilePartySizeRatioToCallToArmy
		{
			get
			{
				return base.BaseModel.AIMobilePartySizeRatioToCallToArmy;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0007EFA0 File Offset: 0x0007D1A0
		public override float PlayerMobilePartySizeRatioToCallToArmy
		{
			get
			{
				return base.BaseModel.PlayerMobilePartySizeRatioToCallToArmy;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0007EFAD File Offset: 0x0007D1AD
		public override float MinimumNeededFoodInDaysToCallToArmy
		{
			get
			{
				return base.BaseModel.MinimumNeededFoodInDaysToCallToArmy;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0007EFBA File Offset: 0x0007D1BA
		public override float MaximumDistanceToCallToArmy
		{
			get
			{
				return base.BaseModel.MaximumDistanceToCallToArmy;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0007EFC7 File Offset: 0x0007D1C7
		public override int InfluenceValuePerGold
		{
			get
			{
				return base.BaseModel.InfluenceValuePerGold;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0007EFD4 File Offset: 0x0007D1D4
		public override int AverageCallToArmyCost
		{
			get
			{
				return base.BaseModel.AverageCallToArmyCost;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0007EFE1 File Offset: 0x0007D1E1
		public override int CohesionThresholdForDispersion
		{
			get
			{
				return base.BaseModel.CohesionThresholdForDispersion;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0007EFEE File Offset: 0x0007D1EE
		public override float MaximumWaitTime
		{
			get
			{
				return base.BaseModel.MaximumWaitTime;
			}
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x0007EFFC File Offset: 0x0007D1FC
		public override ExplainedNumber CalculateDailyCohesionChange(Army army, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyCohesionChange(army, includeDescriptions);
			if (army.LeaderParty != null && !army.LeaderParty.IsCurrentlyAtSea && PartyBaseHelper.HasFeat(army.LeaderParty.Party, NavalCulturalFeats.NordArmyCohesionFeat))
			{
				result.AddFactor(NavalCulturalFeats.NordArmyCohesionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			return result;
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0007F060 File Offset: 0x0007D260
		public override int CalculateNewCohesion(Army army, PartyBase newParty, int calculatedCohesion, int sign)
		{
			return base.BaseModel.CalculateNewCohesion(army, newParty, calculatedCohesion, sign);
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0007F072 File Offset: 0x0007D272
		public override int CalculatePartyInfluenceCost(MobileParty armyLeaderParty, MobileParty party)
		{
			return base.BaseModel.CalculatePartyInfluenceCost(armyLeaderParty, party);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0007F081 File Offset: 0x0007D281
		public override int CalculateTotalInfluenceCost(Army army, float percentage)
		{
			return base.BaseModel.CalculateTotalInfluenceCost(army, percentage);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0007F090 File Offset: 0x0007D290
		public override bool CanPlayerCreateArmy(out TextObject disabledReason)
		{
			if (!NavalStorylineData.IsNavalStoryLineActive())
			{
				MenuContext currentMenuContext = Campaign.Current.CurrentMenuContext;
				string a;
				if (currentMenuContext == null)
				{
					a = null;
				}
				else
				{
					GameMenu gameMenu = currentMenuContext.GameMenu;
					a = ((gameMenu != null) ? gameMenu.StringId : null);
				}
				if (!(a == "naval_storyline_outside_town"))
				{
					return base.BaseModel.CanPlayerCreateArmy(ref disabledReason);
				}
			}
			disabledReason = new TextObject("{=lwbwTg5b}You can't perform this action during this time.", null);
			return false;
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0007F0ED File Offset: 0x0007D2ED
		public override bool CheckPartyEligibility(MobileParty party, out TextObject explanation)
		{
			return base.BaseModel.CheckPartyEligibility(party, ref explanation);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0007F0FC File Offset: 0x0007D2FC
		public override float DailyBeingAtArmyInfluenceAward(MobileParty armyMemberParty)
		{
			return base.BaseModel.DailyBeingAtArmyInfluenceAward(armyMemberParty);
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0007F10A File Offset: 0x0007D30A
		public override int GetCohesionBoostInfluenceCost(Army army, int percentageToBoost = 100)
		{
			return base.BaseModel.GetCohesionBoostInfluenceCost(army, percentageToBoost);
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x0007F119 File Offset: 0x0007D319
		public override List<MobileParty> GetMobilePartiesToCallToArmy(MobileParty leaderParty)
		{
			return base.BaseModel.GetMobilePartiesToCallToArmy(leaderParty);
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x0007F127 File Offset: 0x0007D327
		public override int GetPartyRelation(Hero hero)
		{
			return base.BaseModel.GetPartyRelation(hero);
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x0007F135 File Offset: 0x0007D335
		public override float GetPartySizeScore(MobileParty party)
		{
			return base.BaseModel.GetPartySizeScore(party);
		}
	}
}
