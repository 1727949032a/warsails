using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000147 RID: 327
	public class FishingPartyCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0008D42B File Offset: 0x0008B62B
		private float _maxDistanceBetweenPointsInFishingSpots
		{
			get
			{
				return Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(2) * 1.5f;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x0008D43E File Offset: 0x0008B63E
		private float _minDistanceBetweenPointsInFishingSpots
		{
			get
			{
				return this._maxDistanceBetweenPointsInFishingSpots * 0.1f;
			}
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0008D44C File Offset: 0x0008B64C
		private bool CanHaveFishingParties(Village village)
		{
			return village.VillageType == DefaultVillageTypes.Fisherman && village.Settlement.Culture.FishingPartyTemplate != null && village.DropOffLocation().IsValid();
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0008D488 File Offset: 0x0008B688
		private bool CanCreateFishingParties(Village village)
		{
			bool result = false;
			if (village.VillageState == null && village.Settlement.Party.MapEvent == null && village.Hearth > (float)Campaign.Current.Models.PartySizeLimitModel.MinimumNumberOfVillagersAtVillagerParty && this.CanHaveFishingParties(village) && this.GetIdealFishingPartyCount(village) > village.FishingParties().Count)
			{
				int num = 0;
				for (int i = 0; i < village.Owner.ItemRoster.Count; i++)
				{
					num += village.Owner.ItemRoster[i].Amount;
				}
				result = (num < village.GetWarehouseCapacity());
			}
			return result;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0008D534 File Offset: 0x0008B734
		private float EndingRoamingChance(FishingPartyComponent fishingParty)
		{
			float num = 9f;
			float elapsedHoursUntilNow = fishingParty.RoamingStartTime.ElapsedHoursUntilNow;
			if (elapsedHoursUntilNow < 1f * (float)CampaignTime.HoursInDay - num * 0.5f)
			{
				return 0f;
			}
			if (elapsedHoursUntilNow > 3f * (float)CampaignTime.HoursInDay)
			{
				return 1f;
			}
			int num2 = MathF.Round((3f * (float)CampaignTime.HoursInDay - elapsedHoursUntilNow) / num);
			return 1f / (float)(num2 + 1);
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0008D5A8 File Offset: 0x0008B7A8
		private float EndingFishingChance(FishingPartyComponent fishingParty)
		{
			float elapsedHoursUntilNow = fishingParty.FishingWaitStartTime.ElapsedHoursUntilNow;
			if (elapsedHoursUntilNow < 7.5f)
			{
				return 0f;
			}
			if (elapsedHoursUntilNow > 10f)
			{
				return 1f;
			}
			int num = MathF.Round(10f - elapsedHoursUntilNow);
			return 1f / (float)(num + 1);
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0008D5F7 File Offset: 0x0008B7F7
		private int GetIdealFishingPartySize(Village village)
		{
			return Campaign.Current.Models.PartySizeLimitModel.GetIdealVillagerPartySize(village);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0008D610 File Offset: 0x0008B810
		private int GetIdealFishingPartyCount(Village village)
		{
			int num = Math.Min(2, village.GetHearthLevel() + 1);
			Hero governor = village.Bound.Town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.TheCorsairsEdge))
			{
				num += MathF.Round(NavalPerks.Shipmaster.TheCorsairsEdge.SecondaryBonus);
			}
			return num;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0008D664 File Offset: 0x0008B864
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnDailySettlementTick));
			CampaignEvents.OnGameEarlyLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameEarlyLoaded));
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0008D6D0 File Offset: 0x0008B8D0
		private void InitializeCachedData()
		{
			this.Fish = MBObjectManager.Instance.GetObject<ItemObject>("fish");
			MBList<int> mblist = Extensions.ToMBList<int>(Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(2));
			mblist.Add(11);
			mblist.Add(22);
			mblist.Add(25);
			this._invalidFishingTerrainTypes = mblist.ToArray();
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x0008D731 File Offset: 0x0008B931
		private void OnGameEarlyLoaded(CampaignGameStarter starter)
		{
			this.InitializeCachedData();
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x0008D73C File Offset: 0x0008B93C
		private void OnDailySettlementTick(Settlement settlement)
		{
			Village village = settlement.Village;
			if (village != null && MBRandom.RandomFloat > 0.5f && this.CanCreateFishingParties(village))
			{
				MobileParty mobileParty = FishingPartyComponent.CreateFishingParty(settlement.OwnerClan.StringId + "_1", village);
				village.Hearth = MathF.Max(0f, village.Hearth - (float)((mobileParty.MemberRoster.TotalManCount + 1) / 2));
				this.StartRoaming(mobileParty.PartyComponent as FishingPartyComponent);
			}
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x0008D7BC File Offset: 0x0008B9BC
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.InitializeCachedData();
			foreach (Village village in Village.All)
			{
				if (this.CanHaveFishingParties(village))
				{
					this.OnDailySettlementTick(village.Settlement);
				}
			}
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x0008D824 File Offset: 0x0008BA24
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x0008D828 File Offset: 0x0008BA28
		private void TryReinforceParty(FishingPartyComponent fishingParty)
		{
			if (fishingParty.HomeSettlement.Party.MapEvent == null && fishingParty.Village.VillageState == null)
			{
				int num = this.GetIdealFishingPartySize(fishingParty.Village) - fishingParty.MobileParty.MemberRoster.TotalManCount;
				if (num > (int)fishingParty.Village.Hearth)
				{
					num = (int)fishingParty.Village.Hearth;
				}
				if (num > 0)
				{
					if (num > (int)fishingParty.HomeSettlement.Village.Hearth)
					{
						num = (int)fishingParty.HomeSettlement.Village.Hearth;
					}
					fishingParty.HomeSettlement.Village.Hearth -= (float)((num + 1) / 2);
					CharacterObject character = Extensions.GetRandomElement<PartyTemplateStack>(fishingParty.HomeSettlement.Culture.FishingPartyTemplate.Stacks).Character;
					fishingParty.MobileParty.MemberRoster.AddToCounts(character, num, false, 0, 0, true, -1);
				}
				foreach (Ship ship in fishingParty.MobileParty.Ships)
				{
					if (ship.HitPoints < ship.MaxHitPoints)
					{
						RepairShipAction.ApplyForFree(ship);
					}
				}
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x0008D96C File Offset: 0x0008BB6C
		private void CatchFish(FishingPartyComponent fishingParty)
		{
			MobileParty mobileParty = fishingParty.MobileParty;
			float num = 1f * MBRandom.RandomFloat;
			Hero governor = fishingParty.Village.Bound.Town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.MasterAngler))
			{
				num += num * NavalPerks.Shipmaster.MasterAngler.SecondaryBonus;
			}
			int num2 = MBRandom.RoundRandomized(num);
			int num3 = (int)((mobileParty.TotalWeightCarried - (float)mobileParty.InventoryCapacity) / this.Fish.Weight);
			if (num3 > num2)
			{
				num2 = num3;
			}
			if (num2 > 0)
			{
				mobileParty.ItemRoster.AddToCounts(this.Fish, num2);
			}
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0008DA08 File Offset: 0x0008BC08
		private void OnHourlyTickParty(MobileParty party)
		{
			FishingPartyComponent fishingPartyComponent;
			if (party.MapEvent == null && (fishingPartyComponent = (party.PartyComponent as FishingPartyComponent)) != null)
			{
				if (party.ShortTermBehavior != party.DefaultBehavior)
				{
					fishingPartyComponent.IsFishing = false;
					if (party.IsFleeing() && party.ShortTermTargetParty != null && party.ShortTermTargetParty.Position.DistanceSquared(party.TargetPosition) < 16f)
					{
						this.StartRoaming(fishingPartyComponent);
						return;
					}
				}
				else if (party.DefaultBehavior == null)
				{
					if (!fishingPartyComponent.IsRoaming)
					{
						this.StartDropOff(fishingPartyComponent);
						return;
					}
					if (fishingPartyComponent.IsFishing)
					{
						this.CatchFish(fishingPartyComponent);
						if (MBRandom.RandomFloat < this.EndingFishingChance(fishingPartyComponent))
						{
							if (MBRandom.RandomFloat < this.EndingRoamingChance(fishingPartyComponent))
							{
								this.StartDropOff(fishingPartyComponent);
								return;
							}
							this.GoToNewFishingPoint(fishingPartyComponent);
							return;
						}
					}
					else
					{
						if (MBRandom.RandomFloat < this.EndingRoamingChance(fishingPartyComponent) && fishingPartyComponent.MobileParty.ItemRoster.Count > 5)
						{
							this.StartDropOff(fishingPartyComponent);
							return;
						}
						this.GoToNewFishingPoint(fishingPartyComponent);
						return;
					}
				}
				else if (party.DefaultBehavior == 9 && (party.Position - party.TargetPosition).LengthSquared < 0.01f)
				{
					party.SetMoveModeHold();
					if ((party.Position - fishingPartyComponent.Village.DropOffLocation()).LengthSquared < 0.01f)
					{
						this.OnDropOff(fishingPartyComponent);
						if (fishingPartyComponent.Village.FishingParties().Count > this.GetIdealFishingPartyCount(fishingPartyComponent.Village) && !party.IsVisible)
						{
							DestroyPartyAction.Apply(null, party);
							return;
						}
						this.StartRoaming(fishingPartyComponent);
						return;
					}
					else
					{
						if (!fishingPartyComponent.IsRoaming)
						{
							Debug.FailedAssert("fishing ship not roaming nor dropping off", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\FishingPartyCampaignBehavior.cs", "OnHourlyTickParty", 407);
							this.StartDropOff(fishingPartyComponent);
							return;
						}
						fishingPartyComponent.IsFishing = true;
					}
				}
			}
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x0008DBD8 File Offset: 0x0008BDD8
		private void OnDropOff(FishingPartyComponent fishingParty)
		{
			this.TryReinforceParty(fishingParty);
			fishingParty.Village.Settlement.ItemRoster.Add(fishingParty.MobileParty.ItemRoster);
			fishingParty.MobileParty.ItemRoster.Clear();
			Town town = fishingParty.Village.Bound.Town;
			Hero governor = town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.TheHelmsmansShield))
			{
				town.Prosperity += NavalPerks.Shipmaster.TheHelmsmansShield.SecondaryBonus;
			}
			Hero governor2 = town.Governor;
			if (governor2 != null && governor2.GetPerkValue(NavalPerks.Shipmaster.RavenEye))
			{
				town.Loyalty += NavalPerks.Shipmaster.RavenEye.SecondaryBonus;
			}
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x0008DC8D File Offset: 0x0008BE8D
		private void StartRoaming(FishingPartyComponent fishingParty)
		{
			fishingParty.IsRoaming = true;
			fishingParty.IsFishing = false;
			this.GoToNewFishingPoint(fishingParty);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x0008DCA4 File Offset: 0x0008BEA4
		private void StartDropOff(FishingPartyComponent fishingParty)
		{
			fishingParty.IsFishing = false;
			fishingParty.IsRoaming = false;
			CampaignVec2 campaignVec = fishingParty.Village.DropOffLocation();
			fishingParty.MobileParty.SetMoveGoToPoint(campaignVec, 2);
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x0008DCD8 File Offset: 0x0008BED8
		private void GoToNewFishingPoint(FishingPartyComponent fishingParty)
		{
			fishingParty.IsFishing = false;
			CampaignVec2 campaignVec = fishingParty.Village.DropOffLocation();
			int num = 20;
			do
			{
				campaignVec = NavigationHelper.FindReachablePointAroundPosition(fishingParty.Village.DropOffLocation(), this._invalidFishingTerrainTypes, this._maxDistanceBetweenPointsInFishingSpots, this._minDistanceBetweenPointsInFishingSpots, true);
				num--;
			}
			while (num > 0 && campaignVec.Distance(fishingParty.MobileParty.Position) < this._minDistanceBetweenPointsInFishingSpots);
			fishingParty.MobileParty.SetMoveGoToPoint(campaignVec, 2);
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x0008DD4E File Offset: 0x0008BF4E
		[CommandLineFunctionality.CommandLineArgumentFunction("show_drop_off", "campaign")]
		public static string show_drop_off(List<string> strings)
		{
			return Extensions.MinBy<Village, float>(Village.All, (Village v) => v.Settlement.Position.DistanceSquared(MobileParty.MainParty.Position)).Name.ToString();
		}

		// Token: 0x04000AD3 RID: 2771
		private ItemObject Fish;

		// Token: 0x04000AD4 RID: 2772
		private int[] _invalidFishingTerrainTypes;

		// Token: 0x04000AD5 RID: 2773
		private const float FishingZoneThreatClosenessDistanceSquared = 16f;

		// Token: 0x04000AD6 RID: 2774
		private const float MinDistanceForInteractionSquared = 0.01f;

		// Token: 0x04000AD7 RID: 2775
		private const int MinFishCountToDropOff = 5;

		// Token: 0x04000AD8 RID: 2776
		private const float MinFishingTimeInHours = 8f;

		// Token: 0x04000AD9 RID: 2777
		private const float MaxFishingTimeInHours = 10f;

		// Token: 0x04000ADA RID: 2778
		private const float MinRoamingTimeInDays = 1f;

		// Token: 0x04000ADB RID: 2779
		private const float MaxRoamingTimeInDays = 3f;

		// Token: 0x04000ADC RID: 2780
		private const float MaxFishToCatchPerHour = 1f;
	}
}
