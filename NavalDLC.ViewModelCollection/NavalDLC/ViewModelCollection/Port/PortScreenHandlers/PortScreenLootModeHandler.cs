using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001C RID: 28
	public class PortScreenLootModeHandler : PortScreenHandler
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x0000AA5D File Offset: 0x00008C5D
		public PortScreenLootModeHandler(TextObject leftSideName, PartyBase rightSide, MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips) : base(initialLeftShips, initialRightShips)
		{
			this._leftSideName = leftSideName;
			this._rightSide = rightSide;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000AA76 File Offset: 0x00008C76
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_take_ship", null), null);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000AA8C File Offset: 0x00008C8C
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_discard_ship", null), GameTexts.FindText("str_cannot_give_all_ships", null));
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_discard_ship", null), null);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000AAE4 File Offset: 0x00008CE4
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000AAFD File Offset: 0x00008CFD
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000AB1C File Offset: 0x00008D1C
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000AB3B File Offset: 0x00008D3B
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000AB50 File Offset: 0x00008D50
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			int num = base.ShipsToSend.Count * Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips;
			TextObject tooltip;
			return PortActionInfo.CreateValid(Campaign.Current.Models.FleetManagementModel.CanSendShipToPlayerClan(ship, base.RightShips.Count, num, ref tooltip), 0, GameTexts.FindText("str_port_send_ship_to_clan", null), tooltip);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000ABB3 File Offset: 0x00008DB3
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000ABB9 File Offset: 0x00008DB9
		public override TextObject GetLeftRosterName()
		{
			return this._leftSideName;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000ABC1 File Offset: 0x00008DC1
		public override PartyBase GetLeftSideOwnerParty()
		{
			return null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		public override TextObject GetRightRosterName()
		{
			return this._rightSide.Name;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000ABD1 File Offset: 0x00008DD1
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightSide;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000ABD9 File Offset: 0x00008DD9
		public override int GetTradeCostOfShip(Ship ship, bool isSelling)
		{
			return 0;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000ABDC File Offset: 0x00008DDC
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000ABDF File Offset: 0x00008DDF
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000ABE2 File Offset: 0x00008DE2
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		public override void OnConfirmChanges()
		{
			foreach (PortScreenHandler.ShipTradeInfo shipTradeInfo in base.ShipsToBuy)
			{
				ChangeShipOwnerAction.ApplyByLooting(PartyBase.MainParty, shipTradeInfo.Ship);
			}
			foreach (PortScreenHandler.ShipTradeInfo shipTradeInfo2 in base.ShipsToSell)
			{
				DestroyShipAction.ApplyByDiscard(shipTradeInfo2.Ship);
			}
			IFleetManagementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IFleetManagementCampaignBehavior>();
			for (int i = 0; i < base.ShipsToSend.Count; i++)
			{
				campaignBehavior.SendShipToClan(base.ShipsToSend[i], Clan.PlayerClan);
			}
			for (int j = 0; j < base.ShipsToRename.Count; j++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[j];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000AD40 File Offset: 0x00008F40
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=TsQzdjvd}Take {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=cItrQpwh}Discard {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=Fidoxgd1}Rename {SHIP_NAME} to {NEW_SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToRename[k].Ship.Name).SetTextVariable("NEW_SHIP_NAME", base.ShipsToRename[k].NewName).ToString()));
			}
			for (int l = 0; l < base.ShipsToSend.Count; l++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=L1x30kUJ}Send {SHIP_NAME} to clan", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.ShipsToSend[l])).ToString()));
			}
			return list;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000AEC8 File Offset: 0x000090C8
		private TextObject GetShipNameConsideringRenames(Ship ship)
		{
			TextObject result = ship.Name;
			if (base.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship))
			{
				result = new TextObject("{=!}" + base.ShipsToRename.First((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship).NewName, null);
			}
			return result;
		}

		// Token: 0x040000BA RID: 186
		private readonly TextObject _leftSideName;

		// Token: 0x040000BB RID: 187
		private readonly PartyBase _rightSide;
	}
}
