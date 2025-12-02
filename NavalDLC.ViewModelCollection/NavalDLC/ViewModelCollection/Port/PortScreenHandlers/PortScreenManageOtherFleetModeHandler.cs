using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001E RID: 30
	public class PortScreenManageOtherFleetModeHandler : PortScreenHandler
	{
		// Token: 0x06000211 RID: 529 RVA: 0x0000B421 File Offset: 0x00009621
		public PortScreenManageOtherFleetModeHandler(PartyBase other) : base(other.Ships, MobileParty.MainParty.Ships)
		{
			this._other = other;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000B440 File Offset: 0x00009640
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000B446 File Offset: 0x00009646
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._other;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000B44E File Offset: 0x0000964E
		public override PartyBase GetRightSideOwnerParty()
		{
			return MobileParty.MainParty.Party;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000B45A File Offset: 0x0000965A
		public override TextObject GetLeftRosterName()
		{
			return this._other.Name;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000B467 File Offset: 0x00009667
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			return 0;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000B46A File Offset: 0x0000966A
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000B46D File Offset: 0x0000966D
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000B470 File Offset: 0x00009670
		public override TextObject GetRightRosterName()
		{
			return MobileParty.MainParty.Name;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000B47C File Offset: 0x0000967C
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B480 File Offset: 0x00009680
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				Ship ship = base.ShipsToBuy[i].Ship;
				ChangeShipOwnerAction.ApplyByTransferring(MobileParty.MainParty.Party, ship);
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				Ship ship2 = base.ShipsToSell[j].Ship;
				ChangeShipOwnerAction.ApplyByTransferring(this._other, ship2);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
			if (this._other.Ships.Count == 0 && this._other.IsMobile && this._other.MobileParty.Anchor.IsValid)
			{
				this._other.MobileParty.Anchor.ResetPosition();
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[k];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000B5C4 File Offset: 0x000097C4
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			TextObject name = base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship) ? GameTexts.FindText("str_take_ship_back", null) : GameTexts.FindText("str_port_take_ship", null);
			TextObject tooltip;
			return PortActionInfo.CreateValid(this.CanBuyShip(ship, out tooltip), 0, name, tooltip);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000B628 File Offset: 0x00009828
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			TextObject name = base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship) ? GameTexts.FindText("str_give_ship_back", null) : GameTexts.FindText("str_port_give_ship", null);
			TextObject tooltip;
			return PortActionInfo.CreateValid(this.CanSellShip(ship, out tooltip), 0, name, tooltip);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000B68A File Offset: 0x0000988A
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000B69C File Offset: 0x0000989C
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000B6B5 File Offset: 0x000098B5
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000B6D4 File Offset: 0x000098D4
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000B6F3 File Offset: 0x000098F3
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000B6FC File Offset: 0x000098FC
		private bool CanSellShip(Ship ship, out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			if (base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return false;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				disabledHint = GameTexts.FindText("str_cannot_give_all_ships", null);
				return false;
			}
			return true;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000B764 File Offset: 0x00009964
		private bool CanBuyShip(Ship ship, out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			if (base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return false;
			}
			if (this._other.MobileParty.IsCurrentlyAtSea && this._other.Ships.Count + base.ShipsToSell.Count - base.ShipsToBuy.Count <= 1)
			{
				disabledHint = GameTexts.FindText("str_cannot_take_all_ships", null);
				return false;
			}
			return true;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000B7F0 File Offset: 0x000099F0
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=TsQzdjvd}Take {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=LZsY5SyD}Give {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=Fidoxgd1}Rename {SHIP_NAME} to {NEW_SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToRename[k].Ship.Name).SetTextVariable("NEW_SHIP_NAME", base.ShipsToRename[k].NewName).ToString()));
			}
			return list;
		}

		// Token: 0x040000BE RID: 190
		private readonly PartyBase _other;
	}
}
