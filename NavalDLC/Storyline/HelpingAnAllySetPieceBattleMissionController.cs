using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.AI.Tactics;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Captivity;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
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
	// Token: 0x02000028 RID: 40
	public class HelpingAnAllySetPieceBattleMissionController : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000BF3C File Offset: 0x0000A13C
		public HelpingAnAllySetPieceBattleMissionController(MobileParty merchantParty, MobileParty seaHoundsParty)
		{
			this._merchantParty = merchantParty;
			this._seaHoundsParty = seaHoundsParty;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000BF8C File Offset: 0x0000A18C
		public override void OnMissionTick(float dt)
		{
			if (!this._isMissionInitialized)
			{
				this._isMissionInitialized = true;
				this.UpdateEntityReferences();
				this._agentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
				NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				this._agentsLogic.SetDeploymentMode(true);
				missionBehavior.SetDeploymentMode(true);
				missionBehavior.SetTeamShipDeploymentLimit(0, NavalShipDeploymentLimit.Max());
				missionBehavior.SetTeamShipDeploymentLimit(1, NavalShipDeploymentLimit.Max());
				missionBehavior.SetTeamShipDeploymentLimit(2, NavalShipDeploymentLimit.Max());
				Team team = Mission.GetTeam(0);
				Formation formation = team.GetFormation(0);
				team.SetPlayerRole(true, true);
				Formation formation2 = Mission.GetTeam(1).GetFormation(0);
				Team team2 = Mission.GetTeam(2);
				Formation formation3 = team2.GetFormation(0);
				Formation formation4 = team2.GetFormation(1);
				this._playerShip = this.CreateShip("longship_storyline_q1", "player_ship_sp", formation, PartyBase.MainParty, DefaultFigureheads.Dragon, HelpingAnAllySetPieceBattleMissionController.PlayerShipUpgradePieces);
				if (missionBehavior != null)
				{
					missionBehavior.TeleportShip(this._playerShip, this._playerShip.GlobalFrame, false, false, true);
				}
				Scene scene = Mission.Current.Scene;
				MatrixFrame globalFrame = this._playerShip.GlobalFrame;
				Vec2 vec = globalFrame.rotation.f.AsVec2;
				scene.SetGlobalWindVelocity(ref vec);
				this._allyShip = this.CreateShip("ship_trade_cog_q1", "ally_ship_sp", formation2, PartyBase.MainParty, null, HelpingAnAllySetPieceBattleMissionController.AllyShipUpgradePieces);
				if (missionBehavior != null)
				{
					missionBehavior.TeleportShip(this._allyShip, this._allyShip.GlobalFrame, false, false, true);
				}
				this._pursuerShip1 = this.CreateShip("northern_medium_ship", "sea_hound_ship_1_sp", formation3, this._seaHoundsParty.Party, DefaultFigureheads.Viper, HelpingAnAllySetPieceBattleMissionController.Enemy1ShipUpgradePieces);
				this._pursuerShip2 = this.CreateShip("ship_lightlongship_q1", "sea_hound_ship_2_sp", formation4, this._seaHoundsParty.Party, DefaultFigureheads.Ram, HelpingAnAllySetPieceBattleMissionController.Enemy2ShipUpgradePieces);
				if (missionBehavior != null)
				{
					missionBehavior.TeleportShip(this._pursuerShip1, this._pursuerShip1.GlobalFrame, false, false, true);
				}
				if (missionBehavior != null)
				{
					missionBehavior.TeleportShip(this._pursuerShip2, this._pursuerShip2.GlobalFrame, false, false, true);
				}
				base.Mission.DefenderTeam.TeamAI.ClearTacticOptions();
				base.Mission.DefenderTeam.AddTacticOption(new TacticNavalLineDefense(base.Mission.DefenderTeam));
				base.Mission.AttackerTeam.TeamAI.ClearTacticOptions();
				base.Mission.AttackerTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.AttackerTeam));
				this._playerShip.SetController(ShipControllerType.Player, true);
				this._playerShip.SetAnchor(false, false, 1f);
				if (missionBehavior != null)
				{
					missionBehavior.SetCanHaveConnectionCooldown(false);
				}
				this._pursuerShip1.SetController(ShipControllerType.AI, true);
				this._pursuerShip2.SetController(ShipControllerType.AI, true);
				this._pursuerShip1.ShipOrder.SetShipEngageOrder(this._allyShip);
				this._pursuerShip2.ShipOrder.SetShipEngageOrder(this._allyShip);
				this._pursuerShip1.SetShipOrderActive(true);
				this._pursuerShip2.SetShipOrderActive(true);
				this._pursuerShip1.SetCanBeTakenOver(false);
				this._pursuerShip2.SetCanBeTakenOver(false);
				this._allyShip.SetShipOrderActive(true);
				this.UpdateEntityReferences();
				this.SpawnPlayer();
				formation.PlayerOwner = Agent.Main;
				this.SpawnPlayerShipAgents();
				this.SpawnAllyShipAgents(this._allyShip);
				this.SpawnEnemyAgents(this._pursuerShip1, "sea_hounds_pups", 28, "sea_hounds", 2);
				this.SpawnEnemyAgents(this._pursuerShip2, "sea_hounds_pups", 16, "sea_hounds", 2);
				team.SetPlayerRole(true, true);
				foreach (Team team3 in Mission.Current.Teams)
				{
					team3.MasterOrderController.SelectAllFormations(false);
					team3.MasterOrderController.SetOrder(34);
					team3.MasterOrderController.ClearSelectedFormations();
				}
				int j;
				int i;
				for (i = 1; i <= 6; i = j + 1)
				{
					GameEntity item = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("volume_box_" + i));
					this._waypoints.Add(item);
					j = i;
				}
				this._agentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._playerShip, null);
				this._agentsLogic.AssignAndTeleportCrewToShipMachines(0);
				this._agentsLogic.AssignAndTeleportCrewToShipMachines(1);
				this._agentsLogic.AssignAndTeleportCrewToShipMachines(2);
				Mission.Current.OnDeploymentFinished();
				this._agentsLogic.SetDeploymentMode(false);
				missionBehavior.SetDeploymentMode(false);
				Scene scene2 = Mission.Current.Scene;
				globalFrame = this._entities.First((GameEntity t) => t.HasTag("sp_wind")).GetGlobalFrame();
				vec = globalFrame.rotation.f.AsVec2;
				vec = vec.Normalized() * 2f;
				scene2.SetGlobalWindStrengthVector(ref vec);
				CampaignInformationManager.AddDialogLine(new TextObject("{=FkFpeYSI}Look - there's two of them giving chase. We'll have to take one down quickly, and hope the Vlandians can hold the other off until we reach them.", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
				HelpingAnAllyMissionObjective helpingAnAllyMissionObjective = new HelpingAnAllyMissionObjective(Mission.Current);
				this._missionObjectiveLogic.StartObjective(helpingAnAllyMissionObjective);
				this._playerShip.SetCustomSailSetting(false, SailInput.Raised);
				this.OnShipsInitializedEvent();
			}
			this.HandleShipOrders();
			this._drownCheckTimer += dt;
			if (this._drownCheckTimer >= this._drownCheckDuration)
			{
				this._drownCheckTimer = 0f;
				this.CheckDrowningAgents(this._pursuerShip1);
				this.CheckDrowningAgents(this._pursuerShip2);
			}
			if (this._isVictoryQueued)
			{
				this._victoryPopUpTimer += dt;
				if (this._victoryPopUpTimer >= this._victoryPopUpDelay)
				{
					this._isVictoryQueued = false;
					this.OpenVictoryPopUp();
				}
			}
			if (this._isDefeatQueued)
			{
				this._defeatTimer += dt;
				if (!this._isFadeOutTriggered && this._defeatTimer >= 2f)
				{
					this._isFadeOutTriggered = true;
					this.StartDefeatFadeOut();
				}
				if (this._defeatTimer >= 5f)
				{
					this._isDefeatQueued = false;
					this.OnMissionFailed();
				}
			}
			if (!this._playerShip.GetIsConnected())
			{
				this._notificationTimer += dt;
				if (this._notificationTimer > 10f)
				{
					this._notificationTimer = 0f;
					if (this.HasSailThrust())
					{
						if (this._playerShip.SailTargetSetting < 1f)
						{
							CampaignInformationManager.AddDialogLine(new TextObject("{=cGay4oWJ}The wind is with us. Should we unfurl the sail?", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
							return;
						}
					}
					else if (this._playerShip.SailTargetSetting > 0f)
					{
						CampaignInformationManager.AddDialogLine(new TextObject("{=IpjMuSVa}The wind is blowing against us. Best furl the sail.", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
						return;
					}
				}
			}
			else
			{
				this._notificationTimer = 0f;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000C640 File Offset: 0x0000A840
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000C65F File Offset: 0x0000A85F
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000C678 File Offset: 0x0000A878
		private MissionShip CreateShip(string shipHullId, string spawnPointId, Formation formation, PartyBase owner = null, Figurehead figurehead = null, Dictionary<string, string> upgradePieces = null)
		{
			Ship ship = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			if (figurehead != null)
			{
				ship.ChangeFigurehead(figurehead);
			}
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
			MissionShip missionShip = this.CreateMissionShip(ship, spawnPointId, formation);
			this.ChangeShipColors(missionShip, owner.MapFaction.Color, owner.MapFaction.Color2);
			return missionShip;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000C740 File Offset: 0x0000A940
		private void ChangeShipColors(MissionShip missionShip, uint color1, uint color2)
		{
			foreach (GameEntity sailEntity in missionShip.SailMeshEntities)
			{
				this.SetSailColors(sailEntity, color1, color2);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000C798 File Offset: 0x0000A998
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

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C854 File Offset: 0x0000AA54
		private void OnShipsEngaged(MissionShip ship1, MissionShip ship2)
		{
			int activeAgentCountOfShip = this._agentsLogic.GetActiveAgentCountOfShip(ship1);
			int activeAgentCountOfShip2 = this._agentsLogic.GetActiveAgentCountOfShip(ship2);
			if (activeAgentCountOfShip > 0 && activeAgentCountOfShip2 > 0)
			{
				ship1.ShipOrder.SetShipEngageOrder(ship2);
				ship2.ShipOrder.SetShipEngageOrder(ship1);
				this.AddFightBehaviors(ship1);
				this.AddFightBehaviors(ship2);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000C8A8 File Offset: 0x0000AAA8
		private void HandleShipOrders()
		{
			if (this.AreShipsWithinDistance(this._pursuerShip1, this._playerShip, 30f))
			{
				this.OnShipsEngaged(this._pursuerShip1, this._playerShip);
				this._isPursuer1ShipEngaged = true;
			}
			else if (this._isPursuer1ShipEngaged)
			{
				this.CalmAgentsOfShip(this._playerShip);
				this.CalmAgentsOfShip(this._pursuerShip1);
				this._isPursuer1ShipEngaged = false;
			}
			if (this.AreShipsWithinDistance(this._pursuerShip2, this._playerShip, 30f))
			{
				this.OnShipsEngaged(this._pursuerShip2, this._playerShip);
				this._isPursuer2ShipEngaged = true;
			}
			else if (this._isPursuer2ShipEngaged)
			{
				this.CalmAgentsOfShip(this._playerShip);
				this.CalmAgentsOfShip(this._pursuerShip2);
				this._isPursuer2ShipEngaged = false;
			}
			if (this.AreShipsWithinDistance(this._pursuerShip1, this._allyShip, 30f))
			{
				this.OnShipsEngaged(this._pursuerShip1, this._allyShip);
				this.OnMerchantsAboutToBeBoarded();
			}
			if (this.AreShipsWithinDistance(this._pursuerShip2, this._allyShip, 30f))
			{
				this.OnShipsEngaged(this._pursuerShip2, this._allyShip);
				this.OnMerchantsAboutToBeBoarded();
			}
			if (this.AreShipsWithinDistance(this._pursuerShip1, this._playerShip, 10f))
			{
				this._pursuerShip1.ShipOrder.SetShipEngageOrder(this._playerShip);
				this._pursuerShip1.ShipOrder.SetBoardingTargetShip(this._playerShip);
			}
			else if (!this._pursuerShip1.GetIsConnected())
			{
				this._pursuerShip1.ShipOrder.SetShipEngageOrder(this._allyShip);
				this._pursuerShip1.ShipOrder.SetBoardingTargetShip(this._allyShip);
			}
			if (this.AreShipsWithinDistance(this._pursuerShip2, this._playerShip, 10f))
			{
				this._pursuerShip2.ShipOrder.SetShipEngageOrder(this._playerShip);
				this._pursuerShip2.ShipOrder.SetBoardingTargetShip(this._playerShip);
			}
			else if (!this._pursuerShip2.GetIsConnected())
			{
				this._pursuerShip2.ShipOrder.SetShipEngageOrder(this._allyShip);
				this._pursuerShip2.ShipOrder.SetBoardingTargetShip(this._allyShip);
			}
			GameEntity gameEntity = this._waypoints[this._currentWaypointIndex];
			if ((gameEntity.GlobalPosition - this._allyShip.GlobalFrame.origin).LengthSquared <= 10000f)
			{
				this._currentWaypointIndex = (this._currentWaypointIndex + 1) % 6;
			}
			ShipOrder shipOrder = this._allyShip.ShipOrder;
			Vec2 asVec = gameEntity.GlobalPosition.AsVec2;
			shipOrder.SetShipMovementOrder(asVec);
			if (!this._isAllyBoardedNotificationGiven && (this._allyShip.GetIsThereActiveBridgeTo(this._pursuerShip1) || this._allyShip.GetIsThereActiveBridgeTo(this._pursuerShip2)))
			{
				this._isAllyBoardedNotificationGiven = true;
				CampaignInformationManager.AddDialogLine(new TextObject("{=J83UkY9F}They’re boarding the Vlandians!", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
			}
			if (!this._hasPlayerEngagedEnemyNotificationGiven && (this._playerShip.GetIsThereActiveBridgeTo(this._pursuerShip1) || this._playerShip.GetIsThereActiveBridgeTo(this._pursuerShip2)))
			{
				this._hasPlayerEngagedEnemyNotificationGiven = true;
				CampaignInformationManager.AddDialogLine(new TextObject("{=LABFnNwV}The grapples have caught. Cut them down!", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		private void OnMerchantsAboutToBeBoarded()
		{
			if (!this._isAllyAboutToBeBoardedNotificationGiven)
			{
				this._isAllyAboutToBeBoardedNotificationGiven = true;
				CampaignInformationManager.AddDialogLine(new TextObject("{=Iy0a0ucw}I think the Vlandians are about to be overtaken and boarded.", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000CC10 File Offset: 0x0000AE10
		private MissionShip CreateMissionShip(Ship ship, string spawnPointId, Formation formation)
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointId));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			return missionBehavior.SpawnShip(ship, globalFrame, formation.Team, formation, false, 8, true);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		private void SpawnPlayer()
		{
			WeakGameEntity weakGameEntity = this._playerShip.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_captain").FirstOrDefault<WeakGameEntity>();
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new SimpleAgentOrigin(Hero.MainHero.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = weakGameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(ref globalPosition);
			Vec2 asVec = weakGameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(ref asVec).NoHorses(true).NoWeapons(false).Formation(formation);
			Mission.Current.SpawnAgent(agentBuildData3, false).Controller = 2;
			this._agentsLogic.AddAgentToShip(Agent.Main, this._playerShip);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		private void SpawnPlayerShipAgents()
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			int num = 33;
			missionBehavior.SetDesiredTroopCountOfShip(this._playerShip, num + 1);
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_melee");
			CharacterObject object2 = Campaign.Current.ObjectManager.GetObject<CharacterObject>("gangradirs_kin_ranged");
			int deckFrameCount = this._playerShip.DeckFrameCount;
			int num2 = 0;
			while (num2 < deckFrameCount && num2 < num)
			{
				CharacterObject characterObject = @object;
				if (num2 >= 32)
				{
					characterObject = object2;
				}
				MatrixFrame nextOuterInnerSpawnGlobalFrame = this._playerShip.GetNextOuterInnerSpawnGlobalFrame();
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, characterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				missionBehavior.AddAgentToShip(agent, this._playerShip);
				num2++;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000CEC8 File Offset: 0x0000B0C8
		private void SpawnEnemyAgents(MissionShip ship, string troopType1, int troopType1Count, string troopType2, int troopType2Count)
		{
			int num = troopType1Count + troopType2Count;
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, num);
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>(troopType1);
			CharacterObject object2 = Campaign.Current.ObjectManager.GetObject<CharacterObject>(troopType2);
			int deckFrameCount = ship.DeckFrameCount;
			for (int i = 0; i < deckFrameCount; i++)
			{
				CharacterObject characterObject = @object;
				if (i >= num)
				{
					break;
				}
				if (i >= troopType1Count)
				{
					characterObject = object2;
				}
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new PartyAgentOrigin(this._seaHoundsParty.Party, characterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerEnemyTeam).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				missionBehavior.AddAgentToShip(agent, ship);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		private void SpawnAllyShipAgents(MissionShip ship)
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, 12);
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("vlandian_fortune_seekers");
			int deckFrameCount = ship.DeckFrameCount;
			int num = 0;
			while (num < deckFrameCount && num < 12)
			{
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				AgentBuildData agentBuildData = new AgentBuildData(@object).TroopOrigin(new PartyAgentOrigin(this._merchantParty.Party, @object, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerAllyTeam).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				missionBehavior.AddAgentToShip(agent, ship);
				ship.Formation.PlayerOwner = Agent.Main;
				num++;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000D0DC File Offset: 0x0000B2DC
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (this._isMissionFailed || this._isMissionSuccessful)
			{
				return;
			}
			if (this._isPursuer1ShipEngaged && this._agentsLogic.GetActiveAgentCountOfShip(this._pursuerShip1) == 0)
			{
				this.CalmAgentsOfShip(this._playerShip);
				this._isPursuer1ShipEngaged = false;
				if (!this._hasPlayerClearedFirstEnemyNotificationGiven)
				{
					this._hasPlayerClearedFirstEnemyNotificationGiven = true;
					CampaignInformationManager.AddDialogLine(new TextObject("{=Xjm7x5vu}Hah! That's the end of them! Now, about the other one…", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
				}
			}
			if (this._isPursuer2ShipEngaged && this._agentsLogic.GetActiveAgentCountOfShip(this._pursuerShip2) == 0)
			{
				this.CalmAgentsOfShip(this._playerShip);
				this._isPursuer2ShipEngaged = false;
				if (!this._hasPlayerClearedSecondEnemyNotificationGiven)
				{
					this._hasPlayerClearedSecondEnemyNotificationGiven = true;
					CampaignInformationManager.AddDialogLine(new TextObject("{=2lX2bIwy}That's the last of them!", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
				}
			}
			MBReadOnlyList<Agent> activeAgents = base.Mission.PlayerAllyTeam.ActiveAgents;
			if (activeAgents != null && !this._isDefeatQueued && !this._isVictoryQueued)
			{
				if ((float)activeAgents.Count <= 3.6000001f || Extensions.IsEmpty<Agent>(base.Mission.PlayerTeam.ActiveAgents))
				{
					this.StartDefeatSequence();
				}
				else if (activeAgents.Count == 6)
				{
					CampaignInformationManager.AddDialogLine(new TextObject("{=zdQoMBZd}Most of the Vlandians are down! We haven't much time!", null), NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
				}
			}
			if (!this._isMissionSuccessful && Extensions.IsEmpty<Agent>(this._agentsLogic.GetActiveAgentsOfShip(this._pursuerShip1)) && Extensions.IsEmpty<Agent>(this._agentsLogic.GetActiveAgentsOfShip(this._pursuerShip2)))
			{
				this.OnAllPursuingShipsDefeated();
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000D268 File Offset: 0x0000B468
		private void CheckDrowningAgents(MissionShip ship)
		{
			foreach (Agent agent in this._agentsLogic.GetActiveAgentsOfShip(ship).ToList<Agent>())
			{
				if (!agent.IsMainAgent && agent.CurrentMortalityState == null && agent.IsInWater())
				{
					AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
					if (component != null)
					{
						component.DrownAgent();
					}
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		private void CalmAgentsOfShip(MissionShip targetShip)
		{
			foreach (Agent agent in this._agentsLogic.GetActiveAgentsOfShip(targetShip))
			{
				agent.SetAlarmState(0);
				AgentNavigator agentNavigator = agent.GetComponent<CampaignAgentComponent>().AgentNavigator;
				if (agentNavigator != null)
				{
					agentNavigator.RemoveBehaviorGroup<AlarmedBehaviorGroup>();
				}
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000D358 File Offset: 0x0000B558
		private bool AreShipsWithinDistance(MissionShip ship1, MissionShip ship2, float distance)
		{
			return (ship1.GlobalFrame.origin - ship2.GlobalFrame.origin).LengthSquared <= distance * distance;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000D390 File Offset: 0x0000B590
		private void OnAllPursuingShipsDefeated()
		{
			this._playerShip.ShipOrder.SetShipStopOrder();
			this._allyShip.ShipOrder.SetShipStopOrder();
			this._isVictoryQueued = true;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000D3BC File Offset: 0x0000B5BC
		private void OpenVictoryPopUp()
		{
			object obj = new TextObject("{=R4Gqskgq}Victory", null);
			TextObject textObject = new TextObject("{=p0HTLZzH}After the last Sea Hound is defeated, the merchants approach you...", null);
			TextObject textObject2 = new TextObject("{=DM6luo3c}Continue", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, false, textObject2.ToString(), null, new Action(this.OnVictoryPopUpClosed), null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000D426 File Offset: 0x0000B626
		private void OnVictoryPopUpClosed()
		{
			this._isMissionSuccessful = true;
			PlayerEncounter.Battle.SetOverrideWinner(PlayerEncounter.Battle.PlayerSide);
			base.Mission.EndMission();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000D44E File Offset: 0x0000B64E
		private void StartDefeatSequence()
		{
			this._isDefeatQueued = true;
			MBInformationManager.AddQuickInformation(new TextObject("{=fhEaEedK}Vlandian merchants have been destroyed.", null), 0, null, null, "");
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000D46F File Offset: 0x0000B66F
		private void StartDefeatFadeOut()
		{
			this.OnDefeatedEvent(1f);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000D481 File Offset: 0x0000B681
		private void OnMissionFailed()
		{
			this._isMissionFailed = true;
			PlayerEncounter.Battle.SetOverrideWinner(PlayerEncounter.Battle.GetOtherSide(PlayerEncounter.Battle.PlayerSide));
			base.Mission.EndMission();
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		private void AddFightBehaviors(MissionShip ship)
		{
			foreach (Agent agent in this._agentsLogic.GetActiveAgentsOfShip(ship))
			{
				AgentFlag agentFlags = agent.GetAgentFlags();
				agent.SetAgentFlags(agentFlags | 65536);
				CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
				AgentNavigator agentNavigator = component.AgentNavigator;
				if (agentNavigator == null)
				{
					agentNavigator = component.CreateAgentNavigator();
				}
				AlarmedBehaviorGroup alarmedBehaviorGroup = agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>();
				if (alarmedBehaviorGroup == null)
				{
					alarmedBehaviorGroup = agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>();
					alarmedBehaviorGroup.AddBehavior<FightBehavior>();
				}
				alarmedBehaviorGroup.SetScriptedBehavior<FightBehavior>();
				agent.SetAlarmState(3);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000D55C File Offset: 0x0000B75C
		private bool HasSailThrust()
		{
			Vec2 globalWindVelocity = base.Mission.Scene.GetGlobalWindVelocity();
			MatrixFrame matrixFrame = ref this._playerShip.GameEntity.GetGlobalFrame();
			Vec3 vec = globalWindVelocity.ToVec3(0f);
			Vec2 windDir = matrixFrame.rotation.TransformToLocal(ref vec).AsVec2.Normalized();
			List<MissionSail> sails = this._playerShip.Sails;
			float num = 0f;
			foreach (MissionSail missionSail in sails)
			{
				float num2 = -missionSail.SailObject.RightRotationLimit;
				float leftRotationLimit = missionSail.SailObject.LeftRotationLimit;
				float num3 = (leftRotationLimit - num2) * 0.01f;
				for (float num4 = num2; num4 <= leftRotationLimit; num4 += num3)
				{
					Vec2 forward = Vec2.Forward;
					forward.RotateCCW(num4);
					num += SailWindProfile.Instance.ComputeSailThrustValue(missionSail.SailObject.Type, forward, Vec2.Forward, windDir);
				}
			}
			return num > 0.1f;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000D680 File Offset: 0x0000B880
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

		// Token: 0x060001EA RID: 490 RVA: 0x0000D6C1 File Offset: 0x0000B8C1
		public void StartSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000D6C3 File Offset: 0x0000B8C3
		public void StopSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000D6C5 File Offset: 0x0000B8C5
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000D6C8 File Offset: 0x0000B8C8
		public float GetReinforcementInterval()
		{
			return 0f;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000D6CF File Offset: 0x0000B8CF
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000D6D4 File Offset: 0x0000B8D4
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			if (side == 1)
			{
				return from t in Mission.Current.PlayerEnemyTeam.ActiveAgents
				select t.Origin;
			}
			if (side == null)
			{
				List<IAgentOriginBase> list = new List<IAgentOriginBase>();
				list.AddRange(from t in Mission.Current.PlayerTeam.ActiveAgents
				select t.Origin);
				list.AddRange(from t in Mission.Current.PlayerAllyTeam.ActiveAgents
				select t.Origin);
				return list;
			}
			return null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000D795 File Offset: 0x0000B995
		public int GetNumberOfPlayerControllableTroops()
		{
			return 1;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000D798 File Offset: 0x0000B998
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x040000E1 RID: 225
		private const string PlayerShipId = "longship_storyline_q1";

		// Token: 0x040000E2 RID: 226
		private const string AllyShipId = "ship_trade_cog_q1";

		// Token: 0x040000E3 RID: 227
		private const string EnemyShip1Id = "northern_medium_ship";

		// Token: 0x040000E4 RID: 228
		private const string EnemyShip2Id = "ship_lightlongship_q1";

		// Token: 0x040000E5 RID: 229
		private const string AllyShipTroopType = "vlandian_fortune_seekers";

		// Token: 0x040000E6 RID: 230
		private const int AllyShipTroopCount = 12;

		// Token: 0x040000E7 RID: 231
		private const int PlayerShipTroopType1Count = 32;

		// Token: 0x040000E8 RID: 232
		private const int PlayerShipTroopType2Count = 1;

		// Token: 0x040000E9 RID: 233
		private const int EnemyShip1TroopType1Count = 28;

		// Token: 0x040000EA RID: 234
		private const string EnemyShip1TroopType2 = "sea_hounds";

		// Token: 0x040000EB RID: 235
		private const int EnemyShip1TroopType2Count = 2;

		// Token: 0x040000EC RID: 236
		private const int EnemyShip2TroopType1Count = 16;

		// Token: 0x040000ED RID: 237
		private const int EnemyShip2TroopType2Count = 2;

		// Token: 0x040000EE RID: 238
		private const string PlayerShipTroopType1 = "gangradirs_kin_melee";

		// Token: 0x040000EF RID: 239
		private const string PlayerShipTroopType2 = "gangradirs_kin_ranged";

		// Token: 0x040000F0 RID: 240
		private const string EnemyShip1TroopType1 = "sea_hounds_pups";

		// Token: 0x040000F1 RID: 241
		private MissionShip _playerShip;

		// Token: 0x040000F2 RID: 242
		private const string EnemyShip2TroopType1 = "sea_hounds_pups";

		// Token: 0x040000F3 RID: 243
		private MissionShip _allyShip;

		// Token: 0x040000F4 RID: 244
		private const string EnemyShip2TroopType2 = "sea_hounds";

		// Token: 0x040000F5 RID: 245
		private MissionShip _pursuerShip1;

		// Token: 0x040000F6 RID: 246
		private const float WindStrength = 2f;

		// Token: 0x040000F7 RID: 247
		private const int WayPointCount = 6;

		// Token: 0x040000F8 RID: 248
		private const float AiPlayerEngagementDistance = 10f;

		// Token: 0x040000F9 RID: 249
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x040000FA RID: 250
		private NavalAgentsLogic _agentsLogic;

		// Token: 0x040000FB RID: 251
		private const float ShipAgentsAlarmDistance = 30f;

		// Token: 0x040000FC RID: 252
		private const float DefeatFadeOutDelayDuration = 2f;

		// Token: 0x040000FD RID: 253
		private const float DefeatFadeOutDuration = 1f;

		// Token: 0x040000FE RID: 254
		private const float DefeatBlackScreenDuration = 2f;

		// Token: 0x040000FF RID: 255
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"oars",
				"oars_wide_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl2"
			}
		};

		// Token: 0x04000100 RID: 256
		private static readonly Dictionary<string, string> AllyShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"oars",
				"oars_wide_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000101 RID: 257
		private static readonly Dictionary<string, string> Enemy1ShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl1"
			}
		};

		// Token: 0x04000102 RID: 258
		private static readonly Dictionary<string, string> Enemy2ShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl1"
			}
		};

		// Token: 0x04000103 RID: 259
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x04000104 RID: 260
		private MobileParty _merchantParty;

		// Token: 0x04000105 RID: 261
		private MobileParty _seaHoundsParty;

		// Token: 0x04000106 RID: 262
		private MissionShip _pursuerShip2;

		// Token: 0x04000107 RID: 263
		private List<GameEntity> _waypoints = new List<GameEntity>();

		// Token: 0x04000108 RID: 264
		private bool _isAllyBoardedNotificationGiven;

		// Token: 0x04000109 RID: 265
		private int _currentWaypointIndex;

		// Token: 0x0400010A RID: 266
		private bool _isMissionInitialized;

		// Token: 0x0400010B RID: 267
		private bool _isMissionSuccessful;

		// Token: 0x0400010C RID: 268
		private bool _isAllyAboutToBeBoardedNotificationGiven;

		// Token: 0x0400010D RID: 269
		private bool _hasPlayerEngagedEnemyNotificationGiven;

		// Token: 0x0400010E RID: 270
		private bool _hasPlayerClearedFirstEnemyNotificationGiven;

		// Token: 0x0400010F RID: 271
		private bool _hasPlayerClearedSecondEnemyNotificationGiven;

		// Token: 0x04000110 RID: 272
		private bool _isPursuer1ShipEngaged;

		// Token: 0x04000111 RID: 273
		private bool _isMissionFailed;

		// Token: 0x04000112 RID: 274
		private bool _isPursuer2ShipEngaged;

		// Token: 0x04000113 RID: 275
		private float _drownCheckTimer;

		// Token: 0x04000114 RID: 276
		private float _drownCheckDuration = 3f;

		// Token: 0x04000115 RID: 277
		private bool _isVictoryQueued;

		// Token: 0x04000116 RID: 278
		private float _victoryPopUpTimer;

		// Token: 0x04000117 RID: 279
		private float _victoryPopUpDelay = 3f;

		// Token: 0x04000118 RID: 280
		private bool _isDefeatQueued;

		// Token: 0x04000119 RID: 281
		private bool _isFadeOutTriggered;

		// Token: 0x0400011A RID: 282
		private float _defeatTimer;

		// Token: 0x0400011B RID: 283
		private float _notificationTimer;

		// Token: 0x0400011C RID: 284
		public Action OnShipsInitializedEvent;

		// Token: 0x0400011D RID: 285
		public Action<float> OnDefeatedEvent;
	}
}
