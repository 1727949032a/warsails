using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.DWA;
using NavalDLC.Missions.Objects;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CA RID: 202
	public class NavalTrajectoryPlanningLogic : MissionLogic
	{
		// Token: 0x06000F83 RID: 3971 RVA: 0x00071F40 File Offset: 0x00070140
		public override void OnBehaviorInitialize()
		{
			this._simulator = new DWASimulator();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this._navalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this._simulatorParameters = DWASimulatorParameters.Create();
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00071FA2 File Offset: 0x000701A2
		public override void OnDeploymentFinished()
		{
			this.Initialize();
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00071FAC File Offset: 0x000701AC
		public override void OnMissionStateFinalized()
		{
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this._navalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
			if (this._simulator.IsInitialized)
			{
				this._simulator.Clear();
			}
			this._simulator = null;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00072006 File Offset: 0x00070206
		public override void OnMissionTick(float dt)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this._simulator.Tick(dt);
			}
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00072021 File Offset: 0x00070221
		public void ForceReinitialize()
		{
			this.Initialize();
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00072029 File Offset: 0x00070229
		public void OnShipSpawned(MissionShip ship)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this.AddShipAux(ship);
			}
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0007203F File Offset: 0x0007023F
		public void OnShipRemoved(MissionShip ship)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this.RemoveShipAux(ship);
			}
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00072058 File Offset: 0x00070258
		private void Initialize()
		{
			this._simulator.SetParameters(this._simulatorParameters);
			if (this._simulator.IsInitialized)
			{
				this._simulator.Clear();
			}
			foreach (MissionShip ship in this._navalShipsLogic.AllShips)
			{
				this.AddShipAux(ship);
			}
			List<GameEntity> staticObstacles = base.Mission.Scene.FindEntitiesWithTag("naval_static_obstacle").ToList<GameEntity>();
			this.AddStaticObstacles(staticObstacles);
			this._simulator.Initialize();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00072108 File Offset: 0x00070308
		private void AddStaticObstacles(IReadOnlyList<GameEntity> staticObstacles)
		{
			if (staticObstacles.Count == 0)
			{
				return;
			}
			MBList<Vec3> mblist = new MBList<Vec3>();
			mblist.Add(Vec3.Zero);
			mblist.Add(Vec3.Zero);
			mblist.Add(Vec3.Zero);
			mblist.Add(Vec3.Zero);
			MBList<Vec3> mblist2 = mblist;
			MatrixFrame[] array = null;
			foreach (GameEntity gameEntity in staticObstacles)
			{
				Path pathWithName = Mission.Current.Scene.GetPathWithName(gameEntity.Name);
				if (pathWithName != null)
				{
					int numberOfPoints = pathWithName.NumberOfPoints;
					if (array == null || array.Length < numberOfPoints)
					{
						array = new MatrixFrame[numberOfPoints];
					}
					pathWithName.GetPoints(array);
					Vec2 vec = (array[1].origin - array[0].origin).AsVec2;
					if (vec.Normalize() < 1E-05f)
					{
						vec = Vec2.Zero;
					}
					Vec2 vec2 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(Vec2.Zero, false, vec, true, 1);
					Vec2 vec3 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(Vec2.Zero, false, vec, true, -1);
					for (int i = 0; i < numberOfPoints - 1; i++)
					{
						Vec3 origin = array[i].origin;
						Vec3 origin2 = array[i + 1].origin;
						Vec2 vec4 = Vec2.Zero;
						if (i + 2 < numberOfPoints)
						{
							vec4 = (array[i + 2].origin - array[i + 1].origin).AsVec2;
							if (vec4.Normalize() < 1E-05f)
							{
								vec4 = Vec2.Zero;
							}
						}
						bool hasPrev = vec.LengthSquared > 1E-05f;
						bool hasNext = vec4.LengthSquared > 1E-05f;
						Vec2 vec5 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(vec, hasPrev, vec4, hasNext, 1);
						Vec2 vec6 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(vec, hasPrev, vec4, hasNext, -1);
						Vec3 value = origin + vec2.ToVec3(0f);
						Vec3 value2 = origin + vec3.ToVec3(0f);
						Vec3 value3 = origin2 + vec5.ToVec3(0f);
						Vec3 value4 = origin2 + vec6.ToVec3(0f);
						mblist2[0] = value2;
						mblist2[1] = value;
						mblist2[2] = value3;
						mblist2[3] = value4;
						this._simulator.AddObstacle(mblist2);
						vec2 = vec5;
						vec3 = vec6;
						vec = vec4;
					}
				}
				else
				{
					IEnumerable<GameEntity> enumerable = from entity in gameEntity.GetChildren()
					orderby entity.Name
					select entity;
					MBList<Vec3> mblist3 = new MBList<Vec3>();
					foreach (GameEntity gameEntity2 in enumerable)
					{
						Vec3 origin3 = gameEntity2.GetGlobalFrame().origin;
						mblist3.Add(origin3);
					}
					MBSceneUtilities.RadialSortBoundary(ref mblist3);
					this._simulator.AddObstacle(mblist3);
				}
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00072434 File Offset: 0x00070634
		private void AddShipAux(MissionShip ship)
		{
			IDWAAgentDelegate agentDelegate = ship.CreateDWAAgent(this._simulator.Parameters);
			this._simulator.AddAgent(agentDelegate);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00072460 File Offset: 0x00070660
		private void RemoveShipAux(MissionShip ship)
		{
			this._simulator.RemoveAgent(ship.DWAAgentId);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0007247C File Offset: 0x0007067C
		[CompilerGenerated]
		internal static Vec2 <AddStaticObstacles>g__ComputeOffset|12_0(in Vec2 prevDir, bool hasPrev, in Vec2 nextDir, bool hasNext, int sideSign)
		{
			if (!hasPrev && !hasNext)
			{
				return Vec2.Zero;
			}
			Vec2 vec;
			if (hasPrev && !hasNext)
			{
				vec = prevDir;
				Vec2 vec2 = vec.RightVec() * (float)sideSign;
				if (vec2.LengthSquared > 1E-05f)
				{
					vec2 = vec2.Normalized();
				}
				return vec2 * 8f;
			}
			if (!hasPrev && hasNext)
			{
				vec = nextDir;
				Vec2 vec3 = vec.RightVec() * (float)sideSign;
				if (vec3.LengthSquared > 1E-05f)
				{
					vec3 = vec3.Normalized();
				}
				return vec3 * 8f;
			}
			vec = prevDir;
			Vec2 vec4 = vec.RightVec() * (float)sideSign;
			vec = nextDir;
			Vec2 vec5 = vec.RightVec() * (float)sideSign;
			bool flag = vec4.LengthSquared > 1E-05f;
			bool flag2 = vec5.LengthSquared > 1E-05f;
			if (!flag && !flag2)
			{
				return Vec2.Zero;
			}
			if (!flag)
			{
				vec5 = vec5.Normalized();
				return vec5 * 8f;
			}
			if (!flag2)
			{
				vec4 = vec4.Normalized();
				return vec4 * 8f;
			}
			Vec2 vec6 = vec4 + vec5;
			float lengthSquared = vec6.LengthSquared;
			if (lengthSquared <= 1E-05f)
			{
				return vec5.Normalized() * 8f;
			}
			vec6 /= MathF.Sqrt(lengthSquared);
			Vec2 vec7 = vec5.Normalized();
			float num = MathF.Abs(Vec2.DotProduct(vec6, vec7));
			if (num <= 1E-05f)
			{
				return vec7 * 8f;
			}
			float num2 = 8f / num;
			float num3 = 32f;
			if (num2 > num3)
			{
				num2 = num3;
			}
			else if (num2 < -num3)
			{
				num2 = -num3;
			}
			return vec6 * num2;
		}

		// Token: 0x04000907 RID: 2311
		public const string StaticObstacleTag = "naval_static_obstacle";

		// Token: 0x04000908 RID: 2312
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000909 RID: 2313
		private DWASimulator _simulator;

		// Token: 0x0400090A RID: 2314
		private DWASimulatorParameters _simulatorParameters;
	}
}
