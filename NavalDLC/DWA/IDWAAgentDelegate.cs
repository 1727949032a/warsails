using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000138 RID: 312
	public interface IDWAAgentDelegate
	{
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001425 RID: 5157
		ref readonly DWAAgentState State { get; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001426 RID: 5158
		float NeighborDistance { get; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001427 RID: 5159
		float MaxLinearSpeed { get; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001428 RID: 5160
		float MaxLinearAcceleration { get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001429 RID: 5161
		float MaxAngularSpeed { get; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600142A RID: 5162
		float MaxAngularAcceleration { get; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600142B RID: 5163
		bool AvoidAgentCollisions { get; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600142C RID: 5164
		bool AvoidObstacleCollisions { get; }

		// Token: 0x0600142D RID: 5165
		void Initialize(int id);

		// Token: 0x0600142E RID: 5166
		void SetParameters(in DWASimulatorParameters parameters);

		// Token: 0x0600142F RID: 5167
		float GetSafetyFactor();

		// Token: 0x06001430 RID: 5168
		bool CanPlanTrajectory();

		// Token: 0x06001431 RID: 5169
		bool HasArrivedAtTarget();

		// Token: 0x06001432 RID: 5170
		bool IsAgentEligibleNeighbor(int targetAgentId, IDWAAgentDelegate targetAgentDelegate);

		// Token: 0x06001433 RID: 5171
		bool IsObstacleSegmentEligibleNeighbor(IDWAObstacleVertex obstacle1, IDWAObstacleVertex obstacle2);

		// Token: 0x06001434 RID: 5172
		void OnStateUpdate();

		// Token: 0x06001435 RID: 5173
		void UpdateSelectedAction(float dV, float dOmega);

		// Token: 0x06001436 RID: 5174
		float GetGoalDirection(out Vec2 goalDir);

		// Token: 0x06001437 RID: 5175
		[return: TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		ValueTuple<float, float> GetSelectedAction();

		// Token: 0x06001438 RID: 5176
		void ComputeExternalAccelerationsOnState(float dt, in DWAAgentState state, out Vec2 extLinearAcc, out float extAngularAcc);

		// Token: 0x06001439 RID: 5177
		float ComputeGoalCost(int sampleIndex, in DWAAgentState atState, [TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})] ValueTuple<float, float> targetOcclusion);
	}
}
