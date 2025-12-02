using System;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Missions.ShipControl
{
	// Token: 0x02000029 RID: 41
	public class MissionHitPointPropertiesVM : ViewModel
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000360 RID: 864 RVA: 0x000115CA File Offset: 0x0000F7CA
		// (set) Token: 0x06000361 RID: 865 RVA: 0x000115D2 File Offset: 0x0000F7D2
		[DataSourceProperty]
		public bool IsRelevant
		{
			get
			{
				return this._isRelevant;
			}
			set
			{
				if (value != this._isRelevant)
				{
					this._isRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsRelevant");
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000115F0 File Offset: 0x0000F7F0
		// (set) Token: 0x06000363 RID: 867 RVA: 0x000115F8 File Offset: 0x0000F7F8
		[DataSourceProperty]
		public int ActiveHitPoints
		{
			get
			{
				return this._activeHitPoints;
			}
			set
			{
				if (value != this._activeHitPoints)
				{
					this._activeHitPoints = value;
					base.OnPropertyChangedWithValue(value, "ActiveHitPoints");
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00011616 File Offset: 0x0000F816
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0001161E File Offset: 0x0000F81E
		[DataSourceProperty]
		public int MaxHitPoints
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

		// Token: 0x0400014D RID: 333
		private bool _isRelevant;

		// Token: 0x0400014E RID: 334
		private int _activeHitPoints;

		// Token: 0x0400014F RID: 335
		private int _maxHitPoints;
	}
}
