using System;
using NavalDLC.View.Map.Navigation;
using NavalDLC.ViewModelCollection.Map.MapBar;
using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.GauntletUI.Map
{
	// Token: 0x0200001F RID: 31
	[OverrideView(typeof(MapBarView))]
	public class GauntletNavalMapBarView : GauntletMapBarView
	{
		// Token: 0x060000EC RID: 236 RVA: 0x0000966D File Offset: 0x0000786D
		protected override void CreateLayout()
		{
			this._mapBarGlobalLayer = new GauntletNavalMapBarGlobalLayer(base.MapScreen, new NavalMapNavigationHandler(), 8.5f);
			this._mapBarGlobalLayer.Initialize(new NavalMapBarVM());
			ScreenManager.AddGlobalLayer(this._mapBarGlobalLayer, true);
		}
	}
}
