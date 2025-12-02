using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000111 RID: 273
	public class NavalDLCPartyTrainingModel : PartyTrainingModel
	{
		// Token: 0x060012B3 RID: 4787 RVA: 0x000842E9 File Offset: 0x000824E9
		public override int GenerateSharedXp(CharacterObject troop, int xp, MobileParty mobileParty)
		{
			return base.BaseModel.GenerateSharedXp(troop, xp, mobileParty);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000842FC File Offset: 0x000824FC
		public override ExplainedNumber CalculateXpGainFromBattles(FlattenedTroopRosterElement troopRosterElement, PartyBase party)
		{
			ExplainedNumber result = base.BaseModel.CalculateXpGainFromBattles(troopRosterElement, party);
			CharacterObject troop = troopRosterElement.Troop;
			if (troop.IsNavalSoldier())
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.Arr, party.MobileParty, false, ref result, false);
			}
			if (troop.IsRegular)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PirateHunter, party.MobileParty, false, ref result, false);
			}
			return result;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00084356 File Offset: 0x00082556
		public override int GetXpReward(CharacterObject character)
		{
			return base.BaseModel.GetXpReward(character);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00084364 File Offset: 0x00082564
		public override ExplainedNumber GetEffectiveDailyExperience(MobileParty party, TroopRosterElement troop)
		{
			return base.BaseModel.GetEffectiveDailyExperience(party, troop);
		}
	}
}
