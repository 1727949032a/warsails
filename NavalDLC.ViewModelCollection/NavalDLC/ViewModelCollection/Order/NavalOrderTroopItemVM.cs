using System;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000024 RID: 36
	public class NavalOrderTroopItemVM : OrderTroopItemVM
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0000D038 File Offset: 0x0000B238
		public NavalOrderTroopItemVM(Formation formation, Action<OrderTroopItemVM> setSelected, Func<Formation, int> getMorale) : base(formation, setSelected, getMorale)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._troopCountTextObj = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null);
			this._healthTextObj = GameTexts.FindText("str_NUMBER_percent", null);
			this.UpdateVisuals();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000D090 File Offset: 0x0000B290
		public override void UpdateVisuals()
		{
			base.UpdateVisuals();
			MissionShip missionShip;
			if (this.Formation != null && this._navalShipsLogic != null && this._navalShipsLogic.GetShip(0, this.Formation.FormationIndex, out missionShip))
			{
				if (string.IsNullOrEmpty(this.PrefabId) || missionShip != this._cachedShip)
				{
					this._cachedShip = missionShip;
					this.HasShip = (this._cachedShip != null);
					MissionShip cachedShip = this._cachedShip;
					this.IsShipActive = (cachedShip != null && cachedShip.HitPoints > 0f);
					this.PrefabId = ((this._cachedShip != null) ? NavalUIHelper.GetPrefabIdOfShipHull(this._cachedShip.ShipOrigin.Hull) : null);
					return;
				}
			}
			else
			{
				this.PrefabId = null;
				this.HasShip = false;
				this._cachedShip = null;
				this.IsShipActive = false;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000D164 File Offset: 0x0000B364
		public override void Update()
		{
			base.Update();
			MissionShip cachedShip = this._cachedShip;
			this.IsShipActive = (cachedShip != null && cachedShip.HitPoints > 0f);
			if (this.IsShipActive)
			{
				this.TroopCountText = this._troopCountTextObj.SetTextVariable("LEFT", this.Formation.CountOfUnits.ToString()).SetTextVariable("RIGHT", this._cachedShip.CrewSizeOnMainDeck.ToString()).ToString();
				this.HealthText = this._healthTextObj.SetTextVariable("NUMBER", ((int)(this._cachedShip.HitPoints / this._cachedShip.MaxHealth * 100f)).ToString()).ToString();
				return;
			}
			this.TroopCountText = this.Formation.CountOfUnits.ToString();
			this.HealthText = this._healthTextObj.SetTextVariable("NUMBER", 0).ToString();
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000D264 File Offset: 0x0000B464
		public override void RefreshTargetedOrderVisual()
		{
			if (!this.IsShipActive)
			{
				base.RefreshTargetedOrderVisual();
				return;
			}
			bool flag = false;
			string currentOrderIconId = null;
			string currentTargetFormationType = null;
			if (this._cachedShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage && this._cachedShip.ShipOrder.TargetShip != null)
			{
				flag = true;
				currentTargetFormationType = "Ship_" + this._cachedShip.ShipOrder.TargetShip.ShipOrigin.Hull.Type.ToString();
				currentOrderIconId = "order_movement_advance";
			}
			if (!flag)
			{
				for (int i = 0; i < base.ActiveOrders.Count; i++)
				{
					OrderItemVM orderItemVM = base.ActiveOrders[i];
					if (orderItemVM.Order.IsTargeted())
					{
						Formation targetFormation = this.Formation.TargetFormation;
						if (targetFormation != null)
						{
							MissionShip missionShip;
							this._navalShipsLogic.GetShip(targetFormation, out missionShip);
							if (missionShip != null)
							{
								currentTargetFormationType = "Ship_" + missionShip.ShipOrigin.Hull.Type.ToString();
							}
							else
							{
								currentTargetFormationType = MissionFormationMarkerTargetVM.GetFormationType(targetFormation.PhysicalClass);
							}
							flag = true;
						}
						currentOrderIconId = orderItemVM.OrderIconId;
					}
				}
			}
			base.HasTarget = flag;
			base.CurrentOrderIconId = currentOrderIconId;
			base.CurrentTargetFormationType = currentTargetFormationType;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000D3AB File Offset: 0x0000B5AB
		public void UpdateClassData(DeploymentFormationClass formationClass)
		{
			this.FormationClassInt = formationClass;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		public override TextObject GetVisibleNameOfFormationForMessage()
		{
			if (this.IsShipActive)
			{
				return this._cachedShip.ShipOrigin.Name;
			}
			return base.GetVisibleNameOfFormationForMessage();
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000D3D5 File Offset: 0x0000B5D5
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000D3DD File Offset: 0x0000B5DD
		[DataSourceProperty]
		public string TroopCountText
		{
			get
			{
				return this._troopCountText;
			}
			set
			{
				if (value != this._troopCountText)
				{
					this._troopCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "TroopCountText");
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000D400 File Offset: 0x0000B600
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000D408 File Offset: 0x0000B608
		[DataSourceProperty]
		public string HealthText
		{
			get
			{
				return this._healthText;
			}
			set
			{
				if (value != this._healthText)
				{
					this._healthText = value;
					base.OnPropertyChangedWithValue<string>(value, "HealthText");
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000D42B File Offset: 0x0000B62B
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000D433 File Offset: 0x0000B633
		[DataSourceProperty]
		public int FormationClassInt
		{
			get
			{
				return this._formationClassInt;
			}
			set
			{
				if (value != this._formationClassInt)
				{
					this._formationClassInt = value;
					base.OnPropertyChangedWithValue(value, "FormationClassInt");
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000D451 File Offset: 0x0000B651
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000D459 File Offset: 0x0000B659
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000D47C File Offset: 0x0000B67C
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000D484 File Offset: 0x0000B684
		[DataSourceProperty]
		public bool HasShip
		{
			get
			{
				return this._hasShip;
			}
			set
			{
				if (value != this._hasShip)
				{
					this._hasShip = value;
					base.OnPropertyChangedWithValue(value, "HasShip");
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000D4A2 File Offset: 0x0000B6A2
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000D4AA File Offset: 0x0000B6AA
		[DataSourceProperty]
		public bool IsShipActive
		{
			get
			{
				return this._isShipActive;
			}
			set
			{
				if (value != this._isShipActive)
				{
					this._isShipActive = value;
					base.OnPropertyChangedWithValue(value, "IsShipActive");
				}
			}
		}

		// Token: 0x040000C7 RID: 199
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x040000C8 RID: 200
		private readonly TextObject _troopCountTextObj;

		// Token: 0x040000C9 RID: 201
		private readonly TextObject _healthTextObj;

		// Token: 0x040000CA RID: 202
		private MissionShip _cachedShip;

		// Token: 0x040000CB RID: 203
		private string _troopCountText;

		// Token: 0x040000CC RID: 204
		private string _healthText;

		// Token: 0x040000CD RID: 205
		private int _formationClassInt = 5;

		// Token: 0x040000CE RID: 206
		private string _prefabId;

		// Token: 0x040000CF RID: 207
		private bool _hasShip;

		// Token: 0x040000D0 RID: 208
		private bool _isShipActive;
	}
}
