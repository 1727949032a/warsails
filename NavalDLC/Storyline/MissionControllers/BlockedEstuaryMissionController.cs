using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Storyline.Objectives.Quest3;
using NavalDLC.Storyline.Objects;
using NavalDLC.Storyline.Quests;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.Objects.Usables;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000065 RID: 101
	public class BlockedEstuaryMissionController : MissionLogic
	{
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00020E27 File Offset: 0x0001F027
		public bool CanEndBattleNatively
		{
			get
			{
				return this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase3;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00020E32 File Offset: 0x0001F032
		private float BurningSpreadRateMultiplier
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00020E39 File Offset: 0x0001F039
		private float DefaultSpreadRate
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00020E40 File Offset: 0x0001F040
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00020E48 File Offset: 0x0001F048
		public BlockedEstuaryMissionController.BattlePhase CurrentPhase
		{
			get
			{
				return this._currentPhase;
			}
			private set
			{
				if (value != this._currentPhase)
				{
					this._currentPhase = value;
					Action onPhaseEnd = this.OnPhaseEnd;
					if (onPhaseEnd == null)
					{
						return;
					}
					onPhaseEnd();
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00020E6A File Offset: 0x0001F06A
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00020E72 File Offset: 0x0001F072
		public MissionShip BurningShip { get; private set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00020E7B File Offset: 0x0001F07B
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00020E83 File Offset: 0x0001F083
		public bool IsShipBurning { get; private set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00020E8C File Offset: 0x0001F08C
		public bool ShipsCollided
		{
			get
			{
				return this._shipsCollided;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00020E94 File Offset: 0x0001F094
		private bool IsEnding
		{
			get
			{
				return this._missionEndTimer != null;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00020E9F File Offset: 0x0001F09F
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00020EA7 File Offset: 0x0001F0A7
		public bool CollisionImminent { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00020EB0 File Offset: 0x0001F0B0
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x00020EB8 File Offset: 0x0001F0B8
		public bool LastExitZoneReached { get; private set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00020EC1 File Offset: 0x0001F0C1
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00020EC9 File Offset: 0x0001F0C9
		private MissionShip TargetShip { get; set; }

		// Token: 0x060005D2 RID: 1490 RVA: 0x00020ED4 File Offset: 0x0001F0D4
		public BlockedEstuaryMissionController(MobileParty enemyParty, bool startFromCheckPoint)
		{
			this._enemyParty = enemyParty;
			this._startFromCheckPoint = startFromCheckPoint;
			this._checkPointReached = this._startFromCheckPoint;
			this.CollectShips();
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00020F34 File Offset: 0x0001F134
		private void CollectShips()
		{
			new MBList<IShipOrigin>();
			Ship playerShipOrigin = MobileParty.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull.StringId == "ship_trade_cog_q3") ?? MobileParty.MainParty.Ships.First<Ship>();
			Ship enemyBurningShip = this._enemyParty.Ships.FirstOrDefault((Ship x) => x.ShipHull.StringId == "burning_cog_ship");
			this._enemyShipOrigins = Extensions.ToMBList<IShipOrigin>((from x in this._enemyParty.Ships
			where x != enemyBurningShip
			select x).Cast<IShipOrigin>());
			this._playerBurningShipOrigin = MobileParty.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull.StringId == "burning_fishing_ship");
			this._enemyBurningShipOrigin = enemyBurningShip;
			this._playerShipOrigin = playerShipOrigin;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00021038 File Offset: 0x0001F238
		public override void OnMissionTick(float dt)
		{
			if (!this._initialized)
			{
				this.Initialize();
			}
			if (this._missionEndTimer != null && this._missionEndTimer.Check(false))
			{
				this.OnFinalize();
			}
			if ((Agent.Main == null || !Agent.Main.IsActive()) && !this.IsEnding)
			{
				this.OnFail(new TextObject("{=ay5y18aq}You pass out from the pain of your wounds.", null));
			}
			switch (this.CurrentPhase)
			{
			case BlockedEstuaryMissionController.BattlePhase.Phase1:
				this.TickMissionPhase1(dt);
				break;
			case BlockedEstuaryMissionController.BattlePhase.Phase2:
				this.TickMissionPhase2(dt);
				break;
			case BlockedEstuaryMissionController.BattlePhase.Phase3:
				this.TickMissionPhase3(dt);
				break;
			}
			this.TickParticlesAndBurningSystems(dt);
			this.TickGangradir(dt);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000210E0 File Offset: 0x0001F2E0
		private void TickMissionPhase1(float dt)
		{
			MatrixFrame globalFrame = this.BurningShip.GlobalFrame;
			if (this._collisionTimer != null && this._collisionTimer.Check(false) && !this.IsEnding)
			{
				this.OnFail(new TextObject("{=CAyVaV0Y}Your fireship missed its target! The enemy flagship is unscathed.", null));
			}
			else if (this.IsShipBurning)
			{
				MissionShip burningShip = this.BurningShip;
				if (this._missionPhaseEndTimer != null && this._missionPhaseEndTimer.Check(false))
				{
					this.ProceedToPhase2();
					this._missionPhaseEndTimer = null;
				}
				else if (Agent.Main.IsInWater())
				{
					if (this._shipsCollided && this._missionPhaseEndTimer == null)
					{
						this.DestroyCollidingShips();
						this._missionPhaseEndTimer = new MissionTimer(6f);
					}
				}
				else if (this._jumpingZone.IsPointIn(globalFrame.origin) && !this.IsEnding)
				{
					this.OnFail(new TextObject("{=Uj6t6FES}You missed the oppurtunity to jump off the ship.", null));
				}
				if (!this.IsEnding && this.BurningShip.IsDisabled && this._collisionTimer == null && !this._shipsCollided)
				{
					this.OnFail(new TextObject("{=S0L5Zi8a}Your ship is engulfed by flames.", null));
				}
				if (!this.IsEnding && this._jumpingZone.IsPointIn(globalFrame.origin) && this._collisionTimer == null)
				{
					this._collisionTimer = new MissionTimer(15f);
					this.CollisionImminent = true;
				}
				if (this.CollisionImminent && !this._enemiesPanicked && BlockedEstuaryMissionController.WillHitBoundingBox(this.BurningShip.GameEntity.GlobalPosition, this.BurningShip.Physics.LinearVelocity.AsVec2 * 3f, this.TargetShip.GameEntity.GlobalPosition + this.TargetShip.GameEntity.GetBoundingBoxMin(), this.TargetShip.GameEntity.GlobalPosition + this.TargetShip.GameEntity.GetBoundingBoxMax()))
				{
					this.MakeEnemiesPanic(this.TargetShip);
				}
			}
			if ((this._fire3Zone.IsPointIn(globalFrame.origin) || this._shipBurnProgress >= 0.6f) && !this._gangradirShouldEscape)
			{
				this.ShowGangradirEscapeNotification();
				this._gangradirShouldEscape = true;
				if (this._gangradir != null)
				{
					this.SetEscapePosition();
				}
			}
			if (!this.LastExitZoneReached && !this._showedLastWarning && !this.BurningShip.IsDisabled && !this.BurningShip.IsSinking && this.BurningShip.GameEntity.GlobalPosition.Distance(this.TargetShip.GameEntity.GlobalPosition) < 120f && !Agent.Main.IsInWater())
			{
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=yYkI9ezi}Jump now! You want your breeks to catch fire?", null), true);
				this._showedLastWarning = true;
			}
			if (this._jumpingZone.IsPointIn(globalFrame.origin) && !this.LastExitZoneReached)
			{
				this.LastExitZoneReached = true;
				Action onLastExitZoneReachedEvent = this.OnLastExitZoneReachedEvent;
				if (onLastExitZoneReachedEvent != null)
				{
					onLastExitZoneReachedEvent();
				}
				if (!this.IsShipBurning)
				{
					this.ActivateAllBurningSystems(this.DefaultSpreadRate);
				}
			}
			if (!this.CollisionImminent)
			{
				this.TickShipHealth(dt);
			}
			if (this._initialTriggerZone.IsPointIn(globalFrame.origin) && !this._initializeGangradirBurningShip)
			{
				this._initializeGangradirBurningShip = true;
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00021428 File Offset: 0x0001F628
		private void TickShipHealth(float dt)
		{
			if (!this._shipsCollided && this.IsShipBurning && this.BurningShip.HitPoints > 0f && !this.LastExitZoneReached)
			{
				float num = 0f;
				foreach (KeyValuePair<BurnShipObject, ValueTuple<BurningSystem, float>> keyValuePair in this._playerShipBurningSystems)
				{
					if (keyValuePair.Value.Item1 != null)
					{
						num += keyValuePair.Value.Item1.GetFlameProgress();
					}
				}
				num /= (float)this._playerShipBurningSystems.Count;
				this._shipDamageCheckTimer += dt;
				while (this._shipDamageCheckTimer > 0.1f)
				{
					this._shipDamageCheckTimer -= 0.1f;
					float rawDamage = (num - this._shipBurnProgress) * this.BurningShip.MaxHealth;
					this._shipBurnProgress = num;
					int num2;
					int num3;
					DamageTypes damageTypes;
					bool flag;
					this.BurningShip.DealDamage(rawDamage, null, out num2, out num3, out damageTypes, out flag);
					float fireDamage = (num - (1f - this.BurningShip.FireHitPoints / this.BurningShip.MaxFireHealth)) * this.BurningShip.MaxFireHealth;
					this.BurningShip.DealFireDamage(fireDamage);
				}
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00021580 File Offset: 0x0001F780
		private void EnableRamp(MissionShip targetShip)
		{
			targetShip.GameEntity.GetFirstChildEntityWithTagRecursive("ramp_holder").SetVisibilityExcludeParents(true);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000215AC File Offset: 0x0001F7AC
		private void MakeEnemiesPanic(MissionShip targetShip)
		{
			this.EnableRamp(targetShip);
			this._burntShipAgents = this._navalAgentsLogic.GetActiveAgentsOfShip(targetShip).ToList<Agent>();
			this._navalAgentsLogic.RemoveAllReservedTroopsFromShip(targetShip);
			targetShip.Formation.SetControlledByAI(true, false);
			targetShip.ShipOrder.FormationLeaveShip();
			for (int i = this._burntShipAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._burntShipAgents[i];
				Vec3 globalPosition = targetShip.GameEntity.GlobalPosition;
				Vec2 vec;
				vec..ctor(MBRandom.RandomFloatRanged(60f, 110f), MBRandom.RandomFloatRanged(70f, 120f));
				Vec2 vec2 = globalPosition.AsVec2 + ((MBRandom.RandomFloat < 0.5f) ? vec : (-vec));
				Agent agent2 = agent;
				Vec3 vec3 = vec2.ToVec3(0f) - agent.Position;
				vec3 = vec3.NormalizedCopy();
				agent2.SetTargetPositionAndDirection(ref vec2, ref vec3);
			}
			this._enemiesPanicked = true;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000216B4 File Offset: 0x0001F8B4
		private void TickParticlesAndBurningSystems(float dt)
		{
			if (this.IsShipBurning)
			{
				foreach (KeyValuePair<BurnShipObject, ValueTuple<BurningSystem, float>> keyValuePair in this._playerShipBurningSystems)
				{
					if (keyValuePair.Value.Item1 != null)
					{
						keyValuePair.Value.Item1.Tick(dt);
						keyValuePair.Value.Item1.CheckWater();
					}
				}
			}
			if (!this.BurningShip.IsDisabled && (!this.LastExitZoneReached || this._shipsCollided))
			{
				bool flag = true;
				foreach (KeyValuePair<BurnShipObject, ValueTuple<BurningSystem, float>> keyValuePair2 in this._playerShipBurningSystems)
				{
					if (keyValuePair2.Value.Item1 != null && !keyValuePair2.Value.Item1.FlamesReachedEnd())
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					this.DisableShip(this.BurningShip, true);
				}
			}
			if (this._shipsCollided)
			{
				this._enemyShipBurningSystem.Tick(dt);
				this._enemyShipBurningSystem.CheckWater();
			}
			if (this._enemyShipBurningSystem.FlamesReachedEnd() && !this.TargetShip.IsDisabled)
			{
				this.DisableShip(this.TargetShip, true);
			}
			bool flag2 = false;
			for (int i = this._projectileParticles.Count - 1; i >= 0; i--)
			{
				BlockedEstuaryMissionController.BurningProjectile burningProjectile = this._projectileParticles[i];
				bool flag3;
				burningProjectile.Tick(dt, out flag3);
				if (flag3)
				{
					burningProjectile.Clear();
					this._projectileParticles.RemoveAt(i);
				}
				else if (!flag2 && this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase1 && this.DoesShipCollideWithProjectile(this.BurningShip, burningProjectile))
				{
					flag2 = true;
				}
			}
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase1)
			{
				if (this.IsShipBurning)
				{
					if (this.LastExitZoneReached)
					{
						return;
					}
					using (Dictionary<BurnShipObject, ValueTuple<BurningSystem, float>>.Enumerator enumerator = this._playerShipBurningSystems.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<BurnShipObject, ValueTuple<BurningSystem, float>> keyValuePair3 = enumerator.Current;
							if (keyValuePair3.Value.Item1 != null)
							{
								float spreadRate = flag2 ? (keyValuePair3.Value.Item2 * this.BurningSpreadRateMultiplier) : keyValuePair3.Value.Item2;
								keyValuePair3.Value.Item1.SetSpreadRate(spreadRate);
							}
						}
						return;
					}
				}
				if (flag2)
				{
					this.ActivateAllBurningSystems(this.DefaultSpreadRate);
				}
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00021930 File Offset: 0x0001FB30
		private void BurnSails(MissionShip ship)
		{
			foreach (MissionSail missionSail in ship.Sails)
			{
				if (!missionSail.IsBurning())
				{
					missionSail.StartFire();
				}
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0002198C File Offset: 0x0001FB8C
		private void ToggleShipBallistas(MissionShip ship, bool enabled)
		{
			if (ship.ShipSiegeWeapon != null)
			{
				foreach (StandingPoint standingPoint in ship.ShipSiegeWeapon.StandingPoints)
				{
					standingPoint.IsDeactivated = !enabled;
				}
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000219F0 File Offset: 0x0001FBF0
		private void DisableShip(MissionShip ship, bool burnSails = true)
		{
			if (!ship.IsDisabled)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
				{
					shipAttachmentMachine.SetDisabled(false);
				}
				ship.ShipControllerMachine.SetDisabled(false);
				foreach (ClimbingMachine climbingMachine in ship.ClimbingMachines)
				{
					climbingMachine.SetDisabled(false);
				}
				foreach (ShipOarMachine shipOarMachine in ship.LeftSideShipOarMachines)
				{
					shipOarMachine.SetDisabled(false);
				}
				foreach (ShipOarMachine shipOarMachine2 in ship.RightSideShipOarMachines)
				{
					shipOarMachine2.SetDisabled(false);
				}
				this.ToggleShipBallistas(ship, false);
				if (ship.ShipControllerMachine.PilotAgent != null)
				{
					ship.ShipControllerMachine.PilotAgent.StopUsingGameObject(true, 1);
				}
				ship.ShipControllerMachine.SetDisabled(false);
				ship.SetDisabled(false);
				this.DisableTargetShipObject(ship);
				ship.SetAnchor(true, true, 1f);
				if (burnSails)
				{
					this.BurnSails(ship);
				}
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00021B70 File Offset: 0x0001FD70
		private void SetWindStrengthAndDirection(Vec2 direction, float strength)
		{
			Scene scene = Mission.Current.Scene;
			Vec2 vec = strength * direction;
			scene.SetGlobalWindVelocity(ref vec);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00021B98 File Offset: 0x0001FD98
		private void ProceedToPhase2()
		{
			this.IsShipBurning = true;
			this._shipsCollided = true;
			this.SpawnPlayerTradeShip();
			this.FadeoutEnemyAgents();
			this.SpawnEnemyAgentsOnRoad();
			this.DisableShip(this.BurningShip, true);
			this.DisableShip(this.TargetShip, true);
			this.ActivateEnemyShips();
			this.CollisionImminent = false;
			this._playerHorse = this.SpawnPlayerHorse();
			Vec3 randomPositionAroundPoint = base.Mission.GetRandomPositionAroundPoint(this._playerHorse.Position, 2f, 4f, false);
			this._horse = this.SpawnHorse(randomPositionAroundPoint, (randomPositionAroundPoint - Agent.Main.Position).AsVec2);
			this.TeleportMainAgent("sp_player_mount");
			this.PrepareGangradirForSecondPhase();
			if (this.IsGangradirActive())
			{
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=NB2HCGUq}Head for shore! There are a pair of horses waiting for us. We must ride quickly back to the Sturgians before the Sea Hounds can reorganize the blockade.", null), true);
			}
			else
			{
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=mlMbHCaG}Head for shore! There are a pair of horses waiting for you. Ride quickly back to the Sturgians before the Sea Hounds can reorganize the blockade.", null), false);
			}
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_wind");
			if (gameEntity != null)
			{
				this.SetWindStrengthAndDirection(gameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized(), gameEntity.GetGlobalScale().z);
			}
			this.CurrentPhase = BlockedEstuaryMissionController.BattlePhase.Phase2;
			this._missionObjectiveLogic.StartObjective(new SwimToShoreObjective(base.Mission, this._gangradir));
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00021CF0 File Offset: 0x0001FEF0
		public List<Agent> GetAgentsOfInterest()
		{
			List<Agent> list = new List<Agent>();
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2)
			{
				if (this._horse != null && this._horse.IsActive())
				{
					list.Add(this._horse);
				}
				if (this._playerHorse != null && this._playerHorse.IsActive())
				{
					list.Add(this._playerHorse);
				}
			}
			if (this.IsGangradirActive())
			{
				list.Add(this._gangradir);
			}
			return list;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00021D64 File Offset: 0x0001FF64
		private void PrepareGangradirForSecondPhase()
		{
			Vec3 randomPositionAroundPoint = base.Mission.GetRandomPositionAroundPoint(Agent.Main.Position, 1f, 3f, false);
			if (this._gangradir == null || !this._gangradir.IsActive())
			{
				this.SpawnGangradir(randomPositionAroundPoint, true);
			}
			else if (Agent.Main.Position.Distance(this._gangradir.Position) > 5f)
			{
				this._gangradir.TeleportToPosition(randomPositionAroundPoint);
			}
			this._gangradir.SetTeam(Team.Invalid, true);
			foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
			{
				agent.ResetEnemyCaches();
			}
			this._gangradir.GetComponent<CampaignAgentComponent>().AgentNavigator.ClearTarget();
			this._gangradir.SetAgentFlags(this._gangradir.GetAgentFlags() | 8192);
			this._gangradir.SetRidingOrder(1);
			this._gangradir.SetAlarmState(3);
			WorldPosition worldPosition;
			worldPosition..ctor(base.Mission.Scene, this._horse.Position);
			this._gangradir.SetScriptedPositionAndDirection(ref worldPosition, (this._horse.Position - this._gangradir.Position).AsVec2.RotationInRadians, true, 8);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00021EE4 File Offset: 0x000200E4
		private void SpawnEnemyAgentsOnRoad()
		{
			bool isNight = Campaign.Current.IsNight;
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("enemy_group_parent");
			if (gameEntity != null)
			{
				for (int i = 0; i < gameEntity.ChildCount; i++)
				{
					GameEntity child = gameEntity.GetChild(i);
					this._enemyAgentSpawnPoints.Add(new BlockedEstuaryMissionController.EnemySpawnPoint(child, MBObjectManager.Instance.GetObject<CharacterObject>(Extensions.GetRandomElement<string>(BlockedEstuaryMissionController._enemyAgentCharacterIds)), isNight));
				}
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00021F5C File Offset: 0x0002015C
		private void FadeoutEnemyAgents()
		{
			if (this._burntShipAgents != null)
			{
				foreach (Agent agent in this._burntShipAgents)
				{
					if (agent.IsActive())
					{
						agent.FadeOut(true, true);
					}
				}
			}
			this._burntShipAgents = null;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00021FC8 File Offset: 0x000201C8
		private void TeleportMainAgent(string spawnPointId)
		{
			MatrixFrame globalFrame = base.Mission.Scene.FindEntityWithTag(spawnPointId).GetGlobalFrame();
			Agent.Main.TeleportToPosition(globalFrame.origin);
			Agent.Main.LookDirection = globalFrame.rotation.f.NormalizedCopy();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00022017 File Offset: 0x00020217
		private static void ShowNotification(TextObject text, bool isAnnouncedByGunnar)
		{
			if (!isAnnouncedByGunnar)
			{
				MBInformationManager.AddQuickInformation(text, 0, null, null, "");
				return;
			}
			CampaignInformationManager.AddDialogLine(text, NavalStorylineData.Gangradir.CharacterObject, null, 0, 2);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00022040 File Offset: 0x00020240
		private void DestroyCollidingShips()
		{
			this.TargetShip.SetShipOrderActive(false);
			this.TargetShip.Formation.SetControlledByAI(false, false);
			this.TargetShip.SetAnchor(false, false, 1f);
			this.BurningShip.SetShipOrderActive(false);
			this.BurningShip.ShipOrder.SetFormation(null);
			this.TargetShip.ShipOrder.SetFormation(null);
			for (int i = this._burntShipAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._burntShipAgents[i];
				MissionShip missionShip;
				if (!agent.IsInWater() && this._navalAgentsLogic.IsAgentOnAnyShip(agent, out missionShip, 2) && missionShip == this.TargetShip)
				{
					Blow blow = default(Blow);
					blow.InflictedDamage = 1000;
					blow.DamagedPercentage = 1f;
					Blow blow2 = blow;
					agent.Die(blow2, -1);
				}
			}
			this.BurnSails(this.TargetShip);
			this.BurnSails(this.BurningShip);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00022135 File Offset: 0x00020335
		public void OnBurningMachineUsed(BurnShipObject burnShipObject)
		{
			this.ActivateBurningSystem(burnShipObject, this.DefaultSpreadRate);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00022144 File Offset: 0x00020344
		private void MakeGangradirEscapeShip()
		{
			if (this._gangradir.IsUsingGameObject)
			{
				this._gangradir.StopUsingGameObject(true, 1);
			}
			this.EnableRamp(this.BurningShip);
			Vec2 asVec = this._escapePosition.AsVec2;
			Vec3 escapePosition = this.GetEscapePosition(this.BurningShip);
			if (escapePosition.Distance(asVec.ToVec3(escapePosition.z)) > 10f)
			{
				this.SetEscapePosition(escapePosition);
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000221B2 File Offset: 0x000203B2
		private void ShowGangradirEscapeNotification()
		{
			BlockedEstuaryMissionController.ShowNotification(new TextObject("{=yXOnEQJ6}Our ship is ablaze! Get ready to jump!", null), this.IsGangradirActive());
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000221CA File Offset: 0x000203CA
		private void SetEscapePosition()
		{
			this.SetEscapePosition(this.GetEscapePosition(this.BurningShip));
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000221E0 File Offset: 0x000203E0
		private void SetEscapePosition(Vec3 position)
		{
			this._escapePosition = new WorldPosition(base.Mission.Scene, position);
			Agent gangradir = this._gangradir;
			Vec2 asVec = position.AsVec2;
			Vec3 vec = position - this._gangradir.Position;
			vec = vec.NormalizedCopy();
			gangradir.SetTargetPositionAndDirection(ref asVec, ref vec);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00022238 File Offset: 0x00020438
		private Vec3 GetEscapePosition(MissionShip ship)
		{
			return ship.GameEntity.GetGlobalFrame().rotation.f * 10f - ship.GameEntity.GetGlobalFrame().rotation.s * 15f + ship.GameEntity.GlobalPosition;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000222A4 File Offset: 0x000204A4
		public void ActivateAllBurningSystems(float spreadRate)
		{
			for (int i = 0; i < this._burningMachines.Count; i++)
			{
				this.ActivateBurningSystem(this._burningMachines[i], spreadRate);
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000222DC File Offset: 0x000204DC
		public void ActivateBurningSystem(BurnShipObject burnShipObject, float spreadRate)
		{
			if (burnShipObject != null)
			{
				ValueTuple<BurningSystem, float> valueTuple = this._playerShipBurningSystems[burnShipObject];
				this._playerShipBurningSystems[burnShipObject] = new ValueTuple<BurningSystem, float>(valueTuple.Item1, spreadRate);
			}
			this.IsShipBurning = true;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00022318 File Offset: 0x00020518
		private void TickMissionPhase2(float dt)
		{
			if (!this.IsEnding)
			{
				if (!this._startFromCheckPoint)
				{
					if (this._checkPointZone.IsPointIn(Agent.Main.Position) && !this._checkPointReached)
					{
						if (!this._enemyAgentSpawnPoints.Any((BlockedEstuaryMissionController.EnemySpawnPoint x) => x.Position.Distance(Agent.Main.Position) < 50f))
						{
							this.OnCheckPointReached();
						}
					}
					if (this._checkPointReached)
					{
						if (Agent.Main.HasMount)
						{
							this.TickHorse(Agent.Main);
						}
					}
					else
					{
						if (Agent.Main.HasMount)
						{
							float stat = Agent.Main.MountAgent.AgentDrivenProperties.GetStat(92);
							float num = (this.IsGangradirActive() && this._gangradir.HasMount) ? this._gangradir.MountAgent.AgentDrivenProperties.GetStat(92) : stat;
							if (!MBMath.ApproximatelyEqualsTo(stat, num, 1E-05f) && stat < num)
							{
								Agent.Main.MountAgent.AgentDrivenProperties.SetStat(92, num);
								Agent.Main.MountAgent.UpdateCustomDrivenProperties();
							}
						}
						bool flag = false;
						float stat2 = Agent.Main.AgentDrivenProperties.GetStat(66);
						float num2 = MathF.Max(stat2, 1f);
						if (!MBMath.ApproximatelyEqualsTo(stat2, num2, 1E-05f))
						{
							flag = true;
							Agent.Main.AgentDrivenProperties.SetStat(66, num2);
						}
						float stat3 = Agent.Main.AgentDrivenProperties.GetStat(67);
						float num3 = MathF.Max(stat3, 1f);
						if (!MBMath.ApproximatelyEqualsTo(stat3, num3, 1E-05f))
						{
							flag = true;
							Agent.Main.AgentDrivenProperties.SetStat(67, num3);
						}
						float stat4 = Agent.Main.AgentDrivenProperties.GetStat(96);
						float num4 = MathF.Max(stat4, 1f);
						if (!MBMath.ApproximatelyEqualsTo(stat4, num4, 1E-05f))
						{
							flag = true;
							Agent.Main.AgentDrivenProperties.SetStat(96, num4);
						}
						if (flag)
						{
							Agent.Main.UpdateCustomDrivenProperties();
						}
					}
				}
				if (!this._checkPointReached)
				{
					this.CheckEnemyGroups(dt);
				}
				else if (this._playerShip == this._mainAgentNavalComponent.SteppedShip && this._missionPhaseEndTimer == null)
				{
					this._missionPhaseEndTimer = new MissionTimer(1f);
				}
				else if (this._gangradir == null && !Agent.Main.HasMount)
				{
					this.SpawnGangradirOnShip(this._playerShip);
				}
				if (this._missionPhaseEndTimer != null && this._missionPhaseEndTimer.Check(false) && this._talkedToGangradir)
				{
					this.ProceedToPhase3();
					this._missionPhaseEndTimer = null;
				}
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0002259C File Offset: 0x0002079C
		private void TickGangradir(float dt)
		{
			if (this.IsEnding)
			{
				return;
			}
			bool flag = this.IsGangradirActive();
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase1)
			{
				if (flag && !this._gangradir.IsUsingGameObject && this._initializeGangradirBurningShip && !this.LastExitZoneReached && !this._gangradirShouldEscape)
				{
					BurnShipObject burnShipObject = this._burningMachines.FirstOrDefault((BurnShipObject x) => !x.IsDeactivated && !x.HasUser);
					if (burnShipObject != null && !burnShipObject.PilotStandingPoint.HasAIMovingTo)
					{
						this._gangradir.GetComponent<CampaignAgentComponent>().AgentNavigator.SetTarget(burnShipObject, false, 0);
						return;
					}
				}
				else if (flag && this._gangradirShouldEscape && !this._gangradir.IsInWater())
				{
					this.MakeGangradirEscapeShip();
					return;
				}
			}
			else if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2 && !this._checkPointReached && !this._talkedToGangradir)
			{
				if (this._missionPhaseEndTimer != null && this._missionPhaseEndTimer.Check(false))
				{
					if (flag && this._gangradir.HasMount)
					{
						if (Agent.Main.Position.Distance(this._gangradir.Position) <= 30f)
						{
							this.StartConversation();
							this._missionPhaseEndTimer = null;
							this._talkedToGangradir = true;
							return;
						}
						this.ProceedToRideWithoutTalkingToGangradir();
						return;
					}
				}
				else if (!flag && Agent.Main.HasMount)
				{
					this.ProceedToRideWithoutTalkingToGangradir();
				}
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00022708 File Offset: 0x00020908
		private void ProceedToRideWithoutTalkingToGangradir()
		{
			if (this.IsGangradirActive())
			{
				this.OnTalkedToGangradirPhase2();
			}
			this._missionPhaseEndTimer = null;
			this._talkedToGangradir = true;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00022726 File Offset: 0x00020926
		private void StartConversation()
		{
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._gangradir, Agent.Main, false);
			base.Mission.SetMissionMode(1, true);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00022750 File Offset: 0x00020950
		private void SpawnGangradirOnShip(MissionShip ship)
		{
			this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(NavalStorylineData.Gangradir.CharacterObject, -1, null, default(UniqueTroopDescriptor)), ship);
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			this._gangradir = base.Mission.Agents.First((Agent x) => x.Character == NavalStorylineData.Gangradir.CharacterObject);
			this._gangradir.GetComponent<CampaignAgentComponent>().CreateAgentNavigator();
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000227DC File Offset: 0x000209DC
		private void CheckEnemyGroups(float dt)
		{
			foreach (BlockedEstuaryMissionController.EnemySpawnPoint enemySpawnPoint in this._enemyAgentSpawnPoints)
			{
				enemySpawnPoint.Tick(dt, this);
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00022830 File Offset: 0x00020A30
		private void ProceedToPhase3()
		{
			if (!this._checkPointReached)
			{
				this.OnCheckPointReached();
			}
			this.CurrentPhase = BlockedEstuaryMissionController.BattlePhase.Phase3;
			this._playerShip.SetAnchor(false, false, 1f);
			this._playerShip.Formation.SetControlledByAI(true, false);
			this._playerShip.ShipOrder.FormationJoinShip(this._playerShip.Formation);
			this._playerShip.SetShipOrderActive(true);
			if (Agent.Main != null)
			{
				MissionShip missionShip;
				if (this._navalAgentsLogic.IsAgentOnAnyShip(Agent.Main, out missionShip, -1))
				{
					this._navalAgentsLogic.TransferAgentToShip(Agent.Main, this._playerShip);
				}
				else
				{
					this._navalAgentsLogic.AddAgentToShip(Agent.Main, this._playerShip);
				}
				if (!this._startFromCheckPoint)
				{
					Agent.Main.UseGameObject(this._playerShip.ShipControllerMachine.PilotStandingPoint, -1);
					this._playerShip.ShipControllerMachine.OnPilotAssignedDuringSpawn();
				}
			}
			this._missionObjectiveLogic.StartObjective(new ReachEscapeZoneObjective(base.Mission, this._playerShip, this._escapeZone.GameEntity.GlobalPosition + new Vec3(0f, 0f, 5f, -1f)));
			BlockedEstuaryMissionController.ShowNotification(new TextObject("{=riDim3Wf}You've made it! Now, we shall break through the scattered enemy blockade and reach the escape zone!", null), this.IsGangradirActive());
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00022980 File Offset: 0x00020B80
		private void ActivateEnemyShips()
		{
			foreach (BlockedEstuaryMissionController.EnemyShipTrigger enemyShipTrigger in this._triggers)
			{
				enemyShipTrigger.SendToDestination();
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000229D0 File Offset: 0x00020BD0
		private void InitializeShipTriggers()
		{
			for (int i = 0; i < 10; i++)
			{
				int num = i + 2;
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_enemy_ship_" + num);
				GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("sp_enemy_trigger_" + num);
				VolumeBox volumeBox = (gameEntity2 != null) ? gameEntity2.GetFirstScriptOfType<VolumeBox>() : null;
				if (gameEntity == null)
				{
					break;
				}
				if (volumeBox == null)
				{
					Debug.FailedAssert("There is no volume box for spawn point: sp_enemy_trigger_" + num, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\BlockedEstuaryMissionController.cs", "InitializeShipTriggers", 1308);
					return;
				}
				if (num - 1 > this._enemyShipOrigins.Count)
				{
					Debug.FailedAssert("There are not enough ships in party", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\BlockedEstuaryMissionController.cs", "InitializeShipTriggers", 1314);
					return;
				}
				if (!(gameEntity != null))
				{
					break;
				}
				this._triggers.Add(new BlockedEstuaryMissionController.EnemyShipTrigger(gameEntity, volumeBox, this._enemyShipOrigins[num - 2], "sp_enemy_ship_destination_" + num));
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00022AD8 File Offset: 0x00020CD8
		private void ClearEnemyGroups()
		{
			for (int i = this._enemyAgentSpawnPoints.Count - 1; i >= 0; i--)
			{
				this._enemyAgentSpawnPoints[i].Clear();
			}
			this._enemyAgentSpawnPoints = null;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00022B18 File Offset: 0x00020D18
		public override void OnAgentMount(Agent agent)
		{
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2 && !this._checkPointReached && !this._startFromCheckPoint && !this._talkedToGangradir && this.IsGangradirActive() && this._gangradir.HasMount && Agent.Main.HasMount)
			{
				this._missionPhaseEndTimer = new MissionTimer(1f);
			}
			if (this._gangradir == agent)
			{
				this._gangradir.SetAlarmState(0);
				this._gangradir.SetTargetPosition(this._gangradir.Position.AsVec2);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00022BAC File Offset: 0x00020DAC
		public void OnTalkedToGangradirPhase2()
		{
			this._gangradir.MountAgent.ClearTargetFrame();
			this._gangradir.ClearTargetFrame();
			this._horse.SetMortalityState(0);
			this._playerHorse.SetMortalityState(0);
			base.Mission.SetMissionMode(2, false);
			Vec3 randomPositionAroundPoint = base.Mission.GetRandomPositionAroundPoint(this._checkPointZone.GameEntity.GlobalPosition, 1f, 3f, false);
			WorldPosition worldPosition;
			worldPosition..ctor(base.Mission.Scene, randomPositionAroundPoint);
			this._gangradir.SetScriptedPosition(ref worldPosition, true, 9);
			this._missionObjectiveLogic.StartObjective(new ReachShipObjective(base.Mission, this._gangradir, this._playerShip));
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00022C68 File Offset: 0x00020E68
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.IsHuman && this._enemyAgentSpawnPoints != null)
			{
				for (int i = this._enemyAgentSpawnPoints.Count - 1; i >= 0; i--)
				{
					if (this._enemyAgentSpawnPoints[i].IsDepleted())
					{
						this._enemyAgentSpawnPoints[i].Clear();
						this._enemyAgentSpawnPoints.RemoveAt(i);
					}
				}
			}
			if (affectedAgent == this._gangradir)
			{
				this._gangradir = null;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00022CE0 File Offset: 0x00020EE0
		public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
		{
			if (collisionData.MissileGoneUnderWater && this._navalShipsLogic.IsMissileFromShipSiegeEngine(collisionData.AffectorWeaponSlotOrMissileIndex))
			{
				this._projectileParticles.Add(new BlockedEstuaryMissionController.BurningProjectile(collisionData.CollisionGlobalPosition, 300f, MBRandom.RandomFloatRanged(0.2f, 1.5f), () => this.CurrentPhase > BlockedEstuaryMissionController.BattlePhase.Phase1));
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00022D44 File Offset: 0x00020F44
		public override void OnAgentDismount(Agent agent)
		{
			base.OnAgentDismount(agent);
			if (this._checkPointReached && agent.IsMainAgent)
			{
				Agent.Main.SetAgentFlags(Agent.Main.GetAgentFlags() & -8193);
				if (this.IsGangradirActive())
				{
					this._gangradir.FadeOut(true, true);
				}
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00022D98 File Offset: 0x00020F98
		private void TickHorse(Agent rider)
		{
			Vec2 currentVelocity = rider.GetCurrentVelocity();
			float num = (MathF.Abs(currentVelocity.x) <= 0.2f) ? 0f : currentVelocity.x;
			float num2 = (MathF.Abs(currentVelocity.y) <= 0.2f) ? 0f : currentVelocity.y;
			Vec2 movementInputVector;
			movementInputVector..ctor(-num, -num2);
			rider.MovementInputVector = movementInputVector;
			rider.EventControlFlags |= 1;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00022E0C File Offset: 0x0002100C
		private void OnCheckPointReached()
		{
			if (!this._startFromCheckPoint)
			{
				this.GetQuest().OnCheckPointReached();
				this.ClearEnemyGroups();
			}
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=BWSp3Uyj}Checkpoint reached.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
			BlockedEstuaryMissionController.ShowNotification(new TextObject("{=McvglMqm}Time to get back aboard. Get back on the ship.", null), this.IsGangradirActive());
			Action onCheckPointReachedEvent = this.OnCheckPointReachedEvent;
			if (onCheckPointReachedEvent != null)
			{
				onCheckPointReachedEvent();
			}
			this._checkPointReached = true;
			if (this.IsGangradirActive())
			{
				this._gangradir.SetTeam(base.Mission.PlayerTeam, true);
				DailyBehaviorGroup behaviorGroup = this._gangradir.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<DailyBehaviorGroup>();
				if (behaviorGroup != null)
				{
					behaviorGroup.RemoveBehavior<FollowAgentBehavior>();
				}
			}
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_wind_checkpoint");
			if (gameEntity != null)
			{
				this.SetWindStrengthAndDirection(gameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized(), gameEntity.GetGlobalScale().y);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00022F24 File Offset: 0x00021124
		private void TickMissionPhase3(float dt)
		{
			if (this._escapeZone.IsPointIn(this._playerShip.GlobalFrame.origin) && !this._playerShip.GetIsConnected())
			{
				if (!this.IsEnding)
				{
					this.OnPlayerShipReachedDestination();
				}
			}
			else if (this.GetTroopCountOfShip(this._playerShip) == 0 && !this.IsEnding)
			{
				this.OnShipCaptured(this._playerShip);
			}
			foreach (BlockedEstuaryMissionController.EnemyShipTrigger enemyShipTrigger in this._triggers)
			{
				enemyShipTrigger.Tick(this._playerShip, dt);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00022FD8 File Offset: 0x000211D8
		private void OnShipCaptured(MissionShip ship)
		{
			ship.SetAnchor(true, true, 1f);
			ship.ShipOrder.SetShipStopOrder();
			ship.SetShipOrderActive(false);
			this.OnFail(new TextObject("{=EydY9CXU}The enemy has captured your ship!", null));
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0002300A File Offset: 0x0002120A
		private int GetTroopCountOfShip(MissionShip ship)
		{
			return this._navalAgentsLogic.GetActiveAgentCountOfShip(ship) - this._navalAgentsLogic.GetActiveHeroCountOfShip(ship);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00023025 File Offset: 0x00021225
		private void OnPlayerShipReachedDestination()
		{
			this.OnSuccess(null);
			BlockedEstuaryMissionController.ShowNotification(new TextObject("{=7arwZMka}Success! You have run the Sea Hound blockade and reached the sea.", null), false);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00023040 File Offset: 0x00021240
		public override void OnBehaviorInitialize()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipAgentSpawnLogic = base.Mission.GetMissionBehavior<ShipAgentSpawnLogic>();
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetTeamShipDeploymentLimit(0, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetTeamShipDeploymentLimit(1, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetTeamShipDeploymentLimit(2, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.ShipCollisionEvent += this.OnShipCollision;
			this._navalShipsLogic.ShipSunkEvent += this.OnShipSunk;
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("escape_zone");
			this._escapeZone = ((gameEntity != null) ? gameEntity.GetFirstScriptOfType<VolumeBox>() : null);
			GameEntity gameEntity2 = base.Mission.Scene.FindEntityWithTag("jumping_zone");
			this._jumpingZone = ((gameEntity2 != null) ? gameEntity2.GetFirstScriptOfType<VolumeBox>() : null);
			GameEntity gameEntity3 = base.Mission.Scene.FindEntityWithTag("fire_2_zone");
			this._fire2Zone = ((gameEntity3 != null) ? gameEntity3.GetFirstScriptOfType<VolumeBox>() : null);
			GameEntity gameEntity4 = base.Mission.Scene.FindEntityWithTag("burning_zone");
			this._initialTriggerZone = ((gameEntity4 != null) ? gameEntity4.GetFirstScriptOfType<VolumeBox>() : null);
			GameEntity gameEntity5 = base.Mission.Scene.FindEntityWithTag("fire_3_zone");
			this._fire3Zone = ((gameEntity5 != null) ? gameEntity5.GetFirstScriptOfType<VolumeBox>() : null);
			GameEntity gameEntity6 = base.Mission.Scene.FindEntityWithTag("dismount_zone");
			this._checkPointZone = ((gameEntity6 != null) ? gameEntity6.GetFirstScriptOfType<VolumeBox>() : null);
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000231EF File Offset: 0x000213EF
		private void OnShipSunk(MissionShip ship)
		{
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase1)
			{
				if (ship == this.BurningShip)
				{
					this.OnFail(new TextObject("{=Ctrq2rg7}Your ship has sunk!", null));
					return;
				}
			}
			else if (ship == this._playerShip)
			{
				this.OnFail(new TextObject("{=Ctrq2rg7}Your ship has sunk!", null));
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0002322E File Offset: 0x0002142E
		private void CacheParticleEntities()
		{
			this._playerShipBurningSystems = this.CreateBurningSystemForPlayerShip(this.BurningShip);
			this._enemyShipBurningSystem = this.CreateBurningSystem(this.TargetShip.GameEntity);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0002325C File Offset: 0x0002145C
		private Dictionary<BurnShipObject, ValueTuple<BurningSystem, float>> CreateBurningSystemForPlayerShip(MissionShip burningShip)
		{
			Dictionary<BurnShipObject, ValueTuple<BurningSystem, float>> dictionary = new Dictionary<BurnShipObject, ValueTuple<BurningSystem, float>>();
			for (int i = 0; i < this._burningMachines.Count; i++)
			{
				BurnShipObject burnShipObject = this._burningMachines[i];
				WeakGameEntity gameEntity = burnShipObject.GameEntity;
				dictionary[burnShipObject] = new ValueTuple<BurningSystem, float>(this.CreateBurningSystem(gameEntity), 0f);
			}
			return dictionary;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000232B4 File Offset: 0x000214B4
		private BurningSystem CreateBurningSystem(WeakGameEntity parent)
		{
			GameEntity gameEntity = GameEntity.CreateFromWeakEntity(parent.GetFirstChildEntityWithTagRecursive("fire_particles"));
			if (gameEntity == null)
			{
				return null;
			}
			gameEntity.SetVisibilityExcludeParents(true);
			List<GameEntity> list = gameEntity.GetChildren().ToList<GameEntity>();
			BurningSystem burningSystem = new BurningSystem(gameEntity, this.DefaultSpreadRate);
			foreach (GameEntity newNode in list)
			{
				this.CreateBurningNode(burningSystem, newNode);
			}
			burningSystem.SetExternalFlameMultiplier(2f);
			return burningSystem;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00023350 File Offset: 0x00021550
		private void CreateBurningNode(BurningSystem system, GameEntity newNode)
		{
			BurningNode firstScriptOfType = newNode.GetFirstScriptOfType<BurningNode>();
			if (firstScriptOfType != null)
			{
				system.AddNewNode(firstScriptOfType);
				if (MBRandom.RandomFloat > 0.9f)
				{
					firstScriptOfType.EnableSparks();
				}
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00023380 File Offset: 0x00021580
		private void OnShipCollision(MissionShip ship1, WeakGameEntity targetEntity, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			if (this.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase1 && !this._shipsCollided && !this.IsEnding && ((this.IsShipBurning && targetEntity == this.TargetShip.GameEntity && ship1 == this.BurningShip) || (ship1 == this.TargetShip && targetEntity == this.BurningShip.GameEntity)))
			{
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=TTiKbNaI}The enemy flagship was hit and is engulfed in flames! The blockaders are in disarray.", null), this.IsGangradirActive());
				this._shipsCollided = true;
				this._collisionTimer = null;
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00023409 File Offset: 0x00021609
		public override void OnMissionStateFinalized()
		{
			this.Clear();
			SailWindProfile.FinalizeProfile();
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00023416 File Offset: 0x00021616
		private void Clear()
		{
			this.OnCheckPointReachedEvent = null;
			this.OnLastExitZoneReachedEvent = null;
			this.OnPhaseEnd = null;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00023430 File Offset: 0x00021630
		public override void AfterStart()
		{
			base.AfterStart();
			base.Mission.Scene.SetWaterStrength(1f);
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
			this.SpawnEnemyTargetShip();
			this.SpawnPlayerBurningShip();
			this.CacheParticleEntities();
			if (this._startFromCheckPoint)
			{
				this.SpawnPlayerTradeShip();
				this.SpawnPlayerOnShip(this._playerShip);
				this.CurrentPhase = BlockedEstuaryMissionController.BattlePhase.Phase3;
				this._playerShip.SetAnchor(false, false, 1f);
				this._playerShip.Formation.SetControlledByAI(true, false);
				this._playerShip.ShipOrder.FormationJoinShip(this._playerShip.Formation);
				this._playerShip.SetShipOrderActive(true);
				this.DisableShip(this.BurningShip, true);
				this.DisableShip(this.TargetShip, true);
				this._shipsCollided = true;
				this.IsShipBurning = true;
				this._missionObjectiveLogic.StartObjective(new ReachEscapeZoneObjective(base.Mission, this._playerShip, this._escapeZone.GameEntity.GlobalPosition + new Vec3(0f, 0f, 5f, -1f)));
			}
			else
			{
				this.SpawnPlayerOnShip(this.BurningShip);
				this.SpawnGangradir("sp_gangradir_burning_ship", true);
				this._shipAgentSpawnLogic.AllocateAndDeployInitialTroops(1);
				this._missionObjectiveLogic.StartObjective(new BurnShipObjective(base.Mission, this.TargetShip));
			}
			this.InitializeShipTriggers();
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000235A8 File Offset: 0x000217A8
		private void SpawnPlayerOnShip(MissionShip ship)
		{
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), ship);
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			this._mainAgentNavalComponent = Agent.Main.GetComponent<AgentNavalComponent>();
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, ship, null);
			Mission.Current.PlayerTeam.PlayerOrderController.Owner = Agent.Main;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00023627 File Offset: 0x00021827
		private bool IsGangradirActive()
		{
			return this._gangradir != null && this._gangradir.IsActive();
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00023640 File Offset: 0x00021840
		private void Initialize()
		{
			this._initialized = true;
			if (!this._startFromCheckPoint)
			{
				this.InitializeEnemyShip(this.TargetShip);
			}
			MatrixFrame globalFrame = base.Mission.Scene.FindEntityWithTag("sp_player_ship").GetGlobalFrame();
			Vec2 direction = globalFrame.rotation.f.AsVec2.Normalized();
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_wind");
			if (gameEntity != null)
			{
				globalFrame = gameEntity.GetGlobalFrame();
				this.SetWindStrengthAndDirection(globalFrame.rotation.f.AsVec2.Normalized(), gameEntity.GetGlobalScale().y);
			}
			else
			{
				this.SetWindStrengthAndDirection(direction, 4f);
			}
			base.Mission.OnDeploymentFinished();
			base.Mission.OnAfterDeploymentFinished();
			if (!this._startFromCheckPoint)
			{
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=6ZiKOdbI}Once we get within range, their ballista will pelt us with fiery missiles. Avoid them – even if they just hit the water, the flames will keep burning and can spread to our hull.", null), true);
				BlockedEstuaryMissionController.ShowNotification(new TextObject("{=b1KaR0Hk}When we get close, I will set fire to our ship and then we swim to shore.", null), true);
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0002373B File Offset: 0x0002193B
		private void OnFail(TextObject notification)
		{
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(2, false);
			this._missionEndTimer = new MissionTimer(2f);
			BlockedEstuaryMissionController.ShowNotification(notification, false);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00023760 File Offset: 0x00021960
		private void OnSuccess(TextObject notification = null)
		{
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(1, false);
			this._missionEndTimer = new MissionTimer(2f);
			if (!TextObject.IsNullOrEmpty(notification))
			{
				BlockedEstuaryMissionController.ShowNotification(notification, false);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0002378D File Offset: 0x0002198D
		private void OnFinalize()
		{
			this._navalShipsLogic.ShipCollisionEvent -= this.OnShipCollision;
			this._navalShipsLogic.ShipSunkEvent -= this.OnShipSunk;
			base.Mission.EndMission();
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000237C8 File Offset: 0x000219C8
		private void SpawnPlayerBurningShip()
		{
			Formation formation = base.Mission.PlayerTeam.GetFormation(1);
			string text = this._startFromCheckPoint ? "sp_player_burning_ship_checkpoint" : "sp_player_burning_ship";
			GameEntity spawnEntity = base.Mission.Scene.FindEntityWithTag(text);
			this.BurningShip = this.CreateShip(this._playerBurningShipOrigin, base.Mission.PlayerTeam, formation, spawnEntity);
			formation.SetControlledByAI(false, false);
			this.BurningShip.SetShipOrderActive(false);
			this.InitializeBurningMachines();
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00023847 File Offset: 0x00021A47
		private void InitializeBurningMachines()
		{
			this._burningMachines = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<BurnShipObject>(this.BurningShip.GameEntity);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00023860 File Offset: 0x00021A60
		private void SpawnPlayerTradeShip()
		{
			Formation formation = base.Mission.PlayerTeam.GetFormation(0);
			GameEntity spawnEntity = base.Mission.Scene.FindEntityWithTag("sp_player_ship");
			this._playerShip = this.CreateShip(this._playerShipOrigin, base.Mission.PlayerTeam, formation, spawnEntity);
			if (!this._startFromCheckPoint)
			{
				this._playerShip.OnDeploymentFinished();
			}
			this._playerShip.SetAnchor(true, true, 1f);
			this.SpawnPlayerTeamAgents();
			this._playerShip.ShipOrder.SetShipStopOrder();
			this.SetTargetPoint(this._playerShip, new Vec3(0f, -20f, 0f, -1f));
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00023914 File Offset: 0x00021B14
		private void SetTargetPoint(MissionShip playerShip, Vec3 localOffset)
		{
			ShipTargetMissionObject firstScriptInFamilyDescending = MBExtensions.GetFirstScriptInFamilyDescending<ShipTargetMissionObject>(playerShip.GameEntity);
			if (firstScriptInFamilyDescending != null)
			{
				firstScriptInFamilyDescending.GameEntity.SetLocalPosition(localOffset + firstScriptInFamilyDescending.GameEntity.GetLocalFrame().origin);
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00023958 File Offset: 0x00021B58
		private void DisableTargetShipObject(MissionShip ship)
		{
			ShipTargetMissionObject firstScriptInFamilyDescending = MBExtensions.GetFirstScriptInFamilyDescending<ShipTargetMissionObject>(ship.GameEntity);
			if (firstScriptInFamilyDescending != null)
			{
				firstScriptInFamilyDescending.SetDisabled(false);
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0002397C File Offset: 0x00021B7C
		private void SpawnPlayerTeamAgents()
		{
			int num = this._playerShip.ShipOrigin.MainDeckCrewCapacity - 2;
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._playerShip, this._playerShip.ShipOrigin.MainDeckCrewCapacity);
			int num2 = 0;
			foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in PartyBase.MainParty.MemberRoster.ToFlattenedRoster())
			{
				if (!flattenedTroopRosterElement.Troop.IsHero)
				{
					this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, flattenedTroopRosterElement.Troop, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
					num2++;
				}
				if (num2 >= num)
				{
					break;
				}
			}
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00023A58 File Offset: 0x00021C58
		private void SpawnGangradir(string spawnId, bool noHorses)
		{
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag(spawnId);
			if (gameEntity != null)
			{
				this.SpawnGangradir(gameEntity.GlobalPosition, noHorses);
				return;
			}
			Debug.FailedAssert("Cant find entity.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\BlockedEstuaryMissionController.cs", "SpawnGangradir", 1868);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00023AA8 File Offset: 0x00021CA8
		private void SpawnGangradir(Vec3 position, bool noHorses)
		{
			Vec3 vec = position;
			Vec2 vec2 = (Agent.Main.Position - vec).AsVec2.Normalized();
			Equipment equipment = NavalStorylineData.Gangradir.BattleEquipment.Clone(false);
			if (!noHorses)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("sturgia_horse_tournament");
				equipment[10] = new EquipmentElement(@object, null, null, false);
			}
			MissionEquipment missionEquipment = new MissionEquipment(equipment, null);
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gangradir.CharacterObject).TroopOrigin(new SimpleAgentOrigin(NavalStorylineData.Gangradir.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam).InitialPosition(ref vec).InitialDirection(ref vec2).NoHorses(noHorses).NoWeapons(true).Equipment(equipment).MissionEquipment(missionEquipment);
			this._gangradir = Mission.Current.SpawnAgent(agentBuildData, false);
			this._gangradir.GetComponent<CampaignAgentComponent>().CreateAgentNavigator();
			this._gangradir.GetComponent<CampaignAgentComponent>().AgentNavigator.AddBehaviorGroup<DailyBehaviorGroup>();
			AgentNavalComponent component = this._gangradir.GetComponent<AgentNavalComponent>();
			if (component == null)
			{
				return;
			}
			component.SetCanDrown(false);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00023BD0 File Offset: 0x00021DD0
		private void TriggerEnemyShip(MissionShip ship, MissionShip target = null)
		{
			ship.Formation.SetControlledByAI(true, false);
			ship.SetAnchor(false, false, 1f);
			ship.SetShipOrderActive(true);
			ship.ShipOrder.SetShipEngageOrder(target);
			ship.ShipOrder.SetBoardingTargetShip(target);
			this.ToggleShipBallistas(ship, true);
			ship.ShipOrder.FormationJoinShip(ship.Formation);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00023C2F File Offset: 0x00021E2F
		private void InitializeEnemyShip(MissionShip ship)
		{
			ship.ShipOrder.FormationJoinShip(ship.Formation);
			ship.ShipOrder.SetShipStopOrder();
			ship.SetAnchor(true, true, 1f);
			ship.Formation.SetControlledByAI(false, false);
			ship.SetShipOrderActive(true);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00023C70 File Offset: 0x00021E70
		private void SpawnEnemyTargetShip()
		{
			Formation formation = base.Mission.PlayerEnemyTeam.GetFormation(0);
			GameEntity spawnEntity = base.Mission.Scene.FindEntityWithTag("sp_enemy_ship_1");
			this.TargetShip = this.CreateShip(this._enemyBurningShipOrigin, base.Mission.PlayerEnemyTeam, formation, spawnEntity);
			this.TargetShip.SetCanBeTakenOver(false);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00023CD0 File Offset: 0x00021ED0
		private MissionShip SpawnEnemyChaserShip(GameEntity spawnPoint, IShipOrigin shipOrigin)
		{
			Formation formation = base.Mission.PlayerEnemyTeam.FormationsIncludingEmpty.First((Formation x) => x.CountOfUnits == 0 && x != this.TargetShip.Formation);
			MissionShip missionShip = this.CreateShip(shipOrigin, base.Mission.PlayerEnemyTeam, formation, spawnPoint);
			missionShip.SetCanBeTakenOver(false);
			int num = MBRandom.RandomInt(12, 14);
			int num2 = MBRandom.RandomInt(8, 10);
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("vlandian_swordsman");
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("vlandian_marine_t5");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(missionShip, missionShip.ShipOrigin.MainDeckCrewCapacity);
			for (int i = 0; i < num; i++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor)), missionShip);
			}
			for (int j = 0; j < num2; j++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(object2, -1, null, default(UniqueTroopDescriptor)), missionShip);
			}
			this._navalAgentsLogic.SpawnNextBatch(2, false, null);
			return missionShip;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00023DD8 File Offset: 0x00021FD8
		private SpeakToTheSailorsQuest GetQuest()
		{
			using (List<QuestBase>.Enumerator enumerator = Campaign.Current.QuestManager.Quests.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpeakToTheSailorsQuest result;
					if ((result = (enumerator.Current as SpeakToTheSailorsQuest)) != null)
					{
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00023E3C File Offset: 0x0002203C
		private MissionShip CreateShip(IShipOrigin ship, Team team, Formation formation, GameEntity spawnEntity)
		{
			MatrixFrame globalFrame = spawnEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(spawnEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(spawnEntity.GlobalPosition.x, spawnEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			return this._navalShipsLogic.SpawnShip(ship, globalFrame, team, formation, false, 8, true);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00023EB0 File Offset: 0x000220B0
		private Agent SpawnPlayerHorse()
		{
			MatrixFrame globalFrame = base.Mission.Scene.FindEntityWithTag("sp_horse").GetGlobalFrame();
			return this.SpawnHorse(globalFrame.origin, globalFrame.rotation.f.AsVec2);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00023EF8 File Offset: 0x000220F8
		private Agent SpawnHorse(Vec3 position, Vec2 direction)
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("sturgia_horse_tournament");
			ItemRosterElement itemRosterElement;
			itemRosterElement..ctor(@object, 1, null);
			ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("light_harness");
			ItemRosterElement itemRosterElement2;
			itemRosterElement2..ctor(object2, 0, null);
			Mission mission = Mission.Current;
			ItemRosterElement itemRosterElement3 = itemRosterElement;
			ItemRosterElement itemRosterElement4 = itemRosterElement2;
			Vec2 vec = direction.Normalized();
			Agent agent = mission.SpawnMonster(itemRosterElement3, itemRosterElement4, ref position, ref vec, -1);
			agent.SetTargetPosition(position.AsVec2);
			agent.SetMortalityState(1);
			return agent;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00023F68 File Offset: 0x00022168
		public static bool WillHitBoundingBox(Vec3 origin, Vec2 velocity2D, Vec3 boxMin, Vec3 boxMax)
		{
			if (velocity2D == Vec2.Zero)
			{
				return false;
			}
			Vec3 vec = velocity2D.ToVec3(0f);
			Vec3 vec2;
			vec2..ctor((vec.X == 0f) ? float.PositiveInfinity : (1f / vec.X), (vec.Y == 0f) ? float.PositiveInfinity : (1f / vec.Y), (vec.Z == 0f) ? float.PositiveInfinity : (1f / vec.Z), -1f);
			float val = (boxMin.X - origin.X) * vec2.X;
			float val2 = (boxMax.X - origin.X) * vec2.X;
			float val3 = (boxMin.Y - origin.Y) * vec2.Y;
			float val4 = (boxMax.Y - origin.Y) * vec2.Y;
			float val5 = (boxMin.Z - origin.Z) * vec2.Z;
			float val6 = (boxMax.Z - origin.Z) * vec2.Z;
			float num = Math.Max(Math.Max(Math.Min(val, val2), Math.Min(val3, val4)), Math.Min(val5, val6));
			float num2 = Math.Min(Math.Min(Math.Max(val, val2), Math.Max(val3, val4)), Math.Max(val5, val6));
			return num2 >= 0f && num <= num2 && Math.Max(0f, num) <= Math.Min(1f, num2);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0002410C File Offset: 0x0002230C
		private Vec2[] GetShipPhysicsBox(MissionShip ship)
		{
			float num = (ship.Physics.PhysicsBoundingBoxWithChildren.max.x - ship.Physics.PhysicsBoundingBoxWithChildren.min.x) / 2f - 6f;
			float num2 = (ship.Physics.PhysicsBoundingBoxWithChildren.max.y - ship.Physics.PhysicsBoundingBoxWithChildren.min.y) / 2f - 2f;
			MatrixFrame globalFrame = ship.GameEntity.GetGlobalFrame();
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			globalFrame = ship.GameEntity.GetGlobalFrame();
			Vec2 asVec2 = globalFrame.rotation.s.AsVec2;
			Vec2 asVec3 = ship.GameEntity.GlobalPosition.AsVec2;
			Vec2 vec = asVec2 * num;
			Vec2 vec2 = asVec * num2;
			Vec2 vec3 = asVec3 - vec - vec2;
			Vec2 vec4 = asVec3 + vec - vec2;
			Vec2 vec5 = asVec3 + vec + vec2;
			Vec2 vec6 = asVec3 - vec + vec2;
			return new Vec2[]
			{
				vec3,
				vec4,
				vec5,
				vec6
			};
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00024260 File Offset: 0x00022460
		private bool DoesShipCollideWithProjectile(MissionShip ship, BlockedEstuaryMissionController.BurningProjectile projectile)
		{
			return projectile.Initialized && this.DoesShipCollideWithSphere(ship, projectile.GameEntity.GlobalPosition.AsVec2, 1f);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00024296 File Offset: 0x00022496
		private bool DoesShipCollideWithSphere(MissionShip ship, Vec2 origin, float radius)
		{
			return this.PlaneIntersectsCircle(this.GetShipPhysicsBox(ship), origin, radius);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000242A8 File Offset: 0x000224A8
		private bool PlaneIntersectsCircle(Vec2[] corners, Vec2 circleOrigin, float radius)
		{
			if (this.IsPointInPolygon(circleOrigin, corners))
			{
				return true;
			}
			float num = radius * radius;
			for (int i = 0; i < corners.Length; i++)
			{
				Vec2 vec = corners[i];
				Vec2 vec2 = corners[(i + 1) % corners.Length];
				float num2 = (vec2.X - vec.X) * (vec2.X - vec.X) + (vec2.Y - vec.Y) * (vec2.Y - vec.Y);
				float num3 = Math.Max(0f, Math.Min(1f, ((circleOrigin.X - vec.X) * (vec2.X - vec.X) + (circleOrigin.Y - vec.Y) * (vec2.Y - vec.Y)) / num2));
				float num4 = vec.X + num3 * (vec2.X - vec.X);
				float num5 = vec.Y + num3 * (vec2.Y - vec.Y);
				if ((circleOrigin.X - num4) * (circleOrigin.X - num4) + (circleOrigin.Y - num5) * (circleOrigin.Y - num5) <= num)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x000243F4 File Offset: 0x000225F4
		private bool IsPointInPolygon(Vec2 point, Vec2[] polygonCorners)
		{
			bool flag = false;
			int num = polygonCorners.Length;
			int i = 0;
			int num2 = num - 1;
			while (i < num)
			{
				if (polygonCorners[i].Y > point.Y != polygonCorners[num2].Y > point.Y && point.X < (polygonCorners[num2].X - polygonCorners[i].X) * (point.Y - polygonCorners[i].Y) / (polygonCorners[num2].Y - polygonCorners[i].Y) + polygonCorners[i].X)
				{
					flag = !flag;
				}
				num2 = i++;
			}
			return flag;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000244AF File Offset: 0x000226AF
		// Note: this type is marked as 'beforefieldinit'.
		static BlockedEstuaryMissionController()
		{
			MBList<string> mblist = new MBList<string>();
			mblist.Add("vlandian_spearman");
			mblist.Add("vlandian_billman");
			mblist.Add("vlandian_marine_t4");
			BlockedEstuaryMissionController._enemyAgentCharacterIds = mblist;
		}

		// Token: 0x040002CC RID: 716
		private const string EscapeZoneId = "escape_zone";

		// Token: 0x040002CD RID: 717
		private const string JumpingZoneId = "jumping_zone";

		// Token: 0x040002CE RID: 718
		private const string Fire2ZoneId = "fire_2_zone";

		// Token: 0x040002CF RID: 719
		private const string InitialTriggerZoneId = "burning_zone";

		// Token: 0x040002D0 RID: 720
		private const string FireSystemId = "fire_particles";

		// Token: 0x040002D1 RID: 721
		private const string Fire3ZoneId = "fire_3_zone";

		// Token: 0x040002D2 RID: 722
		private const string CheckPointZoneId = "dismount_zone";

		// Token: 0x040002D3 RID: 723
		private const string RampHolderId = "ramp_holder";

		// Token: 0x040002D4 RID: 724
		private const string EnemyShipSpawnIdBase = "sp_enemy_ship_";

		// Token: 0x040002D5 RID: 725
		private const string EnemyShipTriggerSpawnIdBase = "sp_enemy_trigger_";

		// Token: 0x040002D6 RID: 726
		private const string EnemyShipDestinationIdBase = "sp_enemy_ship_destination_";

		// Token: 0x040002D7 RID: 727
		private const string TargetShipSpawnId = "sp_enemy_ship_1";

		// Token: 0x040002D8 RID: 728
		private const string PlayerBurningShipSpawnId = "sp_player_burning_ship";

		// Token: 0x040002D9 RID: 729
		private const string PlayerBurningShipCheckpointSpawnId = "sp_player_burning_ship_checkpoint";

		// Token: 0x040002DA RID: 730
		private const string PlayerShipSpawnId = "sp_player_ship";

		// Token: 0x040002DB RID: 731
		private const string PlayerWaterSpawnPointAfterFadeToBlackId = "sp_player_mount";

		// Token: 0x040002DC RID: 732
		private const string PlayerCheckPointSpawnPointId = "sp_player_checkpoint";

		// Token: 0x040002DD RID: 733
		private const string GangradirBurningShipSpawnId = "sp_gangradir_burning_ship";

		// Token: 0x040002DE RID: 734
		private const string HorseSpawnPointId = "sp_horse";

		// Token: 0x040002DF RID: 735
		private const string HorseItemId = "sturgia_horse_tournament";

		// Token: 0x040002E0 RID: 736
		private const string EnemyAgentPatrolPointBaseId = "sp_guard_patrol";

		// Token: 0x040002E1 RID: 737
		private const string EnemyAgentSpawnPointBaseId = "enemy_group_parent";

		// Token: 0x040002E2 RID: 738
		private const float WindStrength = 4f;

		// Token: 0x040002E3 RID: 739
		private static MBList<string> _enemyAgentCharacterIds;

		// Token: 0x040002E4 RID: 740
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x040002E5 RID: 741
		public Action OnCheckPointReachedEvent;

		// Token: 0x040002E6 RID: 742
		public Action OnLastExitZoneReachedEvent;

		// Token: 0x040002E7 RID: 743
		public Action OnPhaseEnd;

		// Token: 0x040002E8 RID: 744
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040002E9 RID: 745
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x040002EA RID: 746
		private ShipAgentSpawnLogic _shipAgentSpawnLogic;

		// Token: 0x040002EB RID: 747
		private AgentNavalComponent _mainAgentNavalComponent;

		// Token: 0x040002EC RID: 748
		private VolumeBox _escapeZone;

		// Token: 0x040002ED RID: 749
		private VolumeBox _jumpingZone;

		// Token: 0x040002EE RID: 750
		private VolumeBox _fire2Zone;

		// Token: 0x040002EF RID: 751
		private VolumeBox _initialTriggerZone;

		// Token: 0x040002F0 RID: 752
		private VolumeBox _fire3Zone;

		// Token: 0x040002F1 RID: 753
		private VolumeBox _checkPointZone;

		// Token: 0x040002F2 RID: 754
		private MBList<BlockedEstuaryMissionController.EnemyShipTrigger> _triggers = new MBList<BlockedEstuaryMissionController.EnemyShipTrigger>();

		// Token: 0x040002F3 RID: 755
		private Dictionary<BurnShipObject, ValueTuple<BurningSystem, float>> _playerShipBurningSystems;

		// Token: 0x040002F4 RID: 756
		private BurningSystem _enemyShipBurningSystem;

		// Token: 0x040002F5 RID: 757
		private List<BlockedEstuaryMissionController.BurningProjectile> _projectileParticles = new List<BlockedEstuaryMissionController.BurningProjectile>();

		// Token: 0x040002F6 RID: 758
		private float _shipDamageCheckTimer;

		// Token: 0x040002F7 RID: 759
		private float _shipBurnProgress;

		// Token: 0x040002F8 RID: 760
		private List<Agent> _burntShipAgents;

		// Token: 0x040002F9 RID: 761
		private MBList<BurnShipObject> _burningMachines;

		// Token: 0x040002FA RID: 762
		private bool _initializeGangradirBurningShip;

		// Token: 0x040002FB RID: 763
		private bool _showedLastWarning;

		// Token: 0x040002FC RID: 764
		private BlockedEstuaryMissionController.BattlePhase _currentPhase;

		// Token: 0x040002FD RID: 765
		private IShipOrigin _playerBurningShipOrigin;

		// Token: 0x040002FE RID: 766
		private IShipOrigin _enemyBurningShipOrigin;

		// Token: 0x040002FF RID: 767
		private IShipOrigin _playerShipOrigin;

		// Token: 0x04000300 RID: 768
		private MBList<IShipOrigin> _enemyShipOrigins = new MBList<IShipOrigin>();

		// Token: 0x04000303 RID: 771
		private MissionShip _playerShip;

		// Token: 0x04000304 RID: 772
		private bool _initialized;

		// Token: 0x04000305 RID: 773
		private bool _enemiesPanicked;

		// Token: 0x04000306 RID: 774
		private bool _shipsCollided;

		// Token: 0x04000307 RID: 775
		private MissionTimer _missionEndTimer;

		// Token: 0x04000308 RID: 776
		private MissionTimer _missionPhaseEndTimer;

		// Token: 0x04000309 RID: 777
		private MissionTimer _collisionTimer;

		// Token: 0x0400030A RID: 778
		private bool _talkedToGangradir;

		// Token: 0x0400030B RID: 779
		private Agent _playerHorse;

		// Token: 0x0400030C RID: 780
		private Agent _horse;

		// Token: 0x0400030D RID: 781
		private Agent _gangradir;

		// Token: 0x0400030E RID: 782
		private bool _gangradirShouldEscape;

		// Token: 0x0400030F RID: 783
		private WorldPosition _escapePosition;

		// Token: 0x04000310 RID: 784
		private readonly MobileParty _enemyParty;

		// Token: 0x04000313 RID: 787
		private readonly bool _startFromCheckPoint;

		// Token: 0x04000314 RID: 788
		private bool _checkPointReached;

		// Token: 0x04000316 RID: 790
		private MBList<BlockedEstuaryMissionController.EnemySpawnPoint> _enemyAgentSpawnPoints = new MBList<BlockedEstuaryMissionController.EnemySpawnPoint>();

		// Token: 0x020001AF RID: 431
		public enum BattlePhase
		{
			// Token: 0x04000C2F RID: 3119
			Phase1,
			// Token: 0x04000C30 RID: 3120
			Phase2,
			// Token: 0x04000C31 RID: 3121
			Phase3
		}

		// Token: 0x020001B0 RID: 432
		private class BurningProjectile
		{
			// Token: 0x170003AE RID: 942
			// (get) Token: 0x060017F7 RID: 6135 RVA: 0x0009ECE0 File Offset: 0x0009CEE0
			// (set) Token: 0x060017F8 RID: 6136 RVA: 0x0009ECE8 File Offset: 0x0009CEE8
			public bool Initialized { get; private set; }

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x060017F9 RID: 6137 RVA: 0x0009ECF1 File Offset: 0x0009CEF1
			// (set) Token: 0x060017FA RID: 6138 RVA: 0x0009ECF9 File Offset: 0x0009CEF9
			public GameEntity GameEntity { get; private set; }

			// Token: 0x060017FB RID: 6139 RVA: 0x0009ED02 File Offset: 0x0009CF02
			public BurningProjectile(Vec3 position, float minLifeTime = 10f, float spawnAfterTime = 1f, Func<bool> enderFunction = null)
			{
				this._position = position;
				this._spawnTime = spawnAfterTime;
				this._endCondition = enderFunction;
				this._minLifeTime = minLifeTime;
			}

			// Token: 0x060017FC RID: 6140 RVA: 0x0009ED28 File Offset: 0x0009CF28
			public void Tick(float dt, out bool shouldBeRemoved)
			{
				shouldBeRemoved = false;
				if (this.Initialized)
				{
					shouldBeRemoved = (this._timer >= this._minLifeTime || (this._endCondition != null && this._endCondition()));
				}
				else if (this._timer >= this._spawnTime)
				{
					this.SpawnEntity(this._position);
					this._timer = 0f;
				}
				this._timer += dt;
			}

			// Token: 0x060017FD RID: 6141 RVA: 0x0009EDA0 File Offset: 0x0009CFA0
			private void SpawnEntity(Vec3 position)
			{
				this.GameEntity = GameEntity.Instantiate(Mission.Current.Scene, "fire_obstacle", true, true, "");
				MatrixFrame globalFrame = this.GameEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this.GameEntity.SetFrame(ref globalFrame, true);
				this.Initialized = true;
			}

			// Token: 0x060017FE RID: 6142 RVA: 0x0009EDF7 File Offset: 0x0009CFF7
			public void Clear()
			{
				Mission.Current.Scene.RemoveEntity(this.GameEntity, 0);
				this.GameEntity = null;
				this.Initialized = false;
			}

			// Token: 0x04000C32 RID: 3122
			private const string ProjectileFireParticleId = "fire_obstacle";

			// Token: 0x04000C35 RID: 3125
			private float _minLifeTime;

			// Token: 0x04000C36 RID: 3126
			private float _timer;

			// Token: 0x04000C37 RID: 3127
			private float _spawnTime;

			// Token: 0x04000C38 RID: 3128
			private Vec3 _position;

			// Token: 0x04000C39 RID: 3129
			private Func<bool> _endCondition;
		}

		// Token: 0x020001B1 RID: 433
		private class EnemySpawnPoint
		{
			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x060017FF RID: 6143 RVA: 0x0009EE1D File Offset: 0x0009D01D
			// (set) Token: 0x06001800 RID: 6144 RVA: 0x0009EE25 File Offset: 0x0009D025
			public bool IsAlerted { get; private set; }

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06001801 RID: 6145 RVA: 0x0009EE2E File Offset: 0x0009D02E
			public Vec3 Position
			{
				get
				{
					return this._entity.GlobalPosition;
				}
			}

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06001802 RID: 6146 RVA: 0x0009EE3B File Offset: 0x0009D03B
			// (set) Token: 0x06001803 RID: 6147 RVA: 0x0009EE43 File Offset: 0x0009D043
			public Agent Agent { get; private set; }

			// Token: 0x06001804 RID: 6148 RVA: 0x0009EE4C File Offset: 0x0009D04C
			public EnemySpawnPoint(string spawnId, CharacterObject character, bool isNight)
			{
				this.IsAlerted = false;
				this._entity = Mission.Current.Scene.FindEntityWithTag(spawnId);
				this.SpawnAgent(character, isNight);
			}

			// Token: 0x06001805 RID: 6149 RVA: 0x0009EE79 File Offset: 0x0009D079
			public EnemySpawnPoint(GameEntity spawnEntity, CharacterObject character, bool isNight)
			{
				this.IsAlerted = false;
				this._entity = spawnEntity;
				this.SpawnAgent(character, isNight);
			}

			// Token: 0x06001806 RID: 6150 RVA: 0x0009EE98 File Offset: 0x0009D098
			public void CalmDown()
			{
				this.Agent.SetAlarmState(1);
				if (this.Agent.Position.Distance(this.Position) >= 20f)
				{
					Vec3 randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(this.Position, 1f, 3f, false);
					this.Agent.SetTargetPosition(randomPositionAroundPoint.AsVec2);
				}
				this.IsAlerted = false;
			}

			// Token: 0x06001807 RID: 6151 RVA: 0x0009EF07 File Offset: 0x0009D107
			public bool CanSeeAgent(Agent agent)
			{
				return this.Agent != null && this.Agent.IsActive() && this._navigator.CanSeeAgent(agent);
			}

			// Token: 0x06001808 RID: 6152 RVA: 0x0009EF30 File Offset: 0x0009D130
			public void Alert()
			{
				this.Agent.SetTeam(Mission.Current.PlayerEnemyTeam, true);
				this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() | 65536);
				this.Agent.SetAlarmState(3);
				this.Agent.ClearTargetFrame();
				this.IsAlerted = true;
			}

			// Token: 0x06001809 RID: 6153 RVA: 0x0009EF8E File Offset: 0x0009D18E
			public void Clear()
			{
				if (this.Agent != null && this.Agent.IsActive())
				{
					this.Agent.FadeOut(true, true);
				}
				this.IsAlerted = false;
				this.Agent = null;
				this._navigator = null;
			}

			// Token: 0x0600180A RID: 6154 RVA: 0x0009EFC8 File Offset: 0x0009D1C8
			private void SpawnAgent(CharacterObject character, bool isNight)
			{
				Vec3 globalPosition = this._entity.GlobalPosition;
				Vec3 randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(globalPosition, 1f, 3f, false);
				Vec2 direction = (randomPositionAroundPoint - globalPosition).AsVec2.Normalized();
				this.Agent = this.SpawnAgentAux(randomPositionAroundPoint, direction, character, isNight, null);
				this._navigator = this.Agent.GetComponent<CampaignAgentComponent>().AgentNavigator;
			}

			// Token: 0x0600180B RID: 6155 RVA: 0x0009F038 File Offset: 0x0009D238
			private Agent SpawnAgentAux(Vec3 position, Vec2 direction, CharacterObject character, bool isNight, string patrolTag = null)
			{
				Equipment equipment = character.Equipment.Clone(false);
				if (isNight)
				{
					equipment[4] = new EquipmentElement(MBObjectManager.Instance.GetObject<ItemObject>("torch"), null, null, false);
				}
				AgentBuildData agentBuildData = new AgentBuildData(character).TroopOrigin(new SimpleAgentOrigin(character, -1, null, default(UniqueTroopDescriptor))).Team(Team.Invalid).InitialPosition(ref position).InitialDirection(ref direction).Equipment(equipment).NoHorses(true).NoWeapons(false).Banner(NavalStorylineData.CorsairBanner);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData, false);
				EquipmentIndex equipmentIndex;
				EquipmentIndex equipmentIndex2;
				bool flag;
				agent.SpawnEquipment.GetInitialWeaponIndicesToEquip(ref equipmentIndex, ref equipmentIndex2, ref flag, 0);
				if (equipmentIndex2 != -1)
				{
					agent.TryToWieldWeaponInSlot(equipmentIndex2, 2, true);
				}
				CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
				component.CreateAgentNavigator();
				SandBoxManager.Instance.AgentBehaviorManager.AddFixedGuardBehaviors(agent);
				if (!string.IsNullOrEmpty(patrolTag))
				{
					component.AgentNavigator.SpecialTargetTag = patrolTag;
				}
				return agent;
			}

			// Token: 0x0600180C RID: 6156 RVA: 0x0009F12A File Offset: 0x0009D32A
			public bool IsDepleted()
			{
				return this.Agent == null || !this.Agent.IsActive();
			}

			// Token: 0x0600180D RID: 6157 RVA: 0x0009F144 File Offset: 0x0009D344
			public void Tick(float dt, BlockedEstuaryMissionController controller)
			{
				if (!this.IsAlerted)
				{
					if (Agent.Main != null && Agent.Main.IsActive() && (this.Position.DistanceSquared(Agent.Main.Position) < 5625f || this.CanSeeAgent(Agent.Main)))
					{
						this.Alert();
						return;
					}
					if (controller.IsGangradirActive() && (this.Position.DistanceSquared(controller._gangradir.Position) < 3600f || this.CanSeeAgent(controller._gangradir)))
					{
						this.Alert();
					}
				}
			}

			// Token: 0x04000C3A RID: 3130
			private const float GroupRadius = 20f;

			// Token: 0x04000C3C RID: 3132
			private GameEntity _entity;

			// Token: 0x04000C3E RID: 3134
			private AgentNavigator _navigator;
		}

		// Token: 0x020001B2 RID: 434
		private class EnemyShipTrigger
		{
			// Token: 0x0600180E RID: 6158 RVA: 0x0009F1E0 File Offset: 0x0009D3E0
			public EnemyShipTrigger(GameEntity spawnPoint, VolumeBox volumeBox, IShipOrigin shipOrigin, string destinationId = null)
			{
				this._trigger = volumeBox;
				this._shipOrigin = shipOrigin;
				if (!string.IsNullOrEmpty(destinationId))
				{
					this._destination = Mission.Current.Scene.FindEntityWithTag(destinationId);
				}
				this._spawnEntity = spawnPoint;
				this.SpawnShip();
			}

			// Token: 0x0600180F RID: 6159 RVA: 0x0009F230 File Offset: 0x0009D430
			public void Tick(MissionShip target, float dt)
			{
				if (!this._isTriggered && this._destination != null && this._destination.GlobalPosition.DistanceSquared(this._ship.GameEntity.GlobalPosition) < 100f && !this._ship.Physics.IsAnchored)
				{
					this.AnchorShip();
				}
				if (!this._isTriggered && (this._trigger.IsPointIn(target.GameEntity.GlobalPosition) || target.GameEntity.GlobalPosition.DistanceSquared(this._ship.GameEntity.GlobalPosition) < 10000f))
				{
					this.TriggerShip();
				}
			}

			// Token: 0x06001810 RID: 6160 RVA: 0x0009F2F4 File Offset: 0x0009D4F4
			private void SpawnShip()
			{
				BlockedEstuaryMissionController missionBehavior = Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>();
				this._ship = missionBehavior.SpawnEnemyChaserShip(this._spawnEntity, this._shipOrigin);
				this.AnchorShip();
				missionBehavior.ToggleShipBallistas(this._ship, false);
			}

			// Token: 0x06001811 RID: 6161 RVA: 0x0009F338 File Offset: 0x0009D538
			private void AnchorShip()
			{
				this._ship.SetAnchor(true, true, 1f);
				this._ship.ShipOrder.SetShipStopOrder();
				this._ship.SetShipOrderActive(false);
				this._ship.Formation.SetControlledByAI(false, false);
			}

			// Token: 0x06001812 RID: 6162 RVA: 0x0009F388 File Offset: 0x0009D588
			public void SendToDestination()
			{
				if (this._destination != null)
				{
					ShipOrder shipOrder = this._ship.ShipOrder;
					Vec2 asVec = this._destination.GlobalPosition.AsVec2;
					Vec2 vec = this._destination.GlobalPosition.AsVec2 - this._ship.GameEntity.GetGlobalFrame().rotation.f.AsVec2;
					vec = vec.Normalized();
					shipOrder.SetShipMovementOrder(asVec, vec);
					this._ship.Formation.SetControlledByAI(false, false);
				}
			}

			// Token: 0x06001813 RID: 6163 RVA: 0x0009F420 File Offset: 0x0009D620
			public void TriggerShip()
			{
				BlockedEstuaryMissionController missionBehavior = Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>();
				missionBehavior.TriggerEnemyShip(this._ship, missionBehavior._playerShip);
				this._isTriggered = true;
			}

			// Token: 0x04000C3F RID: 3135
			private VolumeBox _trigger;

			// Token: 0x04000C40 RID: 3136
			private MissionShip _ship;

			// Token: 0x04000C41 RID: 3137
			private IShipOrigin _shipOrigin;

			// Token: 0x04000C42 RID: 3138
			private GameEntity _spawnEntity;

			// Token: 0x04000C43 RID: 3139
			private GameEntity _destination;

			// Token: 0x04000C44 RID: 3140
			private bool _isTriggered;
		}
	}
}
