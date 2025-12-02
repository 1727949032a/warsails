using System;
using System.Collections.Generic;
using NavalDLC.Settlements.Building;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace NavalDLC
{
	// Token: 0x0200001A RID: 26
	public static class NavalDLCExtensions
	{
		// Token: 0x06000105 RID: 261 RVA: 0x000071C9 File Offset: 0x000053C9
		public static CampaignVec2 DropOffLocation(this Village village)
		{
			return NavalDLCManager.Instance.NavalMapSceneWrapper.GetDropOffLocation(village);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000071DB File Offset: 0x000053DB
		public static bool IsFishingParty(this MobileParty party)
		{
			return party.PartyComponent is FishingPartyComponent;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000071EC File Offset: 0x000053EC
		public static MBReadOnlyList<FishingPartyComponent> FishingParties(this Village village)
		{
			List<FishingPartyComponent> list;
			if (!NavalDLCManager.Instance.FishingParties.TryGetValue(village, out list))
			{
				list = new List<FishingPartyComponent>();
			}
			return new MBReadOnlyList<FishingPartyComponent>(list);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007219 File Offset: 0x00005419
		public static bool IsNavalSoldier(this CharacterObject characterObject)
		{
			return characterObject.GetTraitLevel(DefaultTraits.NavalSoldier) != 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007229 File Offset: 0x00005429
		public static bool IsPirate(this CharacterObject characterObject)
		{
			return characterObject.GetTraitLevel(DefaultTraits.NavalSoldier) != 0 && characterObject.Occupation == 15;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007244 File Offset: 0x00005444
		public static Building GetShipyard(this Town town)
		{
			foreach (Building building in town.Buildings)
			{
				if (building.BuildingType == NavalBuildingTypes.SettlementShipyard)
				{
					return building;
				}
			}
			return null;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000072A4 File Offset: 0x000054A4
		public static List<ShipUpgradePiece> GetAvailableShipUpgradePieces(this Town town)
		{
			List<ShipUpgradePiece> list = new List<ShipUpgradePiece>();
			List<ShipUpgradePiece> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<ShipUpgradePiece>();
			CultureObject culture = town.Culture;
			Building shipyard = town.GetShipyard();
			int num = (shipyard != null) ? shipyard.CurrentLevel : 0;
			foreach (ShipUpgradePiece shipUpgradePiece in objectTypeList)
			{
				if (!shipUpgradePiece.NotMerchandise && shipUpgradePiece.RequiredPortLevel <= num && ((shipUpgradePiece.RequiredCulture1 == null && shipUpgradePiece.RequiredCulture2 == null) || culture == shipUpgradePiece.RequiredCulture1 || culture == shipUpgradePiece.RequiredCulture2))
				{
					list.Add(shipUpgradePiece);
				}
			}
			return list;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000735C File Offset: 0x0000555C
		public static bool IsNavalStorylineQuestParty(this PartyBase party, out NavalStorylinePartyData partyData)
		{
			partyData = new NavalStorylinePartyData();
			NavalDLCEvents.Instance.IsNavalQuestParty(party, partyData);
			return partyData.IsQuestParty;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000737C File Offset: 0x0000557C
		public static bool IsNavalStorylineQuestParty(this PartyBase party)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			return party.IsNavalStorylineQuestParty(out navalStorylinePartyData);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007391 File Offset: 0x00005591
		public static bool IsNavalStorylineQuestParty(this MobileParty mobileParty, out NavalStorylinePartyData partyData)
		{
			return mobileParty.Party.IsNavalStorylineQuestParty(out partyData);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000073A0 File Offset: 0x000055A0
		public static bool IsNavalStorylineQuestParty(this MobileParty mobileParty)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			return mobileParty.IsNavalStorylineQuestParty(out navalStorylinePartyData);
		}
	}
}
