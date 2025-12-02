using System;

namespace NavalDLC.DWA
{
	// Token: 0x02000136 RID: 310
	public struct DWASimulatorParameters
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0008A50A File Offset: 0x0008870A
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x0008A512 File Offset: 0x00088712
		public int NumTimeSamples { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x0008A51B File Offset: 0x0008871B
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x0008A523 File Offset: 0x00088723
		public int SamplesPerSecond { get; private set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x0008A52C File Offset: 0x0008872C
		// (set) Token: 0x060013EA RID: 5098 RVA: 0x0008A534 File Offset: 0x00088734
		public int AgentsToProcessPerTick { get; private set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0008A53D File Offset: 0x0008873D
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x0008A545 File Offset: 0x00088745
		public int LinearAccelerationResolution { get; private set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0008A54E File Offset: 0x0008874E
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x0008A556 File Offset: 0x00088756
		public int AngularAccelerationResolution { get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0008A55F File Offset: 0x0008875F
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x0008A567 File Offset: 0x00088767
		public int MaxAgentNeighbors { get; private set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0008A570 File Offset: 0x00088770
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x0008A578 File Offset: 0x00088778
		public int MaxObstacleNeighbors { get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0008A581 File Offset: 0x00088781
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0008A589 File Offset: 0x00088789
		public bool IgnoreZeroAction { get; private set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0008A592 File Offset: 0x00088792
		public int NumLinearAccelerationSamples
		{
			get
			{
				return this._numLinearAccelerationSamples;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x0008A59A File Offset: 0x0008879A
		public int NumAngularAccelerationSamples
		{
			get
			{
				return this._numAngularAccelerationSamples;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0008A5A2 File Offset: 0x000887A2
		public int TotalNumAccelerationSamples
		{
			get
			{
				return this._totalNumAccelerationSamples;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x0008A5AA File Offset: 0x000887AA
		public float TimeHorizon
		{
			get
			{
				return (float)this.NumTimeSamples * this.DeltaTime;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0008A5BA File Offset: 0x000887BA
		public float DeltaTime
		{
			get
			{
				return 1f / (float)this.SamplesPerSecond;
			}
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0008A5CC File Offset: 0x000887CC
		private DWASimulatorParameters(int numTimeSamples, int samplesPerSecond, int agentsToProcessPerTick, int linearAccelerationResolution, int angularAccelerationResolution, bool ignoreZeroAction, int maxAgentNeighbors, int maxObstacleNeighbors, int numLinearAccelerationSamples, int numAngularAccelerationSamples, int totalNumAccelerationSamples, bool requiresUpdate)
		{
			this.NumTimeSamples = numTimeSamples;
			this.SamplesPerSecond = samplesPerSecond;
			this.AgentsToProcessPerTick = agentsToProcessPerTick;
			this.LinearAccelerationResolution = linearAccelerationResolution;
			this.AngularAccelerationResolution = angularAccelerationResolution;
			this.IgnoreZeroAction = ignoreZeroAction;
			this.MaxAgentNeighbors = maxAgentNeighbors;
			this.MaxObstacleNeighbors = maxObstacleNeighbors;
			this._numLinearAccelerationSamples = numLinearAccelerationSamples;
			this._numAngularAccelerationSamples = numAngularAccelerationSamples;
			this._totalNumAccelerationSamples = totalNumAccelerationSamples;
			this._requiresUpdate = requiresUpdate;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0008A636 File Offset: 0x00088836
		public bool CheckRequiresUpdate(bool reset)
		{
			bool requiresUpdate = this._requiresUpdate;
			if (reset)
			{
				this._requiresUpdate = false;
			}
			return requiresUpdate;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0008A648 File Offset: 0x00088848
		public void SetNumTimeSamples(int numTimeSamples)
		{
			if (this.NumTimeSamples != numTimeSamples)
			{
				this.NumTimeSamples = numTimeSamples;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0008A667 File Offset: 0x00088867
		public void SetSamplesPerSecond(int samplesPerSecond)
		{
			if (this.SamplesPerSecond != samplesPerSecond)
			{
				this.SamplesPerSecond = samplesPerSecond;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0008A680 File Offset: 0x00088880
		public void SetAgentsToProcessPerTick(int agentsToProcessPerTick)
		{
			if (this.AgentsToProcessPerTick != agentsToProcessPerTick)
			{
				this.AgentsToProcessPerTick = agentsToProcessPerTick;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0008A699 File Offset: 0x00088899
		public void SetLinearAccelerationResolution(int linearAccelerationResolution)
		{
			if (this.LinearAccelerationResolution != linearAccelerationResolution)
			{
				this.LinearAccelerationResolution = linearAccelerationResolution;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0008A6B8 File Offset: 0x000888B8
		public void SetAngularAccelerationResolution(int angularAccelerationResolution)
		{
			if (this.AngularAccelerationResolution != angularAccelerationResolution)
			{
				this.AngularAccelerationResolution = angularAccelerationResolution;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0008A6D7 File Offset: 0x000888D7
		public void SetIgnoreZeroAction(bool ignoreZeroAction)
		{
			if (this.IgnoreZeroAction != ignoreZeroAction)
			{
				this.IgnoreZeroAction = ignoreZeroAction;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0008A6F6 File Offset: 0x000888F6
		public void SetMaxAgentNeighbors(int maxAgentNeighbors)
		{
			if (this.MaxAgentNeighbors != maxAgentNeighbors)
			{
				this.MaxAgentNeighbors = maxAgentNeighbors;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0008A70F File Offset: 0x0008890F
		public void SetMaxObstacleNeighbors(int maxObstacleNeighbors)
		{
			if (this.MaxObstacleNeighbors != maxObstacleNeighbors)
			{
				this.MaxObstacleNeighbors = maxObstacleNeighbors;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0008A728 File Offset: 0x00088928
		public void CopyFrom(in DWASimulatorParameters otherParameters)
		{
			DWASimulatorParameters dwasimulatorParameters = otherParameters;
			this.SetNumTimeSamples(dwasimulatorParameters.NumTimeSamples);
			dwasimulatorParameters = otherParameters;
			this.SetSamplesPerSecond(dwasimulatorParameters.SamplesPerSecond);
			dwasimulatorParameters = otherParameters;
			this.SetAgentsToProcessPerTick(dwasimulatorParameters.AgentsToProcessPerTick);
			dwasimulatorParameters = otherParameters;
			this.SetLinearAccelerationResolution(dwasimulatorParameters.LinearAccelerationResolution);
			dwasimulatorParameters = otherParameters;
			this.SetAngularAccelerationResolution(dwasimulatorParameters.AngularAccelerationResolution);
			dwasimulatorParameters = otherParameters;
			this.SetIgnoreZeroAction(dwasimulatorParameters.IgnoreZeroAction);
			dwasimulatorParameters = otherParameters;
			this.SetMaxAgentNeighbors(dwasimulatorParameters.MaxAgentNeighbors);
			dwasimulatorParameters = otherParameters;
			this.SetMaxObstacleNeighbors(dwasimulatorParameters.MaxObstacleNeighbors);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0008A7D5 File Offset: 0x000889D5
		private void RecomputeDerivedParameters()
		{
			DWASimulatorParameters.ComputeDerivedParameters(this.LinearAccelerationResolution, this.AngularAccelerationResolution, this.IgnoreZeroAction, out this._numLinearAccelerationSamples, out this._numAngularAccelerationSamples, out this._totalNumAccelerationSamples);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0008A800 File Offset: 0x00088A00
		public static DWASimulatorParameters Create()
		{
			int numLinearAccelerationSamples;
			int numAngularAccelerationSamples;
			int totalNumAccelerationSamples;
			DWASimulatorParameters.ComputeDerivedParameters(3, 3, true, out numLinearAccelerationSamples, out numAngularAccelerationSamples, out totalNumAccelerationSamples);
			return new DWASimulatorParameters(12, 4, 1, 3, 3, true, 3, 3, numLinearAccelerationSamples, numAngularAccelerationSamples, totalNumAccelerationSamples, false);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0008A82D File Offset: 0x00088A2D
		public static void ComputeDerivedParameters(int linearAccelerationResolution, int angularAccelerationResolution, bool ignoreZeroAction, out int numLinearAccelerationSamples, out int numAngularAccelerationSamples, out int numTotalAccelerationSamples)
		{
			numLinearAccelerationSamples = 2 * linearAccelerationResolution + 1;
			numAngularAccelerationSamples = 2 * angularAccelerationResolution + 1;
			numTotalAccelerationSamples = numLinearAccelerationSamples * numAngularAccelerationSamples;
			if (ignoreZeroAction)
			{
				numTotalAccelerationSamples--;
			}
		}

		// Token: 0x04000A63 RID: 2659
		public const int DefaultMaxNumTimeSamples = 12;

		// Token: 0x04000A64 RID: 2660
		public const int DefaultSamplesPerSecond = 4;

		// Token: 0x04000A65 RID: 2661
		public const int DefaultAgentsToProcessPerTick = 1;

		// Token: 0x04000A66 RID: 2662
		public const int DefaultLinearAccelerationResolution = 3;

		// Token: 0x04000A67 RID: 2663
		public const int DefaultAngularAccelerationResolution = 3;

		// Token: 0x04000A68 RID: 2664
		public const bool DefaultIgnoreZeroAction = true;

		// Token: 0x04000A69 RID: 2665
		public const int DefaultMaxAgentNeighbors = 3;

		// Token: 0x04000A6A RID: 2666
		public const int DefaultMaxObstacleNeighbors = 3;

		// Token: 0x04000A73 RID: 2675
		private int _numLinearAccelerationSamples;

		// Token: 0x04000A74 RID: 2676
		private int _numAngularAccelerationSamples;

		// Token: 0x04000A75 RID: 2677
		private int _totalNumAccelerationSamples;

		// Token: 0x04000A76 RID: 2678
		private bool _requiresUpdate;
	}
}
