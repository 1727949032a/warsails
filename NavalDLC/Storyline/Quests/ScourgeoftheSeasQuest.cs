using System;
using NavalDLC.Storyline.CampaignBehaviors;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003A RID: 58
	public class ScourgeoftheSeasQuest : QuestBase
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x0001B4F9 File Offset: 0x000196F9
		public ScourgeoftheSeasQuest() : base("scourge_of_the_seas", NavalStorylineData.Gangradir, CampaignTime.Never, 0)
		{
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001B511 File Offset: 0x00019711
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=1EJ1kav2}Scourge of the Seas", null);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0001B51E File Offset: 0x0001971E
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001B521 File Offset: 0x00019721
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001B524 File Offset: 0x00019724
		protected override void OnStartQuest()
		{
			if (NavalStorylineData.IsTutorialSkipped())
			{
				this.UpdateProgress(new TextObject("{=PMfKcz6o}You met a Nord warrior named Gunnar, helping him defeat an ambush in a back alley of Ostican. He suggested that you join forces with him to battle the Sea Hounds, a pirate confederacy, and in doing so that you might learn something about your sister. You declined, and he told you that you might find him in Ostican if you ever changed your mind.", null));
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001B53E File Offset: 0x0001973E
		protected override void RegisterEvents()
		{
			CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001B558 File Offset: 0x00019758
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails details)
		{
			if (details == 1)
			{
				if (quest is ReturnToBaseQuest)
				{
					switch (NavalStorylineData.GetStorylineStage())
					{
					case NavalStorylineData.NavalStorylineStage.Act1:
						this.UpdateProgress(new TextObject("{=7HVntRW9}You met a Nord warrior named Gunnar, helping him defeat an ambush in a back alley of Ostican. You decided to join forces with him to battle the Sea Hounds, a pirate confederacy, and hunt for your sister. But no sooner did you set out with him then the two of you were betrayed by his old comrade Purig, who had joined the Sea Hounds. His men were lax, however, and you were able to break out of captivity and make off with one of his ships.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act2:
						this.UpdateProgress(new TextObject("{=vcOPDZ83}Together with Gunnar's kin, you sailed forth in his longship and defeated two Sea Hound vessels lying in wait off of Ostican. You took a prisoner who revealed to you that the Sea Hounds were involved in trading slaves, giving you your first clue in the hunt for your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest1:
						this.UpdateQuest1Progress();
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest2:
						this.UpdateProgress(new TextObject("{=UrAFO5ve}Gunnar introduced you to an Aserai sea-captain named Lahar. He was pursuing one of the Sea Hounds' allies, the Emira al-Fahda, and together you set out in search of your fleet. You brought Fahda to battle in the stormy seas off Charas and took her prisoner. She told of Purig's plans to become leader of the Sea Hounds and in exchange for her life revealed to you his next target, a Sturgian silver-ship.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3SpeakToSailors:
						this.UpdateProgress(new TextObject("{=5O51VPFJ}Acting on what you learned from Fahda, you and Gunnar sailed to the Sturgian port of Omor. There, you met another of Gunnar's old comrades, Bjolgur, a member of the Skolderbroda mercenary brotherhood. Bjolgur hoped to run the silver-ship past the Sea Hounds and enlisted you in his dangerous but effective plan to crash a fireship into their blockading fleet. In exchange, Bjolgur gave you information about a key Sea Hound ally, the imperial merchant Crusas, who he suspected would know more about your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest4:
						this.UpdateProgress(new TextObject("{=Mpf7S1ED}You and Gunnar sailed to the barren Skatria islands, where you found Crusas' fleet. He had lashed his ships together into a floating fortress, but you led your fleet in to storm it and took him prisoner. Crusas revealed to you that Purig was holding your sister as a hostage, and could likely be found at his base in a northern fjord. You made plans to attack Purig, using Crusas to allay his lookouts' suspicions as you sailed in close to rescue your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest5:
						this.UpdateFinalQuestProgress();
						return;
					default:
						Debug.FailedAssert("None state is wrong.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\ScourgeoftheSeasQuest.cs", "OnQuestCompleted", 68);
						return;
					}
				}
				else if (quest is SpeakToGunnarAndSisterQuest)
				{
					this.UpdateOutro();
				}
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001B62E File Offset: 0x0001982E
		private void UpdateQuest1Progress()
		{
			if (NavalStorylineData.IsTutorialSkipped())
			{
				this.UpdateProgress(new TextObject("{=pwVjDfo1}You spoke again to Gunnar in Ostican. He told you that he had been betrayed by an old comrade, Purig, but escaped and learned more about the Sea Hounds' activities. You sailed with Gunnar and his kin to escort a Vlandian merchantman on its homeward voyage from Beinland, hoping that its rich cargo would entice the Sea Hounds into battle. You were not disappointed. Together with the merchants you defeated the attackers, dealing the Sea Hounds a heavy blow.", null));
				return;
			}
			this.UpdateProgress(new TextObject("{=HnNsNEtE}You and Gunnar offered to escort a Vlandian merchantman on its homeward voyage from Beinland, hoping that its rich cargo would entice the Sea Hounds into battle. You were not disappointed. Together with the merchants you defeated the attackers, dealing the Sea Hounds a heavy blow.", null));
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0001B65A File Offset: 0x0001985A
		private void UpdateOutro()
		{
			this.RemoveGunnarLog();
			base.AddLog(new TextObject("{=H5FJWA7W}You bid farewell to Gunnar. He returned to his home in Lagshofn, in Beinland, where hopes that some day you might visit him. Your sister, recovered from her ordeal, stands ready to join you and the rest of your clan as you continue to forge your destiny in Calradia.", null), false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001B67C File Offset: 0x0001987C
		private void UpdateFinalQuestProgress()
		{
			NavalStorylineThirdActFifthQuestBehaviour campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineThirdActFifthQuestBehaviour>();
			TextObject textObject = TextObject.GetEmpty();
			switch (campaignBehavior.GetBossFightOutcome())
			{
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel:
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndHadPurigKilledAnyway:
				textObject = new TextObject("{=LxfXj7qE}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and had your men cut him down. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedAndWonTheDuel:
				textObject = new TextObject("{=8aiE63ie}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and defeated him in a duel. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerDefeatedWaitingForConversation:
				Debug.FailedAssert("Invalid case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\ScourgeoftheSeasQuest.cs", "UpdateFinalQuestProgress", 118);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndLetPurigGo:
				textObject = new TextObject("{=sUvAbm1a}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship but spared his life after he bested you in one-to-one combat. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			}
			this.RemoveGunnarLog();
			base.AddLog(textObject, false);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001B70C File Offset: 0x0001990C
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001B70E File Offset: 0x0001990E
		protected override void SetDialogs()
		{
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001B710 File Offset: 0x00019910
		private void UpdateProgress(TextObject log)
		{
			base.AddLog(log, false);
			this.UpdateGunnarLog();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001B721 File Offset: 0x00019921
		private void RemoveGunnarLog()
		{
			if (this._gunnarJournal != null)
			{
				base.RemoveLog(this._gunnarJournal);
			}
			this._gunnarJournal = null;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001B73E File Offset: 0x0001993E
		private void UpdateGunnarLog()
		{
			this.RemoveGunnarLog();
			this._gunnarJournal = base.AddLog(new TextObject("{=vT1aPyAo}Gunnar awaits you in Ostican when you are ready to embark again.", null), false);
		}

		// Token: 0x0400023D RID: 573
		[SaveableField(0)]
		private JournalLog _gunnarJournal;
	}
}
