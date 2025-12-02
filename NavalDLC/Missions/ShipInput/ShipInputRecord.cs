using System;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x02000085 RID: 133
	public struct ShipInputRecord
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0003D76A File Offset: 0x0003B96A
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x0003D772 File Offset: 0x0003B972
		public RowerLateralInput RowerLateral { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0003D77B File Offset: 0x0003B97B
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x0003D783 File Offset: 0x0003B983
		public RowerLongitudinalInput RowerLongitudinal { get; private set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0003D78C File Offset: 0x0003B98C
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0003D794 File Offset: 0x0003B994
		public RowerLongitudinalInput RowerLongitudinalDoubleTap { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0003D79D File Offset: 0x0003B99D
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x0003D7A5 File Offset: 0x0003B9A5
		public float RudderLateral { get; private set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0003D7AE File Offset: 0x0003B9AE
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0003D7B6 File Offset: 0x0003B9B6
		public SailInput Sail { get; private set; }

		// Token: 0x06000907 RID: 2311 RVA: 0x0003D7BF File Offset: 0x0003B9BF
		public ShipInputRecord(RowerLateralInput rowerLateral, RowerLongitudinalInput rowerLongitudinal, RowerLongitudinalInput rowerLongitudinalDoubleTap, float rudderLateral, SailInput sail)
		{
			this.RowerLateral = rowerLateral;
			this.RowerLongitudinal = rowerLongitudinal;
			this.RowerLongitudinalDoubleTap = rowerLongitudinalDoubleTap;
			this.RudderLateral = rudderLateral;
			this.Sail = sail;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0003D7E6 File Offset: 0x0003B9E6
		public void SetRowerLateral(RowerLateralInput value)
		{
			this.RowerLateral = value;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0003D7EF File Offset: 0x0003B9EF
		public void SetRowerLongitudinal(RowerLongitudinalInput value)
		{
			this.RowerLongitudinal = value;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0003D7F8 File Offset: 0x0003B9F8
		public void SetRowerLongitudinalDoupleTap(RowerLongitudinalInput value)
		{
			this.RowerLongitudinalDoubleTap = value;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0003D801 File Offset: 0x0003BA01
		public void SetRudderLateral(float value)
		{
			this.RudderLateral = value;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0003D80A File Offset: 0x0003BA0A
		public void SetSail(SailInput value)
		{
			this.Sail = value;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0003D813 File Offset: 0x0003BA13
		public static ShipInputRecord None()
		{
			return new ShipInputRecord(RowerLateralInput.None, RowerLongitudinalInput.None, RowerLongitudinalInput.None, 0f, SailInput.Raised);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0003D823 File Offset: 0x0003BA23
		public static ShipInputRecord Stop()
		{
			return new ShipInputRecord(RowerLateralInput.Stop, RowerLongitudinalInput.Stop, RowerLongitudinalInput.Stop, 0f, SailInput.Raised);
		}
	}
}
