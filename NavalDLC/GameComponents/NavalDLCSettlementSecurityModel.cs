using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011B RID: 283
	public class NavalDLCSettlementSecurityModel : SettlementSecurityModel
	{
		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00084AD9 File Offset: 0x00082CD9
		public override int MaximumSecurityInSettlement
		{
			get
			{
				return base.BaseModel.MaximumSecurityInSettlement;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x00084AE6 File Offset: 0x00082CE6
		public override int SecurityDriftMedium
		{
			get
			{
				return base.BaseModel.SecurityDriftMedium;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00084AF3 File Offset: 0x00082CF3
		public override float MapEventSecurityEffectRadius
		{
			get
			{
				return base.BaseModel.MapEventSecurityEffectRadius;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x00084B00 File Offset: 0x00082D00
		public override float HideoutClearedSecurityEffectRadius
		{
			get
			{
				return base.BaseModel.HideoutClearedSecurityEffectRadius;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x00084B0D File Offset: 0x00082D0D
		public override int HideoutClearedSecurityGain
		{
			get
			{
				return base.BaseModel.HideoutClearedSecurityGain;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x00084B1A File Offset: 0x00082D1A
		public override int ThresholdForTaxCorruption
		{
			get
			{
				return base.BaseModel.ThresholdForTaxCorruption;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00084B27 File Offset: 0x00082D27
		public override int ThresholdForHigherTaxCorruption
		{
			get
			{
				return base.BaseModel.ThresholdForHigherTaxCorruption;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x00084B34 File Offset: 0x00082D34
		public override int ThresholdForTaxBoost
		{
			get
			{
				return base.BaseModel.ThresholdForTaxBoost;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x00084B41 File Offset: 0x00082D41
		public override int SettlementTaxBoostPercentage
		{
			get
			{
				return base.BaseModel.SettlementTaxBoostPercentage;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00084B4E File Offset: 0x00082D4E
		public override int SettlementTaxPenaltyPercentage
		{
			get
			{
				return base.BaseModel.SettlementTaxPenaltyPercentage;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00084B5B File Offset: 0x00082D5B
		public override int ThresholdForNotableRelationBonus
		{
			get
			{
				return base.BaseModel.ThresholdForNotableRelationBonus;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x00084B68 File Offset: 0x00082D68
		public override int ThresholdForNotableRelationPenalty
		{
			get
			{
				return base.BaseModel.ThresholdForNotableRelationPenalty;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00084B75 File Offset: 0x00082D75
		public override int DailyNotableRelationBonus
		{
			get
			{
				return base.BaseModel.DailyNotableRelationBonus;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x00084B82 File Offset: 0x00082D82
		public override int DailyNotableRelationPenalty
		{
			get
			{
				return base.BaseModel.DailyNotableRelationPenalty;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x00084B8F File Offset: 0x00082D8F
		public override int DailyNotablePowerBonus
		{
			get
			{
				return base.BaseModel.DailyNotablePowerBonus;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x00084B9C File Offset: 0x00082D9C
		public override int DailyNotablePowerPenalty
		{
			get
			{
				return base.BaseModel.DailyNotablePowerPenalty;
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00084BAC File Offset: 0x00082DAC
		public override ExplainedNumber CalculateSecurityChange(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateSecurityChange(town, includeDescriptions);
			Clan ownerClan = town.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.RaidersSpoils))
			{
				result.Add((float)(-(float)town.Settlement.NumberOfLordPartiesAt), NavalPolicies.RaidersSpoils.Name, null);
			}
			return result;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00084C0A File Offset: 0x00082E0A
		public override float GetNearbyBanditPartyDefeatedSecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return base.BaseModel.GetNearbyBanditPartyDefeatedSecurityEffect(town, sumOfAttackedPartyStrengths);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00084C19 File Offset: 0x00082E19
		public override float GetLootedNearbyPartySecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return base.BaseModel.GetLootedNearbyPartySecurityEffect(town, sumOfAttackedPartyStrengths);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00084C28 File Offset: 0x00082E28
		public override void CalculateGoldGainDueToHighSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			base.BaseModel.CalculateGoldGainDueToHighSecurity(town, ref explainedNumber);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00084C37 File Offset: 0x00082E37
		public override void CalculateGoldCutDueToLowSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			base.BaseModel.CalculateGoldCutDueToLowSecurity(town, ref explainedNumber);
		}
	}
}
