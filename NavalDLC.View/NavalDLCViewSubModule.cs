using System;
using NavalDLC.HotKeyCategories;
using NavalDLC.View.Map;
using NavalDLC.View.Map.Managers;
using NavalDLC.View.Missions;
using NavalDLC.View.Overlay;
using NavalDLC.View.Permissions;
using NavalDLC.View.VisualOrders;
using SandBox;
using SandBox.View;
using SandBox.View.Map;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.View
{
	// Token: 0x02000007 RID: 7
	public class NavalDLCViewSubModule : MBSubModuleBase
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00003118 File Offset: 0x00001318
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			this.RegisterHotKeyContexts();
			this.RegisterTooltipTypes();
			this._shipVisualOrderProvider = new NavalShipVisualOrderProvider();
			this._troopVisualOrderProvider = new NavalTroopVisualOrderProvider();
			VisualOrderFactory.RegisterProvider(this._shipVisualOrderProvider);
			VisualOrderFactory.RegisterProvider(this._troopVisualOrderProvider);
			this._gameMenuOverlayProvider = new NavalGameMenuOverlayProvider();
			GameMenuOverlayFactory.RegisterProvider(this._gameMenuOverlayProvider);
			MissionNameMarkerFactory.DefaultContext.AddProvider<NavalMissionNameMarkerProvider>();
			Input.OnControllerTypeChanged = (Action<Input.ControllerTypes>)Delegate.Combine(Input.OnControllerTypeChanged, new Action<Input.ControllerTypes>(this.OnControllerTypeChanged));
			NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Combine(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(this.OnNativeOptionChanged));
			ScreenManager.OnPushScreen += new ScreenManager.OnPushScreenEvent(this.OnScreenPushed);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000031D4 File Offset: 0x000013D4
		public override void OnNewGameCreated(Game game, object initializerObject)
		{
			if (game.GameType is Campaign)
			{
				NavalDLCManager.Instance.NavalMapSceneWrapper = new NavalMapSceneWrapper();
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000031F2 File Offset: 0x000013F2
		public override void OnAfterGameLoaded(Game game)
		{
			if (game.GameType is Campaign)
			{
				NavalDLCManager.Instance.NavalMapSceneWrapper = new NavalMapSceneWrapper();
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003210 File Offset: 0x00001410
		public override void OnGameInitializationFinished(Game game)
		{
			base.OnGameInitializationFinished(game);
			NavalPermissionsSystem.OnInitialize();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000321E File Offset: 0x0000141E
		public override void OnGameEnd(Game game)
		{
			base.OnGameEnd(game);
			NavalPermissionsSystem.OnUnload();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000322C File Offset: 0x0000142C
		protected override void OnSubModuleUnloaded()
		{
			base.OnSubModuleUnloaded();
			this.UnregisterTooltipTypes();
			VisualOrderFactory.UnregisterProvider(this._shipVisualOrderProvider);
			VisualOrderFactory.UnregisterProvider(this._troopVisualOrderProvider);
			GameMenuOverlayFactory.UnregisterProvider(this._gameMenuOverlayProvider);
			Input.OnControllerTypeChanged = (Action<Input.ControllerTypes>)Delegate.Remove(Input.OnControllerTypeChanged, new Action<Input.ControllerTypes>(this.OnControllerTypeChanged));
			NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Remove(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(this.OnNativeOptionChanged));
			ScreenManager.OnPushScreen -= new ScreenManager.OnPushScreenEvent(this.OnScreenPushed);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000032B7 File Offset: 0x000014B7
		public override void OnSubModuleDeactivated()
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000032B9 File Offset: 0x000014B9
		public override void OnSubModuleActivated()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000032BC File Offset: 0x000014BC
		private void RegisterTooltipTypes()
		{
			InformationManager.RegisterTooltip<ShipUpgradePiece, PropertyBasedTooltipVM>(new Action<PropertyBasedTooltipVM, object[]>(NavalTooltipRefresherCollection.RefreshShipPieceTooltip), "PropertyBasedTooltip");
			InformationManager.RegisterTooltip<Figurehead, PropertyBasedTooltipVM>(new Action<PropertyBasedTooltipVM, object[]>(NavalTooltipRefresherCollection.RefreshFigureheadTooltip), "PropertyBasedTooltip");
			InformationManager.RegisterTooltip<AnchorPoint, PropertyBasedTooltipVM>(new Action<PropertyBasedTooltipVM, object[]>(NavalTooltipRefresherCollection.RefreshAnchorPointTooltip), "PropertyBasedTooltip");
			InformationManager.RegisterTooltip<Settlement, PropertyBasedTooltipVM>(new Action<PropertyBasedTooltipVM, object[]>(NavalTooltipRefresherCollection.RefreshSettlementTooltip), "PropertyBasedTooltip");
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003321 File Offset: 0x00001521
		private void UnregisterTooltipTypes()
		{
			InformationManager.UnregisterTooltip<ShipUpgradePiece>();
			InformationManager.UnregisterTooltip<Figurehead>();
			InformationManager.UnregisterTooltip<AnchorPoint>();
			InformationManager.UnregisterTooltip<Settlement>();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003337 File Offset: 0x00001537
		private void RegisterHotKeyContexts()
		{
			HotKeyManager.RegisterContext(new NavalShipControlsHotKeyCategory(), false, false);
			HotKeyManager.RegisterContext(new PortHotKeyCategory(), false, false);
			HotKeyManager.RegisterContext(new NavalCheatsHotKeyCategory(), false, false);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000335D File Offset: 0x0000155D
		private void OnControllerTypeChanged(Input.ControllerTypes newType)
		{
			this.RegisterHotKeyContexts();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003365 File Offset: 0x00001565
		private void OnNativeOptionChanged(NativeOptions.NativeOptionsType optionType)
		{
			if (optionType == 17)
			{
				this.RegisterHotKeyContexts();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003374 File Offset: 0x00001574
		private void OnScreenPushed(ScreenBase pushedScreen)
		{
			MapScreen mapScreen;
			if ((mapScreen = (pushedScreen as MapScreen)) != null)
			{
				mapScreen.AddMapView<NavalMapAnchorTrackerView>(Array.Empty<object>());
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003398 File Offset: 0x00001598
		public override void OnAfterGameInitializationFinished(Game game, object starterObject)
		{
			base.OnAfterGameInitializationFinished(game, starterObject);
			if (Campaign.Current != null && Campaign.Current.MapSceneWrapper != null)
			{
				VisualShipFactory.InitializeShipEntityCache(((MapScene)Campaign.Current.MapSceneWrapper).Scene);
				SandBoxViewSubModule.SandBoxViewVisualManager.AddEntityComponent<NavalMobilePartyVisualManager>();
				SandBoxViewSubModule.SandBoxViewVisualManager.AddEntityComponent<AnchorVisualManager>();
				SandBoxViewSubModule.SandBoxViewVisualManager.AddEntityComponent<StormVisualManager>();
			}
		}

		// Token: 0x04000014 RID: 20
		private NavalShipVisualOrderProvider _shipVisualOrderProvider;

		// Token: 0x04000015 RID: 21
		private NavalTroopVisualOrderProvider _troopVisualOrderProvider;

		// Token: 0x04000016 RID: 22
		private NavalGameMenuOverlayProvider _gameMenuOverlayProvider;
	}
}
