using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000014 RID: 20
	[GameStateScreen(typeof(NavalCustomBattleState))]
	public class NavalCustomBattleScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x060000CE RID: 206 RVA: 0x000050CB File Offset: 0x000032CB
		public NavalCustomBattleScreen(NavalCustomBattleState customBattleState)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000050D3 File Offset: 0x000032D3
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000050D5 File Offset: 0x000032D5
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000050D7 File Offset: 0x000032D7
		void IGameStateListener.OnInitialize()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000050D9 File Offset: 0x000032D9
		void IGameStateListener.OnFinalize()
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000050DC File Offset: 0x000032DC
		protected override void OnInitialize()
		{
			base.OnInitialize();
			this._dataSource = new NavalCustomBattleVM();
			this._dataSource.SetStartInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			this._dataSource.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
			this._dataSource.SetResetInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Reset"));
			this._dataSource.SetRandomizeInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Randomize"));
			this._dataSource.SetCycleTierInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToNextTab"));
			NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this._dataSource.TroopTypeSelectionPopUp;
			if (troopTypeSelectionPopUp != null)
			{
				troopTypeSelectionPopUp.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			}
			this._gauntletLayer = new GauntletLayer("NavalCustomBattle", 1, true);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this.LoadMovie();
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, 7);
			this._dataSource.SetActiveState(true);
			base.AddLayer(this._gauntletLayer);
			InformationManager.HideAllMessages();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000523C File Offset: 0x0000343C
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (this._isFirstFrameCounter >= 0)
			{
				if (this._isFirstFrameCounter == 0)
				{
					LoadingWindow.DisableGlobalLoadingWindow();
				}
				this._isFirstFrameCounter--;
			}
			if (!this._gauntletLayer.IsFocusedOnInput())
			{
				NavalCustomBattleTroopTypeSelectionPopUpVM troopTypeSelectionPopUp = this._dataSource.TroopTypeSelectionPopUp;
				if (troopTypeSelectionPopUp != null && troopTypeSelectionPopUp.IsOpen)
				{
					if (this._gauntletLayer.Input.IsHotKeyReleased("Exit"))
					{
						UISoundsHelper.PlayUISound("event:/ui/default");
						this._dataSource.TroopTypeSelectionPopUp.ExecuteCancel();
						return;
					}
					if (this._gauntletLayer.Input.IsHotKeyReleased("Confirm"))
					{
						UISoundsHelper.PlayUISound("event:/ui/default");
						this._dataSource.TroopTypeSelectionPopUp.ExecuteDone();
						return;
					}
					if (this._gauntletLayer.Input.IsHotKeyReleased("Reset"))
					{
						UISoundsHelper.PlayUISound("event:/ui/default");
						this._dataSource.TroopTypeSelectionPopUp.ExecuteReset();
						return;
					}
				}
				else
				{
					NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp = this._dataSource.ShipSelectionPopUp;
					if (shipSelectionPopUp != null && shipSelectionPopUp.IsOpen)
					{
						if (this._gauntletLayer.Input.IsHotKeyReleased("Exit"))
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._dataSource.ShipSelectionPopUp.ExecuteClose();
							return;
						}
					}
					else
					{
						if (this._dataSource.FocusedShipItem != null && this._gauntletLayer.Input.IsHotKeyReleased("SwitchToNextTab"))
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._dataSource.FocusedShipItem.ExecuteCycleUpgradeTier();
						}
						if (this._gauntletLayer.Input.IsHotKeyReleased("Exit"))
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._dataSource.ExecuteBack();
							return;
						}
						if (this._gauntletLayer.Input.IsHotKeyReleased("Randomize"))
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._dataSource.ExecuteRandomize();
							return;
						}
						if (this._gauntletLayer.Input.IsHotKeyReleased("Confirm"))
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._dataSource.ExecuteStart();
						}
					}
				}
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000544B File Offset: 0x0000364B
		protected override void OnFinalize()
		{
			this.UnloadMovie();
			base.RemoveLayer(this._gauntletLayer);
			this._dataSource.OnFinalize();
			this._dataSource = null;
			this._gauntletLayer = null;
			base.OnFinalize();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000547E File Offset: 0x0000367E
		protected override void OnActivate()
		{
			this.LoadMovie();
			NavalCustomBattleVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.SetActiveState(true);
			}
			this._gauntletLayer.IsFocusLayer = true;
			ScreenManager.TrySetFocus(this._gauntletLayer);
			this._isFirstFrameCounter = 2;
			base.OnActivate();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000054BC File Offset: 0x000036BC
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this.UnloadMovie();
			NavalCustomBattleVM dataSource = this._dataSource;
			if (dataSource == null)
			{
				return;
			}
			dataSource.SetActiveState(false);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000054DB File Offset: 0x000036DB
		public override void UpdateLayout()
		{
			base.UpdateLayout();
			if (!this._isMovieLoaded)
			{
				NavalCustomBattleVM dataSource = this._dataSource;
				if (dataSource == null)
				{
					return;
				}
				dataSource.RefreshValues();
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000054FB File Offset: 0x000036FB
		private void LoadMovie()
		{
			if (!this._isMovieLoaded)
			{
				this._gauntletMovie = this._gauntletLayer.LoadMovie("NavalCustomBattleScreen", this._dataSource);
				this._isMovieLoaded = true;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005528 File Offset: 0x00003728
		private void UnloadMovie()
		{
			if (this._isMovieLoaded)
			{
				this._gauntletLayer.ReleaseMovie(this._gauntletMovie);
				this._gauntletMovie = null;
				this._isMovieLoaded = false;
				this._gauntletLayer.IsFocusLayer = false;
				ScreenManager.TryLoseFocus(this._gauntletLayer);
			}
		}

		// Token: 0x04000064 RID: 100
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000065 RID: 101
		private GauntletMovieIdentifier _gauntletMovie;

		// Token: 0x04000066 RID: 102
		private NavalCustomBattleVM _dataSource;

		// Token: 0x04000067 RID: 103
		private bool _isMovieLoaded;

		// Token: 0x04000068 RID: 104
		private int _isFirstFrameCounter;
	}
}
