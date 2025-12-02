using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000D1 RID: 209
	public class NavalDeploymentPlan
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x000746DB File Offset: 0x000728DB
		public int PlanCount
		{
			get
			{
				return this._planCount;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x000746E3 File Offset: 0x000728E3
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x000746EB File Offset: 0x000728EB
		public bool IsPlanMade { get; private set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x000746F4 File Offset: 0x000728F4
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x000746FC File Offset: 0x000728FC
		public float SpawnPathOffset { get; private set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x00074705 File Offset: 0x00072905
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0007470D File Offset: 0x0007290D
		public bool HasDeploymentBoundaries { get; private set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x00074718 File Offset: 0x00072918
		public int TroopCount
		{
			get
			{
				int num = 0;
				foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
				{
					num += navalFormationDeploymentPlan.PlannedTroopCount;
				}
				return num;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0007474A File Offset: 0x0007294A
		public MatrixFrame DeploymentFrame
		{
			get
			{
				this.UpdateDeploymentFrameZ();
				return this._deploymentFrame;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00074758 File Offset: 0x00072958
		public float DeploymentWidth
		{
			get
			{
				return this._deploymentWidth;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00074760 File Offset: 0x00072960
		public float DeploymentDepth
		{
			get
			{
				return this._deploymentDepth;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00074768 File Offset: 0x00072968
		public MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> DeploymentBoundaries
		{
			get
			{
				return this._deploymentBoundaries;
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00074770 File Offset: 0x00072970
		public static NavalDeploymentPlan CreatePlan(Mission mission, Team team)
		{
			return new NavalDeploymentPlan(mission, team, SpawnPathData.Invalid);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00074780 File Offset: 0x00072980
		private NavalDeploymentPlan(Mission mission, Team team, SpawnPathData spawnPathData)
		{
			this._mission = mission;
			this._planCount = 0;
			this.Team = team;
			this.SpawnPathData = spawnPathData;
			this._formationPlans = new NavalFormationDeploymentPlan[11];
			this._deploymentFrame = MatrixFrame.Identity;
			this._deploymentWidth = 0f;
			this._deploymentDepth = 0f;
			this._deploymentBoundaries = new MBList<ValueTuple<string, MBList<Vec2>>>();
			this._meanBoundaryPositions = new MBList<Vec2>();
			this.IsPlanMade = false;
			this.SpawnPathOffset = 0f;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				FormationClass fClass = i;
				this._formationPlans[i] = new NavalFormationDeploymentPlan(fClass, this._mission);
			}
			this.ClearAddedShips();
			this.ClearPlan();
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0007483C File Offset: 0x00072A3C
		public void ClearAddedShips()
		{
			NavalFormationDeploymentPlan[] formationPlans = this._formationPlans;
			for (int i = 0; i < formationPlans.Length; i++)
			{
				formationPlans[i].SetShipOrigin(null);
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00074868 File Offset: 0x00072A68
		public void ClearPlan()
		{
			NavalFormationDeploymentPlan[] formationPlans = this._formationPlans;
			for (int i = 0; i < formationPlans.Length; i++)
			{
				formationPlans[i].Clear();
			}
			this.IsPlanMade = false;
			this._deploymentBoundaries.Clear();
			this._meanBoundaryPositions.Clear();
			this.HasDeploymentBoundaries = false;
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x000748B8 File Offset: 0x00072AB8
		public void AddShip(FormationClass formationClass, IShipOrigin shipOrigin)
		{
			this._formationPlans[formationClass].SetShipOrigin(shipOrigin);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x000748D8 File Offset: 0x00072AD8
		public bool RemoveShip(FormationClass formationIndex)
		{
			NavalFormationDeploymentPlan navalFormationDeploymentPlan = this._formationPlans[formationIndex];
			if (navalFormationDeploymentPlan.ShipObject != null)
			{
				navalFormationDeploymentPlan.SetShipOrigin(null);
				return true;
			}
			return false;
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00074900 File Offset: 0x00072B00
		public void MakeDeploymentPlan(float spawnPathOffset, float targetOffset)
		{
			this.SpawnPathOffset = spawnPathOffset;
			this.PlanNavalBattleDeploymentFromSpawnPath(spawnPathOffset, targetOffset);
			this.PlanDeploymentZone();
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00074917 File Offset: 0x00072B17
		public NavalFormationDeploymentPlan GetFormationPlan(FormationClass fClass)
		{
			return this._formationPlans[fClass];
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00074924 File Offset: 0x00072B24
		public bool GetFormationDeploymentFrame(FormationClass fClass, out MatrixFrame frame)
		{
			NavalFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass);
			if (formationPlan.HasFrame())
			{
				frame = formationPlan.GetFrame();
				return true;
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0007495C File Offset: 0x00072B5C
		public bool IsPositionInsideDeploymentBoundaries(in Vec2 position)
		{
			bool result = false;
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (MBSceneUtilities.IsPointInsideBoundaries(ref position, item, 0.05f))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x000749C4 File Offset: 0x00072BC4
		public Vec2 GetClosestBoundaryPosition(in Vec2 position)
		{
			Vec2 result = position;
			float num = float.MaxValue;
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (item.Count > 2)
				{
					Vec2 vec;
					float num2 = MBSceneUtilities.FindClosestPointToBoundaries(ref position, item, ref vec);
					if (num2 < num)
					{
						num = num2;
						result = vec;
					}
				}
			}
			return result;
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00074A44 File Offset: 0x00072C44
		private void PlanNavalBattleDeploymentFromSpawnPath(float pathOffset, float targetOffset)
		{
			SpawnPathData initialSpawnPathData = this._mission.GetInitialSpawnPathData(this.Team.Side);
			this._isRiverScene = (this._mission.Scene.GetNavmeshFaceCountBetweenTwoIds(1, 1) > 0);
			Vec2 deployPosition;
			Vec2 deployDirection;
			initialSpawnPathData.GetSpawnPathFrameFacingTarget(pathOffset, targetOffset, this._isRiverScene, ref deployPosition, ref deployDirection, false, 0.2f);
			this.DeployShips(deployPosition, deployDirection);
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00074ABC File Offset: 0x00072CBC
		private void PlanDeploymentZone()
		{
			Vec3 vec = Vec3.Zero;
			Vec2 vec2 = Vec2.Zero;
			int num = 0;
			foreach (NavalFormationDeploymentPlan navalFormationDeploymentPlan in this._formationPlans)
			{
				if (navalFormationDeploymentPlan.HasFrame())
				{
					vec += navalFormationDeploymentPlan.GetPosition();
					vec2 += navalFormationDeploymentPlan.GetDirection();
					num++;
				}
			}
			vec /= (float)num;
			Vec3 vec3 = vec2.ToVec3(0f);
			vec3 = vec3.NormalizedCopy();
			Mat3 mat = Mat3.CreateMat3WithForward(ref vec3);
			this._deploymentFrame = new MatrixFrame(ref mat, ref vec);
			float num2 = 0f;
			float num3 = 0f;
			for (int j = 0; j < 10; j++)
			{
				FormationClass fClass = j;
				NavalFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass);
				if (formationPlan.HasFrame())
				{
					MatrixFrame frame = formationPlan.GetFrame();
					MatrixFrame matrixFrame = this._deploymentFrame.TransformToLocal(ref frame);
					num2 = Math.Max(matrixFrame.origin.y, num2);
					num3 = Math.Max(Math.Abs(matrixFrame.origin.x), num3);
				}
			}
			num2 += 50f;
			this._deploymentFrame.Advance(num2);
			this._deploymentBoundaries.Clear();
			this._meanBoundaryPositions.Clear();
			float val = 2f * num3;
			if (this._isRiverScene)
			{
				this._deploymentWidth = 200f;
			}
			else
			{
				this._deploymentWidth = Math.Max(val, 400f);
			}
			this._deploymentDepth = 150f;
			foreach (KeyValuePair<string, ICollection<Vec2>> keyValuePair in this._mission.Boundaries)
			{
				string key = keyValuePair.Key;
				ICollection<Vec2> value = keyValuePair.Value;
				MBList<Vec2> mblist = this.ComputeDeploymentBoundariesFromMissionBoundaries(value);
				this._deploymentBoundaries.Add(new ValueTuple<string, MBList<Vec2>>(key, mblist));
				Vec2 item;
				item..ctor(mblist.Average((Vec2 v) => v.x), mblist.Average((Vec2 v) => v.y));
				this._meanBoundaryPositions.Add(item);
			}
			this.UpdateDeploymentFrameZ();
			this.HasDeploymentBoundaries = true;
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00074D24 File Offset: 0x00072F24
		private void DeployShips(Vec2 deployPosition, Vec2 deployDirection)
		{
			List<ValueTuple<int, NavalFormationDeploymentPlan>> list = new List<ValueTuple<int, NavalFormationDeploymentPlan>>();
			for (int i = 0; i < this._formationPlans.Count<NavalFormationDeploymentPlan>(); i++)
			{
				NavalFormationDeploymentPlan navalFormationDeploymentPlan = this._formationPlans[i];
				if (navalFormationDeploymentPlan.HasShipObject)
				{
					int totalCrewCapacity = navalFormationDeploymentPlan.ShipOrigin.TotalCrewCapacity;
					list.Add(new ValueTuple<int, NavalFormationDeploymentPlan>(totalCrewCapacity, navalFormationDeploymentPlan));
				}
			}
			list.Sort(([TupleElementNames(new string[]
			{
				"crewCapacity",
				"plan"
			})] ValueTuple<int, NavalFormationDeploymentPlan> x, [TupleElementNames(new string[]
			{
				"crewCapacity",
				"plan"
			})] ValueTuple<int, NavalFormationDeploymentPlan> y) => y.Item1.CompareTo(x.Item1));
			float num = 0f;
			float num2 = 0f;
			Vec2 vec = deployDirection.LeftVec().Normalized();
			Vec2 vec2 = -vec;
			int j = 0;
			if (list.Count % 2 != 0)
			{
				NavalFormationDeploymentPlan item = list[j].Item2;
				item.SetFrame(deployPosition, deployDirection);
				float num3 = item.ShipObject.DeploymentArea.x / 2f;
				num += num3;
				num2 += num3;
				j++;
			}
			while (j < list.Count)
			{
				NavalFormationDeploymentPlan item2 = list[j].Item2;
				float num4 = item2.ShipObject.DeploymentArea.x / 2f;
				if (j % 2 == 0)
				{
					num2 += 20f + num4;
					Vec2 vec3 = deployPosition + vec2 * num2;
					item2.SetFrame(vec3, deployDirection);
					num2 += num4;
				}
				else
				{
					num += 20f + num4;
					Vec2 vec4 = deployPosition + vec * num;
					item2.SetFrame(vec4, deployDirection);
					num += num4;
				}
				j++;
			}
			list.Clear();
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00074EC0 File Offset: 0x000730C0
		private MBList<Vec2> ComputeDeploymentBoundariesFromMissionBoundaries(ICollection<Vec2> missionBoundaries)
		{
			MBList<Vec2> mblist = new MBList<Vec2>();
			if (missionBoundaries.Count > 2)
			{
				Vec2 asVec = this._deploymentFrame.origin.AsVec2;
				Vec2 vec = this._deploymentFrame.rotation.s.AsVec2.Normalized();
				Vec2 vec2 = this._deploymentFrame.rotation.f.AsVec2.Normalized();
				Vec2 vec3 = asVec - this._deploymentDepth / 2f * vec2;
				MBList<Vec2> mblist2 = new MBList<Vec2>();
				Vec2 vec4 = asVec - this._deploymentWidth / 2f * vec;
				mblist2.Add(vec4);
				Vec2 vec5 = vec4 - vec2 * this._deploymentDepth;
				mblist2.Add(vec5);
				Vec2 vec6 = vec5 + vec * this._deploymentWidth;
				mblist2.Add(vec6);
				Vec2 item = vec6 + vec2 * this._deploymentDepth;
				mblist2.Add(item);
				MBList<Vec2> mblist3 = Extensions.ToMBList<Vec2>(missionBoundaries);
				foreach (Vec2 vec7 in mblist2)
				{
					if (MBSceneUtilities.IsPointInsideBoundaries(ref vec7, mblist3, 0.05f))
					{
						this.AddDeploymentBoundaryPoint(mblist, vec7);
					}
					else
					{
						Vec2 vec8 = (vec3 - vec7).Normalized();
						Vec2 vec9 = (Vec2.DotProduct(vec8, vec) >= 0f) ? vec : (-vec);
						Vec2 point;
						if (MBMath.IntersectRayWithPolygon(vec7, vec9, mblist3, ref point))
						{
							this.AddDeploymentBoundaryPoint(mblist, point);
						}
						Vec2 vec10 = (Vec2.DotProduct(vec8, vec2) >= 0f) ? vec2 : (-vec2);
						Vec2 point2;
						if (MBMath.IntersectRayWithPolygon(vec7, vec10, mblist3, ref point2))
						{
							this.AddDeploymentBoundaryPoint(mblist, point2);
						}
					}
				}
				foreach (Vec2 point3 in mblist3)
				{
					if (MBSceneUtilities.IsPointInsideBoundaries(ref point3, mblist2, 0.05f))
					{
						this.AddDeploymentBoundaryPoint(mblist, point3);
					}
				}
				MBSceneUtilities.RadialSortBoundary(ref mblist);
				MBSceneUtilities.FindConvexHull(ref mblist);
			}
			return mblist;
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00075104 File Offset: 0x00073304
		private void AddDeploymentBoundaryPoint(MBList<Vec2> deploymentBoundaries, Vec2 point)
		{
			if (!deploymentBoundaries.Exists((Vec2 boundaryPoint) => boundaryPoint.Distance(point) <= 0.1f))
			{
				deploymentBoundaries.Add(point);
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00075140 File Offset: 0x00073340
		private Vec2 ClampRayToMissionBoundaries(MBList<Vec2> boundaries, Vec2 origin, Vec2 direction, float maxLength)
		{
			if (this._mission.IsPositionInsideBoundaries(origin))
			{
				Vec2 vec = origin + direction * maxLength;
				if (this._mission.IsPositionInsideBoundaries(vec))
				{
					return vec;
				}
			}
			Vec2 result;
			if (MBMath.IntersectRayWithPolygon(origin, direction, boundaries, ref result))
			{
				return result;
			}
			return origin;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00075189 File Offset: 0x00073389
		private void UpdateDeploymentFrameZ()
		{
			this._deploymentFrame.origin.z = this._mission.Scene.GetWaterLevelAtPosition(this._deploymentFrame.origin.AsVec2, true, false);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x000751BD File Offset: 0x000733BD
		internal Vec2 GetMeanBoundaryPosition(int boundaryIndex = 0)
		{
			return this._meanBoundaryPositions[boundaryIndex];
		}

		// Token: 0x0400092F RID: 2351
		public const float HorizontalShipGap = 20f;

		// Token: 0x04000930 RID: 2352
		public const float DeployZoneMinimumWidth = 400f;

		// Token: 0x04000931 RID: 2353
		public const float RiverSceneDeployZoneFixedWidth = 200f;

		// Token: 0x04000932 RID: 2354
		public const float DeployZoneForwardMargin = 50f;

		// Token: 0x04000933 RID: 2355
		public const float DeployZoneBackwardMargin = 100f;

		// Token: 0x04000934 RID: 2356
		public readonly Team Team;

		// Token: 0x04000935 RID: 2357
		public readonly SpawnPathData SpawnPathData;

		// Token: 0x04000939 RID: 2361
		private readonly Mission _mission;

		// Token: 0x0400093A RID: 2362
		private int _planCount;

		// Token: 0x0400093B RID: 2363
		private bool _isRiverScene;

		// Token: 0x0400093C RID: 2364
		private readonly NavalFormationDeploymentPlan[] _formationPlans;

		// Token: 0x0400093D RID: 2365
		private MatrixFrame _deploymentFrame;

		// Token: 0x0400093E RID: 2366
		private float _deploymentWidth;

		// Token: 0x0400093F RID: 2367
		private float _deploymentDepth;

		// Token: 0x04000940 RID: 2368
		private MBList<Vec2> _meanBoundaryPositions;

		// Token: 0x04000941 RID: 2369
		[TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		private readonly MBList<ValueTuple<string, MBList<Vec2>>> _deploymentBoundaries;
	}
}
