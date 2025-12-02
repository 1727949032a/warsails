using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000027 RID: 39
	public class NavalOrderOfBattleShipItemVM : ViewModel
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x0000EBE4 File Offset: 0x0000CDE4
		public NavalOrderOfBattleShipItemVM(IShipOrigin shipOrigin, Action<NavalOrderOfBattleShipItemVM, bool> onSelected, Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfShip)
		{
			this._onSelected = onSelected;
			this._findFormationOfShip = findFormationOfShip;
			this.ShipOrigin = shipOrigin;
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(shipOrigin.Hull);
			Ship ship;
			this.IsFlagship = ((ship = (this.ShipOrigin as Ship)) != null && ship == NavalUIHelper.GetFlagship(ship.Owner));
			this.Tooltip = new BasicTooltipViewModel(() => this._cachedTooltipProperties);
			this.RefreshValues();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000EC60 File Offset: 0x0000CE60
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ShipName = this.ShipOrigin.Name.ToString();
			if (this.MissionShip != null)
			{
				this.HealthRatio = this.MissionShip.HitPoints / this.MissionShip.MaxHealth;
				this.MainDeckCrewCount = this.MissionShip.Formation.CountOfUnits;
				this.ReserveCrewCount = Mission.Current.GetMissionBehavior<NavalAgentsLogic>().GetReservedTroopsCountOfShip(this.MissionShip);
				this.MainDeckCrewCapacity = this.MissionShip.CrewSizeOnMainDeck;
				this.MainDeckCrewRatio = (float)this.MainDeckCrewCount / (float)(this.MainDeckCrewCapacity + this.ReserveCrewCount);
				this.TotalCrewRatio = (float)(this.MainDeckCrewCount + this.ReserveCrewCount) / (float)(this.MainDeckCrewCapacity + this.ReserveCrewCount);
			}
			else
			{
				this.HealthRatio = this.ShipOrigin.HitPoints / this.ShipOrigin.MaxHitPoints;
				this.MainDeckCrewCount = 0;
				this.ReserveCrewCount = 0;
				this.MainDeckCrewCapacity = this.ShipOrigin.MainDeckCrewCapacity;
				this.MainDeckCrewRatio = 0f;
				this.TotalCrewRatio = 0f;
			}
			this.HealthPercentageAsString = new TextObject("{=gYATKZJp}{NUMBER}%", null).SetTextVariable("NUMBER", ((int)(this.HealthRatio * 100f)).ToString()).ToString();
			this.CrewCountAsString = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", this.MainDeckCrewCount).SetTextVariable("RIGHT", this.MainDeckCrewCapacity).ToString();
			if (this.ReserveCrewCount > 0)
			{
				string text = GameTexts.FindText("str_plus_with_number", null).SetTextVariable("NUMBER", this.ReserveCrewCount).ToString();
				this.ReserveCrewCountAsString = GameTexts.FindText("str_STR_in_parentheses", null).SetTextVariable("STR", text).ToString();
			}
			else
			{
				this.ReserveCrewCountAsString = string.Empty;
			}
			this._cachedTooltipProperties = this.GetTooltip();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000EE55 File Offset: 0x0000D055
		public void ExecuteSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, true);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000EE71 File Offset: 0x0000D071
		public void ExecuteToggleSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, !this.IsSelected);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000EE95 File Offset: 0x0000D095
		public void ExecuteDeselect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, false);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		private List<TooltipProperty> GetTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(this.ShipName, string.Empty, 0, false, 4096)
			};
			if (this.IsDisabled)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=cIpPMkry}You can only change your formation's ship when you are not the general.", null).ToString(), 0, false, 0));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0));
			}
			Ship ship;
			if ((ship = (this.ShipOrigin as Ship)) != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_owner", null).ToString(), ship.Owner.Name.ToString(), 0, false, 0));
				list.Add(new TooltipProperty(new TextObject("{=wEmx6fZi}Hull", null).ToString(), ship.ShipHull.Name.ToString(), 0, false, 0));
			}
			list.Add(new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", this.ShipOrigin.Hull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, 0));
			if (this.MissionShip == null)
			{
				string text = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)this.ShipOrigin.HitPoints).SetTextVariable("RIGHT", (int)this.ShipOrigin.MaxHitPoints).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), text, 0, false, 0));
				list.Add(new TooltipProperty(new TextObject("{=TrbfOCyF}Main Deck Crew Capacity", null).ToString(), this.ShipOrigin.MainDeckCrewCapacity.ToString(), 0, false, 0));
				int num = this.ShipOrigin.TotalCrewCapacity - this.ShipOrigin.MainDeckCrewCapacity;
				if (num > 0)
				{
					list.Add(new TooltipProperty(new TextObject("{=saS6Sub2}Reserve Crew Capacity", null).ToString(), num.ToString(), 0, false, 0));
				}
			}
			else
			{
				string text2 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)this.MissionShip.HitPoints).SetTextVariable("RIGHT", (int)this.MissionShip.MaxHealth).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), text2, 0, false, 0));
				list.Add(new TooltipProperty(new TextObject("{=LfOIa8eh}Troops On Deck", null).ToString(), this.CrewCountAsString, 0, false, 0));
				if (this.ReserveCrewCount > 0)
				{
					string text3 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", this.ReserveCrewCount).SetTextVariable("RIGHT", this.MissionShip.CrewSizeOnLowerDeck).ToString();
					list.Add(new TooltipProperty(new TextObject("{=25fleLuY}Troops In Reserve", null).ToString(), text3, 0, false, 0));
				}
			}
			List<ShipSlotAndPieceName> shipSlotAndPieceNames = this.ShipOrigin.GetShipSlotAndPieceNames();
			if (shipSlotAndPieceNames.Count > 0)
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 1024)
				{
					OnlyShowWhenExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=zMvUzdKR}Ship Upgrades", null).ToString(), -1, false, 0)
				{
					OnlyShowWhenExtended = true
				});
				foreach (ShipSlotAndPieceName shipSlotAndPieceName in shipSlotAndPieceNames)
				{
					list.Add(new TooltipProperty(shipSlotAndPieceName.SlotName, shipSlotAndPieceName.PieceName, 0, false, 0)
					{
						OnlyShowWhenExtended = true
					});
				}
			}
			if (shipSlotAndPieceNames.Count > 0)
			{
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", GameKeyTextExtensions.GetHotKeyGameText(Game.Current.GameTextManager, "MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000F320 File Offset: 0x0000D520
		public bool GetCanBeUnassignedOrMoved()
		{
			if (this.IsDisabled)
			{
				return false;
			}
			Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfShip = this._findFormationOfShip;
			if (findFormationOfShip == null)
			{
				return true;
			}
			NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = findFormationOfShip(this);
			bool? flag;
			if (navalOrderOfBattleFormationItemVM == null)
			{
				flag = null;
			}
			else
			{
				NavalOrderOfBattleHeroItemVM captain = navalOrderOfBattleFormationItemVM.Captain;
				flag = ((captain != null) ? new bool?(captain.IsMainHero) : null);
			}
			bool? flag2 = flag;
			bool flag3 = true;
			return !(flag2.GetValueOrDefault() == flag3 & flag2 != null);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000F38E File Offset: 0x0000D58E
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000F396 File Offset: 0x0000D596
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000F3DA File Offset: 0x0000D5DA
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000F3E2 File Offset: 0x0000D5E2
		[DataSourceProperty]
		public bool IsFlagship
		{
			get
			{
				return this._isFlagship;
			}
			set
			{
				if (value != this._isFlagship)
				{
					this._isFlagship = value;
					base.OnPropertyChangedWithValue(value, "IsFlagship");
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000F400 File Offset: 0x0000D600
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000F408 File Offset: 0x0000D608
		[DataSourceProperty]
		public string PrefabId
		{
			get
			{
				return this._prefabId;
			}
			set
			{
				if (value != this._prefabId)
				{
					this._prefabId = value;
					base.OnPropertyChangedWithValue<string>(value, "PrefabId");
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F42B File Offset: 0x0000D62B
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000F433 File Offset: 0x0000D633
		[DataSourceProperty]
		public string ShipName
		{
			get
			{
				return this._shipName;
			}
			set
			{
				if (value != this._shipName)
				{
					this._shipName = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipName");
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000F456 File Offset: 0x0000D656
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000F45E File Offset: 0x0000D65E
		[DataSourceProperty]
		public float HealthRatio
		{
			get
			{
				return this._healthRatio;
			}
			set
			{
				if (value != this._healthRatio)
				{
					this._healthRatio = value;
					base.OnPropertyChangedWithValue(value, "HealthRatio");
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000F47C File Offset: 0x0000D67C
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000F484 File Offset: 0x0000D684
		[DataSourceProperty]
		public string HealthPercentageAsString
		{
			get
			{
				return this._healthPercentageAsString;
			}
			set
			{
				if (value != this._healthPercentageAsString)
				{
					this._healthPercentageAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "HealthPercentageAsString");
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000F4A7 File Offset: 0x0000D6A7
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000F4AF File Offset: 0x0000D6AF
		[DataSourceProperty]
		public int MainDeckCrewCount
		{
			get
			{
				return this._mainDeckCrewCount;
			}
			set
			{
				if (value != this._mainDeckCrewCount)
				{
					this._mainDeckCrewCount = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewCount");
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000F4CD File Offset: 0x0000D6CD
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000F4D5 File Offset: 0x0000D6D5
		[DataSourceProperty]
		public int ReserveCrewCount
		{
			get
			{
				return this._reserveCrewCount;
			}
			set
			{
				if (value != this._reserveCrewCount)
				{
					this._reserveCrewCount = value;
					base.OnPropertyChangedWithValue(value, "ReserveCrewCount");
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000F4F3 File Offset: 0x0000D6F3
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F4FB File Offset: 0x0000D6FB
		[DataSourceProperty]
		public int MainDeckCrewCapacity
		{
			get
			{
				return this._mainDeckCrewCapacity;
			}
			set
			{
				if (value != this._mainDeckCrewCapacity)
				{
					this._mainDeckCrewCapacity = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewCapacity");
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000F519 File Offset: 0x0000D719
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000F521 File Offset: 0x0000D721
		[DataSourceProperty]
		public string CrewCountAsString
		{
			get
			{
				return this._crewCountAsString;
			}
			set
			{
				if (value != this._crewCountAsString)
				{
					this._crewCountAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "CrewCountAsString");
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000F544 File Offset: 0x0000D744
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000F54C File Offset: 0x0000D74C
		[DataSourceProperty]
		public string ReserveCrewCountAsString
		{
			get
			{
				return this._reserveCrewCountAsString;
			}
			set
			{
				if (value != this._reserveCrewCountAsString)
				{
					this._reserveCrewCountAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "ReserveCrewCountAsString");
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000F56F File Offset: 0x0000D76F
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000F577 File Offset: 0x0000D777
		[DataSourceProperty]
		public float MainDeckCrewRatio
		{
			get
			{
				return this._mainDeckCrewRatio;
			}
			set
			{
				if (value != this._mainDeckCrewRatio)
				{
					this._mainDeckCrewRatio = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewRatio");
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000F595 File Offset: 0x0000D795
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000F59D File Offset: 0x0000D79D
		[DataSourceProperty]
		public float TotalCrewRatio
		{
			get
			{
				return this._totalCrewRatio;
			}
			set
			{
				if (value != this._totalCrewRatio)
				{
					this._totalCrewRatio = value;
					base.OnPropertyChangedWithValue(value, "TotalCrewRatio");
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000F5BB File Offset: 0x0000D7BB
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000F5C3 File Offset: 0x0000D7C3
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x0400010E RID: 270
		public readonly IShipOrigin ShipOrigin;

		// Token: 0x0400010F RID: 271
		public MissionShip MissionShip;

		// Token: 0x04000110 RID: 272
		private readonly Action<NavalOrderOfBattleShipItemVM, bool> _onSelected;

		// Token: 0x04000111 RID: 273
		private readonly Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> _findFormationOfShip;

		// Token: 0x04000112 RID: 274
		private List<TooltipProperty> _cachedTooltipProperties;

		// Token: 0x04000113 RID: 275
		private bool _isDisabled;

		// Token: 0x04000114 RID: 276
		private bool _isSelected;

		// Token: 0x04000115 RID: 277
		private bool _isFlagship;

		// Token: 0x04000116 RID: 278
		private string _prefabId;

		// Token: 0x04000117 RID: 279
		private string _shipName;

		// Token: 0x04000118 RID: 280
		private float _healthRatio;

		// Token: 0x04000119 RID: 281
		private string _healthPercentageAsString;

		// Token: 0x0400011A RID: 282
		private int _mainDeckCrewCount;

		// Token: 0x0400011B RID: 283
		private int _reserveCrewCount;

		// Token: 0x0400011C RID: 284
		private int _mainDeckCrewCapacity;

		// Token: 0x0400011D RID: 285
		private string _crewCountAsString;

		// Token: 0x0400011E RID: 286
		private string _reserveCrewCountAsString;

		// Token: 0x0400011F RID: 287
		private float _mainDeckCrewRatio;

		// Token: 0x04000120 RID: 288
		private float _totalCrewRatio;

		// Token: 0x04000121 RID: 289
		private BasicTooltipViewModel _tooltip;
	}
}
