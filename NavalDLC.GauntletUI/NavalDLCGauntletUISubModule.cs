using System;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI
{
	// Token: 0x02000005 RID: 5
	public class NavalDLCGauntletUISubModule : MBSubModuleBase
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002067 File Offset: 0x00000267
		protected override void OnApplicationTick(float dt)
		{
			base.OnApplicationTick(dt);
			if (!this._initializedLoadingCategory)
			{
				this._fullBackgroundsCategory = UIResourceManager.LoadSpriteCategory("ui_naval_fullbackgrounds");
				LoadingWindow.InitializeWith<GauntletNavalLoadingWindowManager>();
				this._initializedLoadingCategory = true;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002094 File Offset: 0x00000294
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			GauntletGameVersionView.AddModuleVersionInfo("War Sails", NavalVersion.GetApplicationVersionBuildNumber());
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020AB File Offset: 0x000002AB
		protected override void OnSubModuleUnloaded()
		{
			base.OnSubModuleUnloaded();
			SpriteCategory fullBackgroundsCategory = this._fullBackgroundsCategory;
			if (fullBackgroundsCategory != null)
			{
				fullBackgroundsCategory.Unload();
			}
			GauntletGameVersionView.RemoveModuleVersionInfo("War Sails");
		}

		// Token: 0x04000001 RID: 1
		private bool _initializedLoadingCategory;

		// Token: 0x04000002 RID: 2
		private SpriteCategory _fullBackgroundsCategory;
	}
}
