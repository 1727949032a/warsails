using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012D RID: 301
	public class NavalStrikeMagnitudeModel : StrikeMagnitudeCalculationModel
	{
		// Token: 0x0600137B RID: 4987 RVA: 0x00087C82 File Offset: 0x00085E82
		public override float CalculateHorseArcheryFactor(BasicCharacterObject characterObject)
		{
			return base.BaseModel.CalculateHorseArcheryFactor(characterObject);
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00087C90 File Offset: 0x00085E90
		public override float CalculateStrikeMagnitudeForMissile(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float missileSpeed)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForMissile(ref attackInformation, ref collisionData, ref weapon, missileSpeed);
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00087CA2 File Offset: 0x00085EA2
		public override float CalculateStrikeMagnitudeForSwing(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float swingSpeed, float impactPointAsPercent, float extraLinearSpeed)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForSwing(ref attackInformation, ref collisionData, ref weapon, swingSpeed, impactPointAsPercent, extraLinearSpeed);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00087CB8 File Offset: 0x00085EB8
		public override float CalculateStrikeMagnitudeForUnarmedAttack(in AttackInformation attackInformation, in AttackCollisionData collisionData, float progressEffect, float momentumRemaining)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForUnarmedAttack(ref attackInformation, ref collisionData, progressEffect, momentumRemaining);
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00087CCA File Offset: 0x00085ECA
		public override float CalculateStrikeMagnitudeForThrust(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float thrustWeaponSpeed, float extraLinearSpeed, bool isThrown = false)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForThrust(ref attackInformation, ref collisionData, ref weapon, thrustWeaponSpeed, extraLinearSpeed, isThrown);
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00087CE0 File Offset: 0x00085EE0
		public override float ComputeRawDamage(DamageTypes damageType, float magnitude, float armorEffectiveness, float absorbedDamageRatio)
		{
			return base.BaseModel.ComputeRawDamage(damageType, magnitude, armorEffectiveness, absorbedDamageRatio);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00087CF2 File Offset: 0x00085EF2
		public override float GetBluntDamageFactorByDamageType(DamageTypes damageType)
		{
			return base.BaseModel.GetBluntDamageFactorByDamageType(damageType);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00087D00 File Offset: 0x00085F00
		public override float CalculateAdjustedArmorForBlow(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseArmor, BasicCharacterObject attackerCharacter, BasicCharacterObject attackerCaptainCharacter, BasicCharacterObject victimCharacter, BasicCharacterObject victimCaptainCharacter, WeaponComponentData weaponComponent)
		{
			bool flag = false;
			float num = base.BaseModel.CalculateAdjustedArmorForBlow(ref attackInformation, ref collisionData, baseArmor, attackerCharacter, attackerCaptainCharacter, victimCharacter, victimCaptainCharacter, weaponComponent);
			CharacterObject characterObject = attackerCharacter as CharacterObject;
			CharacterObject characterObject2 = attackerCaptainCharacter as CharacterObject;
			if (attackerCharacter == characterObject2)
			{
				characterObject2 = null;
			}
			if (num > 0f && characterObject != null)
			{
				if (weaponComponent != null)
				{
					if (weaponComponent.RelevantSkill == DefaultSkills.Crossbow && baseArmor < DefaultPerks.Crossbow.Piercer.PrimaryBonus && characterObject.GetPerkValue(DefaultPerks.Crossbow.Piercer))
					{
						flag = true;
					}
					else if (weaponComponent.WeaponClass == 14)
					{
						AttackCollisionData attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == null && characterObject.GetPerkValue(DefaultPerks.Throwing.SlingingCompetitions))
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(baseArmor, false, null);
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.Vandal, characterObject, true, ref explainedNumber, false);
					if (weaponComponent != null)
					{
						if (weaponComponent.RelevantSkill == DefaultSkills.OneHanded)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.ChinkInTheArmor, characterObject, true, ref explainedNumber, false);
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Bow)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.Bodkin, characterObject, true, ref explainedNumber, false);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.Bodkin, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Crossbow)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Puncture, characterObject, true, ref explainedNumber, false);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.Puncture, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Throwing)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.WeakSpot, characterObject, true, ref explainedNumber, false);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.WeakSpot, characterObject2, ref explainedNumber);
							}
						}
						if (weaponComponent.IsMeleeWeapon)
						{
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.ShatteringBlow, characterObject, true, ref explainedNumber, false);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.ShatteringBlow, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.IsConsumable && weaponComponent.RelevantSkill != null)
						{
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.ShatteringVolley, characterObject, true, ref explainedNumber, false);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.ShatteringVolley, characterObject2, ref explainedNumber);
							}
						}
					}
					float num2 = explainedNumber.ResultNumber - baseArmor;
					num = MathF.Max(0f, baseArmor - num2);
				}
			}
			return num;
		}
	}
}
