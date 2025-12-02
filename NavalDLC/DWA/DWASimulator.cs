using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000135 RID: 309
	public class DWASimulator
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00089C24 File Offset: 0x00087E24
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x00089C2C File Offset: 0x00087E2C
		internal ref readonly DWASimulatorParameters Parameters
		{
			get
			{
				return ref this._parameters;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x00089C34 File Offset: 0x00087E34
		public int NumAgents
		{
			get
			{
				return this._agentsData.Count - this._removedAgentIndices.Count;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x00089C4D File Offset: 0x00087E4D
		public int NumObstacles
		{
			get
			{
				return this._obstaclesData.Count;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00089C5A File Offset: 0x00087E5A
		internal MBReadOnlyList<DWAAgent> AgentsIncludingRemoved
		{
			get
			{
				return this._agentsData;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x00089C62 File Offset: 0x00087E62
		internal MBReadOnlyList<DWAObstacleVertex> Obstacles
		{
			get
			{
				return this._obstaclesData;
			}
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00089C6C File Offset: 0x00087E6C
		public DWASimulator()
		{
			this._agentsData = new MBList<DWAAgent>();
			this._obstaclesData = new MBList<DWAObstacleVertex>();
			this._obstacleIndices = new MBList<int>();
			this._removedAgentIndices = new MBList<int>();
			DWASimulatorParameters dwasimulatorParameters = DWASimulatorParameters.Create();
			this.SetParameters(dwasimulatorParameters);
			this._kdTree = new DWAKdTree(this);
			this.RunSampleThreadsAuxParallelPredicate = new TWParallel.ParallelForAuxPredicate(this.RunSampleThreadsAuxParallel);
			this._parity = 0;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00089CE0 File Offset: 0x00087EE0
		public void SetParameters(in DWASimulatorParameters newParameters)
		{
			this._parameters.CopyFrom(newParameters);
			if (this._parameters.CheckRequiresUpdate(true))
			{
				this._agentsToProcessCount = 0;
				this._agentsToProcess = new DWAAgent[this._parameters.AgentsToProcessPerTick];
				this._currentAgentIndexToProcess = 0;
				this._processThreads = new DWAThread[this._parameters.TotalNumAccelerationSamples];
				for (int i = 0; i < this._processThreads.Length; i++)
				{
					this._processThreads[i] = new DWAThread(i);
				}
				foreach (DWAAgent dwaagent in this._agentsData)
				{
					if (dwaagent != null)
					{
						dwaagent.SetForecastStates(this._parameters.NumTimeSamples);
					}
				}
			}
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00089DB8 File Offset: 0x00087FB8
		public unsafe DWAAgentState GetAgentAgentNeighbor(int agentId, int neighborIndex)
		{
			return *this._agentsData[agentId].AgentNeighbors[neighborIndex].Value.State;
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00089DF0 File Offset: 0x00087FF0
		public IDWAObstacleVertex GetAgentObstacleNeighbor(int agentId, int neighborIndex)
		{
			return this._agentsData[agentId].ObstacleNeighbors[neighborIndex].Value;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00089E1C File Offset: 0x0008801C
		public unsafe DWAAgentState GetAgentState(int agentId)
		{
			return *this._agentsData[agentId].State;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00089E34 File Offset: 0x00088034
		public int GetAgentNumAgentNeighbors(int agentId)
		{
			return this._agentsData[agentId].AgentNeighbors.Count;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00089E4C File Offset: 0x0008804C
		public int GetAgentNumObstacleNeighbors(int agentId)
		{
			return this._agentsData[agentId].ObstacleNeighbors.Count;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00089E64 File Offset: 0x00088064
		public IDWAObstacleVertex GetObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId];
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00089E72 File Offset: 0x00088072
		public IDWAObstacleVertex GetNextObstacleOfObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId].Next;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00089E85 File Offset: 0x00088085
		public IDWAObstacleVertex GetPrevObstacleOfObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId].Previous;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x00089E98 File Offset: 0x00088098
		public int AddAgent(IDWAAgentDelegate agentDelegate)
		{
			int num;
			DWAAgent dwaagent;
			if (this._removedAgentIndices.Count > 0)
			{
				num = this._removedAgentIndices.Last<int>();
				this._removedAgentIndices.RemoveAt(this._removedAgentIndices.Count - 1);
				dwaagent = new DWAAgent(this, num, agentDelegate);
				this._agentsData[num] = dwaagent;
			}
			else
			{
				num = this._agentsData.Count;
				dwaagent = new DWAAgent(this, num, agentDelegate);
				this._agentsData.Add(dwaagent);
			}
			dwaagent.SetForecastStates(this._parameters.NumTimeSamples);
			dwaagent.Delegate.Initialize(num);
			return num;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00089F30 File Offset: 0x00088130
		public bool RemoveAgent(IDWAAgentDelegate agentDelegate)
		{
			for (int i = 0; i < this._agentsData.Count; i++)
			{
				if (this._agentsData[i] != null && this.AgentsIncludingRemoved[i].Delegate == agentDelegate)
				{
					this.RemoveAgent(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00089F7F File Offset: 0x0008817F
		public void RemoveAgent(int agentIndex)
		{
			this._agentsData[agentIndex] = null;
			this.InsertRemovedIndex(agentIndex);
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00089F98 File Offset: 0x00088198
		public int AddObstacle(MBList<Vec3> vertices)
		{
			if (vertices.Count < 2)
			{
				Debug.FailedAssert("Obstacle vertex count must be greater than one", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\DWACollision\\DWASimulator.cs", "AddObstacle", 329);
				return -1;
			}
			int count = this._obstaclesData.Count;
			for (int i = 0; i < vertices.Count; i++)
			{
				DWAObstacleVertex dwaobstacleVertex = new DWAObstacleVertex(this._obstaclesData.Count);
				dwaobstacleVertex.Point = vertices[i].AsVec2;
				dwaobstacleVertex.PointZ = vertices[i].z;
				if (i != 0)
				{
					dwaobstacleVertex.Previous = this._obstaclesData[this._obstaclesData.Count - 1];
					dwaobstacleVertex.Previous.Next = dwaobstacleVertex;
				}
				if (i == vertices.Count - 1)
				{
					dwaobstacleVertex.Next = this._obstaclesData[count];
					dwaobstacleVertex.Next.Previous = dwaobstacleVertex;
				}
				DWAObstacleVertex dwaobstacleVertex2 = dwaobstacleVertex;
				Vec2 vec = vertices[(i == vertices.Count - 1) ? 0 : (i + 1)].AsVec2 - vertices[i].AsVec2;
				dwaobstacleVertex2.Direction = vec.Normalized();
				if (vertices.Count == 2)
				{
					dwaobstacleVertex.IsConvex = true;
				}
				else
				{
					DWAObstacleVertex dwaobstacleVertex3 = dwaobstacleVertex;
					vec = vertices[(i == 0) ? (vertices.Count - 1) : (i - 1)].AsVec2;
					Vec2 asVec = vertices[i].AsVec2;
					Vec2 asVec2 = vertices[(i == vertices.Count - 1) ? 0 : (i + 1)].AsVec2;
					dwaobstacleVertex3.IsConvex = (MBMath.GetSignedDistanceOfPointToLineSegment(ref vec, ref asVec, ref asVec2) >= 0f);
				}
				this._obstaclesData.Add(dwaobstacleVertex);
			}
			this._obstacleIndices.Add(count);
			return count;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0008A154 File Offset: 0x00088354
		public void Clear()
		{
			this._agentsData.Clear();
			this._obstaclesData.Clear();
			this._obstacleIndices.Clear();
			this._kdTree = new DWAKdTree(this);
			this._removedAgentIndices.Clear();
			this._currentAgentIndexToProcess = 0;
			this._agentsToProcessCount = 0;
			for (int i = 0; i < this._agentsToProcess.Length; i++)
			{
				this._agentsToProcess[i] = null;
			}
			for (int j = 0; j < this._processThreads.Length; j++)
			{
				this._processThreads[j].Clear();
			}
			this._isInitialized = false;
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0008A1EC File Offset: 0x000883EC
		public void Tick(float dt)
		{
			if (this._isInitialized)
			{
				this._kdTree.BuildAgentTree();
				this.ComputeAndUpdateAgentsToProcess(this._parity, ref this._currentAgentIndexToProcess, out this._agentsToProcessCount);
				if (this._agentsToProcessCount > 0)
				{
					this.ComputeAndForecastNeighbors(this._parity);
					foreach (DWAAgent dwaagent in this._agentsToProcess)
					{
						if (dwaagent != null)
						{
							dwaagent.InitializeThreads(this._parameters, this._processThreads);
							dwaagent.ComputeTargetOcclusion();
							TWParallel.For(0, this._processThreads.Length, this.RunSampleThreadsAuxParallelPredicate, 16);
							int num;
							DWAThread dwathread;
							ValueTuple<float, float> valueTuple = dwaagent.SelectAction(this._processThreads, out num, out dwathread);
							float item = valueTuple.Item1;
							float item2 = valueTuple.Item2;
							dwaagent.Delegate.UpdateSelectedAction(item, item2);
						}
					}
				}
				this.ClearProcessThreads();
				this._parity += 1;
			}
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0008A2CA File Offset: 0x000884CA
		public bool QueryVisibility(Vec2 point1, Vec2 point2, float radius)
		{
			return this._kdTree.QueryVisibility(point1, point2, radius);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0008A2DC File Offset: 0x000884DC
		private void RunSampleThreadsAuxParallel(int startInclusive, int endExclusive)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				this._processThreads[i].Run();
			}
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0008A302 File Offset: 0x00088502
		internal void AddObstacleVertex(DWAObstacleVertex newObstacle)
		{
			this._obstaclesData.Add(newObstacle);
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0008A310 File Offset: 0x00088510
		internal void ComputeAgentNeighbors(DWAAgent agent, float rangeSq, ushort parity)
		{
			this._kdTree.ComputeAgentNeighbors(agent, rangeSq, parity);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x0008A320 File Offset: 0x00088520
		internal void ComputeObstacleNeighbors(DWAAgent agent, float rangeSq)
		{
			this._kdTree.ComputeObstacleNeighbors(agent, rangeSq);
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0008A32F File Offset: 0x0008852F
		internal void Initialize()
		{
			this._kdTree.BuildObstacleTree();
			this._isInitialized = true;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0008A344 File Offset: 0x00088544
		private void ComputeAndUpdateAgentsToProcess(ushort parity, ref int currentAgentIndexToProcess, out int agentsToProcessCount)
		{
			agentsToProcessCount = 0;
			if (this._agentsData.Count > 0)
			{
				int num = currentAgentIndexToProcess;
				do
				{
					DWAAgent dwaagent = this._agentsData[currentAgentIndexToProcess];
					if (dwaagent != null && dwaagent.Delegate.CanPlanTrajectory())
					{
						dwaagent.TryUpdateState(parity);
						if (!dwaagent.Delegate.HasArrivedAtTarget())
						{
							this._agentsToProcess[agentsToProcessCount] = dwaagent;
							agentsToProcessCount++;
						}
						else
						{
							dwaagent.Delegate.UpdateSelectedAction(0f, 0f);
						}
					}
					currentAgentIndexToProcess = (currentAgentIndexToProcess + 1) % this._agentsData.Count;
				}
				while (agentsToProcessCount < this._agentsToProcess.Length && currentAgentIndexToProcess != num);
			}
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0008A3E8 File Offset: 0x000885E8
		private void ComputeAndForecastNeighbors(ushort parity)
		{
			for (int i = 0; i < this._agentsToProcessCount; i++)
			{
				this._agentsToProcess[i].ComputeNeighbors(parity);
				foreach (KeyValuePair<float, DWAAgent> keyValuePair in this._agentsToProcess[i].AgentNeighbors)
				{
					DWAAgent value = keyValuePair.Value;
					if (!value.IsForecast)
					{
						value.ForecastTrajectory(this._parameters.DeltaTime, this._parameters.NumTimeSamples);
					}
				}
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x0008A488 File Offset: 0x00088688
		private void ClearProcessThreads()
		{
			for (int i = 0; i < this._processThreads.Length; i++)
			{
				this._processThreads[i].Clear();
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0008A4B8 File Offset: 0x000886B8
		private void InsertRemovedIndex(int removedIndex)
		{
			int num = this._removedAgentIndices.BinarySearch(removedIndex, Comparer<int>.Create((int a, int b) => b.CompareTo(a)));
			if (num < 0)
			{
				num = ~num;
			}
			this._removedAgentIndices.Insert(num, removedIndex);
		}

		// Token: 0x04000A55 RID: 2645
		internal const int MaxObstacleVertexCount = 32;

		// Token: 0x04000A56 RID: 2646
		private MBList<DWAAgent> _agentsData;

		// Token: 0x04000A57 RID: 2647
		private MBList<DWAObstacleVertex> _obstaclesData;

		// Token: 0x04000A58 RID: 2648
		private DWAKdTree _kdTree;

		// Token: 0x04000A59 RID: 2649
		private MBList<int> _obstacleIndices;

		// Token: 0x04000A5A RID: 2650
		private MBList<int> _removedAgentIndices;

		// Token: 0x04000A5B RID: 2651
		private bool _isInitialized;

		// Token: 0x04000A5C RID: 2652
		private int _currentAgentIndexToProcess;

		// Token: 0x04000A5D RID: 2653
		private DWAAgent[] _agentsToProcess;

		// Token: 0x04000A5E RID: 2654
		private int _agentsToProcessCount;

		// Token: 0x04000A5F RID: 2655
		private DWAThread[] _processThreads;

		// Token: 0x04000A60 RID: 2656
		private DWASimulatorParameters _parameters;

		// Token: 0x04000A61 RID: 2657
		private ushort _parity;

		// Token: 0x04000A62 RID: 2658
		private readonly TWParallel.ParallelForAuxPredicate RunSampleThreadsAuxParallelPredicate;
	}
}
