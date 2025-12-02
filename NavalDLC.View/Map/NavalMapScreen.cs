using System;
using Helpers;
using NavalDLC.ViewModelCollection;
using SandBox.View.Map;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.View.Map
{
	// Token: 0x02000030 RID: 48
	[GameStateScreen(typeof(MapState))]
	public class NavalMapScreen : MapScreen
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00008E3D File Offset: 0x0000703D
		public NavalMapScreen(MapState mapState) : base(mapState)
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008E48 File Offset: 0x00007048
		protected override bool TickNavigationInput(float dt)
		{
			if (base.TickNavigationInput(dt))
			{
				return true;
			}
			if (base.SceneLayer.Input.IsGameKeyPressed(45) && base.NavigationHandler.GetElement("manage_fleet").Permission.IsAuthorized)
			{
				this.OpenManageFleet();
				return true;
			}
			return false;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008E9C File Offset: 0x0000709C
		private void OpenManageFleet()
		{
			if (Hero.MainHero != null && !Hero.MainHero.IsPrisoner && !Hero.MainHero.IsDead)
			{
				PortStateHelper.OpenAsManageFleet(new MBReadOnlyList<Ship>());
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008EC7 File Offset: 0x000070C7
		protected override SPScoreboardVM CreateSimulationScoreboardDatasource(BattleSimulation battleSimulation)
		{
			MapEvent mapEvent = battleSimulation.MapEvent;
			if (mapEvent != null && mapEvent.IsNavalMapEvent)
			{
				return new NavalScoreboardVM(battleSimulation);
			}
			return base.CreateSimulationScoreboardDatasource(battleSimulation);
		}
	}
}
