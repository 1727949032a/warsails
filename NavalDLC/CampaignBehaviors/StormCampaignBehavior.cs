using System;
using System.Collections.Generic;
using System.Diagnostics;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000160 RID: 352
	public class StormCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060016A2 RID: 5794 RVA: 0x0009C8BD File Offset: 0x0009AABD
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunchedEvent));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0009C8F0 File Offset: 0x0009AAF0
		private void HourlyTick()
		{
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm.IsActive)
				{
					if (MBRandom.RandomFloat < 0.5f)
					{
						storm.ChangeMoveDirection();
					}
					float hourlyIntensityChangeForStorm = NavalDLCManager.Instance.GameModels.MapStormModel.GetHourlyIntensityChangeForStorm(storm);
					storm.Intensity += hourlyIntensityChangeForStorm;
					this.DamageNearbyParties(storm);
				}
			}
			this.TrySpawningNewStorm();
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0009C990 File Offset: 0x0009AB90
		private void DamageNearbyParties(Storm spawnedStorm)
		{
			LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(spawnedStorm.CurrentPosition, spawnedStorm.EffectRadius);
			for (MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty != null; mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData))
			{
				if (mobileParty.AttachedTo == null)
				{
					this.TryDamagingParty(mobileParty, spawnedStorm);
				}
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0009C9D4 File Offset: 0x0009ABD4
		private void TryDamagingParty(MobileParty mobileParty, Storm affectingStorm)
		{
			if (NavalDLCManager.Instance.GameModels.MapStormModel.CanPartyGetDamagedByStorm(mobileParty))
			{
				for (int i = mobileParty.Ships.Count - 1; i >= 0; i--)
				{
					Ship ship = mobileParty.Ships[i];
					float positionDamageForStorm = NavalDLCManager.Instance.GameModels.MapStormModel.GetPositionDamageForStorm(affectingStorm, mobileParty.Position.ToVec2(), ship);
					float num;
					ship.OnShipDamaged(positionDamageForStorm, null, ref num);
					bool debugVisualsEnabled = NavalDLCManager.Instance.StormManager.DebugVisualsEnabled;
				}
			}
			foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
			{
				this.TryDamagingParty(mobileParty2, affectingStorm);
			}
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0009CAA8 File Offset: 0x0009ACA8
		private void TrySpawningNewStorm()
		{
			foreach (int index in this._weatherNodePositionsShuffledIndices)
			{
				Vec2 vec = this._allOpenSeaWeatherNodePositions[index];
				int count = NavalDLCManager.Instance.StormManager.SpawnedStorms.Count;
				if (NavalDLCManager.Instance.GameModels.MapStormModel.GetHourlyStormSpawnChanceForPosition(vec) > MBRandom.RandomFloat && count < NavalDLCManager.Instance.GameModels.MapStormModel.MaximumNumberOfStorms)
				{
					bool flag = false;
					using (List<Storm>.Enumerator enumerator = NavalDLCManager.Instance.StormManager.SpawnedStorms.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.CurrentPosition.DistanceSquared(vec) < this._spawnDistanceSquaredThreshold)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						NavalDLCManager.Instance.StormManager.CreateStormAtPosition(vec);
					}
				}
			}
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0009CBAC File Offset: 0x0009ADAC
		private void CreateAndShuffleWeatherNodeDataIndicesDeterministic()
		{
			int count = this._allOpenSeaWeatherNodePositions.Count;
			this._weatherNodePositionsShuffledIndices = new int[count];
			for (int i = 0; i < count; i++)
			{
				this._weatherNodePositionsShuffledIndices[i] = i;
			}
			MBFastRandom mbfastRandom = new MBFastRandom((uint)Extensions.GetDeterministicHashCode(Campaign.Current.UniqueGameId));
			for (int j = 0; j < 20; j++)
			{
				for (int k = 0; k < count; k++)
				{
					int num = mbfastRandom.Next(count);
					int num2 = this._weatherNodePositionsShuffledIndices[k];
					this._weatherNodePositionsShuffledIndices[k] = this._weatherNodePositionsShuffledIndices[num];
					this._weatherNodePositionsShuffledIndices[num] = num2;
				}
			}
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0009CC49 File Offset: 0x0009AE49
		private void OnSessionLaunchedEvent(CampaignGameStarter obj)
		{
			this._spawnDistanceSquaredThreshold = NavalDLCManager.Instance.GameModels.MapStormModel.GetStormSpawnDistanceSquaredThresholdWithOtherStorms();
			this.InitializeStormNodes();
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0009CC6C File Offset: 0x0009AE6C
		private void InitializeStormNodes()
		{
			this._allOpenSeaWeatherNodePositions = new List<Vec2>();
			Vec2 terrainSize = Campaign.Current.MapSceneWrapper.GetTerrainSize();
			int defaultWeatherNodeDimension = Campaign.Current.DefaultWeatherNodeDimension;
			int num = defaultWeatherNodeDimension;
			int num2 = defaultWeatherNodeDimension;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					float num3 = (float)i / (float)defaultWeatherNodeDimension * terrainSize.X;
					float num4 = (float)j / (float)defaultWeatherNodeDimension * terrainSize.Y;
					Vec2 vec;
					vec..ctor(num3, num4);
					IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
					CampaignVec2 campaignVec = new CampaignVec2(vec, false);
					if (mapSceneWrapper.GetFaceIndex(ref campaignVec).IsValid())
					{
						IMapScene mapSceneWrapper2 = Campaign.Current.MapSceneWrapper;
						campaignVec = new CampaignVec2(vec, false);
						if (mapSceneWrapper2.GetTerrainTypeAtPosition(ref campaignVec) == 19)
						{
							this._allOpenSeaWeatherNodePositions.Add(vec);
						}
					}
				}
			}
			this.CreateAndShuffleWeatherNodeDataIndicesDeterministic();
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0009CD52 File Offset: 0x0009AF52
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0009CD54 File Offset: 0x0009AF54
		[Conditional("DEBUG")]
		private void MainPartyStormDamageDebugVisualTick(Storm storm, MobileParty nearbyParty, Ship ship, float damage)
		{
			if (nearbyParty.IsMainParty)
			{
				MobileParty mainParty = MobileParty.MainParty;
				float maximumWeatherStrengthAtEye = NavalDLCManager.Instance.GameModels.MapStormModel.GetMaximumWeatherStrengthAtEye(storm);
				float num = storm.CurrentPosition.Distance(mainParty.Position.ToVec2());
				float minimumWeatherStrengthInsideStorm = NavalDLCManager.Instance.GameModels.MapStormModel.MinimumWeatherStrengthInsideStorm;
				if (num >= storm.EyeRadius && num + storm.EyeRadius < storm.EffectRadius)
				{
					MBMath.Map(num, 0f, storm.EffectRadius, maximumWeatherStrengthAtEye, NavalDLCManager.Instance.GameModels.MapStormModel.MinimumWeatherStrengthInsideStorm);
				}
				Campaign.Current.Models.CampaignShipParametersModel.GetShipSizeWeatherFactor(ship.ShipHull);
			}
		}

		// Token: 0x04000B1A RID: 2842
		private List<Vec2> _allOpenSeaWeatherNodePositions;

		// Token: 0x04000B1B RID: 2843
		private float _spawnDistanceSquaredThreshold;

		// Token: 0x04000B1C RID: 2844
		private int[] _weatherNodePositionsShuffledIndices;
	}
}
