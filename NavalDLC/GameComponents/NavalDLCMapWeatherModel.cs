using System;
using System.Collections.Generic;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000108 RID: 264
	public class NavalDLCMapWeatherModel : MapWeatherModel
	{
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x00082BE5 File Offset: 0x00080DE5
		public override CampaignTime WeatherUpdateFrequency
		{
			get
			{
				return base.BaseModel.WeatherUpdateFrequency;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00082BF2 File Offset: 0x00080DF2
		public override CampaignTime WeatherUpdatePeriod
		{
			get
			{
				return base.BaseModel.WeatherUpdatePeriod;
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00082C00 File Offset: 0x00080E00
		public override AtmosphereInfo GetAtmosphereModel(CampaignVec2 position)
		{
			AtmosphereInfo atmosphereModel = base.BaseModel.GetAtmosphereModel(position);
			if (!position.IsOnLand)
			{
				atmosphereModel.NauticalInfo.UseSceneWindDirection = 0;
				atmosphereModel.NauticalInfo.CanUseLowAltitudeAtmosphere = 1;
				atmosphereModel.NauticalInfo.IsInsideStorm = (this.IsPositionInsideStormForMission(position) ? 1 : 0);
				float num;
				if (atmosphereModel.NauticalInfo.IsInsideStorm == 1)
				{
					num = (atmosphereModel.NauticalInfo.WindVector.Length - 0.1f) * 0.3333333f / 0.9f + 0.6666667f;
				}
				else
				{
					num = atmosphereModel.NauticalInfo.WindVector.Length * 0.13333336f / 0.39333335f + 0.4f;
				}
				atmosphereModel.NauticalInfo.WindVector = atmosphereModel.NauticalInfo.WindVector.Normalized() * num;
			}
			else
			{
				atmosphereModel.NauticalInfo.WindVector = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(position).Normalized() * 0.26f;
			}
			return atmosphereModel;
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00082D15 File Offset: 0x00080F15
		public override AtmosphereState GetInterpolatedAtmosphereState(CampaignTime timeOfYear, Vec3 pos)
		{
			return base.BaseModel.GetInterpolatedAtmosphereState(timeOfYear, pos);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00082D24 File Offset: 0x00080F24
		public override void GetSeasonTimeFactorOfCampaignTime(CampaignTime ct, out float timeFactorForSnow, out float timeFactorForRain, bool snapCampaignTimeToWeatherPeriod = true)
		{
			base.BaseModel.GetSeasonTimeFactorOfCampaignTime(ct, ref timeFactorForSnow, ref timeFactorForRain, snapCampaignTimeToWeatherPeriod);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00082D38 File Offset: 0x00080F38
		public override void GetSnowAndRainDataForPosition(Vec2 position, CampaignTime ct, out float snowValue, out float rainValue)
		{
			base.BaseModel.GetSnowAndRainDataForPosition(position, ct, ref snowValue, ref rainValue);
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm.CurrentPosition.DistanceSquared(position) < storm.EffectRadius * storm.EffectRadius)
				{
					rainValue = 1f;
					break;
				}
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00082DC8 File Offset: 0x00080FC8
		public override MapWeatherModel.WeatherEventEffectOnTerrain GetWeatherEffectOnTerrainForPosition(Vec2 pos)
		{
			MapWeatherModel.WeatherEventEffectOnTerrain result = base.BaseModel.GetWeatherEffectOnTerrainForPosition(pos);
			using (List<Storm>.Enumerator enumerator = NavalDLCManager.Instance.StormManager.SpawnedStorms.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasWetWeatherEffectAtPosition(pos))
					{
						result = 1;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00082E38 File Offset: 0x00081038
		public override void InitializeCaches()
		{
			base.BaseModel.InitializeCaches();
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00082E48 File Offset: 0x00081048
		public override MapWeatherModel.WeatherEvent GetWeatherEventInPosition(Vec2 pos)
		{
			MapWeatherModel.WeatherEvent weatherEventInPosition = base.BaseModel.GetWeatherEventInPosition(pos);
			if (weatherEventInPosition == null)
			{
				Storm storm = null;
				foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
				{
					if (storm2.IsActive && storm2.CurrentPosition.Distance(pos) < storm2.EffectRadius * 1.25f)
					{
						storm = storm2;
						break;
					}
				}
				if (storm != null)
				{
					return 5;
				}
			}
			return weatherEventInPosition;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00082EE0 File Offset: 0x000810E0
		public override Vec2 GetWindForPosition(CampaignVec2 position)
		{
			Vec2 windAtPosition = NavalDLCManager.Instance.NavalMapSceneWrapper.GetWindAtPosition(position.ToVec2());
			float num = MathF.Clamp(windAtPosition.Length, 0.06666667f, 0.46f);
			windAtPosition.Normalize();
			float normalizedWindStrengthOfStormForPosition = NavalDLCManager.Instance.GameModels.MapStormModel.GetNormalizedWindStrengthOfStormForPosition(position.ToVec2());
			float num2 = 0f;
			if (normalizedWindStrengthOfStormForPosition > 0f)
			{
				num2 = MBMath.Map(normalizedWindStrengthOfStormForPosition, 0f, 1f, 0.1f, 0.6f);
			}
			return windAtPosition * MathF.Clamp(num + num2, 1E-05f, 1f);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00082F80 File Offset: 0x00081180
		public override MapWeatherModel.WeatherEvent UpdateWeatherForPosition(CampaignVec2 position, CampaignTime ct)
		{
			if (!position.IsOnLand)
			{
				return 0;
			}
			return base.BaseModel.UpdateWeatherForPosition(position, ct);
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00082F9C File Offset: 0x0008119C
		private bool IsPositionInsideStormForMission(CampaignVec2 position)
		{
			Storm storm = null;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive && storm2.CurrentPosition.DistanceSquared(position.ToVec2()) < storm2.EffectRadius * storm2.EffectRadius)
				{
					storm = storm2;
					break;
				}
			}
			if (storm != null)
			{
				float num = storm.CurrentPosition.DistanceSquared(position.ToVec2());
				float num2 = storm.EffectRadius * storm.EffectRadius;
				float num3 = num / num2;
				float num4 = 0.64000005f;
				return num3 <= num4;
			}
			return false;
		}

		// Token: 0x040009FB RID: 2555
		private const float MaximumWindSpeed = 30f;

		// Token: 0x040009FC RID: 2556
		private const float MinWindWithStormOnCampaignMap = 0.1f;

		// Token: 0x040009FD RID: 2557
		private const float MaxWindWithStormOnCampaignMap = 1f;

		// Token: 0x040009FE RID: 2558
		private const float MinWindWithoutStormOnCampaignMap = 0.06666667f;

		// Token: 0x040009FF RID: 2559
		private const float MaxWindWithoutStormOnCampaignMap = 0.46f;

		// Token: 0x04000A00 RID: 2560
		private const float MinWindSpeedRatioWithStormOnMission = 0.6666667f;

		// Token: 0x04000A01 RID: 2561
		private const float MaxWindSpeedRatioWithStormOnMission = 1f;

		// Token: 0x04000A02 RID: 2562
		private const float MinWindSpeedRatioWithoutStormOnMission = 0.4f;

		// Token: 0x04000A03 RID: 2563
		private const float MaxWindSpeedRatioWithoutStormOnMission = 0.53333336f;
	}
}
