using System;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;

namespace NavalDLC.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000030 RID: 48
	public class NavalMapBarVM : MapBarVM
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0001242A File Offset: 0x0001062A
		protected override MapInfoVM CreateInfoVM()
		{
			return new NavalMapInfoVM();
		}
	}
}
