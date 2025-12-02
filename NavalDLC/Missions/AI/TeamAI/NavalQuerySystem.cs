using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000DC RID: 220
	public class NavalQuerySystem
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x000767E8 File Offset: 0x000749E8
		public Vec2 AverageShipPosition
		{
			get
			{
				return this._averageShipPosition.Value;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x000767F5 File Offset: 0x000749F5
		public Vec2 AverageEnemyShipPosition
		{
			get
			{
				return this._averageEnemyShipPosition.Value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x00076802 File Offset: 0x00074A02
		public MBReadOnlyList<Formation> FormationsInShipsInLeftToRightOrder
		{
			get
			{
				return Extensions.ToMBList<Formation>(this._formationsInShipsInLeftToRightOrder.Value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00076814 File Offset: 0x00074A14
		public MBReadOnlyList<MissionShip> EnemyShipsInLeftToRightOrder
		{
			get
			{
				return this._enemyShipsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00076821 File Offset: 0x00074A21
		public MBReadOnlyList<MissionShip> EnemyShipsWithFormationsInLeftToRightOrder
		{
			get
			{
				return this._enemyShipsWithFormationsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0007682E File Offset: 0x00074A2E
		public MBReadOnlyList<MissionShip> TeamShipsWithFormationsInLeftToRightOrder
		{
			get
			{
				return this._teamShipsWithFormationsInLeftToRightOrder.Value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0007683B File Offset: 0x00074A3B
		public float ClosestDistanceSquaredToEnemyShip
		{
			get
			{
				return this._closestDistanceSquaredToEnemyShip.Value;
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00076848 File Offset: 0x00074A48
		public NavalQuerySystem(Team team)
		{
			Mission mission = Mission.Current;
			this._team = team;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._averageShipPosition = new QueryData<Vec2>(delegate()
			{
				Vec2 vec;
				vec..ctor(0f, 0f);
				int num = 0;
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						MissionShip missionShip;
						this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out missionShip);
						vec += missionShip.GameEntity.GlobalPosition.AsVec2;
						num++;
					}
				}
				if (num <= 0)
				{
					return vec;
				}
				return vec / (float)num;
			}, 1f);
			this._averageEnemyShipPosition = new QueryData<Vec2>(delegate()
			{
				Vec2 vec;
				vec..ctor(0f, 0f);
				int num = 0;
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (this._team.IsEnemyOf(team2))
					{
						foreach (Formation formation in team2.FormationsIncludingEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								MissionShip missionShip;
								this._navalShipsLogic.GetShip(team2.TeamSide, formation.FormationIndex, out missionShip);
								vec += missionShip.GameEntity.GlobalPosition.AsVec2;
								num++;
							}
						}
					}
				}
				if (num <= 0)
				{
					return vec;
				}
				return vec / (float)num;
			}, 1f);
			this._formationsInShipsInLeftToRightOrder = new QueryData<MBReadOnlyList<Formation>>(delegate()
			{
				this._temporaryFormationPositionTupleContainer.Clear();
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					MissionShip missionShip;
					if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out missionShip))
					{
						this._temporaryFormationPositionTupleContainer.Add(new Tuple<Formation, Vec2>(formation, missionShip.GameEntity.GlobalPosition.AsVec2));
					}
				}
				return Extensions.ToMBList<Formation>(from fst in this._temporaryFormationPositionTupleContainer
				orderby (fst.Item2 - this.AverageShipPosition).DotProduct((this.AverageEnemyShipPosition - this.AverageShipPosition).LeftVec()) descending
				select fst.Item1);
			}, 5f);
			this._enemyShipsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (MBExtensions.IsOpponentOf(this._team.Side, team2.Side))
					{
						this._navalShipsLogic.FillTeamShips(team2.TeamSide, this._temporaryMissionShipContainer);
					}
				}
				return Extensions.ToMBList<MissionShip>(from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageEnemyShipPosition).DotProduct((this.AverageShipPosition - this.AverageEnemyShipPosition).LeftVec()) descending
				select sl);
			}, 5f);
			this._enemyShipsWithFormationsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Team team2 in Mission.Current.Teams)
				{
					if (MBExtensions.IsOpponentOf(this._team.Side, team2.Side))
					{
						foreach (Formation formation in team2.FormationsIncludingEmpty)
						{
							MissionShip item;
							if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(team2.TeamSide, formation.FormationIndex, out item))
							{
								this._temporaryMissionShipContainer.Add(item);
							}
						}
					}
				}
				return Extensions.ToMBList<MissionShip>(from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageEnemyShipPosition).DotProduct((this.AverageShipPosition - this.AverageEnemyShipPosition).LeftVec()) descending
				select sl);
			}, 5f);
			this._teamShipsWithFormationsInLeftToRightOrder = new QueryData<MBReadOnlyList<MissionShip>>(delegate()
			{
				this._temporaryMissionShipContainer.Clear();
				foreach (Formation formation in this._team.FormationsIncludingEmpty)
				{
					MissionShip item;
					if (formation.CountOfUnits > 0 && this._navalShipsLogic.GetShip(this._team.TeamSide, formation.FormationIndex, out item))
					{
						this._temporaryMissionShipContainer.Add(item);
					}
				}
				return Extensions.ToMBList<MissionShip>(from sl in this._temporaryMissionShipContainer
				orderby (sl.GameEntity.GlobalPosition.AsVec2 - this.AverageShipPosition).DotProduct((this.AverageShipPosition - this.AverageShipPosition).LeftVec()) descending
				select sl);
			}, 5f);
			this._shipInCriticalZoneDictionary = new QueryData<Dictionary<ValueTuple<MissionShip, MissionShip>, bool>>(delegate()
			{
				MBReadOnlyList<MissionShip> allShips = this._navalShipsLogic.AllShips;
				foreach (MissionShip missionShip in allShips)
				{
					foreach (MissionShip missionShip2 in missionShip.GetConnectedShips())
					{
						ValueTuple<MissionShip, MissionShip> key = (missionShip.GetHashCode() < missionShip2.GetHashCode()) ? new ValueTuple<MissionShip, MissionShip>(missionShip, missionShip2) : new ValueTuple<MissionShip, MissionShip>(missionShip2, missionShip);
						if (missionShip.IsShipInCriticalZoneBetween(missionShip2, allShips))
						{
							this._shipsInCriticalZoneContainer[key] = true;
						}
						else
						{
							this._shipsInCriticalZoneContainer[key] = false;
						}
					}
				}
				return this._shipsInCriticalZoneContainer;
			}, 5f);
			this._closestDistanceSquaredToEnemyShip = new QueryData<float>(delegate()
			{
				float num = float.MaxValue;
				foreach (Formation formation in this.FormationsInShipsInLeftToRightOrder)
				{
					if (formation.CountOfUnits > 0 && formation.CachedClosestEnemyFormationDistanceSquared < num)
					{
						num = formation.CachedClosestEnemyFormationDistanceSquared;
					}
				}
				return num;
			}, 1f);
			this.InitializeTelemetryScopeNames();
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0007697F File Offset: 0x00074B7F
		public void ForceExpireSameSideShipLists()
		{
			this._teamShipsWithFormationsInLeftToRightOrder.Expire();
			this._formationsInShipsInLeftToRightOrder.Expire();
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00076998 File Offset: 0x00074B98
		public void ForceExpireAll()
		{
			this._averageShipPosition.Expire();
			this._averageEnemyShipPosition.Expire();
			this._formationsInShipsInLeftToRightOrder.Expire();
			this._enemyShipsInLeftToRightOrder.Expire();
			this._enemyShipsWithFormationsInLeftToRightOrder.Expire();
			this._teamShipsWithFormationsInLeftToRightOrder.Expire();
			this._shipInCriticalZoneDictionary.Expire();
			this._closestDistanceSquaredToEnemyShip.Expire();
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00076A00 File Offset: 0x00074C00
		public bool IsAnyShipInCriticalZoneBetween(MissionShip ship1, MissionShip ship2)
		{
			if (this._shipInCriticalZoneDictionary == null || this._shipInCriticalZoneDictionary.Value == null)
			{
				return false;
			}
			Dictionary<ValueTuple<MissionShip, MissionShip>, bool> value = this._shipInCriticalZoneDictionary.Value;
			ValueTuple<MissionShip, MissionShip> key = (ship1.GetHashCode() < ship2.GetHashCode()) ? new ValueTuple<MissionShip, MissionShip>(ship1, ship2) : new ValueTuple<MissionShip, MissionShip>(ship2, ship1);
			bool flag;
			return value.TryGetValue(key, out flag) && flag;
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x00076A58 File Offset: 0x00074C58
		private void InitializeTelemetryScopeNames()
		{
		}

		// Token: 0x04000952 RID: 2386
		private readonly MBList<Tuple<Formation, Vec2>> _temporaryFormationPositionTupleContainer = new MBList<Tuple<Formation, Vec2>>();

		// Token: 0x04000953 RID: 2387
		private readonly MBList<MissionShip> _temporaryMissionShipContainer = new MBList<MissionShip>();

		// Token: 0x04000954 RID: 2388
		private readonly Dictionary<ValueTuple<MissionShip, MissionShip>, bool> _shipsInCriticalZoneContainer = new Dictionary<ValueTuple<MissionShip, MissionShip>, bool>();

		// Token: 0x04000955 RID: 2389
		private readonly QueryData<Vec2> _averageShipPosition;

		// Token: 0x04000956 RID: 2390
		private readonly QueryData<Vec2> _averageEnemyShipPosition;

		// Token: 0x04000957 RID: 2391
		private readonly QueryData<MBReadOnlyList<Formation>> _formationsInShipsInLeftToRightOrder;

		// Token: 0x04000958 RID: 2392
		private readonly QueryData<MBReadOnlyList<MissionShip>> _enemyShipsInLeftToRightOrder;

		// Token: 0x04000959 RID: 2393
		private readonly QueryData<MBReadOnlyList<MissionShip>> _enemyShipsWithFormationsInLeftToRightOrder;

		// Token: 0x0400095A RID: 2394
		private readonly QueryData<MBReadOnlyList<MissionShip>> _teamShipsWithFormationsInLeftToRightOrder;

		// Token: 0x0400095B RID: 2395
		private readonly QueryData<Dictionary<ValueTuple<MissionShip, MissionShip>, bool>> _shipInCriticalZoneDictionary;

		// Token: 0x0400095C RID: 2396
		private readonly QueryData<float> _closestDistanceSquaredToEnemyShip;

		// Token: 0x0400095D RID: 2397
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400095E RID: 2398
		private Team _team;
	}
}
