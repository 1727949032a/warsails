using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F2 RID: 242
	public class NavalAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x06001159 RID: 4441 RVA: 0x0007DABD File Offset: 0x0007BCBD
		public override float GetDifficultyModifier()
		{
			return base.BaseModel.GetDifficultyModifier();
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0007DACA File Offset: 0x0007BCCA
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return base.BaseModel.CanAgentRideMount(agent, targetMount);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0007DADC File Offset: 0x0007BCDC
		private void ApplyFigureheadBonuses(Agent agent, AgentDrivenProperties agentDrivenProperties, Figurehead figureHead)
		{
			float effectAmount = figureHead.EffectAmount;
			if (figureHead == DefaultFigureheads.Hawk || figureHead == DefaultFigureheads.Boar)
			{
				this._agentFigureHeadSpawnMap.Add(agent, figureHead);
				return;
			}
			if (figureHead == DefaultFigureheads.Raven)
			{
				agentDrivenProperties.ThrowingWeaponDamageMultiplierBonus += effectAmount;
				return;
			}
			if (figureHead == DefaultFigureheads.SaberToothTiger)
			{
				agentDrivenProperties.ArmorPenetrationMultiplierCrossbow += effectAmount;
				agentDrivenProperties.ArmorPenetrationMultiplierBow += effectAmount;
				return;
			}
			if (figureHead == DefaultFigureheads.Oxen)
			{
				agent.HealthLimit += effectAmount;
				agent.Health += effectAmount;
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0007DB70 File Offset: 0x0007BD70
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.BaseModel.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
			agentDrivenProperties.AiShooterErrorWoRangeUpdate = 0f;
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null)
			{
				object obj;
				if (agent == null)
				{
					obj = null;
				}
				else
				{
					IAgentOriginBase origin = agent.Origin;
					obj = ((origin != null) ? origin.BattleCombatant : null);
				}
				PartyBase partyBase = obj as PartyBase;
				MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
				CharacterObject characterObject;
				if (mobileParty == null)
				{
					characterObject = null;
				}
				else
				{
					Army army = mobileParty.Army;
					if (army == null)
					{
						characterObject = null;
					}
					else
					{
						MobileParty leaderParty = army.LeaderParty;
						if (leaderParty == null)
						{
							characterObject = null;
						}
						else
						{
							Hero leaderHero = leaderParty.LeaderHero;
							characterObject = ((leaderHero != null) ? leaderHero.CharacterObject : null);
						}
					}
				}
				CharacterObject characterObject2 = characterObject;
				Ship ship = (partyBase != null && partyBase.Ships.Count > 0) ? ((partyBase != null) ? partyBase.FlagShip : null) : null;
				Figurehead figurehead = (ship != null) ? ship.Figurehead : null;
				bool flag = characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Shipmaster.Commodore) && ship != null && figurehead != null;
				if (flag)
				{
					this.ApplyFigureheadBonuses(agent, agentDrivenProperties, figurehead);
				}
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					Ship ship2 = missionShip.ShipOrigin as Ship;
					if ((!flag || ship2 != ship) && missionShip.GetIsAgentOnShip(agent))
					{
						Figurehead figurehead2 = (ship2 != null) ? ship2.Figurehead : null;
						if (figurehead2 != null)
						{
							this.ApplyFigureheadBonuses(agent, agentDrivenProperties, figurehead2);
						}
						agentDrivenProperties.MeleeWeaponDamageMultiplierBonus += missionShip.ShipOrigin.CrewMeleeDamageFactor;
						break;
					}
				}
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0007DD04 File Offset: 0x0007BF04
		public override void InitializeMissionEquipment(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipment(agent);
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				if (characterObject != null)
				{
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
					CharacterObject characterObject2 = obj as CharacterObject;
					if (characterObject == characterObject2)
					{
						characterObject2 = null;
					}
					MissionEquipment equipment = agent.Equipment;
					for (int i = 0; i < 5; i++)
					{
						EquipmentIndex equipmentIndex = i;
						MissionWeapon missionWeapon = equipment[equipmentIndex];
						if (!missionWeapon.IsEmpty)
						{
							WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
							if (currentUsageItem != null)
							{
								if (currentUsageItem.IsShield)
								{
									ExplainedNumber explainedNumber;
									explainedNumber..ctor((float)missionWeapon.HitPoints, false, null);
									PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.Forceful, characterObject, true, ref explainedNumber, false);
									int num = MathF.Round(explainedNumber.ResultNumber);
									if (num != (int)missionWeapon.HitPoints)
									{
										equipment.SetHitPointsOfSlot(equipmentIndex, (short)num, true);
									}
								}
								if (currentUsageItem.IsConsumable && currentUsageItem.RelevantSkill != null)
								{
									ExplainedNumber explainedNumber2;
									explainedNumber2..ctor(0f, false, null);
									if (currentUsageItem.RelevantSkill == DefaultSkills.Throwing && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.WellStocked))
									{
										explainedNumber2.Add(NavalPerks.Boatswain.WellStocked.SecondaryBonus, null, null);
									}
									int num2 = MathF.Round(explainedNumber2.ResultNumber);
									ExplainedNumber explainedNumber3;
									explainedNumber3..ctor((float)((int)missionWeapon.Amount + num2), false, null);
									if ((currentUsageItem.RelevantSkill == DefaultSkills.Bow || currentUsageItem.RelevantSkill == DefaultSkills.Crossbow || currentUsageItem.RelevantSkill == DefaultSkills.Throwing) && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.WellStocked))
									{
										explainedNumber3.AddFactor(NavalPerks.Boatswain.WellStocked.PrimaryBonus, null);
									}
									if (characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.ShipwrightsInsight))
									{
										explainedNumber3.AddFactor(NavalPerks.Boatswain.ShipwrightsInsight.SecondaryBonus, null);
									}
									int num3 = MathF.Round(explainedNumber3.ResultNumber);
									if (num3 != (int)missionWeapon.Amount)
									{
										equipment.SetAmountOfSlot(equipmentIndex, (short)num3, true);
									}
								}
							}
						}
					}
				}
			}
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					if (missionShip.GetIsAgentOnShip(agent))
					{
						bool flag = MathF.Abs(missionShip.ShipOrigin.CrewShieldHitPointsFactor) > 1E-05f;
						bool flag2 = missionShip.ShipOrigin.AdditionalArcherQuivers != 0;
						bool flag3 = missionShip.ShipOrigin.AdditionalThrowingWeaponStack != 0;
						if (flag || flag2 || flag3)
						{
							for (EquipmentIndex equipmentIndex2 = 0; equipmentIndex2 < 4; equipmentIndex2++)
							{
								if (!agent.Equipment[equipmentIndex2].IsEmpty)
								{
									WeaponComponentData weaponComponentDataForUsage = agent.Equipment[equipmentIndex2].GetWeaponComponentDataForUsage(0);
									if (weaponComponentDataForUsage.IsShield)
									{
										if (flag)
										{
											agent.Equipment.SetHitPointsOfSlot(equipmentIndex2, (short)((float)agent.Equipment[equipmentIndex2].ModifiedMaxHitPoints * (1f + missionShip.ShipOrigin.CrewShieldHitPointsFactor)), true);
											flag = false;
										}
									}
									else if (weaponComponentDataForUsage.IsConsumable)
									{
										if (weaponComponentDataForUsage.IsRangedWeapon)
										{
											if (flag3)
											{
												agent.Equipment.SetAmountOfSlot(equipmentIndex2, (short)((int)agent.Equipment[equipmentIndex2].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalThrowingWeaponStack)), false);
												flag3 = false;
											}
										}
										else if (weaponComponentDataForUsage.IsAmmo && flag2)
										{
											agent.Equipment.SetAmountOfSlot(equipmentIndex2, (short)((int)agent.Equipment[equipmentIndex2].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalArcherQuivers)), false);
											flag2 = false;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0007E100 File Offset: 0x0007C300
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.BaseModel.UpdateAgentStats(agent, agentDrivenProperties);
			BasicCharacterObject character = agent.Character;
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				this.UpdateNavalHumanStats(agent, agentDrivenProperties);
				AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
				MissionShip missionShip = (component != null) ? component.SteppedShip : null;
				if (missionShip != null)
				{
					Ship ship = missionShip.ShipOrigin as Ship;
					Figurehead figurehead = (ship != null) ? ship.Figurehead : null;
					if (figurehead != null && figurehead == DefaultFigureheads.Siren)
					{
						BattleSideEnum side = agent.Team.Side;
						Team team = missionShip.Team;
						BattleSideEnum? battleSideEnum = (team != null) ? new BattleSideEnum?(team.Side) : null;
						if (!(side == battleSideEnum.GetValueOrDefault() & battleSideEnum != null))
						{
							agentDrivenProperties.DamageMultiplierBonus = figurehead.EffectAmount;
						}
					}
				}
				Figurehead figurehead2;
				if (this._agentFigureHeadSpawnMap.TryGetValue(agent, out figurehead2))
				{
					float num = figurehead2.EffectAmount;
					if (figurehead2 == DefaultFigureheads.Hawk)
					{
						agentDrivenProperties.WeaponInaccuracy *= 1f - num;
						return;
					}
					if (figurehead2 == DefaultFigureheads.Boar)
					{
						num += 1f;
						agentDrivenProperties.ArmorHead *= num;
						agentDrivenProperties.ArmorTorso *= num;
						agentDrivenProperties.ArmorArms *= num;
						agentDrivenProperties.ArmorLegs *= num;
					}
				}
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0007E24C File Offset: 0x0007C44C
		private void UpdateNavalHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber2;
			explainedNumber2..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber3;
			explainedNumber3..ctor(0.2f, false, null);
			ExplainedNumber explainedNumber4;
			explainedNumber4..ctor(0.2f, false, null);
			ExplainedNumber explainedNumber5;
			explainedNumber5..ctor(0.2f, false, null);
			explainedNumber.LimitMin(0f);
			explainedNumber2.LimitMin(0f);
			explainedNumber3.LimitMin(0f);
			explainedNumber4.LimitMin(0f);
			explainedNumber5.LimitMin(0f);
			int effectiveSkill = this.GetEffectiveSkill(agent, NavalSkills.Mariner);
			SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber, effectiveSkill);
			SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber2, effectiveSkill);
			SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber3, effectiveSkill);
			SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber4, effectiveSkill);
			SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber5, effectiveSkill);
			Equipment spawnEquipment = agent.SpawnEquipment;
			agentDrivenProperties.ArmorHead = spawnEquipment.GetHeadArmorSum();
			agentDrivenProperties.ArmorTorso = spawnEquipment.GetHumanBodyArmorSum();
			agentDrivenProperties.ArmorLegs = spawnEquipment.GetLegArmorSum();
			agentDrivenProperties.ArmorArms = spawnEquipment.GetArmArmorSum();
			agentDrivenProperties.OffhandWeaponDefendSpeedMultiplier = 1f;
			CharacterObject characterObject = agent.Character as CharacterObject;
			MissionEquipment equipment = agent.Equipment;
			float num = equipment.GetTotalWeightOfWeapons();
			float effectiveArmorEncumbrance = this.GetEffectiveArmorEncumbrance(agent, spawnEquipment);
			int weight = agent.Monster.Weight;
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = agent.GetOffhandWieldedItemIndex();
			int effectiveSkill2 = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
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
			CharacterObject characterObject2 = obj as CharacterObject;
			Formation formation2 = agent.Formation;
			if (((formation2 != null) ? formation2.Captain : null) == agent)
			{
				characterObject2 = null;
			}
			PerkHelper.AddPerkBonusForCharacter(NavalPerks.Shipmaster.WindRider, characterObject, true, ref explainedNumber4, false);
			PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.WindRider, characterObject2, ref explainedNumber4);
			PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.RollingThunder, characterObject, true, ref explainedNumber3, false);
			if (primaryWieldedItemIndex != -1)
			{
				ItemObject item = equipment[primaryWieldedItemIndex].Item;
				WeaponComponent weaponComponent = item.WeaponComponent;
				if (weaponComponent != null)
				{
					ItemObject.ItemTypeEnum itemType = weaponComponent.GetItemType();
					bool flag = false;
					if (characterObject != null)
					{
						bool flag2 = itemType == 9 && characterObject.GetPerkValue(DefaultPerks.Bow.RangersSwiftness);
						bool flag3 = itemType == 10 && characterObject.GetPerkValue(DefaultPerks.Crossbow.LooseAndMove);
						flag = (flag2 || flag3);
					}
					if (!flag)
					{
						float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
						num += 4f * MathF.Sqrt(realWeaponLength) * item.Weight;
					}
				}
			}
			if (offhandWieldedItemIndex != -1)
			{
				ItemObject item2 = equipment[offhandWieldedItemIndex].Item;
				WeaponComponentData primaryWeapon = item2.PrimaryWeapon;
				if (primaryWeapon != null && Extensions.HasAnyFlag<WeaponFlags>(primaryWeapon.WeaponFlags, 268435456L) && (characterObject == null || !characterObject.GetPerkValue(DefaultPerks.OneHanded.ShieldBearer)))
				{
					num += 1.5f * item2.Weight;
				}
			}
			agentDrivenProperties.WeaponsEncumbrance = num;
			agentDrivenProperties.ArmorEncumbrance = effectiveArmorEncumbrance;
			EquipmentIndex primaryWieldedItemIndex2 = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex2 != -1) ? equipment[primaryWieldedItemIndex2].CurrentUsageItem : null;
			if (weaponComponentData != null && weaponComponentData.IsRangedWeapon && !characterObject.IsNavalSoldier())
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.RollingThunder, characterObject, true, ref explainedNumber2, false);
				float num2 = 1f + explainedNumber2.ResultNumber;
				agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= num2;
				agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= num2;
				agentDrivenProperties.AiShooterErrorWoRangeUpdate = explainedNumber3.ResultNumber;
				agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians *= 1f + explainedNumber.ResultNumber;
			}
			ExplainedNumber explainedNumber6;
			explainedNumber6..ctor(0.7f, false, null);
			ExplainedNumber explainedNumber7;
			explainedNumber7..ctor(0.7f, false, null);
			SkillHelper.AddSkillBonusForSkillLevel(DefaultSkillEffects.AthleticsSpeedFactor, ref explainedNumber6, effectiveSkill2);
			SkillHelper.AddSkillBonusForSkillLevel(DefaultSkillEffects.AthleticsSpeedFactor, ref explainedNumber7, 300);
			agentDrivenProperties.MaxSpeedMultiplier *= 1f - explainedNumber4.ResultNumber;
			if (!characterObject.IsNavalSoldier())
			{
				agentDrivenProperties.DamageMultiplierBonus = -explainedNumber5.ResultNumber;
			}
			else
			{
				agentDrivenProperties.DamageMultiplierBonus = 0f;
			}
			if (characterObject != null)
			{
				this.SetNavalPerksAndEffectsOnAgent(agent, characterObject, agentDrivenProperties, weaponComponentData);
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0007E666 File Offset: 0x0007C866
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			return base.BaseModel.GetEffectiveSkill(agent, skill);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0007E675 File Offset: 0x0007C875
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetWeaponDamageMultiplier(agent, weapon);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0007E684 File Offset: 0x0007C884
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return base.BaseModel.GetEquipmentStealthBonus(agent);
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0007E692 File Offset: 0x0007C892
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetSneakAttackMultiplier(agent, weapon);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0007E6A1 File Offset: 0x0007C8A1
		public override float GetKnockBackResistance(Agent agent)
		{
			return base.BaseModel.GetKnockBackResistance(agent);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0007E6AF File Offset: 0x0007C8AF
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = -1)
		{
			return base.BaseModel.GetKnockDownResistance(agent, strikeType);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0007E6BE File Offset: 0x0007C8BE
		public override float GetDismountResistance(Agent agent)
		{
			return base.BaseModel.GetDismountResistance(agent);
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0007E6CC File Offset: 0x0007C8CC
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			return base.BaseModel.GetWeaponInaccuracy(agent, weapon, weaponSkill);
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0007E6DC File Offset: 0x0007C8DC
		public override float GetInteractionDistance(Agent agent)
		{
			return base.BaseModel.GetInteractionDistance(agent);
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0007E6EA File Offset: 0x0007C8EA
		public override float GetMaxCameraZoom(Agent agent)
		{
			return base.BaseModel.GetMaxCameraZoom(agent);
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0007E6F8 File Offset: 0x0007C8F8
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			return base.BaseModel.GetMissionDebugInfoForAgent(agent);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0007E706 File Offset: 0x0007C906
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			return base.BaseModel.GetEffectiveMaxHealth(agent);
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0007E714 File Offset: 0x0007C914
		public override float GetEnvironmentSpeedFactor(Agent agent)
		{
			return base.BaseModel.GetEnvironmentSpeedFactor(agent);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0007E724 File Offset: 0x0007C924
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			if (agent.IsHuman)
			{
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
				CharacterObject characterObject2 = agent.Character as CharacterObject;
				float num = base.BaseModel.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);
				if (characterObject2 == characterObject)
				{
					characterObject = null;
				}
				if (!characterObject2.IsNavalSoldier())
				{
					num -= 10f;
				}
				if (agent.GetBaseArmorEffectivenessForBodyPart(2) > 10f)
				{
					num -= 10f;
				}
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(num, false, null);
				if (Mission.Current.IsNavalBattle && characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.OldSaltsTouch, characterObject, ref explainedNumber);
				}
				return explainedNumber.ResultNumber;
			}
			return 1E+09f;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0007E7D8 File Offset: 0x0007C9D8
		private void SetNavalPerksAndEffectsOnAgent(Agent agent, CharacterObject agentCharacter, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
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
			Formation formation2 = agent.Formation;
			if (((formation2 != null) ? formation2.Captain : null) == agent)
			{
				characterObject = null;
			}
			bool flag = equippedWeaponComponent != null && equippedWeaponComponent.IsMeleeWeapon;
			if (equippedWeaponComponent != null && flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(agentDrivenProperties.HandlingMultiplier, false, null);
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.PiratesProwess, agentCharacter, true, ref explainedNumber, false);
				agentDrivenProperties.HandlingMultiplier = explainedNumber.ResultNumber;
			}
			float num = 0f;
			float num2 = 0f;
			bool flag2 = false;
			if (characterObject != null)
			{
				if (agentCharacter.Tier <= 3 && characterObject.GetPerkValue(NavalPerks.Boatswain.SpecialArrows))
				{
					num += NavalPerks.Boatswain.SpecialArrows.PrimaryBonus;
					flag2 = true;
				}
				if (flag2)
				{
					float num3 = 1f + num2;
					agentDrivenProperties.ArmorHead = MathF.Max(0f, (agentDrivenProperties.ArmorHead + num) * num3);
					agentDrivenProperties.ArmorTorso = MathF.Max(0f, (agentDrivenProperties.ArmorTorso + num) * num3);
					agentDrivenProperties.ArmorArms = MathF.Max(0f, (agentDrivenProperties.ArmorArms + num) * num3);
					agentDrivenProperties.ArmorLegs = MathF.Max(0f, (agentDrivenProperties.ArmorLegs + num) * num3);
				}
			}
		}

		// Token: 0x040009EA RID: 2538
		private Dictionary<Agent, Figurehead> _agentFigureHeadSpawnMap = new Dictionary<Agent, Figurehead>();
	}
}
