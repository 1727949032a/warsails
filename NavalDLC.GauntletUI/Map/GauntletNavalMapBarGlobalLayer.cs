using System;
using NavalDLC.View.Map.Navigation;
using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.InputSystem;

namespace NavalDLC.GauntletUI.Map
{
	// Token: 0x02000020 RID: 32
	public class GauntletNavalMapBarGlobalLayer : GauntletMapBarGlobalLayer
	{
		// Token: 0x060000EE RID: 238 RVA: 0x000096AE File Offset: 0x000078AE
		public GauntletNavalMapBarGlobalLayer(MapScreen mapScreen, INavigationHandler navigationHandler, float contextAlphaModifider) : base(mapScreen, navigationHandler, contextAlphaModifider)
		{
			this._manageFleetNavigationElement = (navigationHandler as NavalMapNavigationHandler).ManageFleetNavigationElement;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000096CA File Offset: 0x000078CA
		protected override bool HandlePanelSwitchingInput(InputContext inputContext)
		{
			if (base.HandlePanelSwitchingInput(inputContext))
			{
				return true;
			}
			if (inputContext.IsGameKeyReleased(45) && !this._manageFleetNavigationElement.IsActive)
			{
				this._manageFleetNavigationElement.OpenView();
				return true;
			}
			return false;
		}

		// Token: 0x04000076 RID: 118
		private readonly ManageFleetNavigationElement _manageFleetNavigationElement;
	}
}
