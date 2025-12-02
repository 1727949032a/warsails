using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;

namespace NavalDLC.ViewModelCollection.HUD.ShipMarker
{
	// Token: 0x02000036 RID: 54
	public class NavalShipMarkerItemVM : ViewModel
	{
		// Token: 0x060003DF RID: 991 RVA: 0x00012888 File Offset: 0x00010A88
		public NavalShipMarkerItemVM(Formation formation, MissionShip ship)
		{
			this.Formation = formation;
			this.Ship = ship;
			this._formationType = MissionFormationMarkerTargetVM.GetFormationType(this.Formation.RepresentativeClass);
			string str = "Ship_";
			MissionShip ship2 = this.Ship;
			this._shipType = str + ((ship2 != null) ? ship2.ShipOrigin.Hull.Type.ToString() : null);
			if (this.Formation.Team.IsPlayerTeam)
			{
				this.TeamType = 0;
			}
			else if (this.Formation.Team.IsPlayerAlly)
			{
				this.TeamType = 1;
			}
			else
			{
				this.TeamType = 2;
			}
			this.Refresh();
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001293C File Offset: 0x00010B3C
		public void Refresh()
		{
			this.Size = this.Formation.CountOfUnits;
			this.MarkerType = (this.IsShipActive() ? this._shipType : this._formationType);
			this.HitPoints = (this.IsShipActive() ? this.Ship.HitPoints : 0f);
			MissionShip ship = this.Ship;
			this.MaxHitPoints = ((ship != null) ? ship.MaxHealth : 1f);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000129B2 File Offset: 0x00010BB2
		public void SetTargetedState(bool isFocused, bool isTargetingAShip)
		{
			this.IsCenterOfFocus = isFocused;
			this.IsTargetingAShip = isTargetingAShip;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000129C4 File Offset: 0x00010BC4
		public bool IsShipActive()
		{
			return this.Ship != null && !this.Ship.IsDisabled && !this.Ship.IsSinking && !this.Ship.IsRemoved && this.Ship.HitPoints > 0f;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00012A14 File Offset: 0x00010C14
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00012A1C File Offset: 0x00010C1C
		[DataSourceProperty]
		public int TeamType
		{
			get
			{
				return this._teamType;
			}
			set
			{
				if (value != this._teamType)
				{
					this._teamType = value;
					base.OnPropertyChangedWithValue(value, "TeamType");
				}
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00012A3A File Offset: 0x00010C3A
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00012A42 File Offset: 0x00010C42
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00012A60 File Offset: 0x00010C60
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00012A68 File Offset: 0x00010C68
		[DataSourceProperty]
		public bool IsCenterOfFocus
		{
			get
			{
				return this._isCenterOfFocus;
			}
			set
			{
				if (this._isCenterOfFocus != value)
				{
					this._isCenterOfFocus = value;
					base.OnPropertyChangedWithValue(value, "IsCenterOfFocus");
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00012A86 File Offset: 0x00010C86
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x00012A8E File Offset: 0x00010C8E
		[DataSourceProperty]
		public bool IsShipTargetRelevant
		{
			get
			{
				return this._isShipTargetRelevant;
			}
			set
			{
				if (this._isShipTargetRelevant != value)
				{
					this._isShipTargetRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsShipTargetRelevant");
				}
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00012AAC File Offset: 0x00010CAC
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00012AB4 File Offset: 0x00010CB4
		[DataSourceProperty]
		public bool IsTargetingAShip
		{
			get
			{
				return this._isTargetingAShip;
			}
			set
			{
				if (this._isTargetingAShip != value)
				{
					this._isTargetingAShip = value;
					base.OnPropertyChangedWithValue(value, "IsTargetingAShip");
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00012AD2 File Offset: 0x00010CD2
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x00012ADA File Offset: 0x00010CDA
		[DataSourceProperty]
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				if (value != this._size)
				{
					this._size = value;
					base.OnPropertyChangedWithValue(value, "Size");
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00012AF8 File Offset: 0x00010CF8
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00012B00 File Offset: 0x00010D00
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (value != this._wSign)
				{
					this._wSign = value;
					base.OnPropertyChangedWithValue(value, "WSign");
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00012B1E File Offset: 0x00010D1E
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00012B26 File Offset: 0x00010D26
		[DataSourceProperty]
		public float Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (value != this._distance)
				{
					this._distance = value;
					base.OnPropertyChangedWithValue(value, "Distance");
				}
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00012B44 File Offset: 0x00010D44
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00012B4C File Offset: 0x00010D4C
		[DataSourceProperty]
		public int CrewCount
		{
			get
			{
				return this._crewCount;
			}
			set
			{
				if (value != this._crewCount)
				{
					this._crewCount = value;
					base.OnPropertyChangedWithValue(value, "CrewCount");
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00012B6A File Offset: 0x00010D6A
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00012B72 File Offset: 0x00010D72
		[DataSourceProperty]
		public string MarkerType
		{
			get
			{
				return this._markerType;
			}
			set
			{
				if (value != this._markerType)
				{
					this._markerType = value;
					base.OnPropertyChangedWithValue<string>(value, "MarkerType");
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00012B95 File Offset: 0x00010D95
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00012B9D File Offset: 0x00010D9D
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value != this._screenPosition)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00012BC0 File Offset: 0x00010DC0
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00012BC8 File Offset: 0x00010DC8
		[DataSourceProperty]
		public float HitPoints
		{
			get
			{
				return this._hitPoints;
			}
			set
			{
				if (value != this._hitPoints)
				{
					this._hitPoints = value;
					base.OnPropertyChangedWithValue(value, "HitPoints");
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00012BE6 File Offset: 0x00010DE6
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00012BEE File Offset: 0x00010DEE
		[DataSourceProperty]
		public float MaxHitPoints
		{
			get
			{
				return this._maxHitPoints;
			}
			set
			{
				if (value != this._maxHitPoints)
				{
					this._maxHitPoints = value;
					base.OnPropertyChangedWithValue(value, "MaxHitPoints");
				}
			}
		}

		// Token: 0x0400017E RID: 382
		public readonly Formation Formation;

		// Token: 0x0400017F RID: 383
		public readonly MissionShip Ship;

		// Token: 0x04000180 RID: 384
		private readonly string _formationType;

		// Token: 0x04000181 RID: 385
		private readonly string _shipType;

		// Token: 0x04000182 RID: 386
		private int _teamType;

		// Token: 0x04000183 RID: 387
		private bool _isEnabled;

		// Token: 0x04000184 RID: 388
		private bool _isCenterOfFocus;

		// Token: 0x04000185 RID: 389
		private bool _isShipTargetRelevant;

		// Token: 0x04000186 RID: 390
		private bool _isTargetingAShip;

		// Token: 0x04000187 RID: 391
		private int _size;

		// Token: 0x04000188 RID: 392
		private int _wSign;

		// Token: 0x04000189 RID: 393
		private float _distance;

		// Token: 0x0400018A RID: 394
		private string _markerType;

		// Token: 0x0400018B RID: 395
		private Vec2 _screenPosition;

		// Token: 0x0400018C RID: 396
		private int _crewCount;

		// Token: 0x0400018D RID: 397
		private float _hitPoints;

		// Token: 0x0400018E RID: 398
		private float _maxHitPoints;

		// Token: 0x02000075 RID: 117
		public enum TeamTypes
		{
			// Token: 0x04000221 RID: 545
			PlayerTeam,
			// Token: 0x04000222 RID: 546
			PlayerAllyTeam,
			// Token: 0x04000223 RID: 547
			EnemyTeam
		}
	}
}
