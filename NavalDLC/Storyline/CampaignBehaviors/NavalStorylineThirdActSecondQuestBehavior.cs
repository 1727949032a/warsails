using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000075 RID: 117
	public class NavalStorylineThirdActSecondQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x000373B2 File Offset: 0x000355B2
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineCanceled));
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000373E9 File Offset: 0x000355E9
		private void OnNavalStorylineCanceled()
		{
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000373F6 File Offset: 0x000355F6
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
			this.AddDialogs(starter);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00037406 File Offset: 0x00035606
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("naval_storyline_act_3_quest_2_conversation_menu", string.Empty, new OnInitDelegate(this.naval_storyline_act_3_quest_2_conversation_menu_on_init), 0, 0, null);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00037427 File Offset: 0x00035627
		private void naval_storyline_act_3_quest_2_conversation_menu_on_init(MenuCallbackArgs args)
		{
			if (this._isQuestAcceptedThroughMission && Mission.Current == null)
			{
				this.StartQuest();
				this._isQuestAcceptedThroughMission = false;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00037448 File Offset: 0x00035648
		private void AddDialogs(CampaignGameStarter starter)
		{
			TextObject textObject = new TextObject("{=TlgUi5Sh}{PLAYER.NAME}... Word spreads fast among sailors. We seem to have made a bit of a name for ourselves with that victory off of Hvalvik. I have someone for you to meet.", null);
			TextObjectExtensions.SetCharacterProperties(textObject, "PLAYER", CharacterObject.PlayerCharacter, false);
			TextObject textObject2 = new TextObject("{=AGY68GQE}So… You are the captain who thrashed those so-called Sea Hounds up north. I have a proposal that I hope would be of interest to a man such as you.", null);
			TextObject textObject3 = new TextObject("{=pUZTxrEy}I am Lahar, of Quyaz, on the Jade Sea. I am here because one of the great families of our city has been having some troubles. The head of one branch, the lady Fahda, has quarreled over her inheritance with her uncles. The elders of the town backed the uncles, so she took to the sea with her retainers and vowed to ravage their shipping.", null);
			textObject3.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest2TargetSettlement.EncyclopediaLinkWithName);
			TextObject textObject4 = new TextObject("{=MM0mXw6o}How formidable a foe is this Fahda?", null);
			TextObject textObject5 = new TextObject("{=x3EgmkF8}The lady is good at her craft. Fahda has been sailing since she was a child. She always wears a sailor’s cap, and underneath she is as bald as an egg. She persuaded her late father to take her to sea, so the story goes, by cutting off all of her long shining hair lest it catch in the rigging. She has taken several Quyazi ships, and I would be reluctant to fight her alone.", null);
			textObject5.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest2TargetSettlement.EncyclopediaLinkWithName);
			TextObject textObject6 = new TextObject("{=s7CSGwZ5}What does this have to do with our quarrel with the Sea Hounds?", null);
			TextObject textObject7 = new TextObject("{=JBOE2x1a}The lady Fahda has reportedly joined up with these Sea Hounds, as pirates often band together. She has been prowling about the Gulf of Charas, taking Quyazi vessels. You wish to continue hunting Sea Hounds, do you not? Those would be good waters in which to hunt, and if you are going there, I would like to come with you and lend my assistance.", null);
			TextObject textObject8 = new TextObject("{=pUZPt8Po}Fahda also traffics in captives with the Sea Hounds. She may have bought or held your sister at some point, or if not, at least she may be able to tell us more about the Sea Hounds' trade in slaves.", null);
			TextObject textObject9 = new TextObject("{=TUmPKK8P}Lahar - what will we gain by helping you catch her?", null);
			TextObject textObject10 = new TextObject("{=fbKlKR0v}If you wish to weaken these sea hounds, you may want to strike at their allies first. And of course the elders of Quyaz will be most happy to pay a handsome reward, of which you and Gunnar would receive your fair share.", null);
			TextObject textObject11 = new TextObject("{=jo3s90PF}What will you bring on our hunt?", null);
			TextObject textObject12 = new TextObject("{=w9ar5Ldc}I have my loyal crew and a swift dromon, outfitted with a ram, which I think you might put to good purpose. It would be especially useful if we encounter any slow but powerful ships that would be costly to take by boarding.", null);
			TextObject textObject13 = new TextObject("{=jSaUTBbW}I am ready to set out.", null);
			TextObject textObject14 = new TextObject("{=ZUAvYPpg}That sounds promising, but I am not yet ready to depart.", null);
			TextObject textObject15 = new TextObject("{=8T2uf1ay}Can I tell Lahar that we are ready to sail? The tide and winds are with us, and it would be a pity if someone else were to hunt down Fahda and claim the bounty.", null);
			TextObject textObject16 = new TextObject("{=hcm7PZLK}Order the men to their ships. We sail at once.", null);
			TextObject textObject17 = new TextObject("{=vxLowgvR}I am not quite ready. Let us pray that the good winds last a little longer.", null);
			TextObject textObject18 = new TextObject("{=OSZozYIR}Talk with Gunnar when you're ready to depart.", null);
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			string text6;
			string text7;
			DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("start", 1200).GenerateToken(ref text).GenerateToken(ref text2).GenerateToken(ref text3).GenerateToken(ref text4).GenerateToken(ref text5).GenerateToken(ref text6).GenerateToken(ref text7).NpcLine(textObject, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(new ConversationSentence.OnConditionDelegate(this.MultiAgentConversationCondition)).NpcLine(textObject2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(textObject3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text).BeginPlayerOptions(text, false).PlayerOption(textObject4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject5, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text3).PlayerOption(textObject6, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject7, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text2).EndPlayerOptions().BeginPlayerOptions(text2, false).PlayerOption(textObject4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject5, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(textObject8, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text4).EndPlayerOptions().BeginPlayerOptions(text3, false).PlayerOption(textObject6, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject7, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(textObject8, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text4).EndPlayerOptions().BeginPlayerOptions(text4, false).PlayerOption(textObject9, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject10, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text6).PlayerOption(textObject11, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject12, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text5).EndPlayerOptions().BeginPlayerOptions(text5, false).PlayerOption(textObject9, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject10, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text7).EndPlayerOptions().BeginPlayerOptions(text6, false).PlayerOption(textObject11, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject12, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text7).EndPlayerOptions().BeginPlayerOptions(text7, false).PlayerOption(textObject13, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption(textObject14, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog();
			DialogFlow dialogFlow2 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(textObject15, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null, null).Condition(() => NavalStorylineData.Lahar.HasMet && this.IsAct3Quest2ReadyToStart(NavalStorylineData.Gangradir)).BeginPlayerOptions(null, false).PlayerOption(textObject16, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null).Consequence(delegate()
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnPlayerAcceptsQuestThroughMission;
			}).CloseDialog().PlayerOption(textObject17, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGangradir), null, null).Condition(new ConversationSentence.OnConditionDelegate(NavalStorylineData.IsMainPartyAllowed)).CloseDialog().EndPlayerOptions().CloseDialog();
			DialogFlow dialogFlow3 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(textObject18, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(() => NavalStorylineData.Lahar.HasMet && this.IsAct3Quest2ReadyToStart(NavalStorylineData.Lahar)).CloseDialog();
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow2, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow3, null);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00037A30 File Offset: 0x00035C30
		private bool MultiAgentConversationCondition()
		{
			if (this.IsAct3Quest2ReadyToStart(NavalStorylineData.Gangradir) && Mission.Current != null && !NavalStorylineData.Lahar.HasMet)
			{
				NavalStorylineData.Lahar.SetHasMet();
				Agent agent = null;
				foreach (Agent agent2 in Mission.Current.GetNearbyAgents(Agent.Main.Position.AsVec2, 100f, new MBList<Agent>()))
				{
					if (agent2.Character == NavalStorylineData.Gangradir.CharacterObject)
					{
						agent = agent2;
						break;
					}
				}
				if (agent != null)
				{
					Agent agent3 = this.SpawnLahar(agent);
					agent3.SetLookAgent(Agent.Main);
					Campaign.Current.ConversationManager.AddConversationAgents(new List<Agent>
					{
						agent3
					}, true);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00037B20 File Offset: 0x00035D20
		private bool IsAct3Quest2ReadyToStart(Hero conversationHero)
		{
			return NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest1) && Hero.OneToOneConversationHero == conversationHero && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SailToTheGulfOfCharasQuest)) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(HuntDownTheEmiraAlFahdaAndTheCorsairsQuest));
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00037B89 File Offset: 0x00035D89
		private bool IsGangradir(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gangradir.CharacterObject;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00037B9D File Offset: 0x00035D9D
		private bool IsLahar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Lahar.CharacterObject;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00037BB1 File Offset: 0x00035DB1
		private bool IsMainHero(IAgent agent)
		{
			return agent.Character == CharacterObject.PlayerCharacter;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00037BC0 File Offset: 0x00035DC0
		private Agent SpawnLahar(Agent gangradir)
		{
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Lahar.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Vec3 vec = gangradir.Position - Agent.Main.Position;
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
				Debug.FailedAssert("Couldn't find a valid position for Lahar around Gunnar", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\CampaignBehaviors\\NavalStorylineThirdActSecondQuestBehavior.cs", "SpawnLahar", 279);
				vec = Mission.Current.GetRandomPositionAroundPoint(gangradir.Position, 1f, 3f, true);
			}
			agentBuildData.InitialPosition(ref vec);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec2 = Agent.Main.LookDirection.AsVec2;
			vec2 = -vec2.Normalized();
			agentBuildData2.InitialDirection(ref vec2);
			agentBuildData.NoHorses(true);
			agentBuildData.CivilianEquipment(true);
			return Mission.Current.SpawnAgent(agentBuildData, false);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00037D6B File Offset: 0x00035F6B
		private void OnPlayerAcceptsQuestThroughMission()
		{
			this._isQuestAcceptedThroughMission = true;
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_2_conversation_menu");
			Mission.Current.EndMission();
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00037D88 File Offset: 0x00035F88
		private void StartQuest()
		{
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SailToTheGulfOfCharasQuest)))
			{
				CampaignVec2 campaignVec;
				campaignVec..ctor(new Vec2(194.4578f, 359.8387f), false);
				if (!NavigationHelper.IsPositionValidForNavigationType(campaignVec, 2))
				{
					campaignVec = NavigationHelper.FindReachablePointAroundPosition(campaignVec, 2, 10f, 0f, false);
				}
				new SailToTheGulfOfCharasQuest("naval_storyline_act3_quest2_1", NavalStorylineData.Gangradir, campaignVec).StartQuest();
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00037DF8 File Offset: 0x00035FF8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040004C2 RID: 1218
		private const string _questConversationMenuId = "naval_storyline_act_3_quest_2_conversation_menu";

		// Token: 0x040004C3 RID: 1219
		private bool _isQuestAcceptedThroughMission;
	}
}
