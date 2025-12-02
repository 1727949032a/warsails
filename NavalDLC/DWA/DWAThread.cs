using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000137 RID: 311
	public class DWAThread
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0008A852 File Offset: 0x00088A52
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x0008A85A File Offset: 0x00088A5A
		public int Index { get; private set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0008A863 File Offset: 0x00088A63
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x0008A86B File Offset: 0x00088A6B
		public float DV { get; private set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0008A874 File Offset: 0x00088A74
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x0008A87C File Offset: 0x00088A7C
		public float DOmega { get; private set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0008A885 File Offset: 0x00088A85
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0008A88D File Offset: 0x00088A8D
		public DWAAgent Owner { get; private set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0008A896 File Offset: 0x00088A96
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x0008A89E File Offset: 0x00088A9E
		public float DT { get; private set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0008A8A7 File Offset: 0x00088AA7
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x0008A8AF File Offset: 0x00088AAF
		public int TimeSamples { get; private set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x0008A8B8 File Offset: 0x00088AB8
		// (set) Token: 0x06001415 RID: 5141 RVA: 0x0008A8C0 File Offset: 0x00088AC0
		public float Cost { get; private set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x0008A8C9 File Offset: 0x00088AC9
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x0008A8D1 File Offset: 0x00088AD1
		public bool HasCollision { get; private set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0008A8DA File Offset: 0x00088ADA
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x0008A8E2 File Offset: 0x00088AE2
		public int CollisionSampleIndex { get; private set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0008A8EB File Offset: 0x00088AEB
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0008A8F3 File Offset: 0x00088AF3
		public DWAAgent CollidedAgent { get; private set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x0008A8FC File Offset: 0x00088AFC
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x0008A904 File Offset: 0x00088B04
		public DWAObstacleVertex CollidedObstacle { get; private set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x0008A90D File Offset: 0x00088B0D
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x0008A915 File Offset: 0x00088B15
		public bool IsFinished { get; private set; }

		// Token: 0x06001420 RID: 5152 RVA: 0x0008A920 File Offset: 0x00088B20
		public DWAThread(int index)
		{
			this.Index = index;
			this.Owner = null;
			this.DV = 0f;
			this.DOmega = 0f;
			this.DT = 0f;
			this.TimeSamples = 0;
			this.ClearAux();
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x0008A97C File Offset: 0x00088B7C
		public void Initialize(DWAAgent owner, float dV, float dOmega, float dt, int timeSamples)
		{
			this.Owner = owner;
			this.DV = dV;
			this.DOmega = dOmega;
			this.DT = dt;
			this.TimeSamples = timeSamples;
			this.ClearAux();
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0008A9A9 File Offset: 0x00088BA9
		internal void Clear()
		{
			this.Owner = null;
			this.DV = 0f;
			this.DOmega = 0f;
			this.DT = 0f;
			this.TimeSamples = 0;
			this.ClearAux();
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x0008A9E0 File Offset: 0x00088BE0
		public unsafe void Run()
		{
			DWAAgentState dwaagentState = *this.Owner.State;
			dwaagentState.LinearAcceleration = this.DV;
			dwaagentState.AngularAcceleration = this.DOmega;
			DWAAgentState dwaagentState2 = default(DWAAgentState);
			bool flag = false;
			DWAAgent dwaagent = null;
			DWAObstacleVertex dwaobstacleVertex = null;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < this.TimeSamples; i++)
			{
				this.Owner.IntegrateState(dwaagentState, this.DT, ref dwaagentState2);
				bool flag2;
				DWAAgent dwaagent2;
				DWAObstacleVertex dwaobstacleVertex2;
				float num5;
				float num6;
				float num7;
				this.Owner.EvaluateState(dwaagentState2, i, out flag2, out dwaagent2, out dwaobstacleVertex2, out num5, out num6, out num7, this._tempObstaclePoly);
				if (flag2)
				{
					num4 += this.DT;
					num3 = MathF.Max(num3, num7);
					if (!flag)
					{
						flag = true;
						dwaagent = dwaagent2;
						dwaobstacleVertex = dwaobstacleVertex2;
					}
				}
				num2 += num6;
				num += num5;
				dwaagentState = dwaagentState2;
			}
			float num8 = 0.5f;
			float num9 = 1.5f;
			float num10 = (float)this.TimeSamples * this.DT;
			float num11 = num3;
			DWAAgentState dwaagentState3 = *this.Owner.State;
			float num12 = MathF.Clamp(num11 / dwaagentState3.MaxExtent, 0f, 1f);
			float num13 = MathF.Clamp(num4 / num10, 0f, 1f);
			float num14 = num12 * num9;
			float num15 = num13 * num8;
			float num16 = (1f + num15 + num14 * num14) * num2;
			this.Cost = (num + num16) / (float)this.TimeSamples;
			this.HasCollision = flag;
			if (flag && dwaagent != null)
			{
				this.CollidedAgent = dwaagent;
			}
			if (flag && dwaobstacleVertex != null)
			{
				this.CollidedObstacle = dwaobstacleVertex;
			}
			this.IsFinished = true;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x0008AB7F File Offset: 0x00088D7F
		private void ClearAux()
		{
			this.IsFinished = false;
			this.Cost = 0f;
			this.HasCollision = false;
			this.CollisionSampleIndex = -1;
			this.CollidedAgent = null;
			this.CollidedObstacle = null;
		}

		// Token: 0x04000A83 RID: 2691
		private Vec2[] _tempObstaclePoly = new Vec2[32];
	}
}
