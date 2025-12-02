using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.HotKeyCategories;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000D RID: 13
	public class PortVM : ViewModel
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000051E0 File Offset: 0x000033E0
		public MBReadOnlyList<ShipItemVM> AllShips
		{
			get
			{
				return this._allShips;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000051E8 File Offset: 0x000033E8
		public PortVM(PortScreenHandler portScreenHandler, PortScreenModes portScreenMode, Action<Ship> onShipSelected, Action onRostersRefreshed, Action<ShipItemVM> refreshShipVisual, Action onUpgradeSlotSelected)
		{
			this._portScreenHandler = portScreenHandler;
			this._portScreenMode = portScreenMode;
			this._onShipSelected = onShipSelected;
			this._onRostersRefreshed = onRostersRefreshed;
			this._refreshShipVisual = refreshShipVisual;
			this._onUpgradeSlotSelected = onUpgradeSlotSelected;
			ShipItemVM.OnSelected += this.OnShipSelected;
			ShipItemVM.OnRenamed += this.OnShipRenamed;
			ShipItemVM.OnNameReset += this.OnShipNameReset;
			ShipUpgradePieceBaseVM.OnInspected += this.OnShipPieceInspected;
			ShipUpgradeSlotBaseVM.OnShipPieceSelected += this.OnShipPieceSelected;
			ShipUpgradeContainerVM.OnSlotSelected = (ShipUpgradeContainerVM.ShipSlotSelectedDelegate)Delegate.Combine(ShipUpgradeContainerVM.OnSlotSelected, new ShipUpgradeContainerVM.ShipSlotSelectedDelegate(this.OnUpgradeSlotSelected));
			ShipFigureheadSlotVM.GetCurrentFigurehead += this.GetCurrentFigurehead;
			ShipFigureheadSlotVM.GetShipOfFigurehead += this.GetShipOfFigurehead;
			ShipUpgradePieceVM.GetUpgradePrice += this.GetUpgradePrice;
			this._allShips = new MBList<ShipItemVM>();
			for (int i = 0; i < this._portScreenHandler.LeftShips.Count; i++)
			{
				this._allShips.Add(new ShipItemVM(this._portScreenHandler.LeftShips[i]));
			}
			for (int j = 0; j < this._portScreenHandler.RightShips.Count; j++)
			{
				this._allShips.Add(new ShipItemVM(this._portScreenHandler.RightShips[j]));
			}
			for (int k = 0; k < this._allShips.Count; k++)
			{
				this._allShips[k].RefreshProperties(this._portScreenHandler);
			}
			this._cachedChanges = new List<PortChangeInfo>();
			this.CanConfirmHint = new HintViewModel();
			this.GoldCostHint = new BasicTooltipViewModel(() => this.GetGoldCostTooltip());
			this.LeftRoster = new ShipRosterVM(new Action(this.OnLeftRosterSelected));
			this.RightRoster = new ShipRosterVM(new Action(this.OnRightRosterSelected));
			this.BuyAction = new PortActionVM(new Action(this.ExecuteBuy));
			this.SellAction = new PortActionVM(new Action(this.ExecuteSell));
			this.RepairAction = new PortActionVM(new Action(this.ExecuteRepair));
			this.RepairAllAction = new PortActionVM(new Action(this.ExecuteRepairAll));
			this.SendToClanAction = new PortActionVM(new Action(this.ExecuteSendToClan));
			this.GamepadCameraControlKeys = new MBBindingList<InputKeyItemVM>();
			this.KeyboardMoveCameraInputKeys = new MBBindingList<InputKeyItemVM>();
			this.RefreshRosters();
			this.RefreshActionAvailabilities();
			this.RefreshValues();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005480 File Offset: 0x00003680
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CancelText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			this.ConfirmText = new TextObject("{=5Unqsx3N}Confirm", null).ToString();
			this.LeftRoster.RefreshValues();
			this.RightRoster.RefreshValues();
			this.KeyboardMoveCameraText = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_MovementAxisX").ToString();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.RefreshValues();
			}
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.RefreshValues();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.RefreshValues();
			}
			foreach (InputKeyItemVM inputKeyItemVM in this.GamepadCameraControlKeys)
			{
				inputKeyItemVM.RefreshValues();
			}
			foreach (InputKeyItemVM inputKeyItemVM2 in this.KeyboardMoveCameraInputKeys)
			{
				inputKeyItemVM2.RefreshValues();
			}
			InputKeyItemVM keyboardRotateCameraInputKey = this.KeyboardRotateCameraInputKey;
			if (keyboardRotateCameraInputKey != null)
			{
				keyboardRotateCameraInputKey.RefreshValues();
			}
			this.UpdateTotalGoldCost();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000055C4 File Offset: 0x000037C4
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.LeftRoster.OnFinalize();
			this.RightRoster.OnFinalize();
			ShipItemVM.OnSelected -= this.OnShipSelected;
			ShipItemVM.OnRenamed -= this.OnShipRenamed;
			ShipItemVM.OnNameReset -= this.OnShipNameReset;
			ShipUpgradePieceBaseVM.OnInspected -= this.OnShipPieceInspected;
			ShipUpgradeSlotBaseVM.OnShipPieceSelected -= this.OnShipPieceSelected;
			ShipUpgradeContainerVM.OnSlotSelected = (ShipUpgradeContainerVM.ShipSlotSelectedDelegate)Delegate.Remove(ShipUpgradeContainerVM.OnSlotSelected, new ShipUpgradeContainerVM.ShipSlotSelectedDelegate(this.OnUpgradeSlotSelected));
			ShipFigureheadSlotVM.GetCurrentFigurehead -= this.GetCurrentFigurehead;
			ShipFigureheadSlotVM.GetShipOfFigurehead -= this.GetShipOfFigurehead;
			ShipUpgradePieceVM.GetUpgradePrice -= this.GetUpgradePrice;
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.OnFinalize();
			}
			foreach (InputKeyItemVM inputKeyItemVM in this.GamepadCameraControlKeys)
			{
				inputKeyItemVM.OnFinalize();
			}
			foreach (InputKeyItemVM inputKeyItemVM2 in this.KeyboardMoveCameraInputKeys)
			{
				inputKeyItemVM2.OnFinalize();
			}
			InputKeyItemVM keyboardRotateCameraInputKey = this.KeyboardRotateCameraInputKey;
			if (keyboardRotateCameraInputKey == null)
			{
				return;
			}
			keyboardRotateCameraInputKey.OnFinalize();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00005750 File Offset: 0x00003950
		public void OnTick(float dt)
		{
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].Upgrades.Update();
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000578C File Offset: 0x0000398C
		public void UpdateGamepadCameraControlButtonsVisibility()
		{
			bool? forcedVisibility = null;
			bool? forcedVisibility2 = null;
			if (!this.IsControllingCamera)
			{
				forcedVisibility = new bool?(false);
			}
			if (!this.CanToggleCamera)
			{
				forcedVisibility2 = new bool?(false);
			}
			for (int i = 0; i < this.GamepadCameraControlKeys.Count; i++)
			{
				InputKeyItemVM inputKeyItemVM = this.GamepadCameraControlKeys[i];
				if (inputKeyItemVM != this.GamepadToggleCameraInputKey)
				{
					inputKeyItemVM.SetForcedVisibility(forcedVisibility);
				}
				else
				{
					inputKeyItemVM.SetForcedVisibility(forcedVisibility2);
				}
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005808 File Offset: 0x00003A08
		private void UpdateTotalGoldCost()
		{
			this.TotalGoldCost = this._portScreenHandler.GetTotalGoldCost();
			this._cachedChanges = this._portScreenHandler.GetChanges();
			if (this.TotalGoldCost > 0 || (this.TotalGoldCost == 0 && this._cachedChanges.Count > 0))
			{
				this.TotalGoldCostText = new TextObject("{=jM8XqvAD}You will pay {GOLD}{GOLD_ICON}", null).SetTextVariable("GOLD", this.TotalGoldCost).SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">").ToString();
			}
			else if (this.TotalGoldCost < 0)
			{
				this.TotalGoldCostText = new TextObject("{=6ELEOERd}You will receive {GOLD}{GOLD_ICON}", null).SetTextVariable("GOLD", -this.TotalGoldCost).SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">").ToString();
			}
			else
			{
				this.TotalGoldCostText = string.Empty;
			}
			this.UpdateCanConfirm();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000058E0 File Offset: 0x00003AE0
		private void UpdateCanConfirm()
		{
			TextObject hintText;
			if (this._portScreenHandler.GetCanConfirm(out hintText))
			{
				this.IsConfirmDisabled = false;
				return;
			}
			this.IsConfirmDisabled = true;
			this.CanConfirmHint.HintText = hintText;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005918 File Offset: 0x00003B18
		private List<TooltipProperty> GetGoldCostTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			if (this.TotalGoldCost >= 0)
			{
				using (List<PortChangeInfo>.Enumerator enumerator = this._cachedChanges.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PortChangeInfo portChangeInfo = enumerator.Current;
						list.Add(new TooltipProperty(portChangeInfo.Description, ((int)portChangeInfo.GoldCost).ToString("+#;-#;0"), 0, false, 0));
					}
					return list;
				}
			}
			if (this.TotalGoldCost < 0)
			{
				foreach (PortChangeInfo portChangeInfo2 in this._cachedChanges)
				{
					list.Add(new TooltipProperty(portChangeInfo2.Description, (-(int)portChangeInfo2.GoldCost).ToString("+#;-#;0"), 0, false, 0));
				}
			}
			return list;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005A0C File Offset: 0x00003C0C
		public bool AreThereAnyChanges()
		{
			return this._portScreenHandler.AreThereAnyChanges();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00005A1C File Offset: 0x00003C1C
		public void SelectFirstAvailableRosterAndShip()
		{
			ShipRosterVM shipRosterVM;
			ShipRosterVM shipRosterVM2;
			if (this._portScreenMode == 3)
			{
				shipRosterVM = this.LeftRoster;
				shipRosterVM2 = this.RightRoster;
			}
			else
			{
				shipRosterVM = this.RightRoster;
				shipRosterVM2 = this.LeftRoster;
			}
			if (shipRosterVM.HasAnyShips)
			{
				shipRosterVM.ExecuteSelectRoster();
				shipRosterVM.Ships[0].ExecuteSelect();
				return;
			}
			if (shipRosterVM2.HasAnyShips)
			{
				shipRosterVM2.ExecuteSelectRoster();
				shipRosterVM2.Ships[0].ExecuteSelect();
				return;
			}
			Debug.FailedAssert("There are no ships on either roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "SelectFirstAvailableRosterAndShip", 278);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005AAC File Offset: 0x00003CAC
		private void SelectClosestShipFromActiveRoster(int previousSelectedIndex)
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips || previousSelectedIndex < 0)
			{
				this.SelectFirstAvailableRosterAndShip();
				return;
			}
			int index = MathF.Min(selectedRoster.Ships.Count - 1, previousSelectedIndex);
			selectedRoster.Ships[index].ExecuteSelect();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005AF8 File Offset: 0x00003CF8
		private ShipRosterVM GetSelectedRoster()
		{
			if (!this.LeftRoster.IsSelected)
			{
				return this.RightRoster;
			}
			return this.LeftRoster;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00005B14 File Offset: 0x00003D14
		public void ExecuteCancel()
		{
			if (this._portScreenMode != 3)
			{
				this.ExecuteCancelInternal();
				return;
			}
			if (this.AreThereAnyChanges())
			{
				InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_cancelling_changes", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteCancelInternal), null, "", 0f, null, null, null), false, false);
				return;
			}
			if (this.LeftRoster.HasAnyShips)
			{
				InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_ships_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteCancelInternal), null, "", 0f, null, null, null), false, false);
				return;
			}
			this.ExecuteCancelInternal();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005C0B File Offset: 0x00003E0B
		private void ExecuteCancelInternal()
		{
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005C18 File Offset: 0x00003E18
		public void ExecuteConfirm()
		{
			if (!this.IsConfirmDisabled)
			{
				if (this._portScreenMode == 3 && this.LeftRoster.HasAnyShips)
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_ships_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteConfirmInternal), null, "", 0f, null, null, null), false, false);
					return;
				}
				this.ExecuteConfirmInternal();
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005CA7 File Offset: 0x00003EA7
		private void ExecuteConfirmInternal()
		{
			this._portScreenHandler.OnConfirmChanges();
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00005CC0 File Offset: 0x00003EC0
		public void ExecuteReset()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.ResetChanges();
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].Upgrades.ResetUpgradePieces();
			}
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005D30 File Offset: 0x00003F30
		public void ExecuteRepair()
		{
			this._portScreenHandler.OnRepairShip(this.SelectedShip.Ship);
			this.SelectedShip.CurrentHp = this.SelectedShip.MaxHp;
			this.SelectedShip.IsRepaired = true;
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005D84 File Offset: 0x00003F84
		public void ExecuteRepairAll()
		{
			foreach (ShipItemVM shipItemVM in this.RightRoster.Ships)
			{
				Ship ship = shipItemVM.Ship;
				PortActionInfo canRepairShip = this._portScreenHandler.GetCanRepairShip(ship);
				if (canRepairShip.IsRelevant && canRepairShip.IsEnabled)
				{
					this._portScreenHandler.OnRepairShip(ship);
					shipItemVM.CurrentHp = shipItemVM.MaxHp;
					shipItemVM.IsRepaired = true;
				}
			}
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005E20 File Offset: 0x00004020
		public void ExecuteSendToClan()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnSendToClan(this.SelectedShip.Ship);
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00005E70 File Offset: 0x00004070
		public void ExecuteBuy()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnBuyShip(this.SelectedShip.Ship);
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005EC0 File Offset: 0x000040C0
		public void ExecuteSell()
		{
			bool flag = false;
			for (int i = 0; i < this._portScreenHandler.SelectedShipPieces.Count; i++)
			{
				if (this._portScreenHandler.SelectedShipPieces[i].Ship == this.SelectedShip.Ship)
				{
					flag = true;
				}
			}
			for (int j = 0; j < this._portScreenHandler.SelectedFigureheads.Count; j++)
			{
				if (this._portScreenHandler.SelectedFigureheads[j].Ship == this.SelectedShip.Ship)
				{
					flag = true;
				}
			}
			if (this.SelectedShip.IsRepaired || this.SelectedShip.IsRenamed || flag)
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=2H95Y2vK}Sell Ship?", null).ToString(), new TextObject("{=baQh2cwb}Selling this ship will revert your previous changes to it. Are you sure?", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.ExecuteSellAux), null, "", 0f, null, null, null), false, false);
				return;
			}
			this.ExecuteSellAux();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005FE0 File Offset: 0x000041E0
		private void ExecuteSellAux()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnSellShip(this.SelectedShip.Ship);
			this.SelectedShip.Upgrades.ResetUpgradePieces();
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000603D File Offset: 0x0000423D
		public void ExecuteDeselectSlot()
		{
			ShipUpgradeSlotBaseVM selectedUpgradeSlot = this.SelectedUpgradeSlot;
			if (selectedUpgradeSlot == null)
			{
				return;
			}
			selectedUpgradeSlot.ExecuteDeselect();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006050 File Offset: 0x00004250
		public bool ExecuteSelectPreviousShip()
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips)
			{
				return false;
			}
			int num = selectedRoster.Ships.IndexOf(this.SelectedShip);
			if (num == -1)
			{
				Debug.FailedAssert("Selected ship not found in selected roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "ExecuteSelectPreviousShip", 529);
				selectedRoster.Ships[0].ExecuteSelect();
			}
			else
			{
				int num2 = num - 1;
				if (num2 < 0)
				{
					num2 = selectedRoster.Ships.Count - 1;
				}
				selectedRoster.Ships[num2].ExecuteSelect();
			}
			return true;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000060D8 File Offset: 0x000042D8
		public bool ExecuteSelectNextShip()
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips)
			{
				return false;
			}
			int num = selectedRoster.Ships.IndexOf(this.SelectedShip);
			if (num == -1)
			{
				Debug.FailedAssert("Selected ship not found in selected roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "ExecuteSelectNextShip", 558);
				selectedRoster.Ships[0].ExecuteSelect();
			}
			else
			{
				int num2 = num + 1;
				if (num2 >= selectedRoster.Ships.Count)
				{
					num2 = 0;
				}
				selectedRoster.Ships[num2].ExecuteSelect();
			}
			return true;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006160 File Offset: 0x00004360
		private void OnLeftRosterSelected()
		{
			if (this.LeftRoster.IsSelected)
			{
				return;
			}
			this.LeftRoster.IsSelected = true;
			this.RightRoster.IsSelected = false;
			if (this.LeftRoster.HasAnyShips)
			{
				this.LeftRoster.Ships[0].ExecuteSelect();
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000061B8 File Offset: 0x000043B8
		private void OnRightRosterSelected()
		{
			if (this.RightRoster.IsSelected)
			{
				return;
			}
			this.LeftRoster.IsSelected = false;
			this.RightRoster.IsSelected = true;
			if (this.RightRoster.HasAnyShips)
			{
				this.RightRoster.Ships[0].ExecuteSelect();
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000620E File Offset: 0x0000440E
		private void OnShipPieceInspected(ShipUpgradePieceBaseVM piece)
		{
			if (this.InspectedUpgrade != null && this.InspectedUpgrade != piece)
			{
				this.InspectedUpgrade.IsInspected = false;
			}
			if (piece != null)
			{
				this.InspectedUpgrade = piece;
				this.InspectedUpgrade.IsInspected = true;
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006244 File Offset: 0x00004444
		public void OnShipPieceSelected(Ship ship, string shipSlotTag, string slotTypeId, ShipUpgradePieceBaseVM pieceVM)
		{
			if (ship == null || string.IsNullOrEmpty(shipSlotTag))
			{
				Debug.FailedAssert("Ship piece selected in an invalid state!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "OnShipPieceSelected", 624);
				return;
			}
			if (pieceVM != null && pieceVM.IsDisabled)
			{
				return;
			}
			if (string.Equals(slotTypeId, "figurehead", StringComparison.InvariantCultureIgnoreCase))
			{
				PortScreenHandler portScreenHandler = this._portScreenHandler;
				Ship ship2 = ship;
				ShipFigureheadVM shipFigureheadVM = pieceVM as ShipFigureheadVM;
				portScreenHandler.OnFigureheadSelected(ship2, (shipFigureheadVM != null) ? shipFigureheadVM.Figurehead : null);
				this.UpdateAvailableFigureheads();
			}
			else
			{
				PortScreenHandler portScreenHandler2 = this._portScreenHandler;
				Ship ship3 = ship;
				ShipUpgradePieceVM shipUpgradePieceVM = pieceVM as ShipUpgradePieceVM;
				portScreenHandler2.OnUpgradePieceSelected(ship3, shipSlotTag, (shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null);
			}
			this.RefreshSelectedShipProperties();
			this.UpdateTotalGoldCost();
			Action<ShipItemVM> refreshShipVisual = this._refreshShipVisual;
			if (refreshShipVisual == null)
			{
				return;
			}
			refreshShipVisual(this.AllShips.FirstOrDefault((ShipItemVM x) => x.Ship == ship));
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006328 File Offset: 0x00004528
		public void UpdateAvailableFigureheads()
		{
			for (int i = 0; i < this._allShips.Count; i++)
			{
				ShipFigureheadSlotVM figureheadSlot = this.GetFigureheadSlot(this._allShips[i]);
				if (figureheadSlot != null)
				{
					figureheadSlot.UpdateAvailableFigureheads();
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006368 File Offset: 0x00004568
		public Figurehead GetCurrentFigurehead(Ship ship)
		{
			foreach (PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo in this._portScreenHandler.SelectedFigureheads)
			{
				if (shipFigureheadInfo.Ship == ship)
				{
					return shipFigureheadInfo.Figurehead;
				}
			}
			return ship.Figurehead;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000063D4 File Offset: 0x000045D4
		public Ship GetShipOfFigurehead(Figurehead figurehead)
		{
			for (int i = 0; i < this._portScreenHandler.RightShips.Count; i++)
			{
				Ship ship = this._portScreenHandler.RightShips[i];
				if (this.GetCurrentFigurehead(ship) == figurehead)
				{
					return ship;
				}
			}
			return null;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000641B File Offset: 0x0000461B
		private ShipFigureheadSlotVM GetFigureheadSlot(ShipItemVM ship)
		{
			return ship.Upgrades.UpgradeSlots.FirstOrDefault((ShipUpgradeSlotBaseVM x) => x is ShipFigureheadSlotVM) as ShipFigureheadSlotVM;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006454 File Offset: 0x00004654
		public void OnUpgradeSlotSelected(ShipUpgradeSlotBaseVM slot)
		{
			this.SelectedUpgradeSlot = slot;
			if (this.SelectedUpgradeSlot == null)
			{
				InformationManager.HideTooltip();
				if (this.InspectedUpgrade != null)
				{
					this.InspectedUpgrade.IsInspected = false;
					this.InspectedUpgrade = null;
				}
			}
			Action onUpgradeSlotSelected = this._onUpgradeSlotSelected;
			if (onUpgradeSlotSelected == null)
			{
				return;
			}
			onUpgradeSlotSelected();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000064A0 File Offset: 0x000046A0
		public int GetUpgradePrice(Ship ship, ShipUpgradePiece piece)
		{
			return this._portScreenHandler.GetUpgradeCostOfShip(ship, piece, true);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000064B0 File Offset: 0x000046B0
		private void OnShipRenamed(ShipItemVM ship, string newName)
		{
			this._portScreenHandler.OnRenameShip(ship.Ship, newName);
			ship.RefreshProperties(this._portScreenHandler);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000064D6 File Offset: 0x000046D6
		private void OnShipNameReset(ShipItemVM ship)
		{
			this._portScreenHandler.OnResetShipName(ship.Ship);
			ship.RefreshProperties(this._portScreenHandler);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000064FC File Offset: 0x000046FC
		private void OnShipSelected(ShipItemVM ship)
		{
			if (this.SelectedShip == ship)
			{
				return;
			}
			ShipItemVM selectedShip = this.SelectedShip;
			if (selectedShip != null)
			{
				ShipUpgradeContainerVM upgrades = selectedShip.Upgrades;
				if (upgrades != null)
				{
					ShipUpgradeSlotBaseVM selectedSlot = upgrades.SelectedSlot;
					if (selectedSlot != null)
					{
						selectedSlot.ExecuteDeselect();
					}
				}
			}
			InformationManager.HideTooltip();
			if (this.InspectedUpgrade != null)
			{
				this.InspectedUpgrade.IsInspected = false;
				this.InspectedUpgrade = null;
			}
			this.SelectedShip = ship;
			this.RefreshSelectedShipProperties();
			Action<Ship> onShipSelected = this._onShipSelected;
			if (onShipSelected == null)
			{
				return;
			}
			ShipItemVM selectedShip2 = this.SelectedShip;
			onShipSelected((selectedShip2 != null) ? selectedShip2.Ship : null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000658C File Offset: 0x0000478C
		private void RefreshSelectedShipProperties()
		{
			if (this.SelectedShip != null)
			{
				this.SelectedShip.RefreshProperties(this._portScreenHandler);
				MBList<ValueTuple<string, ShipUpgradePiece>> mblist = new MBList<ValueTuple<string, ShipUpgradePiece>>();
				for (int i = 0; i < this.SelectedShip.Upgrades.UpgradeSlots.Count; i++)
				{
					ShipUpgradeSlotBaseVM shipUpgradeSlotBaseVM = this.SelectedShip.Upgrades.UpgradeSlots[i];
					if (shipUpgradeSlotBaseVM.IsChanged && shipUpgradeSlotBaseVM is ShipUpgradeSlotVM)
					{
						List<ValueTuple<string, ShipUpgradePiece>> list = mblist;
						string shipSlotTag = shipUpgradeSlotBaseVM.ShipSlotTag;
						ShipUpgradePieceVM shipUpgradePieceVM = shipUpgradeSlotBaseVM.SelectedPiece as ShipUpgradePieceVM;
						list.Add(new ValueTuple<string, ShipUpgradePiece>(shipSlotTag, (shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null));
					}
				}
				this.SelectedShip.Stats.RefreshStats(this.SelectedShip.CurrentHp, mblist);
				this.RefreshActionAvailabilities();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000664C File Offset: 0x0000484C
		private void RefreshRosters()
		{
			this.LeftRoster.SetRosterName(this._portScreenHandler.GetLeftRosterName());
			this.RightRoster.SetRosterName(this._portScreenHandler.GetRightRosterName());
			this.LeftRoster.SetRosterOwner(this._portScreenHandler.GetLeftSideOwnerParty());
			this.RightRoster.SetRosterOwner(this._portScreenHandler.GetRightSideOwnerParty());
			MBReadOnlyList<ShipItemVM> removedShips;
			MBReadOnlyList<ShipItemVM> addedShips;
			PortVM.GetRosterDifferences(this._allShips, this._portScreenHandler.LeftShips, this.LeftRoster.Ships, out removedShips, out addedShips);
			MBReadOnlyList<ShipItemVM> removedShips2;
			MBReadOnlyList<ShipItemVM> addedShips2;
			PortVM.GetRosterDifferences(this._allShips, this._portScreenHandler.RightShips, this.RightRoster.Ships, out removedShips2, out addedShips2);
			this.LeftRoster.RefreshShips(removedShips, addedShips, this._portScreenHandler.LeftShips);
			this.RightRoster.RefreshShips(removedShips2, addedShips2, this._portScreenHandler.RightShips);
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].RefreshProperties(this._portScreenHandler);
			}
			this.RefreshSelectedShipProperties();
			this.UpdateAvailableFigureheads();
			Action onRostersRefreshed = this._onRostersRefreshed;
			if (onRostersRefreshed == null)
			{
				return;
			}
			onRostersRefreshed();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000677C File Offset: 0x0000497C
		private static void GetRosterDifferences(MBReadOnlyList<ShipItemVM> allShips, MBReadOnlyList<Ship> currentShips, MBBindingList<ShipItemVM> dataSourceShips, out MBReadOnlyList<ShipItemVM> removedShips, out MBReadOnlyList<ShipItemVM> addedShips)
		{
			MBList<ShipItemVM> mblist = new MBList<ShipItemVM>();
			MBList<ShipItemVM> mblist2 = new MBList<ShipItemVM>();
			for (int i = 0; i < dataSourceShips.Count; i++)
			{
				ShipItemVM shipItemVM = dataSourceShips[i];
				Ship ship = shipItemVM.Ship;
				if (!currentShips.Contains(ship))
				{
					mblist.Add(shipItemVM);
				}
			}
			for (int j = 0; j < currentShips.Count; j++)
			{
				Ship ship2 = currentShips[j];
				bool flag = false;
				for (int k = 0; k < dataSourceShips.Count; k++)
				{
					if (dataSourceShips[k].Ship == ship2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ShipItemVM shipItemVM2 = null;
					for (int l = 0; l < allShips.Count; l++)
					{
						if (allShips[l].Ship == ship2)
						{
							shipItemVM2 = allShips[l];
							break;
						}
					}
					if (shipItemVM2 == null)
					{
						Debug.FailedAssert(string.Format("Unable to find vm for ship: {0}", ship2), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "GetRosterDifferences", 844);
					}
					else
					{
						mblist2.Add(shipItemVM2);
					}
				}
			}
			removedShips = mblist;
			addedShips = mblist2;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006888 File Offset: 0x00004A88
		private void RefreshActionAvailabilities()
		{
			if (this.SelectedShip != null)
			{
				PortActionInfo canBuyShip = this._portScreenHandler.GetCanBuyShip(this.SelectedShip.Ship);
				this.BuyAction.RefreshWith(canBuyShip);
				this.BuyAction.AdditionalInfo = PortVM.GetGoldCostText(canBuyShip.GoldCost);
				PortActionInfo canSellShip = this._portScreenHandler.GetCanSellShip(this.SelectedShip.Ship);
				this.SellAction.RefreshWith(canSellShip);
				this.SellAction.AdditionalInfo = PortVM.GetGoldCostText(canSellShip.GoldCost);
				PortActionInfo canRepairShip = this._portScreenHandler.GetCanRepairShip(this.SelectedShip.Ship);
				this.RepairAction.RefreshWith(canRepairShip);
				this.RepairAction.AdditionalInfo = PortVM.GetGoldCostText(canRepairShip.GoldCost);
				PortActionInfo canRepairAll = this._portScreenHandler.GetCanRepairAll(this.SelectedShip.Ship);
				this.RepairAllAction.RefreshWith(canRepairAll);
				this.RepairAllAction.AdditionalInfo = PortVM.GetGoldCostText(canRepairAll.GoldCost);
				PortActionInfo canUpgradeShip = this._portScreenHandler.GetCanUpgradeShip(this.SelectedShip.Ship);
				this.SelectedShip.Upgrades.UpdateEnabledStatus(canUpgradeShip);
				TextObject actionName = canUpgradeShip.ActionName;
				this.UpgradeText = ((actionName != null) ? actionName.ToString() : null);
				PortActionInfo canRenameShip = this._portScreenHandler.GetCanRenameShip(this.SelectedShip.Ship);
				this.SelectedShip.PlayerCanChangeShipName = (canRenameShip.IsRelevant && canRenameShip.IsEnabled);
				this.SelectedShip.ChangeShipNameHint = new HintViewModel(canRenameShip.Tooltip, null);
				PortActionInfo canSendToClan = this._portScreenHandler.GetCanSendToClan(this.SelectedShip.Ship);
				this.SendToClanAction.RefreshWith(canSendToClan);
				this.SendToClanAction.AdditionalInfo = string.Empty;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006A4A File Offset: 0x00004C4A
		private static string GetGoldCostText(int cost)
		{
			if (cost == 0)
			{
				return string.Empty;
			}
			return new TextObject("{=ePmSvu1s}{AMOUNT}{GOLD_ICON}", null).SetTextVariable("AMOUNT", cost).ToString();
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00006A70 File Offset: 0x00004C70
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00006A78 File Offset: 0x00004C78
		[DataSourceProperty]
		public PortActionVM BuyAction
		{
			get
			{
				return this._buyAction;
			}
			set
			{
				if (value != this._buyAction)
				{
					this._buyAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "BuyAction");
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00006A96 File Offset: 0x00004C96
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00006A9E File Offset: 0x00004C9E
		[DataSourceProperty]
		public PortActionVM SellAction
		{
			get
			{
				return this._sellAction;
			}
			set
			{
				if (value != this._sellAction)
				{
					this._sellAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "SellAction");
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00006ABC File Offset: 0x00004CBC
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00006AC4 File Offset: 0x00004CC4
		[DataSourceProperty]
		public PortActionVM RepairAction
		{
			get
			{
				return this._repairAction;
			}
			set
			{
				if (value != this._repairAction)
				{
					this._repairAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "RepairAction");
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00006AE2 File Offset: 0x00004CE2
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00006AEA File Offset: 0x00004CEA
		[DataSourceProperty]
		public bool IsConfirmDisabled
		{
			get
			{
				return this._isConfirmDisabled;
			}
			set
			{
				if (value != this._isConfirmDisabled)
				{
					this._isConfirmDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsConfirmDisabled");
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00006B08 File Offset: 0x00004D08
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00006B10 File Offset: 0x00004D10
		[DataSourceProperty]
		public PortActionVM SendToClanAction
		{
			get
			{
				return this._sendToClanAction;
			}
			set
			{
				if (value != this._sendToClanAction)
				{
					this._sendToClanAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "SendToClanAction");
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00006B2E File Offset: 0x00004D2E
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00006B36 File Offset: 0x00004D36
		[DataSourceProperty]
		public PortActionVM RepairAllAction
		{
			get
			{
				return this._repairAllAction;
			}
			set
			{
				if (value != this._repairAllAction)
				{
					this._repairAllAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "RepairAllAction");
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00006B54 File Offset: 0x00004D54
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00006B5C File Offset: 0x00004D5C
		[DataSourceProperty]
		public bool CanUseKeyboardInputs
		{
			get
			{
				return this._canUseKeyboardInputs;
			}
			set
			{
				if (value != this._canUseKeyboardInputs)
				{
					this._canUseKeyboardInputs = value;
					base.OnPropertyChangedWithValue(value, "CanUseKeyboardInputs");
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00006B7A File Offset: 0x00004D7A
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00006B82 File Offset: 0x00004D82
		[DataSourceProperty]
		public bool CanUseGamepadInputs
		{
			get
			{
				return this._canUseGamepadInputs;
			}
			set
			{
				if (value != this._canUseGamepadInputs)
				{
					this._canUseGamepadInputs = value;
					base.OnPropertyChangedWithValue(value, "CanUseGamepadInputs");
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00006BA0 File Offset: 0x00004DA0
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00006BA8 File Offset: 0x00004DA8
		[DataSourceProperty]
		public bool IsControllingCamera
		{
			get
			{
				return this._isControllingCamera;
			}
			set
			{
				if (value != this._isControllingCamera)
				{
					this._isControllingCamera = value;
					base.OnPropertyChangedWithValue(value, "IsControllingCamera");
					this.UpdateGamepadCameraControlButtonsVisibility();
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00006BCC File Offset: 0x00004DCC
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00006BD4 File Offset: 0x00004DD4
		[DataSourceProperty]
		public bool CanToggleCamera
		{
			get
			{
				return this._canToggleCamera;
			}
			set
			{
				if (value != this._canToggleCamera)
				{
					this._canToggleCamera = value;
					base.OnPropertyChangedWithValue(value, "CanToggleCamera");
					this.UpdateGamepadCameraControlButtonsVisibility();
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00006BF8 File Offset: 0x00004DF8
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00006C00 File Offset: 0x00004E00
		[DataSourceProperty]
		public bool IsMapBarExtended
		{
			get
			{
				return this._isMapBarExtended;
			}
			set
			{
				if (value != this._isMapBarExtended)
				{
					this._isMapBarExtended = value;
					base.OnPropertyChangedWithValue(value, "IsMapBarExtended");
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00006C1E File Offset: 0x00004E1E
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00006C26 File Offset: 0x00004E26
		[DataSourceProperty]
		public string KeyboardMoveCameraText
		{
			get
			{
				return this._keyboardMoveCameraText;
			}
			set
			{
				if (value != this._keyboardMoveCameraText)
				{
					this._keyboardMoveCameraText = value;
					base.OnPropertyChangedWithValue<string>(value, "KeyboardMoveCameraText");
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00006C49 File Offset: 0x00004E49
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00006C51 File Offset: 0x00004E51
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00006C74 File Offset: 0x00004E74
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00006C7C File Offset: 0x00004E7C
		[DataSourceProperty]
		public string ConfirmText
		{
			get
			{
				return this._confirmText;
			}
			set
			{
				if (value != this._confirmText)
				{
					this._confirmText = value;
					base.OnPropertyChangedWithValue<string>(value, "ConfirmText");
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00006C9F File Offset: 0x00004E9F
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00006CA7 File Offset: 0x00004EA7
		[DataSourceProperty]
		public int TotalGoldCost
		{
			get
			{
				return this._totalGoldCost;
			}
			set
			{
				if (value != this._totalGoldCost)
				{
					this._totalGoldCost = value;
					base.OnPropertyChangedWithValue(value, "TotalGoldCost");
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00006CC5 File Offset: 0x00004EC5
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00006CCD File Offset: 0x00004ECD
		[DataSourceProperty]
		public string TotalGoldCostText
		{
			get
			{
				return this._totalGoldCostText;
			}
			set
			{
				if (value != this._totalGoldCostText)
				{
					this._totalGoldCostText = value;
					base.OnPropertyChangedWithValue<string>(value, "TotalGoldCostText");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00006CF0 File Offset: 0x00004EF0
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00006CF8 File Offset: 0x00004EF8
		[DataSourceProperty]
		public string RepairText
		{
			get
			{
				return this._repairText;
			}
			set
			{
				if (value != this._repairText)
				{
					this._repairText = value;
					base.OnPropertyChangedWithValue<string>(value, "RepairText");
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00006D1B File Offset: 0x00004F1B
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00006D23 File Offset: 0x00004F23
		[DataSourceProperty]
		public string UpgradeText
		{
			get
			{
				return this._upgradeText;
			}
			set
			{
				if (value != this._upgradeText)
				{
					this._upgradeText = value;
					base.OnPropertyChangedWithValue<string>(value, "UpgradeText");
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00006D46 File Offset: 0x00004F46
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00006D4E File Offset: 0x00004F4E
		[DataSourceProperty]
		public string BuyText
		{
			get
			{
				return this._buyText;
			}
			set
			{
				if (value != this._buyText)
				{
					this._buyText = value;
					base.OnPropertyChangedWithValue<string>(value, "BuyText");
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00006D71 File Offset: 0x00004F71
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00006D79 File Offset: 0x00004F79
		[DataSourceProperty]
		public string SellText
		{
			get
			{
				return this._sellText;
			}
			set
			{
				if (value != this._sellText)
				{
					this._sellText = value;
					base.OnPropertyChangedWithValue<string>(value, "SellText");
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00006D9C File Offset: 0x00004F9C
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00006DA4 File Offset: 0x00004FA4
		[DataSourceProperty]
		public bool IsAnyUpgradeSlotSelected
		{
			get
			{
				return this._isAnyUpgradeSlotSelected;
			}
			set
			{
				if (value != this._isAnyUpgradeSlotSelected)
				{
					this._isAnyUpgradeSlotSelected = value;
					base.OnPropertyChangedWithValue(value, "IsAnyUpgradeSlotSelected");
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00006DC2 File Offset: 0x00004FC2
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00006DCC File Offset: 0x00004FCC
		[DataSourceProperty]
		public bool IsNight
		{
			get
			{
				return this._isNight;
			}
			set
			{
				if (value != this._isNight)
				{
					this._isNight = value;
					base.OnPropertyChangedWithValue(value, "IsNight");
					foreach (ShipItemVM shipItemVM in this.AllShips)
					{
						shipItemVM.IsNight = value;
					}
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00006E3C File Offset: 0x0000503C
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00006E44 File Offset: 0x00005044
		[DataSourceProperty]
		public ShipRosterVM LeftRoster
		{
			get
			{
				return this._leftRoster;
			}
			set
			{
				if (value != this._leftRoster)
				{
					this._leftRoster = value;
					base.OnPropertyChangedWithValue<ShipRosterVM>(value, "LeftRoster");
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00006E62 File Offset: 0x00005062
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00006E6A File Offset: 0x0000506A
		[DataSourceProperty]
		public ShipRosterVM RightRoster
		{
			get
			{
				return this._rightRoster;
			}
			set
			{
				if (value != this._rightRoster)
				{
					this._rightRoster = value;
					base.OnPropertyChangedWithValue<ShipRosterVM>(value, "RightRoster");
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00006E88 File Offset: 0x00005088
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00006E90 File Offset: 0x00005090
		[DataSourceProperty]
		public ShipItemVM SelectedShip
		{
			get
			{
				return this._selectedShip;
			}
			set
			{
				if (value != this._selectedShip)
				{
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = false;
					}
					this._selectedShip = value;
					base.OnPropertyChangedWithValue<ShipItemVM>(value, "SelectedShip");
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = true;
					}
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00006EE1 File Offset: 0x000050E1
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00006EE9 File Offset: 0x000050E9
		[DataSourceProperty]
		public ShipUpgradeSlotBaseVM SelectedUpgradeSlot
		{
			get
			{
				return this._selectedUpgradeSlot;
			}
			set
			{
				if (value != this._selectedUpgradeSlot)
				{
					this._selectedUpgradeSlot = value;
					base.OnPropertyChangedWithValue<ShipUpgradeSlotBaseVM>(value, "SelectedUpgradeSlot");
					this.IsAnyUpgradeSlotSelected = (this._selectedUpgradeSlot != null);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00006F16 File Offset: 0x00005116
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00006F1E File Offset: 0x0000511E
		[DataSourceProperty]
		public ShipUpgradePieceBaseVM InspectedUpgrade
		{
			get
			{
				return this._inspectedUpgrade;
			}
			set
			{
				if (value != this._inspectedUpgrade)
				{
					this._inspectedUpgrade = value;
					base.OnPropertyChangedWithValue<ShipUpgradePieceBaseVM>(value, "InspectedUpgrade");
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00006F3C File Offset: 0x0000513C
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00006F44 File Offset: 0x00005144
		[DataSourceProperty]
		public HintViewModel CanConfirmHint
		{
			get
			{
				return this._canConfirmHint;
			}
			set
			{
				if (value != this._canConfirmHint)
				{
					this._canConfirmHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CanConfirmHint");
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00006F62 File Offset: 0x00005162
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00006F6A File Offset: 0x0000516A
		[DataSourceProperty]
		public BasicTooltipViewModel GoldCostHint
		{
			get
			{
				return this._goldCostHint;
			}
			set
			{
				if (value != this._goldCostHint)
				{
					this._goldCostHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "GoldCostHint");
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00006F88 File Offset: 0x00005188
		public void SetResetInputKey(HotKey hotKey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006F97 File Offset: 0x00005197
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00006FA6 File Offset: 0x000051A6
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00006FB5 File Offset: 0x000051B5
		public void SetSelectPreviousShipInputKey(HotKey hotKey)
		{
			this.SelectPreviousShipInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006FC4 File Offset: 0x000051C4
		public void SetSelectNextShipInputKey(HotKey hotKey)
		{
			this.SelectNextShipInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00006FD3 File Offset: 0x000051D3
		public void SetSelectLeftRosterInputKey(HotKey hotKey)
		{
			this.SelectLeftRosterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00006FE2 File Offset: 0x000051E2
		public void SetSelectRightRosterInputKey(HotKey hotKey)
		{
			this.SelectRightRosterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006FF4 File Offset: 0x000051F4
		public void SetGamepadToggleCameraInputKey(HotKey hotKey)
		{
			InputKeyItemVM inputKeyItemVM = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.GamepadCameraControlKeys.Add(inputKeyItemVM);
			this.GamepadToggleCameraInputKey = inputKeyItemVM;
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00007024 File Offset: 0x00005224
		public void AddGamepadCameraControlInputKey(HotKey hotKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.GamepadCameraControlKeys.Add(item);
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000704C File Offset: 0x0000524C
		public void AddGamepadCameraControlInputKey(GameAxisKey gameAxisKey)
		{
			TextObject textObject = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_" + gameAxisKey.Id);
			InputKeyItemVM item = InputKeyItemVM.CreateFromForcedID(gameAxisKey.AxisKey.ToString(), textObject, true);
			this.GamepadCameraControlKeys.Add(item);
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000070A8 File Offset: 0x000052A8
		public void AddKeyboardMoveCameraInputKey(GameKey gameKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromGameKey(gameKey, false);
			this.KeyboardMoveCameraInputKeys.Add(item);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000070CC File Offset: 0x000052CC
		public void SetKeyboardRotateCameraInputKey(HotKey hotKey)
		{
			TextObject textObject = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_CameraAxisX");
			InputKeyItemVM keyboardRotateCameraInputKey = InputKeyItemVM.CreateFromForcedID(hotKey.ToString(), textObject, false);
			this.KeyboardRotateCameraInputKey = keyboardRotateCameraInputKey;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00007112 File Offset: 0x00005312
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000711A File Offset: 0x0000531A
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00007138 File Offset: 0x00005338
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00007140 File Offset: 0x00005340
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000715E File Offset: 0x0000535E
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00007166 File Offset: 0x00005366
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00007184 File Offset: 0x00005384
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000718C File Offset: 0x0000538C
		[DataSourceProperty]
		public InputKeyItemVM SelectPreviousShipInputKey
		{
			get
			{
				return this._selectPreviousShipInputKey;
			}
			set
			{
				if (value != this._selectPreviousShipInputKey)
				{
					this._selectPreviousShipInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectPreviousShipInputKey");
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000071AA File Offset: 0x000053AA
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000071B2 File Offset: 0x000053B2
		[DataSourceProperty]
		public InputKeyItemVM SelectNextShipInputKey
		{
			get
			{
				return this._selectNextShipInputKey;
			}
			set
			{
				if (value != this._selectNextShipInputKey)
				{
					this._selectNextShipInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectNextShipInputKey");
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000071D0 File Offset: 0x000053D0
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000071D8 File Offset: 0x000053D8
		[DataSourceProperty]
		public InputKeyItemVM SelectLeftRosterInputKey
		{
			get
			{
				return this._selectLeftRosterInputKey;
			}
			set
			{
				if (value != this._selectLeftRosterInputKey)
				{
					this._selectLeftRosterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectLeftRosterInputKey");
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000071F6 File Offset: 0x000053F6
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000071FE File Offset: 0x000053FE
		[DataSourceProperty]
		public InputKeyItemVM SelectRightRosterInputKey
		{
			get
			{
				return this._selectRightRosterInputKey;
			}
			set
			{
				if (value != this._selectRightRosterInputKey)
				{
					this._selectRightRosterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectRightRosterInputKey");
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000721C File Offset: 0x0000541C
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00007224 File Offset: 0x00005424
		[DataSourceProperty]
		public InputKeyItemVM GamepadToggleCameraInputKey
		{
			get
			{
				return this._gamepadToggleCameraInputKey;
			}
			set
			{
				if (value != this._gamepadToggleCameraInputKey)
				{
					this._gamepadToggleCameraInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "GamepadToggleCameraInputKey");
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00007242 File Offset: 0x00005442
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000724A File Offset: 0x0000544A
		[DataSourceProperty]
		public MBBindingList<InputKeyItemVM> GamepadCameraControlKeys
		{
			get
			{
				return this._gamepadCameraControlKeys;
			}
			set
			{
				if (value != this._gamepadCameraControlKeys)
				{
					this._gamepadCameraControlKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<InputKeyItemVM>>(value, "GamepadCameraControlKeys");
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00007268 File Offset: 0x00005468
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00007270 File Offset: 0x00005470
		[DataSourceProperty]
		public MBBindingList<InputKeyItemVM> KeyboardMoveCameraInputKeys
		{
			get
			{
				return this._keyboardMoveCameraInputKeys;
			}
			set
			{
				if (value != this._keyboardMoveCameraInputKeys)
				{
					this._keyboardMoveCameraInputKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<InputKeyItemVM>>(value, "KeyboardMoveCameraInputKeys");
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000728E File Offset: 0x0000548E
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00007296 File Offset: 0x00005496
		[DataSourceProperty]
		public InputKeyItemVM KeyboardRotateCameraInputKey
		{
			get
			{
				return this._keyboardRotateCameraInputKey;
			}
			set
			{
				if (value != this._keyboardRotateCameraInputKey)
				{
					this._keyboardRotateCameraInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "KeyboardRotateCameraInputKey");
				}
			}
		}

		// Token: 0x04000011 RID: 17
		private readonly PortScreenHandler _portScreenHandler;

		// Token: 0x04000012 RID: 18
		private readonly PortScreenModes _portScreenMode;

		// Token: 0x04000013 RID: 19
		private readonly Action<Ship> _onShipSelected;

		// Token: 0x04000014 RID: 20
		private readonly Action _onRostersRefreshed;

		// Token: 0x04000015 RID: 21
		private readonly Action<ShipItemVM> _refreshShipVisual;

		// Token: 0x04000016 RID: 22
		private readonly Action _onUpgradeSlotSelected;

		// Token: 0x04000017 RID: 23
		private readonly MBList<ShipItemVM> _allShips;

		// Token: 0x04000018 RID: 24
		private List<PortChangeInfo> _cachedChanges;

		// Token: 0x04000019 RID: 25
		private PortActionVM _buyAction;

		// Token: 0x0400001A RID: 26
		private PortActionVM _sellAction;

		// Token: 0x0400001B RID: 27
		private PortActionVM _repairAction;

		// Token: 0x0400001C RID: 28
		private PortActionVM _sendToClanAction;

		// Token: 0x0400001D RID: 29
		private PortActionVM _repairAllAction;

		// Token: 0x0400001E RID: 30
		private bool _isConfirmDisabled;

		// Token: 0x0400001F RID: 31
		private bool _canUseKeyboardInputs;

		// Token: 0x04000020 RID: 32
		private bool _canUseGamepadInputs;

		// Token: 0x04000021 RID: 33
		private bool _isControllingCamera;

		// Token: 0x04000022 RID: 34
		private bool _canToggleCamera = true;

		// Token: 0x04000023 RID: 35
		private bool _isMapBarExtended;

		// Token: 0x04000024 RID: 36
		private bool _isAnyUpgradeSlotSelected;

		// Token: 0x04000025 RID: 37
		private bool _isNight;

		// Token: 0x04000026 RID: 38
		private int _totalGoldCost;

		// Token: 0x04000027 RID: 39
		private string _keyboardMoveCameraText;

		// Token: 0x04000028 RID: 40
		private string _cancelText;

		// Token: 0x04000029 RID: 41
		private string _confirmText;

		// Token: 0x0400002A RID: 42
		private string _totalGoldCostText;

		// Token: 0x0400002B RID: 43
		private string _repairText;

		// Token: 0x0400002C RID: 44
		private string _upgradeText;

		// Token: 0x0400002D RID: 45
		private string _buyText;

		// Token: 0x0400002E RID: 46
		private string _sellText;

		// Token: 0x0400002F RID: 47
		private HintViewModel _canConfirmHint;

		// Token: 0x04000030 RID: 48
		private BasicTooltipViewModel _goldCostHint;

		// Token: 0x04000031 RID: 49
		private ShipRosterVM _leftRoster;

		// Token: 0x04000032 RID: 50
		private ShipRosterVM _rightRoster;

		// Token: 0x04000033 RID: 51
		private ShipItemVM _selectedShip;

		// Token: 0x04000034 RID: 52
		private ShipUpgradePieceBaseVM _inspectedUpgrade;

		// Token: 0x04000035 RID: 53
		private ShipUpgradeSlotBaseVM _selectedUpgradeSlot;

		// Token: 0x04000036 RID: 54
		private InputKeyItemVM _resetInputKey;

		// Token: 0x04000037 RID: 55
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000038 RID: 56
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000039 RID: 57
		private InputKeyItemVM _selectPreviousShipInputKey;

		// Token: 0x0400003A RID: 58
		private InputKeyItemVM _selectNextShipInputKey;

		// Token: 0x0400003B RID: 59
		private InputKeyItemVM _selectLeftRosterInputKey;

		// Token: 0x0400003C RID: 60
		private InputKeyItemVM _selectRightRosterInputKey;

		// Token: 0x0400003D RID: 61
		private InputKeyItemVM _gamepadToggleCameraInputKey;

		// Token: 0x0400003E RID: 62
		private MBBindingList<InputKeyItemVM> _gamepadCameraControlKeys;

		// Token: 0x0400003F RID: 63
		private InputKeyItemVM _keyboardRotateCameraInputKey;

		// Token: 0x04000040 RID: 64
		private MBBindingList<InputKeyItemVM> _keyboardMoveCameraInputKeys;
	}
}
