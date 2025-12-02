using System;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x02000007 RID: 7
	public class NavalShipHUDVM : ViewModel
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00004D28 File Offset: 0x00002F28
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00004D30 File Offset: 0x00002F30
		[DataSourceProperty]
		public bool IsControllingShip
		{
			get
			{
				return this._isControllingShip;
			}
			set
			{
				if (value != this._isControllingShip)
				{
					this._isControllingShip = value;
					base.OnPropertyChangedWithValue(value, "IsControllingShip");
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00004D4E File Offset: 0x00002F4E
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00004D56 File Offset: 0x00002F56
		[DataSourceProperty]
		public float ShipHealth
		{
			get
			{
				return this._shipHealth;
			}
			set
			{
				if (value != this._shipHealth)
				{
					this._shipHealth = value;
					base.OnPropertyChangedWithValue(value, "ShipHealth");
				}
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00004D74 File Offset: 0x00002F74
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00004D7C File Offset: 0x00002F7C
		[DataSourceProperty]
		public float MaxShipHealth
		{
			get
			{
				return this._maxShipHealth;
			}
			set
			{
				if (value != this._maxShipHealth)
				{
					this._maxShipHealth = value;
					base.OnPropertyChangedWithValue(value, "MaxShipHealth");
				}
			}
		}

		// Token: 0x04000008 RID: 8
		private bool _isControllingShip;

		// Token: 0x04000009 RID: 9
		private float _shipHealth;

		// Token: 0x0400000A RID: 10
		private float _maxShipHealth;
	}
}
