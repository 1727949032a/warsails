using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CustomBattle
{
	// Token: 0x02000008 RID: 8
	public class NavalCustomGameManager : MBGameManager
	{
		// Token: 0x06000047 RID: 71 RVA: 0x0000339C File Offset: 0x0000159C
		protected override void DoLoadingForGameManager(GameManagerLoadingSteps gameManagerLoadingStep, out GameManagerLoadingSteps nextStep)
		{
			nextStep = -1;
			switch (gameManagerLoadingStep)
			{
			case 0:
				MBGameManager.LoadModuleData(false);
				MBGlobals.InitializeReferences();
				Game.CreateGame(new NavalCustomGame(), this).DoLoading();
				nextStep = 1;
				return;
			case 1:
			{
				bool flag = true;
				foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
				{
					flag = (flag && mbsubModuleBase.DoLoading(Game.Current));
				}
				nextStep = (flag ? 2 : 1);
				return;
			}
			case 2:
				MBGameManager.StartNewGame();
				nextStep = 3;
				return;
			case 3:
				nextStep = (Game.Current.DoLoading() ? 4 : 3);
				return;
			case 4:
				nextStep = 5;
				return;
			case 5:
				nextStep = -1;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003470 File Offset: 0x00001670
		public override void OnAfterCampaignStart(Game game)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003472 File Offset: 0x00001672
		public override void OnLoadFinished()
		{
			base.OnLoadFinished();
			Game.Current.GameStateManager.CleanAndPushState(Game.Current.GameStateManager.CreateState<NavalCustomBattleState>(), 0);
		}
	}
}
