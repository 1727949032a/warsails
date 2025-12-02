using System;
using System.Collections.Generic;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace NavalDLC.Storyline
{
	// Token: 0x02000025 RID: 37
	public class DefeatTheCaptorsQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000892C File Offset: 0x00006B2C
		private static DefeatTheCaptorsQuest Instance
		{
			get
			{
				DefeatTheCaptorsQuestBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<DefeatTheCaptorsQuestBehavior>();
				if (campaignBehavior._cachedQuest != null && campaignBehavior._cachedQuest.IsOngoing)
				{
					return campaignBehavior._cachedQuest;
				}
				using (List<QuestBase>.Enumerator enumerator = Campaign.Current.QuestManager.Quests.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefeatTheCaptorsQuest cachedQuest;
						if ((cachedQuest = (enumerator.Current as DefeatTheCaptorsQuest)) != null)
						{
							campaignBehavior._cachedQuest = cachedQuest;
							return campaignBehavior._cachedQuest;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000089C4 File Offset: 0x00006BC4
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000089E4 File Offset: 0x00006BE4
		private void OnSessionLaunched(CampaignGameStarter gameStarter)
		{
			gameStarter.AddGameMenu("defeat_the_captors_after_fight", "{=GDwBJZQr}For a brief moment, your captors seem to have forgotten about you, offering you a chance to break free from your shackles.", new OnInitDelegate(this.defeat_the_captors_after_fight_on_init), 0, 0, null);
			gameStarter.AddGameMenuOption("defeat_the_captors_after_fight", "defeat_the_captors_after_fight_attack", "{=zxMOqlhs}Attack", new GameMenuOption.OnConditionDelegate(this.defeat_the_captors_fight_on_condition), new GameMenuOption.OnConsequenceDelegate(this.defeat_the_captors_fight_on_consequence), false, -1, false, null);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00008A41 File Offset: 0x00006C41
		private void defeat_the_captors_after_fight_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00008A53 File Offset: 0x00006C53
		private bool defeat_the_captors_fight_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return DefeatTheCaptorsQuestBehavior.Instance != null;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00008A65 File Offset: 0x00006C65
		private void defeat_the_captors_fight_on_consequence(MenuCallbackArgs args)
		{
			if (DefeatTheCaptorsQuestBehavior.Instance != null)
			{
				Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
				DefeatTheCaptorsQuestBehavior.Instance.StartMission();
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008A8D File Offset: 0x00006C8D
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040000A0 RID: 160
		private DefeatTheCaptorsQuest _cachedQuest;
	}
}
