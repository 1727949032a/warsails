using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000127 RID: 295
	public class NavalDLCWorkshopModel : WorkshopModel
	{
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x0008720E File Offset: 0x0008540E
		public override int DaysForPlayerSaveWorkshopFromBankruptcy
		{
			get
			{
				return base.BaseModel.DaysForPlayerSaveWorkshopFromBankruptcy;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0008721B File Offset: 0x0008541B
		public override int CapitalLowLimit
		{
			get
			{
				return base.BaseModel.CapitalLowLimit;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x00087228 File Offset: 0x00085428
		public override int InitialCapital
		{
			get
			{
				return base.BaseModel.InitialCapital;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x00087235 File Offset: 0x00085435
		public override int DailyExpense
		{
			get
			{
				return base.BaseModel.DailyExpense;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x00087242 File Offset: 0x00085442
		public override int WarehouseCapacity
		{
			get
			{
				return base.BaseModel.WarehouseCapacity;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0008724F File Offset: 0x0008544F
		public override int DefaultWorkshopCountInSettlement
		{
			get
			{
				return base.BaseModel.DefaultWorkshopCountInSettlement;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x0008725C File Offset: 0x0008545C
		public override int MaximumWorkshopsPlayerCanHave
		{
			get
			{
				return base.BaseModel.MaximumWorkshopsPlayerCanHave;
			}
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00087269 File Offset: 0x00085469
		public override int GetMaxWorkshopCountForClanTier(int tier)
		{
			return base.BaseModel.GetMaxWorkshopCountForClanTier(tier);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00087277 File Offset: 0x00085477
		public override int GetCostForPlayer(Workshop workshop)
		{
			return base.BaseModel.GetCostForPlayer(workshop);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00087285 File Offset: 0x00085485
		public override int GetCostForNotable(Workshop workshop)
		{
			return base.BaseModel.GetCostForNotable(workshop);
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00087293 File Offset: 0x00085493
		public override Hero GetNotableOwnerForWorkshop(Workshop workshop)
		{
			return base.BaseModel.GetNotableOwnerForWorkshop(workshop);
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x000872A4 File Offset: 0x000854A4
		public override ExplainedNumber GetEffectiveConversionSpeedOfProduction(Workshop workshop, float speed, bool includeDescriptions)
		{
			ExplainedNumber effectiveConversionSpeedOfProduction = base.BaseModel.GetEffectiveConversionSpeedOfProduction(workshop, speed, includeDescriptions);
			Clan clan = workshop.Owner.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			if (kingdom != null)
			{
				if (kingdom.HasPolicy(NavalPolicies.RoyalNavyPrerogative) && (workshop.WorkshopType.StringId == "smithy" || workshop.WorkshopType.StringId == "wood_WorkshopType"))
				{
					effectiveConversionSpeedOfProduction.AddFactor(-0.05f, NavalPolicies.RoyalNavyPrerogative.Name);
				}
				if (kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict) && workshop.Settlement.HasPort)
				{
					effectiveConversionSpeedOfProduction.AddFactor(0.25f, NavalPolicies.MaritimeWealEdict.Name);
				}
			}
			return effectiveConversionSpeedOfProduction;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00087360 File Offset: 0x00085560
		public override int GetConvertProductionCost(WorkshopType workshopType)
		{
			return base.BaseModel.GetConvertProductionCost(workshopType);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0008736E File Offset: 0x0008556E
		public override bool CanPlayerSellWorkshop(Workshop workshop, out TextObject explanation)
		{
			return base.BaseModel.CanPlayerSellWorkshop(workshop, ref explanation);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0008737D File Offset: 0x0008557D
		public override float GetTradeXpPerWarehouseProduction(EquipmentElement production)
		{
			return base.BaseModel.GetTradeXpPerWarehouseProduction(production);
		}
	}
}
