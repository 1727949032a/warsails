using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Captivity;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002B RID: 43
	public class NavalStorylineCaptivityMissionController : MissionLogic
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000EDE9 File Offset: 0x0000CFE9
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000EDF1 File Offset: 0x0000CFF1
		public MissionShip MissionShip { get; private set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000EDFA File Offset: 0x0000CFFA
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000EE02 File Offset: 0x0000D002
		public bool IsPlayerFree { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000EE0B File Offset: 0x0000D00B
		public bool HasTalkedToGangradir
		{
			get
			{
				return this._hasTalkedToGangradir;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000EE13 File Offset: 0x0000D013
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000EE1B File Offset: 0x0000D01B
		public bool WasPlayerKnockedOut { get; private set; }

		// Token: 0x06000224 RID: 548 RVA: 0x0000EE24 File Offset: 0x0000D024
		public NavalStorylineCaptivityMissionController(CharacterObject allyCharacter, BasicCharacterObject enemyCharacter, CharacterObject crewCharacter)
		{
			this._allyCharacterObject = allyCharacter;
			this._enemyCharacterObject = enemyCharacter;
			this._crewCharacterObject = crewCharacter;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000EEB2 File Offset: 0x0000D0B2
		public bool IsInitialized()
		{
			return this._missionInitializationPeriod > 1;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000EEC0 File Offset: 0x0000D0C0
		public override void OnMissionTick(float dt)
		{
			if (this._missionInitializationPeriod == 0)
			{
				if (!SailWindProfile.IsSailWindProfileInitialized)
				{
					SailWindProfile.InitializeProfile();
				}
				this._missionInitializationPeriod++;
				this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
				this.UpdateEntityReferences();
				base.Mission.PlayerTeam.DisableDetachmentTicking();
				base.Mission.Scene.SetWaterStrength(0f);
				this.MissionShip = this.CreateShip();
				this.UpdateEntityReferences();
				this.CategorizeOars();
				this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(false);
				this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(false);
				this.MissionShip.SetController(ShipControllerType.AI, false);
				this.MissionShip.SetCustomSailSetting(true, SailInput.Raised);
				AIShipController aicontroller = this.MissionShip.AIController;
				Vec2 vec = this.MissionShip.GameEntity.GetGlobalFrame().rotation.f.AsVec2 * 10f;
				aicontroller.SetTargetPosition(vec, false);
				GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_wind"));
				if (gameEntity != null)
				{
					Vec3 f = gameEntity.GetGlobalFrame().rotation.f;
					Vec2 vec2 = f.AsVec2.Normalized() * 1.1f;
					Mission.Current.Scene.SetGlobalWindStrengthVector(ref vec2);
				}
				base.Mission.Scene.SetWaterStrength(1f);
				Mission.Current.OnDeploymentFinished();
			}
			else if (this._missionInitializationPeriod == 1)
			{
				this._missionInitializationPeriod++;
				this.SpawnPlayerAgent();
				this.SpawnAllyAgent();
				this.SpawnEnemyAgents();
				this.SpawnCrewAgents();
				this.SpawnWeapon();
				this.InitializeUsableMachines();
				this.SetOarForceMultipliers(0.01f);
				this.MissionShip.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection((-this.MissionShip.GameEntity.GetGlobalFrame().rotation.f).AsVec2));
				TextObject textObject = new TextObject("{=lRLE9fpA}{PLAYER.NAME}! Your chain is loose. It's now or never! Get up and strike them down!", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "PLAYER", Hero.MainHero.CharacterObject, false);
				CampaignInformationManager.AddDialogLine(textObject, this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
				CaptivityEscapeCaptivityObjective captivityEscapeCaptivityObjective = new CaptivityEscapeCaptivityObjective(Mission.Current, this);
				this._missionObjectiveLogic.StartObjective(captivityEscapeCaptivityObjective);
			}
			this.CheckEnemyAlarmedState();
			this.CheckIfCrewmenAreNearby();
			if (this._isPlayerTinkeringWithTheBindsMachine)
			{
				this.CheckIfPlayerIsReleasedFromOar();
			}
			if (this._hasSavedOarsmen && !this._hasTalkedToGangradir)
			{
				this._speechDelayTimer += dt;
				if (!this._isConversationSetupInProgress && this._speechDelayTimer > 0.75f)
				{
					this.SetupPostFightConversation();
				}
				if (this._speechDelayTimer > 1.75f)
				{
					this.StartPostFightConversation();
					this.ReenableAllOars();
				}
			}
			if (this._allScatteredCrewMembersAreSaved && !this._hasTalkedToGangradirOutro)
			{
				this._outroSpeechDelayTimer += dt;
				if (!this._isConversationSetupInProgress && this._outroSpeechDelayTimer > 0.75f)
				{
					this.SetupSavedCrewConversation();
				}
				if (this._outroSpeechDelayTimer > 1.75f)
				{
					this.StartSavedCrewConversation();
				}
			}
			if (this.HasTalkedToGangradir)
			{
				if (this.MissionShip.ShipOrder.OarsmenLevel > 0)
				{
					foreach (Agent agent in this._crewAgents)
					{
						if (agent.IsActive())
						{
							this.MakeAgentUseAssignedOarMachine(agent);
						}
					}
					foreach (Agent agent2 in this._savedScatteredAgents)
					{
						if (agent2.IsActive() && agent2 != this._crewConversationAgent)
						{
							this.MakeAgentUseAssignedOarMachine(agent2);
						}
					}
					if (!this._allScatteredCrewMembersAreSaved && !Campaign.Current.ConversationManager.IsAgentInConversation(this._gangradirAgent))
					{
						this.MakeAgentUseAssignedOarMachine(this._gangradirAgent);
					}
				}
				int oarsmenLevel = this.MissionShip.ShipOrder.OarsmenLevel;
				if (this._previousOarsmenLevel != oarsmenLevel)
				{
					this.OnOarsmenLevelChanged(oarsmenLevel);
					this._previousOarsmenLevel = oarsmenLevel;
				}
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000F35C File Offset: 0x0000D55C
		private void MakeAgentUseAssignedOarMachine(Agent agent)
		{
			if (!agent.IsDetachedFromFormation)
			{
				ShipOarMachine oarMachineToUse;
				this._oarAssignments.TryGetValue(agent, out oarMachineToUse);
				if (oarMachineToUse == null)
				{
					oarMachineToUse = this.GetOarMachineToUse();
					if (oarMachineToUse != null)
					{
						this._oarAssignments.Add(agent, oarMachineToUse);
					}
				}
				if (!oarMachineToUse.IsDisabledForBattleSideAI(agent.Team.Side))
				{
					oarMachineToUse.AddAgentAtSlotIndex(agent, 0);
				}
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		private void CheckIfCrewmenAreNearby()
		{
			if (this._hasSavedOarsmen && !this._allScatteredCrewMembersAreSaved && this._scatteredCrew.Count > 0)
			{
				Vec3 origin = this.MissionShip.GlobalFrame.origin;
				for (int i = this._scatteredCrew.Count - 1; i >= 0; i--)
				{
					ValueTuple<Agent, bool> valueTuple = this._scatteredCrew[i];
					Agent item = valueTuple.Item1;
					if (this.MissionShip.GetIsAgentOnShip(item) && item.CurrentlyUsedGameObject == null)
					{
						this._scatteredCrew.RemoveAt(i);
						this._savedScatteredAgents.Add(item);
						if (this._savedScatteredAgents.Count == 2)
						{
							this.OnFirstHighlightClearedEvent();
							this.OnFirstHighlightCleared();
						}
						if (this._savedScatteredAgents.Count == this._saveTargetAgentCount)
						{
							this.OnAllCrewSaved();
						}
					}
					else if (!valueTuple.Item2 && origin.DistanceSquared(valueTuple.Item1.Position) <= 900f)
					{
						this._scatteredCrew[i] = new ValueTuple<Agent, bool>(valueTuple.Item1, true);
						valueTuple.Item1.ClearTargetFrame();
						valueTuple.Item1.Formation = base.Mission.PlayerTeam.GetFormation(0);
						this.MissionShip.SetShipClimbingOrderStandAloneTickingActive(true);
						NavalAgentsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
						missionBehavior.AddAgentToShip(valueTuple.Item1, this.MissionShip);
						missionBehavior.TransferAgentToShip(valueTuple.Item1, this.MissionShip);
						this.OnPlayerReachedFirstZone();
					}
				}
				if (!this._allScatteredCrewMembersAreSaved)
				{
					if (this._spawnZone1.GlobalPosition.DistanceSquared(origin) <= 900f)
					{
						this._entities.First((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(false);
					}
					if (this._spawnZone2.GlobalPosition.DistanceSquared(origin) <= 900f)
					{
						this._entities.First((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(false);
					}
				}
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000F5E9 File Offset: 0x0000D7E9
		private void UpdateEntityReferences()
		{
			this._entities.Clear();
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000F60C File Offset: 0x0000D80C
		private void CheckEnemyAlarmedState()
		{
			foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
			{
				if (!agent.IsAlarmed())
				{
					foreach (Agent agent2 in base.Mission.PlayerTeam.ActiveAgents)
					{
						bool flag = agent.GetComponent<CampaignAgentComponent>().AgentNavigator.CanSeeAgent(agent2);
						float num = agent.Position.DistanceSquared(agent2.Position);
						if (num <= 5f || (num <= 10f && flag))
						{
							this.OnAgentEntersFight(agent, agent2);
						}
					}
				}
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000F704 File Offset: 0x0000D904
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = this._isFinalized;
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000F710 File Offset: 0x0000D910
		private MissionShip CreateShip()
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawnpoint_ship"));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			Team team = Mission.GetTeam(0);
			Formation formation = team.GetFormation(0);
			Ship shipOrigin = PartyBase.MainParty.Ships.FirstOrDefault((Ship s) => s.ShipHull.StringId == "ship_knarr_storyline") ?? PartyBase.MainParty.Ships.First<Ship>();
			MissionShip missionShip = missionBehavior.SpawnShip(shipOrigin, globalFrame, team, formation, false, 8, true);
			missionShip.ShipOrder.SetOrderOarsmenLevel(2);
			missionShip.SetShipOrderActive(false);
			return missionShip;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000F818 File Offset: 0x0000DA18
		private void SpawnPlayerAgent()
		{
			ShipOarMachine firstScriptOfType = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("target_player")).Parent.GetFirstScriptOfType<ShipOarMachine>();
			firstScriptOfType.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, true));
			this._oarUsedByPlayer = firstScriptOfType;
			WeakGameEntity gameEntity = this._oarUsedByPlayer.PilotStandingPoint.GameEntity;
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("item_set_player_captivity");
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(true).Formation(formation).Equipment(@object.DefaultEquipment);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false);
			agent.Controller = 2;
			agent.UseGameObject(this._oarUsedByPlayer.PilotStandingPoint, -1);
			this._oarUsedByPlayer.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000F978 File Offset: 0x0000DB78
		private void SpawnAllyAgent()
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("target_ally"));
			this._oarUsedByAlly = gameEntity.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_ally")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType.SetOarMachine(this._oarUsedByAlly);
			this._agentBindMachines.Add(firstScriptOfType);
			WeakGameEntity gameEntity2 = this._oarUsedByAlly.PilotStandingPoint.GameEntity;
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("item_set_gangradir_captivity");
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			AgentBuildData agentBuildData = new AgentBuildData(this._allyCharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, this._allyCharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity2.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = gameEntity2.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(false).Equipment(@object.DefaultEquipment).Formation(formation);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false);
			this._gangradirAgent = agent;
			this.OnAgentAssignedToOarOnSpawn(agent, this._oarUsedByAlly);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		private Agent SpawnAllyCrewAgent(Vec3 globalPosition, Vec2 globalDirection)
		{
			AgentBuildData agentBuildData = new AgentBuildData(this._crewCharacterObject).TroopOrigin(new SimpleAgentOrigin(this._crewCharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam).InitialPosition(ref globalPosition).InitialDirection(ref globalDirection).NoHorses(true).NoWeapons(false);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData, false);
			agent.GetComponent<AgentNavalComponent>().SetCanDrown(false);
			agent.SetTargetPosition(agent.Position.AsVec2);
			VisualTrackerMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<VisualTrackerMissionBehavior>();
			if (missionBehavior != null)
			{
				missionBehavior.RegisterLocalOnlyObject(agent);
			}
			return agent;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000FB9C File Offset: 0x0000DD9C
		private void SpawnEnemyAgents()
		{
			foreach (GameEntity gameEntity in (from t in this._entities
			where t.HasTag("spawnpoint_guard")
			select t).ToList<GameEntity>())
			{
				AgentBuildData agentBuildData = new AgentBuildData(this._enemyCharacterObject).TroopOrigin(new SimpleAgentOrigin(this._enemyCharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam);
				Vec3 globalPosition = gameEntity.GlobalPosition;
				AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
				Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false);
				CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
				if (component.AgentNavigator == null)
				{
					component.CreateAgentNavigator();
				}
				string text = "act_drunk_trio_right";
				if (gameEntity.HasTag("guard_1"))
				{
					text = "act_drunk_trio_middle";
				}
				else if (gameEntity.HasTag("guard_2"))
				{
					text = "act_drunk_trio_left";
				}
				else if (gameEntity.HasTag("guard_3"))
				{
					text = "act_drunk_trio_right";
				}
				MBActionSet actionSet = MBGlobals.GetActionSet("as_human_hideout_bandit");
				AnimationSystemData animationSystemData = MonsterExtensions.FillAnimationSystemData(agentBuildData3.AgentMonster, actionSet, NavalStorylineData.Gangradir.CharacterObject.GetStepSize(), false);
				agent.SetActionSet(ref animationSystemData);
				int num = 0;
				ActionIndexCache actionIndexCache = ActionIndexCache.Create(text);
				agent.SetActionChannel(num, ref actionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000FD74 File Offset: 0x0000DF74
		private void SpawnCrewAgents()
		{
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_1"));
			ShipOarMachine firstScriptOfType = gameEntity.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType2 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_1")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType2.SetOarMachine(firstScriptOfType);
			this._agentBindMachines.Add(firstScriptOfType2);
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_2"));
			ShipOarMachine firstScriptOfType3 = gameEntity2.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType4 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_2")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType4.SetOarMachine(firstScriptOfType3);
			this._agentBindMachines.Add(firstScriptOfType4);
			GameEntity gameEntity3 = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_3"));
			ShipOarMachine firstScriptOfType5 = gameEntity3.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType6 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_3")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType6.SetOarMachine(firstScriptOfType5);
			this._agentBindMachines.Add(firstScriptOfType6);
			foreach (GameEntity gameEntity4 in new GameEntity[]
			{
				gameEntity,
				gameEntity2,
				gameEntity3
			})
			{
				PartyBase.MainParty.AddMember(this._crewCharacterObject, 1, 0);
				Formation formation = base.Mission.PlayerTeam.GetFormation(0);
				AgentBuildData agentBuildData = new AgentBuildData(this._crewCharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, this._crewCharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
				Vec3 globalPosition = gameEntity4.GlobalPosition;
				AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
				Vec2 vec = gameEntity4.GetGlobalFrame().rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref vec).NoHorses(true).NoWeapons(false).Formation(formation);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false);
				this._crewAgents.Add(agent);
				ShipOarMachine firstScriptOfType7 = gameEntity4.Parent.GetFirstScriptOfType<ShipOarMachine>();
				this.OnAgentAssignedToOarOnSpawn(agent, firstScriptOfType7);
				this._spawnedOarsmenCount++;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00010026 File Offset: 0x0000E226
		private void OnAgentAssignedToOarOnSpawn(Agent agent, ShipOarMachine oarMachine)
		{
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, false);
			}
			agent.Detachment = oarMachine;
			agent.UseGameObject(oarMachine.PilotStandingPoint, -1);
			this._oarAssignments.Add(agent, oarMachine);
			oarMachine.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00010064 File Offset: 0x0000E264
		private void SpawnWeapon()
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("pickup_weapon"));
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("shackle");
			MissionWeapon missionWeapon;
			missionWeapon..ctor(@object, null, null);
			this._weaponEntity = Mission.Current.SpawnWeaponWithNewEntity(ref missionWeapon, 8, gameEntity.GetGlobalFrame()).GetFirstScriptOfType<SpawnedItemEntity>();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000100D4 File Offset: 0x0000E2D4
		public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			if (userAgent.IsPlayerControlled)
			{
				this.OnMarkedObjectStatusChangedEvent();
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000100EC File Offset: 0x0000E2EC
		public override void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			if (this._isFinalized)
			{
				return;
			}
			if (userAgent.IsPlayerControlled && usedObject == this._oarUsedByPlayer.PilotStandingPoint)
			{
				this.OnPlayerStartedEscape();
			}
			else if (userAgent == this._gangradirAgent || userAgent.Character == this._crewCharacterObject)
			{
				if (!this.HasTalkedToGangradir)
				{
					this._savedOarsmenCount++;
					AgentBindsMachine agentBindsMachine = this._agentBindMachines.FirstOrDefault((AgentBindsMachine t) => t.ShipOarMachine.PilotStandingPoint == usedObject);
					if (agentBindsMachine != null)
					{
						agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = true;
					}
					if (!this._hasSavedOarsmen && this._savedOarsmenCount >= this._spawnedOarsmenCount + 1)
					{
						this._hasSavedOarsmen = true;
						this.OnStartFadeOutEvent(0.75f, 1f, 0.75f);
					}
				}
				UsableMissionObject usedObject2 = usedObject;
				if (usedObject2 != null && usedObject2.GameEntity.Parent.HasScriptOfType<ShipOarMachine>())
				{
					Vec3 origin = usedObject.GameEntity.GetGlobalFrame().origin;
					WorldPosition worldPosition;
					worldPosition..ctor(base.Mission.Scene, origin);
					userAgent.SetScriptedPosition(ref worldPosition, true, 0);
				}
				else
				{
					WorldPosition worldPosition2 = userAgent.GetWorldPosition();
					userAgent.SetScriptedPosition(ref worldPosition2, true, 0);
				}
			}
			this.OnMarkedObjectStatusChangedEvent();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00010240 File Offset: 0x0000E440
		private void HandleChainVisualsAfterDialogue()
		{
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.Deactivate();
				agentBindsMachine.GameEntity.SetVisibilityExcludeParents(false);
			}
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_ally_broken"));
			if (gameEntity != null)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_1_broken"));
			if (gameEntity2 != null)
			{
				gameEntity2.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity3 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_2_broken"));
			if (gameEntity3 != null)
			{
				gameEntity3.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity4 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_3_broken"));
			if (gameEntity4 == null)
			{
				return;
			}
			gameEntity4.SetVisibilityExcludeParents(true);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00010378 File Offset: 0x0000E578
		private void OnPlayerStartedEscape()
		{
			this.OnPlayerStartedEscapeEvent();
			this._tinkeringAction = ActionIndexCache.Create("act_cutscene_break_chains_1");
			Agent.Main.SetActionChannel(0, ref this._tinkeringAction, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			this._isPlayerTinkeringWithTheBindsMachine = true;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000103E0 File Offset: 0x0000E5E0
		private void CheckIfPlayerIsReleasedFromOar()
		{
			if (Agent.Main.GetCurrentAction(0) == this._tinkeringAction && Agent.Main.GetCurrentActionProgress(0) > 0.95f)
			{
				Agent.Main.ClearHandInverseKinematics();
				CampaignInformationManager.AddDialogLine(new TextObject("{=g1PnXEDa}{PLAYER.NAME}! It's now or never! Go, cut those bastards down!", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
				bool flag;
				Agent.Main.OnItemPickup(this._weaponEntity, 0, ref flag);
				this._isPlayerTinkeringWithTheBindsMachine = false;
				this.IsPlayerFree = true;
				GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("player_shackle"));
				if (gameEntity != null)
				{
					gameEntity.SetVisibilityExcludeParents(false);
				}
				this._oarUsedByPlayer.PilotStandingPoint.IsDisabledForPlayers = true;
				CaptivityDefeatCaptorsObjective captivityDefeatCaptorsObjective = new CaptivityDefeatCaptorsObjective(Mission.Current, this);
				this._missionObjectiveLogic.StartObjective(captivityDefeatCaptorsObjective);
				this.MissionShip.ShipOrder.SetShipStopOrder();
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000104E4 File Offset: 0x0000E6E4
		private void TriggerEnemies()
		{
			foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
			{
				if (agent.IsAIControlled && !agent.IsUsingGameObject && !agent.IsAlarmed())
				{
					this.OnAgentEntersFight(agent, null);
				}
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0001055C File Offset: 0x0000E75C
		private void OnAgentEntersFight(Agent agent, Agent targetAgent = null)
		{
			AgentFlag agentFlags = agent.GetAgentFlags();
			agent.SetAgentFlags(agentFlags | 65536);
			agent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			AgentNavigator agentNavigator = component.AgentNavigator ?? component.CreateAgentNavigator();
			AlarmedBehaviorGroup alarmedBehaviorGroup = agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>();
			if (alarmedBehaviorGroup == null)
			{
				alarmedBehaviorGroup = agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>();
				alarmedBehaviorGroup.AddBehavior<FightBehavior>();
			}
			alarmedBehaviorGroup.SetScriptedBehavior<FightBehavior>();
			agent.SetAutomaticTargetSelection(false);
			if (targetAgent == null)
			{
				targetAgent = Agent.Main;
			}
			if (targetAgent != null)
			{
				agent.SetTargetAgent(targetAgent);
				AlarmedBehaviorGroup.AlarmAgent(agent);
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00010608 File Offset: 0x0000E808
		public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (this._scatteredCrew != null && this._scatteredCrew.Any((ValueTuple<Agent, bool> x) => x.Item1 == affectedAgent))
			{
				Debug.FailedAssert("Should crew to save agent be removed", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\NavalStorylineCaptivityMissionController.cs", "OnEarlyAgentRemoved", 775);
			}
			if (affectedAgent.Team == base.Mission.PlayerEnemyTeam)
			{
				this.TriggerEnemies();
				if (Extensions.IsEmpty<Agent>(base.Mission.PlayerEnemyTeam.ActiveAgents))
				{
					CampaignInformationManager.AddDialogLine(new TextObject("{=bu8MRgpS}Well done! Now, help us get these chains off.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
					foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
					{
						agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = false;
					}
					this.OnMarkedObjectStatusChangedEvent();
					CaptivityFreePrisonersObjective captivityFreePrisonersObjective = new CaptivityFreePrisonersObjective(Mission.Current, this);
					this._missionObjectiveLogic.StartObjective(captivityFreePrisonersObjective);
				}
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0001072C File Offset: 0x0000E92C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent == Agent.Main)
			{
				this.FinalizeMission();
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0001073C File Offset: 0x0000E93C
		private void SpawnScatteredCrew()
		{
			this._saveTargetAgentCount = 0;
			this._spawnZone1 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("crewmen_spawn_zone_alt_1"));
			this._spawnZone2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("crewmen_spawn_zone_alt_2"));
			this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(true);
			this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(true);
			Vec3 globalPosition = this._spawnZone1.GlobalPosition;
			MatrixFrame globalFrame = this._spawnZone1.GetGlobalFrame();
			this.SpawnCrewAroundPosition(globalPosition, globalFrame.rotation.f.AsVec2.Normalized());
			Vec3 globalPosition2 = this._spawnZone2.GlobalPosition;
			globalFrame = this._spawnZone2.GetGlobalFrame();
			this.SpawnCrewAroundPosition(globalPosition2, globalFrame.rotation.f.AsVec2.Normalized());
			CaptivitySaveTheCrewmenObjective captivitySaveTheCrewmenObjective = new CaptivitySaveTheCrewmenObjective(Mission.Current, this);
			this._missionObjectiveLogic.StartObjective(captivitySaveTheCrewmenObjective);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00010894 File Offset: 0x0000EA94
		private void SpawnCrewAroundPosition(Vec3 spawnGlobalPosition, Vec2 spawnGlobalDirection)
		{
			spawnGlobalPosition.z = base.Mission.Scene.GetWaterLevelAtPosition(spawnGlobalPosition.AsVec2, false, false) - 3f;
			for (int i = 0; i < 2; i++)
			{
				Agent item = this.SpawnAllyCrewAgent(spawnGlobalPosition + new Vec3(MBRandom.RandomFloatRanged(1f, 4f), MBRandom.RandomFloatRanged(1f, 4f), 0f, -1f), spawnGlobalDirection);
				this._scatteredCrew.Add(new ValueTuple<Agent, bool>(item, false));
				this._saveTargetAgentCount++;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00010930 File Offset: 0x0000EB30
		private void SetupPostFightConversation()
		{
			this._isConversationSetupInProgress = true;
			this.MissionShip.SetAnchor(true, true, 1f);
			this.MissionShip.ShipOrder.SetOrderOarsmenLevel(0);
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("conversation_player"));
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("conversation_ally"));
			if (Agent.Main == null || !Agent.Main.IsActive())
			{
				this.RespawnMainAgent(gameEntity);
			}
			Agent.Main.AgentVisuals.SetVisible(false);
			for (int i = base.Mission.PlayerEnemyTeam.ActiveAgents.Count - 1; i >= 0; i--)
			{
				base.Mission.PlayerEnemyTeam.ActiveAgents[i].FadeOut(true, true);
			}
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled && agent != this._gangradirAgent)
				{
					agent.AgentVisuals.SetVisible(false);
				}
			}
			if (this._gangradirAgent.IsUsingGameObject)
			{
				this._gangradirAgent.StopUsingGameObject(true, 1);
				this._gangradirAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gangradirAgent.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			this._gangradirAgent.TeleportToPosition(gameEntity2.GlobalPosition);
			Agent.Main.AgentVisuals.SetVisible(true);
			Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
			Vec3 obj = gameEntity2.GlobalPosition - Agent.Main.Position;
			this.OnConversationSetupEvent(obj);
			WorldPosition worldPosition;
			worldPosition..ctor(Mission.Current.Scene, gameEntity2.GlobalPosition);
			Agent gangradirAgent = this._gangradirAgent;
			Vec2 vec = obj.AsVec2;
			gangradirAgent.SetScriptedPositionAndDirection(ref worldPosition, -vec.RotationInRadians, false, 0);
			Agent gangradirAgent2 = this._gangradirAgent;
			vec = obj.AsVec2;
			vec = -vec.Normalized();
			gangradirAgent2.SetMovementDirection(ref vec);
			this._gangradirAgent.Controller = 0;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00010BD8 File Offset: 0x0000EDD8
		private void StartPostFightConversation()
		{
			this._hasTalkedToGangradir = true;
			this._isConversationSetupInProgress = false;
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._gangradirAgent, base.Mission.MainAgent, true);
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.Deactivate();
				agentBindsMachine.GameEntity.SetVisibilityExcludeParents(false);
			}
			this.SetOarForceMultipliers(0.95f);
			foreach (GameEntity gameEntity in from t in this._entities
			where t.HasScriptOfType<ShipControllerMachine>()
			select t)
			{
				ShipControllerMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipControllerMachine>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = false;
				}
			}
			this.OnMarkedObjectStatusChangedEvent();
			Mission.Current.SetMissionMode(1, true);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		private void SetOarForceMultipliers(float forceMultiplier)
		{
			this.MissionShip.SetOarAppliedForceMultiplierForStoryMission(forceMultiplier);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00010D08 File Offset: 0x0000EF08
		private void CategorizeOars()
		{
			foreach (GameEntity gameEntity in this._entities.FirstOrDefault((GameEntity t) => t.HasTag("left_oar")).GetChildren())
			{
				IEnumerable<ShipOarMachine> scriptComponents = gameEntity.GetScriptComponents<ShipOarMachine>();
				if (!Extensions.IsEmpty<ShipOarMachine>(scriptComponents))
				{
					ShipOarMachine item = scriptComponents.FirstOrDefault<ShipOarMachine>();
					this._leftOars.Add(item);
				}
			}
			foreach (GameEntity gameEntity2 in this._entities.FirstOrDefault((GameEntity t) => t.HasTag("right_oar")).GetChildren())
			{
				IEnumerable<ShipOarMachine> scriptComponents2 = gameEntity2.GetScriptComponents<ShipOarMachine>();
				if (!Extensions.IsEmpty<ShipOarMachine>(scriptComponents2))
				{
					ShipOarMachine item2 = scriptComponents2.FirstOrDefault<ShipOarMachine>();
					this._rightOars.Add(item2);
				}
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00010E18 File Offset: 0x0000F018
		private ShipOarMachine GetOarMachineToUse()
		{
			int num = this._leftOars.Count((ShipOarMachine t) => !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo);
			int num2 = this._rightOars.Count((ShipOarMachine t) => !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo);
			if (num <= num2)
			{
				return this._rightOars.FirstOrDefault((ShipOarMachine t) => !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo);
			}
			return this._leftOars.FirstOrDefault((ShipOarMachine t) => !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		private void RespawnMainAgent(GameEntity respawnPositionEntity)
		{
			this.WasPlayerKnockedOut = true;
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = respawnPositionEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 vec = respawnPositionEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
			Mission.Current.SpawnAgent(agentBuildData3, false).Controller = 2;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00010F84 File Offset: 0x0000F184
		private void ReenableAllOars()
		{
			IEnumerable<GameEntity> enumerable = from t in this._entities
			where t.HasScriptOfType<UsableMachine>()
			select t;
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			foreach (GameEntity gameEntity in enumerable)
			{
				UsableMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType is ShipOarMachine && !formation.Detachments.Contains(firstScriptOfType))
				{
					ModuleExtensions.StartUsingMachine(formation, firstScriptOfType, false);
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00011024 File Offset: 0x0000F224
		private void InitializeUsableMachines()
		{
			foreach (GameEntity gameEntity in from t in this._entities
			where t.HasScriptOfType<UsableMachine>()
			select t)
			{
				UsableMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType is ShipOarMachine)
				{
					firstScriptOfType.SetEnemyRangeToStopUsing(-1f);
					if (firstScriptOfType != this._oarUsedByPlayer)
					{
						firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = true;
					}
				}
				if (firstScriptOfType is ShipControllerMachine)
				{
					firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = true;
				}
			}
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00011114 File Offset: 0x0000F314
		public override void OnAgentAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
		{
			if (agent.Character == this._enemyCharacterObject && (agent.IsUsingGameObject || AgentComponentExtensions.AIInterestedInAnyGameObject(agent)))
			{
				agent.StopUsingGameObject(true, 1);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0001113C File Offset: 0x0000F33C
		public void FinalizeMission()
		{
			this._isFinalized = true;
			base.Mission.EndMission();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00011150 File Offset: 0x0000F350
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			if (this._isFinalized)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, false);
				return true;
			}
			return false;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0001116C File Offset: 0x0000F36C
		public void OnShipCaptured()
		{
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled || agent != this._gangradirAgent)
				{
					agent.AgentVisuals.SetVisible(true);
				}
			}
			this._gangradirAgent.Controller = 1;
			this._gangradirAgent.ClearTargetFrame();
			base.Mission.SetMissionMode(2, true);
			this.SpawnScatteredCrew();
			AIShipController aicontroller = this.MissionShip.AIController;
			if (aicontroller != null)
			{
				aicontroller.ClearTarget();
			}
			this.MissionShip.SetController(ShipControllerType.None, true);
			this.MissionShip.ShipOrder.SetShipStopOrder();
			MissionShip missionShip = this.MissionShip;
			ShipInputRecord shipInputRecord = ShipInputRecord.None();
			missionShip.SetInputRecord(shipInputRecord);
			this.MissionShip.SetCustomSailSetting(false, SailInput.Raised);
			this.MissionShip.SetShipOrderActive(false);
			Formation formation = Mission.GetTeam(0).GetFormation(0);
			this.MissionShip.ShipOrder.SetFormation(formation);
			if (this._oarUsedByAlly.PilotStandingPoint.UserAgent != null && this._oarUsedByAlly.PilotStandingPoint.UserAgent != this._gangradirAgent)
			{
				this._oarUsedByAlly.PilotStandingPoint.UserAgent.StopUsingGameObject(true, 1);
			}
			this.HandleChainVisualsAfterDialogue();
			this.MissionShip.SetAnchor(false, false, 1f);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000112E0 File Offset: 0x0000F4E0
		public bool IsSavedCrew(IAgent agent)
		{
			return this._savedScatteredAgents.Contains(agent);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000112F0 File Offset: 0x0000F4F0
		private void OnAllCrewSaved()
		{
			this._allScatteredCrewMembersAreSaved = true;
			this.OnStartFadeOutEvent(0.75f, 1f, 0.75f);
			this._crewConversationAgent = this._savedScatteredAgents[this._savedScatteredAgents.Count - 1];
			if (this.MissionShip.IsPlayerControlled)
			{
				Agent.Main.HandleStopUsingAction();
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00011354 File Offset: 0x0000F554
		private void SetupSavedCrewConversation()
		{
			this._isConversationSetupInProgress = true;
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("conversation_player"));
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("conversation_ally"));
			GameEntity gameEntity3 = this._entities.First((GameEntity t) => t.HasTag("conversation_crew"));
			Agent.Main.AgentVisuals.SetVisible(true);
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled && agent != this._gangradirAgent && agent != this._crewConversationAgent)
				{
					agent.AgentVisuals.SetVisible(false);
				}
			}
			if (this._gangradirAgent.IsUsingGameObject)
			{
				this._gangradirAgent.StopUsingGameObject(true, 1);
				this._gangradirAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gangradirAgent.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			if (this._crewConversationAgent.IsUsingGameObject)
			{
				this._crewConversationAgent.StopUsingGameObject(true, 1);
				this._crewConversationAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._crewConversationAgent.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			this._gangradirAgent.ClearTargetFrame();
			this._gangradirAgent.TeleportToPosition(gameEntity2.GlobalPosition);
			Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
			this._crewConversationAgent.TeleportToPosition(gameEntity3.GlobalPosition);
			this._crewConversationAgent.ClearTargetFrame();
			WorldPosition worldPosition;
			worldPosition..ctor(base.Mission.Scene, gameEntity3.GlobalPosition);
			this._crewConversationAgent.SetScriptedPosition(ref worldPosition, true, 16);
			Vec3 obj = this._crewConversationAgent.Position - Agent.Main.Position;
			this.OnConversationSetupEvent(obj);
			Agent crewConversationAgent = this._crewConversationAgent;
			Vec2 vec = obj.AsVec2;
			vec = -vec.Normalized();
			crewConversationAgent.SetMovementDirection(ref vec);
			this._crewConversationAgent.Controller = 0;
			WorldPosition worldPosition2;
			worldPosition2..ctor(Mission.Current.Scene, gameEntity2.GlobalPosition);
			Agent gangradirAgent = this._gangradirAgent;
			vec = obj.AsVec2;
			gangradirAgent.SetScriptedPositionAndDirection(ref worldPosition2, -vec.RotationInRadians, false, 0);
			Vec3 vec2 = Agent.Main.Position - gameEntity2.GlobalPosition;
			Agent gangradirAgent2 = this._gangradirAgent;
			vec = vec2.AsVec2;
			vec = vec.Normalized();
			gangradirAgent2.SetMovementDirection(ref vec);
			this._gangradirAgent.Controller = 0;
			this.MissionShip.ShipOrder.SetShipStopOrder();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000116CC File Offset: 0x0000F8CC
		private void StartSavedCrewConversation()
		{
			this._hasTalkedToGangradirOutro = true;
			this._isConversationSetupInProgress = false;
			Mission.Current.SetMissionMode(1, true);
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._crewConversationAgent, base.Mission.MainAgent, true);
			Campaign.Current.ConversationManager.AddConversationAgents(new List<IAgent>
			{
				this._gangradirAgent
			}, true);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00011735 File Offset: 0x0000F935
		private void OnPlayerReachedFirstZone()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=wYMz91k4}Right - now let’s slow down so that they can climb aboard.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0001175F File Offset: 0x0000F95F
		private void OnFirstHighlightCleared()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=HuChgeJp}There’s two more of them over there. Let’s go fish them out.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00011789 File Offset: 0x0000F989
		private void OnCameraTutorialFinished()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=o8Jj8RJ1}Can you see those poor lads thrashing in the water over there?", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, 2);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000117B3 File Offset: 0x0000F9B3
		public override void OnTutorialCompleted(string completedTutorialIdentifier)
		{
			if (completedTutorialIdentifier == "ShipCameraTutorial")
			{
				this.OnCameraTutorialFinished();
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000117C8 File Offset: 0x0000F9C8
		public ShipControllerMachine GetMarkedShipControllerMachine()
		{
			if (this.HasTalkedToGangradir)
			{
				Agent userAgent = this.MissionShip.ShipControllerMachine.PilotStandingPoint.UserAgent;
				if (userAgent == null || !userAgent.IsPlayerControlled)
				{
					return this.MissionShip.ShipControllerMachine;
				}
			}
			return null;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00011805 File Offset: 0x0000FA05
		public List<AgentBindsMachine> GetMarkedAgentBinds()
		{
			return (from t in this._agentBindMachines
			where !t.PilotStandingPoint.IsDisabledForPlayers
			select t).ToList<AgentBindsMachine>();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00011836 File Offset: 0x0000FA36
		public List<Agent> GetScatteredCrewmen()
		{
			return (from t in this._scatteredCrew
			select t.Item1).ToList<Agent>();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00011867 File Offset: 0x0000FA67
		public List<Agent> GetCaptorAgents()
		{
			return Mission.Current.PlayerEnemyTeam.ActiveAgents.ToList<Agent>();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0001187D File Offset: 0x0000FA7D
		public bool IsFirstHighlightCleared()
		{
			return this._savedScatteredAgents.Count((Agent t) => t.IsOnLand()) == 2;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000118AC File Offset: 0x0000FAAC
		public bool IsReadyToCloseSails()
		{
			return this.IsFirstHighlightCleared() && this._scatteredCrew.Count > 0 && (this._scatteredCrew.FirstOrDefault<ValueTuple<Agent, bool>>().Item1.Position - this.MissionShip.GlobalFrame.origin).LengthSquared <= 8100f;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0001190D File Offset: 0x0000FB0D
		public float GetStoppedShipSpeedThreshold()
		{
			return 2f;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00011914 File Offset: 0x0000FB14
		public bool IsPlayerInShipControls()
		{
			return this.MissionShip != null && Agent.Main != null && this.MissionShip.ShipControllerMachine.PilotStandingPoint.UserAgent == Agent.Main;
		}

		// Token: 0x0400014D RID: 333
		private const int ScatteredCrewCountPerArea = 2;

		// Token: 0x0400014E RID: 334
		private const string PlayerEquipmentId = "item_set_player_captivity";

		// Token: 0x0400014F RID: 335
		private const string GangradirEquipmentId = "item_set_gangradir_captivity";

		// Token: 0x04000150 RID: 336
		private const float InitialOarForceMultiplier = 0.01f;

		// Token: 0x04000151 RID: 337
		private const float FinalOarForceMultiplier = 0.95f;

		// Token: 0x04000152 RID: 338
		private const float CloseSailsDistanceToFinalHighlight = 90f;

		// Token: 0x04000153 RID: 339
		private const float WindStrength = 1.1f;

		// Token: 0x04000154 RID: 340
		private const float FadeInDuration = 0.75f;

		// Token: 0x04000155 RID: 341
		private const float BlackDuration = 1f;

		// Token: 0x04000156 RID: 342
		private const float FadeOutDuration = 0.75f;

		// Token: 0x04000157 RID: 343
		private int _missionInitializationPeriod;

		// Token: 0x04000158 RID: 344
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x04000159 RID: 345
		private Agent _gangradirAgent;

		// Token: 0x0400015A RID: 346
		private readonly List<Agent> _crewAgents = new List<Agent>();

		// Token: 0x0400015B RID: 347
		private readonly CharacterObject _allyCharacterObject;

		// Token: 0x0400015C RID: 348
		private readonly BasicCharacterObject _enemyCharacterObject;

		// Token: 0x0400015D RID: 349
		private readonly CharacterObject _crewCharacterObject;

		// Token: 0x0400015E RID: 350
		private ShipOarMachine _oarUsedByPlayer;

		// Token: 0x0400015F RID: 351
		private ShipOarMachine _oarUsedByAlly;

		// Token: 0x04000160 RID: 352
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x04000161 RID: 353
		private readonly List<ValueTuple<Agent, bool>> _scatteredCrew = new List<ValueTuple<Agent, bool>>();

		// Token: 0x04000162 RID: 354
		private readonly List<Agent> _savedScatteredAgents = new List<Agent>();

		// Token: 0x04000163 RID: 355
		private bool _allScatteredCrewMembersAreSaved;

		// Token: 0x04000164 RID: 356
		private bool _hasTalkedToGangradirOutro;

		// Token: 0x04000165 RID: 357
		private float _outroSpeechDelayTimer;

		// Token: 0x04000166 RID: 358
		private SpawnedItemEntity _weaponEntity;

		// Token: 0x04000168 RID: 360
		private GameEntity _spawnZone1;

		// Token: 0x04000169 RID: 361
		private GameEntity _spawnZone2;

		// Token: 0x0400016A RID: 362
		private bool _isFinalized;

		// Token: 0x0400016B RID: 363
		private bool _hasSavedOarsmen;

		// Token: 0x0400016C RID: 364
		private int _savedOarsmenCount;

		// Token: 0x0400016D RID: 365
		private bool _hasTalkedToGangradir;

		// Token: 0x0400016E RID: 366
		private bool _isConversationSetupInProgress;

		// Token: 0x0400016F RID: 367
		private int _spawnedOarsmenCount;

		// Token: 0x04000170 RID: 368
		private float _speechDelayTimer;

		// Token: 0x04000171 RID: 369
		private int _saveTargetAgentCount;

		// Token: 0x04000172 RID: 370
		private ActionIndexCache _tinkeringAction;

		// Token: 0x04000173 RID: 371
		private bool _isPlayerTinkeringWithTheBindsMachine;

		// Token: 0x04000175 RID: 373
		private int _previousOarsmenLevel;

		// Token: 0x04000176 RID: 374
		private List<AgentBindsMachine> _agentBindMachines = new List<AgentBindsMachine>();

		// Token: 0x04000177 RID: 375
		private List<ShipOarMachine> _leftOars = new List<ShipOarMachine>();

		// Token: 0x04000178 RID: 376
		private List<ShipOarMachine> _rightOars = new List<ShipOarMachine>();

		// Token: 0x04000179 RID: 377
		private Dictionary<Agent, ShipOarMachine> _oarAssignments = new Dictionary<Agent, ShipOarMachine>();

		// Token: 0x0400017A RID: 378
		private Agent _crewConversationAgent;

		// Token: 0x0400017B RID: 379
		public Action OnMarkedObjectStatusChangedEvent;

		// Token: 0x0400017C RID: 380
		public Action OnPlayerStartedEscapeEvent;

		// Token: 0x0400017D RID: 381
		public Action<Vec3> OnConversationSetupEvent;

		// Token: 0x0400017E RID: 382
		public Action<int> OnOarsmenLevelChanged;

		// Token: 0x0400017F RID: 383
		public Action<float, float, float> OnStartFadeOutEvent;

		// Token: 0x04000180 RID: 384
		public Action OnFirstHighlightClearedEvent;
	}
}
