using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000113 RID: 275
	internal class NavalDLCPartyTroopUpgradeModel : PartyTroopUpgradeModel
	{
		// Token: 0x060012BC RID: 4796 RVA: 0x00084439 File Offset: 0x00082639
		public override bool CanPartyUpgradeTroopToTarget(PartyBase party, CharacterObject character, CharacterObject target)
		{
			return base.BaseModel.CanPartyUpgradeTroopToTarget(party, character, target);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00084449 File Offset: 0x00082649
		public override bool IsTroopUpgradeable(PartyBase party, CharacterObject character)
		{
			return base.BaseModel.IsTroopUpgradeable(party, character);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00084458 File Offset: 0x00082658
		public override bool DoesPartyHaveRequiredItemsForUpgrade(PartyBase party, CharacterObject upgradeTarget)
		{
			return base.BaseModel.DoesPartyHaveRequiredItemsForUpgrade(party, upgradeTarget);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00084467 File Offset: 0x00082667
		public override bool DoesPartyHaveRequiredPerksForUpgrade(PartyBase party, CharacterObject character, CharacterObject upgradeTarget, out PerkObject requiredPerk)
		{
			return base.BaseModel.DoesPartyHaveRequiredPerksForUpgrade(party, character, upgradeTarget, ref requiredPerk);
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0008447C File Offset: 0x0008267C
		public override ExplainedNumber GetGoldCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			ExplainedNumber goldCostForUpgrade = base.BaseModel.GetGoldCostForUpgrade(party, characterObject, upgradeTarget);
			if (party.IsMobile && characterObject.IsNavalSoldier())
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.EfficientCaptain, party.MobileParty, true, ref goldCostForUpgrade, false);
			}
			return goldCostForUpgrade;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000844BD File Offset: 0x000826BD
		public override int GetXpCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			return base.BaseModel.GetXpCostForUpgrade(party, characterObject, upgradeTarget);
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000844CD File Offset: 0x000826CD
		public override int GetSkillXpFromUpgradingTroops(PartyBase party, CharacterObject troop, int numberOfTroops)
		{
			return base.BaseModel.GetSkillXpFromUpgradingTroops(party, troop, numberOfTroops);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x000844DD File Offset: 0x000826DD
		public override float GetUpgradeChanceForTroopUpgrade(PartyBase party, CharacterObject troop, int upgradeTargetIndex)
		{
			return base.BaseModel.GetUpgradeChanceForTroopUpgrade(party, troop, upgradeTargetIndex);
		}
	}
}
