using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x0200006F RID: 111
	public class NavalStorylineHeroAgentSpawnBehavior : CampaignBehaviorBase
	{
		// Token: 0x060007A4 RID: 1956 RVA: 0x00034B74 File Offset: 0x00032D74
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
				CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
				CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00034BCD File Offset: 0x00032DCD
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00034BD0 File Offset: 0x00032DD0
		private void OnMissionEnded(IMission mission)
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00034C34 File Offset: 0x00032E34
		private void OnGameLoadFinished()
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00034C98 File Offset: 0x00032E98
		private void AddNavalStorylineHeroesInsideMainPartyToPort(Settlement settlement)
		{
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				CharacterObject character = troopRosterElement.Character;
				if (character.IsHero && NavalStorylineData.IsNavalStorylineHero(character.HeroObject))
				{
					Hero heroObject = character.HeroObject;
					this.AddNavalStorylineHeroToPortAsLocationCharacter(heroObject);
				}
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00034D18 File Offset: 0x00032F18
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00034D7C File Offset: 0x00032F7C
		private void AddNavalStorylineHeroToPortAsLocationCharacter(Hero storylineHero)
		{
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(storylineHero.CharacterObject.Race, "_settlement");
			IFaction mapFaction = storylineHero.MapFaction;
			uint num = (mapFaction != null) ? mapFaction.Color : 4291609515U;
			IFaction mapFaction2 = storylineHero.MapFaction;
			uint num2 = (mapFaction2 != null) ? mapFaction2.Color : 4291609515U;
			AgentData agentData = new AgentData(new SimpleAgentOrigin(storylineHero.CharacterObject, -1, null, default(UniqueTroopDescriptor))).ClothingColor1(num).ClothingColor2(num2).Monster(monsterWithSuffix).NoHorses(true);
			string text = ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, storylineHero.IsFemale, "_lord");
			LocationCharacter locationCharacter = new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_notable", true, 0, text, true, false, null, false, false, true, null, false);
			LocationComplex.Current.GetLocationWithId("port").AddCharacter(locationCharacter);
		}
	}
}
