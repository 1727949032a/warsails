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
	// Token: 0x0200001D RID: 29
	public class PortScreenManageFleetModeHandler : PortScreenHandler
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0000AF35 File Offset: 0x00009135
		public PortScreenManageFleetModeHandler(TextObject leftSideName, PartyBase rightSide, MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips) : base(initialLeftShips, initialRightShips)
		{
			this._leftSideName = leftSideName;
			this._rightSide = rightSide;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000AF4E File Offset: 0x0000914E
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000AF54 File Offset: 0x00009154
		public override PartyBase GetLeftSideOwnerParty()
		{
			return null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000AF57 File Offset: 0x00009157
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightSide;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000AF5F File Offset: 0x0000915F
		public override TextObject GetLeftRosterName()
		{
			return this._leftSideName;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000AF67 File Offset: 0x00009167
		public override TextObject GetRightRosterName()
		{
			return this._rightSide.Name;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000AF74 File Offset: 0x00009174
		public override int GetTradeCostOfShip(Ship ship, bool isSelling)
		{
			return 0;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000AF77 File Offset: 0x00009177
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000AF7A File Offset: 0x0000917A
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000AF7D File Offset: 0x0000917D
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000AF80 File Offset: 0x00009180
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToSell.Count; i++)
			{
				DestroyShipAction.ApplyByDiscard(base.ShipsToSell[i].Ship);
			}
			for (int j = 0; j < base.ShipsToBuy.Count; j++)
			{
				PortScreenHandler.ShipTradeInfo shipTradeInfo = base.ShipsToBuy[j];
				ChangeShipOwnerAction.ApplyByTransferring(this._rightSide, shipTradeInfo.Ship);
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[k];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
			IFleetManagementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IFleetManagementCampaignBehavior>();
			for (int l = 0; l < base.ShipsToSend.Count; l++)
			{
				campaignBehavior.SendShipToClan(base.ShipsToSend[l], Clan.PlayerClan);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000B0A8 File Offset: 0x000092A8
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			if (base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_take_ship_back", null), null);
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_take_ship", null), null);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000B104 File Offset: 0x00009304
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_discard_ship", null), GameTexts.FindText("str_cannot_give_all_ships", null));
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_discard_ship", null), null);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000B15C File Offset: 0x0000935C
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000B16E File Offset: 0x0000936E
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000B187 File Offset: 0x00009387
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000B1A8 File Offset: 0x000093A8
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			int num = base.ShipsToSend.Count * Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips;
			TextObject tooltip;
			return PortActionInfo.CreateValid(Campaign.Current.Models.FleetManagementModel.CanSendShipToPlayerClan(ship, base.RightShips.Count, num, ref tooltip), 0, GameTexts.FindText("str_port_send_ship_to_clan", null), tooltip);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000B20B File Offset: 0x0000940B
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000B22C File Offset: 0x0000942C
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

		// Token: 0x06000210 RID: 528 RVA: 0x0000B3B4 File Offset: 0x000095B4
		private TextObject GetShipNameConsideringRenames(Ship ship)
		{
			TextObject result = ship.Name;
			if (base.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship))
			{
				result = new TextObject("{=!}" + base.ShipsToRename.First((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship).NewName, null);
			}
			return result;
		}

		// Token: 0x040000BC RID: 188
		private readonly TextObject _leftSideName;

		// Token: 0x040000BD RID: 189
		private readonly PartyBase _rightSide;
	}
}
