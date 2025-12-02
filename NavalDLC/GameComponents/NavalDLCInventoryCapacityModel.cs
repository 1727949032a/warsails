using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000105 RID: 261
	public class NavalDLCInventoryCapacityModel : InventoryCapacityModel
	{
		// Token: 0x06001237 RID: 4663 RVA: 0x00081E10 File Offset: 0x00080010
		public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalManOnFoot = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateInventoryCapacity(mobileParty, isCurrentlyAtSea, includeDescriptions, additionalManOnFoot, additionalSpareMounts, additionalPackAnimals, includeFollowers);
			if (isCurrentlyAtSea)
			{
				float num = 0f;
				foreach (Ship ship in mobileParty.Ships)
				{
					num += ship.InventoryCapacity;
				}
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					foreach (Ship ship2 in mobileParty2.Ships)
					{
						num += ship2.InventoryCapacity;
					}
				}
				result.Add(num, NavalDLCInventoryCapacityModel._textBaseNavalCapacity, null);
			}
			return result;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00081F18 File Offset: 0x00080118
		public override int GetItemAverageWeight()
		{
			return base.BaseModel.GetItemAverageWeight();
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00081F28 File Offset: 0x00080128
		public override ExplainedNumber CalculateTotalWeightCarried(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateTotalWeightCarried(mobileParty, isCurrentlyAtSea, includeDescriptions);
			if (isCurrentlyAtSea)
			{
				foreach (TroopRosterElement troopRosterElement in mobileParty.MemberRoster.GetTroopRoster())
				{
					float num = 0f;
					if (!troopRosterElement.Character.IsHero && !troopRosterElement.Character.Equipment.Horse.IsEmpty)
					{
						num += 50f * (float)troopRosterElement.Number;
					}
					result.Add(num, NavalDLCInventoryCapacityModel._textTroopMounts, null);
				}
			}
			return result;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00081FDC File Offset: 0x000801DC
		public override float GetItemEffectiveWeight(EquipmentElement equipmentElement, MobileParty mobileParty, out TextObject description)
		{
			if (mobileParty.IsCurrentlyAtSea)
			{
				ItemObject item = equipmentElement.Item;
				ExplainedNumber explainedNumber;
				if (item.HasHorseComponent)
				{
					if (item.HorseComponent.IsMount)
					{
						explainedNumber..ctor(50f, false, null);
						description = NavalDLCInventoryCapacityModel._textMountsAndPackAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.NavalHorde, mobileParty, false, ref explainedNumber, false);
					}
					else if (item.HorseComponent.IsPackAnimal)
					{
						explainedNumber..ctor(50f, false, null);
						description = NavalDLCInventoryCapacityModel._textMountsAndPackAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Optimization, mobileParty, false, ref explainedNumber, false);
					}
					else if (item.HorseComponent.IsLiveStock)
					{
						explainedNumber..ctor(20f, false, null);
						description = NavalDLCInventoryCapacityModel._textLiveStocksAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Optimization, mobileParty, false, ref explainedNumber, false);
					}
					else
					{
						explainedNumber..ctor(equipmentElement.GetEquipmentElementWeight(), false, null);
						description = NavalDLCInventoryCapacityModel._textItems;
					}
				}
				else
				{
					explainedNumber..ctor(equipmentElement.GetEquipmentElementWeight(), false, null);
					description = NavalDLCInventoryCapacityModel._textItems;
				}
				if (item.IsTradeGood)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.GildedPurse, mobileParty, false, ref explainedNumber, false);
				}
				return explainedNumber.ResultNumber;
			}
			return base.BaseModel.GetItemEffectiveWeight(equipmentElement, mobileParty, ref description);
		}

		// Token: 0x040009F2 RID: 2546
		private static readonly TextObject _textTroopMounts = new TextObject("{=GIlU4NXm}Troops' Mounts", null);

		// Token: 0x040009F3 RID: 2547
		private static readonly TextObject _textMountsAndPackAnimals = new TextObject("{=Sb1MKbvP}Mounts and Pack Animals", null);

		// Token: 0x040009F4 RID: 2548
		private static readonly TextObject _textLiveStocksAnimals = new TextObject("{=KxUgSAKi}Live Stock Animals", null);

		// Token: 0x040009F5 RID: 2549
		private static readonly TextObject _textItems = new TextObject("{=U7er3V9s}Items", null);

		// Token: 0x040009F6 RID: 2550
		private static readonly TextObject _textBaseNavalCapacity = new TextObject("{=7Q8ufo5X}Ships", null);

		// Token: 0x040009F7 RID: 2551
		private const float CustomMountWeight = 50f;

		// Token: 0x040009F8 RID: 2552
		private const float CustomPackAnimalWeight = 50f;

		// Token: 0x040009F9 RID: 2553
		private const float CustomLiveStockWeight = 20f;
	}
}
