using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002A RID: 42
	public class NavalStorylineAlleyFightMissionController : MissionLogic
	{
		// Token: 0x06000208 RID: 520 RVA: 0x0000E110 File Offset: 0x0000C310
		public override void EarlyStart()
		{
			base.EarlyStart();
			base.Mission.Teams.Add(0, Clan.PlayerClan.Color, Clan.PlayerClan.Color2, Clan.PlayerClan.Banner, true, false, true);
			base.Mission.Teams.Add(1, NavalStorylineData.CorsairBanner.GetPrimaryColor(), NavalStorylineData.CorsairBanner.GetSecondaryColor(), NavalStorylineData.CorsairBanner, true, false, true);
			base.Mission.PlayerTeam = base.Mission.DefenderTeam;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000E19C File Offset: 0x0000C39C
		public override void OnMissionTick(float dt)
		{
			if (!this._isMissionInitialized)
			{
				this._isMissionInitialized = true;
				this.UpdateEntityReferences();
				Team team = Mission.GetTeam(0);
				Formation formation = team.GetFormation(0);
				Mission.GetTeam(2);
				this.SpawnPlayer();
				GameEntity spawnPoint = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_gangradir"));
				this.SpawnGangradir(spawnPoint);
				this.SpawnEnemyTroop("sp_thug_1", "act_argue_trio_right");
				this.SpawnEnemyTroop("sp_thug_2", "act_argue_trio_middle_2");
				this.SpawnEnemyTroop("sp_thug_3", "act_argue_trio_left");
				team.SetPlayerRole(true, true);
				formation.PlayerOwner = Agent.Main;
				Mission.Current.OnDeploymentFinished();
			}
			if (this._willGangradirBecomeVulnerable)
			{
				this._gangradirInvulnerabilityTimer += dt;
				if (this._gangradirInvulnerabilityTimer >= this._gangradirInvulnerabilityDurationAfterCinematic)
				{
					this._gangradirAgent.ToggleInvulnerable();
					this._willGangradirBecomeVulnerable = false;
				}
			}
			if (this._shoulStartOutroConversation)
			{
				this._speechDelayTimer += dt;
				if (this._speechDelayTimer >= 1.5f)
				{
					this._shoulStartOutroConversation = false;
					this.TriggerCombatEnd();
				}
			}
			if (this._shouldShowEndNotification)
			{
				GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
				this.ShowNotification(GameTexts.FindText("str_battle_won_press_tab_to_view_results", null), null);
				this._shouldShowEndNotification = false;
			}
			if (this._shouldShowBanterNotifications)
			{
				this._banterNotificationTimer += dt;
				if (this._banterNotificationTimer > 12f)
				{
					this._banterNotificationTimer = 0f;
					TextObject text = this._banterLines[this._banterLineIndex];
					this.ShowNotification(text, Extensions.GetRandomElement<Agent>(base.Mission.Teams.PlayerEnemy.ActiveAgents).Character);
					this._banterLineIndex = (this._banterLineIndex + 1) % this._banterLines.Count;
				}
			}
			if (this._isEnemyAttackToPlayerQueued)
			{
				this._enemyAttackToPlayerTimer += dt;
				if (this._enemyAttackToPlayerTimer >= this._enemyAttackToPlayerDuration)
				{
					this._isEnemyAttackToPlayerQueued = false;
					Agent randomElement = Extensions.GetRandomElement<Agent>(base.Mission.PlayerEnemyTeam.ActiveAgents);
					if (randomElement != null)
					{
						this._directedEnemyAgent = randomElement;
					}
				}
			}
			if (this._directedEnemyAgent != null && this._directedEnemyAgent.IsActive())
			{
				if (this._directedEnemyAgent.Position.DistanceSquared(Agent.Main.Position) <= 1f)
				{
					this._directedEnemyAgent.ClearTargetFrame();
					this._directedEnemyAgent = null;
					return;
				}
				WorldPosition worldPosition;
				worldPosition..ctor(base.Mission.Scene, Agent.Main.Position);
				this._directedEnemyAgent.SetScriptedPosition(ref worldPosition, false, 8);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000E443 File Offset: 0x0000C643
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000E45B File Offset: 0x0000C65B
		public void OnCinematicStarted()
		{
			this._shouldShowBanterNotifications = false;
			Mission.Current.SetMissionMode(9, true);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000E474 File Offset: 0x0000C674
		public void StartFight()
		{
			Mission.Current.SetMissionMode(2, true);
			this._willGangradirBecomeVulnerable = true;
			foreach (Agent agent in base.Mission.Teams.PlayerEnemy.ActiveAgents)
			{
				agent.ToggleInvulnerable();
			}
			this.OnTeamAgentsShouldAttack(base.Mission.Teams.Player);
			this.OnTeamAgentsShouldAttack(base.Mission.Teams.PlayerEnemy);
			base.Mission.PlayerTeam.MasterOrderController.SelectAllFormations(false);
			base.Mission.PlayerTeam.MasterOrderController.SetOrder(4);
			this._isEnemyAttackToPlayerQueued = true;
			this.ShowNotification(new TextObject("{=6zHJnnil}Hey you! Stranger! Would you like to help an old man drive off a few stray dogs here?", null), NavalStorylineData.Gangradir.CharacterObject);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000E560 File Offset: 0x0000C760
		private void SpawnPlayer()
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_player"));
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new SimpleAgentOrigin(Hero.MainHero.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(false).Formation(formation);
			Mission.Current.SpawnAgent(agentBuildData3, false).Controller = 2;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000E640 File Offset: 0x0000C840
		private void SpawnGangradir(GameEntity spawnPoint)
		{
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("item_set_gangradir_alleyfight");
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gangradir.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Gangradir.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = spawnPoint.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = spawnPoint.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(false).Equipment(@object.DefaultEquipment);
			this._gangradirAgent = Mission.Current.SpawnAgent(agentBuildData3, false);
			MBActionSet actionSet = MBGlobals.GetActionSet("as_human_hideout_bandit");
			AnimationSystemData animationSystemData = MonsterExtensions.FillAnimationSystemData(agentBuildData3.AgentMonster, actionSet, NavalStorylineData.Gangradir.CharacterObject.GetStepSize(), false);
			this._gangradirAgent.SetActionSet(ref animationSystemData);
			this._gangradirAgent.SetActionChannel(0, ref ActionIndexCache.act_argue_trio_middle, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			UsableMachine firstScriptOfType = spawnPoint.GetFirstScriptOfType<UsableMachine>();
			if (firstScriptOfType != null)
			{
				StandingPoint standingPoint = firstScriptOfType.StandingPoints.FirstOrDefault<StandingPoint>();
				this._gangradirAgent.UseGameObject(standingPoint, -1);
			}
			this._gangradirAgent.ToggleInvulnerable();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		private void SpawnEnemyTroop(string spawnPointId, string animationId)
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("naval_storyline_alley_fight_enemy");
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointId));
			Vec3 globalPosition = gameEntity.GlobalPosition;
			Vec2 asVec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData = new AgentBuildData(@object).TroopOrigin(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(ref globalPosition).InitialDirection(ref asVec).NoHorses(true).NoWeapons(false).Banner(NavalStorylineData.CorsairBanner);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData, false);
			MBActionSet actionSet = MBGlobals.GetActionSet("as_human_hideout_bandit");
			AnimationSystemData animationSystemData = MonsterExtensions.FillAnimationSystemData(agentBuildData.AgentMonster, actionSet, @object.GetStepSize(), false);
			agent.SetActionSet(ref animationSystemData);
			ActionIndexCache actionIndexCache = ActionIndexCache.Create(animationId);
			agent.SetActionChannel(0, ref actionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			StandingPoint standingPoint = gameEntity.GetFirstScriptOfType<UsableMachine>().StandingPoints.FirstOrDefault<StandingPoint>();
			agent.UseGameObject(standingPoint, -1);
			for (int i = 0; i < 50; i++)
			{
				agent.TickActionChannels(0.1f);
			}
			agent.ToggleInvulnerable();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000E90C File Offset: 0x0000CB0C
		private void OnTeamAgentsShouldAttack(Team team)
		{
			foreach (Agent agent in team.ActiveAgents)
			{
				AgentFlag agentFlags = agent.GetAgentFlags();
				agent.SetAgentFlags(agentFlags | 65536);
				CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
				AgentNavigator agentNavigator = component.AgentNavigator;
				if (agentNavigator == null)
				{
					agentNavigator = component.CreateAgentNavigator();
					agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>().AddBehavior<FightBehavior>();
				}
				agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>().SetScriptedBehavior<FightBehavior>();
				agent.SetAlarmState(3);
				if (agent.IsUsingGameObject)
				{
					agent.StopUsingGameObject(true, 1);
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000E9B8 File Offset: 0x0000CBB8
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (Extensions.IsEmpty<Agent>(base.Mission.PlayerEnemyTeam.ActiveAgents))
			{
				this.OnEnemyTeamDefeated();
				return;
			}
			if (Extensions.IsEmpty<Agent>(base.Mission.PlayerTeam.ActiveAgents) || affectedAgent.IsMainAgent)
			{
				this.OnPlayerTeamDefeated();
				if (affectedAgent.IsMainAgent)
				{
					base.Mission.EndMission();
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000EA1B File Offset: 0x0000CC1B
		private void OnEnemyTeamDefeated()
		{
			this._shoulStartOutroConversation = true;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000EA24 File Offset: 0x0000CC24
		private void TriggerCombatEnd()
		{
			this._gangradirAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>().IsActive = false;
			base.Mission.GetMissionBehavior<NavalStorylineAlleyFightCinematicController>().OnFightEnded();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000EA54 File Offset: 0x0000CC54
		public void SetupConversation()
		{
			if (Agent.Main == null || !Agent.Main.IsActive())
			{
				this.SpawnPlayer();
			}
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("conversation_ally"));
			GameEntity gameEntity2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("conversation_player"));
			if (this._gangradirAgent == null || !this._gangradirAgent.IsActive())
			{
				this.SpawnGangradir(gameEntity);
			}
			if (gameEntity != null && gameEntity2 != null)
			{
				this._gangradirAgent.TeleportToPosition(gameEntity.GlobalPosition);
				this._gangradirAgent.SetTargetPosition(gameEntity.GlobalPosition.AsVec2);
				Agent.Main.TeleportToPosition(gameEntity2.GlobalPosition);
				Agent.Main.TryToSheathWeaponInHand(1, 1);
				Agent.Main.TryToSheathWeaponInHand(0, 1);
				Agent.Main.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				Agent.Main.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gangradirAgent.TryToSheathWeaponInHand(1, 1);
				this._gangradirAgent.TryToSheathWeaponInHand(0, 1);
				this._gangradirAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gangradirAgent.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				Vec3 vec = Agent.Main.Position - this._gangradirAgent.Position;
				base.Mission.GetMissionBehavior<NavalStorylineAlleyFightCinematicController>().OnConversationSetup(-vec);
				Agent gangradirAgent = this._gangradirAgent;
				Vec2 vec2 = vec.AsVec2;
				vec2 = vec2.Normalized();
				gangradirAgent.SetMovementDirection(ref vec2);
				this._gangradirAgent.Controller = 0;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000ECA2 File Offset: 0x0000CEA2
		public void StartPostFightConversation()
		{
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._gangradirAgent, base.Mission.MainAgent, true);
			Mission.Current.SetMissionMode(1, true);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000ECD1 File Offset: 0x0000CED1
		private void ShowNotification(TextObject text, BasicCharacterObject speaker)
		{
			MBInformationManager.AddQuickInformation(text, 0, speaker, NavalStorylineData.Gangradir.CharacterObject.FirstCivilianEquipment, "");
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000ECEF File Offset: 0x0000CEEF
		private void OnPlayerTeamDefeated()
		{
			this._isMissionFailed = true;
			this._shouldShowEndNotification = true;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000ECFF File Offset: 0x0000CEFF
		public CharacterObject GetEnemyCharacterObject()
		{
			return Campaign.Current.ObjectManager.GetObject<CharacterObject>("naval_storyline_alley_fight_enemy");
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000ED15 File Offset: 0x0000CF15
		public void OnConversationEnded()
		{
			Mission.Current.EndMission();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000ED24 File Offset: 0x0000CF24
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool result = false;
			if (this._isMissionFailed)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				result = true;
			}
			return result;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000ED4B File Offset: 0x0000CF4B
		protected override void OnEndMission()
		{
			CampaignInformationManager.ClearAllDialogNotifications(true);
		}

		// Token: 0x04000137 RID: 311
		private const string EnemyTroopStringId = "naval_storyline_alley_fight_enemy";

		// Token: 0x04000138 RID: 312
		private const float SpeechDelayAfterCombatDuration = 1.5f;

		// Token: 0x04000139 RID: 313
		private const float BanterNotificationRepeatDuration = 12f;

		// Token: 0x0400013A RID: 314
		private const string GangradirEquipmentId = "item_set_gangradir_alleyfight";

		// Token: 0x0400013B RID: 315
		private bool _isMissionInitialized;

		// Token: 0x0400013C RID: 316
		private bool _isMissionFailed;

		// Token: 0x0400013D RID: 317
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x0400013E RID: 318
		private Agent _gangradirAgent;

		// Token: 0x0400013F RID: 319
		private bool _willGangradirBecomeVulnerable;

		// Token: 0x04000140 RID: 320
		private float _gangradirInvulnerabilityTimer;

		// Token: 0x04000141 RID: 321
		private float _gangradirInvulnerabilityDurationAfterCinematic = 10f;

		// Token: 0x04000142 RID: 322
		private bool _shouldShowEndNotification;

		// Token: 0x04000143 RID: 323
		private bool _shouldShowBanterNotifications = true;

		// Token: 0x04000144 RID: 324
		private float _banterNotificationTimer = 12f;

		// Token: 0x04000145 RID: 325
		private int _banterLineIndex;

		// Token: 0x04000146 RID: 326
		private List<TextObject> _banterLines = new List<TextObject>
		{
			new TextObject("{=kDQXVwSJ}Hey old man! We want a word.", null),
			new TextObject("{=J3eXaYJs}Don't worry - we just want to talk to you.", null),
			new TextObject("{=q7cvwXab}We're not going to hurt you.", null),
			new TextObject("{=aneZwbHJ}Easy there, grandpa. Hand off your sword hilt.", null)
		};

		// Token: 0x04000147 RID: 327
		private bool _shoulStartOutroConversation;

		// Token: 0x04000148 RID: 328
		private float _speechDelayTimer;

		// Token: 0x04000149 RID: 329
		private bool _isEnemyAttackToPlayerQueued;

		// Token: 0x0400014A RID: 330
		private float _enemyAttackToPlayerTimer;

		// Token: 0x0400014B RID: 331
		private float _enemyAttackToPlayerDuration = 3f;

		// Token: 0x0400014C RID: 332
		private Agent _directedEnemyAgent;
	}
}
