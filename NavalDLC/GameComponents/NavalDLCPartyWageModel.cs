using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000114 RID: 276
	public class NavalDLCPartyWageModel : PartyWageModel
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x000844F5 File Offset: 0x000826F5
		public override int MaxWagePaymentLimit
		{
			get
			{
				return base.BaseModel.MaxWagePaymentLimit;
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00084502 File Offset: 0x00082702
		public override int GetCharacterWage(CharacterObject character)
		{
			return base.BaseModel.GetCharacterWage(character);
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00084510 File Offset: 0x00082710
		public override ExplainedNumber GetTotalWage(MobileParty mobileParty, TroopRoster troopRoster, bool includeDescriptions = false)
		{
			ExplainedNumber totalWage = base.BaseModel.GetTotalWage(mobileParty, troopRoster, includeDescriptions);
			bool flag = !mobileParty.HasPerk(DefaultPerks.Steward.AidCorps, false);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < troopRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = troopRoster.GetElementCopyAtIndex(i);
				CharacterObject character = elementCopyAtIndex.Character;
				int num3 = flag ? elementCopyAtIndex.Number : (elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber);
				if (!character.IsHero)
				{
					int num4 = character.TroopWage * num3;
					if (!character.IsNavalSoldier())
					{
						num += num4;
					}
					if (character.IsMounted)
					{
						num2 += num4;
					}
				}
			}
			if (mobileParty.IsCurrentlyAtSea)
			{
				if (mobileParty.IsCaravan)
				{
					totalWage.AddFactor(-0.8f, this._convoyPartyWageCutText);
				}
				if (mobileParty.HasPerk(NavalPerks.Boatswain.Optimization, false))
				{
					float num5 = (float)num / totalWage.BaseNumber;
					if (num5 > 0f)
					{
						float num6 = NavalPerks.Boatswain.Optimization.PrimaryBonus * num5;
						totalWage.AddFactor(num6, NavalPerks.Boatswain.Optimization.Name);
					}
				}
				if (mobileParty.HasPerk(NavalPerks.Boatswain.NavalHorde, false))
				{
					float num7 = (float)num2 / totalWage.BaseNumber;
					if (num7 > 0f)
					{
						float num8 = NavalPerks.Boatswain.NavalHorde.PrimaryBonus * num7;
						totalWage.AddFactor(num8, NavalPerks.Boatswain.NavalHorde.Name);
					}
				}
			}
			return totalWage;
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00084668 File Offset: 0x00082868
		public override ExplainedNumber GetTroopRecruitmentCost(CharacterObject troop, Hero buyerHero, bool withoutItemCost = false)
		{
			ExplainedNumber troopRecruitmentCost = base.BaseModel.GetTroopRecruitmentCost(troop, buyerHero, withoutItemCost);
			if (buyerHero != null)
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Boatswain.PopularCaptain, buyerHero.CharacterObject, true, ref troopRecruitmentCost, false);
			}
			return troopRecruitmentCost;
		}

		// Token: 0x04000A15 RID: 2581
		private const float ConvoyPartyWageCut = -0.8f;

		// Token: 0x04000A16 RID: 2582
		private readonly TextObject _convoyPartyWageCutText = new TextObject("{=lDxu6pez}Convoy Wage Multiplier", null);
	}
}
