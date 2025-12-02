using System;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x0200008F RID: 143
	public class OarSidePhaseController
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x000423CA File Offset: 0x000405CA
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x000423D2 File Offset: 0x000405D2
		public float Phase { get; private set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x000423DB File Offset: 0x000405DB
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x000423E3 File Offset: 0x000405E3
		public float CycleArcSizeMult { get; private set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x000423EC File Offset: 0x000405EC
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x000423F4 File Offset: 0x000405F4
		public float LastSlowDownFactor { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000423FD File Offset: 0x000405FD
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x00042405 File Offset: 0x00040605
		public float VisualPhase { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0004240E File Offset: 0x0004060E
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00042416 File Offset: 0x00040616
		public float PhaseRate { get; private set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0004241F File Offset: 0x0004061F
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00042427 File Offset: 0x00040627
		public float VisualVerticalBaseAngleOffsetFromShipRoll { get; private set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00042430 File Offset: 0x00040630
		public OarSidePhaseController.OarSide Side { get; }

		// Token: 0x060009D6 RID: 2518 RVA: 0x00042438 File Offset: 0x00040638
		public OarSidePhaseController(MissionShip ownerShip, OarSidePhaseController.OarSide side)
		{
			this.Phase = 3.1415927f;
			this._lastPhase = 3.1415927f;
			this.VisualPhase = 3.1415927f;
			this.PhaseRate = 0f;
			this._ownerShip = ownerShip;
			this.Side = side;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00042485 File Offset: 0x00040685
		public void SetAverageOarDeckParameters(OarDeckParameters averageDeckParameters)
		{
			this._averageDeckParameters = averageDeckParameters;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00042490 File Offset: 0x00040690
		public ValueTuple<float, float> ComputeForceAndSlowDownFactor(float rowerNeededPhaseRate, float shipForwardSpeed, float syncPhase, float targetPhaseRate, float oarsmenForceMultiplier, float oarFrictionMultiplier, float maxTipSpeed)
		{
			float num = 0f;
			float num2 = 1f;
			if (rowerNeededPhaseRate != 0f)
			{
				Vec3 vec = MissionOar.ComputeBladeContactVelocityAux(this._averageDeckParameters, syncPhase, targetPhaseRate, 1f);
				if (vec.y <= 0f)
				{
					if (vec.y < -maxTipSpeed)
					{
						num2 = MathF.Abs(maxTipSpeed / vec.y);
						vec.y = -maxTipSpeed;
					}
					float num3 = vec.y * (float)MathF.Sign(rowerNeededPhaseRate);
					float num4 = num3 + shipForwardSpeed;
					if (num4 * rowerNeededPhaseRate <= 0f)
					{
						float num5 = MathF.Abs(MathF.Cos(syncPhase));
						float num6 = 1000f * oarsmenForceMultiplier;
						float num7 = 1.2f * oarFrictionMultiplier * 0.5f * NavalPhysics.GetWaterDensity() * (0.45f * num5);
						num = num7 * num4 * num4 * (float)MathF.Sign(rowerNeededPhaseRate);
						if (MathF.Abs(num) > num6)
						{
							float num8 = MathF.Sqrt(num6 / num7);
							float num9 = (float)MathF.Sign(num4) * num8 - shipForwardSpeed;
							if (num9 * num3 < 0f || MathF.Abs(num9) < 0.8f)
							{
								num9 = (float)MathF.Sign(num9) * 0.8f;
							}
							num2 *= MathF.Abs(num9 / num3);
							if (num2 > 1f)
							{
								num2 = 1f;
							}
							num = (float)MathF.Sign(num) * num6;
						}
					}
				}
			}
			this.LastSlowDownFactor = num2;
			return new ValueTuple<float, float>(num, num2);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000425E6 File Offset: 0x000407E6
		public void SetPhaseData(float phase, float phaseRate, float cycleArcSizeMult)
		{
			this.PhaseRate = phaseRate;
			this._lastPhase = this.Phase;
			this.Phase = phase;
			this.CycleArcSizeMult = cycleArcSizeMult;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0004260C File Offset: 0x0004080C
		public void OnTick(float dt)
		{
			float num;
			float num2;
			Mission.Current.Scene.GetInterpolationFactorForBodyWorldTransformSmoothing(ref num, ref num2);
			float num3 = MathF.Abs(this._lastPhase - this.Phase);
			float num4 = MathF.Abs(this._lastPhase - 6.2831855f - this.Phase);
			float num5 = MathF.Abs(this._lastPhase + 6.2831855f - this.Phase);
			if (num3 < num4)
			{
				if (num5 < num3)
				{
					this.VisualPhase = MathF.Lerp(this._lastPhase + 6.2831855f, this.Phase, num, 1E-05f);
				}
				else
				{
					this.VisualPhase = MathF.Lerp(this._lastPhase, this.Phase, num, 1E-05f);
				}
			}
			else if (num5 < num3)
			{
				this.VisualPhase = MathF.Lerp(this._lastPhase + 6.2831855f, this.Phase, num, 1E-05f);
			}
			else
			{
				this.VisualPhase = MathF.Lerp(this._lastPhase - 6.2831855f, this.Phase, num, 1E-05f);
			}
			this.VisualPhase = MBMath.WrapAngleSafe(this.VisualPhase);
			float num6 = 0f;
			if (this.PhaseRate != 0f)
			{
				num6 = -this._ownerShip.GameEntity.GetLocalFrame().rotation.GetEulerAngles().y;
				if (this.Side == OarSidePhaseController.OarSide.Left)
				{
					num6 = -num6;
				}
				if (num6 < 0f)
				{
					num6 = 0f;
				}
			}
			this.VisualVerticalBaseAngleOffsetFromShipRoll = MBMath.Lerp(this.VisualVerticalBaseAngleOffsetFromShipRoll, num6, dt * 3f, 1E-05f);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00042794 File Offset: 0x00040994
		public void Stop()
		{
			this.PhaseRate = 0f;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000427A4 File Offset: 0x000409A4
		public bool IsInRowingMotion()
		{
			return this.PhaseRate != 0f || (!MBMath.ApproximatelyEqualsTo(this.Phase, 3.1415927f, 1E-05f) && !MBMath.ApproximatelyEqualsTo(MBMath.WrapAngleSafe(this.Phase), 3.1415927f, 1E-05f)) || (!MBMath.ApproximatelyEqualsTo(this.VisualPhase, 3.1415927f, 1E-05f) && !MBMath.ApproximatelyEqualsTo(MBMath.WrapAngleSafe(this.VisualPhase), 3.1415927f, 1E-05f));
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0004282B File Offset: 0x00040A2B
		public float GetLastSubmergedHeightFactorForActuators()
		{
			return MathF.Clamp(this._ownerShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
		}

		// Token: 0x040005A5 RID: 1445
		public const float RaisedPhase = 3.1415927f;

		// Token: 0x040005A6 RID: 1446
		public const float LoweredPhase = 0f;

		// Token: 0x040005A7 RID: 1447
		private OarDeckParameters _averageDeckParameters;

		// Token: 0x040005A9 RID: 1449
		private float _lastPhase;

		// Token: 0x040005B0 RID: 1456
		private readonly MissionShip _ownerShip;

		// Token: 0x020001E2 RID: 482
		public enum OarSide
		{
			// Token: 0x04000D74 RID: 3444
			Left,
			// Token: 0x04000D75 RID: 3445
			Right
		}
	}
}
