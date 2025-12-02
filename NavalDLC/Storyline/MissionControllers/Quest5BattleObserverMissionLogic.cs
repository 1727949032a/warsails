using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000069 RID: 105
	internal class Quest5BattleObserverMissionLogic : BattleObserverMissionLogic
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x000250C0 File Offset: 0x000232C0
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.Character != NavalStorylineData.Gangradir.CharacterObject)
			{
				base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000250DF File Offset: 0x000232DF
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			if (agent.Character == NavalStorylineData.Gangradir.CharacterObject)
			{
				if (!this._isGunnarAddedBefore)
				{
					this._isGunnarAddedBefore = true;
					base.OnAgentBuild(agent, banner);
					return;
				}
			}
			else
			{
				base.OnAgentBuild(agent, banner);
			}
		}

		// Token: 0x0400032A RID: 810
		private bool _isGunnarAddedBefore;
	}
}
