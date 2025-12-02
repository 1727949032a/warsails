using System;
using NavalDLC.ComponentInterfaces;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000122 RID: 290
	public class NavalDLCStormModel : MapStormModel
	{
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0008648C File Offset: 0x0008468C
		public override float MinimumWeatherStrengthInsideStorm
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00086493 File Offset: 0x00084693
		public override int MaximumNumberOfStorms
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x00086498 File Offset: 0x00084698
		public override float GetPositionDamageForStorm(Storm storm, Vec2 shipPosition, Ship ship)
		{
			float maximumWeatherStrengthAtEye = NavalDLCManager.Instance.GameModels.MapStormModel.GetMaximumWeatherStrengthAtEye(storm);
			float num = storm.CurrentPosition.Distance(shipPosition);
			float num2 = this.MinimumWeatherStrengthInsideStorm;
			if (num < storm.EyeRadius)
			{
				num2 = maximumWeatherStrengthAtEye;
			}
			else
			{
				num2 = ((num + storm.EyeRadius < storm.EffectRadius) ? MBMath.Map(num, 0f, storm.EffectRadius, maximumWeatherStrengthAtEye, this.MinimumWeatherStrengthInsideStorm) : 0f);
			}
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			CampaignVec2 campaignVec = new CampaignVec2(shipPosition, false);
			PathFaceRecord faceIndex = mapSceneWrapper.GetFaceIndex(ref campaignVec);
			Campaign.Current.MapSceneWrapper.GetFaceTerrainType(faceIndex);
			float num3 = 0f;
			int seaWorthiness = ship.SeaWorthiness;
			if ((float)seaWorthiness / 2f <= num2 * 10f)
			{
				num3 = Campaign.Current.Models.CampaignShipParametersModel.GetShipSizeWeatherFactor(ship.ShipHull) * (num2 - (float)seaWorthiness / 400f) * ((100f - (float)seaWorthiness) / 100f);
				float num4 = 10000f;
				float num5 = 1f;
				num3 = MBMath.ClampFloat(num3, num5, num4);
			}
			return num3;
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000865B4 File Offset: 0x000847B4
		public override float GetHourlyIntensityChangeForStorm(Storm storm)
		{
			CampaignVec2 campaignVec;
			campaignVec..ctor(storm.CurrentPosition, false);
			if (!Campaign.Current.MapSceneWrapper.GetFaceIndex(ref campaignVec).IsValid())
			{
				return -0.05f;
			}
			if (NavalDLCManager.Instance.NavalMapSceneWrapper.GetWindAtPosition(campaignVec.ToVec2()).Length >= 0.15f)
			{
				return 0.01f;
			}
			return -0.01f;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x00086620 File Offset: 0x00084820
		public override float GetMaximumWeatherStrengthAtEye(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 3f;
			case Storm.StormTypes.ThunderStorm:
				return 6f;
			case Storm.StormTypes.Hurricane:
				return 10f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0008665F File Offset: 0x0008485F
		public override void GetStormLifeSpan(out CampaignTime minimumDuration, out CampaignTime maximumDuration)
		{
			minimumDuration = CampaignTime.Days(10f);
			maximumDuration = minimumDuration + CampaignTime.Days(11f);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0008668C File Offset: 0x0008488C
		public override float GetHourlyStormSpawnChanceForPosition(Vec2 position)
		{
			return 0.0025f;
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00086694 File Offset: 0x00084894
		public override Storm.StormTypes GetSpawnedStormTypeForPosition(Vec2 position)
		{
			float num;
			float num2;
			Campaign.Current.Models.MapWeatherModel.GetSnowAndRainDataForPosition(position, CampaignTime.Now, ref num, ref num2);
			if (num2 <= 0.2f)
			{
				return Storm.StormTypes.Storm;
			}
			if (num2 <= 0.6f)
			{
				return Storm.StormTypes.ThunderStorm;
			}
			return Storm.StormTypes.Hurricane;
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x000866D4 File Offset: 0x000848D4
		public override bool CanPartyGetDamagedByStorm(MobileParty mobileParty)
		{
			return mobileParty.CurrentSettlement == null && mobileParty.IsCurrentlyAtSea && mobileParty.MapEvent == null;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x000866F4 File Offset: 0x000848F4
		public override float GetEffectRadiusOfStorm(Storm storm)
		{
			float num = 0f;
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				num = 20f;
				break;
			case Storm.StormTypes.ThunderStorm:
				num = 30f;
				break;
			case Storm.StormTypes.Hurricane:
				num = 40f;
				break;
			}
			float num2 = MBMath.Map(storm.Intensity, 0f, 1f, -0.2f, 0.2f);
			return num + num * num2;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x00086760 File Offset: 0x00084960
		public override float GetEyeRadiusOfStorm(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 0f;
			case Storm.StormTypes.ThunderStorm:
				return 0f;
			case Storm.StormTypes.Hurricane:
				return storm.EffectRadius * 0.2f;
			default:
				return 0f;
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x000867A8 File Offset: 0x000849A8
		public override float GetSpeedOfStorm(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 3f;
			case Storm.StormTypes.ThunderStorm:
				return 2f;
			case Storm.StormTypes.Hurricane:
				return 1f;
			default:
				return 0f;
			}
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x000867E7 File Offset: 0x000849E7
		public override CampaignTime GetDevelopingStateDurationOfStorm(Storm storm)
		{
			return CampaignTime.Hours(8f);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x000867F3 File Offset: 0x000849F3
		public override CampaignTime GetFinalizingStateDurationOfStorm(Storm storm)
		{
			return CampaignTime.Hours(8f);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x000867FF File Offset: 0x000849FF
		public override float GetStormSpawnDistanceSquaredThresholdWithOtherStorms()
		{
			return 40000f;
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00086808 File Offset: 0x00084A08
		public override float GetNormalizedWindStrengthOfStormForPosition(Vec2 position)
		{
			Storm storm = null;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive && storm2.CurrentPosition.Distance(position) < storm2.EffectRadius)
				{
					storm = storm2;
					break;
				}
			}
			if (storm != null)
			{
				float num = storm.EffectRadius - storm.CurrentPosition.Distance(position);
				float effectRadius = storm.EffectRadius;
				return num / effectRadius * storm.Intensity;
			}
			return 0f;
		}
	}
}
