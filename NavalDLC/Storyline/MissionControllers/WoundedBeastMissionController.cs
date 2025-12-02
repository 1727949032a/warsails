using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.WoundedBeast;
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

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006D RID: 109
	public class WoundedBeastMissionController : MissionLogic
	{
		// Token: 0x06000739 RID: 1849 RVA: 0x00031444 File Offset: 0x0002F644
		public WoundedBeastMissionController()
		{
			this._gangradirShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("gangradirs_kin_melee", 15));
			this._gangradirShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("gangradirs_kin_ranged", 18));
			this._laharShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_raider", 25));
			this._laharShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("aserai_marine_t5", 18));
			this._fahdaShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_raider", 2));
			this._fahdaShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("aserai_footman", 66));
			this._fahdaShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_bandit", 0));
			this._enemyReinforcementThirdShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_raider", 10));
			this._enemyReinforcementThirdShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("aserai_footman", 13));
			this._enemyReinforcementThirdShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_bandit", 0));
			this._enemyReinforcementSecondShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_raider", 12));
			this._enemyReinforcementSecondShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("aserai_footman", 7));
			this._enemyReinforcementSecondShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_bandit", 0));
			this._enemyReinforcementFirstShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_raider", 12));
			this._enemyReinforcementFirstShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("aserai_footman", 8));
			this._enemyReinforcementFirstShipTroops.Add(new WoundedBeastMissionController.StorylineTroop("southern_pirates_bandit", 0));
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0003166C File Offset: 0x0002F86C
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetTeamShipDeploymentLimit(0, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetTeamShipDeploymentLimit(2, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetDeploymentMode(false);
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			this._navalShipsLogic.ShipRammingEvent += this.OnShipRammed;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0003170F File Offset: 0x0002F90F
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipRammingEvent -= this.OnShipRammed;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0003172E File Offset: 0x0002F92E
		public override void OnMissionStateFinalized()
		{
			SailWindProfile.FinalizeProfile();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00031738 File Offset: 0x0002F938
		public override void OnMissionTick(float dt)
		{
			if (!this._initialized)
			{
				this.Initialize();
			}
			if ((Agent.Main == null || !Agent.Main.IsActive()) && this._failingQuestTimer == null)
			{
				MBInformationManager.AddQuickInformation(new TextObject("{=ay5y18aq}You pass out from the pain of your wounds.", null), 0, null, null, "");
				this.OnFailed();
				this._failingQuestTimer = new MissionTimer(5f);
			}
			if (this._failingQuestTimer != null)
			{
				if (this._failingQuestTimer.Check(false))
				{
					base.Mission.EndMission();
					return;
				}
			}
			else
			{
				if (!this._fahdaMissionShip.IsSinking && this._fahdaMissionShip.GameEntity.GlobalPosition.AsVec2.Distance(this._fleePoint) < 100f)
				{
					CampaignInformationManager.AddDialogLine(new TextObject("{=9Y1iHrQ4}Ach. We couldn't catch Fahda in time.", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
					this.OnFailed();
					this._failingQuestTimer = new MissionTimer(5f);
					return;
				}
				if (this._inPhase1)
				{
					this.OnPhase1Tick(dt);
				}
				if (this.IsShipActive(this._fahdaMissionShip) && !this._fahdaMissionShip.GetIsConnected())
				{
					this._fahdaMissionShip.ShipOrder.SetShipMovementOrder(this._fleePoint);
				}
				this.TickGangradirsShip();
				this.CheckTargetShipNearEscapePoint();
				this.CheckDrowningAgents(dt);
				this.CheckMissionEnd();
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0003188C File Offset: 0x0002FA8C
		private void CheckMissionEnd()
		{
			if (!this._isMissionFailed && !this._isMissionSuccessful)
			{
				if (this.GetAgentCountOfSide(base.Mission.PlayerTeam.Side) == 0)
				{
					this.OnFailed();
					return;
				}
				if (this.GetAgentCountOfSide(Extensions.GetOppositeSide(base.Mission.PlayerTeam.Side)) == 0)
				{
					this.OnSuccess();
					return;
				}
				if (!this._enemyMissionShips.Any((MissionShip x) => this.IsShipActive(x)))
				{
					this.OnSuccess();
				}
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0003190C File Offset: 0x0002FB0C
		private void TickGangradirsShip()
		{
			if (this.IsShipActive(this._gangradirMissionShip) && !this._gangradirMissionShip.GetIsConnectedToEnemy())
			{
				if (this.IsShipAlerted(this._gangradirMissionShip))
				{
					if (this._gangradirMissionShip.ShipOrder.TargetShip == null || (this._gangradirMissionShip.ShipOrder.TargetShip == this._fahdaMissionShip && this.IsShipActive(this._fahdaMissionShip)) || !this.IsShipActive(this._gangradirMissionShip.ShipOrder.TargetShip))
					{
						MissionShip missionShip = (from x in this._enemyMissionShips
						where x != this._fahdaMissionShip && this.IsShipActive(x)
						select x into y
						orderby y.GameEntity.GlobalPosition.Distance(this._gangradirMissionShip.GameEntity.GlobalPosition)
						select y).FirstOrDefault<MissionShip>() ?? this._gangradirMissionShip.ShipOrder.ClosestEnemyShip;
						if (missionShip == null)
						{
							this._gangradirMissionShip.ShipOrder.SetShipStopOrder();
							return;
						}
						if (this._gangradirMissionShip.ShipOrder.TargetShip == null || missionShip != this._gangradirMissionShip.ShipOrder.TargetShip)
						{
							this._gangradirMissionShip.SetAnchor(false, false, 1f);
							this._gangradirMissionShip.ShipOrder.SetShipEngageOrder(missionShip);
							this._gangradirMissionShip.ShipOrder.SetBoardingTargetShip(missionShip);
							this._gangradirMissionShip.ShipOrder.IsBoardingAvailable = true;
							return;
						}
					}
				}
				else
				{
					if (this._gangradirMissionShip.GameEntity.GlobalPosition.Distance(this._gangradirInitialDestination.ToVec3(0f)) < 10f)
					{
						this._gangradirMissionShip.SetAnchor(true, true, 1f);
						return;
					}
					this._gangradirMissionShip.SetAnchor(false, false, 1f);
					this._gangradirMissionShip.ShipOrder.SetShipMovementOrder(this._gangradirInitialDestination);
				}
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00031AD0 File Offset: 0x0002FCD0
		private bool IsShipAlerted(MissionShip ship)
		{
			bool flag;
			return this._alertedShips.TryGetValue(ship, out flag) && flag;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00031AED File Offset: 0x0002FCED
		private bool IsShipActive(MissionShip ship)
		{
			return !ship.IsDisabled && ship.Formation.CountOfUnits > 0 && !ship.IsSinking;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00031B10 File Offset: 0x0002FD10
		private void OnPhase1Tick(float dt)
		{
			MissionShip fahdaMissionShip = this._fahdaMissionShip;
			if (fahdaMissionShip != null && fahdaMissionShip.IsSinking)
			{
				this.OnTargetShipSunk();
				this._inPhase1 = false;
				return;
			}
			foreach (MissionShip missionShip in this._enemyMissionShips)
			{
				MissionShip missionShip3;
				if (missionShip != this._fahdaMissionShip)
				{
					if (this.IsShipActive(missionShip))
					{
						if (!this.IsShipAlerted(missionShip))
						{
							MissionShip missionShip2;
							bool flag;
							if (this.IsShipConnectedToEnemyShip(this._laharMissionShip, out missionShip2))
							{
								if (missionShip2 == missionShip)
								{
									this.AlertShip(missionShip, this._laharMissionShip);
									this.AlertShip(this._gangradirMissionShip, missionShip);
									this.TriggerSmallerShipNotifications();
								}
								if (missionShip2 == this._fahdaMissionShip)
								{
									this.AlertShip(missionShip, this._laharMissionShip);
									this.TriggerTargetShipNotifications();
								}
							}
							else if (this.IsShipConnectedToEnemyShip(this._gangradirMissionShip, out missionShip2))
							{
								if (missionShip2 == missionShip)
								{
									this.AlertShip(missionShip, this._gangradirMissionShip);
								}
							}
							else if (this._shipsToAlert.TryGetValue(missionShip, out flag) && flag)
							{
								this.AlertShip(missionShip, null);
							}
						}
						else
						{
							this.TickEnemyShip(missionShip);
						}
					}
				}
				else if (this.IsShipConnectedToEnemyShip(this._laharMissionShip, out missionShip3) && this._fahdaMissionShip == missionShip3)
				{
					this.TriggerTargetShipNotifications();
					this.AlertShip(this._gangradirMissionShip, this._gangradirMissionShip.ShipOrder.ClosestEnemyShip ?? missionShip);
				}
			}
			if (this.IsShipActive(this._laharMissionShip) && this.IsShipActive(this._fahdaMissionShip) && this._enemyMissionShips.Any((MissionShip x) => x != this._fahdaMissionShip && this.IsShipActive(x) && !this.IsShipAlerted(x)) && this._laharMissionShip.GameEntity.GlobalPosition.Distance(this._fahdaMissionShip.GameEntity.GlobalPosition) < 120f)
			{
				this.AlertAllShips();
			}
			this.MoveEscortShipsToTheirDefencePositions(dt);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00031D10 File Offset: 0x0002FF10
		private void CheckDrowningAgents(float dt)
		{
			this._drownCheckTimer += dt;
			if (this._drownCheckTimer >= this._drownCheckDuration)
			{
				this._drownCheckTimer = 0f;
				for (int i = this._enemyMissionShips.Count - 1; i >= 0; i--)
				{
					this.CheckDrowningAgents(this._enemyMissionShips[i]);
				}
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00031D70 File Offset: 0x0002FF70
		private void CheckDrowningAgents(MissionShip ship)
		{
			foreach (Agent agent in this._navalAgentsLogic.GetActiveAgentsOfShip(ship).ToList<Agent>())
			{
				if (!agent.IsHero && agent.CurrentMortalityState == null && agent.IsActive() && agent.IsInWater())
				{
					this.DrownAgent(agent, MBRandom.RandomInt(10, 100));
				}
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00031DF8 File Offset: 0x0002FFF8
		private void DrownAgent(Agent agent, int inflictedDamage)
		{
			Blow blow;
			blow..ctor(agent.Index);
			blow.DamageType = 2;
			blow.BoneIndex = agent.Monster.HeadLookDirectionBoneIndex;
			blow.BaseMagnitude = (float)inflictedDamage;
			blow.GlobalPosition = agent.Position;
			blow.GlobalPosition.z = blow.GlobalPosition.z + agent.GetEyeGlobalHeight();
			blow.DamagedPercentage = 1f;
			blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
			blow.SwingDirection = agent.LookDirection;
			blow.Direction = blow.SwingDirection;
			blow.InflictedDamage = inflictedDamage;
			blow.DamageCalculated = true;
			sbyte mainHandItemBoneIndex = agent.Monster.MainHandItemBoneIndex;
			AttackCollisionData attackCollisionDataForDebugPurpose = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(false, false, false, true, false, false, false, false, false, false, false, false, 1, -1, 0, 2, blow.BoneIndex, 0, mainHandItemBoneIndex, 2, -1, 0, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, blow.Direction, blow.GlobalPosition, Vec3.Zero, Vec3.Zero, agent.Velocity, Vec3.Up);
			agent.RegisterBlow(blow, ref attackCollisionDataForDebugPurpose);
			agent.MakeVoice(SkinVoiceManager.VoiceType.Drown, 2);
			if (agent.Controller == 1)
			{
				Vec3 vec = new Vec3(0f, 0f, -20f, -1f);
				agent.AddAcceleration(ref vec);
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00031F5C File Offset: 0x0003015C
		private void TickEnemyShip(MissionShip ship)
		{
			if (this.IsShipActive(ship) && !ship.GetIsConnectedToEnemy() && this.IsShipAlerted(ship) && ship.ShipOrder.TargetShip == null)
			{
				MissionShip missionShip = this.IsShipActive(this._laharMissionShip) ? this._laharMissionShip : ship.ShipOrder.ClosestEnemyShip;
				if (missionShip == null)
				{
					ship.ShipOrder.SetShipStopOrder();
					return;
				}
				ship.SetAnchor(false, false, 1f);
				ship.ShipOrder.SetShipEngageOrder(missionShip);
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00031FDC File Offset: 0x000301DC
		private void CheckTargetShipNearEscapePoint()
		{
			if (!this._nearFleePoint && this.IsShipActive(this._fahdaMissionShip) && !this._fahdaMissionShip.GetIsConnectedToEnemy() && this._fahdaMissionShip.GameEntity.GlobalPosition.AsVec2.Distance(this._fleePoint) < this._startDistanceToFleePoint * 0.33f)
			{
				this._nearFleePoint = true;
				if (!this._fahdaMissionShip.GetIsConnectedToEnemy())
				{
					CampaignInformationManager.AddDialogLine(new TextObject("{=KMNUcHJ5}The winds are still strong and a new squall could brew up at any time. If she gets much further we might lose sight of her.", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
				}
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00032078 File Offset: 0x00030278
		private void TriggerTargetShipNotifications()
		{
			if (!this._targetedBiggerVessel)
			{
				CampaignInformationManager.AddDialogLine(new TextObject("{=isa8iCbC}No! No! If you board that monster we’re finished! Cut loose!", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
				this._targetedBiggerVessel = true;
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000320A7 File Offset: 0x000302A7
		private void TriggerSmallerShipNotifications()
		{
			if (!this._targetedSmallerVessels && this.IsShipActive(this._fahdaMissionShip))
			{
				CampaignInformationManager.AddDialogLine(new TextObject("{=AFdg8UHM}Go for her flagship! We don’t want it to get away! We’ll deal with the lesser vessels later.", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
				this._targetedSmallerVessels = true;
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000320E4 File Offset: 0x000302E4
		private void OnTargetShipSunk()
		{
			this.AlertAllShips();
			List<MissionShip> list = (from x in this._enemyMissionShips
			where x != this._fahdaMissionShip
			select x).ToList<MissionShip>();
			if (list.Count > 0)
			{
				FinishOffConsortsObjective finishOffConsortsObjective = new FinishOffConsortsObjective(base.Mission, list);
				this._missionObjectiveLogic.StartObjective(finishOffConsortsObjective);
				CampaignInformationManager.AddDialogLine(new TextObject("{=CzYbzDM8}Good! You dealt her ship a mortal wound. It’s going down! Now, finish off its consorts.", null), NavalStorylineData.Lahar.CharacterObject, null, 3000, 2);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00032158 File Offset: 0x00030358
		private void MoveEscortShipsToTheirDefencePositions(float dt)
		{
			this._fahdaMissionShip.ShipOrder.IsBoardingAvailable = false;
			Vec2 vec;
			Vec2 vec2;
			Vec2 vec3;
			this.GetDefencePositionsForReinforcementShips(out vec, out vec2, out vec3);
			foreach (MissionShip missionShip in this._enemyMissionShips)
			{
				if (missionShip != this._fahdaMissionShip && this.IsShipActive(missionShip) && !this.IsShipAlerted(missionShip))
				{
					Vec2 vec4 = missionShip.GameEntity.GlobalPosition.AsVec2;
					if (missionShip == this._enemyReinforcementFirstMissionShip)
					{
						vec4 = vec3;
					}
					else if (missionShip == this._enemyReinforcementSecondMissionShip)
					{
						vec4 = vec2;
					}
					else if (missionShip == this._enemyReinforcementThirdMissionShip)
					{
						vec4 = vec;
					}
					missionShip.ShipOrder.IsBoardingAvailable = false;
					missionShip.ShipOrder.SetShipMovementOrder(vec4);
				}
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00032248 File Offset: 0x00030448
		private void OnSuccess()
		{
			this._isMissionSuccessful = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(1, false);
			MBInformationManager.AddQuickInformation(new TextObject("{=15aPhWar}Success! You defeated Fahda's fleet.", null), 2000, null, null, "");
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00032279 File Offset: 0x00030479
		private void OnFailed()
		{
			this._isMissionFailed = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(2, false);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00032290 File Offset: 0x00030490
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool result = false;
			if (this._isMissionSuccessful)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, false);
				result = true;
			}
			else if (this._isMissionFailed)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				result = true;
			}
			return result;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000322D4 File Offset: 0x000304D4
		private void UpdateSceneWindDirectionAndWaterStrength()
		{
			Scene scene = Mission.Current.Scene;
			Vec2 vec = base.Mission.Scene.FindWeakEntityWithTag("sp_wind_direction").GetGlobalFrame().rotation.f.AsVec2 * 12f;
			scene.SetGlobalWindVelocity(ref vec);
			Mission.Current.Scene.SetWaterStrength(3f);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00032340 File Offset: 0x00030540
		private MissionShip CreateShip(IShipOrigin ship, Team team, Formation formation, WeakGameEntity spawnEntity)
		{
			MatrixFrame globalFrame = spawnEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(spawnEntity.GlobalPosition.AsVec2, false, false);
			globalFrame.origin = new Vec3(spawnEntity.GlobalPosition.x, spawnEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(ship, globalFrame, team, formation, false, 8, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			if (team.IsEnemyOf(base.Mission.PlayerTeam))
			{
				missionShip.ShipControllerMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
			return missionShip;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000323E8 File Offset: 0x000305E8
		public void AlertShip(MissionShip missionShip, MissionShip target = null)
		{
			if (this.CanAlertShip(missionShip))
			{
				bool flag;
				if (this._shipsToAlert.TryGetValue(missionShip, out flag) && flag)
				{
					this._shipsToAlert[missionShip] = false;
				}
				missionShip.ShipOrder.IsBoardingAvailable = true;
				this._alertedShips[missionShip] = true;
				missionShip.SetAnchor(false, false, 1f);
				target = (target ?? missionShip.ShipOrder.ClosestEnemyShip);
				if (target != null)
				{
					missionShip.ShipOrder.SetShipEngageOrder(target);
				}
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00032464 File Offset: 0x00030664
		private void AlertAllEnemyShips()
		{
			foreach (MissionShip missionShip in this._enemyMissionShips)
			{
				if (missionShip != this._fahdaMissionShip)
				{
					this.AlertShip(missionShip, this._laharMissionShip);
				}
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000324C8 File Offset: 0x000306C8
		private void AlertAllShips()
		{
			this.AlertAllEnemyShips();
			this.AlertShip(this._gangradirMissionShip, null);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000324DD File Offset: 0x000306DD
		private bool CanAlertShip(MissionShip missionShip)
		{
			return this.IsShipActive(missionShip) && !this.IsShipAlerted(missionShip);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x000324F4 File Offset: 0x000306F4
		private void Initialize()
		{
			this._inPhase1 = true;
			this._fleePoint = base.Mission.Scene.FindWeakEntityWithTag("sp_flee_point").GlobalPosition.AsVec2;
			this._gangradirInitialDestination = base.Mission.Scene.FindWeakEntityWithTag("sp_gangradir_ship_destination").GlobalPosition.AsVec2;
			this._initialized = true;
			CampaignInformationManager.AddDialogLine(new TextObject("{=Gdaayb1y}Ha! It looks like her ship took a lot of damage. Her crew must not have furled the sails properly before the winds hit, and now she’s just limping along. Sink her!", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
			this._availailableEnemyFormations.AddRange(base.Mission.PlayerEnemyTeam.FormationsIncludingEmpty);
			this._navalShipsLogic.SetDeploymentMode(true);
			this.SpawnPlayerSide();
			this.SpawnEnemySide();
			foreach (MissionShip missionShip in this._playerMissionShips)
			{
				missionShip.SetShipOrderActive(true);
			}
			foreach (MissionShip missionShip2 in this._enemyMissionShips)
			{
				missionShip2.SetShipOrderActive(true);
				foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip2.ShipAttachmentMachines)
				{
					shipAttachmentMachine.SetIsDisabledForAI(true);
				}
			}
			this._navalShipsLogic.TeleportShip(this._laharMissionShip, this._laharMissionShip.GameEntity.GetGlobalFrame(), true, false, true);
			this._navalShipsLogic.TeleportShip(this._gangradirMissionShip, this._gangradirMissionShip.GameEntity.GetGlobalFrame(), true, false, true);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(0);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(2);
			Mission.Current.OnDeploymentFinished();
			this._navalShipsLogic.SetDeploymentMode(false);
			this.UpdateSceneWindDirectionAndWaterStrength();
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000326FC File Offset: 0x000308FC
		private bool IsShipConnectedToEnemyShip(MissionShip ship, out MissionShip enemyShip)
		{
			enemyShip = null;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.ShipAttachmentMachines)
			{
				if (shipAttachmentMachine.IsShipAttachmentMachineConnectedToEnemy() && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip.Team != null && ship.Team != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip.Team.IsEnemyOf(ship.Team))
				{
					enemyShip = shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000327C4 File Offset: 0x000309C4
		private void OnShipRammed(MissionShip ship1, MissionShip ship2, float damagePercent, bool isFirstImpact, CapsuleData data, int ramQuality)
		{
			if (ship1 == this._laharMissionShip && ship2 != this._fahdaMissionShip && isFirstImpact && this._fahdaMissionShip.Formation.CountOfUnits > 0 && ship2.Team.IsEnemyOf(base.Mission.PlayerTeam))
			{
				this.TriggerSmallerShipNotifications();
				if (this.CanAlertShip(ship2) && damagePercent < 1f)
				{
					this._shipsToAlert[ship2] = true;
				}
			}
			if (ship1 == this._laharMissionShip && ship2 == this._fahdaMissionShip && isFirstImpact && this._fahdaMissionShip.Formation.CountOfUnits > 0 && damagePercent < 1f)
			{
				CampaignInformationManager.AddDialogLine(new TextObject("{=18qp71BY}Well done! Give her another one, for luck.", null), NavalStorylineData.Lahar.CharacterObject, null, 0, 2);
			}
			if (ship2 == this._fahdaMissionShip && isFirstImpact && damagePercent > 1f)
			{
				this._navalShipsLogic.ShipRammingEvent -= this.OnShipRammed;
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000328C0 File Offset: 0x00030AC0
		private void SpawnPlayerSide()
		{
			Team team = Mission.GetTeam(0);
			WeakGameEntity spawnEntity = base.Mission.Scene.FindWeakEntityWithTag("sp_lahar_ship");
			ShipHull questShipHull = Campaign.Current.ObjectManager.GetObject<ShipHull>("ship_liburna_q2_storyline");
			Ship laharShip;
			if ((laharShip = MobileParty.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == questShipHull)) == null)
			{
				Ship ship = new Ship(questShipHull);
				ship.IsTradeable = false;
				ship.IsUsedByQuest = true;
				laharShip = ship;
				ship.Owner = PartyBase.MainParty;
			}
			this._laharShip = laharShip;
			this._laharShip.ChangeFigurehead(DefaultFigureheads.Hawk);
			this.AddShipUpgradePieces(this._laharShip, WoundedBeastMissionController.LaharShipUpgradePieces);
			this._laharMissionShip = this.CreateShip(this._laharShip, base.Mission.PlayerTeam, team.GetFormation(0), spawnEntity);
			this._playerMissionShips.Add(this._laharMissionShip);
			this._playerShips.Add(this._laharShip);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._laharMissionShip, this._laharShipTroops.Sum((WoundedBeastMissionController.StorylineTroop t) => t.TroopCount) + 2);
			this.SpawnNonHeroAgents(this._laharMissionShip, this._laharShipTroops, PartyBase.MainParty, null);
			this.SpawnHero(CharacterObject.PlayerCharacter, this._laharMissionShip, PartyBase.MainParty, null);
			this.SpawnHero(NavalStorylineData.Lahar.CharacterObject, this._laharMissionShip, PartyBase.MainParty, null);
			WeakGameEntity spawnEntity2 = base.Mission.Scene.FindWeakEntityWithTag("sp_gangradir_ship");
			ShipHull northernMediumShipHull = Campaign.Current.ObjectManager.GetObject<ShipHull>("northern_medium_ship");
			Ship gangradirShip;
			if ((gangradirShip = MobileParty.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == northernMediumShipHull)) == null)
			{
				Ship ship2 = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>("northern_medium_ship"));
				ship2.IsTradeable = false;
				ship2.IsUsedByQuest = true;
				gangradirShip = ship2;
				ship2.Owner = PartyBase.MainParty;
			}
			this._gangradirShip = gangradirShip;
			this._gangradirShip.ChangeFigurehead(DefaultFigureheads.Dragon);
			this.AddShipUpgradePieces(this._gangradirShip, WoundedBeastMissionController.GangradirShipUpgradePieces);
			this._gangradirMissionShip = this.CreateShip(this._gangradirShip, base.Mission.PlayerTeam, team.GetFormation(1), spawnEntity2);
			this._playerMissionShips.Add(this._gangradirMissionShip);
			this._playerShips.Add(this._gangradirShip);
			this._alertedShips[this._gangradirMissionShip] = false;
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._gangradirMissionShip, this._gangradirShipTroops.Sum((WoundedBeastMissionController.StorylineTroop t) => t.TroopCount) + 1);
			this.SpawnNonHeroAgents(this._gangradirMissionShip, this._gangradirShipTroops, PartyBase.MainParty, null);
			this.SpawnHero(NavalStorylineData.Gangradir.CharacterObject, this._gangradirMissionShip, PartyBase.MainParty, null);
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			Agent.Main.Controller = 2;
			Agent.Main.Formation.PlayerOwner = Agent.Main;
			Mission.Current.PlayerTeam.PlayerOrderController.Owner = Agent.Main;
			Agent agent = base.Mission.Agents.First((Agent x) => x.IsHero && x.Character == NavalStorylineData.Gangradir.CharacterObject);
			agent.Formation.PlayerOwner = agent;
			base.Mission.PlayerTeam.PlayerOrderController.Owner = Agent.Main;
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._laharMissionShip, null);
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(agent, this._gangradirMissionShip, null);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00032C80 File Offset: 0x00030E80
		private void SpawnEnemySide()
		{
			PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
			Formation formation = this._availailableEnemyFormations.First<Formation>();
			this._availailableEnemyFormations.RemoveAt(0);
			ShipHull fahdaShipHull = Campaign.Current.ObjectManager.GetObject<ShipHull>("ship_meditheavy_storyline");
			Ship fahdaShip;
			if ((fahdaShip = encounteredParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == fahdaShipHull)) == null)
			{
				Ship ship = new Ship(fahdaShipHull);
				ship.IsTradeable = false;
				ship.IsUsedByQuest = true;
				fahdaShip = ship;
				ship.Owner = encounteredParty;
			}
			this._fahdaShip = fahdaShip;
			this._fahdaShip.ChangeFigurehead(DefaultFigureheads.Viper);
			this.AddShipUpgradePieces(this._gangradirShip, WoundedBeastMissionController.FahdaShipUpgradePieces);
			this._fahdaMissionShip = this.CreateShip(this._fahdaShip, base.Mission.PlayerEnemyTeam, formation, base.Mission.Scene.FindWeakEntityWithTag("sp_fahda_ship"));
			this._fahdaMissionShip.SetCustomSailSetting(true, SailInput.Raised);
			this._fahdaMissionShip.Formation.SetControlledByAI(false, false);
			this._fahdaMissionShip.SetCanBeTakenOver(false);
			if (this._missionObjectiveLogic != null)
			{
				SinkShipObjective sinkShipObjective = new SinkShipObjective(base.Mission, this._fahdaMissionShip);
				this._missionObjectiveLogic.StartObjective(sinkShipObjective);
			}
			this._enemyShips.Add(this._fahdaShip);
			this._enemyMissionShips.Add(this._fahdaMissionShip);
			List<WeakGameEntity> source = this._fahdaMissionShip.GameEntity.CollectChildrenEntitiesWithTag("targeting_entity");
			this.EnemyReinforcementThirdShipTargetEntity = source.FirstOrDefault((WeakGameEntity t) => t.HasTag("targeting_entity_3"));
			this.EnemyReinforcementSecondShipTargetEntity = source.FirstOrDefault((WeakGameEntity t) => t.HasTag("targeting_entity_2"));
			this.EnemyReinforcementFirstShipTargetEntity = source.FirstOrDefault((WeakGameEntity t) => t.HasTag("targeting_entity_1"));
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._fahdaMissionShip, this._fahdaShipTroops.Sum((WoundedBeastMissionController.StorylineTroop t) => t.TroopCount) + 1);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(encounteredParty, NavalStorylineData.EmiraAlFahda.CharacterObject, -1, default(UniqueTroopDescriptor), false, true), this._fahdaMissionShip);
			this.SpawnNonHeroAgents(this._fahdaMissionShip, this._fahdaShipTroops, encounteredParty, NavalStorylineData.CorsairBanner);
			this._enemyReinforcementFirstMissionShip = this.SpawnReinforcementShip(this.EnemyReinforcementThirdShipTargetEntity, this._enemyReinforcementThirdShipTroops, "ship_liburna_storyline", WoundedBeastMissionController.MediumReinforcementShipUpgradePieces);
			this._enemyReinforcementSecondMissionShip = this.SpawnReinforcementShip(this.EnemyReinforcementSecondShipTargetEntity, this._enemyReinforcementSecondShipTroops, "ship_meditlight_storyline", WoundedBeastMissionController.FirstLightReinforcementShipUpgradePieces);
			this._enemyReinforcementThirdMissionShip = this.SpawnReinforcementShip(this.EnemyReinforcementFirstShipTargetEntity, this._enemyReinforcementFirstShipTroops, "ship_meditlight_storyline", WoundedBeastMissionController.SecondLightReinforcementShipUpgradePieces);
			this._navalAgentsLogic.SpawnNextBatch(2, false, this._enemySideAgents);
			this._startDistanceToFleePoint = this._fahdaMissionShip.GameEntity.GlobalPosition.AsVec2.Distance(this._fleePoint);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00032FA0 File Offset: 0x000311A0
		private MissionShip SpawnReinforcementShip(WeakGameEntity targetEntity, List<WoundedBeastMissionController.StorylineTroop> troops, string shipHullId, Dictionary<string, string> upgradePieces)
		{
			PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
			Formation formation = this._availailableEnemyFormations.First<Formation>();
			this._availailableEnemyFormations.RemoveAt(0);
			int desiredTroopCount = troops.Sum((WoundedBeastMissionController.StorylineTroop t) => t.TroopCount);
			ShipHull reinforcementShipHull = Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId);
			Ship ship;
			if ((ship = PlayerEncounter.EncounteredParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == reinforcementShipHull)) == null)
			{
				Ship ship2 = new Ship(reinforcementShipHull);
				ship2.IsTradeable = false;
				ship2.IsUsedByQuest = true;
				ship = ship2;
				ship2.Owner = PlayerEncounter.EncounteredParty;
			}
			Ship ship3 = ship;
			this.AddShipUpgradePieces(ship3, upgradePieces);
			MissionShip missionShip = this.CreateShip(ship3, base.Mission.PlayerEnemyTeam, formation, targetEntity);
			missionShip.SetCanBeTakenOver(false);
			this._enemyShips.Add(ship3);
			this._enemyMissionShips.Add(missionShip);
			this._alertedShips[missionShip] = false;
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(missionShip, desiredTroopCount);
			this.SpawnNonHeroAgents(missionShip, troops, encounteredParty, NavalStorylineData.CorsairBanner);
			return missionShip;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000330C4 File Offset: 0x000312C4
		private void SpawnHero(CharacterObject character, MissionShip ship, PartyBase party, Banner customBanner = null)
		{
			Banner banner = customBanner ?? party.Banner;
			character.HeroObject.Heal(character.HeroObject.MaxHitPoints, false);
			PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(party, character, -1, default(UniqueTroopDescriptor), false, true);
			partyAgentOrigin.SetBanner(banner);
			this._navalAgentsLogic.AddReservedTroopToShip(partyAgentOrigin, ship);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00033120 File Offset: 0x00031320
		private void SpawnNonHeroAgents(MissionShip ship, List<WoundedBeastMissionController.StorylineTroop> troopTypes, PartyBase party, Banner customBanner = null)
		{
			Banner banner = customBanner ?? party.Banner;
			foreach (WoundedBeastMissionController.StorylineTroop storylineTroop in troopTypes)
			{
				CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>(storylineTroop.TroopId);
				for (int i = 0; i < storylineTroop.TroopCount; i++)
				{
					PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(party, @object, -1, default(UniqueTroopDescriptor), false, true);
					partyAgentOrigin.SetBanner(banner);
					this._navalAgentsLogic.AddReservedTroopToShip(partyAgentOrigin, ship);
				}
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000331D0 File Offset: 0x000313D0
		private int GetAgentCountOfSide(BattleSideEnum side)
		{
			BattleSideEnum side2 = base.Mission.PlayerTeam.Side;
			int num = 0;
			if (side2 == side)
			{
				using (List<MissionShip>.Enumerator enumerator = this._playerMissionShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MissionShip ship = enumerator.Current;
						num += this._navalAgentsLogic.GetActiveAgentCountOfShip(ship);
					}
					return num;
				}
			}
			foreach (MissionShip ship2 in this._enemyMissionShips)
			{
				num += this._navalAgentsLogic.GetActiveAgentCountOfShip(ship2);
			}
			return num;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0003328C File Offset: 0x0003148C
		private void GetDefencePositionsForReinforcementShips(out Vec2 leftSide, out Vec2 rightSide, out Vec2 behind)
		{
			Vec2 vec = (this._laharMissionShip.GameEntity.GlobalPosition.AsVec2 - this._fahdaMissionShip.GameEntity.GlobalPosition.AsVec2) / 2f;
			MatrixFrame localFrame = this._fahdaMissionShip.GameEntity.GetLocalFrame();
			Vec2 asVec = localFrame.rotation.f.AsVec2;
			float num = 300f;
			float num2 = 200f;
			float num3 = 0.62831855f;
			float num4 = 2.5132742f;
			behind = this.EnemyReinforcementThirdShipTargetEntity.GlobalPosition.AsVec2;
			if (asVec.AngleBetween(vec) < -num3 && asVec.AngleBetween(vec) > -num4)
			{
				if (vec.Length == 0f)
				{
					localFrame = this._fahdaMissionShip.GameEntity.GetLocalFrame();
					vec = localFrame.rotation.f.AsVec2 * 30f;
				}
				else if (vec.Length < num2)
				{
					vec *= num2 / vec.Length;
				}
				else if (vec.Length > num)
				{
					vec *= num / vec.Length;
				}
				rightSide = this._fahdaMissionShip.GameEntity.GlobalPosition.AsVec2 + vec;
			}
			else
			{
				rightSide = this.EnemyReinforcementSecondShipTargetEntity.GlobalPosition.AsVec2;
			}
			leftSide = rightSide + asVec * num2;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00033434 File Offset: 0x00031634
		private void AddShipUpgradePieces(Ship ship, Dictionary<string, string> upgradePieces)
		{
			using (Dictionary<string, string>.Enumerator enumerator = upgradePieces.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> kv = enumerator.Current;
					ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(kv.Value);
					if (ship.ShipHull.AvailableSlots.Any((KeyValuePair<string, ShipSlot> slot) => slot.Key == kv.Key))
					{
						ship.SetPieceAtSlot(kv.Key, @object);
					}
				}
			}
		}

		// Token: 0x0400045D RID: 1117
		private const string WindDirection = "sp_wind_direction";

		// Token: 0x0400045E RID: 1118
		private const string TargetEntityTag = "targeting_entity";

		// Token: 0x0400045F RID: 1119
		private const string GangradirInitialDestination = "sp_gangradir_ship_destination";

		// Token: 0x04000460 RID: 1120
		private const string LaharShipSpawnId = "sp_lahar_ship";

		// Token: 0x04000461 RID: 1121
		private const string GangradirShipSpawnId = "sp_gangradir_ship";

		// Token: 0x04000462 RID: 1122
		private const string LaharShipHullId = "ship_liburna_q2_storyline";

		// Token: 0x04000463 RID: 1123
		private const string GangradirShipHullId = "northern_medium_ship";

		// Token: 0x04000464 RID: 1124
		private const string LaharMeleeTroopId = "southern_pirates_raider";

		// Token: 0x04000465 RID: 1125
		private const string LaharRangedTroopId = "aserai_marine_t5";

		// Token: 0x04000466 RID: 1126
		private const string GangradirMeleeTroopId = "gangradirs_kin_melee";

		// Token: 0x04000467 RID: 1127
		private const string GangradirRangedTroopId = "gangradirs_kin_ranged";

		// Token: 0x04000468 RID: 1128
		private readonly List<WoundedBeastMissionController.StorylineTroop> _laharShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x04000469 RID: 1129
		private readonly List<WoundedBeastMissionController.StorylineTroop> _gangradirShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x0400046A RID: 1130
		private readonly List<Ship> _playerShips = new List<Ship>();

		// Token: 0x0400046B RID: 1131
		private readonly MBList<MissionShip> _playerMissionShips = new MBList<MissionShip>();

		// Token: 0x0400046C RID: 1132
		private Ship _gangradirShip;

		// Token: 0x0400046D RID: 1133
		private Ship _laharShip;

		// Token: 0x0400046E RID: 1134
		private MissionShip _laharMissionShip;

		// Token: 0x0400046F RID: 1135
		private MissionShip _gangradirMissionShip;

		// Token: 0x04000470 RID: 1136
		private static readonly Dictionary<string, string> LaharShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			},
			{
				"bow",
				"bow_northern_reinforced_ram_lvl3"
			}
		};

		// Token: 0x04000471 RID: 1137
		private static readonly Dictionary<string, string> GangradirShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000472 RID: 1138
		private const string FahdaShipSpawnId = "sp_fahda_ship";

		// Token: 0x04000473 RID: 1139
		private const string FahdaShipHullId = "ship_meditheavy_storyline";

		// Token: 0x04000474 RID: 1140
		private const string MediumReinforcementShipHullId = "ship_liburna_storyline";

		// Token: 0x04000475 RID: 1141
		private const string LightReinforcementShipHullId = "ship_meditlight_storyline";

		// Token: 0x04000476 RID: 1142
		private const string EnemyMeleeTroopId1 = "southern_pirates_raider";

		// Token: 0x04000477 RID: 1143
		private const string EnemyMeleeTroopId2 = "aserai_footman";

		// Token: 0x04000478 RID: 1144
		private const string EnemyRangedTroopId = "southern_pirates_bandit";

		// Token: 0x04000479 RID: 1145
		private readonly List<WoundedBeastMissionController.StorylineTroop> _fahdaShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x0400047A RID: 1146
		private readonly List<WoundedBeastMissionController.StorylineTroop> _enemyReinforcementFirstShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x0400047B RID: 1147
		private readonly List<WoundedBeastMissionController.StorylineTroop> _enemyReinforcementSecondShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x0400047C RID: 1148
		private readonly List<WoundedBeastMissionController.StorylineTroop> _enemyReinforcementThirdShipTroops = new List<WoundedBeastMissionController.StorylineTroop>();

		// Token: 0x0400047D RID: 1149
		private readonly MBList<Agent> _enemySideAgents = new MBList<Agent>();

		// Token: 0x0400047E RID: 1150
		private readonly List<Formation> _availailableEnemyFormations = new List<Formation>();

		// Token: 0x0400047F RID: 1151
		private readonly MBList<MissionShip> _enemyMissionShips = new MBList<MissionShip>();

		// Token: 0x04000480 RID: 1152
		private readonly List<Ship> _enemyShips = new List<Ship>();

		// Token: 0x04000481 RID: 1153
		private const string EnemyReinforcementFirstShipTargetEntityTag = "targeting_entity_1";

		// Token: 0x04000482 RID: 1154
		private const string EnemyReinforcementSecondShipTargetEntityTag = "targeting_entity_2";

		// Token: 0x04000483 RID: 1155
		private const string EnemyReinforcementThirdShipTargetEntityTag = "targeting_entity_3";

		// Token: 0x04000484 RID: 1156
		private WeakGameEntity EnemyReinforcementFirstShipTargetEntity;

		// Token: 0x04000485 RID: 1157
		private WeakGameEntity EnemyReinforcementSecondShipTargetEntity;

		// Token: 0x04000486 RID: 1158
		private WeakGameEntity EnemyReinforcementThirdShipTargetEntity;

		// Token: 0x04000487 RID: 1159
		private Ship _fahdaShip;

		// Token: 0x04000488 RID: 1160
		private MissionShip _fahdaMissionShip;

		// Token: 0x04000489 RID: 1161
		private MissionShip _enemyReinforcementFirstMissionShip;

		// Token: 0x0400048A RID: 1162
		private MissionShip _enemyReinforcementSecondMissionShip;

		// Token: 0x0400048B RID: 1163
		private MissionShip _enemyReinforcementThirdMissionShip;

		// Token: 0x0400048C RID: 1164
		private static readonly Dictionary<string, string> FahdaShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			}
		};

		// Token: 0x0400048D RID: 1165
		private static readonly Dictionary<string, string> MediumReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x0400048E RID: 1166
		private static readonly Dictionary<string, string> FirstLightReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x0400048F RID: 1167
		private static readonly Dictionary<string, string> SecondLightReinforcementShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000490 RID: 1168
		private float _drownCheckTimer;

		// Token: 0x04000491 RID: 1169
		private float _drownCheckDuration = 2f;

		// Token: 0x04000492 RID: 1170
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000493 RID: 1171
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000494 RID: 1172
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x04000495 RID: 1173
		private Vec2 _fleePoint;

		// Token: 0x04000496 RID: 1174
		private Vec2 _gangradirInitialDestination;

		// Token: 0x04000497 RID: 1175
		private bool _initialized;

		// Token: 0x04000498 RID: 1176
		private bool _isMissionSuccessful;

		// Token: 0x04000499 RID: 1177
		private bool _isMissionFailed;

		// Token: 0x0400049A RID: 1178
		private bool _inPhase1 = true;

		// Token: 0x0400049B RID: 1179
		private MissionTimer _failingQuestTimer;

		// Token: 0x0400049C RID: 1180
		private float _startDistanceToFleePoint;

		// Token: 0x0400049D RID: 1181
		private bool _nearFleePoint;

		// Token: 0x0400049E RID: 1182
		private bool _targetedSmallerVessels;

		// Token: 0x0400049F RID: 1183
		private bool _targetedBiggerVessel;

		// Token: 0x040004A0 RID: 1184
		private readonly Dictionary<MissionShip, bool> _shipsToAlert = new Dictionary<MissionShip, bool>();

		// Token: 0x040004A1 RID: 1185
		private readonly Dictionary<MissionShip, bool> _alertedShips = new Dictionary<MissionShip, bool>();

		// Token: 0x020001C1 RID: 449
		private struct StorylineTroop
		{
			// Token: 0x170003B5 RID: 949
			// (get) Token: 0x06001843 RID: 6211 RVA: 0x0009F7A6 File Offset: 0x0009D9A6
			public string TroopId { get; }

			// Token: 0x170003B6 RID: 950
			// (get) Token: 0x06001844 RID: 6212 RVA: 0x0009F7AE File Offset: 0x0009D9AE
			public int TroopCount { get; }

			// Token: 0x06001845 RID: 6213 RVA: 0x0009F7B6 File Offset: 0x0009D9B6
			public StorylineTroop(string troopId, int troopCount)
			{
				this.TroopCount = troopCount;
				this.TroopId = troopId;
			}
		}
	}
}
