using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000106 RID: 262
	public class NavalDLCMapDistanceModel : MapDistanceModel
	{
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00082165 File Offset: 0x00080365
		public override int RegionSwitchCostFromLandToSea
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x00082169 File Offset: 0x00080369
		public override int RegionSwitchCostFromSeaToLand
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x0008216D File Offset: 0x0008036D
		public override float MaximumSpawnDistanceForCompanionsAfterDisband
		{
			get
			{
				return 150f;
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00082187 File Offset: 0x00080387
		public override void RegisterDistanceCache(MobileParty.NavigationType navigationCapability, MapDistanceModel.INavigationCache cacheToRegister)
		{
			this._navigationCaches[navigationCapability] = cacheToRegister;
			cacheToRegister.FinalizeInitialization();
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0008219C File Offset: 0x0008039C
		public override float GetMaximumDistanceBetweenTwoConnectedSettlements(MobileParty.NavigationType navigationCapabilities)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (this._navigationCaches.TryGetValue(navigationCapabilities, out navigationCache))
			{
				return navigationCache.MaximumDistanceBetweenTwoConnectedSettlements;
			}
			return 0f;
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x000821C8 File Offset: 0x000803C8
		public override float GetLandRatioOfPathBetweenSettlements(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (this._navigationCaches.TryGetValue(3, out navigationCache))
			{
				float result;
				navigationCache.GetSettlementToSettlementDistanceWithLandRatio(fromSettlement, isFromPort, toSettlement, isTargetingPort, ref result);
				return result;
			}
			return 1f;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000821FC File Offset: 0x000803FC
		public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort = false, bool isTargetingPort = false, MobileParty.NavigationType navigationCapability = 3)
		{
			float num;
			return this.GetDistance(fromSettlement, toSettlement, isFromPort, isTargetingPort, navigationCapability, ref num);
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00082218 File Offset: 0x00080418
		public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort, MobileParty.NavigationType navigationCapability, out float landRatio)
		{
			float result = float.MaxValue;
			landRatio = -1f;
			if (fromSettlement != null && toSettlement != null)
			{
				if (fromSettlement != toSettlement)
				{
					return this._navigationCaches[navigationCapability].GetSettlementToSettlementDistanceWithLandRatio(fromSettlement, isFromPort, toSettlement, isTargetingPort, ref landRatio);
				}
				result = ((isFromPort == isTargetingPort) ? 0f : ((float)(isFromPort ? this.RegionSwitchCostFromSeaToLand : this.RegionSwitchCostFromLandToSea)));
				landRatio = ((navigationCapability == 3) ? 0.5f : ((navigationCapability == 1) ? 1f : ((navigationCapability == 2) ? 0f : -1f)));
			}
			return result;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000822A8 File Offset: 0x000804A8
		public override float GetDistance(MobileParty fromMobileParty, Settlement toSettlement, bool isTargetingPort, MobileParty.NavigationType customCapability, out float estimatedLandRatio)
		{
			float num = 100000000f;
			estimatedLandRatio = -1f;
			int faceIndex = fromMobileParty.CurrentNavigationFace.FaceIndex;
			int faceIndex2;
			if (!isTargetingPort)
			{
				CampaignVec2 campaignVec = toSettlement.GatePosition;
				faceIndex2 = campaignVec.Face.FaceIndex;
			}
			else
			{
				CampaignVec2 campaignVec = toSettlement.PortPosition;
				faceIndex2 = campaignVec.Face.FaceIndex;
			}
			if (faceIndex == faceIndex2)
			{
				PartyNavigationModel partyNavigationModel = Campaign.Current.Models.PartyNavigationModel;
				IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
				CampaignVec2 campaignVec = fromMobileParty.Position;
				if (partyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(campaignVec.Face), customCapability))
				{
					campaignVec = fromMobileParty.Position;
					num = campaignVec.Distance(isTargetingPort ? toSettlement.PortPosition : toSettlement.GatePosition);
					estimatedLandRatio = ((customCapability == 1) ? 1f : ((customCapability == 2) ? 0f : 0.5f));
				}
			}
			else if (customCapability == 1 && (fromMobileParty.IsCurrentlyAtSea || isTargetingPort))
			{
				num = 100000000f;
			}
			else if (customCapability == 2 && (!fromMobileParty.IsCurrentlyAtSea || !isTargetingPort))
			{
				num = 100000000f;
			}
			else
			{
				ValueTuple<Settlement, bool> closestEntranceToFace = Campaign.Current.Models.MapDistanceModel.GetClosestEntranceToFace(fromMobileParty.CurrentNavigationFace, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				if (item != null)
				{
					bool item2 = closestEntranceToFace.Item2;
					CampaignVec2 campaignVec2 = item2 ? item.PortPosition : item.GatePosition;
					CampaignVec2 campaignVec3 = isTargetingPort ? toSettlement.PortPosition : toSettlement.GatePosition;
					CampaignVec2 campaignVec = fromMobileParty.Position;
					num = campaignVec.Distance(campaignVec3) - campaignVec2.Distance(campaignVec3) + Campaign.Current.Models.MapDistanceModel.GetDistance(item, toSettlement, item2, isTargetingPort, customCapability);
					if (item != toSettlement && customCapability == 3)
					{
						bool flag = item.HasPort && fromMobileParty.HasNavalNavigationCapability;
						bool flag2 = toSettlement.HasPort && fromMobileParty.HasNavalNavigationCapability;
						estimatedLandRatio = this.GetLandRatioOfPathBetweenSettlements(item, toSettlement, flag, flag2);
					}
					else
					{
						estimatedLandRatio = ((customCapability == 3) ? 0.5f : ((customCapability == 1) ? 1f : ((customCapability == 2) ? 0f : -1f)));
					}
					if (customCapability == 3)
					{
						num += Campaign.Current.Models.MapDistanceModel.GetTransitionCostAdjustment(item, item2, toSettlement, isTargetingPort, fromMobileParty.IsCurrentlyAtSea, isTargetingPort);
						if (fromMobileParty.IsCurrentlyAtSea == isTargetingPort)
						{
							float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(fromMobileParty, toSettlement, isTargetingPort, fromMobileParty.IsCurrentlyAtSea ? 2 : 1, ref estimatedLandRatio);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, float.MaxValue);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0008251C File Offset: 0x0008071C
		public override float GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty, MobileParty.NavigationType customCapability, out float landRatio)
		{
			float result;
			Campaign.Current.Models.MapDistanceModel.GetDistance(fromMobileParty, toMobileParty, customCapability, 100000000f, ref result, ref landRatio);
			return result;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0008254C File Offset: 0x0008074C
		public override bool GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty, MobileParty.NavigationType customCapability, float maxDistance, out float distance, out float landRatio)
		{
			landRatio = ((customCapability == 1) ? 1f : ((customCapability == 2) ? 0f : -0.5f));
			distance = float.MaxValue;
			if (fromMobileParty.CurrentNavigationFace.FaceIndex == toMobileParty.CurrentNavigationFace.FaceIndex)
			{
				if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(fromMobileParty.Position.Face), customCapability))
				{
					distance = fromMobileParty.Position.Distance(toMobileParty.Position);
				}
			}
			else if (customCapability == 1 && (fromMobileParty.IsCurrentlyAtSea || toMobileParty.IsCurrentlyAtSea))
			{
				distance = float.MaxValue;
			}
			else if (customCapability == 2 && (!fromMobileParty.IsCurrentlyAtSea || !toMobileParty.IsCurrentlyAtSea))
			{
				distance = float.MaxValue;
			}
			else
			{
				distance = fromMobileParty.Position.Distance(toMobileParty.Position);
			}
			distance = MBMath.ClampFloat(distance, 0f, float.MaxValue);
			return distance <= maxDistance;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00082658 File Offset: 0x00080858
		public override float GetDistance(MobileParty fromMobileParty, in CampaignVec2 toPoint, MobileParty.NavigationType customCapability, out float landRatio)
		{
			float num = float.MaxValue;
			landRatio = -1f;
			CampaignVec2 campaignVec = toPoint;
			PathFaceRecord face = campaignVec.Face;
			if (fromMobileParty.CurrentNavigationFace.FaceIndex == face.FaceIndex)
			{
				if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(fromMobileParty.Position.Face), customCapability))
				{
					num = fromMobileParty.Position.Distance(toPoint);
					landRatio = ((customCapability == 1) ? 1f : ((customCapability == 2) ? 0f : -0.5f));
				}
			}
			else
			{
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel.GetClosestEntranceToFace(fromMobileParty.CurrentNavigationFace, customCapability);
				ValueTuple<Settlement, bool> closestEntranceToFace2 = mapDistanceModel.GetClosestEntranceToFace(face, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				Settlement item2 = closestEntranceToFace2.Item1;
				if (item != null && item2 != null)
				{
					bool flag = NavigationHelper.IsPositionValidForNavigationType(toPoint, 2);
					bool item3 = closestEntranceToFace.Item2;
					bool item4 = closestEntranceToFace2.Item2;
					CampaignVec2 campaignVec2 = item3 ? item.PortPosition : item.GatePosition;
					CampaignVec2 campaignVec3 = item4 ? item2.PortPosition : item2.GatePosition;
					num = fromMobileParty.Position.Distance(toPoint) - campaignVec2.Distance(campaignVec3) + this.GetDistance(item, item2, item3, item4, customCapability);
					if (customCapability == 3)
					{
						num += mapDistanceModel.GetTransitionCostAdjustment(item, item3, item2, item4, fromMobileParty.IsCurrentlyAtSea, flag);
						if (fromMobileParty.IsCurrentlyAtSea == flag)
						{
							float distance = mapDistanceModel.GetDistance(fromMobileParty, ref toPoint, fromMobileParty.IsCurrentlyAtSea ? 2 : 1, ref landRatio);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, float.MaxValue);
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00082820 File Offset: 0x00080A20
		public override float GetDistance(Settlement fromSettlement, in CampaignVec2 toPoint, bool isFromPort, MobileParty.NavigationType customCapability)
		{
			float num = float.MaxValue;
			CampaignVec2 campaignVec = isFromPort ? fromSettlement.PortPosition : fromSettlement.GatePosition;
			CampaignVec2 campaignVec2 = toPoint;
			PathFaceRecord face = campaignVec2.Face;
			PathFaceRecord face2 = campaignVec.Face;
			if (face2.FaceIndex == face.FaceIndex)
			{
				if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(face2), customCapability))
				{
					num = campaignVec.Distance(toPoint);
				}
			}
			else
			{
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel.GetClosestEntranceToFace(face, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				if (item != null)
				{
					bool flag = NavigationHelper.IsPositionValidForNavigationType(toPoint, 2);
					bool item2 = closestEntranceToFace.Item2;
					CampaignVec2 campaignVec3 = isFromPort ? fromSettlement.PortPosition : fromSettlement.GatePosition;
					CampaignVec2 campaignVec4 = item2 ? item.PortPosition : item.GatePosition;
					num = campaignVec3.Distance(toPoint) - campaignVec3.Distance(campaignVec4) + mapDistanceModel.GetDistance(fromSettlement, item, isFromPort, item2, customCapability);
					if (customCapability == 3)
					{
						num += mapDistanceModel.GetTransitionCostAdjustment(fromSettlement, isFromPort, item, item2, isFromPort, flag);
						if (isFromPort == flag)
						{
							float distance = mapDistanceModel.GetDistance(fromSettlement, ref toPoint, isFromPort, isFromPort ? 2 : 1);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, 100000000f);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00082988 File Offset: 0x00080B88
		public override bool PathExistBetweenPoints(in CampaignVec2 fromPoint, in CampaignVec2 toPoint, MobileParty.NavigationType navigationType)
		{
			MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
			CampaignVec2 campaignVec = fromPoint;
			ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel.GetClosestEntranceToFace(campaignVec.Face, navigationType);
			MapDistanceModel mapDistanceModel2 = Campaign.Current.Models.MapDistanceModel;
			campaignVec = toPoint;
			ValueTuple<Settlement, bool> closestEntranceToFace2 = mapDistanceModel2.GetClosestEntranceToFace(campaignVec.Face, navigationType);
			return closestEntranceToFace.Item1 != null && closestEntranceToFace2.Item1 != null && Campaign.Current.Models.MapDistanceModel.GetDistance(closestEntranceToFace.Item1, closestEntranceToFace2.Item1, closestEntranceToFace.Item2, closestEntranceToFace2.Item2, navigationType) < float.MaxValue;
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00082A24 File Offset: 0x00080C24
		public override ValueTuple<Settlement, bool> GetClosestEntranceToFace(PathFaceRecord face, MobileParty.NavigationType navigationCapabilities)
		{
			bool item;
			return new ValueTuple<Settlement, bool>(this._navigationCaches[navigationCapabilities].GetClosestSettlementToFaceIndex(face.FaceIndex, ref item), item);
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00082A50 File Offset: 0x00080C50
		public override MBReadOnlyList<Settlement> GetNeighborsOfFortification(Town town, MobileParty.NavigationType navigationCapabilities)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (!this._navigationCaches.TryGetValue(navigationCapabilities, out navigationCache))
			{
				Debug.FailedAssert("cache not found", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCMapDistanceModel.cs", "GetNeighborsOfFortification", 370);
				return new MBReadOnlyList<Settlement>();
			}
			return navigationCache.GetNeighbors(town.Settlement);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00082A98 File Offset: 0x00080C98
		public override float GetTransitionCostAdjustment(Settlement settlement1, bool isFromPort, Settlement settlement2, bool isTargetingPort, bool fromIsCurrentlyAtSea, bool toIsCurrentlyAtSea)
		{
			float num = 0f;
			if (isFromPort != fromIsCurrentlyAtSea)
			{
				num -= (float)(isFromPort ? this.RegionSwitchCostFromSeaToLand : this.RegionSwitchCostFromLandToSea);
			}
			if (isTargetingPort != toIsCurrentlyAtSea)
			{
				num -= (float)(isTargetingPort ? this.RegionSwitchCostFromLandToSea : this.RegionSwitchCostFromSeaToLand);
			}
			if (isFromPort == isTargetingPort && Campaign.Current.Models.MapDistanceModel.GetDistance(settlement1, settlement2, isFromPort, isTargetingPort, isFromPort ? 2 : 1) < Campaign.MapDiagonalSquared)
			{
				num *= -1f;
			}
			return num;
		}

		// Token: 0x040009FA RID: 2554
		private Dictionary<MobileParty.NavigationType, MapDistanceModel.INavigationCache> _navigationCaches = new Dictionary<MobileParty.NavigationType, MapDistanceModel.INavigationCache>();
	}
}
