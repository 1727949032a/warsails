using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000E RID: 14
	public class ShipFigureheadSlotVM : ShipUpgradeSlotBaseVM
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000C2 RID: 194 RVA: 0x000072BC File Offset: 0x000054BC
		// (remove) Token: 0x060000C3 RID: 195 RVA: 0x000072F0 File Offset: 0x000054F0
		public static event ShipFigureheadSlotVM.GetCurrentFigureheadDelegate GetCurrentFigurehead;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000C4 RID: 196 RVA: 0x00007324 File Offset: 0x00005524
		// (remove) Token: 0x060000C5 RID: 197 RVA: 0x00007358 File Offset: 0x00005558
		public static event ShipFigureheadSlotVM.GetShipOfFigureheadDelegate GetShipOfFigurehead;

		// Token: 0x060000C6 RID: 198 RVA: 0x0000738C File Offset: 0x0000558C
		public ShipFigureheadSlotVM(Ship ship, TextObject slotName, string shipSlotTag, string slotTypeId, Action<ShipUpgradeSlotBaseVM> onSelected) : base(ship, slotName, shipSlotTag, slotTypeId, onSelected)
		{
			this._initialSelectedFigurehead = this.Ship.Figurehead;
			List<Figurehead> list = MBObjectManager.Instance.GetObjectTypeList<Figurehead>().ToList<Figurehead>();
			List<Figurehead> unlockedFigureheadsByMainHero = Campaign.Current.UnlockedFigureheadsByMainHero;
			this._enabledFigureheads = (((unlockedFigureheadsByMainHero != null) ? unlockedFigureheadsByMainHero.ToList<Figurehead>() : null) ?? new List<Figurehead>());
			if (this._initialSelectedFigurehead != null && !list.Contains(this._initialSelectedFigurehead))
			{
				list.Add(this._initialSelectedFigurehead);
			}
			foreach (Figurehead item in this._enabledFigureheads)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				Figurehead figurehead = list[i];
				ShipFigureheadVM shipFigureheadVM = new ShipFigureheadVM(figurehead, new Action<ShipUpgradePieceBaseVM>(this.OnPieceSelected))
				{
					IsDisabled = !this._enabledFigureheads.Contains(figurehead)
				};
				base.AvailablePieces.Add(shipFigureheadVM);
				if (figurehead == this._initialSelectedFigurehead)
				{
					base.SelectedPiece = shipFigureheadVM;
				}
			}
			base.AvailablePieces.Sort(new ShipUpgradeSlotBaseVM.UpgradePieceComparer());
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000074D4 File Offset: 0x000056D4
		public override void ResetPieces()
		{
			this.UpdateAvailableFigureheads();
			base.IsChanged = false;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000074E3 File Offset: 0x000056E3
		protected override bool GetIsChanged()
		{
			ShipFigureheadVM shipFigureheadVM = base.SelectedPiece as ShipFigureheadVM;
			return ((shipFigureheadVM != null) ? shipFigureheadVM.Figurehead : null) != this._initialSelectedFigurehead;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00007508 File Offset: 0x00005708
		public void UpdateAvailableFigureheads()
		{
			ShipFigureheadSlotVM.<>c__DisplayClass13_0 CS$<>8__locals1 = new ShipFigureheadSlotVM.<>c__DisplayClass13_0();
			ShipFigureheadSlotVM.<>c__DisplayClass13_0 CS$<>8__locals2 = CS$<>8__locals1;
			ShipFigureheadSlotVM.GetCurrentFigureheadDelegate getCurrentFigurehead = ShipFigureheadSlotVM.GetCurrentFigurehead;
			CS$<>8__locals2.currentFigurehead = ((getCurrentFigurehead != null) ? getCurrentFigurehead(this.Ship) : null);
			base.SelectedPiece = base.AvailablePieces.FirstOrDefault(delegate(ShipUpgradePieceBaseVM x)
			{
				ShipFigureheadVM shipFigureheadVM3 = x as ShipFigureheadVM;
				return ((shipFigureheadVM3 != null) ? shipFigureheadVM3.Figurehead : null) == CS$<>8__locals1.currentFigurehead;
			});
			for (int i = 0; i < base.AvailablePieces.Count; i++)
			{
				ShipUpgradePieceBaseVM shipUpgradePieceBaseVM = base.AvailablePieces[i];
				ShipFigureheadVM shipFigureheadVM = shipUpgradePieceBaseVM as ShipFigureheadVM;
				ShipFigureheadVM shipFigureheadVM2 = shipFigureheadVM;
				ShipFigureheadSlotVM.GetShipOfFigureheadDelegate getShipOfFigurehead = ShipFigureheadSlotVM.GetShipOfFigurehead;
				shipFigureheadVM2.EquippedShip = ((getShipOfFigurehead != null) ? getShipOfFigurehead(shipFigureheadVM.Figurehead) : null);
				shipUpgradePieceBaseVM.IsDisabled = ((shipFigureheadVM.EquippedShip != null && shipFigureheadVM.EquippedShip != this.Ship) || (shipFigureheadVM.EquippedShip == null && !this._enabledFigureheads.Contains(shipFigureheadVM.Figurehead)));
			}
			base.UpdateAnyBetterPiecesAvailable();
		}

		// Token: 0x04000043 RID: 67
		private readonly Figurehead _initialSelectedFigurehead;

		// Token: 0x04000044 RID: 68
		private readonly List<Figurehead> _enabledFigureheads;

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x0600043C RID: 1084
		public delegate Figurehead GetCurrentFigureheadDelegate(Ship ship);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000440 RID: 1088
		public delegate Ship GetShipOfFigureheadDelegate(Figurehead figurehead);
	}
}
