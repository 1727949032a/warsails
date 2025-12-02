using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000BF RID: 191
	public class DefaultNavalMissionLogic : MissionLogic, IAgentStateDecider, IMissionBehavior
	{
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0006A1A6 File Offset: 0x000683A6
		public MBReadOnlyList<IShipOrigin> PlayerShips
		{
			get
			{
				return this._playerTeamShips;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0006A1AE File Offset: 0x000683AE
		public MBReadOnlyList<IShipOrigin> PlayerAllyShips
		{
			get
			{
				return this._playerAllyTeamShips;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0006A1B6 File Offset: 0x000683B6
		public MBReadOnlyList<IShipOrigin> PlayerEnemyShips
		{
			get
			{
				return this._enemyTeamShips;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0006A1BE File Offset: 0x000683BE
		protected override void OnEndMission()
		{
			base.OnEndMission();
			Mission.Current.OnMissileRemovedEvent -= this.OnMissileRemoved;
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0006A1DD File Offset: 0x000683DD
		public override void OnMissionStateFinalized()
		{
			SailWindProfile.FinalizeProfile();
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0006A1E4 File Offset: 0x000683E4
		public override void OnDeploymentFinished()
		{
			foreach (MissionShip missionShip in this._shipsLogic.AllShips)
			{
				missionShip.SetAnchor(false, false, 1f);
				if (!missionShip.IsPlayerShip)
				{
					missionShip.SetController(ShipControllerType.AI, true);
				}
			}
			this._shipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0006A260 File Offset: 0x00068460
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			foreach (Mission.Missile missile in base.Mission.MissilesList)
			{
				MissionWeapon weapon = missile.Weapon;
				WeaponComponentData currentUsageItem = weapon.CurrentUsageItem;
				if (currentUsageItem != null && Extensions.HasAnyFlag<WeaponFlags>(currentUsageItem.WeaponFlags, 32768L))
				{
					Vec3 oldPosition = missile.GetOldPosition();
					Vec3 position = missile.GetPosition();
					GameEntity gameEntity = null;
					foreach (MissionShip missionShip in this._shipsLogic.AllShips)
					{
						Agent shooterAgent = missile.ShooterAgent;
						GameEntity alreadyHitEntityToIgnore = missile.AlreadyHitEntityToIgnore;
						int index = missile.Index;
						weapon = missile.Weapon;
						gameEntity = missionShip.CheckHitSails(shooterAgent, alreadyHitEntityToIgnore, index, oldPosition, position, weapon);
					}
					if (gameEntity != null)
					{
						missile.PassThroughEntity(gameEntity);
					}
				}
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0006A370 File Offset: 0x00068570
		internal void DeployBattleSide(BattleSideEnum battleSide)
		{
			this.MakeDeploymentPlansForSide(battleSide);
			foreach (Team team in Mission.GetTeamsOfSide(battleSide))
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					FormationClass formationIndex = formation.FormationIndex;
					IFormationDeploymentPlan formationPlan = this._deploymentPlan.GetFormationPlan(team, formationIndex, false);
					if (formationPlan.HasFrame())
					{
						MatrixFrame frame = formationPlan.GetFrame();
						this._shipsLogic.SpawnShip(formation, frame, true, true).SetController(ShipControllerType.None, true);
					}
				}
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0006A43C File Offset: 0x0006863C
		public DefaultNavalMissionLogic(MBList<IShipOrigin> playerShips, MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips, NavalShipDeploymentLimit playerTeamShipDeploymentLimit, NavalShipDeploymentLimit playerAllyTeamShipDeploymentLimit, NavalShipDeploymentLimit enemyTeamShipDeploymentLimit)
		{
			this._playerTeamShips = playerShips;
			this._playerAllyTeamShips = playerAllyShips;
			this._enemyTeamShips = enemyShips;
			this._playerTeamShipDeploymentLimit = playerTeamShipDeploymentLimit;
			this._playerAllyTeamShipDeploymentLimit = playerAllyTeamShipDeploymentLimit;
			this._enemyTeamShipDeploymentLimit = enemyTeamShipDeploymentLimit;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0006A471 File Offset: 0x00068671
		public override void AfterStart()
		{
			base.AfterStart();
			this._deploymentPlan = base.Mission.GetMissionBehavior<NavalMissionDeploymentPlanningLogic>();
			this.UpdateSceneWindDirection();
			if (base.Mission.TerrainType != 11)
			{
				this.UpdateSceneWaterStrength();
			}
			this.InitializeShipAssignments();
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0006A4AC File Offset: 0x000686AC
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			this._shipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipsLogic.SetDeploymentMode(true);
			this._shipsLogic.SetTeamShipDeploymentLimit(0, this._playerTeamShipDeploymentLimit);
			this._shipsLogic.SetTeamShipDeploymentLimit(1, this._playerAllyTeamShipDeploymentLimit);
			this._shipsLogic.SetTeamShipDeploymentLimit(2, this._enemyTeamShipDeploymentLimit);
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0006A528 File Offset: 0x00068728
		private void InitializeShipAssignments()
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipsLogic.ClearShipAssignments();
			if (this._playerTeamShips.Count > 0)
			{
				int num = MathF.Min(this._playerTeamShipDeploymentLimit.NetDeploymentLimit, this._playerTeamShips.Count);
				num = MathF.Min(missionBehavior.GetTeamTroopOrigins(0).Count<IAgentOriginBase>(), num);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple in this.AssignShipsToFormations(this._playerTeamShips, num))
				{
					this._shipsLogic.SetShipAssignment(0, valueTuple.Item1, valueTuple.Item2);
				}
			}
			if (this._playerAllyTeamShips != null && this._playerAllyTeamShips.Count > 0)
			{
				int num2 = MathF.Min(this._playerAllyTeamShipDeploymentLimit.NetDeploymentLimit, this._playerAllyTeamShips.Count);
				num2 = MathF.Min(missionBehavior.GetTeamTroopOrigins(1).Count<IAgentOriginBase>(), num2);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple2 in this.AssignShipsToFormations(this._playerAllyTeamShips, num2))
				{
					this._shipsLogic.SetShipAssignment(1, valueTuple2.Item1, valueTuple2.Item2);
				}
			}
			if (this._enemyTeamShips.Count > 0)
			{
				int num3 = MathF.Min(this._enemyTeamShipDeploymentLimit.NetDeploymentLimit, this._enemyTeamShips.Count);
				num3 = MathF.Min(missionBehavior.GetTeamTroopOrigins(2).Count<IAgentOriginBase>(), num3);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple3 in this.AssignShipsToFormations(this._enemyTeamShips, num3))
				{
					this._shipsLogic.SetShipAssignment(2, valueTuple3.Item1, valueTuple3.Item2);
				}
			}
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0006A748 File Offset: 0x00068948
		[return: TupleElementNames(new string[]
		{
			"formationIndex",
			"ship"
		})]
		private List<ValueTuple<FormationClass, IShipOrigin>> AssignShipsToFormations(MBReadOnlyList<IShipOrigin> ships, int shipCount)
		{
			List<ValueTuple<FormationClass, IShipOrigin>> list = new List<ValueTuple<FormationClass, IShipOrigin>>();
			int num = 8;
			int num2 = 0;
			foreach (IShipOrigin item in ships)
			{
				if (num2 >= num || num2 >= shipCount)
				{
					break;
				}
				list.Add(new ValueTuple<FormationClass, IShipOrigin>(num2, item));
				num2++;
			}
			return list;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0006A7B8 File Offset: 0x000689B8
		private void MakeDeploymentPlansForSide(BattleSideEnum battleSide)
		{
			IEnumerable<Team> enumerable = from t in base.Mission.Teams
			where t.Side == battleSide && this._shipsLogic.GetCountOfSetShipAssignments(t.TeamSide) > 0
			select t;
			if (!Extensions.IsEmpty<Team>(enumerable))
			{
				foreach (Team team in enumerable)
				{
					this.AddTeamShipsToDeploymentPlan(team);
				}
				int battleSizeFromShipAssignments = this._shipsLogic.GetBattleSizeFromShipAssignments();
				Path initialSpawnPath = base.Mission.GetInitialSpawnPath();
				float battleSizeOffset = Mission.GetBattleSizeOffset(battleSizeFromShipAssignments, initialSpawnPath);
				IEnumerable<Team> enumerable2 = from t in enumerable
				orderby t == this.Mission.PlayerTeam || t == this.Mission.PlayerEnemyTeam descending
				select t;
				SpawnPathData initialSpawnPathData = base.Mission.GetInitialSpawnPathData(battleSide);
				float offsetOverflow = initialSpawnPathData.GetOffsetOverflow(battleSizeOffset);
				float offsetOverflow2 = initialSpawnPathData.GetOffsetOverflow(-battleSizeOffset);
				float num = battleSizeOffset - offsetOverflow2;
				float num2 = -(battleSizeOffset + offsetOverflow);
				float num3 = initialSpawnPathData.ClampPathOffset(num);
				float num4 = initialSpawnPathData.ClampPathOffset(num2);
				foreach (Team team2 in enumerable2)
				{
					if (team2 == base.Mission.PlayerTeam || team2 == base.Mission.PlayerEnemyTeam)
					{
						this._deploymentPlan.MakeDeploymentPlan(team2, num3, num4);
					}
					else
					{
						float num5 = 0f;
						TeamSideEnum teamSide = team2.TeamSide;
						for (int i = 0; i < 11; i++)
						{
							ShipAssignment shipAssignment = this._shipsLogic.GetShipAssignment(team2.TeamSide, i);
							if (shipAssignment.IsSet)
							{
								num5 = Math.Max(shipAssignment.MissionShipObject.DeploymentArea.y, num5);
							}
						}
						float pathOffsetFromDistance = Mission.GetPathOffsetFromDistance(1.5f * num5 + 20f, initialSpawnPath);
						num3 += pathOffsetFromDistance;
						this._deploymentPlan.MakeDeploymentPlan(team2, num3, num4);
					}
				}
			}
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0006A9B4 File Offset: 0x00068BB4
		private void UpdateSceneWindDirection()
		{
			Vec2 globalWindVelocity = Mission.Current.Scene.GetGlobalWindVelocity();
			if (globalWindVelocity.IsNonZero())
			{
				float northRotation = Mission.Current.Scene.GetNorthRotation();
				globalWindVelocity.RotateCCW(northRotation);
				Mission.Current.Scene.SetGlobalWindVelocity(ref globalWindVelocity);
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0006AA04 File Offset: 0x00068C04
		private void UpdateSceneWaterStrength()
		{
			float length = Mission.Current.Scene.GetGlobalWindVelocity().Length;
			float num = 30f;
			float num2 = 10f;
			Mission.Current.Scene.SetWaterStrength(length * num2 / num);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0006AA4C File Offset: 0x00068C4C
		private void AddTeamShipsToDeploymentPlan(Team team)
		{
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipsLogic.GetShipAssignment(team.TeamSide, i);
				if (shipAssignment.IsSet)
				{
					this._deploymentPlan.AddShip(team, shipAssignment.FormationIndex, shipAssignment.ShipOrigin);
				}
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0006AA99 File Offset: 0x00068C99
		public AgentState GetAgentState(Agent affectedAgent, float deathProbability, out bool usedSurgery)
		{
			if (!affectedAgent.IsInWater())
			{
				usedSurgery = false;
				return 0;
			}
			usedSurgery = true;
			if (affectedAgent.Character != null && affectedAgent.Character.IsHero)
			{
				return 3;
			}
			return 4;
		}

		// Token: 0x0400089C RID: 2204
		private NavalShipsLogic _shipsLogic;

		// Token: 0x0400089D RID: 2205
		private NavalMissionDeploymentPlanningLogic _deploymentPlan;

		// Token: 0x0400089E RID: 2206
		private readonly MBList<IShipOrigin> _playerTeamShips;

		// Token: 0x0400089F RID: 2207
		private readonly MBList<IShipOrigin> _playerAllyTeamShips;

		// Token: 0x040008A0 RID: 2208
		private readonly MBList<IShipOrigin> _enemyTeamShips;

		// Token: 0x040008A1 RID: 2209
		private readonly NavalShipDeploymentLimit _playerTeamShipDeploymentLimit;

		// Token: 0x040008A2 RID: 2210
		private readonly NavalShipDeploymentLimit _playerAllyTeamShipDeploymentLimit;

		// Token: 0x040008A3 RID: 2211
		private readonly NavalShipDeploymentLimit _enemyTeamShipDeploymentLimit;
	}
}
