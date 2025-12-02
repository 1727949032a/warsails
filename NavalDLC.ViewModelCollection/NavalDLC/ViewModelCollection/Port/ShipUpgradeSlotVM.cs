using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000018 RID: 24
	public class ShipUpgradeSlotVM : ShipUpgradeSlotBaseVM
	{
		// Token: 0x060001AF RID: 431 RVA: 0x00009EC8 File Offset: 0x000080C8
		public ShipUpgradeSlotVM(Ship ship, TextObject slotName, string shipSlotTag, string slotTypeId, Action<ShipUpgradeSlotBaseVM> onSelected) : base(ship, slotName, shipSlotTag, slotTypeId, onSelected)
		{
			this._initialSelectedPiece = this.Ship.GetPieceAtSlot(this.ShipSlotTag);
			List<ShipUpgradePiece> list = (from x in MBObjectManager.Instance.GetObjectTypeList<ShipUpgradePiece>()
			where !x.NotMerchandise && x.DoesPieceMatchSlot(this.Ship.ShipHull.AvailableSlots[this.ShipSlotTag])
			select x).ToList<ShipUpgradePiece>();
			List<ShipUpgradePiece> list2 = new List<ShipUpgradePiece>();
			Settlement currentSettlement = Settlement.CurrentSettlement;
			if (((currentSettlement != null) ? currentSettlement.Town : null) != null)
			{
				list2 = (from x in Settlement.CurrentSettlement.Town.GetAvailableShipUpgradePieces()
				where x.DoesPieceMatchSlot(this.Ship.ShipHull.AvailableSlots[this.ShipSlotTag])
				select x).ToList<ShipUpgradePiece>();
			}
			if (this._initialSelectedPiece != null && !list.Contains(this._initialSelectedPiece))
			{
				list.Add(this._initialSelectedPiece);
			}
			if (this._initialSelectedPiece != null && !list2.Contains(this._initialSelectedPiece))
			{
				list2.Add(this._initialSelectedPiece);
			}
			for (int i = 0; i < list.Count; i++)
			{
				ShipUpgradePiece shipUpgradePiece = list[i];
				ShipUpgradePieceVM shipUpgradePieceVM;
				(shipUpgradePieceVM = new ShipUpgradePieceVM(shipUpgradePiece, this.Ship, new Action<ShipUpgradePieceBaseVM>(this.OnPieceSelected))).IsDisabled = !list2.Contains(shipUpgradePiece);
				ShipUpgradePieceVM shipUpgradePieceVM2 = shipUpgradePieceVM;
				base.AvailablePieces.Add(shipUpgradePieceVM2);
				if (shipUpgradePiece == this._initialSelectedPiece)
				{
					base.SelectedPiece = shipUpgradePieceVM2;
				}
			}
			base.AvailablePieces.Sort(new ShipUpgradeSlotBaseVM.UpgradePieceComparer());
			base.UpdateAnyBetterPiecesAvailable();
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A015 File Offset: 0x00008215
		public override void ResetPieces()
		{
			base.SelectedPiece = base.AvailablePieces.FirstOrDefault(delegate(ShipUpgradePieceBaseVM x)
			{
				ShipUpgradePieceVM shipUpgradePieceVM = x as ShipUpgradePieceVM;
				return ((shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null) == this._initialSelectedPiece;
			});
			base.IsChanged = false;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000A03B File Offset: 0x0000823B
		protected override bool GetIsChanged()
		{
			ShipUpgradePieceVM shipUpgradePieceVM = base.SelectedPiece as ShipUpgradePieceVM;
			return ((shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null) != this._initialSelectedPiece;
		}

		// Token: 0x040000A7 RID: 167
		private readonly ShipUpgradePiece _initialSelectedPiece;
	}
}
