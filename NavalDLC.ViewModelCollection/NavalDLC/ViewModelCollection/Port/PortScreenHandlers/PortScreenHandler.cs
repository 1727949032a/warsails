using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001B RID: 27
	public abstract class PortScreenHandler
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000A127 File Offset: 0x00008327
		public MBReadOnlyList<Ship> LeftShips
		{
			get
			{
				return this._leftShips;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000A12F File Offset: 0x0000832F
		public MBReadOnlyList<Ship> RightShips
		{
			get
			{
				return this._rightShips;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000A137 File Offset: 0x00008337
		public MBReadOnlyList<PortScreenHandler.ShipTradeInfo> ShipsToBuy
		{
			get
			{
				return this._shipsToBuy;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000A13F File Offset: 0x0000833F
		public MBReadOnlyList<PortScreenHandler.ShipTradeInfo> ShipsToSell
		{
			get
			{
				return this._shipsToSell;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000A147 File Offset: 0x00008347
		public MBReadOnlyList<Ship> ShipsToRepair
		{
			get
			{
				return this._shipsToRepair;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000A14F File Offset: 0x0000834F
		public MBReadOnlyList<Ship> ShipsToSend
		{
			get
			{
				return this._shipsToSend;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000A157 File Offset: 0x00008357
		public MBReadOnlyList<PortScreenHandler.ShipRenameInfo> ShipsToRename
		{
			get
			{
				return this._shipsToRename;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000A15F File Offset: 0x0000835F
		public MBReadOnlyList<PortScreenHandler.ShipUpgradePieceInfo> SelectedShipPieces
		{
			get
			{
				return this._selectedShipPieces;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000A167 File Offset: 0x00008367
		public MBReadOnlyList<PortScreenHandler.ShipFigureheadInfo> SelectedFigureheads
		{
			get
			{
				return this._selectedFigureheads;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000A170 File Offset: 0x00008370
		public PortScreenHandler(MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips)
		{
			this._initialLeftShips = initialLeftShips;
			this._initialRightShips = initialRightShips;
			this._leftShips = new MBList<Ship>(this._initialLeftShips);
			this._rightShips = new MBList<Ship>(this._initialRightShips);
			this._shipsToBuy = new MBList<PortScreenHandler.ShipTradeInfo>();
			this._shipsToSell = new MBList<PortScreenHandler.ShipTradeInfo>();
			this._shipsToRepair = new MBList<Ship>();
			this._shipsToRename = new MBList<PortScreenHandler.ShipRenameInfo>();
			this._shipsToSend = new MBList<Ship>();
			this._selectedShipPieces = new MBList<PortScreenHandler.ShipUpgradePieceInfo>();
			this._selectedFigureheads = new MBList<PortScreenHandler.ShipFigureheadInfo>();
		}

		// Token: 0x060001C3 RID: 451
		public abstract TextObject GetLeftRosterName();

		// Token: 0x060001C4 RID: 452
		public abstract TextObject GetRightRosterName();

		// Token: 0x060001C5 RID: 453
		public abstract PartyBase GetLeftSideOwnerParty();

		// Token: 0x060001C6 RID: 454
		public abstract PartyBase GetRightSideOwnerParty();

		// Token: 0x060001C7 RID: 455 RVA: 0x0000A200 File Offset: 0x00008400
		public PortActionInfo GetCanBuyShip(Ship ship)
		{
			if (!this.LeftShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			if (!ship.IsTradeable || ship.IsUsedByQuest)
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=pWd0AQm8}You cannot buy this ship", null));
			}
			return this.CanBuyShip(ship);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000A240 File Offset: 0x00008440
		public PortActionInfo GetCanSellShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			if (!ship.IsTradeable || ship.IsUsedByQuest)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_sell_ship", null), GameTexts.FindText("str_port_cant_take_action_quest_ship", null));
			}
			return this.CanSellShip(ship);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000A297 File Offset: 0x00008497
		public PortActionInfo GetCanRepairShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship) || ship.HitPoints >= ship.MaxHitPoints)
			{
				return PortActionInfo.CreateInvalid(null);
			}
			return this.CanRepairShip(ship);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000A2C4 File Offset: 0x000084C4
		public PortActionInfo GetCanRepairAll(Ship selectedShip)
		{
			if (this.RightShips.Contains(selectedShip))
			{
				if (!this.RightShips.TrueForAll((Ship ship) => ship.HitPoints >= ship.MaxHitPoints))
				{
					return this.CanRepairAll();
				}
			}
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000A318 File Offset: 0x00008518
		public PortActionInfo GetCanUpgradeShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=hlBSanaL}You can't upgrade ships that don't belong to you", null));
			}
			if (ship.HitPoints < ship.MaxHitPoints && !this.ShipsToRepair.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=8KEmXkaT}You can't upgrade ships that need repairs", null));
			}
			return this.CanUpgradeShip(ship);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000A378 File Offset: 0x00008578
		public PortActionInfo GetCanRenameShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=NmWkD50x}You can't rename ships that don't belong to you", null));
			}
			return this.CanRenameShip(ship);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000A3A0 File Offset: 0x000085A0
		public PortActionInfo GetCanSendToClan(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			if (this.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_send_ship_to_clan", null), new TextObject("{=DSoB9VCu}You can't send your only ship to your clan", null));
			}
			return this.CanSendToClan(ship);
		}

		// Token: 0x060001CE RID: 462
		public abstract int GetTradeCostOfShip(Ship ship, bool isRightSideSelling);

		// Token: 0x060001CF RID: 463
		public abstract int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing);

		// Token: 0x060001D0 RID: 464
		public abstract int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading);

		// Token: 0x060001D1 RID: 465
		public abstract int GetTotalGoldCost();

		// Token: 0x060001D2 RID: 466
		public abstract bool GetCanConfirm(out TextObject disabledHint);

		// Token: 0x060001D3 RID: 467
		public abstract void OnConfirmChanges();

		// Token: 0x060001D4 RID: 468
		public abstract List<PortChangeInfo> GetChanges();

		// Token: 0x060001D5 RID: 469
		protected abstract PortActionInfo CanBuyShip(Ship ship);

		// Token: 0x060001D6 RID: 470
		protected abstract PortActionInfo CanSellShip(Ship ship);

		// Token: 0x060001D7 RID: 471
		protected abstract PortActionInfo CanRepairShip(Ship ship);

		// Token: 0x060001D8 RID: 472
		protected abstract PortActionInfo CanRepairAll();

		// Token: 0x060001D9 RID: 473
		protected abstract PortActionInfo CanUpgradeShip(Ship ship);

		// Token: 0x060001DA RID: 474
		protected abstract PortActionInfo CanRenameShip(Ship ship);

		// Token: 0x060001DB RID: 475
		protected abstract PortActionInfo CanSendToClan(Ship ship);

		// Token: 0x060001DC RID: 476 RVA: 0x0000A3F8 File Offset: 0x000085F8
		public virtual bool AreThereAnyChanges()
		{
			return this.ShipsToBuy.Count > 0 || this.ShipsToSell.Count > 0 || this.ShipsToSend.Count > 0 || this.ShipsToRename.Count > 0 || this.ShipsToRepair.Count > 0 || this.SelectedShipPieces.Count > 0 || this.SelectedFigureheads.Count > 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000A46C File Offset: 0x0000866C
		public void OnBuyShip(Ship ship)
		{
			bool flag = false;
			if (this._shipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				flag = true;
				this._shipsToSell.RemoveAll((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			}
			else if (!this._shipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				this._shipsToBuy.Add(new PortScreenHandler.ShipTradeInfo(ship, this.GetTradeCostOfShip(ship, false)));
			}
			if (this._leftShips.Contains(ship))
			{
				this._leftShips.Remove(ship);
			}
			if (!this._rightShips.Contains(ship))
			{
				this._rightShips.Insert(0, ship);
			}
			this.ClearCurrentFigurehead(ship);
			if (flag)
			{
				this.ReequipPreviousFigurehead(ship);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000A560 File Offset: 0x00008760
		public void OnSellShip(Ship ship)
		{
			this.OnResetShipName(ship);
			this.OnResetShipUpgrade(ship);
			bool flag = false;
			if (this._shipsToRepair.Contains(ship))
			{
				this._shipsToRepair.Remove(ship);
			}
			if (this._shipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				flag = true;
				this._shipsToBuy.RemoveAll((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			}
			else if (!this._shipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				this._shipsToSell.Add(new PortScreenHandler.ShipTradeInfo(ship, this.GetTradeCostOfShip(ship, true)));
			}
			if (this._rightShips.Contains(ship))
			{
				this._rightShips.Remove(ship);
			}
			if (!this._leftShips.Contains(ship))
			{
				this._leftShips.Insert(0, ship);
			}
			if (!flag)
			{
				this.ClearCurrentFigurehead(ship);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000A683 File Offset: 0x00008883
		public void OnRepairShip(Ship ship)
		{
			if (!this._shipsToRepair.Contains(ship))
			{
				this._shipsToRepair.Add(ship);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000A69F File Offset: 0x0000889F
		public void OnSendToClan(Ship ship)
		{
			if (!this._shipsToSend.Contains(ship))
			{
				this._shipsToSend.Add(ship);
				this._rightShips.Remove(ship);
			}
			this.ClearCurrentFigurehead(ship);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000A6D0 File Offset: 0x000088D0
		public void OnRenameShip(Ship ship, string newName)
		{
			bool flag = false;
			for (int i = 0; i < this._shipsToRename.Count; i++)
			{
				if (this._shipsToRename[i].Ship == ship)
				{
					flag = true;
					this._shipsToRename[i] = new PortScreenHandler.ShipRenameInfo(ship, newName);
					break;
				}
			}
			if (!flag)
			{
				this._shipsToRename.Add(new PortScreenHandler.ShipRenameInfo(ship, newName));
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000A738 File Offset: 0x00008938
		public void OnResetShipName(Ship ship)
		{
			for (int i = this._shipsToRename.Count - 1; i >= 0; i--)
			{
				if (this._shipsToRename[i].Ship == ship)
				{
					this._shipsToRename.RemoveAt(i);
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000A780 File Offset: 0x00008980
		public void OnResetShipUpgrade(Ship ship)
		{
			for (int i = this._selectedShipPieces.Count - 1; i >= 0; i--)
			{
				if (this._selectedShipPieces[i].Ship == ship)
				{
					this._selectedShipPieces.RemoveAt(i);
				}
			}
			for (int j = this._selectedFigureheads.Count - 1; j >= 0; j--)
			{
				if (this._selectedFigureheads[j].Ship == ship)
				{
					this._selectedFigureheads.RemoveAt(j);
				}
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000A800 File Offset: 0x00008A00
		public void OnUpgradePieceSelected(Ship ship, string shipSlotTag, ShipUpgradePiece piece)
		{
			bool flag = false;
			bool flag2 = ship.GetPieceAtSlot(shipSlotTag) == piece;
			int i = 0;
			while (i < this._selectedShipPieces.Count)
			{
				PortScreenHandler.ShipUpgradePieceInfo shipUpgradePieceInfo = this._selectedShipPieces[i];
				if (shipUpgradePieceInfo.Ship == ship && shipUpgradePieceInfo.ShipSlotTag == shipSlotTag)
				{
					flag = true;
					if (flag2)
					{
						this._selectedShipPieces.RemoveAt(i);
						break;
					}
					this._selectedShipPieces[i] = new PortScreenHandler.ShipUpgradePieceInfo(ship, shipSlotTag, piece);
					break;
				}
				else
				{
					i++;
				}
			}
			if (!flag && !flag2)
			{
				this._selectedShipPieces.Add(new PortScreenHandler.ShipUpgradePieceInfo(ship, shipSlotTag, piece));
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000A898 File Offset: 0x00008A98
		public void OnFigureheadSelected(Ship ship, Figurehead figurehead)
		{
			bool flag = false;
			bool flag2 = figurehead == ship.Figurehead;
			int i = 0;
			while (i < this._selectedFigureheads.Count)
			{
				if (this._selectedFigureheads[i].Ship == ship)
				{
					flag = true;
					if (flag2)
					{
						this._selectedFigureheads.RemoveAt(i);
						break;
					}
					this._selectedFigureheads[i] = new PortScreenHandler.ShipFigureheadInfo(ship, figurehead);
					break;
				}
				else
				{
					i++;
				}
			}
			if (!flag && !flag2)
			{
				this._selectedFigureheads.Add(new PortScreenHandler.ShipFigureheadInfo(ship, figurehead));
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000A91C File Offset: 0x00008B1C
		public void ResetChanges()
		{
			this._shipsToBuy.Clear();
			this._shipsToSell.Clear();
			this._shipsToRename.Clear();
			this._shipsToRepair.Clear();
			this._selectedShipPieces.Clear();
			this._selectedFigureheads.Clear();
			this._shipsToSend.Clear();
			this._leftShips.Clear();
			this._rightShips.Clear();
			this._leftShips.AddRange(this._initialLeftShips);
			this._rightShips.AddRange(this._initialRightShips);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000A9B0 File Offset: 0x00008BB0
		private void ClearCurrentFigurehead(Ship ship)
		{
			Figurehead figurehead = ship.Figurehead;
			for (int i = 0; i < this._selectedFigureheads.Count; i++)
			{
				PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo = this._selectedFigureheads[i];
				if (shipFigureheadInfo.Ship == ship)
				{
					figurehead = shipFigureheadInfo.Figurehead;
					break;
				}
			}
			if (figurehead != null)
			{
				this.OnFigureheadSelected(ship, null);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000AA04 File Offset: 0x00008C04
		private void ReequipPreviousFigurehead(Ship ship)
		{
			Figurehead figurehead = ship.Figurehead;
			bool flag = false;
			for (int i = 0; i < this._selectedFigureheads.Count; i++)
			{
				PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo = this._selectedFigureheads[i];
				if (shipFigureheadInfo.Figurehead == figurehead && shipFigureheadInfo.Ship != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.OnFigureheadSelected(ship, figurehead);
			}
		}

		// Token: 0x040000AF RID: 175
		protected MBReadOnlyList<Ship> _initialLeftShips;

		// Token: 0x040000B0 RID: 176
		protected MBReadOnlyList<Ship> _initialRightShips;

		// Token: 0x040000B1 RID: 177
		private MBList<Ship> _leftShips;

		// Token: 0x040000B2 RID: 178
		private MBList<Ship> _rightShips;

		// Token: 0x040000B3 RID: 179
		private MBList<PortScreenHandler.ShipTradeInfo> _shipsToBuy;

		// Token: 0x040000B4 RID: 180
		private MBList<PortScreenHandler.ShipTradeInfo> _shipsToSell;

		// Token: 0x040000B5 RID: 181
		private MBList<Ship> _shipsToRepair;

		// Token: 0x040000B6 RID: 182
		private MBList<Ship> _shipsToSend;

		// Token: 0x040000B7 RID: 183
		private MBList<PortScreenHandler.ShipRenameInfo> _shipsToRename;

		// Token: 0x040000B8 RID: 184
		private MBList<PortScreenHandler.ShipUpgradePieceInfo> _selectedShipPieces;

		// Token: 0x040000B9 RID: 185
		private MBList<PortScreenHandler.ShipFigureheadInfo> _selectedFigureheads;

		// Token: 0x02000053 RID: 83
		public readonly struct ShipUpgradePieceInfo
		{
			// Token: 0x06000468 RID: 1128 RVA: 0x00013D09 File Offset: 0x00011F09
			public ShipUpgradePieceInfo(Ship ship, string shipSlotTag, ShipUpgradePiece piece)
			{
				this.Ship = ship;
				this.ShipSlotTag = shipSlotTag;
				this.Piece = piece;
			}

			// Token: 0x040001C5 RID: 453
			public readonly Ship Ship;

			// Token: 0x040001C6 RID: 454
			public readonly string ShipSlotTag;

			// Token: 0x040001C7 RID: 455
			public readonly ShipUpgradePiece Piece;
		}

		// Token: 0x02000054 RID: 84
		public readonly struct ShipFigureheadInfo
		{
			// Token: 0x06000469 RID: 1129 RVA: 0x00013D20 File Offset: 0x00011F20
			public ShipFigureheadInfo(Ship ship, Figurehead figurehead)
			{
				this.Ship = ship;
				this.Figurehead = figurehead;
			}

			// Token: 0x040001C8 RID: 456
			public readonly Ship Ship;

			// Token: 0x040001C9 RID: 457
			public readonly Figurehead Figurehead;
		}

		// Token: 0x02000055 RID: 85
		public readonly struct ShipRenameInfo
		{
			// Token: 0x0600046A RID: 1130 RVA: 0x00013D30 File Offset: 0x00011F30
			public ShipRenameInfo(Ship ship, string newName)
			{
				this.Ship = ship;
				this.NewName = newName;
			}

			// Token: 0x040001CA RID: 458
			public readonly Ship Ship;

			// Token: 0x040001CB RID: 459
			public readonly string NewName;
		}

		// Token: 0x02000056 RID: 86
		public readonly struct ShipTradeInfo
		{
			// Token: 0x0600046B RID: 1131 RVA: 0x00013D40 File Offset: 0x00011F40
			public ShipTradeInfo(Ship ship, int price)
			{
				this.Ship = ship;
				this.Price = price;
			}

			// Token: 0x040001CC RID: 460
			public readonly Ship Ship;

			// Token: 0x040001CD RID: 461
			public readonly int Price;
		}
	}
}
