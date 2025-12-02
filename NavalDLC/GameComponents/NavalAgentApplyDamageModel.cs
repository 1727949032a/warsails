using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F1 RID: 241
	public class NavalAgentApplyDamageModel : AgentApplyDamageModel
	{
		// Token: 0x06001132 RID: 4402 RVA: 0x0007CE85 File Offset: 0x0007B085
		private NavalShipsLogic GetNavalShipsLogic()
		{
			return Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0007CE91 File Offset: 0x0007B091
		public override bool IsDamageIgnored(in AttackInformation attackInformation, in AttackCollisionData collisionData)
		{
			return base.BaseModel.IsDamageIgnored(ref attackInformation, ref collisionData);
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0007CEA0 File Offset: 0x0007B0A0
		public override float ApplyDamageAmplifications(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			float num = base.BaseModel.ApplyDamageAmplifications(ref attackInformation, ref collisionData, baseDamage);
			bool isNavalBattle = Mission.Current.IsNavalBattle;
			Agent agent = attackInformation.IsAttackerAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.AttackerAgent;
			CharacterObject characterObject = (attackInformation.IsAttackerAgentMount ? attackInformation.AttackerRiderAgentCharacter : attackInformation.AttackerAgentCharacter) as CharacterObject;
			CharacterObject characterObject2 = attackInformation.AttackerCaptainCharacter as CharacterObject;
			Agent agent2 = attackInformation.IsVictimAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.VictimAgent;
			bool isVictimAgentMount = attackInformation.IsVictimAgentMount;
			CharacterObject characterObject3 = attackInformation.VictimCaptainCharacter as CharacterObject;
			AttackCollisionData attackCollisionData = collisionData;
			bool flag;
			if (!attackCollisionData.AttackBlockedWithShield)
			{
				attackCollisionData = collisionData;
				flag = attackCollisionData.CollidedWithShieldOnBack;
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(num, false, null);
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
			if (characterObject != null)
			{
				if (currentUsageItem != null)
				{
					if (currentUsageItem.IsMeleeWeapon)
					{
						if (Mission.Current.IsNavalBattle)
						{
							if (currentUsageItem.RelevantSkill == DefaultSkills.OneHanded)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Shipmaster.TheCorsairsEdge, characterObject, true, ref explainedNumber, false);
							}
							if (currentUsageItem.WeaponClass == 4 || currentUsageItem.WeaponClass == 5)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.AxeOfTheNorthwind, characterObject, true, ref explainedNumber, false);
							}
							if (currentUsageItem.WeaponClass == 2 || currentUsageItem.WeaponClass == 3)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.SunnyDisposition, characterObject, true, ref explainedNumber, false);
							}
							if (currentUsageItem.WeaponClass == 5 || currentUsageItem.WeaponClass == 8 || currentUsageItem.WeaponClass == 10 || currentUsageItem.WeaponClass == 3)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.MightyBlows, characterObject2, ref explainedNumber);
							}
							if (currentUsageItem.IsMeleeWeapon)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.WarriorsMight, characterObject, true, ref explainedNumber, false);
							}
						}
					}
					else if (currentUsageItem.IsConsumable)
					{
						if (currentUsageItem.RelevantSkill == DefaultSkills.Bow)
						{
							attackCollisionData = collisionData;
							if (attackCollisionData.CollisionBoneIndex != -1)
							{
								if (isNavalBattle)
								{
									PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TheSkysFury, characterObject2, ref explainedNumber);
									goto IL_251;
								}
								goto IL_251;
							}
						}
						if (currentUsageItem.RelevantSkill == DefaultSkills.Crossbow)
						{
							attackCollisionData = collisionData;
							if (attackCollisionData.CollisionBoneIndex != -1)
							{
								if (isNavalBattle)
								{
									PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TheSkysFury, characterObject2, ref explainedNumber);
									goto IL_251;
								}
								goto IL_251;
							}
						}
						if (currentUsageItem.RelevantSkill == DefaultSkills.Throwing && isNavalBattle)
						{
							PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.CrewOfSpears, characterObject2, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.WarriorsMight, characterObject2, ref explainedNumber);
						}
						IL_251:
						if (isNavalBattle && (currentUsageItem.RelevantSkill == DefaultSkills.Bow || currentUsageItem.RelevantSkill == DefaultSkills.Crossbow || currentUsageItem.RelevantSkill == DefaultSkills.Throwing))
						{
							if (flag2)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.AccuracyTraining, characterObject2, ref explainedNumber);
							}
							if (!this.IsAgentCrewBoarded(agent2))
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.SeaborneFortress, characterObject3, ref explainedNumber);
							}
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.TheSkysFury, characterObject, true, ref explainedNumber, false);
						}
					}
				}
				if ((currentUsageItem == null || currentUsageItem.IsMeleeWeapon) && Mission.Current.IsNavalBattle)
				{
					if (this.IsAgentOnEnemyShip(agent))
					{
						agent.Name == "Itsul Ironeye";
						PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.BoardingMaster, characterObject, true, ref explainedNumber, false);
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.BoardingMaster, characterObject2, ref explainedNumber);
					}
					else if (this.IsAgentOnOwnShip(agent))
					{
						PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.HomeTurfAdvantage, characterObject, true, ref explainedNumber, false);
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.HomeTurfAdvantage, characterObject2, ref explainedNumber);
					}
				}
				attackCollisionData = collisionData;
				if (attackCollisionData.IsAlternativeAttack)
				{
					PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.BruteForce, characterObject, true, ref explainedNumber, false);
				}
				if (flag2 && isNavalBattle)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.Forceful, characterObject2, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0007D218 File Offset: 0x0007B418
		public override float ApplyDamageScaling(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.ApplyDamageScaling(ref attackInformation, ref collisionData, baseDamage);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0007D228 File Offset: 0x0007B428
		public override float ApplyDamageReductions(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			float num = base.BaseModel.ApplyDamageReductions(ref attackInformation, ref collisionData, baseDamage);
			bool isNavalBattle = Mission.Current.IsNavalBattle;
			bool isAttackerAgentMount = attackInformation.IsAttackerAgentMount;
			Agent agent = attackInformation.IsVictimAgentMount ? attackInformation.VictimAgent.RiderAgent : attackInformation.VictimAgent;
			Agent agent2 = attackInformation.IsAttackerAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.AttackerAgent;
			CharacterObject characterObject = (attackInformation.IsVictimAgentMount ? attackInformation.VictimRiderAgentCharacter : attackInformation.VictimAgentCharacter) as CharacterObject;
			CharacterObject characterObject2 = attackInformation.VictimCaptainCharacter as CharacterObject;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(num, false, null);
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
			if (characterObject != null && currentUsageItem != null)
			{
				if (currentUsageItem.IsConsumable)
				{
					if (isNavalBattle)
					{
						if (this.GetUsableMachineFromUsableMissionObject(agent.CurrentlyUsedGameObject) is ShipControllerMachine)
						{
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Shipmaster.TheHelmsmansShield, characterObject, true, ref explainedNumber, false);
						}
						if (agent2 != null && agent2.IsAIControlled && (currentUsageItem.WeaponClass == 13 || currentUsageItem.WeaponClass == 12))
						{
							explainedNumber.AddFactor(-0.15f, null);
						}
					}
				}
				else if (currentUsageItem.IsMeleeWeapon)
				{
					if (Mission.Current.IsNavalBattle && this.IsAgentOnEnemyShip(agent))
					{
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TerrorOfTheSeas, characterObject2, ref explainedNumber);
					}
					else if (Mission.Current.IsNavalBattle && this.IsAgentOnOwnShip(agent) && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Mariner.RallyingCry))
					{
						explainedNumber.AddFactor(NavalPerks.Mariner.RallyingCry.SecondaryBonus, null);
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0007D3B7 File Offset: 0x0007B5B7
		public override float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.ApplyGeneralDamageModifiers(ref attackInformation, ref collisionData, baseDamage);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0007D3C7 File Offset: 0x0007B5C7
		public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
		{
			return base.BaseModel.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0007D3E0 File Offset: 0x0007B5E0
		public override void DecideMissileWeaponFlags(Agent attackerAgent, in MissionWeapon missileWeapon, ref WeaponFlags missileWeaponFlags)
		{
			base.BaseModel.DecideMissileWeaponFlags(attackerAgent, ref missileWeapon, ref missileWeaponFlags);
			CharacterObject characterObject = ((attackerAgent != null) ? attackerAgent.Character : null) as CharacterObject;
			if (characterObject != null)
			{
				MissionWeapon missionWeapon = missileWeapon;
				if (missionWeapon.CurrentUsageItem.WeaponClass == 23 && Mission.Current.IsNavalBattle && characterObject.GetPerkValue(NavalPerks.Mariner.CrewOfSpears))
				{
					missileWeaponFlags |= 131072L;
				}
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0007D44B File Offset: 0x0007B64B
		public override bool CanWeaponIgnoreFriendlyFireChecks(WeaponComponentData weapon)
		{
			return base.BaseModel.CanWeaponIgnoreFriendlyFireChecks(weapon);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0007D459 File Offset: 0x0007B659
		public override bool CanWeaponDealSneakAttack(in AttackInformation attackInformation, WeaponComponentData weapon)
		{
			return base.BaseModel.CanWeaponDealSneakAttack(ref attackInformation, weapon);
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0007D468 File Offset: 0x0007B668
		public override bool CanWeaponDismount(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponDismount(attackerAgent, attackerWeapon, ref blow, ref collisionData);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0007D47A File Offset: 0x0007B67A
		public override void CalculateDefendedBlowStunMultipliers(Agent attackerAgent, Agent defenderAgent, CombatCollisionResult collisionResult, WeaponComponentData attackerWeapon, WeaponComponentData defenderWeapon, ref float attackerStunPeriod, ref float defenderStunPeriod)
		{
			base.BaseModel.CalculateDefendedBlowStunMultipliers(attackerAgent, defenderAgent, collisionResult, attackerWeapon, defenderWeapon, ref attackerStunPeriod, ref defenderStunPeriod);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0007D492 File Offset: 0x0007B692
		public override bool CanWeaponKnockback(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponKnockback(attackerAgent, attackerWeapon, ref blow, ref collisionData);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0007D4A4 File Offset: 0x0007B6A4
		public override bool CanWeaponKnockDown(Agent attackerAgent, Agent victimAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, ref blow, ref collisionData);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0007D4B8 File Offset: 0x0007B6B8
		public override float GetDismountPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.GetDismountPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0007D4CC File Offset: 0x0007B6CC
		public override float GetKnockBackPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			float num = base.BaseModel.GetKnockBackPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
			if (Mission.Current.IsNavalBattle && attackerWeapon != null && attackerAgent.Formation != null)
			{
				Agent captain = attackerAgent.Formation.Captain;
				CharacterObject characterObject;
				if (captain != null && attackerAgent != captain && (characterObject = (((captain != null) ? captain.Character : null) as CharacterObject)) != null && characterObject.GetPerkValue(NavalPerks.Mariner.BruteForce))
				{
					num += NavalPerks.Mariner.BruteForce.SecondaryBonus;
				}
			}
			return num;
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0007D544 File Offset: 0x0007B744
		public override float GetKnockDownPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.GetKnockDownPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0007D556 File Offset: 0x0007B756
		public override float GetHorseChargePenetration()
		{
			return base.BaseModel.GetHorseChargePenetration();
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0007D563 File Offset: 0x0007B763
		public override float CalculateStaggerThresholdDamage(Agent defenderAgent, in Blow blow)
		{
			return base.BaseModel.CalculateStaggerThresholdDamage(defenderAgent, ref blow);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0007D572 File Offset: 0x0007B772
		public override float CalculateAlternativeAttackDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, WeaponComponentData weapon)
		{
			return base.BaseModel.CalculateAlternativeAttackDamage(ref attackInformation, ref collisionData, weapon);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0007D582 File Offset: 0x0007B782
		public override float CalculatePassiveAttackDamage(BasicCharacterObject attackerCharacter, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.CalculatePassiveAttackDamage(attackerCharacter, ref collisionData, baseDamage);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0007D592 File Offset: 0x0007B792
		public override MeleeCollisionReaction DecidePassiveAttackCollisionReaction(Agent attacker, Agent defender, bool isFatalHit)
		{
			return base.BaseModel.DecidePassiveAttackCollisionReaction(attacker, defender, isFatalHit);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0007D5A2 File Offset: 0x0007B7A2
		public override float CalculateShieldDamage(in AttackInformation attackInformation, float baseDamage)
		{
			return base.BaseModel.CalculateShieldDamage(ref attackInformation, baseDamage);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0007D5B4 File Offset: 0x0007B7B4
		public override float CalculateSailFireDamage(Agent agent, IShipOrigin shipOrigin, float baseDamage, bool damageFromShipMachine)
		{
			float num = base.BaseModel.CalculateSailFireDamage(agent, shipOrigin, baseDamage, damageFromShipMachine);
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(num, false, null);
			Formation formation = agent.Formation;
			object obj;
			if (formation == null)
			{
				obj = null;
			}
			else
			{
				Agent captain = formation.Captain;
				obj = ((captain != null) ? captain.Character : null);
			}
			CharacterObject characterObject = obj as CharacterObject;
			if (characterObject != null)
			{
				PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.EnemyOfTheWood, characterObject, ref explainedNumber);
				if (!damageFromShipMachine)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.SpecialArrows, characterObject, ref explainedNumber);
				}
			}
			Figurehead figurehead = (shipOrigin as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.SeaSerpent)
			{
				explainedNumber.AddFactor(-figurehead.EffectAmount, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0007D650 File Offset: 0x0007B850
		public override float CalculateHullFireDamage(float baseFireDamage, IShipOrigin shipOrigin)
		{
			base.BaseModel.CalculateHullFireDamage(baseFireDamage, shipOrigin);
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(baseFireDamage, false, null);
			Figurehead figurehead = (shipOrigin as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.SeaSerpent)
			{
				explainedNumber.AddFactor(-figurehead.EffectAmount, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0007D6A2 File Offset: 0x0007B8A2
		public override float GetDamageMultiplierForBodyPart(BoneBodyPartType bodyPart, DamageTypes type, bool isHuman, bool isMissile)
		{
			return base.BaseModel.GetDamageMultiplierForBodyPart(bodyPart, type, isHuman, isMissile);
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0007D6B4 File Offset: 0x0007B8B4
		public override bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
		{
			return base.BaseModel.DecideAgentShrugOffBlow(victimAgent, ref collisionData, ref blow);
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0007D6C4 File Offset: 0x0007B8C4
		public override bool DecideAgentDismountedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentDismountedByBlow(attackerAgent, victimAgent, ref collisionData, attackerWeapon, ref blow);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0007D6D8 File Offset: 0x0007B8D8
		public override bool DecideAgentKnockedBackByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentKnockedBackByBlow(attackerAgent, victimAgent, ref collisionData, attackerWeapon, ref blow);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0007D6EC File Offset: 0x0007B8EC
		public override bool DecideAgentKnockedDownByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentKnockedDownByBlow(attackerAgent, victimAgent, ref collisionData, attackerWeapon, ref blow);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0007D700 File Offset: 0x0007B900
		public override bool DecideMountRearedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideMountRearedByBlow(attackerAgent, victimAgent, ref collisionData, attackerWeapon, ref blow);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0007D714 File Offset: 0x0007B914
		public override void DecideWeaponCollisionReaction(in Blow registeredBlow, in AttackCollisionData collisionData, Agent attacker, Agent defender, in MissionWeapon attackerWeapon, bool isFatalHit, bool isShruggedOff, float momentumRemaining, out MeleeCollisionReaction colReaction)
		{
			base.BaseModel.DecideWeaponCollisionReaction(ref registeredBlow, ref collisionData, attacker, defender, ref attackerWeapon, isFatalHit, isShruggedOff, momentumRemaining, ref colReaction);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0007D73C File Offset: 0x0007B93C
		public override bool ShouldMissilePassThroughAfterShieldBreak(Agent attackerAgent, WeaponComponentData attackerWeapon)
		{
			bool flag = base.BaseModel.ShouldMissilePassThroughAfterShieldBreak(attackerAgent, attackerWeapon);
			CharacterObject characterObject = (CharacterObject)attackerAgent.Character;
			return (characterObject != null && Mission.Current.IsNavalBattle && attackerWeapon != null && attackerWeapon.WeaponClass == 21 && characterObject.GetPerkValue(NavalPerks.Mariner.CrewOfSpears)) || flag;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0007D790 File Offset: 0x0007B990
		public override float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
		{
			float num = base.BaseModel.CalculateRemainingMomentum(originalMomentum, ref b, ref collisionData, attacker, victim, ref attackerWeapon, isCrushThrough);
			CharacterObject characterObject = (CharacterObject)attacker.Character;
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.IsColliderAgent)
			{
				attackCollisionData = collisionData;
				if (!attackCollisionData.IsHorseCharge && (attacker == null || !attacker.IsDoingPassiveAttack) && !MissionCombatMechanicsHelper.HitWithAnotherBone(ref collisionData, attacker, ref attackerWeapon))
				{
					MissionWeapon missionWeapon = attackerWeapon;
					if (!missionWeapon.IsEmpty && b.StrikeType != 1)
					{
						missionWeapon = attackerWeapon;
						if (!missionWeapon.IsEmpty)
						{
							missionWeapon = attackerWeapon;
							if (missionWeapon.CurrentUsageItem.RelevantSkill == DefaultSkills.TwoHanded)
							{
								ExplainedNumber explainedNumber;
								explainedNumber..ctor(0f, false, null);
								explainedNumber.LimitMin(0f);
								if ((float)b.InflictedDamage > 0f)
								{
									explainedNumber.Add(b.AbsorbedByArmor / (float)b.InflictedDamage, null, null);
									if (characterObject != null)
									{
										PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.MightyBlows, characterObject, true, ref explainedNumber, false);
									}
								}
								num = originalMomentum - explainedNumber.ResultNumber;
								num *= 0.5f;
								if (num < 0.25f)
								{
									num = 0f;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0007D8C8 File Offset: 0x0007BAC8
		private bool IsAgentOnEnemyShip(Agent agent)
		{
			foreach (MissionShip missionShip in this.GetNavalShipsLogic().AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.Team != null && missionShip.GetIsAgentOnShip(agent))
				{
					Team team = agent.Team;
					Formation formation = missionShip.Formation;
					if (team.IsEnemyOf((formation != null) ? formation.Team : null))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0007D960 File Offset: 0x0007BB60
		private bool IsAgentOnOwnShip(Agent agent)
		{
			foreach (MissionShip missionShip in this.GetNavalShipsLogic().AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.Team != null && missionShip.GetIsAgentOnShip(agent))
				{
					Team team = agent.Team;
					Formation formation = missionShip.Formation;
					if (team.IsFriendOf((formation != null) ? formation.Team : null))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0007D9F8 File Offset: 0x0007BBF8
		private bool IsAgentCrewBoarded(Agent agent)
		{
			NavalShipsLogic navalShipsLogic = this.GetNavalShipsLogic();
			bool result = false;
			foreach (MissionShip missionShip in navalShipsLogic.AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.GetIsConnectedToEnemy())
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0007DA64 File Offset: 0x0007BC64
		private UsableMachine GetUsableMachineFromUsableMissionObject(UsableMissionObject usableMissionObject)
		{
			StandingPoint standingPoint;
			if ((standingPoint = (usableMissionObject as StandingPoint)) != null)
			{
				WeakGameEntity weakGameEntity = standingPoint.GameEntity;
				while (weakGameEntity != null && !weakGameEntity.HasScriptOfType<UsableMachine>())
				{
					weakGameEntity = weakGameEntity.Parent;
				}
				if (weakGameEntity != null)
				{
					UsableMachine firstScriptOfType = weakGameEntity.GetFirstScriptOfType<UsableMachine>();
					if (firstScriptOfType != null)
					{
						return firstScriptOfType;
					}
				}
			}
			return null;
		}

		// Token: 0x040009E9 RID: 2537
		private const float SallyOutSiegeEngineDamageMultiplier = 4.5f;
	}
}
