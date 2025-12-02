using System;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000156 RID: 342
	public class NavalVeteransWisdomCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060015FF RID: 5631 RVA: 0x00095522 File Offset: 0x00093722
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTickParty));
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, new Action<Hero, PerkObject>(this.OnPerkOpened));
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00095552 File Offset: 0x00093752
		private void OnPerkOpened(Hero hero, PerkObject perk)
		{
			if (hero == Hero.MainHero && (perk == NavalPerks.Boatswain.NavalHorde || perk == NavalPerks.Boatswain.Optimization || perk == NavalPerks.Boatswain.GildedPurse))
			{
				MobileParty.MainParty.ItemRoster.UpdateVersion();
			}
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00095584 File Offset: 0x00093784
		private void OnDailyTickParty(MobileParty party)
		{
			if (party.HasPerk(NavalPerks.Boatswain.VeteransWisdom, false))
			{
				int level = party.LeaderHero.Level;
				foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.IsHero && troopRosterElement.Character.HeroObject.CompanionOf == party.ActualClan)
					{
						float randomFloat = MBRandom.RandomFloat;
						SkillObject skillObject;
						if (randomFloat < 0.33f)
						{
							skillObject = NavalSkills.Mariner;
						}
						else if (randomFloat < 0.66f)
						{
							skillObject = NavalSkills.Boatswain;
						}
						else
						{
							skillObject = NavalSkills.Shipmaster;
						}
						troopRosterElement.Character.HeroObject.AddSkillXp(skillObject, NavalPerks.Boatswain.VeteransWisdom.PrimaryBonus * (float)level);
					}
				}
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00095668 File Offset: 0x00093868
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
