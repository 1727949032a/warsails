using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Storyline.Objectives.PirateBattle;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002C RID: 44
	public class PirateBattleMissionController : MissionLogic
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600025C RID: 604 RVA: 0x00011944 File Offset: 0x0000FB44
		// (remove) Token: 0x0600025D RID: 605 RVA: 0x0001197C File Offset: 0x0000FB7C
		public event Action<float, float> OnBeginScreenFadeEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600025E RID: 606 RVA: 0x000119B4 File Offset: 0x0000FBB4
		// (remove) Token: 0x0600025F RID: 607 RVA: 0x000119EC File Offset: 0x0000FBEC
		public event Action<float> OnCameraBearingNeedsUpdateEvent;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000260 RID: 608 RVA: 0x00011A24 File Offset: 0x0000FC24
		// (remove) Token: 0x06000261 RID: 609 RVA: 0x00011A5C File Offset: 0x0000FC5C
		public event Action OnShipsInitializedEvent;

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00011A91 File Offset: 0x0000FC91
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00011A99 File Offset: 0x0000FC99
		public bool IsFirstShipCleared { get; private set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00011AA2 File Offset: 0x0000FCA2
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00011AAA File Offset: 0x0000FCAA
		public bool HasSelectedShip { get; private set; }

		// Token: 0x06000266 RID: 614 RVA: 0x00011AB3 File Offset: 0x0000FCB3
		public PirateBattleMissionController(MobileParty pirateParty, int pirateTroopCount)
		{
			this._pirateParty = pirateParty;
			this._pirateTroopCount = pirateTroopCount;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00011AE0 File Offset: 0x0000FCE0
		public override void OnMissionTick(float dt)
		{
			if (!this._isMissionInitialized)
			{
				this._isMissionInitialized = true;
				this.UpdateEntityReferences();
				Team team = Mission.GetTeam(0);
				Formation formation = team.GetFormation(0);
				Formation formation2 = Mission.GetTeam(2).GetFormation(0);
				this._playerShip = this.CreateShip("ship_knarr_storyline_2", "spawnpoint_ship_player", formation, PartyBase.MainParty, PirateBattleMissionController.PlayerShipUpgradePieces);
				this._secondShip = this.CreateShip("ship_lightlongship_storyline", "spawnpoint_ship_first_enemy", formation2, this._pirateParty.Party, PirateBattleMissionController.SecondShipUpgradePieces);
				this._navalShipsLogic.TeleportShip(this._playerShip, this._playerShip.GlobalFrame, false, false, true);
				this._navalShipsLogic.TeleportShip(this._secondShip, this._secondShip.GlobalFrame, false, false, true);
				this.UpdateEntityReferences();
				this.SpawnAllyTroops();
				this.SpawnEnemyAgents(this._secondShip);
				team.SetPlayerRole(true, true);
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._playerShip, null);
				this._playerShip.ShipOrder.SetOrderOarsmenLevel(2);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(0);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(2);
				Mission.Current.OnDeploymentFinished();
				this._secondShip.SetAnchor(true, false, 1f);
				this._secondShip.ShipOrder.SetShipStopOrder();
				this._secondShip.SetController(ShipControllerType.None, false);
				this._secondShip.Formation.SetControlledByAI(false, false);
				this._secondShip.SetCanBeTakenOver(false);
				TextObject text = new TextObject("{=xz5vyQlF}They must think we're just a fishing vessel. All right now, boys, let's show them that their prey has teeth of its own!", null);
				this.ShowNotification(text);
				PirateBattlePhase1Objective pirateBattlePhase1Objective = new PirateBattlePhase1Objective(Mission.Current, this);
				this._missionObjectiveLogic.StartObjective(pirateBattlePhase1Objective);
				Mission.Current.PlayerTeam.PlayerOrderController.OnOrderIssued += new OnOrderIssuedDelegate(this.OnPlayerOrdered);
				this.OnShipsInitializedEvent();
				Vec2 vec = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_wind")).GetGlobalFrame().rotation.f.NormalizedCopy().AsVec2 * 1.5f;
				Mission.Current.Scene.SetGlobalWindStrengthVector(ref vec);
			}
			if (this._defeatTimer != null && this._defeatTimer.Check(false))
			{
				this._defeatTimer = null;
				this.OnPlayerTeamDefeated();
			}
			if (this._victoryTimer != null && this._victoryTimer.Check(false))
			{
				this._victoryTimer = null;
				this.OnEnemyTeamDefeated();
			}
			if (this._isInSecondPhase && this.HasSelectedShip)
			{
				if (!this._isGangradirAfterFightFirstNotificationShown)
				{
					this._isGangradirAfterFightFirstNotificationShown = true;
					this._currentNotificationText = new TextObject("{=Ni85tv1G}I think I see them. Untie our ships, and let’s have at it!", null);
				}
				else if (!this._isGangradirAfterFightSecondNotificationShown && !this._playerShip.GetIsThereActiveBridgeTo(this._secondShip))
				{
					this._isGangradirAfterFightSecondNotificationShown = true;
					this._currentNotificationText = new TextObject("{=BfzIsraW}I’ll let you decide how to fight this one. Maneuver a bit, or just go straight at them?", null);
					PirateBattlePhase2Objective pirateBattlePhase2Objective = new PirateBattlePhase2Objective(Mission.Current, this);
					this._missionObjectiveLogic.StartObjective(pirateBattlePhase2Objective);
				}
			}
			this._notificationTimer += dt;
			if (this._notificationTimer > 27f)
			{
				this._notificationTimer = 0f;
				if (!this._isInSecondPhase && !this._playerShip.GetIsConnectedToEnemy())
				{
					if ((this._playerShip.GameEntity.GlobalPosition - this._secondShip.GameEntity.GlobalPosition).LengthSquared >= 2500f)
					{
						this._currentNotificationText = new TextObject("{=gMhrY6rz}Get us close so we can board.", null);
					}
					else
					{
						this._currentNotificationText = new TextObject("{=GtSpVtOq}Get ready to board…", null);
					}
				}
			}
			if (!this._isInSecondPhase)
			{
				if (!this._hasShownChargeNotification && this._playerShip.GetIsConnectedToEnemy())
				{
					this.ShowChargeNotification();
				}
			}
			else if (!this._hasShownSecondPhaseChargeNotification && this._isGangradirAfterFightSecondNotificationShown && (this._playerShip.GetIsConnectedToEnemy() || this._secondShip.GetIsConnectedToEnemy()))
			{
				this.ShowSecondPhaseChargeNotification();
			}
			if (this._currentNotificationText != null)
			{
				this.ShowNotification(this._currentNotificationText);
			}
			if (this._isDialogueQueued)
			{
				this._dialogueTimer += dt;
				if (!this._isSecondPhaseSetup && this._dialogueTimer > 0.5f)
				{
					this.SetupSecondPhase();
				}
				if (this._dialogueTimer > 1.25f)
				{
					this.StartDialogue();
				}
			}
			if (this._isShipTransferQueued)
			{
				this._afterFightShipChangeTimer += dt;
				if (this._afterFightShipChangeTimer >= 0.5f)
				{
					this._isShipTransferQueued = false;
					this.HandleShipSelection(!this._isSecondShipSelected);
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00011F6A File Offset: 0x0001016A
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011F84 File Offset: 0x00010184
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011FD0 File Offset: 0x000101D0
		private void SpawnAllyTroops()
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_melee");
			CharacterObject object2 = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_ranged");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._playerShip, 22);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Gangradir.CharacterObject, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			for (int i = 0; i < 10; i++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, @object, -1, default(UniqueTroopDescriptor), false, true), this._playerShip);
			}
			for (int j = 0; j < 10; j++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, object2, -1, default(UniqueTroopDescriptor), false, true), this._playerShip);
			}
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			this._gangradirAgent = base.Mission.Agents.FirstOrDefault((Agent x) => x.Character == NavalStorylineData.Gangradir.CharacterObject);
			this._gangradirAgent.ToggleInvulnerable();
			NavalStorylineData.Gangradir.SetHasMet();
			this._playerShip.Formation.PlayerOwner = Agent.Main;
			Mission.Current.PlayerTeam.PlayerOrderController.Owner = Agent.Main;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00012170 File Offset: 0x00010370
		private Agent SpawnHero(CharacterObject character, string spawnPointTag)
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointTag));
			AgentBuildData agentBuildData = new AgentBuildData(character).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, character, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(false);
			return Mission.Current.SpawnAgent(agentBuildData3, false);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00012220 File Offset: 0x00010420
		private void SpawnEnemyAgents(MissionShip ship)
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("sea_hounds_pups");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(ship, this._pirateTroopCount);
			for (int i = 0; i < this._pirateTroopCount; i++)
			{
				PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(this._pirateParty.Party, @object, -1, default(UniqueTroopDescriptor), false, true);
				partyAgentOrigin.SetBanner(NavalStorylineData.CorsairBanner);
				this._navalAgentsLogic.AddReservedTroopToShip(partyAgentOrigin, ship);
			}
			this._navalAgentsLogic.SpawnNextBatch(2, false, null);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000122AC File Offset: 0x000104AC
		private void SpawnAllyPrisonerAgents(MissionShip ship)
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_melee");
			CharacterObject object2 = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_ranged");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(ship, 16);
			for (int i = 0; i < 7; i++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, @object, -1, default(UniqueTroopDescriptor), false, true), ship);
			}
			for (int j = 0; j < 7; j++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, object2, -1, default(UniqueTroopDescriptor), false, true), ship);
			}
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00012364 File Offset: 0x00010564
		private MissionShip CreateShip(string shipHullId, string spawnPointId, Formation formation, PartyBase owner = null, Dictionary<string, string> upgradePieces = null)
		{
			Ship ship = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			if (upgradePieces != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in upgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
			}
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointId));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(ship, globalFrame, formation.Team, formation, false, 8, true);
			this.ChangeShipColors(missionShip, owner.MapFaction.Color, owner.MapFaction.Color2);
			return missionShip;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x000124A8 File Offset: 0x000106A8
		private void ChangeShipColors(MissionShip missionShip, uint color1, uint color2)
		{
			foreach (GameEntity sailEntity in missionShip.SailMeshEntities)
			{
				this.SetSailColors(sailEntity, color1, color2);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00012500 File Offset: 0x00010700
		private void SetSailColors(GameEntity sailEntity, uint sailColor1, uint sailColor2)
		{
			if (sailEntity.Skeleton != null)
			{
				foreach (Mesh mesh in sailEntity.Skeleton.GetAllMeshes())
				{
					if (mesh.HasTag("faction_color"))
					{
						mesh.Color = sailColor1;
						mesh.Color2 = sailColor2;
					}
				}
			}
			foreach (Mesh mesh2 in sailEntity.GetAllMeshesWithTag("faction_color"))
			{
				mesh2.Color = sailColor1;
				mesh2.Color2 = sailColor2;
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000125BC File Offset: 0x000107BC
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if ((this.IsFirstShipCleared ? this.IsShipEffectivelyDepleted(this._reinforcementShip) : this.IsShipEffectivelyDepleted(this._secondShip)) && this._defeatTimer == null)
			{
				this._victoryTimer = new MissionTimer(3f);
			}
			if (Extensions.IsEmpty<Agent>(base.Mission.PlayerTeam.ActiveAgents) || affectedAgent.IsMainAgent)
			{
				this._defeatTimer = new MissionTimer(3f);
				this._victoryTimer = null;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001263C File Offset: 0x0001083C
		private bool IsShipEffectivelyDepleted(MissionShip ship)
		{
			bool result = true;
			using (List<Agent>.Enumerator enumerator = this._navalAgentsLogic.GetActiveAgentsOfShip(ship).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsInWater())
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0001269C File Offset: 0x0001089C
		private void OnEnemyTeamDefeated()
		{
			if (!this.IsFirstShipCleared)
			{
				this.IsFirstShipCleared = true;
				this.OnFirstEnemyShipCleared();
				return;
			}
			this.OnSecondEnemyShipCleared();
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000126BA File Offset: 0x000108BA
		private void ShowNotification(TextObject text)
		{
			CampaignInformationManager.AddDialogLine(text, NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
			this._currentNotificationText = null;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000126D8 File Offset: 0x000108D8
		private void OnFirstEnemyShipCleared()
		{
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, 1);
			}
			object obj = new TextObject("{=pn7YqjAE}Ship Cleared", null);
			TextObject textObject = new TextObject("{=6UauyvuX}Your men make quick work of the pirates. As the fighting dies down, you find that the Sea Hounds were carrying captives, bound and stashed beneath the rowing benches. You cut their bonds and help them to their feet as your lookouts scan the waters for any sign of the second ship.", null);
			TextObject textObject2 = new TextObject("{=DM6luo3c}Continue", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, false, textObject2.ToString(), null, new Action(this.OnFirstFightPopUpClosed), null, "", 0f, null, null, null), Campaign.Current.GameMode == 1, false);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00012766 File Offset: 0x00010966
		private void OnFirstFightPopUpClosed()
		{
			this._isDialogueQueued = true;
			Action<float, float> onBeginScreenFadeEvent = this.OnBeginScreenFadeEvent;
			if (onBeginScreenFadeEvent == null)
			{
				return;
			}
			onBeginScreenFadeEvent(0.5f, 0.75f);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0001278C File Offset: 0x0001098C
		private void SetupSecondPhase()
		{
			this._isSecondPhaseSetup = true;
			Formation formation = Mission.GetTeam(2).GetFormation(1);
			this._reinforcementShip = this.CreateShip("ship_lightlongship_storyline", "spawnpoint_ship_reinforcement", formation, this._pirateParty.Party, PirateBattleMissionController.ReinforcementShipUpgradePieces);
			this._reinforcementShip.OnDeploymentFinished();
			this.SpawnEnemyAgents(this._reinforcementShip);
			MatrixFrame globalFrame = this._playerShip.GlobalFrame;
			Vec2 asVec = globalFrame.origin.AsVec2;
			Vec2 vec = globalFrame.rotation.f.AsVec2;
			Vec2 vec2 = vec.Normalized();
			this._playerShip.SetAnchor(true, false, 1f);
			this._playerShip.SetAnchorFrame(asVec, vec2, 1f);
			if (this._gangradirAgent == null || !this._gangradirAgent.IsActive())
			{
				this._gangradirAgent = this.SpawnHero(NavalStorylineData.Gangradir.CharacterObject, "conversation_ally");
				this._gangradirAgent.ToggleInvulnerable();
			}
			this._gangradirAgent.TryToSheathWeaponInHand(1, 1);
			this._gangradirAgent.TryToSheathWeaponInHand(0, 1);
			Agent.Main.TryToSheathWeaponInHand(1, 1);
			Agent.Main.TryToSheathWeaponInHand(0, 1);
			this._playerShip.ShipOrder.SetOrderOarsmenLevel(2);
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._playerShip);
			this._navalAgentsLogic.SetDeploymentMode(false);
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, 1);
			}
			if (this._gangradirAgent.IsUsingGameObject)
			{
				this._gangradirAgent.StopUsingGameObject(true, 1);
			}
			this._gangradirAgent.TryAttachToFormation();
			this._gangradirAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			this._gangradirAgent.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			Agent.Main.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			Agent.Main.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			GameEntity gameEntity = this._entities.Last((GameEntity t) => t.HasTag("conversation_ally"));
			this._gangradirAgent.TeleportToPosition(gameEntity.GlobalPosition);
			GameEntity gameEntity2 = this._entities.Last((GameEntity t) => t.HasTag("conversation_player"));
			base.Mission.MainAgent.TeleportToPosition(gameEntity2.GlobalPosition);
			Agent.Main.SetLookAgent(this._gangradirAgent);
			Vec3 vec3 = Agent.Main.Position - this._gangradirAgent.Position;
			Agent gangradirAgent = this._gangradirAgent;
			vec = vec3.AsVec2;
			vec = vec.Normalized();
			gangradirAgent.SetMovementDirection(ref vec);
			this._gangradirAgent.SetLookAgent(Agent.Main);
			this._gangradirAgent.Controller = 0;
			this.OnCameraBearingNeedsUpdateEvent((-vec3).RotationZ);
			this._reinforcementShip.SetAnchor(true, false, 1f);
			this._reinforcementShip.ShipOrder.SetShipStopOrder();
			this._reinforcementShip.SetController(ShipControllerType.AI, true);
			this._reinforcementShip.SetCanBeTakenOver(false);
			Agent.Main.Health = Agent.Main.HealthLimit;
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in MBExtensions.FindAllWithType<ShipAttachmentPointMachine>(base.Mission.ActiveMissionObjects).ToList<ShipAttachmentPointMachine>())
			{
				shipAttachmentPointMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine in MBExtensions.FindAllWithType<ShipAttachmentMachine>(base.Mission.ActiveMissionObjects).ToList<ShipAttachmentMachine>())
			{
				shipAttachmentMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00012C00 File Offset: 0x00010E00
		private void StartDialogue()
		{
			this._isDialogueQueued = false;
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._gangradirAgent, base.Mission.MainAgent, true);
			base.Mission.SetMissionMode(1, true);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00012C37 File Offset: 0x00010E37
		public void OnPlayerSelectedFirstShipToCommand()
		{
			this._isSecondShipSelected = false;
			this.OnPlayerSelectedShipToCommand();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00012C46 File Offset: 0x00010E46
		public void OnPlayerSelectedSecondShipToCommand()
		{
			this._isSecondShipSelected = true;
			this.OnPlayerSelectedShipToCommand();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00012C58 File Offset: 0x00010E58
		private void OnPlayerSelectedShipToCommand()
		{
			this._isInSecondPhase = true;
			this._isShipTransferQueued = true;
			PirateBattleCutLooseObjective pirateBattleCutLooseObjective = new PirateBattleCutLooseObjective(Mission.Current, this);
			this._missionObjectiveLogic.StartObjective(pirateBattleCutLooseObjective);
			Action<float, float> onBeginScreenFadeEvent = this.OnBeginScreenFadeEvent;
			if (onBeginScreenFadeEvent == null)
			{
				return;
			}
			onBeginScreenFadeEvent(0.5f, 0.75f);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00012CA8 File Offset: 0x00010EA8
		private void HandleShipSelection(bool isFirstShipSelected)
		{
			this.HasSelectedShip = true;
			this._playerShip.SetAnchor(false, false, 1f);
			this._secondShip.SetAnchor(false, false, 1f);
			this._playerShip.SetController(isFirstShipSelected ? ShipControllerType.Player : ShipControllerType.AI, true);
			this._secondShip.SetController(isFirstShipSelected ? ShipControllerType.AI : ShipControllerType.Player, true);
			base.Mission.SetMissionMode(2, true);
			this._playerShip.ShipOrder.SetShipStopOrder();
			this._secondShip.ShipOrder.SetShipStopOrder();
			this._secondShip.BreakAllExistingConnections();
			MatrixFrame bodyWorldTransform = this._playerShip.GameEntity.GetBodyWorldTransform();
			bodyWorldTransform.rotation.u = Vec3.Up;
			bodyWorldTransform.rotation.f = bodyWorldTransform.rotation.s.CrossProductWithUpAsLeftParameter().NormalizedCopy();
			bodyWorldTransform.rotation.s = bodyWorldTransform.rotation.f.CrossProductWithUp();
			bodyWorldTransform.origin += bodyWorldTransform.rotation.s * (this._playerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.x * 0.5f + this._secondShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.x * 0.5f + 1f);
			this._navalShipsLogic.TeleportShip(this._secondShip, bodyWorldTransform, false, false, true);
			this._secondShip.TryToMaintainConnectionToAnotherShip(this._playerShip, true, false);
			if (isFirstShipSelected)
			{
				this._navalShipsLogic.TransferShipToTeam(this._secondShip, base.Mission.PlayerTeam, null, 8);
			}
			else
			{
				Formation formation = this._playerShip.Formation;
				Formation formation2 = base.Mission.PlayerTeam.GetFormation(1);
				this._navalShipsLogic.TransferShipToFormation(this._playerShip, formation2);
				this._navalShipsLogic.TransferShipToTeam(this._secondShip, base.Mission.PlayerTeam, formation, 8);
			}
			this._playerShip.Formation.PlayerOwner = Agent.Main;
			this._secondShip.Formation.PlayerOwner = Agent.Main;
			MissionShip missionShip = isFirstShipSelected ? this._secondShip : this._playerShip;
			MissionShip missionShip2;
			bool flag = this._navalAgentsLogic.IsAgentOnAnyShip(this._gangradirAgent, out missionShip2, 0);
			if (flag && missionShip2 != missionShip)
			{
				this._navalAgentsLogic.TransferAgentToShip(this._gangradirAgent, missionShip);
			}
			else if (!flag)
			{
				this._navalAgentsLogic.AddAgentToShip(this._gangradirAgent, missionShip);
			}
			MissionShip missionShip3 = isFirstShipSelected ? this._playerShip : this._secondShip;
			Team team = Agent.Main.Team;
			foreach (Agent agent in team.ActiveAgents)
			{
				if (agent != this._gangradirAgent)
				{
					MissionShip missionShip4;
					bool flag2 = this._navalAgentsLogic.IsAgentOnAnyShip(agent, out missionShip4, team.TeamSide);
					if (flag2 && missionShip4 != missionShip3)
					{
						this._navalAgentsLogic.TransferAgentToShip(agent, missionShip3);
					}
					else if (!flag2)
					{
						this._navalAgentsLogic.AddAgentToShip(agent, missionShip3);
					}
				}
			}
			this.ReplenishPlayerShipTroops();
			this.SpawnAllyPrisonerAgents(isFirstShipSelected ? this._secondShip : this._playerShip);
			this._navalAgentsLogic.AssignCaptainToShip(Agent.Main, missionShip3, null);
			this._navalAgentsLogic.AssignCaptainToShip(this._gangradirAgent, missionShip, null);
			this._playerShip.Formation.SetControlledByAI(false, false);
			this._secondShip.Formation.SetControlledByAI(false, false);
			this._playerShip.ShipOrder.SetCutLoose(false);
			this._secondShip.ShipOrder.SetCutLoose(false);
			this._playerShip.ShipOrder.SetBoardingTargetShip(null);
			this._secondShip.ShipOrder.SetBoardingTargetShip(null);
			this._playerShip.ShipOrder.MakeEnemyOnShipExpire();
			this._secondShip.ShipOrder.MakeEnemyOnShipExpire();
			this._playerShip.ShipOrder.SetOrderOarsmenLevel(2);
			this._secondShip.ShipOrder.SetOrderOarsmenLevel(2);
			this._gangradirAgent.Controller = 1;
			string keyHyperlinkText = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("MissionOrderHotkeyCategory", 80), 1f);
			GameTexts.SetVariable("SHIP_COMMANDING_TUTORIAL_GROUP_KEY", keyHyperlinkText);
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._playerShip.ShipOrder.Tick();
			this._secondShip.ShipOrder.Tick();
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(0);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
			this._playerShip.ShipControllerMachine.PilotStandingPoint.IsDisabledForPlayers = false;
			this._secondShip.ShipControllerMachine.PilotStandingPoint.IsDisabledForPlayers = false;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00013184 File Offset: 0x00011384
		private void ReplenishPlayerShipTroops()
		{
			int count = Agent.Main.Team.ActiveAgents.Count;
			int num = 14 - count;
			if (num > 0)
			{
				CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_melee");
				CharacterObject object2 = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_ranged");
				int num2 = num / 2;
				int num3 = num / 2;
				num2 += num - (num2 + num3);
				for (int i = 0; i < num2; i++)
				{
					this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, @object, -1, default(UniqueTroopDescriptor), false, true), this._playerShip);
				}
				for (int j = 0; j < num3; j++)
				{
					this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, object2, -1, default(UniqueTroopDescriptor), false, true), this._playerShip);
				}
				this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00013278 File Offset: 0x00011478
		private void OnSecondEnemyShipCleared()
		{
			object obj = new TextObject("{=R4Gqskgq}Victory", null);
			TextObject textObject = new TextObject("{=tEK1RK5N}Once again, you are victorious. Gunnar, meanwhile, inspects the fallen pirates, and soon finds one who is only lightly wounded and able to speak.", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), "", new Action(this.OnVictoryPopUpClosed), null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x000132E4 File Offset: 0x000114E4
		private void OnVictoryPopUpClosed()
		{
			this._isMissionSuccessful = true;
			PlayerEncounter.Battle.SetOverrideWinner(PlayerEncounter.Battle.PlayerSide);
			base.Mission.EndMission();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001330C File Offset: 0x0001150C
		private void OnPlayerTeamDefeated()
		{
			this._isMissionFailed = true;
			PlayerEncounter.Battle.SetOverrideWinner(PlayerEncounter.Battle.GetOtherSide(PlayerEncounter.Battle.PlayerSide));
			base.Mission.EndMission();
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001333E File Offset: 0x0001153E
		public bool HaveAllyShipsBeenCutLoose()
		{
			return !this._playerShip.GetIsThereActiveBridgeTo(this._secondShip);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00013354 File Offset: 0x00011554
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool result = false;
			if (this._isMissionSuccessful)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, true);
				result = true;
			}
			else if (this._isMissionFailed)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				result = true;
			}
			return result;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00013395 File Offset: 0x00011595
		private void OnPlayerOrdered(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, object[] delegateParams)
		{
			if (!this._hasShownChargeNotification && !this._isSecondPhaseSetup && (orderType == 4 || orderType == 5))
			{
				this.ShowChargeNotification();
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000133B5 File Offset: 0x000115B5
		private void ShowChargeNotification()
		{
			this._currentNotificationText = new TextObject("{=J0O71ubZ}The lines are holding! At them, lads!", null);
			this._hasShownChargeNotification = true;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000133CF File Offset: 0x000115CF
		private void ShowSecondPhaseChargeNotification()
		{
			this._currentNotificationText = new TextObject("{=8WDTkhc0}Strike hard, boys! Finish them!", null);
			this._hasShownSecondPhaseChargeNotification = true;
		}

		// Token: 0x04000182 RID: 386
		private const int InitialAllyMeleeTroopCount = 10;

		// Token: 0x04000183 RID: 387
		private const int InitialAllyRangedTroopCount = 10;

		// Token: 0x04000184 RID: 388
		private const int SecondPhaseMinTotalAllyTroopCount = 14;

		// Token: 0x04000185 RID: 389
		private const int SecondPhasePrisonerMeleeTroopCount = 7;

		// Token: 0x04000186 RID: 390
		private const int SecondPhasePrisonerRangedTroopCount = 7;

		// Token: 0x04000187 RID: 391
		private const float AfterFightShipChangeDuration = 0.5f;

		// Token: 0x04000188 RID: 392
		private const string AllyMeleeTroopStringId = "gangradirs_kin_melee";

		// Token: 0x04000189 RID: 393
		private const string AllyRangedTroopStringId = "gangradirs_kin_ranged";

		// Token: 0x0400018A RID: 394
		private const string EnemyTroopStringId = "sea_hounds_pups";

		// Token: 0x0400018B RID: 395
		private const float MissionStateChangeTimer = 3f;

		// Token: 0x0400018C RID: 396
		private const float WindStrength = 1.5f;

		// Token: 0x0400018D RID: 397
		private const float FadeDuration = 0.5f;

		// Token: 0x0400018E RID: 398
		private const float BlackScreenDuration = 0.75f;

		// Token: 0x0400018F RID: 399
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000190 RID: 400
		private static readonly Dictionary<string, string> SecondShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000191 RID: 401
		private static readonly Dictionary<string, string> ReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000192 RID: 402
		private bool _isMissionInitialized;

		// Token: 0x04000193 RID: 403
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x04000194 RID: 404
		private Agent _gangradirAgent;

		// Token: 0x04000195 RID: 405
		private MissionShip _playerShip;

		// Token: 0x04000196 RID: 406
		private MissionShip _secondShip;

		// Token: 0x04000197 RID: 407
		private MissionShip _reinforcementShip;

		// Token: 0x04000198 RID: 408
		private readonly MobileParty _pirateParty;

		// Token: 0x04000199 RID: 409
		private MissionTimer _victoryTimer;

		// Token: 0x0400019A RID: 410
		private MissionTimer _defeatTimer;

		// Token: 0x0400019B RID: 411
		private float _notificationTimer = 15f;

		// Token: 0x0400019C RID: 412
		private TextObject _currentNotificationText;

		// Token: 0x0400019D RID: 413
		private bool _isInSecondPhase;

		// Token: 0x0400019E RID: 414
		private bool _isMissionSuccessful;

		// Token: 0x0400019F RID: 415
		private bool _isMissionFailed;

		// Token: 0x040001A0 RID: 416
		private bool _hasShownChargeNotification;

		// Token: 0x040001A1 RID: 417
		private bool _hasShownSecondPhaseChargeNotification;

		// Token: 0x040001A2 RID: 418
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040001A3 RID: 419
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x040001A4 RID: 420
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x040001A5 RID: 421
		private bool _isGangradirAfterFightFirstNotificationShown;

		// Token: 0x040001A6 RID: 422
		private bool _isGangradirAfterFightSecondNotificationShown;

		// Token: 0x040001A7 RID: 423
		private float _afterFightShipChangeTimer;

		// Token: 0x040001A8 RID: 424
		private bool _isShipTransferQueued;

		// Token: 0x040001A9 RID: 425
		private bool _isSecondShipSelected;

		// Token: 0x040001AA RID: 426
		private readonly int _pirateTroopCount;

		// Token: 0x040001AB RID: 427
		private bool _isDialogueQueued;

		// Token: 0x040001AC RID: 428
		private bool _isSecondPhaseSetup;

		// Token: 0x040001AD RID: 429
		private float _dialogueTimer;
	}
}
