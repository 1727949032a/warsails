using System;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001A RID: 26
	public readonly struct PortChangeInfo
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000A117 File Offset: 0x00008317
		public PortChangeInfo(float goldCost, string description)
		{
			this.GoldCost = goldCost;
			this.Description = description;
		}

		// Token: 0x040000AD RID: 173
		public readonly float GoldCost;

		// Token: 0x040000AE RID: 174
		public readonly string Description;
	}
}
