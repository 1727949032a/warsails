using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000144 RID: 324
	public class NavalSkillLevellingManager : ISkillLevelingManager
	{
		// Token: 0x06001493 RID: 5267 RVA: 0x0008CA48 File Offset: 0x0008AC48
		public void OnCombatHit(CharacterObject affectorCharacter, CharacterObject affectedCharacter, CharacterObject captain, Hero commander, float speedBonusFromMovement, float shotDifficulty, WeaponComponentData affectorWeapon, float hitPointRatio, CombatXpModel.MissionTypeEnum missionType, bool isAffectorMounted, bool isTeamKill, bool isAffectorUnderCommand, float damageAmount, bool isFatal, bool isSiegeEngineHit, bool isHorseCharge, bool isSneakAttack)
		{
			if (Mission.Current.IsNavalBattle && affectorCharacter.IsHero)
			{
				Hero heroObject = affectorCharacter.HeroObject;
				CombatXpModel combatXpModel = Campaign.Current.Models.CombatXpModel;
				CharacterObject characterObject = heroObject.CharacterObject;
				MobileParty partyBelongedTo = heroObject.PartyBelongedTo;
				float num = (float)combatXpModel.GetXpFromHit(characterObject, captain, affectedCharacter, (partyBelongedTo != null) ? partyBelongedTo.Party : null, (int)damageAmount, isFatal, missionType).RoundedResultNumber;
				heroObject.AddSkillXp(NavalSkills.Mariner, (float)MBRandom.RoundRandomized(num));
			}
			this._defaultSkillLevelingManager.OnCombatHit(affectorCharacter, affectedCharacter, captain, commander, speedBonusFromMovement, shotDifficulty, affectorWeapon, hitPointRatio, missionType, isAffectorMounted, isTeamKill, isAffectorUnderCommand, damageAmount, isFatal, isSiegeEngineHit, isHorseCharge, isSneakAttack);
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0008CAEB File Offset: 0x0008ACEB
		public void OnSiegeEngineDestroyed(MobileParty party, SiegeEngineType destroyedSiegeEngine)
		{
			this._defaultSkillLevelingManager.OnSiegeEngineDestroyed(party, destroyedSiegeEngine);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x0008CAFC File Offset: 0x0008ACFC
		public void OnSimulationCombatKill(CharacterObject affectorCharacter, CharacterObject affectedCharacter, PartyBase affectorParty, PartyBase commanderParty)
		{
			this._defaultSkillLevelingManager.OnSimulationCombatKill(affectorCharacter, affectedCharacter, affectorParty, commanderParty);
			int xpReward = Campaign.Current.Models.PartyTrainingModel.GetXpReward(affectedCharacter);
			if (commanderParty != null && commanderParty.IsMobile && commanderParty.MapEvent.IsNavalMapEvent && commanderParty.LeaderHero != null && commanderParty.LeaderHero != affectedCharacter.HeroObject)
			{
				NavalSkillLevellingManager.OnPartySkillExercised(commanderParty.MobileParty, DefaultSkills.Tactics, (float)xpReward * 0.02f, 5);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x0008CB7C File Offset: 0x0008AD7C
		public void OnTradeProfitMade(PartyBase party, int tradeProfit)
		{
			this._defaultSkillLevelingManager.OnTradeProfitMade(party, tradeProfit);
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0008CB8B File Offset: 0x0008AD8B
		public void OnTradeProfitMade(Hero hero, int tradeProfit)
		{
			this._defaultSkillLevelingManager.OnTradeProfitMade(hero, tradeProfit);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0008CB9A File Offset: 0x0008AD9A
		public void OnSettlementProjectFinished(Settlement settlement)
		{
			this._defaultSkillLevelingManager.OnSettlementProjectFinished(settlement);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0008CBA8 File Offset: 0x0008ADA8
		public void OnSettlementGoverned(Hero governor, Settlement settlement)
		{
			this._defaultSkillLevelingManager.OnSettlementGoverned(governor, settlement);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0008CBB7 File Offset: 0x0008ADB7
		public void OnInfluenceSpent(Hero hero, float amountSpent)
		{
			this._defaultSkillLevelingManager.OnInfluenceSpent(hero, amountSpent);
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x0008CBC6 File Offset: 0x0008ADC6
		public void OnGainRelation(Hero hero, Hero gainedRelationWith, float relationChange, ChangeRelationAction.ChangeRelationDetail detail = 0)
		{
			this._defaultSkillLevelingManager.OnGainRelation(hero, gainedRelationWith, relationChange, detail);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x0008CBD8 File Offset: 0x0008ADD8
		public void OnTroopRecruited(Hero hero, int amount, int tier)
		{
			this._defaultSkillLevelingManager.OnTroopRecruited(hero, amount, tier);
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x0008CBE8 File Offset: 0x0008ADE8
		public void OnBribeGiven(int amount)
		{
			this._defaultSkillLevelingManager.OnBribeGiven(amount);
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0008CBF6 File Offset: 0x0008ADF6
		public void OnWarehouseProduction(EquipmentElement production)
		{
			this._defaultSkillLevelingManager.OnWarehouseProduction(production);
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0008CC04 File Offset: 0x0008AE04
		public void OnAIPartyLootCasualties(int goldAmount, Hero winnerPartyLeader, PartyBase defeatedParty)
		{
			this._defaultSkillLevelingManager.OnAIPartyLootCasualties(goldAmount, winnerPartyLeader, defeatedParty);
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0008CC14 File Offset: 0x0008AE14
		public void OnBanditsRecruited(MobileParty mobileParty, CharacterObject bandit, int count)
		{
			this._defaultSkillLevelingManager.OnBanditsRecruited(mobileParty, bandit, count);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0008CC24 File Offset: 0x0008AE24
		public void OnMainHeroReleasedFromCaptivity(float captivityTime)
		{
			this._defaultSkillLevelingManager.OnMainHeroReleasedFromCaptivity(captivityTime);
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x0008CC32 File Offset: 0x0008AE32
		public void OnMainHeroTortured()
		{
			this._defaultSkillLevelingManager.OnMainHeroTortured();
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0008CC3F File Offset: 0x0008AE3F
		public void OnMainHeroDisguised(bool isNotCaught)
		{
			this._defaultSkillLevelingManager.OnMainHeroDisguised(isNotCaught);
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x0008CC4D File Offset: 0x0008AE4D
		public void OnRaid(MobileParty attackerParty, ItemRoster lootedItems)
		{
			this._defaultSkillLevelingManager.OnRaid(attackerParty, lootedItems);
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x0008CC5C File Offset: 0x0008AE5C
		public void OnLoot(MobileParty attackerParty, MobileParty forcedParty, ItemRoster lootedItems, bool attacked)
		{
			this._defaultSkillLevelingManager.OnLoot(attackerParty, forcedParty, lootedItems, attacked);
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0008CC6E File Offset: 0x0008AE6E
		public void OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			this._defaultSkillLevelingManager.OnPrisonerSell(mobileParty, ref prisonerRoster);
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0008CC7D File Offset: 0x0008AE7D
		public void OnSurgeryApplied(MobileParty party, bool surgerySuccess, int troopTier)
		{
			this._defaultSkillLevelingManager.OnSurgeryApplied(party, surgerySuccess, troopTier);
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0008CC8D File Offset: 0x0008AE8D
		public void OnTacticsUsed(MobileParty party, float xp)
		{
			this._defaultSkillLevelingManager.OnTacticsUsed(party, xp);
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0008CC9C File Offset: 0x0008AE9C
		public void OnHideoutSpotted(MobileParty party, PartyBase spottedParty)
		{
			this._defaultSkillLevelingManager.OnHideoutSpotted(party, spottedParty);
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x0008CCAB File Offset: 0x0008AEAB
		public void OnTrackDetected(Track track)
		{
			this._defaultSkillLevelingManager.OnTrackDetected(track);
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0008CCB9 File Offset: 0x0008AEB9
		public void OnTravelOnFoot(Hero hero, float speed)
		{
			this._defaultSkillLevelingManager.OnTravelOnFoot(hero, speed);
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x0008CCC8 File Offset: 0x0008AEC8
		public void OnTravelOnHorse(Hero hero, float speed)
		{
			this._defaultSkillLevelingManager.OnTravelOnHorse(hero, speed);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x0008CCD7 File Offset: 0x0008AED7
		public void OnTravelOnWater(Hero hero, float speed)
		{
			hero.AddSkillXp(NavalSkills.Shipmaster, (float)MBRandom.RoundRandomized(0.3f * speed));
			this._defaultSkillLevelingManager.OnTravelOnWater(hero, speed);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x0008CCFE File Offset: 0x0008AEFE
		public void OnHeroHealedWhileWaiting(Hero hero, int healingAmount)
		{
			this._defaultSkillLevelingManager.OnHeroHealedWhileWaiting(hero, healingAmount);
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x0008CD0D File Offset: 0x0008AF0D
		public void OnRegularTroopHealedWhileWaiting(MobileParty mobileParty, int healedTroopCount, float averageTier)
		{
			this._defaultSkillLevelingManager.OnRegularTroopHealedWhileWaiting(mobileParty, healedTroopCount, averageTier);
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x0008CD1D File Offset: 0x0008AF1D
		public void OnLeadingArmy(MobileParty mobileParty)
		{
			this._defaultSkillLevelingManager.OnLeadingArmy(mobileParty);
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x0008CD2B File Offset: 0x0008AF2B
		public void OnSieging(MobileParty mobileParty)
		{
			this._defaultSkillLevelingManager.OnSieging(mobileParty);
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x0008CD39 File Offset: 0x0008AF39
		public void OnSiegeEngineBuilt(MobileParty mobileParty, SiegeEngineType siegeEngine)
		{
			this._defaultSkillLevelingManager.OnSiegeEngineBuilt(mobileParty, siegeEngine);
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x0008CD48 File Offset: 0x0008AF48
		public void OnUpgradeTroops(PartyBase party, CharacterObject troop, CharacterObject upgrade, int numberOfTroops)
		{
			this._defaultSkillLevelingManager.OnUpgradeTroops(party, troop, upgrade, numberOfTroops);
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0008CD5A File Offset: 0x0008AF5A
		public void OnPersuasionSucceeded(Hero targetHero, SkillObject skill, PersuasionDifficulty difficulty, int argumentDifficultyBonusCoefficient)
		{
			this._defaultSkillLevelingManager.OnPersuasionSucceeded(targetHero, skill, difficulty, argumentDifficultyBonusCoefficient);
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0008CD6C File Offset: 0x0008AF6C
		public void OnPrisonBreakEnd(Hero prisonerHero, bool isSucceeded)
		{
			this._defaultSkillLevelingManager.OnPrisonBreakEnd(prisonerHero, isSucceeded);
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0008CD7B File Offset: 0x0008AF7B
		public void OnWallBreached(MobileParty party)
		{
			this._defaultSkillLevelingManager.OnWallBreached(party);
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x0008CD89 File Offset: 0x0008AF89
		public void OnForceVolunteers(MobileParty attackerParty, PartyBase forcedParty)
		{
			this._defaultSkillLevelingManager.OnForceVolunteers(attackerParty, forcedParty);
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0008CD98 File Offset: 0x0008AF98
		public void OnForceSupplies(MobileParty attackerParty, ItemRoster lootedItems, bool attacked)
		{
			this._defaultSkillLevelingManager.OnForceSupplies(attackerParty, lootedItems, attacked);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x0008CDA8 File Offset: 0x0008AFA8
		public void OnAIPartiesTravel(Hero hero, bool isCaravanParty, TerrainType currentTerrainType)
		{
			this._defaultSkillLevelingManager.OnAIPartiesTravel(hero, isCaravanParty, currentTerrainType);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0008CDB8 File Offset: 0x0008AFB8
		public void OnTraverseTerrain(MobileParty mobileParty, TerrainType currentTerrainType)
		{
			this._defaultSkillLevelingManager.OnTraverseTerrain(mobileParty, currentTerrainType);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0008CDC7 File Offset: 0x0008AFC7
		public void OnBattleEnded(PartyBase party, CharacterObject troop, int excessXp)
		{
			this._defaultSkillLevelingManager.OnBattleEnded(party, troop, excessXp);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0008CDD7 File Offset: 0x0008AFD7
		public void OnFoodConsumed(MobileParty mobileParty, bool wasStarving)
		{
			this._defaultSkillLevelingManager.OnFoodConsumed(mobileParty, wasStarving);
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0008CDE6 File Offset: 0x0008AFE6
		public void OnAlleyCleared(Alley alley)
		{
			this._defaultSkillLevelingManager.OnAlleyCleared(alley);
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0008CDF4 File Offset: 0x0008AFF4
		public void OnDailyAlleyTick(Alley alley, Hero alleyLeader)
		{
			this._defaultSkillLevelingManager.OnDailyAlleyTick(alley, alleyLeader);
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0008CE03 File Offset: 0x0008B003
		public void OnBoardGameWonAgainstLord(Hero lord, BoardGameHelper.AIDifficulty difficulty, bool extraXpGain)
		{
			this._defaultSkillLevelingManager.OnBoardGameWonAgainstLord(lord, difficulty, extraXpGain);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0008CE14 File Offset: 0x0008B014
		public void OnShipDamaged(Ship ship, float rawDamage, float finalDamage)
		{
			if (ship.Owner != null && ship.Owner.IsMobile)
			{
				float num = Math.Max(rawDamage - finalDamage, 0f);
				NavalSkillLevellingManager.OnPartySkillExercised(ship.Owner.MobileParty, NavalSkills.Boatswain, num * 0.1f, 5);
			}
			this._defaultSkillLevelingManager.OnShipDamaged(ship, rawDamage, finalDamage);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0008CE6F File Offset: 0x0008B06F
		public void OnHideoutMissionEnd(bool isSucceeded)
		{
			this._defaultSkillLevelingManager.OnHideoutMissionEnd(isSucceeded);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0008CE7D File Offset: 0x0008B07D
		private static void OnPartySkillExercised(MobileParty party, SkillObject skill, float skillXp, PartyRole partyRole = 5)
		{
			Hero effectiveRoleHolder = party.GetEffectiveRoleHolder(partyRole);
			if (effectiveRoleHolder == null)
			{
				return;
			}
			effectiveRoleHolder.AddSkillXp(skill, skillXp);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0008CEA5 File Offset: 0x0008B0A5
		void ISkillLevelingManager.OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			this.OnPrisonerSell(mobileParty, prisonerRoster);
		}

		// Token: 0x04000ACD RID: 2765
		private readonly DefaultSkillLevelingManager _defaultSkillLevelingManager = new DefaultSkillLevelingManager();

		// Token: 0x04000ACE RID: 2766
		private const float NavalAutoBattleXpCoefficient = 0.02f;
	}
}
