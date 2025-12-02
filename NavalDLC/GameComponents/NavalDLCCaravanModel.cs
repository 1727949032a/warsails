using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FB RID: 251
	public class NavalDLCCaravanModel : CaravanModel
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x00080AF0 File Offset: 0x0007ECF0
		public override int MaxNumberOfItemsToBuyFromSingleCategory
		{
			get
			{
				return base.BaseModel.MaxNumberOfItemsToBuyFromSingleCategory;
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00080AFD File Offset: 0x0007ECFD
		public override bool CanHeroCreateCaravan(Hero hero)
		{
			return base.BaseModel.CanHeroCreateCaravan(hero);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00080B0C File Offset: 0x0007ED0C
		public override int GetCaravanFormingCost(bool eliteCaravan, bool navalCaravan)
		{
			if (!navalCaravan)
			{
				return base.BaseModel.GetCaravanFormingCost(eliteCaravan, navalCaravan);
			}
			int num = eliteCaravan ? 45000 : 30000;
			if (CharacterObject.PlayerCharacter.Culture.HasFeat(DefaultCulturalFeats.AseraiTraderFeat))
			{
				return MathF.Round((float)num * DefaultCulturalFeats.AseraiTraderFeat.EffectBonus);
			}
			return num;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00080B64 File Offset: 0x0007ED64
		public override float GetEliteCaravanSpawnChance(Hero hero)
		{
			return base.BaseModel.GetEliteCaravanSpawnChance(hero);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00080B74 File Offset: 0x0007ED74
		public override int GetInitialTradeGold(Hero owner, bool navalCaravan, bool largeCaravan)
		{
			if (navalCaravan)
			{
				int num = 30000;
				int num2 = (owner == Hero.MainHero) ? 5000 : 0;
				if (largeCaravan)
				{
					num = 40000;
				}
				return num + num2;
			}
			return base.BaseModel.GetInitialTradeGold(owner, navalCaravan, largeCaravan);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00080BB6 File Offset: 0x0007EDB6
		public override int GetMaxGoldToSpendOnOneItemCategory(MobileParty caravan, ItemCategory itemCategory)
		{
			if (caravan.HasNavalNavigationCapability)
			{
				return 3000;
			}
			return base.BaseModel.GetMaxGoldToSpendOnOneItemCategory(caravan, itemCategory);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00080BD3 File Offset: 0x0007EDD3
		public override int GetPowerChangeAfterCaravanCreation(Hero hero, MobileParty caravanParty)
		{
			return base.BaseModel.GetPowerChangeAfterCaravanCreation(hero, caravanParty);
		}
	}
}
