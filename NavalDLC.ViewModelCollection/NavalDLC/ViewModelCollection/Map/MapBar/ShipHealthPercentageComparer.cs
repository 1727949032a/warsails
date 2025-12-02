using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000032 RID: 50
	public class ShipHealthPercentageComparer : IComparer<Ship>
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x000126F4 File Offset: 0x000108F4
		public int Compare(Ship x, Ship y)
		{
			int num = MathF.Ceiling(y.GetHealthPercent()).CompareTo(MathF.Ceiling(x.GetHealthPercent()));
			if (num != 0)
			{
				return num;
			}
			return this.ResolveEquality(x, y);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001272D File Offset: 0x0001092D
		private int ResolveEquality(Ship x, Ship y)
		{
			return x.Name.ToString().CompareTo(y.Name.ToString());
		}
	}
}
