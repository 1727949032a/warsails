using System;
using NavalDLC.ViewModelCollection.ClanManagement;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.GauntletUI.Clan
{
	// Token: 0x02000022 RID: 34
	[GameStateScreen(typeof(ClanState))]
	public class NavalGauntletClanScreen : GauntletClanScreen
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00009730 File Offset: 0x00007930
		public NavalGauntletClanScreen(ClanState clanState) : base(clanState)
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00009739 File Offset: 0x00007939
		protected override ClanManagementVM CreateDataSource()
		{
			return new NavalClanManagementVM(new Action(base.CloseClanScreen), new Action<Hero>(base.ShowHeroOnMap), new Action<Hero>(base.OpenPartyScreenForNewClanParty), new Action(base.OpenBannerEditorWithPlayerClan));
		}
	}
}
