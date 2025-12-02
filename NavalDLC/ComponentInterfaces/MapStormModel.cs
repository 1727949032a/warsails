using System;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013E RID: 318
	public abstract class MapStormModel : MBGameModel<MapStormModel>
	{
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001450 RID: 5200
		public abstract float MinimumWeatherStrengthInsideStorm { get; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001451 RID: 5201
		public abstract int MaximumNumberOfStorms { get; }

		// Token: 0x06001452 RID: 5202
		public abstract float GetPositionDamageForStorm(Storm storm, Vec2 shipPosition, Ship ship);

		// Token: 0x06001453 RID: 5203
		public abstract float GetHourlyIntensityChangeForStorm(Storm storm);

		// Token: 0x06001454 RID: 5204
		public abstract void GetStormLifeSpan(out CampaignTime minimumDuration, out CampaignTime maximumDuration);

		// Token: 0x06001455 RID: 5205
		public abstract CampaignTime GetDevelopingStateDurationOfStorm(Storm storm);

		// Token: 0x06001456 RID: 5206
		public abstract CampaignTime GetFinalizingStateDurationOfStorm(Storm storm);

		// Token: 0x06001457 RID: 5207
		public abstract float GetHourlyStormSpawnChanceForPosition(Vec2 position);

		// Token: 0x06001458 RID: 5208
		public abstract Storm.StormTypes GetSpawnedStormTypeForPosition(Vec2 position);

		// Token: 0x06001459 RID: 5209
		public abstract bool CanPartyGetDamagedByStorm(MobileParty mobileParty);

		// Token: 0x0600145A RID: 5210
		public abstract float GetEffectRadiusOfStorm(Storm storm);

		// Token: 0x0600145B RID: 5211
		public abstract float GetEyeRadiusOfStorm(Storm storm);

		// Token: 0x0600145C RID: 5212
		public abstract float GetSpeedOfStorm(Storm storm);

		// Token: 0x0600145D RID: 5213
		public abstract float GetMaximumWeatherStrengthAtEye(Storm storm);

		// Token: 0x0600145E RID: 5214
		public abstract float GetStormSpawnDistanceSquaredThresholdWithOtherStorms();

		// Token: 0x0600145F RID: 5215
		public abstract float GetNormalizedWindStrengthOfStormForPosition(Vec2 position);
	}
}
