using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000110 RID: 272
	public class NavalDLCPartySpeedCalculationModel : PartySpeedModel
	{
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00083B21 File Offset: 0x00081D21
		public override float BaseSpeed
		{
			get
			{
				return base.BaseModel.BaseSpeed;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00083B2E File Offset: 0x00081D2E
		public override float MinimumSpeed
		{
			get
			{
				return base.BaseModel.MinimumSpeed;
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00083B3B File Offset: 0x00081D3B
		public override ExplainedNumber CalculateBaseSpeed(MobileParty party, bool includeDescriptions = false, int additionalTroopOnFootCount = 0, int additionalTroopOnHorseCount = 0)
		{
			if (party.IsCurrentlyAtSea)
			{
				return this.CalculateNavalBaseSpeed(party, includeDescriptions);
			}
			return base.BaseModel.CalculateBaseSpeed(party, includeDescriptions, additionalTroopOnFootCount, additionalTroopOnHorseCount);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00083B60 File Offset: 0x00081D60
		private ExplainedNumber CalculateNavalBaseSpeed(MobileParty mobileParty, bool includeDescriptions = false)
		{
			if (!mobileParty.Ships.Any<Ship>())
			{
				return new ExplainedNumber(4f, includeDescriptions, null);
			}
			float num = 0f;
			float maxValue = float.MaxValue;
			int num2 = 0;
			int num3 = mobileParty.MemberRoster.TotalManCount;
			float num4 = mobileParty.TotalWeightCarried;
			int num5 = mobileParty.Ships.Count;
			int num6 = 0;
			this.GetMobilePartyShipSpeedData(mobileParty, ref num2, ref num6, ref num, ref maxValue);
			if (mobileParty.AttachedParties.Count != 0)
			{
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					num5 += mobileParty2.Ships.Count;
					num3 += mobileParty2.MemberRoster.TotalManCount;
					num4 += mobileParty2.TotalWeightCarried;
					this.GetMobilePartyShipSpeedData(mobileParty2, ref num2, ref num6, ref num, ref maxValue);
				}
			}
			float num7 = (num / (float)num5 + maxValue) * 0.5f;
			ExplainedNumber result;
			result..ctor(num7, includeDescriptions, null);
			if (mobileParty.IsFishingParty())
			{
				Settlement bound = mobileParty.VillagerPartyComponent.Village.Bound;
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.GhostShip, bound.Town, ref result);
			}
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)num2, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.FleetCommander, mobileParty, false, ref explainedNumber, false);
			num2 = explainedNumber.RoundedResultNumber;
			if (mobileParty.HasPerk(NavalPerks.Shipmaster.ChainToOars, true))
			{
				num3 += mobileParty.PrisonRoster.TotalManCount;
			}
			foreach (MobileParty mobileParty3 in mobileParty.AttachedParties)
			{
				if (mobileParty3.HasPerk(NavalPerks.Shipmaster.ChainToOars, true))
				{
					num3 += mobileParty3.PrisonRoster.TotalManCount;
				}
			}
			if (num3 < num2)
			{
				float underSkeletalCrewEffect = this.GetUnderSkeletalCrewEffect((float)num3, (float)num2);
				TextObject textObject = new TextObject("{=4LlzFaUa}Undermanned ({AVAILABLE_CREW}/{NEEDED_CREW})", null);
				textObject.SetTextVariable("AVAILABLE_CREW", num3);
				textObject.SetTextVariable("NEEDED_CREW", num2);
				result.AddFactor(underSkeletalCrewEffect, textObject);
			}
			if (num3 > num6)
			{
				float overCrewSizeEffect = this.GetOverCrewSizeEffect(num3, num6);
				TextObject textObject2 = new TextObject("{=X8V6b6mC}Overmanned ({AVAILABLE_CREW}/{NEEDED_CREW})", null);
				textObject2.SetTextVariable("AVAILABLE_CREW", num3);
				textObject2.SetTextVariable("NEEDED_CREW", num6);
				result.AddFactor(overCrewSizeEffect, textObject2);
			}
			int num8 = (int)Campaign.Current.Models.InventoryCapacityModel.CalculateInventoryCapacity(mobileParty, mobileParty.IsCurrentlyAtSea, false, 0, 0, 0, false).ResultNumber;
			if (num4 > (float)num8)
			{
				ExplainedNumber overburdenedEffect = this.GetOverburdenedEffect(mobileParty, num4 - (float)num8, num8, includeDescriptions);
				result.AddFromExplainedNumber(overburdenedEffect, NavalDLCPartySpeedCalculationModel._textOverburdened);
			}
			if (num5 > 3)
			{
				int num9 = num5 - 3;
				float num10 = 0.2f;
				float num11 = 0.5f;
				float num12 = num10 / (1f + (float)Math.Exp((double)(-(double)num11 * ((float)num9 - 3f))));
				if (mobileParty.HasPerk(NavalPerks.Shipmaster.ShoreMaster, true))
				{
					num12 *= 1f + NavalPerks.Shipmaster.ShoreMaster.SecondaryBonus;
				}
				if (mobileParty.HasPerk(NavalPerks.Shipmaster.FleetCommander, false))
				{
					num12 *= 1f + NavalPerks.Shipmaster.FleetCommander.PrimaryBonus;
				}
				result.AddFactor(-num12, NavalDLCPartySpeedCalculationModel._textOverFleetSize);
			}
			if (mobileParty.IsDisorganized)
			{
				result.AddFactor(-0.4f, NavalDLCPartySpeedCalculationModel._textDisorganized);
			}
			result.LimitMin(this.MinimumSpeed);
			return result;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00083EC4 File Offset: 0x000820C4
		public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
		{
			float baseNumber = finalSpeed.BaseNumber;
			ExplainedNumber result = base.BaseModel.CalculateFinalSpeed(mobileParty, finalSpeed);
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
			if (mobileParty.IsCurrentlyAtSea)
			{
				if (faceTerrainType == 19)
				{
					result.AddFactor(0.448f, new TextObject("{=KzEFMlfZ}Open Sea", null));
				}
				if (mobileParty.Ships.Count > 0)
				{
					float num = 0f;
					foreach (Ship ship in mobileParty.Ships)
					{
						if (!ship.ShipHull.HasHold)
						{
							if (faceTerrainType == 18 || faceTerrainType == 11 || faceTerrainType == 25)
							{
								num += ship.GetCampaignSpeed() * 0.066f;
							}
							else
							{
								num -= ship.GetCampaignSpeed() * 0.066f;
							}
						}
					}
					result.Add(num / (float)mobileParty.Ships.Count, NavalDLCPartySpeedCalculationModel._textShallowDraftPenalty, null);
				}
				if ((faceTerrainType == 11 || faceTerrainType == 18 || faceTerrainType == 25) && mobileParty.HasPerk(NavalPerks.Shipmaster.RiverRaider, false))
				{
					result.AddFactor(-0.448f * NavalPerks.Shipmaster.RiverRaider.PrimaryBonus, NavalPerks.Shipmaster.RiverRaider.Name);
				}
				if ((faceTerrainType == 11 || faceTerrainType == 18 || faceTerrainType == 25) && PartyBaseHelper.HasFeat(mobileParty.Party, NavalCulturalFeats.NordShipMovementFeat))
				{
					result.AddFactor(NavalCulturalFeats.NordShipMovementFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				SkillHelper.AddSkillBonusForParty(NavalSkillEffects.WindBonus, mobileParty, ref result);
				PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.OldSaltsTouch, mobileParty, true, ref result, false);
				PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.NimbleSurge, mobileParty, true, ref result, false);
				float num2 = this.CalculateWindBoostForParty(mobileParty);
				result.AddFactor(num2 * (1f + result.SumOfFactors), new TextObject("{=lJDeXyt1}Wind", null));
				if (NavalStorylineData.IsNavalStoryLineActive() && mobileParty.IsMainParty)
				{
					result.Add(1f, new TextObject("{=LSVGrpMr}Gunnar's Skill", null), null);
				}
				result.LimitMax(10f, null);
			}
			return result;
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000840DC File Offset: 0x000822DC
		private float CalculateWindBoostForParty(MobileParty mobileParty)
		{
			Vec2 windForPosition = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(mobileParty.Position);
			float num = MathF.Abs(mobileParty.Bearing.RotationInRadians - windForPosition.RotationInRadians) * 57.29578f;
			if (windForPosition.Length <= 0f)
			{
				return 0f;
			}
			if (num < 120f)
			{
				float num2 = MBMath.ClampFloat(MBMath.Map(num, 0f, 120f, windForPosition.Length, 0f) * 1.5f, 0f, 1.5f);
				if (mobileParty.HasPerk(NavalPerks.Shipmaster.CrowdOnTheSail, false))
				{
					num2 += NavalPerks.Shipmaster.CrowdOnTheSail.PrimaryBonus;
				}
				return num2;
			}
			float result = 0f;
			if (mobileParty.HasPerk(NavalPerks.Shipmaster.ShockAndAwe, true))
			{
				result = NavalPerks.Shipmaster.ShockAndAwe.SecondaryBonus;
			}
			return result;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000841B4 File Offset: 0x000823B4
		private ExplainedNumber GetOverburdenedEffect(MobileParty party, float extraWeightCarried, int partyCapacity, bool includeDescriptions)
		{
			ExplainedNumber result;
			result..ctor(-1f * (extraWeightCarried / (float)partyCapacity), includeDescriptions, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.VeteransWisdom, party, false, ref result, false);
			return result;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x000841E8 File Offset: 0x000823E8
		private void GetMobilePartyShipSpeedData(MobileParty mobileParty, ref int neededSkeletalCrew, ref int maximumCrewLimit, ref float totalShipSpeed, ref float minimumShipSpeed)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				neededSkeletalCrew += ship.SkeletalCrewCapacity;
				maximumCrewLimit += ship.TotalCrewCapacity;
				float campaignSpeed = ship.GetCampaignSpeed();
				totalShipSpeed += campaignSpeed;
				if (campaignSpeed < minimumShipSpeed)
				{
					minimumShipSpeed = campaignSpeed;
				}
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00084264 File Offset: 0x00082464
		private float GetOverCrewSizeEffect(int totalMenCount, int maxCrewSize)
		{
			return 1f / ((float)totalMenCount / (float)maxCrewSize) - 1f;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00084278 File Offset: 0x00082478
		private float GetUnderSkeletalCrewEffect(float totalManCount, float neededSkeletalCrew)
		{
			float num = totalManCount / neededSkeletalCrew;
			return -(1f - num);
		}

		// Token: 0x04000A0B RID: 2571
		private const int PartyFleetSizeThreshold = 3;

		// Token: 0x04000A0C RID: 2572
		private const int RaftStateSpeed = 4;

		// Token: 0x04000A0D RID: 2573
		private const float DisorganizedEffect = -0.4f;

		// Token: 0x04000A0E RID: 2574
		private const float WindDeadZoneThresholdInDegrees = 60f;

		// Token: 0x04000A0F RID: 2575
		private const float OverburdenedEffect = -1f;

		// Token: 0x04000A10 RID: 2576
		private const float MaximumNavalSpeed = 10f;

		// Token: 0x04000A11 RID: 2577
		private static readonly TextObject _textOverburdened = new TextObject("{=xgO3cCgR}Overburdened", null);

		// Token: 0x04000A12 RID: 2578
		private static readonly TextObject _textOverFleetSize = new TextObject("{=D3OvWCpp}Over fleet size", null);

		// Token: 0x04000A13 RID: 2579
		private static readonly TextObject _textDisorganized = new TextObject("{=JuwBb2Yg}Disorganized", null);

		// Token: 0x04000A14 RID: 2580
		private static readonly TextObject _textShallowDraftPenalty = new TextObject("{=RU7pNBts}Shallow Draft", null);
	}
}
