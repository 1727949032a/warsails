using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001F RID: 31
	public class PortScreenRestrictedModeHandler : PortScreenHandler
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0000B921 File Offset: 0x00009B21
		public PortScreenRestrictedModeHandler(PartyBase leftOwner, PartyBase rightOwner) : base(leftOwner.Ships, new MBReadOnlyList<Ship>())
		{
			this._leftOwner = leftOwner;
			this._rightOwner = rightOwner;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000B942 File Offset: 0x00009B42
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, this.GetTradeCostOfShip(ship, false), GameTexts.FindText("str_port_buy_ship", null), new TextObject("{=a2oyqIOU}You cannot buy ships when your fleet is away", null));
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000B968 File Offset: 0x00009B68
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, this.GetTradeCostOfShip(ship, true), GameTexts.FindText("str_port_sell_ship", null), new TextObject("{=YCwajsdL}You cannot sell ships when your fleet is away", null));
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000B98E File Offset: 0x00009B8E
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_rename_ship", null), new TextObject("{=xmmYDcyd}You cannot rename ships when your fleet is away", null));
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000B9AD File Offset: 0x00009BAD
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=7ccDIA8H}You cannot repair ships when your fleet is away", null));
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000B9CC File Offset: 0x00009BCC
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=7ccDIA8H}You cannot repair ships when your fleet is away", null));
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000B9EB File Offset: 0x00009BEB
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_upgrade_ship", null), new TextObject("{=5CXQsbqV}You cannot upgrade ships when your fleet is away", null));
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000BA0A File Offset: 0x00009C0A
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000BA12 File Offset: 0x00009C12
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			return true;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000BA1C File Offset: 0x00009C1C
		public override TextObject GetLeftRosterName()
		{
			PartyBase leftOwner = this._leftOwner;
			if (leftOwner == null)
			{
				return null;
			}
			return leftOwner.Name;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BA30 File Offset: 0x00009C30
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			PartyBase partyBase = isRightSideSelling ? this._rightOwner : this._leftOwner;
			PartyBase partyBase2 = isRightSideSelling ? this._leftOwner : this._rightOwner;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, partyBase, partyBase2);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000BA79 File Offset: 0x00009C79
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000BA7C File Offset: 0x00009C7C
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000BA7F File Offset: 0x00009C7F
		public override TextObject GetRightRosterName()
		{
			PartyBase rightOwner = this._rightOwner;
			if (rightOwner == null)
			{
				return null;
			}
			return rightOwner.Name;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000BA92 File Offset: 0x00009C92
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._leftOwner;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000BA9A File Offset: 0x00009C9A
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightOwner;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000BAA2 File Offset: 0x00009CA2
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000BAA5 File Offset: 0x00009CA5
		public override void OnConfirmChanges()
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000BAA7 File Offset: 0x00009CA7
		public override List<PortChangeInfo> GetChanges()
		{
			return new List<PortChangeInfo>();
		}

		// Token: 0x040000BF RID: 191
		private readonly PartyBase _leftOwner;

		// Token: 0x040000C0 RID: 192
		private readonly PartyBase _rightOwner;
	}
}
