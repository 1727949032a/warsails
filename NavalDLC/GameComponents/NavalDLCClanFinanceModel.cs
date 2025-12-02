using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FC RID: 252
	public class NavalDLCClanFinanceModel : ClanFinanceModel
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x00080BEA File Offset: 0x0007EDEA
		public override int PartyGoldLowerThreshold
		{
			get
			{
				return base.BaseModel.PartyGoldLowerThreshold;
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x00080BF8 File Offset: 0x0007EDF8
		public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber explainedNumber = base.BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict))
			{
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor(0f, false, null);
				foreach (Town town in clan.Fiefs)
				{
					if (town.Settlement.HasPort && town.GarrisonParty != null && town.GarrisonParty.IsActive)
					{
						int num = this.AddPartyExpense(town.GarrisonParty, clan, explainedNumber, applyWithdrawals);
						explainedNumber2.Add((float)num, null, null);
					}
				}
				explainedNumber.Add(explainedNumber2.ResultNumber * -0.15f, NavalPolicies.CoastalGuardEdict.Name, null);
			}
			return explainedNumber;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00080CE4 File Offset: 0x0007EEE4
		public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			return base.BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00080CF8 File Offset: 0x0007EEF8
		public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber explainedNumber = base.BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict))
			{
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor(0f, false, null);
				foreach (Town town in clan.Fiefs)
				{
					if (town.Settlement.HasPort && town.GarrisonParty != null && town.GarrisonParty.IsActive)
					{
						int num = this.AddPartyExpense(town.GarrisonParty, clan, explainedNumber, applyWithdrawals);
						explainedNumber2.Add((float)num, null, null);
					}
				}
				explainedNumber.Add(explainedNumber2.ResultNumber * 0.15f, NavalPolicies.CoastalGuardEdict.Name, null);
			}
			return explainedNumber;
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00080DE4 File Offset: 0x0007EFE4
		public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);
			if (clan.Kingdom != null && clan.Kingdom.HasPolicy(NavalPolicies.ArsenalDepositoryAct))
			{
				result.AddFactor(-0.1f, NavalPolicies.ArsenalDepositoryAct.Name);
			}
			return result;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00080E31 File Offset: 0x0007F031
		public override int CalculateTownIncomeFromProjects(Town town)
		{
			return base.BaseModel.CalculateTownIncomeFromProjects(town);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00080E3F File Offset: 0x0007F03F
		public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals)
		{
			return base.BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00080E4E File Offset: 0x0007F04E
		public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false)
		{
			return base.BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00080E5E File Offset: 0x0007F05E
		public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan)
		{
			return base.BaseModel.CalculateOwnerIncomeFromCaravan(caravan);
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00080E6C File Offset: 0x0007F06C
		public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop)
		{
			return base.BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00080E7A File Offset: 0x0007F07A
		public override float RevenueSmoothenFraction()
		{
			return base.BaseModel.RevenueSmoothenFraction();
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00080E88 File Offset: 0x0007F088
		private int AddPartyExpense(MobileParty party, Clan clan, ExplainedNumber goldChange, bool applyWithdrawals)
		{
			int num = clan.Gold + (int)goldChange.ResultNumber;
			int num2 = num;
			if (num < (party.IsGarrison ? 8000 : 4000) && applyWithdrawals && clan != Clan.PlayerClan)
			{
				num2 = ((party.LeaderHero != null && party.PartyTradeGold < 500) ? MathF.Min(num, 250) : 0);
			}
			int num3 = NavalDLCClanFinanceModel.CalculatePartyWage(party, num2, applyWithdrawals);
			int num4 = party.PartyTradeGold;
			if (applyWithdrawals)
			{
				if (party.IsLordParty && party.LeaderHero == null)
				{
					party.ActualClan.Leader.Gold -= num3;
				}
				else
				{
					party.PartyTradeGold -= num3;
				}
			}
			num4 -= num3;
			if (num4 < this.PartyGoldLowerThreshold)
			{
				int num5 = this.PartyGoldLowerThreshold - num4;
				if (party.IsLordParty && party.LeaderHero == null)
				{
					num5 = num3;
				}
				if (applyWithdrawals)
				{
					num5 = MathF.Min(num5, num2);
					party.PartyTradeGold += num5;
				}
				return -num5;
			}
			return 0;
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00080F88 File Offset: 0x0007F188
		private static int CalculatePartyWage(MobileParty mobileParty, int budget, bool applyWithdrawals)
		{
			int totalWage = mobileParty.TotalWage;
			int num = totalWage;
			if (applyWithdrawals)
			{
				num = MathF.Min(totalWage, budget);
				NavalDLCClanFinanceModel.ApplyMoraleEffect(mobileParty, totalWage, num);
			}
			return num;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00080FB4 File Offset: 0x0007F1B4
		private static void ApplyMoraleEffect(MobileParty mobileParty, int wage, int paymentAmount)
		{
			if (paymentAmount < wage && wage > 0)
			{
				float num = 1f - (float)paymentAmount / (float)wage;
				float num2 = (float)Campaign.Current.Models.PartyMoraleModel.GetDailyNoWageMoralePenalty(mobileParty) * num;
				if (mobileParty.HasUnpaidWages < num)
				{
					num2 += (float)Campaign.Current.Models.PartyMoraleModel.GetDailyNoWageMoralePenalty(mobileParty) * (num - mobileParty.HasUnpaidWages);
				}
				mobileParty.RecentEventsMorale += num2;
				mobileParty.HasUnpaidWages = num;
				MBTextManager.SetTextVariable("reg1", MathF.Round(MathF.Abs(num2), 1), 2);
				if (mobileParty == MobileParty.MainParty)
				{
					MBInformationManager.AddQuickInformation(GameTexts.FindText("str_party_loses_moral_due_to_insufficent_funds", null), 0, null, null, "");
					return;
				}
			}
			else
			{
				mobileParty.HasUnpaidWages = 0f;
			}
		}

		// Token: 0x040009F0 RID: 2544
		private const int payGarrisonWagesTreshold = 8000;

		// Token: 0x040009F1 RID: 2545
		private const int payClanPartiesTreshold = 4000;
	}
}
