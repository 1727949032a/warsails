using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200013F RID: 319
	public class NavalCustomBattleAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x06001461 RID: 5217 RVA: 0x0008ABD9 File Offset: 0x00088DD9
		public override float GetDifficultyModifier()
		{
			return base.BaseModel.GetDifficultyModifier();
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0008ABE6 File Offset: 0x00088DE6
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return base.BaseModel.CanAgentRideMount(agent, targetMount);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0008ABF8 File Offset: 0x00088DF8
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.BaseModel.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					if (missionShip.GetIsAgentOnShip(agent))
					{
						agentDrivenProperties.MeleeWeaponDamageMultiplierBonus += missionShip.ShipOrigin.CrewMeleeDamageFactor;
						break;
					}
				}
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0008AC88 File Offset: 0x00088E88
		public override void InitializeMissionEquipment(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipment(agent);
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
							for (EquipmentIndex equipmentIndex = 0; equipmentIndex < 4; equipmentIndex++)
							{
								if (!agent.Equipment[equipmentIndex].IsEmpty)
								{
									WeaponComponentData weaponComponentDataForUsage = agent.Equipment[equipmentIndex].GetWeaponComponentDataForUsage(0);
									if (weaponComponentDataForUsage.IsShield)
									{
										if (flag)
										{
											agent.Equipment.SetHitPointsOfSlot(equipmentIndex, (short)((float)agent.Equipment[equipmentIndex].ModifiedMaxHitPoints * (1f + missionShip.ShipOrigin.CrewShieldHitPointsFactor)), true);
											flag = false;
										}
									}
									else if (weaponComponentDataForUsage.IsConsumable)
									{
										if (weaponComponentDataForUsage.IsRangedWeapon)
										{
											if (flag3)
											{
												agent.Equipment.SetAmountOfSlot(equipmentIndex, (short)((int)agent.Equipment[equipmentIndex].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalThrowingWeaponStack)), false);
												flag3 = false;
											}
										}
										else if (weaponComponentDataForUsage.IsAmmo && flag2)
										{
											agent.Equipment.SetAmountOfSlot(equipmentIndex, (short)((int)agent.Equipment[equipmentIndex].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalArcherQuivers)), false);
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

		// Token: 0x06001465 RID: 5221 RVA: 0x0008AE80 File Offset: 0x00089080
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.BaseModel.UpdateAgentStats(agent, agentDrivenProperties);
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				this.UpdateNavalHumanStats(agent, agentDrivenProperties);
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0008AEAC File Offset: 0x000890AC
		private void UpdateNavalHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber2;
			explainedNumber2..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber3;
			explainedNumber3..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber4;
			explainedNumber4..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber5;
			explainedNumber5..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber6;
			explainedNumber6..ctor(0.3f, false, null);
			ExplainedNumber explainedNumber7;
			explainedNumber7..ctor(0.3f, false, null);
			explainedNumber.LimitMin(0f);
			explainedNumber2.LimitMin(0f);
			explainedNumber3.LimitMin(0f);
			explainedNumber4.LimitMin(0f);
			explainedNumber5.LimitMin(0f);
			explainedNumber6.LimitMin(0f);
			explainedNumber7.LimitMin(0f);
			Equipment spawnEquipment = agent.SpawnEquipment;
			agentDrivenProperties.ArmorHead = spawnEquipment.GetHeadArmorSum();
			agentDrivenProperties.ArmorTorso = spawnEquipment.GetHumanBodyArmorSum();
			agentDrivenProperties.ArmorLegs = spawnEquipment.GetLegArmorSum();
			agentDrivenProperties.ArmorArms = spawnEquipment.GetArmArmorSum();
			agentDrivenProperties.OffhandWeaponDefendSpeedMultiplier = 1f;
			BasicCharacterObject character = agent.Character;
			MissionEquipment equipment = agent.Equipment;
			float num = equipment.GetTotalWeightOfWeapons();
			float effectiveArmorEncumbrance = this.GetEffectiveArmorEncumbrance(agent, spawnEquipment);
			int weight = agent.Monster.Weight;
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = agent.GetOffhandWieldedItemIndex();
			this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
			Formation formation = agent.Formation;
			if (formation != null)
			{
				Agent captain = formation.Captain;
				if (captain != null)
				{
					BasicCharacterObject character2 = captain.Character;
				}
			}
			Formation formation2 = agent.Formation;
			if (formation2 != null)
			{
				Agent captain2 = formation2.Captain;
			}
			if (primaryWieldedItemIndex != -1)
			{
				ItemObject item = equipment[primaryWieldedItemIndex].Item;
				WeaponComponent weaponComponent = item.WeaponComponent;
				if (weaponComponent != null)
				{
					weaponComponent.GetItemType();
					if (!false)
					{
						float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
						num += 4f * MathF.Sqrt(realWeaponLength) * item.Weight;
					}
				}
			}
			if (offhandWieldedItemIndex != -1)
			{
				WeaponComponentData primaryWeapon = equipment[offhandWieldedItemIndex].Item.PrimaryWeapon;
				if (primaryWeapon != null)
				{
					Extensions.HasAnyFlag<WeaponFlags>(primaryWeapon.WeaponFlags, 268435456L);
				}
			}
			agentDrivenProperties.WeaponsEncumbrance = num;
			agentDrivenProperties.ArmorEncumbrance = effectiveArmorEncumbrance;
			float num2 = effectiveArmorEncumbrance + num;
			EquipmentIndex primaryWieldedItemIndex2 = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex2 != -1) ? equipment[primaryWieldedItemIndex2].CurrentUsageItem : null;
			if (weaponComponentData != null)
			{
				bool isRangedWeapon = weaponComponentData.IsRangedWeapon;
			}
			ExplainedNumber explainedNumber8;
			explainedNumber8..ctor(0.7f, false, null);
			ExplainedNumber explainedNumber9;
			explainedNumber9..ctor(0.7f, false, null);
			ExplainedNumber explainedNumber10;
			explainedNumber10..ctor(0.2f, false, null);
			explainedNumber10.LimitMin(0f);
			float num3 = explainedNumber10.ResultNumber * num2 / (float)weight;
			float num4 = MBMath.ClampFloat(explainedNumber8.ResultNumber - num3, 0.1f, explainedNumber9.ResultNumber);
			agentDrivenProperties.MaxSpeedMultiplier = this.GetEnvironmentSpeedFactor(agent) * num4;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0008B181 File Offset: 0x00089381
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			return base.BaseModel.GetEffectiveSkill(agent, skill);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0008B190 File Offset: 0x00089390
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetWeaponDamageMultiplier(agent, weapon);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0008B19F File Offset: 0x0008939F
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return base.BaseModel.GetEquipmentStealthBonus(agent);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0008B1AD File Offset: 0x000893AD
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetSneakAttackMultiplier(agent, weapon);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0008B1BC File Offset: 0x000893BC
		public override float GetKnockBackResistance(Agent agent)
		{
			return base.BaseModel.GetKnockBackResistance(agent);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0008B1CA File Offset: 0x000893CA
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = -1)
		{
			return base.BaseModel.GetKnockDownResistance(agent, strikeType);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0008B1D9 File Offset: 0x000893D9
		public override float GetDismountResistance(Agent agent)
		{
			return base.BaseModel.GetDismountResistance(agent);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0008B1E7 File Offset: 0x000893E7
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			return base.BaseModel.GetWeaponInaccuracy(agent, weapon, weaponSkill);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0008B1F7 File Offset: 0x000893F7
		public override float GetInteractionDistance(Agent agent)
		{
			return base.BaseModel.GetInteractionDistance(agent);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0008B205 File Offset: 0x00089405
		public override float GetMaxCameraZoom(Agent agent)
		{
			return base.BaseModel.GetMaxCameraZoom(agent);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0008B213 File Offset: 0x00089413
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			return base.BaseModel.GetMissionDebugInfoForAgent(agent);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0008B221 File Offset: 0x00089421
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			return base.BaseModel.GetEffectiveMaxHealth(agent);
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0008B22F File Offset: 0x0008942F
		public override float GetEnvironmentSpeedFactor(Agent agent)
		{
			return base.BaseModel.GetEnvironmentSpeedFactor(agent);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0008B240 File Offset: 0x00089440
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			float breatheHoldMaxDuration = base.BaseModel.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(breatheHoldMaxDuration, false, null);
			return explainedNumber.ResultNumber;
		}
	}
}
