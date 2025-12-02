using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200000E RID: 14
	public class PlankBridgeSteppedAgentManager : ScriptComponentBehavior
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00004E85 File Offset: 0x00003085
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00004E8D File Offset: 0x0000308D
		public Vec3 WeightedPosition { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004E96 File Offset: 0x00003096
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00004E9E File Offset: 0x0000309E
		public float TotalMass { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004EA7 File Offset: 0x000030A7
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004EAF File Offset: 0x000030AF
		public int AgentCount { get; private set; }

		// Token: 0x06000075 RID: 117 RVA: 0x00004EB8 File Offset: 0x000030B8
		public void SetNavmeshHolder(ShipAttachmentMachine.ShipBridgeNavmeshHolder navmeshHolder)
		{
			this._navmeshHolder = navmeshHolder;
			this._accumulatedCostDict = new Dictionary<int, float>();
			this._accumulatedCostDict.Add(this._navmeshHolder.GetFace1GroupIndex(), 0f);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004EE7 File Offset: 0x000030E7
		protected override void OnInit()
		{
			base.OnInit();
			this.WeightedPosition = Vec3.Zero;
			this.TotalMass = 0f;
			this.AgentCount = 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004F0C File Offset: 0x0000310C
		public void ClearAgentWeightAndPositionInformation()
		{
			this.WeightedPosition = Vec3.Zero;
			this.TotalMass = 0f;
			this.AgentCount = 0;
			ShipAttachmentMachine.ShipBridgeNavmeshHolder navmeshHolder = this._navmeshHolder;
			if (navmeshHolder == null)
			{
				return;
			}
			navmeshHolder.GameEntity.SetCostAdderForAttachedFaces(0f);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004F54 File Offset: 0x00003154
		public void AddAgentWeightAndPositionInformation(Agent agent)
		{
			float totalMass = agent.GetTotalMass();
			int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
			if (this._navmeshHolder != null && this._accumulatedCostDict.ContainsKey(currentNavigationFaceId))
			{
				Dictionary<int, float> accumulatedCostDict = this._accumulatedCostDict;
				int num = currentNavigationFaceId;
				accumulatedCostDict[num] += 7.5f;
				Mission.Current.SetNavigationFaceCostWithIdAroundPosition(currentNavigationFaceId, agent.Position, this._accumulatedCostDict[currentNavigationFaceId]);
			}
			Vec3 position = agent.Position;
			if (base.GameEntity.GetGlobalFrame().origin.DistanceSquared(position) < 25f)
			{
				this.WeightedPosition += totalMass * agent.Position;
				this.TotalMass += totalMass;
				int num = this.AgentCount;
				this.AgentCount = num + 1;
			}
		}

		// Token: 0x0400005C RID: 92
		private Dictionary<int, float> _accumulatedCostDict;

		// Token: 0x0400005D RID: 93
		private ShipAttachmentMachine.ShipBridgeNavmeshHolder _navmeshHolder;
	}
}
