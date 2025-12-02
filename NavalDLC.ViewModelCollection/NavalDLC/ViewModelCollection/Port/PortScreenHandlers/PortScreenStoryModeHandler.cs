using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000020 RID: 32
	public class PortScreenStoryModeHandler : PortScreenHandler
	{
		// Token: 0x06000239 RID: 569 RVA: 0x0000BAAE File Offset: 0x00009CAE
		public PortScreenStoryModeHandler(PartyBase leftParty, PartyBase rightParty) : base(leftParty.Ships, rightParty.Ships)
		{
			this._leftParty = leftParty;
			this._rightParty = rightParty;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000BAD0 File Offset: 0x00009CD0
		public override TextObject GetLeftRosterName()
		{
			return this._leftParty.Name;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000BADD File Offset: 0x00009CDD
		public override TextObject GetRightRosterName()
		{
			return this._rightParty.Name;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000BAEA File Offset: 0x00009CEA
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._leftParty;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000BAF2 File Offset: 0x00009CF2
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightParty;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000BAFC File Offset: 0x00009CFC
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			PartyBase partyBase = isRightSideSelling ? this._rightParty : this._leftParty;
			PartyBase partyBase2 = isRightSideSelling ? this._leftParty : this._rightParty;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, partyBase, partyBase2);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000BB45 File Offset: 0x00009D45
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000BB48 File Offset: 0x00009D48
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000BB4C File Offset: 0x00009D4C
		public override int GetTotalGoldCost()
		{
			int num = 0;
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				num += base.ShipsToBuy[i].Price;
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				num -= base.ShipsToSell[j].Price;
			}
			return num;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			if (this.GetTotalGoldCost() > Hero.MainHero.Gold)
			{
				disabledHint = new TextObject("{=RYJdU43V}Not Enough Gold", null);
				return false;
			}
			disabledHint = null;
			return true;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				Ship ship = base.ShipsToBuy[i].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._rightParty, ship);
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				Ship ship2 = base.ShipsToSell[j].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._leftParty, ship2);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
				return;
			}
			if (MobileParty.MainParty.Ships.Count > 0 && !MobileParty.MainParty.Anchor.IsValid && this._leftParty.IsSettlement)
			{
				MobileParty.MainParty.Anchor.SetPosition(this._leftParty.Settlement.PortPosition);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			bool flag = base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToSell.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, false);
			TextObject name = flag ? GameTexts.FindText("str_port_buy_ship_back", null) : GameTexts.FindText("str_port_buy_ship", null);
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000BD58 File Offset: 0x00009F58
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			bool flag = base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToBuy.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, true);
			TextObject name = flag ? GameTexts.FindText("str_port_sell_ship_back", null) : GameTexts.FindText("str_port_sell_ship", null);
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_rename_ship", null), new TextObject("{=i6BBEAXI}You can't rename ships at this stage", null));
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000BDFF File Offset: 0x00009FFF
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=HqraYjwT}You can't repair ships at this stage", null));
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000BE1E File Offset: 0x0000A01E
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=HqraYjwT}You can't repair ships at this stage", null));
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000BE3D File Offset: 0x0000A03D
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_upgrade_ship", null), new TextObject("{=b3eIbvr0}You can't upgrade ships at this stage", null));
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000BE5C File Offset: 0x0000A05C
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000BE64 File Offset: 0x0000A064
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo((float)base.ShipsToBuy[i].Price, new TextObject("{=9AIOcUuH}Buy {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo((float)base.ShipsToSell[j].Price, new TextObject("{=1Yaq0qy1}Sell {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			return list;
		}

		// Token: 0x040000C1 RID: 193
		private readonly PartyBase _leftParty;

		// Token: 0x040000C2 RID: 194
		private readonly PartyBase _rightParty;
	}
}
