using System;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000019 RID: 25
	public readonly struct PortActionInfo
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0000A0CB File Offset: 0x000082CB
		private PortActionInfo(bool isRelevant, bool isEnabled, int goldCost, TextObject actionName, TextObject tooltip = null)
		{
			this.IsRelevant = isRelevant;
			this.IsEnabled = isEnabled;
			this.GoldCost = goldCost;
			this.ActionName = actionName;
			this.Tooltip = (tooltip ?? TextObject.GetEmpty());
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000A0FB File Offset: 0x000082FB
		public static PortActionInfo CreateValid(bool isEnabled, int goldCost, TextObject name, TextObject tooltip)
		{
			return new PortActionInfo(true, isEnabled, goldCost, name, tooltip);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000A107 File Offset: 0x00008307
		public static PortActionInfo CreateInvalid(TextObject reason = null)
		{
			return new PortActionInfo(false, false, 0, TextObject.GetEmpty(), reason);
		}

		// Token: 0x040000A8 RID: 168
		public readonly bool IsRelevant;

		// Token: 0x040000A9 RID: 169
		public readonly bool IsEnabled;

		// Token: 0x040000AA RID: 170
		public readonly int GoldCost;

		// Token: 0x040000AB RID: 171
		public readonly TextObject ActionName;

		// Token: 0x040000AC RID: 172
		public readonly TextObject Tooltip;
	}
}
