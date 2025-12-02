using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000119 RID: 281
	public class NavalDLCSettlementMilitiaModel : SettlementMilitiaModel
	{
		// Token: 0x060012E2 RID: 4834 RVA: 0x00084900 File Offset: 0x00082B00
		public override int MilitiaToSpawnAfterSiege(Town town)
		{
			return base.BaseModel.MilitiaToSpawnAfterSiege(town);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00084910 File Offset: 0x00082B10
		public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateMilitiaChange(settlement, includeDescriptions);
			if (settlement.IsTown && settlement.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.AccuracyTraining, settlement.Town, ref result);
			}
			else if (settlement.IsVillage)
			{
				Town town = settlement.Village.Bound.Town;
				if (town != null && town.Settlement.HasPort && town.Governor != null && town.Governor.GetPerkValue(NavalPerks.Boatswain.AccuracyTraining))
				{
					result.Add(NavalPerks.Boatswain.AccuracyTraining.SecondaryBonus, NavalPerks.Boatswain.AccuracyTraining.SecondaryDescription, null);
				}
			}
			Clan ownerClan = settlement.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.BolsterTheFyrd))
			{
				result.AddFactor(0.25f, NavalPolicies.BolsterTheFyrd.Name);
			}
			return result;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000849E8 File Offset: 0x00082BE8
		public override ExplainedNumber CalculateVeteranMilitiaSpawnChance(Settlement settlement)
		{
			ExplainedNumber result = base.BaseModel.CalculateVeteranMilitiaSpawnChance(settlement);
			if (settlement.IsTown && settlement.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Mariner.NavalFightingTraining, settlement.Town, ref result);
			}
			if (settlement.IsVillage && settlement.Village.Bound.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Mariner.NavalFightingTraining, settlement.Village.Bound.Town, ref result);
			}
			return result;
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00084A5B File Offset: 0x00082C5B
		public override void CalculateMilitiaSpawnRate(Settlement settlement, out float meleeTroopRate, out float rangedTroopRate)
		{
			base.BaseModel.CalculateMilitiaSpawnRate(settlement, ref meleeTroopRate, ref rangedTroopRate);
		}
	}
}
