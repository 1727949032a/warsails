using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x0200007A RID: 122
	public class AgentNavalAIComponent : AgentComponent
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x0003860C File Offset: 0x0003680C
		public AgentNavalAIComponent(Agent agent) : base(agent)
		{
			this._tauntTimer = 0f;
			this._barkTimer = 0f;
			this._checkBridgesAndTargetingAgentTimer = 0f;
			this._tauntDelay = 0f;
			this._barkDelay = 0f;
			this._tauntDelayTimer = 0f;
			this._barkDelayTimer = 0f;
			this._tauntFired = false;
			this._barkFired = false;
			this._isConnectedToEnemyWithoutBridges = false;
			this._currentActionIndexCache = ActionIndexCache.act_none;
			this._agentNavalComponent = this.Agent.GetComponent<AgentNavalComponent>();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000386C5 File Offset: 0x000368C5
		public bool UnderMeleeAttack(float timeLimit = 1f)
		{
			return MBCommon.GetTotalMissionTime() - this.Agent.LastMeleeHitTime < timeLimit;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x000386DB File Offset: 0x000368DB
		public bool UnderRangedAttack(float timeLimit = 1f)
		{
			return MBCommon.GetTotalMissionTime() - this.Agent.LastMeleeHitTime < timeLimit;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000386F1 File Offset: 0x000368F1
		public bool RangeAttacking(float timeLimit = 1f)
		{
			return MBCommon.GetTotalMissionTime() - this.Agent.LastRangedAttackTime < timeLimit;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00038707 File Offset: 0x00036907
		public bool MeleeAttacking(float timeLimit = 1f)
		{
			return MBCommon.GetTotalMissionTime() - this.Agent.LastMeleeHitTime < timeLimit;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00038720 File Offset: 0x00036920
		private bool DecideBoardingTaunts()
		{
			bool result = false;
			float morale = AgentComponentExtensions.GetMorale(this.Agent);
			if (!this.Agent.IsUsingGameObject && morale > 70f && this._agentNavalComponent.SteppedShip != null)
			{
				float randomFloat = MBRandom.RandomFloat;
				if (this._isConnectedToEnemyWithoutBridges)
				{
					if (randomFloat < 0.33f)
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Invite, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					else if (randomFloat < 0.66f)
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Invite2, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					else
					{
						this.TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts.Point, 0.1f + MBRandom.RandomFloat * 1.5f, 0.1f, false);
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000387E4 File Offset: 0x000369E4
		private bool DecideTaunt()
		{
			bool result = false;
			if (this.Agent.IsAIControlled)
			{
				result = this.DecideBoardingTaunts();
			}
			return result;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00038808 File Offset: 0x00036A08
		public override void OnTickParallel(float dt)
		{
			this._tauntTimer += dt;
			this._tauntDelayTimer += dt;
			if (this._tauntTimer >= this._tauntCooldown)
			{
				this.DecideTaunt();
				this._tauntTimer = 0f;
			}
			this.ExecuteTaunt();
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00038858 File Offset: 0x00036A58
		public override void OnTick(float dt)
		{
			if (!Mission.Current.MissionEnded && this.Agent.IsAIControlled && this.Agent.Formation == null && this.Agent.HumanAIComponent.GetCurrentlyMovingGameObject() == null && !this.Agent.IsUsingGameObject && this._agentNavalComponent.SteppedShip != null && this._agentNavalComponent.SteppedShip.FireHitPoints <= 0f)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._agentNavalComponent.SteppedShip.ShipAttachmentMachines)
				{
					if (!shipAttachmentMachine.PilotStandingPoint.HasAIMovingTo && shipAttachmentMachine.PilotAgent == null && shipAttachmentMachine.CurrentAttachment == null)
					{
						AgentComponentExtensions.AIMoveToGameObjectEnable(this.Agent, shipAttachmentMachine.PilotStandingPoint, shipAttachmentMachine, 2);
						break;
					}
				}
			}
			this._barkTimer += dt;
			this._barkDelayTimer += dt;
			this._checkBridgesAndTargetingAgentTimer += dt;
			this.ExecuteBark();
			if (this._checkBridgesAndTargetingAgentTimer >= 3f)
			{
				this._isConnectedToEnemyWithoutBridges = (this._agentNavalComponent.SteppedShip != null && this._agentNavalComponent.SteppedShip.GetIsConnectedToEnemyWithoutBridges());
				this._checkBridgesAndTargetingAgentTimer = 0f;
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000389CC File Offset: 0x00036BCC
		private void ExecuteTaunt()
		{
			if (this._tauntFired && this._tauntDelayTimer >= this._tauntDelay)
			{
				this.Agent.SetActionChannel(1, ref this._currentActionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				this._tauntDelayTimer = 0f;
				this._tauntFired = false;
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00038A38 File Offset: 0x00036C38
		private void ExecuteBark()
		{
			if (this._barkFired && this._barkDelayTimer >= this._barkDelay)
			{
				this.Agent.MakeVoice(this._currentVoiceType, 2);
				this._barkDelayTimer = 0f;
				this._barkFired = false;
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00038A74 File Offset: 0x00036C74
		public void TryToTriggerTaunt(AgentNavalAIComponent.AgentNavalTaunts navalTaunt, float delay, float chanceToTrigger = 1f, bool makeTimerZeroIfSuccessful = false)
		{
			if (chanceToTrigger >= MBRandom.RandomFloat && !this.Agent.IsInBeingStruckAction && this.Agent.IsOnLand() && (makeTimerZeroIfSuccessful || (this._tauntTimer >= this._tauntCooldown && !this._tauntFired)) && !this.UnderMeleeAttack(1f) && !this.UnderRangedAttack(1f) && !this.RangeAttacking(1f) && !this.MeleeAttacking(1f))
			{
				this._currentActionIndexCache = this.SelectActionForTaunt(navalTaunt);
				this._tauntDelay = delay;
				if (makeTimerZeroIfSuccessful)
				{
					this.Agent.SetActionChannel(1, ref this._currentActionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					this._tauntFired = false;
					return;
				}
				this._tauntDelayTimer = 0f;
				this._tauntFired = true;
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00038B74 File Offset: 0x00036D74
		public void TryToTriggerBark(SkinVoiceManager.SkinVoiceType voiceType, float delay, float chanceToTrigger = 1f, bool makeTimerZeroIfSuccessful = false)
		{
			if (this._barkTimer >= 1.5f && chanceToTrigger >= MBRandom.RandomFloat && (Mission.Current.MainAgent == null || Mission.Current.MainAgent.Position.DistanceSquared(this.Agent.Position) < 625f))
			{
				this._barkTimer = 0f;
				this._barkDelay = delay;
				this._barkDelayTimer = 0f;
				this._currentVoiceType = voiceType;
				if (makeTimerZeroIfSuccessful)
				{
					this.Agent.MakeVoice(this._currentVoiceType, 2);
					this._barkFired = false;
					return;
				}
				this._barkFired = true;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00038C1C File Offset: 0x00036E1C
		private ActionIndexCache SelectActionForTaunt(AgentNavalAIComponent.AgentNavalTaunts navalTaunt)
		{
			ActionIndexCache result = ActionIndexCache.act_none;
			EquipmentIndex primaryWieldedItemIndex = this.Agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = this.Agent.GetOffhandWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex != -1) ? this.Agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem : null;
			WeaponComponentData weaponComponentData2 = (offhandWieldedItemIndex != -1) ? this.Agent.Equipment[offhandWieldedItemIndex].CurrentUsageItem : null;
			bool hasMount = this.Agent.HasMount;
			bool isLeftStance = this.Agent.GetIsLeftStance();
			int num = -1;
			switch (navalTaunt)
			{
			case AgentNavalAIComponent.AgentNavalTaunts.Invite:
				if (weaponComponentData2 != null && weaponComponentData2.IsShield)
				{
					num = TauntUsageManager.Instance.GetIndexOfAction("taunt_13");
				}
				else
				{
					num = TauntUsageManager.Instance.GetIndexOfAction("taunt_10");
				}
				break;
			case AgentNavalAIComponent.AgentNavalTaunts.Invite2:
				num = TauntUsageManager.Instance.GetIndexOfAction("taunt_11");
				break;
			case AgentNavalAIComponent.AgentNavalTaunts.Point:
				num = TauntUsageManager.Instance.GetIndexOfAction("taunt_17");
				break;
			}
			if (num != -1)
			{
				result = ActionIndexCache.Create(TauntUsageManager.Instance.GetAction(num, isLeftStance, !hasMount, weaponComponentData, weaponComponentData2));
			}
			return result;
		}

		// Token: 0x040004CD RID: 1229
		private const float CheckBridgeAndTargetingAgentCooldown = 3f;

		// Token: 0x040004CE RID: 1230
		private const float BarkCooldown = 1.5f;

		// Token: 0x040004CF RID: 1231
		private const float MissionStartTauntWaitTime = 10f;

		// Token: 0x040004D0 RID: 1232
		private const float LowMoraleThreshold = 30f;

		// Token: 0x040004D1 RID: 1233
		private const float MediumMoraleThreshold = 70f;

		// Token: 0x040004D2 RID: 1234
		private const float HighMoraleThreshold = 100f;

		// Token: 0x040004D3 RID: 1235
		private float _tauntTimer;

		// Token: 0x040004D4 RID: 1236
		private float _barkTimer;

		// Token: 0x040004D5 RID: 1237
		private float _checkBridgesAndTargetingAgentTimer;

		// Token: 0x040004D6 RID: 1238
		private float _tauntCooldown = 12f + MBRandom.RandomFloat * 2f;

		// Token: 0x040004D7 RID: 1239
		private float _tauntDelayTimer;

		// Token: 0x040004D8 RID: 1240
		private float _barkDelayTimer;

		// Token: 0x040004D9 RID: 1241
		private float _tauntDelay;

		// Token: 0x040004DA RID: 1242
		private float _barkDelay;

		// Token: 0x040004DB RID: 1243
		private bool _tauntFired;

		// Token: 0x040004DC RID: 1244
		private bool _barkFired;

		// Token: 0x040004DD RID: 1245
		private AgentNavalComponent _agentNavalComponent;

		// Token: 0x040004DE RID: 1246
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040004DF RID: 1247
		private ActionIndexCache _currentActionIndexCache;

		// Token: 0x040004E0 RID: 1248
		private SkinVoiceManager.SkinVoiceType _currentVoiceType;

		// Token: 0x040004E1 RID: 1249
		private bool _isConnectedToEnemyWithoutBridges;

		// Token: 0x020001CC RID: 460
		public enum AgentNavalTaunts
		{
			// Token: 0x04000D13 RID: 3347
			Invite,
			// Token: 0x04000D14 RID: 3348
			Invite2,
			// Token: 0x04000D15 RID: 3349
			Point
		}
	}
}
