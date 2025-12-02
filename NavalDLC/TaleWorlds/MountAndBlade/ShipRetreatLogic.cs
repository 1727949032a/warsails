using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200000D RID: 13
	public class ShipRetreatLogic : MissionLogic
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00004B9C File Offset: 0x00002D9C
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._checkRetreatingTimer = new BasicMissionTimer();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalBattleEndLogic = base.Mission.GetMissionBehavior<NavalBattleEndLogic>();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004BED File Offset: 0x00002DED
		public override void OnDeploymentFinished()
		{
			this._checkRetreatingTimer.Reset();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004BFC File Offset: 0x00002DFC
		public override void OnMissionTick(float dt)
		{
			if (base.Mission.IsDeploymentFinished && this._checkRetreatingTimer.ElapsedTime > 5f)
			{
				using (List<MissionShip>.Enumerator enumerator = this._navalShipsLogic.AllShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MissionShip missionShip = enumerator.Current;
						if (missionShip.IsShipOrderActive && missionShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Retreat)
						{
							Vec2 asVec = missionShip.GlobalFrame.origin.AsVec2;
							float num = missionShip.Physics.PhysicsBoundingBoxWithChildrenSize.y / 2f + 0.5f;
							if (asVec.DistanceSquared(base.Mission.GetClosestBoundaryPosition(asVec)) < num * num || !base.Mission.IsPositionInsideBoundaries(asVec))
							{
								this._tempRetreatedShips.Add(missionShip);
							}
						}
					}
					goto IL_218;
				}
				IL_DC:
				MissionShip missionShip2 = this._tempRetreatedShips[this._tempRetreatedShips.Count - 1];
				this._tempRetreatedShips.RemoveAt(this._tempRetreatedShips.Count - 1);
				using (List<Agent>.Enumerator enumerator2 = this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip2).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Agent agent = enumerator2.Current;
						if (agent.GetComponent<AgentNavalComponent>().SteppedShip != missionShip2)
						{
							this._tempOffShipAgents.Add(agent);
						}
					}
					goto IL_1A4;
				}
				IL_163:
				Agent agent2 = this._tempOffShipAgents[this._tempOffShipAgents.Count - 1];
				this._tempOffShipAgents.RemoveAt(this._tempOffShipAgents.Count - 1);
				this._navalAgentsLogic.RemoveAgentFromShip(agent2, missionShip2);
				IL_1A4:
				if (this._tempOffShipAgents.Count > 0)
				{
					goto IL_163;
				}
				this._navalAgentsLogic.FillReservedTroopsOfShip(missionShip2, this._tempRoutedReservedTroops);
				while (this._tempRoutedReservedTroops.Count > 0)
				{
					IAgentOriginBase agentOriginBase = this._tempRoutedReservedTroops[this._tempRoutedReservedTroops.Count - 1];
					this._tempRoutedReservedTroops.RemoveAt(this._tempRoutedReservedTroops.Count - 1);
					agentOriginBase.SetRouted(true);
				}
				this._navalShipsLogic.RemoveShip(missionShip2);
				IL_218:
				if (this._tempRetreatedShips.Count > 0)
				{
					goto IL_DC;
				}
				this._checkRetreatingTimer.Reset();
			}
		}

		// Token: 0x04000051 RID: 81
		private const float RetreatCheckInterval = 5f;

		// Token: 0x04000052 RID: 82
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000053 RID: 83
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000054 RID: 84
		private NavalBattleEndLogic _navalBattleEndLogic;

		// Token: 0x04000055 RID: 85
		private BasicMissionTimer _checkRetreatingTimer;

		// Token: 0x04000056 RID: 86
		private MBList<MissionShip> _tempRetreatedShips = new MBList<MissionShip>();

		// Token: 0x04000057 RID: 87
		private MBList<Agent> _tempOffShipAgents = new MBList<Agent>();

		// Token: 0x04000058 RID: 88
		private MBList<IAgentOriginBase> _tempRoutedReservedTroops = new MBList<IAgentOriginBase>();
	}
}
