using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000101 RID: 257
	public class NavalDLCEncounterModel : EncounterModel
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x000817BC File Offset: 0x0007F9BC
		public override float NeededMaximumDistanceForEncounteringMobileParty
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringMobileParty;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x000817C9 File Offset: 0x0007F9C9
		public override float MaximumAllowedDistanceForEncounteringMobilePartyInArmy
		{
			get
			{
				return base.BaseModel.MaximumAllowedDistanceForEncounteringMobilePartyInArmy;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x000817D6 File Offset: 0x0007F9D6
		public override float NeededMaximumDistanceForEncounteringTown
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringTown;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x000817E3 File Offset: 0x0007F9E3
		public override float NeededMaximumDistanceForEncounteringBlockade
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringBlockade;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x000817F0 File Offset: 0x0007F9F0
		public override float NeededMaximumDistanceForEncounteringVillage
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringVillage;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x000817FD File Offset: 0x0007F9FD
		public override float GetEncounterJoiningRadius
		{
			get
			{
				return base.BaseModel.GetEncounterJoiningRadius;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0008180A File Offset: 0x0007FA0A
		public override float GetSettlementBeingNearFieldBattleRadius
		{
			get
			{
				return base.BaseModel.GetSettlementBeingNearFieldBattleRadius;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x00081817 File Offset: 0x0007FA17
		public override float PlayerParleyDistance
		{
			get
			{
				return base.BaseModel.PlayerParleyDistance;
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x00081824 File Offset: 0x0007FA24
		public override bool CanMainHeroDoParleyWithParty(PartyBase partyBase, out TextObject explanation)
		{
			bool flag = base.BaseModel.CanMainHeroDoParleyWithParty(partyBase, ref explanation);
			if (flag)
			{
				if (MobileParty.MainParty.IsCurrentlyAtSea)
				{
					explanation = new TextObject("{=*}You can't start parley while at sea.", null);
					flag = false;
				}
				else if (MobileParty.MainParty.IsTransitionInProgress)
				{
					explanation = new TextObject("{=*}You can't start parley while embarking.", null);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0008187B File Offset: 0x0007FA7B
		public override MapEventComponent CreateMapEventComponentForEncounter(PartyBase attackerParty, PartyBase defenderParty, MapEvent.BattleTypes battleType)
		{
			return base.BaseModel.CreateMapEventComponentForEncounter(attackerParty, defenderParty, battleType);
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0008188C File Offset: 0x0007FA8C
		public override void FindNonAttachedNpcPartiesWhoWillJoinPlayerEncounter(List<MobileParty> partiesToJoinPlayerSide, List<MobileParty> partiesToJoinEnemySide)
		{
			base.BaseModel.FindNonAttachedNpcPartiesWhoWillJoinPlayerEncounter(partiesToJoinPlayerSide, partiesToJoinEnemySide);
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				for (int i = partiesToJoinPlayerSide.Count - 1; i >= 0; i--)
				{
					if (!partiesToJoinPlayerSide[i].IsNavalStorylineQuestParty())
					{
						partiesToJoinPlayerSide.RemoveAt(i);
					}
				}
				for (int j = partiesToJoinEnemySide.Count - 1; j >= 0; j--)
				{
					if (!partiesToJoinEnemySide[j].IsNavalStorylineQuestParty())
					{
						partiesToJoinEnemySide.RemoveAt(j);
					}
				}
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00081900 File Offset: 0x0007FB00
		public override bool CanPlayerForceBanditsToJoin(out TextObject explanation)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				bool perkValue = Hero.MainHero.GetPerkValue(NavalPerks.Mariner.Arr);
				explanation = (perkValue ? null : new TextObject("{=MaetSSa1}You need '{PERK}' perk to make this party join you.", null).SetTextVariable("PERK", NavalPerks.Mariner.Arr.Name));
				return perkValue;
			}
			return base.BaseModel.CanPlayerForceBanditsToJoin(ref explanation);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0008195E File Offset: 0x0007FB5E
		public override float GetMapEventSideRunAwayChance(MapEventSide mapEventSide)
		{
			return base.BaseModel.GetMapEventSideRunAwayChance(mapEventSide);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0008196C File Offset: 0x0007FB6C
		public override ExplainedNumber GetBribeChance(MobileParty defenderParty, MobileParty attackerParty)
		{
			ExplainedNumber bribeChance = base.BaseModel.GetBribeChance(defenderParty, attackerParty);
			if (defenderParty.IsBandit && defenderParty.HasNavalNavigationCapability)
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.Arr, attackerParty.LeaderHero.CharacterObject, true, ref bribeChance, false);
			}
			return bribeChance;
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x000819B1 File Offset: 0x0007FBB1
		public override int GetCharacterSergeantScore(Hero hero)
		{
			return base.BaseModel.GetCharacterSergeantScore(hero);
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000819BF File Offset: 0x0007FBBF
		public override IEnumerable<PartyBase> GetDefenderPartiesOfSettlement(Settlement settlement, MapEvent.BattleTypes mapEventType)
		{
			return base.BaseModel.GetDefenderPartiesOfSettlement(settlement, mapEventType);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000819CE File Offset: 0x0007FBCE
		public override Hero GetLeaderOfMapEvent(MapEvent mapEvent, BattleSideEnum side)
		{
			return base.BaseModel.GetLeaderOfMapEvent(mapEvent, side);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x000819DD File Offset: 0x0007FBDD
		public override Hero GetLeaderOfSiegeEvent(SiegeEvent siegeEvent, BattleSideEnum side)
		{
			return base.BaseModel.GetLeaderOfSiegeEvent(siegeEvent, side);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x000819EC File Offset: 0x0007FBEC
		public override PartyBase GetNextDefenderPartyOfSettlement(Settlement settlement, ref int partyIndex, MapEvent.BattleTypes mapEventType)
		{
			return base.BaseModel.GetNextDefenderPartyOfSettlement(settlement, ref partyIndex, mapEventType);
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x000819FC File Offset: 0x0007FBFC
		public override float GetSurrenderChance(MobileParty defenderParty, MobileParty attackerParty)
		{
			if (defenderParty.IsBandit && defenderParty.IsCurrentlyAtSea)
			{
				return 0f;
			}
			return base.BaseModel.GetSurrenderChance(defenderParty, attackerParty);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00081A21 File Offset: 0x0007FC21
		public override bool IsEncounterExemptFromHostileActions(PartyBase side1, PartyBase side2)
		{
			return base.BaseModel.IsEncounterExemptFromHostileActions(side1, side2);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00081A30 File Offset: 0x0007FC30
		public override bool IsPartyUnderPlayerCommand(PartyBase party)
		{
			return (!party.IsMobile || party.MobileParty.IsMainParty || !party.MobileParty.IsCurrentlyUsedByAQuest || !NavalStorylineData.IsNavalStoryLineActive() || NavalStorylineData.GetStorylineStage() != NavalStorylineData.NavalStorylineStage.Act2) && base.BaseModel.IsPartyUnderPlayerCommand(party);
		}
	}
}
