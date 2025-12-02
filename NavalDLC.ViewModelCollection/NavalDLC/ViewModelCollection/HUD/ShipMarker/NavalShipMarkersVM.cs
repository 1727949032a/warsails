using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.HUD.ShipMarker
{
	// Token: 0x02000037 RID: 55
	public class NavalShipMarkersVM : ViewModel
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x00012C0C File Offset: 0x00010E0C
		public NavalShipMarkersVM(Mission mission)
		{
			this._mission = mission;
			this._comparer = new NavalShipMarkersVM.ShipMarkerDistanceComparer();
			this.ShipMarkers = new MBBindingList<NavalShipMarkerItemVM>();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012C34 File Offset: 0x00010E34
		public void RefreshShipMarkers()
		{
			if (this._navalShipsLogic == null)
			{
				this._navalShipsLogic = this._mission.GetMissionBehavior<NavalShipsLogic>();
			}
			if (this._navalShipsLogic == null)
			{
				this.ShipMarkers.Clear();
				return;
			}
			List<Formation> allFormations = this._mission.Teams.SelectMany((Team x) => x.FormationsIncludingSpecialAndEmpty).ToList<Formation>();
			MBList<NavalShipMarkerItemVM> mblist;
			MBList<NavalShipMarkerItemVM> mblist2;
			this.GetShipChanges(allFormations, this.ShipMarkers, out mblist, out mblist2);
			for (int i = 0; i < mblist.Count; i++)
			{
				NavalShipMarkerItemVM item = mblist[i];
				this.ShipMarkers.Remove(item);
			}
			for (int j = 0; j < mblist2.Count; j++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = mblist2[j];
				this.ShipMarkers.Add(navalShipMarkerItemVM);
				navalShipMarkerItemVM.IsEnabled = this.IsEnabled;
				navalShipMarkerItemVM.IsShipTargetRelevant = this.IsShipTargetingRelevant;
			}
			this.ShipMarkers.Sort(this._comparer);
			for (int k = 0; k < this.ShipMarkers.Count; k++)
			{
				this.ShipMarkers[k].Refresh();
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012D60 File Offset: 0x00010F60
		private void GetShipChanges(List<Formation> allFormations, MBBindingList<NavalShipMarkerItemVM> activeMarkers, out MBList<NavalShipMarkerItemVM> markersToRemove, out MBList<NavalShipMarkerItemVM> markersToAdd)
		{
			markersToAdd = new MBList<NavalShipMarkerItemVM>();
			markersToRemove = new MBList<NavalShipMarkerItemVM>();
			List<ValueTuple<Formation, MissionShip>> list = new List<ValueTuple<Formation, MissionShip>>();
			for (int i = 0; i < allFormations.Count; i++)
			{
				Formation formation = allFormations[i];
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation, out missionShip);
				if ((missionShip != null || formation.CountOfUnits > 0) && (missionShip == null || (!missionShip.IsDisabled && !missionShip.IsRemoved)))
				{
					list.Add(new ValueTuple<Formation, MissionShip>(formation, missionShip));
				}
			}
			for (int j = 0; j < activeMarkers.Count; j++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = activeMarkers[j];
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					Formation item = list[k].Item1;
					MissionShip item2 = list[k].Item2;
					if (item == navalShipMarkerItemVM.Formation && item2 == navalShipMarkerItemVM.Ship)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					markersToRemove.Add(navalShipMarkerItemVM);
				}
			}
			for (int l = 0; l < list.Count; l++)
			{
				Formation item3 = list[l].Item1;
				MissionShip item4 = list[l].Item2;
				bool flag2 = false;
				for (int m = 0; m < activeMarkers.Count; m++)
				{
					NavalShipMarkerItemVM navalShipMarkerItemVM2 = activeMarkers[m];
					if (navalShipMarkerItemVM2.Formation == item3 && navalShipMarkerItemVM2.Ship == item4)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					markersToAdd.Add(new NavalShipMarkerItemVM(item3, item4));
				}
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012ED4 File Offset: 0x000110D4
		public void UpdateCrewCounts()
		{
			for (int i = 0; i < this.ShipMarkers.Count; i++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = this.ShipMarkers[i];
				navalShipMarkerItemVM.CrewCount = navalShipMarkerItemVM.Formation.CountOfUnits;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00012F13 File Offset: 0x00011113
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00012F1C File Offset: 0x0001111C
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
					for (int i = 0; i < this.ShipMarkers.Count; i++)
					{
						this.ShipMarkers[i].IsEnabled = value;
					}
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00012F6D File Offset: 0x0001116D
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00012F78 File Offset: 0x00011178
		[DataSourceProperty]
		public bool IsShipTargetingRelevant
		{
			get
			{
				return this._isShipTargetingRelevant;
			}
			set
			{
				if (value != this._isShipTargetingRelevant)
				{
					this._isShipTargetingRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsShipTargetingRelevant");
					for (int i = 0; i < this.ShipMarkers.Count; i++)
					{
						this.ShipMarkers[i].IsShipTargetRelevant = value;
					}
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00012FC9 File Offset: 0x000111C9
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00012FD1 File Offset: 0x000111D1
		[DataSourceProperty]
		public MBBindingList<NavalShipMarkerItemVM> ShipMarkers
		{
			get
			{
				return this._shipMarkers;
			}
			set
			{
				if (value != this._shipMarkers)
				{
					this._shipMarkers = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalShipMarkerItemVM>>(value, "ShipMarkers");
				}
			}
		}

		// Token: 0x0400018F RID: 399
		private readonly Mission _mission;

		// Token: 0x04000190 RID: 400
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000191 RID: 401
		private readonly NavalShipMarkersVM.ShipMarkerDistanceComparer _comparer;

		// Token: 0x04000192 RID: 402
		private bool _isEnabled;

		// Token: 0x04000193 RID: 403
		private bool _isShipTargetingRelevant;

		// Token: 0x04000194 RID: 404
		private MBBindingList<NavalShipMarkerItemVM> _shipMarkers;

		// Token: 0x02000076 RID: 118
		public class ShipMarkerDistanceComparer : IComparer<NavalShipMarkerItemVM>
		{
			// Token: 0x060004DC RID: 1244 RVA: 0x00014310 File Offset: 0x00012510
			public int Compare(NavalShipMarkerItemVM x, NavalShipMarkerItemVM y)
			{
				return y.Distance.CompareTo(x.Distance);
			}
		}
	}
}
