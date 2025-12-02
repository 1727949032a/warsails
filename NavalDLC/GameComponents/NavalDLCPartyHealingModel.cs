using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010C RID: 268
	public class NavalDLCPartyHealingModel : PartyHealingModel
	{
		// Token: 0x06001285 RID: 4741 RVA: 0x00083795 File Offset: 0x00081995
		public override float GetSurgeryChance(PartyBase party)
		{
			return base.BaseModel.GetSurgeryChance(party);
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x000837A3 File Offset: 0x000819A3
		public override float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
		{
			return base.BaseModel.GetSurvivalChance(party, agentCharacter, damageType, canDamageKillEvenIfBlunt, enemyParty);
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x000837B7 File Offset: 0x000819B7
		public override int GetSkillXpFromHealingTroop(PartyBase party)
		{
			return base.BaseModel.GetSkillXpFromHealingTroop(party);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000837C8 File Offset: 0x000819C8
		public override ExplainedNumber GetDailyHealingForRegulars(PartyBase partyBase, bool isPrisoner, bool includeDescriptions = false)
		{
			ExplainedNumber dailyHealingForRegulars = base.BaseModel.GetDailyHealingForRegulars(partyBase, isPrisoner, includeDescriptions);
			if (partyBase.IsMobile && partyBase.MobileParty.IsCurrentlyAtSea)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Resilience, partyBase.MobileParty, false, ref dailyHealingForRegulars, false);
			}
			return dailyHealingForRegulars;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x0008380E File Offset: 0x00081A0E
		public override ExplainedNumber GetDailyHealingHpForHeroes(PartyBase partyBase, bool isPrisoners, bool includeDescriptions = false)
		{
			return base.BaseModel.GetDailyHealingHpForHeroes(partyBase, isPrisoners, includeDescriptions);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x0008381E File Offset: 0x00081A1E
		public override int GetHeroesEffectedHealingAmount(Hero hero, float healingRate)
		{
			return base.BaseModel.GetHeroesEffectedHealingAmount(hero, healingRate);
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0008382D File Offset: 0x00081A2D
		public override float GetSiegeBombardmentHitSurgeryChance(PartyBase party)
		{
			return base.BaseModel.GetSiegeBombardmentHitSurgeryChance(party);
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0008383C File Offset: 0x00081A3C
		public override ExplainedNumber GetBattleEndHealingAmount(PartyBase partyBase, Hero hero)
		{
			ExplainedNumber battleEndHealingAmount = base.BaseModel.GetBattleEndHealingAmount(partyBase, hero);
			if (hero.GetPerkValue(NavalPerks.Boatswain.Resilience))
			{
				battleEndHealingAmount.Add(NavalPerks.Boatswain.Resilience.PrimaryBonus * (float)(hero.MaxHitPoints - hero.HitPoints), NavalPerks.Boatswain.Resilience.Name, null);
			}
			return battleEndHealingAmount;
		}
	}
}
