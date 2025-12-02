using System;
using NavalDLC.ViewModelCollection.Kingdom;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.GauntletUI.KingdomManagement
{
	// Token: 0x02000021 RID: 33
	[GameStateScreen(typeof(KingdomState))]
	public class NavalGauntletKingdomScreen : GauntletKingdomScreen
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x000096FC File Offset: 0x000078FC
		public NavalGauntletKingdomScreen(KingdomState kingdomState) : base(kingdomState)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00009705 File Offset: 0x00007905
		protected override KingdomManagementVM CreateDataSource()
		{
			return new NavalKingdomManagementVM(new Action(base.CloseKingdomScreen), new Action(base.OpenArmyManagement), new Action<Army>(base.ShowArmyOnMap));
		}
	}
}
