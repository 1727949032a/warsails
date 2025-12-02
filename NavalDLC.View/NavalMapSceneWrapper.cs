using System;
using System.Collections.Generic;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View
{
	// Token: 0x02000008 RID: 8
	public class NavalMapSceneWrapper : INavalMapSceneWrapper
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000033FA File Offset: 0x000015FA
		private float MaxDistanceBetweenDropOffLocationAndFishingZone
		{
			get
			{
				return Campaign.Current.EstimatedAverageVillagerPartyNavalSpeed * (float)CampaignTime.HoursInDay;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000340D File Offset: 0x0000160D
		private float MaxDistanceBetweenDropOffLocationAndVillage
		{
			get
			{
				return Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(2) * 1.5f;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003420 File Offset: 0x00001620
		public NavalMapSceneWrapper()
		{
			this._mapScene = (MapScene)Campaign.Current.MapSceneWrapper;
			this.InitializeSpawnPoints();
			this.InitializeDropOffLocations();
			this.InitializeMapWaterWake();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003470 File Offset: 0x00001670
		public void Tick(float dt)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003474 File Offset: 0x00001674
		private void InitializeSpawnPoints()
		{
			List<GameEntity> list = new List<GameEntity>();
			this._mapScene.Scene.GetAllEntitiesWithScriptComponent<PirateSpawnPoint>(ref list);
			for (int i = 0; i < list.Count; i++)
			{
				PirateSpawnPoint firstScriptOfType = list[i].GetFirstScriptOfType<PirateSpawnPoint>();
				string clanStringId = firstScriptOfType.ClanStringId;
				List<ValueTuple<CampaignVec2, float>> list2;
				if (!this._spawnPoints.TryGetValue(clanStringId, out list2))
				{
					this._spawnPoints[clanStringId] = new List<ValueTuple<CampaignVec2, float>>();
				}
				CampaignVec2 item;
				item..ctor(firstScriptOfType.GetPosition(), false);
				this._spawnPoints[clanStringId].Add(new ValueTuple<CampaignVec2, float>(item, firstScriptOfType.Radius));
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000350C File Offset: 0x0000170C
		public List<ValueTuple<CampaignVec2, float>> GetSpawnPoints(string stringId)
		{
			List<ValueTuple<CampaignVec2, float>> result;
			if (this._spawnPoints.TryGetValue(stringId, out result))
			{
				return result;
			}
			return new List<ValueTuple<CampaignVec2, float>>();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003530 File Offset: 0x00001730
		private List<ValueTuple<CampaignVec2, float>> GetSpawnPoints()
		{
			List<ValueTuple<CampaignVec2, float>> list = new List<ValueTuple<CampaignVec2, float>>();
			foreach (KeyValuePair<string, List<ValueTuple<CampaignVec2, float>>> keyValuePair in this._spawnPoints)
			{
				list.AddRange(keyValuePair.Value);
			}
			return list;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003590 File Offset: 0x00001790
		private void InitializeDropOffLocations()
		{
			MBList<int> mblist = Extensions.ToMBList<int>(Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(3));
			mblist.Add(11);
			mblist.Add(22);
			mblist.Add(25);
			int[] array = mblist.ToArray();
			float embarkDisembarkThresholdDistance = Campaign.Current.Models.PartyNavigationModel.GetEmbarkDisembarkThresholdDistance();
			int num = (int)(Campaign.MapDiagonal * 0.5f);
			this.GetSpawnPoints();
			float embarkDisembarkThresholdDistance2 = Campaign.Current.Models.PartyNavigationModel.GetEmbarkDisembarkThresholdDistance();
			foreach (Settlement settlement in Settlement.All)
			{
				if (settlement.IsVillage)
				{
					Village village = settlement.Village;
					if (village.VillageType == DefaultVillageTypes.Fisherman)
					{
						Debug.Print(string.Format("Initializing fishing points for: {0}", village.Name), 0, 12, 17592186044416UL);
						CampaignVec2 position = village.Settlement.Position;
						CampaignVec2 nearestFaceCenterForPositionWithPath = this._mapScene.GetNearestFaceCenterForPositionWithPath(village.Settlement.Position.Face, false, Campaign.MapDiagonal / 2f, array);
						NavigationPath navigationPath = new NavigationPath();
						if (this._mapScene.GetPathBetweenAIFaces(position.Face, nearestFaceCenterForPositionWithPath.Face, position.ToVec2(), nearestFaceCenterForPositionWithPath.ToVec2(), embarkDisembarkThresholdDistance, navigationPath, array, 2f, 0, num))
						{
							float num2 = 0f;
							bool flag = false;
							for (int i = 0; i < navigationPath.Size; i++)
							{
								if (flag)
								{
									break;
								}
								Vec2 vec = navigationPath.PathPoints[i];
								if (!vec.IsValid || !vec.IsNonZero())
								{
									break;
								}
								CampaignVec2 campaignVec;
								campaignVec..ctor(vec, false);
								if (campaignVec.IsValid())
								{
									TerrainType terrainTypeAtPosition = this._mapScene.GetTerrainTypeAtPosition(ref campaignVec);
									if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(terrainTypeAtPosition, 2))
									{
										Vec2 vec2 = position.ToVec2();
										if (i > 0)
										{
											vec2 = navigationPath.PathPoints[i - 1];
										}
										float num3 = embarkDisembarkThresholdDistance2;
										Vec2 vec3 = vec - vec2;
										if (num2 + vec3.Length > this.MaxDistanceBetweenDropOffLocationAndVillage)
										{
											vec3 *= (this.MaxDistanceBetweenDropOffLocationAndVillage - num2) / vec3.Length;
										}
										int num4 = MathF.Ceiling(vec3.Length / num3);
										num3 = vec3.Length / (float)num4;
										vec3.Normalize();
										int num5 = 1;
										while (num5 <= num4 && !flag)
										{
											Vec2 vec4 = vec2 + vec3 * (float)num5 * num3;
											CampaignVec2 value;
											value..ctor(vec4, false);
											if (value.IsValid())
											{
												flag = true;
												this._dropOffPositions[village] = value;
											}
											num5++;
										}
									}
								}
								if (!flag)
								{
									if (i > 0)
									{
										num2 += vec.Distance(navigationPath.PathPoints[i - 1]);
									}
									else
									{
										num2 = position.ToVec2().Distance(navigationPath.PathPoints[0]);
									}
									if (num2 >= this.MaxDistanceBetweenDropOffLocationAndVillage)
									{
										Debug.Print(string.Format("Closest distance between {0} and its drop off is too far", village.Name), 0, 12, 17592186044416UL);
										break;
									}
								}
							}
						}
						else
						{
							Debug.FailedAssert("Path cannot be found to closest valid point for fishing village drop of point", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\NavalMapSceneWrapper.cs", "InitializeDropOffLocations", 195);
						}
					}
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003924 File Offset: 0x00001B24
		public CampaignVec2 GetDropOffLocation(Village village)
		{
			CampaignVec2 result;
			if (this._dropOffPositions.TryGetValue(village, out result))
			{
				return result;
			}
			return CampaignVec2.Invalid;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003948 File Offset: 0x00001B48
		public Dictionary<Village, CampaignVec2> GetAllDropOffLocations()
		{
			return this._dropOffPositions;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003950 File Offset: 0x00001B50
		public Vec2 GetWindAtPosition(Vec2 position)
		{
			return this._mapScene.GetWindAtPosition(position);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000395E File Offset: 0x00001B5E
		private void InitializeMapWaterWake()
		{
			this._mapScene.SetupWaterWake(128f, 8f);
		}

		// Token: 0x04000017 RID: 23
		private MapScene _mapScene;

		// Token: 0x04000018 RID: 24
		private Dictionary<string, List<ValueTuple<CampaignVec2, float>>> _spawnPoints = new Dictionary<string, List<ValueTuple<CampaignVec2, float>>>();

		// Token: 0x04000019 RID: 25
		private Dictionary<Village, CampaignVec2> _dropOffPositions = new Dictionary<Village, CampaignVec2>();
	}
}
