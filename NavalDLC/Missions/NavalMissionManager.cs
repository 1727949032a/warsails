using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.Missions
{
	// Token: 0x0200007E RID: 126
	public class NavalMissionManager : CampaignMission.ICampaignMissionManager
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x0003CC72 File Offset: 0x0003AE72
		public NavalMissionManager(CampaignMission.ICampaignMissionManager baseMissionManager)
		{
			this._baseMissionManager = baseMissionManager;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0003CC81 File Offset: 0x0003AE81
		public IMission OpenNavalBattleMission(MissionInitializerRecord rec)
		{
			return NavalMissions.OpenNavalBattleMission(rec);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0003CC89 File Offset: 0x0003AE89
		public IMission OpenNavalSetPieceBattleMission(MissionInitializerRecord rec, MBList<IShipOrigin> playerShips, MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips)
		{
			return NavalMissions.OpenNavalSetPieceBattleMission(rec, playerShips, playerAllyShips, enemyShips);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0003CC95 File Offset: 0x0003AE95
		public IMission OpenAlleyFightMission(string scene, int upgradeLevel, Location location, TroopRoster playerSideTroops, TroopRoster rivalSideTroops)
		{
			return this._baseMissionManager.OpenAlleyFightMission(scene, upgradeLevel, location, playerSideTroops, rivalSideTroops);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0003CCA9 File Offset: 0x0003AEA9
		public IMission OpenArenaDuelMission(string scene, Location location, CharacterObject duelCharacter, bool requireCivilianEquipment, bool spawnBOthSidesWithHorse, Action<CharacterObject> onDuelEndAction, float customAgentHealth)
		{
			return this._baseMissionManager.OpenArenaDuelMission(scene, location, duelCharacter, requireCivilianEquipment, spawnBOthSidesWithHorse, onDuelEndAction, customAgentHealth);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0003CCC1 File Offset: 0x0003AEC1
		public IMission OpenArenaStartMission(string scene, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenArenaStartMission(scene, location, talkToChar);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0003CCD1 File Offset: 0x0003AED1
		public IMission OpenBattleMission(MissionInitializerRecord rec)
		{
			return this._baseMissionManager.OpenBattleMission(rec);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0003CCDF File Offset: 0x0003AEDF
		public IMission OpenBattleMission(string scene, bool usesTownDecalAtlas)
		{
			return this._baseMissionManager.OpenBattleMission(scene, usesTownDecalAtlas);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0003CCEE File Offset: 0x0003AEEE
		public IMission OpenBattleMissionWhileEnteringSettlement(string scene, int upgradeLevel, int numberOfMaxTroopToBeSpawnedForPlayer, int numberOfMaxTroopToBeSpawnedForOpponent)
		{
			return this._baseMissionManager.OpenBattleMissionWhileEnteringSettlement(scene, upgradeLevel, numberOfMaxTroopToBeSpawnedForPlayer, numberOfMaxTroopToBeSpawnedForOpponent);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0003CD00 File Offset: 0x0003AF00
		public IMission OpenCaravanBattleMission(MissionInitializerRecord rec, bool isCaravan)
		{
			return this._baseMissionManager.OpenCaravanBattleMission(rec, isCaravan);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0003CD0F File Offset: 0x0003AF0F
		public IMission OpenCastleCourtyardMission(string scene, int castleUpgradeLevel, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenCastleCourtyardMission(scene, castleUpgradeLevel, location, talkToChar);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0003CD21 File Offset: 0x0003AF21
		public IMission OpenCombatMissionWithDialogue(string scene, CharacterObject characterToTalkTo, int upgradeLevel)
		{
			return this._baseMissionManager.OpenCombatMissionWithDialogue(scene, characterToTalkTo, upgradeLevel);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0003CD31 File Offset: 0x0003AF31
		public IMission OpenConversationMission(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData, string specialScene = "", string sceneLevels = "", bool isMultiAgentConversation = false)
		{
			return this._baseMissionManager.OpenConversationMission(playerCharacterData, conversationPartnerData, specialScene, sceneLevels, isMultiAgentConversation);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0003CD45 File Offset: 0x0003AF45
		public IMission OpenHideoutBattleMission(string scene, FlattenedTroopRoster playerTroops)
		{
			return this._baseMissionManager.OpenHideoutBattleMission(scene, playerTroops);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0003CD54 File Offset: 0x0003AF54
		public IMission OpenIndoorMission(string scene, int upgradeLevel, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenIndoorMission(scene, upgradeLevel, location, talkToChar);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0003CD66 File Offset: 0x0003AF66
		public IMission OpenMeetingMission(string scene, CharacterObject character)
		{
			return this._baseMissionManager.OpenMeetingMission(scene, character);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0003CD75 File Offset: 0x0003AF75
		public IMission OpenPrisonBreakMission(string scene, Location location, CharacterObject prisonerCharacter)
		{
			return this._baseMissionManager.OpenPrisonBreakMission(scene, location, prisonerCharacter);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0003CD85 File Offset: 0x0003AF85
		public IMission OpenRetirementMission(string scene, Location location, CharacterObject talkToChar = null, string sceneLevels = null, string unconsciousMenuId = "")
		{
			return this._baseMissionManager.OpenRetirementMission(scene, location, talkToChar, sceneLevels, "");
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0003CD9C File Offset: 0x0003AF9C
		public IMission OpenSiegeLordsHallFightMission(string scene, FlattenedTroopRoster attackerPriorityList)
		{
			return this._baseMissionManager.OpenSiegeLordsHallFightMission(scene, attackerPriorityList);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0003CDAB File Offset: 0x0003AFAB
		public IMission OpenSiegeMissionNoDeployment(string scene, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			return this._baseMissionManager.OpenSiegeMissionNoDeployment(scene, isSallyOut, isReliefForceAttack);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0003CDBC File Offset: 0x0003AFBC
		public IMission OpenSiegeMissionWithDeployment(string scene, float[] wallHitPointsPercentages, bool hasAnySiegeTower, List<MissionSiegeWeapon> siegeWeaponsOfAttackers, List<MissionSiegeWeapon> siegeWeaponsOfDefenders, bool isPlayerAttacker, int upgradeLevel = 0, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			return this._baseMissionManager.OpenSiegeMissionWithDeployment(scene, wallHitPointsPercentages, hasAnySiegeTower, siegeWeaponsOfAttackers, siegeWeaponsOfDefenders, isPlayerAttacker, upgradeLevel, isSallyOut, isReliefForceAttack);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0003CDE3 File Offset: 0x0003AFE3
		public IMission OpenTownCenterMission(string scene, int townUpgradeLevel, Location location, CharacterObject talkToChar, string playerSpawnTag)
		{
			return this._baseMissionManager.OpenTownCenterMission(scene, townUpgradeLevel, location, talkToChar, playerSpawnTag);
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0003CDF7 File Offset: 0x0003AFF7
		public IMission OpenVillageMission(string scene, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenVillageMission(scene, location, talkToChar);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0003CE07 File Offset: 0x0003B007
		public IMission OpenHideoutAmbushMission(string sceneName, FlattenedTroopRoster playerTroops, Location location)
		{
			return this._baseMissionManager.OpenHideoutAmbushMission(sceneName, playerTroops, location);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0003CE17 File Offset: 0x0003B017
		public IMission OpenDisguiseMission(string scene, bool willSetUpContact, string sceneLevels, Location fromLocation)
		{
			return this._baseMissionManager.OpenDisguiseMission(scene, willSetUpContact, sceneLevels, fromLocation);
		}

		// Token: 0x04000516 RID: 1302
		private readonly CampaignMission.ICampaignMissionManager _baseMissionManager;
	}
}
