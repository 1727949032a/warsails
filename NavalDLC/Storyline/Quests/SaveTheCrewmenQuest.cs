using System;
using SandBox.Conversation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000039 RID: 57
	public class SaveTheCrewmenQuest : QuestBase
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0001B27D File Offset: 0x0001947D
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001B280 File Offset: 0x00019480
		public SaveTheCrewmenQuest(string questId, Hero questGiver) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			base.AddLog(this.DescriptionLogText, false);
			this.SetDialogs();
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0001B2A4 File Offset: 0x000194A4
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=tvGCC1BF}Save the Crewmen", null);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001B2B1 File Offset: 0x000194B1
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0001B2B4 File Offset: 0x000194B4
		private TextObject DescriptionLogText
		{
			get
			{
				return new TextObject("{=PSjYdlCe}Rescue the merchant sailors who jumped overboard to escape the pirates.", null);
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001B2C1 File Offset: 0x000194C1
		protected override void SetDialogs()
		{
			this.AddPlayerSavedCrewDialog();
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001B2C9 File Offset: 0x000194C9
		protected override void InitializeQuestOnGameLoad()
		{
			this.AddGameMenus();
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001B2D1 File Offset: 0x000194D1
		protected override void OnStartQuest()
		{
			this.AddGameMenus();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001B2D9 File Offset: 0x000194D9
		protected override void HourlyTick()
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001B2DB File Offset: 0x000194DB
		protected override void RegisterEvents()
		{
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001B2E0 File Offset: 0x000194E0
		private void AddPlayerSavedCrewDialog()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=kPB4vvTD}Thank you. Heaven be praised. We thought we'd escaped the arrows only to be drowned by the waves. Heaven protect us all.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSavedCrew), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Condition(() => this.IsSavedCrew(ConversationMission.OneToOneConversationAgent)).NpcLine("{=GVBtIsvA}Think nothing of it, lads. You'd have done the same for any of us, one sailor for another.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSavedCrew), null, null).NpcLine("{=zQRrXKQH}So look, lads… Purig is still around, but I suspect he's overladen and undermanned. I doubt he can find us before nightfall, which is good, because I don't think we can outfight him. By my reckoning, we're still not far from Ostican. So row, my boys, for Ostican and safety!", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainAgent), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnCrewSaved;
			}).CloseDialog(), this);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001B39F File Offset: 0x0001959F
		private void OnCrewSaved()
		{
			Mission mission = Mission.Current;
			((mission != null) ? mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>() : null).FinalizeMission();
			Campaign.Current.GameMenuManager.SetNextMenu("save_the_crewmen_placeholder_menu");
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001B3CC File Offset: 0x000195CC
		private void CompleteQuest()
		{
			PlayerEncounter.Finish(true);
			base.CompleteQuestWithSuccess();
			for (int i = MobileParty.MainParty.Ships.Count - 1; i >= 0; i--)
			{
				MobileParty.MainParty.Ships[i].Owner = null;
			}
			Ship ship = new Ship(MBObjectManager.Instance.GetObject<ShipHull>("northern_trade_ship"));
			ChangeShipOwnerAction.ApplyByTransferring(PartyBase.MainParty, ship);
			MapState mapState;
			if ((mapState = (GameStateManager.Current.ActiveState as MapState)) != null)
			{
				mapState.Handler.TeleportCameraToMainParty();
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001B455 File Offset: 0x00019655
		private void AddGameMenus()
		{
			base.AddGameMenu("save_the_crewmen_placeholder_menu", new TextObject("{=!}TEMP", null), new OnInitDelegate(this.naval_storyline_act_3_quest_1_setpiece_menu_on_init), 4, 0);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001B47B File Offset: 0x0001967B
		private void naval_storyline_act_3_quest_1_setpiece_menu_on_init(MenuCallbackArgs args)
		{
			this.CompleteQuest();
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001B483 File Offset: 0x00019683
		private bool IsGangradir(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gangradir.CharacterObject;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001B497 File Offset: 0x00019697
		private bool IsMainAgent(IAgent agent)
		{
			return agent == Agent.Main;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001B4A4 File Offset: 0x000196A4
		private bool IsSavedCrew(IAgent agent)
		{
			Mission mission = Mission.Current;
			NavalStorylineCaptivityMissionController navalStorylineCaptivityMissionController = (mission != null) ? mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>() : null;
			return navalStorylineCaptivityMissionController != null && navalStorylineCaptivityMissionController.IsSavedCrew(agent);
		}

		// Token: 0x0400023C RID: 572
		private const string QuestFinishMenuId = "save_the_crewmen_placeholder_menu";
	}
}
