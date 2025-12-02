using System;
using System.Collections.Generic;
using NavalDLC.CampaignBehaviors;
using NavalDLC.Map;
using NavalDLC.Storyline;
using NavalDLC.Storyline.MissionControllers;
using NavalDLC.Storyline.Quests;
using TaleWorlds.SaveSystem;

namespace NavalDLC
{
	// Token: 0x02000022 RID: 34
	public class SaveableNavalDLCTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000161 RID: 353 RVA: 0x0000859D File Offset: 0x0000679D
		public SaveableNavalDLCTypeDefiner() : base(520000)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000085AC File Offset: 0x000067AC
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(DefeatTheCaptorsQuest), 2, null);
			base.AddClassDefinition(typeof(SpeakToTheSailorsQuest), 9, null);
			base.AddClassDefinition(typeof(SailToTheGulfOfCharasQuest), 10, null);
			base.AddClassDefinition(typeof(HuntDownTheEmiraAlFahdaAndTheCorsairsQuest), 11, null);
			base.AddClassDefinition(typeof(ReturnToBaseQuest), 12, null);
			base.AddClassDefinition(typeof(SetSailAndEscortTheFortuneSeekersQuest), 13, null);
			base.AddClassDefinition(typeof(SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest), 14, null);
			base.AddClassDefinition(typeof(GoToSkatriaIslandsQuest), 15, null);
			base.AddClassDefinition(typeof(CaptureTheImperialMerchantPrusas), 16, null);
			base.AddClassDefinition(typeof(InquireAtOstican), 17, null);
			base.AddClassDefinition(typeof(DefeatThePiratesQuest), 18, null);
			base.AddClassDefinition(typeof(FreeTheSeaHoundsCaptivesQuest), 19, null);
			base.AddClassDefinition(typeof(NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData), 20, null);
			base.AddClassDefinition(typeof(FishingPartyComponent), 21, null);
			base.AddClassDefinition(typeof(StormManager), 22, null);
			base.AddClassDefinition(typeof(Storm), 23, null);
			base.AddClassDefinition(typeof(SpeakToGunnarAndSisterQuest), 24, null);
			base.AddClassDefinition(typeof(ScourgeoftheSeasQuest), 25, null);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000870E File Offset: 0x0000690E
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>));
			base.ConstructContainerDefinition(typeof(List<Storm>));
			base.ConstructContainerDefinition(typeof(Storm.PreviousData[]));
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00008740 File Offset: 0x00006940
		protected override void DefineStructTypes()
		{
			base.AddStructDefinition(typeof(Storm.PreviousData), 1, null);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00008754 File Offset: 0x00006954
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(NavalStorylineData.NavalStorylineStage), 1000, null);
			base.AddEnumDefinition(typeof(Storm.StormTypes), 1001, null);
			base.AddEnumDefinition(typeof(FreeTheSeaHoundsCaptivesQuest.FreeTheSeaHoundsCaptivesQuestState), 1002, null);
			base.AddEnumDefinition(typeof(Quest5SetPieceBattleMissionController.BossFightOutComeEnum), 1003, null);
			base.AddEnumDefinition(typeof(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState), 1004, null);
		}
	}
}
