using System;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x0200000A RID: 10
	public class NavalTestVM : ViewModel
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00004DBA File Offset: 0x00002FBA
		[DataSourceProperty]
		public string NavalText
		{
			get
			{
				return "Text from NavalTestVM";
			}
		}
	}
}
