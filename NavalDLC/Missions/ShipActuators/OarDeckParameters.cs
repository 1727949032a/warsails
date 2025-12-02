using System;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x0200008E RID: 142
	public class OarDeckParameters
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x000422D2 File Offset: 0x000404D2
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x000422DA File Offset: 0x000404DA
		public float VerticalBaseAngle { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000422E3 File Offset: 0x000404E3
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000422EB File Offset: 0x000404EB
		public float LateralBaseAngle { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000422F4 File Offset: 0x000404F4
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x000422FC File Offset: 0x000404FC
		public float VerticalRotationAngle { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00042305 File Offset: 0x00040505
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0004230D File Offset: 0x0004050D
		public float LateralRotationAngle { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00042316 File Offset: 0x00040516
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0004231E File Offset: 0x0004051E
		public float OarLength { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00042327 File Offset: 0x00040527
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x0004232F File Offset: 0x0004052F
		public float RetractionRate { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00042338 File Offset: 0x00040538
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00042340 File Offset: 0x00040540
		public float RetractionOffset { get; private set; }

		// Token: 0x060009C6 RID: 2502 RVA: 0x00042349 File Offset: 0x00040549
		public OarDeckParameters(float verticalBaseAngle = 0.2617994f, float lateralBaseAngle = 0f, float verticalRotationAngle = 0.17453292f, float lateralRotationAngle = 0.30019665f, float oarLength = 4f, float retractionRate = 0.4f, float retractionOffset = 1f)
		{
			this.SetParameters(verticalBaseAngle, lateralBaseAngle, verticalRotationAngle, lateralRotationAngle, oarLength, retractionRate, retractionOffset);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00042362 File Offset: 0x00040562
		public OarDeckParameters()
		{
			this.SetParameters(0.2617994f, 0f, 0.17453292f, 0.30019665f, 4f, 0.4f, 1f);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00042393 File Offset: 0x00040593
		public void SetParameters(float verticalBaseAngle = 0.2617994f, float lateralBaseAngle = 0f, float verticalRotationAngle = 0.17453292f, float lateralRotationAngle = 0.30019665f, float oarLength = 4f, float retractionRate = 0.4f, float retractionOffset = 1f)
		{
			this.VerticalBaseAngle = verticalBaseAngle;
			this.LateralBaseAngle = lateralBaseAngle;
			this.VerticalRotationAngle = verticalRotationAngle;
			this.LateralRotationAngle = lateralRotationAngle;
			this.OarLength = oarLength;
			this.RetractionRate = retractionRate;
			this.RetractionOffset = retractionOffset;
		}

		// Token: 0x04000597 RID: 1431
		public const float DefaultVerticalBaseAngle = 0.2617994f;

		// Token: 0x04000598 RID: 1432
		public const float DefaultLateralBaseAngle = 0f;

		// Token: 0x04000599 RID: 1433
		public const float DefaultVerticalRotationAngle = 0.17453292f;

		// Token: 0x0400059A RID: 1434
		public const float DefaultLateralRotationAngle = 0.30019665f;

		// Token: 0x0400059B RID: 1435
		public const float DefaultOarLength = 4f;

		// Token: 0x0400059C RID: 1436
		public const float DefaultRetractionRate = 0.4f;

		// Token: 0x0400059D RID: 1437
		public const float DefaultRetractionOffset = 1f;
	}
}
