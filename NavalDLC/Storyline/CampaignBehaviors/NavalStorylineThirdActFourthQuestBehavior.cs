using System;
using System.Linq;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000074 RID: 116
	public class NavalStorylineThirdActFourthQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000810 RID: 2064 RVA: 0x00036BCF File Offset: 0x00034DCF
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00036C06 File Offset: 0x00034E06
		private void OnNavalStorylineCanceled()
		{
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00036C13 File Offset: 0x00034E13
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00036C15 File Offset: 0x00034E15
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogs();
			this.AddGameMenus(starter);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00036C24 File Offset: 0x00034E24
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("naval_storyline_act_3_quest_4_conversation_menu", string.Empty, new OnInitDelegate(this.naval_storyline_act_3_quest_4_conversation_menu_on_init), 0, 0, null);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00036C48 File Offset: 0x00034E48
		private void AddDialogs()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine(new TextObject("{=sob0plMW}Good news, {PLAYERNAME}... Bjolgur’s order has given him permission to sail with us.", null).SetTextVariable("PLAYERNAME", Hero.MainHero.Name), (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, (IAgent agent) => agent.Character == CharacterObject.PlayerCharacter, null, null).Condition(new ConversationSentence.OnConditionDelegate(this.GangradirActivateQuestFourDialog1OnCondition)).Consequence(new ConversationSentence.OnConsequenceDelegate(this.GangradirActivateQuestFourDialog1OnConsequence)).NpcLine(new TextObject("{=eiX98VE9}Greetings, {PLAYERNAME}... I’ve got my longship, Corpse-Maker, and more of my brothers may yet join us on the journey. We also brought a captured vessel, agile and light, which mounts a ballista. We call it the Golden Wasp. We’ve bought up most of the ale in Ostican for our voyage, as I think we’ll be heading for the sweltering seas of the south.", null).SetTextVariable("PLAYERNAME", Hero.MainHero.Name), (IAgent agent) => agent.Character == NavalStorylineData.Bjolgur.CharacterObject, (IAgent agent) => agent.Character == CharacterObject.PlayerCharacter, null, null).NpcLine(new TextObject("{=egYc68CI}I’ve been making some inquiries. Crusas is well-known and respected in the Empire and in Vlandia. He mines sulfur from islands in the Gulf of Charas. No doubt he uses some of Purig’s slaves, but I guess the grand lords and ladies don’t know that, or choose not to know.", null), (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, (IAgent agent) => agent.Character == CharacterObject.PlayerCharacter, null, null).BeginPlayerOptions(null, false).PlayerOption("{=npbsJToM}I hope, then, that he should not be difficult to find.", (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, null, null).GotoDialogState("q4_next_line").PlayerOption("{=Cywj1xTj}Well respected or not, I’m ready to track him down.", (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, null, null).GotoDialogState("q4_next_line").EndPlayerOptions().NpcLine(new TextObject("{=sghtD7ov}Not hard to find at all.. On the way here I hailed some fishermen who chase tuna in the Gulf of Charas, and they say he is known to frequent a string of islands known as the Skatrias. They are said to be barren and foul-smelling. I can’t think why a merchant would want to anchor there, were they not the site of these sulfur mines where the captives are sent.{NEW_LINE}{NEW_LINE}So… I say we set out for these islands and hunt for Crusas.", null).SetTextVariable("NEW_LINE", "\n"), (IAgent agent) => agent.Character == NavalStorylineData.Bjolgur.CharacterObject, (IAgent agent) => agent.Character == CharacterObject.PlayerCharacter, "q4_next_line", "q4_next_line_player_choices").BeginPlayerOptions("q4_next_line_player_choices", false).PlayerOption("{=el44RZG4}Let us set out, then.", (IAgent agent) => agent.Character == NavalStorylineData.Bjolgur.CharacterObject, null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption("{=a0j86F9C}I need a bit more time.", (IAgent agent) => agent.Character == NavalStorylineData.Bjolgur.CharacterObject, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions(), null);
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine(new TextObject("{=C8aEfvMM}Are we ready to set sail for the Skatrias? I imagine that Crusas will be docked there for some time, but we don’t want to miss this opportunity.", null), (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, (IAgent agent) => agent.Character == CharacterObject.PlayerCharacter, null, null).Condition(new ConversationSentence.OnConditionDelegate(this.GangradirActivateQuestFourDialog2OnCondition)).BeginPlayerOptions(null, false).PlayerOption("{=el44RZG4}Let us set out, then.", (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, null, null).Consequence(delegate()
			{
				if (Mission.Current == null)
				{
					Campaign.Current.ConversationManager.ConversationEndOneShot += this.ActivateQuest4;
					return;
				}
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption("{=a0j86F9C}I need a bit more time.", (IAgent agent) => agent.Character == NavalStorylineData.Gangradir.CharacterObject, null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog(), null);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00037030 File Offset: 0x00035230
		private void naval_storyline_act_3_quest_4_conversation_menu_on_init(MenuCallbackArgs args)
		{
			if (this._isQuestAcceptedThroughMission && Mission.Current == null)
			{
				this.ActivateQuest4();
				this._isQuestAcceptedThroughMission = false;
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00037050 File Offset: 0x00035250
		private bool GangradirActivateQuestFourDialog1OnCondition()
		{
			bool flag = !this._initialConversationIsDone && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !NavalStorylineData.IsNavalStoryLineActive() && NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3SpeakToSailors);
			if (flag)
			{
				NavalStorylineThirdActFourthQuestBehavior.SpawnBjolgur();
				Agent item = Mission.Current.Agents.First((Agent x) => x.Character == NavalStorylineData.Bjolgur.CharacterObject);
				ConversationManager conversationManager = Campaign.Current.ConversationManager;
				MBList<IAgent> mblist = new MBList<IAgent>();
				mblist.Add(item);
				conversationManager.AddConversationAgents(mblist, false);
			}
			return flag;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000370DB File Offset: 0x000352DB
		private void GangradirActivateQuestFourDialog1OnConsequence()
		{
			this._initialConversationIsDone = true;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000370E4 File Offset: 0x000352E4
		private static void SpawnBjolgur()
		{
			Agent agent = Mission.Current.Agents.First((Agent x) => x.Character == NavalStorylineData.Gangradir.CharacterObject);
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Bjolgur.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Vec3 vec = agent.Position - Agent.Main.Position;
			vec.RotateAboutZ(0.34906584f);
			vec += Agent.Main.Position;
			int num = 250;
			for (;;)
			{
				Mission mission = Mission.Current;
				UIntPtr? uintPtr;
				if (mission == null)
				{
					uintPtr = null;
				}
				else
				{
					Scene scene = mission.Scene;
					uintPtr = ((scene != null) ? new UIntPtr?(scene.GetNavigationMeshForPosition(ref vec)) : null);
				}
				UIntPtr? uintPtr2 = uintPtr;
				UIntPtr zero = UIntPtr.Zero;
				if (uintPtr2 == null || (uintPtr2 != null && !(uintPtr2.GetValueOrDefault() == zero)) || num == 0)
				{
					break;
				}
				if (MBRandom.RandomFloat > 0.5f)
				{
					vec.RotateAboutZ(0.017453292f * (float)MBRandom.RandomInt(20, 45));
				}
				else
				{
					vec.RotateAboutZ(0.017453292f * (float)MBRandom.RandomInt(-45, -20));
				}
				num--;
			}
			if (num == 0)
			{
				Debug.FailedAssert("Couldn't find a valid position for Bjolgur around Gunnar", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\CampaignBehaviors\\NavalStorylineThirdActFourthQuestBehavior.cs", "SpawnBjolgur", 166);
				vec = Mission.Current.GetRandomPositionAroundPoint(agent.Position, 1f, 3f, true);
			}
			agentBuildData.InitialPosition(ref vec);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec2 = Agent.Main.LookDirection.AsVec2;
			vec2 = -vec2.Normalized();
			agentBuildData2.InitialDirection(ref vec2);
			agentBuildData.NoHorses(true);
			agentBuildData.CivilianEquipment(true);
			Mission.Current.SpawnAgent(agentBuildData, false);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000372C0 File Offset: 0x000354C0
		private bool GangradirActivateQuestFourDialog2OnCondition()
		{
			return this._initialConversationIsDone && Hero.OneToOneConversationHero == NavalStorylineData.Gangradir && !NavalStorylineData.IsNavalStoryLineActive() && NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3SpeakToSailors);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000372EC File Offset: 0x000354EC
		private void OnPlayerAcceptsQuestThroughMission()
		{
			this._isQuestAcceptedThroughMission = true;
			this.OpenQuestMenu();
			Mission.Current.EndMission();
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00037305 File Offset: 0x00035505
		private void OpenQuestMenu()
		{
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_4_conversation_menu");
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00037314 File Offset: 0x00035514
		private void ActivateQuest4()
		{
			CampaignVec2 corsairSpawnPosition;
			corsairSpawnPosition..ctor(new Vec2(285f, 300f), false);
			new GoToSkatriaIslandsQuest("naval_storyline_act_3_quest_4", NavalStorylineData.Gangradir, corsairSpawnPosition).StartQuest();
		}

		// Token: 0x040004BF RID: 1215
		private const string QuestConversationMenuId = "naval_storyline_act_3_quest_4_conversation_menu";

		// Token: 0x040004C0 RID: 1216
		private bool _isQuestAcceptedThroughMission;

		// Token: 0x040004C1 RID: 1217
		private bool _initialConversationIsDone;
	}
}
