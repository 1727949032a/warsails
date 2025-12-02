using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Map
{
	// Token: 0x0200002E RID: 46
	public class MapAnchorTrackerVM : ViewModel
	{
		// Token: 0x060003BE RID: 958 RVA: 0x0001229E File Offset: 0x0001049E
		public MapAnchorTrackerVM(Action onMoveCameraToPosition)
		{
			this._onMoveCameraToPosition = onMoveCameraToPosition;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000122AD File Offset: 0x000104AD
		public void ExecuteGoToPosition()
		{
			Action onMoveCameraToPosition = this._onMoveCameraToPosition;
			if (onMoveCameraToPosition == null)
			{
				return;
			}
			onMoveCameraToPosition();
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000122BF File Offset: 0x000104BF
		public void ExecuteShowTooltip()
		{
			AnchorPoint anchor = MobileParty.MainParty.Anchor;
			if (anchor != null && anchor.IsValid)
			{
				InformationManager.ShowTooltip(typeof(AnchorPoint), new object[]
				{
					MobileParty.MainParty.Anchor
				});
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000122FB File Offset: 0x000104FB
		public void ExecuteHideTooltip()
		{
			InformationManager.HideTooltip();
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00012302 File Offset: 0x00010502
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0001230A File Offset: 0x0001050A
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				if (value != this._isVisible)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00012328 File Offset: 0x00010528
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00012330 File Offset: 0x00010530
		[DataSourceProperty]
		public float PositionX
		{
			get
			{
				return this._positionX;
			}
			set
			{
				if (value != this._positionX)
				{
					this._positionX = value;
					base.OnPropertyChangedWithValue(value, "PositionX");
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0001234E File Offset: 0x0001054E
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00012356 File Offset: 0x00010556
		[DataSourceProperty]
		public float PositionY
		{
			get
			{
				return this._positionY;
			}
			set
			{
				if (value != this._positionY)
				{
					this._positionY = value;
					base.OnPropertyChangedWithValue(value, "PositionY");
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00012374 File Offset: 0x00010574
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0001237C File Offset: 0x0001057C
		[DataSourceProperty]
		public float PositionW
		{
			get
			{
				return this._positionW;
			}
			set
			{
				if (value != this._positionW)
				{
					this._positionW = value;
					base.OnPropertyChangedWithValue(value, "PositionW");
				}
			}
		}

		// Token: 0x04000176 RID: 374
		private readonly Action _onMoveCameraToPosition;

		// Token: 0x04000177 RID: 375
		private bool _isVisible;

		// Token: 0x04000178 RID: 376
		private float _positionX;

		// Token: 0x04000179 RID: 377
		private float _positionY;

		// Token: 0x0400017A RID: 378
		private float _positionW;
	}
}
