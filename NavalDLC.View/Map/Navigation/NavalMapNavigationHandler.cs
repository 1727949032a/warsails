using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.View.Map.Navigation;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.View.Map.Navigation
{
	// Token: 0x02000035 RID: 53
	public class NavalMapNavigationHandler : MapNavigationHandler
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000C74E File Offset: 0x0000A94E
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0000C756 File Offset: 0x0000A956
		public ManageFleetNavigationElement ManageFleetNavigationElement { get; private set; }

		// Token: 0x060001A0 RID: 416 RVA: 0x0000C75F File Offset: 0x0000A95F
		protected override INavigationElement[] OnCreateElements()
		{
			this.ManageFleetNavigationElement = new ManageFleetNavigationElement(this);
			List<INavigationElement> list = base.OnCreateElements().ToList<INavigationElement>();
			list.Insert(3, this.ManageFleetNavigationElement);
			return list.ToArray();
		}
	}
}
