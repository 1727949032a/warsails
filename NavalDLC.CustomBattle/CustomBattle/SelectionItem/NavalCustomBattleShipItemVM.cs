using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CustomBattle.CustomBattle.SelectionItem
{
	// Token: 0x02000022 RID: 34
	public class NavalCustomBattleShipItemVM : NavalCustomBattleShipHullItemVM
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007CF4 File Offset: 0x00005EF4
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00007CFC File Offset: 0x00005EFC
		public CustomBattleShip Ship { get; private set; }

		// Token: 0x060001CC RID: 460 RVA: 0x00007D05 File Offset: 0x00005F05
		public NavalCustomBattleShipItemVM(ShipHull shipHull, bool isPlayerShip, Action onUpgraded) : base(shipHull, null)
		{
			this.Ship = new CustomBattleShip(this.ShipHull, isPlayerShip);
			this._onUpgraded = onUpgraded;
			this.CycleTierHint = new HintViewModel(new TextObject("{=zbkzFaWE}Change upgrade tier", null), null);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007D3F File Offset: 0x00005F3F
		public void ExecuteCycleUpgradeTier()
		{
			this.Tier = (this.Tier + 1) % 4;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00007D51 File Offset: 0x00005F51
		public void RandomizeUpgrades()
		{
			this.Tier = MBRandom.RandomInt(0, 4);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007D60 File Offset: 0x00005F60
		private void OnTierSelection()
		{
			if (this.Tier == 0)
			{
				using (Dictionary<string, ShipSlot>.Enumerator enumerator = this.ShipHull.AvailableSlots.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, ShipSlot> keyValuePair = enumerator.Current;
						this.Ship.SetPieceAtSlot(keyValuePair.Key, null);
					}
					goto IL_134;
				}
			}
			IEnumerable<ShipUpgradePiece> source = from x in MBObjectManager.Instance.GetObjectTypeList<ShipUpgradePiece>()
			where !x.NotMerchandise
			select x;
			IEnumerable<ShipUpgradePiece> source2 = from x in source
			where x.RequiredPortLevel == this.Tier
			select x;
			using (Dictionary<string, ShipSlot>.Enumerator enumerator = this.ShipHull.AvailableSlots.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, ShipSlot> slot = enumerator.Current;
					ShipUpgradePiece randomElementInefficiently;
					if (source2.Count<ShipUpgradePiece>() == 0)
					{
						randomElementInefficiently = Extensions.GetRandomElementInefficiently<ShipUpgradePiece>(from x in source
						where x.RequiredPortLevel <= this.Tier && x.DoesPieceMatchSlot(slot.Value)
						select x);
					}
					else
					{
						randomElementInefficiently = Extensions.GetRandomElementInefficiently<ShipUpgradePiece>(from x in source2
						where x.DoesPieceMatchSlot(slot.Value)
						select x);
					}
					this.Ship.SetPieceAtSlot(slot.Key, randomElementInefficiently);
				}
			}
			IL_134:
			Action onUpgraded = this._onUpgraded;
			if (onUpgraded == null)
			{
				return;
			}
			onUpgraded();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007ED0 File Offset: 0x000060D0
		protected override List<TooltipProperty> GetTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(base.Name.ToString(), string.Empty, 0, false, 4096),
				new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", this.ShipHull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, 0),
				new TooltipProperty(new TextObject("{=UbZL2BJQ}Hitpoints", null).ToString(), ((int)this.Ship.MaxHitPoints).ToString(), 0, false, 0)
			};
			int num = this.Ship.TotalCrewCapacity - this.Ship.MainDeckCrewCapacity;
			string text;
			if (num > 0)
			{
				text = new TextObject("{=r2fvxfwZ}{TOTAL} ({MAIN_DECK}+{RESERVE})", null).SetTextVariable("TOTAL", this.Ship.TotalCrewCapacity.ToString()).SetTextVariable("MAIN_DECK", this.Ship.MainDeckCrewCapacity.ToString()).SetTextVariable("RESERVE", num.ToString()).ToString();
			}
			else
			{
				text = this.Ship.TotalCrewCapacity.ToString();
			}
			list.Add(new TooltipProperty(new TextObject("{=oqVVGxgb}Crew Capacity", null).ToString(), text, 0, false, 0));
			List<ShipSlotAndPieceName> shipSlotAndPieceNames = this.Ship.GetShipSlotAndPieceNames();
			if (shipSlotAndPieceNames.Count > 0)
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 1024));
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=zMvUzdKR}Ship Upgrades", null).ToString(), -1, false, 0));
				foreach (ShipSlotAndPieceName shipSlotAndPieceName in shipSlotAndPieceNames)
				{
					list.Add(new TooltipProperty(shipSlotAndPieceName.SlotName, shipSlotAndPieceName.PieceName, 0, false, 0));
				}
			}
			return list;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000080E4 File Offset: 0x000062E4
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x000080EC File Offset: 0x000062EC
		[DataSourceProperty]
		public int Tier
		{
			get
			{
				return this._tier;
			}
			set
			{
				if (value != this._tier)
				{
					this._tier = value;
					base.OnPropertyChangedWithValue(value, "Tier");
					this.OnTierSelection();
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00008110 File Offset: 0x00006310
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00008118 File Offset: 0x00006318
		[DataSourceProperty]
		public HintViewModel CycleTierHint
		{
			get
			{
				return this._cycleTierHint;
			}
			set
			{
				if (value != this._cycleTierHint)
				{
					this._cycleTierHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CycleTierHint");
				}
			}
		}

		// Token: 0x040000CD RID: 205
		private readonly Action _onUpgraded;

		// Token: 0x040000CE RID: 206
		private int _tier;

		// Token: 0x040000CF RID: 207
		private HintViewModel _cycleTierHint;
	}
}
