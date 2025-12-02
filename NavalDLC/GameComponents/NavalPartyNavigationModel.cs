using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012B RID: 299
	public class NavalPartyNavigationModel : PartyNavigationModel
	{
		// Token: 0x0600136E RID: 4974 RVA: 0x0008787F File Offset: 0x00085A7F
		public override float GetEmbarkDisembarkThresholdDistance()
		{
			return 0.5f;
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x00087886 File Offset: 0x00085A86
		private static bool IsTerrainTypeValidForNaval(TerrainType t)
		{
			return t == 8 || t == 10 || t == 11 || t == 18 || t == 19 || t == 23 || t == 24 || t == 25;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x000878B1 File Offset: 0x00085AB1
		public NavalPartyNavigationModel(PartyNavigationModel partyNavigationModel)
		{
			this._baseModel = partyNavigationModel;
			this.InitializeInvalidTypesCache();
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x000878D4 File Offset: 0x00085AD4
		private void InitializeInvalidTypesCache()
		{
			this._invalidTypesIntegerCache.Clear();
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			foreach (object obj in Enum.GetValues(typeof(TerrainType)))
			{
				TerrainType terrainType = (TerrainType)obj;
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, 3))
				{
					list.Add(terrainType);
				}
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, 2))
				{
					list3.Add(terrainType);
				}
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, 1))
				{
					list2.Add(terrainType);
				}
			}
			this._invalidTypesIntegerCache.Add(3, list.ToArray());
			this._invalidTypesIntegerCache.Add(1, list2.ToArray());
			this._invalidTypesIntegerCache.Add(2, list3.ToArray());
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000879C0 File Offset: 0x00085BC0
		public override bool IsTerrainTypeValidForNavigationType(TerrainType terrainType, MobileParty.NavigationType navigationType)
		{
			if (navigationType == 2)
			{
				return NavalPartyNavigationModel.IsTerrainTypeValidForNaval(terrainType);
			}
			if (navigationType == 3)
			{
				return NavalPartyNavigationModel.IsTerrainTypeValidForNaval(terrainType) || this._baseModel.IsTerrainTypeValidForNavigationType(terrainType, navigationType);
			}
			return this._baseModel.IsTerrainTypeValidForNavigationType(terrainType, navigationType);
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000879F6 File Offset: 0x00085BF6
		public override int[] GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType navigationType)
		{
			if (this._invalidTypesIntegerCache.ContainsKey(navigationType))
			{
				return this._invalidTypesIntegerCache[navigationType];
			}
			return new int[0];
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00087A1C File Offset: 0x00085C1C
		public override bool HasNavalNavigationCapability(MobileParty mobileParty)
		{
			if (mobileParty.Ships.Count > 0)
			{
				return true;
			}
			if (mobileParty.IsMainParty)
			{
				return false;
			}
			if (mobileParty.AttachedTo != null && mobileParty.AttachedTo.HasNavalNavigationCapability)
			{
				return true;
			}
			if (mobileParty.AttachedParties.Count > 0)
			{
				return mobileParty.AttachedParties.Any((MobileParty x) => x.Ships.Count > 0);
			}
			return false;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00087A94 File Offset: 0x00085C94
		public override bool CanPlayerNavigateToPosition(CampaignVec2 vec2, out MobileParty.NavigationType navigationType)
		{
			navigationType = 0;
			if (!vec2.Face.IsValid())
			{
				return false;
			}
			if (!MobileParty.MainParty.IsCurrentlyAtSea && NavigationHelper.IsPositionValidForNavigationType(vec2, 2))
			{
				return false;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				if (MobileParty.MainParty.HasNavalNavigationCapability && NavigationHelper.IsPositionValidForNavigationType(vec2, 2))
				{
					navigationType = 2;
				}
				else
				{
					navigationType = MobileParty.MainParty.NavigationCapability;
				}
			}
			else
			{
				navigationType = 1;
			}
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationType);
			float num;
			return !invalidTerrainTypesForNavigationType.Contains(vec2.Face.FaceGroupIndex) && ((!vec2.IsOnLand && MobileParty.MainParty.IsCurrentlyAtSea) || Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(MobileParty.MainParty.CurrentNavigationFace, vec2.Face, MobileParty.MainParty.Position.ToVec2(), vec2.ToVec2(), 0.3f, (float)Campaign.PathFindingMaxCostLimit, ref num, invalidTerrainTypesForNavigationType, MobileParty.MainParty.GetRegionSwitchCostFromLandToSea(), MobileParty.MainParty.GetRegionSwitchCostFromSeaToLand()));
		}

		// Token: 0x04000A27 RID: 2599
		private readonly Dictionary<MobileParty.NavigationType, int[]> _invalidTypesIntegerCache = new Dictionary<MobileParty.NavigationType, int[]>();

		// Token: 0x04000A28 RID: 2600
		private readonly PartyNavigationModel _baseModel;
	}
}
