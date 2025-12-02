using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000157 RID: 343
	public class PiratesCampaignBehavior : CampaignBehaviorBase, IPiratePatrolBehavior
	{
		// Token: 0x06001604 RID: 5636 RVA: 0x00095674 File Offset: 0x00093874
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x0009573C File Offset: 0x0009393C
		private void MapEventEnded(MapEvent mapEvent)
		{
			foreach (PartyBase partyBase in mapEvent.InvolvedParties)
			{
				if (partyBase.IsMobile && mapEvent.WinningSide == partyBase.Side && this.IsPirateParty(partyBase.MobileParty) && partyBase.MobileParty.Ships.Count > Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(partyBase.MobileParty))
				{
					this.DiscardShips(partyBase.MobileParty);
				}
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000957E0 File Offset: 0x000939E0
		private void DiscardShips(MobileParty pirateParty)
		{
			MBList<Ship> mblist = Extensions.ToMBList<Ship>(from x in pirateParty.Ships
			orderby Campaign.Current.Models.PartyShipLimitModel.GetShipPriority(pirateParty, x, false) descending
			select x);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < mblist.Count; i++)
			{
				Ship ship = mblist[i];
				ShipHull.ShipType type = ship.ShipHull.Type;
				if (num2 < 2 && (type != 1 || num2 == 0 || num < 2) && num < Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(pirateParty))
				{
					num++;
					if (type == 1)
					{
						num2++;
					}
				}
				else
				{
					DestroyShipAction.ApplyByDiscard(ship);
				}
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x00095898 File Offset: 0x00093A98
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase destroyerParty)
		{
			PiratesCampaignBehavior.PatrolZone assignedZone;
			if (this._assignedZones.TryGetValue(party, out assignedZone))
			{
				this.UnassignPartyFromZone(assignedZone, party);
			}
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000958C0 File Offset: 0x00093AC0
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
		{
			if (this.IsPirateParty(mobileParty))
			{
				PiratesCampaignBehavior.PatrolZone assignedZone = this.GetAssignedZone(mobileParty);
				if (assignedZone != null)
				{
					MobileParty.NavigationType navigationType = 2;
					AIBehaviorData item;
					item..ctor(assignedZone.Position, 13, navigationType, false, false, false);
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, 5f);
					p.AddBehaviorScore(ref valueTuple);
					return;
				}
				Debug.FailedAssert("This should only be possible for cheats & mods.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\PiratesCampaignBehavior.cs", "AiHourlyTick", 219);
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00095924 File Offset: 0x00093B24
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.AssignPatrolZones();
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0009592C File Offset: 0x00093B2C
		private void AssignPatrolZones()
		{
			foreach (Clan clan in Clan.BanditFactions)
			{
				if (this.IsPirateClan(clan))
				{
					this.AssignPatrolZones(clan);
				}
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00095984 File Offset: 0x00093B84
		private void OnGameLoaded(CampaignGameStarter starter)
		{
			this.AssignPatrolZones();
			this.AdjustAssignedPatrolZones();
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00095994 File Offset: 0x00093B94
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			if (index % 5 == 0 && index != 0)
			{
				foreach (Clan clan in Clan.BanditFactions)
				{
					this.DailyTickClan(clan);
				}
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000959E8 File Offset: 0x00093BE8
		private void DailyTickClan(Clan clan)
		{
			if (this.IsPirateClan(clan))
			{
				this.TrySpawnPirateParties(clan);
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x000959FA File Offset: 0x00093BFA
		private void DailyTickParty(MobileParty mobileParty)
		{
			if (this.IsPirateParty(mobileParty))
			{
				this.TryRemoveWeakPirate(mobileParty);
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x00095A0C File Offset: 0x00093C0C
		private void TryRemoveWeakPirate(MobileParty pirateParty)
		{
			if (pirateParty.HasNavalNavigationCapability && pirateParty.MapEvent == null)
			{
				bool flag;
				if ((float)pirateParty.MemberRoster.TotalHealthyCount >= (float)pirateParty.ActualClan.DefaultPartyTemplate.GetLowerTroopLimit() * 0.7f)
				{
					flag = ((float)pirateParty.Ships.Count < (float)LinQuick.SumQ<ShipTemplateStack>(pirateParty.ActualClan.DefaultPartyTemplate.ShipHulls, (ShipTemplateStack t) => t.MinValue) * 0.7f);
				}
				else
				{
					flag = true;
				}
				float num = MobileParty.MainParty.SeeingRange * 2f;
				if (flag && pirateParty.Position.DistanceSquared(MobileParty.MainParty.Position) >= num * num)
				{
					DestroyPartyAction.ApplyForDisbanding(pirateParty, Settlement.FindFirst((Settlement t) => t.IsHideout));
				}
			}
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x00095AFA File Offset: 0x00093CFA
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>>("_assignedZones", ref this._assignedZones);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x00095B10 File Offset: 0x00093D10
		private void AssignPatrolZones(Clan clan)
		{
			this._patrolZones[clan] = new List<PiratesCampaignBehavior.PatrolZone>();
			foreach (ValueTuple<CampaignVec2, float> valueTuple in NavalDLCManager.Instance.NavalMapSceneWrapper.GetSpawnPoints(clan.StringId))
			{
				PiratesCampaignBehavior.PatrolZone item;
				if (!this.FindIdenticalZone(valueTuple.Item1, valueTuple.Item2, out item))
				{
					item = new PiratesCampaignBehavior.PatrolZone(valueTuple.Item1, valueTuple.Item2);
				}
				this._patrolZones[clan].Add(item);
			}
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x00095BB8 File Offset: 0x00093DB8
		private bool FindIdenticalZone(CampaignVec2 position, float radius, out PiratesCampaignBehavior.PatrolZone zone)
		{
			zone = null;
			foreach (KeyValuePair<MobileParty, PiratesCampaignBehavior.PatrolZone> keyValuePair in this._assignedZones)
			{
				if (MBMath.ApproximatelyEqualsTo(keyValuePair.Value.Position.Distance(position), 0f, 1E-05f) && MBMath.ApproximatelyEqualsTo(keyValuePair.Value.Radius, radius, 1E-05f))
				{
					zone = keyValuePair.Value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00095C58 File Offset: 0x00093E58
		private PiratesCampaignBehavior.PatrolZone GetClosestPatrolZone(MobileParty mobileParty)
		{
			List<PiratesCampaignBehavior.PatrolZone> list = this._patrolZones[mobileParty.ActualClan];
			PiratesCampaignBehavior.PatrolZone result = null;
			float num = float.MaxValue;
			foreach (PiratesCampaignBehavior.PatrolZone patrolZone in list)
			{
				float num2 = mobileParty.TargetPosition.Distance(patrolZone.Position);
				if (num2 < num && this.CanSpawnPiratePartyInZone(mobileParty.ActualClan, patrolZone))
				{
					num = num2;
					result = patrolZone;
				}
			}
			return result;
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00095CE8 File Offset: 0x00093EE8
		private void AdjustAssignedPatrolZones()
		{
			foreach (MobileParty mobileParty in MobileParty.AllBanditParties)
			{
				if (this.IsPirateParty(mobileParty) && this.GetAssignedZone(mobileParty) == null)
				{
					PiratesCampaignBehavior.PatrolZone patrolZone = this.GetClosestPatrolZone(mobileParty);
					if (patrolZone == null)
					{
						Debug.FailedAssert("zone != null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\PiratesCampaignBehavior.cs", "AdjustAssignedPatrolZones", 361);
						List<PiratesCampaignBehavior.PatrolZone> patrolZones = this.GetPatrolZones(mobileParty.ActualClan);
						if (patrolZones.Count == 0)
						{
							patrolZone = new PiratesCampaignBehavior.PatrolZone(mobileParty.TargetPosition, 20f);
						}
						else
						{
							patrolZone = Extensions.GetRandomElement<PiratesCampaignBehavior.PatrolZone>(patrolZones);
						}
					}
					this.AssignPartyToZone(patrolZone, mobileParty);
					if (mobileParty.MapEvent == null)
					{
						mobileParty.SetMovePatrolAroundPoint(patrolZone.Position, 2);
					}
				}
			}
			foreach (KeyValuePair<MobileParty, PiratesCampaignBehavior.PatrolZone> keyValuePair in this._assignedZones)
			{
				PiratesCampaignBehavior.PatrolZone value = keyValuePair.Value;
				int density = value.Density;
				value.Density = density + 1;
			}
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00095E10 File Offset: 0x00094010
		private bool IsPirateParty(MobileParty mobileParty)
		{
			return mobileParty.ActualClan != null && this.IsPirateClan(mobileParty.ActualClan) && !mobileParty.IsCurrentlyUsedByAQuest && mobileParty.HasNavalNavigationCapability && mobileParty.IsCurrentlyAtSea;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00095E40 File Offset: 0x00094040
		private List<PiratesCampaignBehavior.PatrolZone> GetPatrolZones(Clan clan)
		{
			return this._patrolZones[clan];
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x00095E50 File Offset: 0x00094050
		private List<PiratesCampaignBehavior.PatrolZone> GetAllPatrolZones()
		{
			List<PiratesCampaignBehavior.PatrolZone> list = new List<PiratesCampaignBehavior.PatrolZone>();
			foreach (KeyValuePair<Clan, List<PiratesCampaignBehavior.PatrolZone>> keyValuePair in this._patrolZones)
			{
				list.AddRange(keyValuePair.Value);
			}
			return list;
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00095EB0 File Offset: 0x000940B0
		private PiratesCampaignBehavior.PatrolZone GetAssignedZone(MobileParty party)
		{
			PiratesCampaignBehavior.PatrolZone result;
			if (this._assignedZones.TryGetValue(party, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00095ED0 File Offset: 0x000940D0
		private void AssignPartyToZone(PiratesCampaignBehavior.PatrolZone zone, MobileParty mobileParty)
		{
			PiratesCampaignBehavior.PatrolZone assignedZone;
			if (this._assignedZones.TryGetValue(mobileParty, out assignedZone))
			{
				this.UnassignPartyFromZone(assignedZone, mobileParty);
			}
			int density = zone.Density;
			zone.Density = density + 1;
			this._assignedZones[mobileParty] = zone;
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00095F14 File Offset: 0x00094114
		private void UnassignPartyFromZone(PiratesCampaignBehavior.PatrolZone assignedZone, MobileParty mobileParty)
		{
			int density = assignedZone.Density;
			assignedZone.Density = density - 1;
			this._assignedZones.Remove(mobileParty);
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00095F40 File Offset: 0x00094140
		private void TrySpawnPirateParties(Clan clan)
		{
			int num;
			int num2;
			this.GetPirateData(clan, out num, out num2);
			int num3 = MathF.Floor(MathF.Pow((float)(num2 - num), 0.66f));
			if (num3 > 0)
			{
				int num4 = 0;
				List<PiratesCampaignBehavior.PatrolZone> patrolZones = this.GetPatrolZones(clan);
				Extensions.Shuffle<PiratesCampaignBehavior.PatrolZone>(patrolZones);
				int num5 = 0;
				int num6 = 0;
				for (int i = 0; i < num3; i++)
				{
					PiratesCampaignBehavior.PatrolZone randomSuitableZone = this.GetRandomSuitableZone(clan, patrolZones, ref num5, ref num6);
					if (randomSuitableZone == null)
					{
						break;
					}
					this.SpawnPirateParty(clan, randomSuitableZone);
					num4++;
				}
			}
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00095FB8 File Offset: 0x000941B8
		private void GetPirateData(Clan clan, out int pirateMemberCount, out int maximumPirateCount)
		{
			pirateMemberCount = clan.WarPartyComponents.Count;
			maximumPirateCount = Campaign.Current.Models.BanditDensityModel.GetMaxSupportedNumberOfLootersForClan(clan);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00095FE0 File Offset: 0x000941E0
		private void SpawnPirateParty(Clan clan, PiratesCampaignBehavior.PatrolZone patrolZone)
		{
			Settlement settlement = SettlementHelper.FindNearestSettlementToPoint(ref patrolZone.Position, (Settlement x) => x.IsTown && x.HasPort);
			CampaignVec2 spawnPosition = this.GetSpawnPosition(patrolZone);
			MobileParty mobileParty = BanditPartyComponent.CreateLooterParty(clan.StringId + "_1", clan, settlement, false, clan.DefaultPartyTemplate, spawnPosition);
			this.InitializePirateParty(mobileParty, clan);
			this.AssignPartyToZone(patrolZone, mobileParty);
			mobileParty.SetMovePatrolAroundPoint(patrolZone.Position, 2);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00096060 File Offset: 0x00094260
		private CampaignVec2 GetSpawnPosition(PiratesCampaignBehavior.PatrolZone zone)
		{
			if (Campaign.Current.GameStarted && this.IsPointVisibleToPlayer(zone))
			{
				float num = float.MaxValue;
				PiratesCampaignBehavior.PatrolZone patrolZone = null;
				foreach (PiratesCampaignBehavior.PatrolZone patrolZone2 in this.GetAllPatrolZones())
				{
					float zoneDistance = this.GetZoneDistance(zone, patrolZone2);
					if (!this.IsPointVisibleToPlayer(patrolZone2) && (zoneDistance < num || patrolZone == null))
					{
						patrolZone = patrolZone2;
						num = zoneDistance;
					}
				}
				if (patrolZone != null)
				{
					zone = patrolZone;
				}
			}
			int num2 = 0;
			CampaignVec2 campaignVec = NavigationHelper.FindPointAroundPosition(zone.Position, 2, zone.Radius, 0f, true, false);
			do
			{
				campaignVec = NavigationHelper.FindPointAroundPosition(zone.Position, 2, zone.Radius, 0f, true, false);
				num2++;
			}
			while (num2 < 100 && Campaign.Current.Models.BanditDensityModel.IsPositionInsideNavalSafeZone(campaignVec));
			return campaignVec;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x0009614C File Offset: 0x0009434C
		private float GetZoneDistance(PiratesCampaignBehavior.PatrolZone p1, PiratesCampaignBehavior.PatrolZone p2)
		{
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(2);
			float result;
			Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(p1.Position.Face, p2.Position.Face, p1.Position.ToVec2(), p2.Position.ToVec2(), 0.5f, (float)Campaign.PathFindingMaxCostLimit, ref result, invalidTerrainTypesForNavigationType, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand);
			return result;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000961F0 File Offset: 0x000943F0
		private PiratesCampaignBehavior.PatrolZone GetRandomSuitableZone(Clan clan, List<PiratesCampaignBehavior.PatrolZone> zones, ref int iter, ref int bestScore)
		{
			int num = iter + zones.Count;
			int num2 = -1;
			PiratesCampaignBehavior.PatrolZone result = null;
			while (iter < num)
			{
				PiratesCampaignBehavior.PatrolZone patrolZone = zones[iter % zones.Count];
				iter++;
				if (this.CanSpawnPiratePartyInZone(clan, patrolZone))
				{
					if (bestScore == patrolZone.Density)
					{
						return patrolZone;
					}
					if (num2 < patrolZone.Density)
					{
						num2 = patrolZone.Density;
						result = patrolZone;
					}
				}
			}
			iter = 0;
			bestScore = num2;
			return result;
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0009625C File Offset: 0x0009445C
		private bool CanSpawnPiratePartyInZone(Clan clan, PiratesCampaignBehavior.PatrolZone zone)
		{
			List<PiratesCampaignBehavior.PatrolZone> list;
			return this._patrolZones.TryGetValue(clan, out list) && list.Contains(zone);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00096282 File Offset: 0x00094482
		private bool IsPirateClan(Clan clan)
		{
			return !clan.Culture.CanHaveSettlement && clan.HasNavalNavigationCapability && clan.IsBanditFaction;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000962A1 File Offset: 0x000944A1
		private void InitializePirateParty(MobileParty pirateParty, Clan faction)
		{
			pirateParty.Party.SetVisualAsDirty();
			pirateParty.ActualClan = faction;
			pirateParty.Aggressiveness = 1f - 0.2f * MBRandom.RandomFloat;
			PiratesCampaignBehavior.CreatePartyTrade(pirateParty);
			this.GiveFoodToBanditParty(pirateParty);
			pirateParty.SetLandNavigationAccess(false);
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000962E0 File Offset: 0x000944E0
		private bool IsPointVisibleToPlayer(PiratesCampaignBehavior.PatrolZone zone)
		{
			return MobileParty.MainParty.Position.DistanceSquared(zone.Position) < (MobileParty.MainParty.SeeingRange + zone.Radius) * (MobileParty.MainParty.SeeingRange + zone.Radius);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x0009632C File Offset: 0x0009452C
		private static void CreatePartyTrade(MobileParty banditParty)
		{
			int num = (int)(10f * (float)banditParty.Party.MemberRoster.TotalManCount * (0.5f + 1f * MBRandom.RandomFloat));
			banditParty.InitializePartyTrade(num);
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0009636C File Offset: 0x0009456C
		private void GiveFoodToBanditParty(MobileParty banditParty)
		{
			foreach (ItemObject itemObject in Items.All)
			{
				if (itemObject.IsFood)
				{
					int num = MBRandom.RoundRandomized((float)banditParty.MemberRoster.TotalManCount * (1f / (float)itemObject.Value) * 8f * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat);
					if (num > 0)
					{
						banditParty.ItemRoster.AddToCounts(itemObject, num);
					}
				}
			}
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00096410 File Offset: 0x00094610
		public float GetPatrolRadius(MobileParty mobileParty)
		{
			PiratesCampaignBehavior.PatrolZone patrolZone;
			if (this._assignedZones.TryGetValue(mobileParty, out patrolZone))
			{
				return patrolZone.Radius;
			}
			return 0f;
		}

		// Token: 0x04000B00 RID: 2816
		private const float PirateStartGoldPerBandit = 10f;

		// Token: 0x04000B01 RID: 2817
		private const float PatrollingScore = 5f;

		// Token: 0x04000B02 RID: 2818
		private const float DefaultPatrolRadius = 20f;

		// Token: 0x04000B03 RID: 2819
		private const float WeakPirateRemovalStrengthThreshold = 0.7f;

		// Token: 0x04000B04 RID: 2820
		private Dictionary<Clan, List<PiratesCampaignBehavior.PatrolZone>> _patrolZones = new Dictionary<Clan, List<PiratesCampaignBehavior.PatrolZone>>();

		// Token: 0x04000B05 RID: 2821
		private Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone> _assignedZones = new Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>();

		// Token: 0x02000267 RID: 615
		private class PatrolZone
		{
			// Token: 0x17000414 RID: 1044
			// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000A9227 File Offset: 0x000A7427
			// (set) Token: 0x06001A5C RID: 6748 RVA: 0x000A922F File Offset: 0x000A742F
			public int Density { get; set; }

			// Token: 0x06001A5D RID: 6749 RVA: 0x000A9238 File Offset: 0x000A7438
			public PatrolZone(CampaignVec2 position, float radius)
			{
				this.Position = position;
				this.Radius = radius;
				this.Density = 0;
			}

			// Token: 0x04000FE1 RID: 4065
			[SaveableField(0)]
			public readonly CampaignVec2 Position;

			// Token: 0x04000FE2 RID: 4066
			[SaveableField(1)]
			public readonly float Radius;
		}

		// Token: 0x02000268 RID: 616
		private class PiratesCampaignBehaviorSaveDefiner : SaveableTypeDefiner
		{
			// Token: 0x06001A5E RID: 6750 RVA: 0x000A9255 File Offset: 0x000A7455
			public PiratesCampaignBehaviorSaveDefiner() : base(2277221)
			{
			}

			// Token: 0x06001A5F RID: 6751 RVA: 0x000A9262 File Offset: 0x000A7462
			protected override void DefineClassTypes()
			{
				base.AddClassDefinition(typeof(PiratesCampaignBehavior.PatrolZone), 1, null);
			}

			// Token: 0x06001A60 RID: 6752 RVA: 0x000A9276 File Offset: 0x000A7476
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>));
			}
		}
	}
}
