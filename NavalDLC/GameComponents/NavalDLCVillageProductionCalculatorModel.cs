using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000125 RID: 293
	public class NavalDLCVillageProductionCalculatorModel : VillageProductionCalculatorModel
	{
		// Token: 0x06001349 RID: 4937 RVA: 0x000870B8 File Offset: 0x000852B8
		public override float CalculateProductionSpeedOfItemCategory(ItemCategory item)
		{
			return base.BaseModel.CalculateProductionSpeedOfItemCategory(item);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x000870C8 File Offset: 0x000852C8
		public override ExplainedNumber CalculateDailyProductionAmount(Village village, ItemObject item)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyProductionAmount(village, item);
			if (village.TradeBound != null)
			{
				if (item.ItemCategory == NavalItemCategories.WalrusTusk || item.ItemCategory == NavalItemCategories.WhaleOil)
				{
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.PortAuthority, village.TradeBound.Town, ref result);
				}
				if (item.ItemCategory == DefaultItemCategories.Fish)
				{
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.BlessingsOfTheSea, village.TradeBound.Town, ref result);
				}
			}
			Clan ownerClan = village.Bound.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null)
			{
				if (kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict))
				{
					result.AddFactor(0.25f, NavalPolicies.MaritimeWealEdict.Name);
				}
				if (kingdom.HasPolicy(NavalPolicies.BolsterTheFyrd))
				{
					result.AddFactor(-0.05f, NavalPolicies.BolsterTheFyrd.Name);
				}
			}
			return result;
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x000871A2 File Offset: 0x000853A2
		public override float CalculateDailyFoodProductionAmount(Village village)
		{
			return base.BaseModel.CalculateDailyFoodProductionAmount(village);
		}
	}
}
