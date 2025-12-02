using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F9 RID: 249
	public class NavalDLCCampaignShipDamageModel : CampaignShipDamageModel
	{
		// Token: 0x060011CC RID: 4556 RVA: 0x000801C8 File Offset: 0x0007E3C8
		public override int GetHourlyShipDamage(MobileParty owner, Ship ship)
		{
			int result = 0;
			if (owner.CurrentSettlement == null && owner.MapEvent == null && Campaign.Current.MapSceneWrapper.GetFaceTerrainType(owner.CurrentNavigationFace) == 19)
			{
				result = (int)this.CalculateOpenSeaAttritionDamageForShip(ship);
			}
			return result;
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x0008020C File Offset: 0x0007E40C
		public override float GetEstimatedSafeSailDuration(MobileParty mobileParty)
		{
			float num = 0f;
			foreach (Ship ship in mobileParty.Ships)
			{
				float num2 = this.CalculateOpenSeaAttritionDamageForShip(ship);
				float num3 = ship.HitPoints / num2;
				num += num3;
			}
			return num / (float)mobileParty.Ships.Count;
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00080284 File Offset: 0x0007E484
		public override float GetShipDamage(Ship ship, Ship rammingShip, float rawDamage)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(rawDamage, false, null);
			PartyBase owner = ship.Owner;
			if (owner != null && owner.IsMobile)
			{
				SkillHelper.AddSkillBonusForParty(NavalSkillEffects.ShipDamageReduction, ship.Owner.MobileParty, ref explainedNumber);
			}
			if (rammingShip != null && rammingShip.Figurehead != null && rammingShip.Figurehead == DefaultFigureheads.Ram)
			{
				explainedNumber.AddFactor(rammingShip.Figurehead.EffectAmount, null);
			}
			return Math.Max(0f, explainedNumber.ResultNumber);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00080304 File Offset: 0x0007E504
		private float CalculateOpenSeaAttritionDamageForShip(Ship ship)
		{
			int seaWorthiness = ship.SeaWorthiness;
			return MBMath.ClampFloat(Campaign.Current.Models.CampaignShipParametersModel.GetShipSizeWeatherFactor(ship.ShipHull) * (1f - (float)seaWorthiness / 400f) * ((100f - (float)seaWorthiness) / 100f), 1f, 10000f);
		}

		// Token: 0x040009EE RID: 2542
		private const float MaximumDamageToShip = 10000f;

		// Token: 0x040009EF RID: 2543
		private const float MinimumDamageToShip = 1f;
	}
}
