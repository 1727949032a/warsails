using System;
using System.Linq;
using Helpers;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000128 RID: 296
	public class NavalEncounterMenuModel : EncounterGameMenuModel
	{
		// Token: 0x06001360 RID: 4960 RVA: 0x00087394 File Offset: 0x00085594
		public override string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle)
		{
			PartyBase encounteredPartyBase = MapEventHelper.GetEncounteredPartyBase(attackerParty, defenderParty);
			if (NavalStorylineData.IsNavalStoryLineActive() && encounteredPartyBase.IsMobile && encounteredPartyBase.MobileParty.StringId == "free_the_sea_hounds_captives_initial_quest_party")
			{
				startBattle = false;
				joinBattle = false;
				return "act_3_quest_5_encounter_menu";
			}
			if (NavalStorylineData.IsNavalStoryLineActive() && defenderParty.IsSettlement && defenderParty.Settlement.IsTown && defenderParty.Settlement.HasPort)
			{
				startBattle = false;
				joinBattle = false;
				return "naval_storyline_virtualport";
			}
			if (NavalStorylineData.IsNavalStoryLineActive() && Settlement.CurrentSettlement == null)
			{
				bool flag = attackerParty.IsMobile && attackerParty.MobileParty.IsBandit;
				bool flag2 = defenderParty.IsMobile && defenderParty.MobileParty.IsBandit;
				if (!flag && !flag2 && (!defenderParty.IsMobile || attackerParty != PartyBase.MainParty || !defenderParty.IsNavalStorylineQuestParty()) && (!attackerParty.IsMobile || defenderParty != PartyBase.MainParty || !attackerParty.IsNavalStorylineQuestParty()))
				{
					startBattle = false;
					joinBattle = false;
					return "naval_storyline_encounter_blocking";
				}
			}
			string encounterMenu = base.BaseModel.GetEncounterMenu(attackerParty, defenderParty, ref startBattle, ref joinBattle);
			PartyBase party = (attackerParty == PartyBase.MainParty) ? defenderParty : attackerParty;
			if (NavalStorylineData.IsNavalStoryLineActive() && party.IsNavalStorylineQuestParty())
			{
				if (encounterMenu == "encounter_meeting")
				{
					return "naval_storyline_encounter_meeting";
				}
				if (encounterMenu == "encounter")
				{
					return "naval_storyline_encounter";
				}
				if (encounterMenu == "join_encounter")
				{
					return "naval_storyline_join_encounter";
				}
			}
			return encounterMenu;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x000874F8 File Offset: 0x000856F8
		public override string GetGenericStateMenu()
		{
			string genericStateMenu = base.BaseModel.GetGenericStateMenu();
			if (NavalStorylineData.IsNavalStoryLineActive() && genericStateMenu == "encounter")
			{
				MapEvent mapEvent = MobileParty.MainParty.MapEvent;
				if (mapEvent.PartiesOnSide(mapEvent.GetOtherSide(mapEvent.PlayerSide)).Any((MapEventParty x) => x.Party.IsNavalStorylineQuestParty()))
				{
					return "naval_storyline_encounter";
				}
			}
			return genericStateMenu;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0008756D File Offset: 0x0008576D
		public override string GetNewPartyJoinMenu(MobileParty newParty)
		{
			return base.BaseModel.GetNewPartyJoinMenu(newParty);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0008757B File Offset: 0x0008577B
		public override string GetRaidCompleteMenu()
		{
			return base.BaseModel.GetRaidCompleteMenu();
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x00087588 File Offset: 0x00085788
		public override bool IsPlunderMenu(string menuId)
		{
			return base.BaseModel.IsPlunderMenu(menuId);
		}
	}
}
