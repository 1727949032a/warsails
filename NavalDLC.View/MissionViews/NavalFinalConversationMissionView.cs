using System;
using System.Linq;
using NavalDLC.Storyline;
using SandBox.Conversation.MissionLogics;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x0200001A RID: 26
	public class NavalFinalConversationMissionView : MissionView
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00006819 File Offset: 0x00004A19
		public override void OnBehaviorInitialize()
		{
			this._cameraFadeView = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000682C File Offset: 0x00004A2C
		public override void OnMissionTick(float dt)
		{
			this._currentConversationCharacter = Campaign.Current.ConversationManager.OneToOneConversationCharacter;
			if (this._shouldStartSisterConversation && this._cameraFadeView.HasCameraFadeIn)
			{
				Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Character == StoryModeHeroes.LittleSister.CharacterObject);
				MissionConversationLogic missionBehavior = Mission.Current.GetMissionBehavior<MissionConversationLogic>();
				if (missionBehavior != null)
				{
					missionBehavior.StartConversation(agent, false, false);
				}
				this._shouldStartSisterConversation = false;
			}
			if (this._shouldSpawnSister && this._remainingSisterSpawnTime > 0f)
			{
				this._remainingSisterSpawnTime -= dt;
				if (this._remainingSisterSpawnTime <= 0f)
				{
					this.TransitionToSister();
					this._shouldSpawnSister = false;
				}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000068EE File Offset: 0x00004AEE
		public override void OnConversationEnd()
		{
			if (this._currentConversationCharacter == NavalStorylineData.Gangradir.CharacterObject)
			{
				this._cameraFadeView.BeginFadeOutAndIn(0.5f, 0.5f, 0.5f);
				this._shouldSpawnSister = true;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006924 File Offset: 0x00004B24
		private void TransitionToSister()
		{
			AgentBuildData agentBuildData = new AgentBuildData(StoryModeHeroes.LittleSister.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Character == NavalStorylineData.Gangradir.CharacterObject);
			Vec3 position = agent.Position;
			agentBuildData.InitialPosition(ref position);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec = Agent.Main.LookDirection.AsVec2;
			vec = -vec.Normalized();
			agentBuildData2.InitialDirection(ref vec);
			agentBuildData.NoHorses(true);
			agentBuildData.CivilianEquipment(true);
			Mission.Current.SpawnAgent(agentBuildData, false);
			agent.FadeOut(true, true);
			this._shouldStartSisterConversation = true;
		}

		// Token: 0x04000044 RID: 68
		private const float FadeDuration = 0.5f;

		// Token: 0x04000045 RID: 69
		private MissionCameraFadeView _cameraFadeView;

		// Token: 0x04000046 RID: 70
		private CharacterObject _currentConversationCharacter;

		// Token: 0x04000047 RID: 71
		private float _remainingSisterSpawnTime = 0.6f;

		// Token: 0x04000048 RID: 72
		private bool _shouldSpawnSister;

		// Token: 0x04000049 RID: 73
		private bool _shouldStartSisterConversation;
	}
}
