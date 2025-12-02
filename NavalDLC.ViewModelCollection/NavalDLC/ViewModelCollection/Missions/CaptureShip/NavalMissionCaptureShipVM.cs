using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Missions.CaptureShip
{
	// Token: 0x0200002D RID: 45
	public class NavalMissionCaptureShipVM : ViewModel
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x0001219E File Offset: 0x0001039E
		public NavalMissionCaptureShipVM(float totalCaptureTime)
		{
			this.MaxTime = totalCaptureTime;
			this.IsCapturing = false;
			this.RefreshValues();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000121BA File Offset: 0x000103BA
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CaptureShipText = new TextObject("{=5qSIhAfx}Transferring troops and control", null).ToString();
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000121D8 File Offset: 0x000103D8
		public void UpdateCaptureTimer(float timeLeftToCapture)
		{
			this.IsCapturing = (timeLeftToCapture >= 0f);
			if (this.IsCapturing)
			{
				this.CurrentTime = this.MaxTime - timeLeftToCapture;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00012201 File Offset: 0x00010401
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00012209 File Offset: 0x00010409
		[DataSourceProperty]
		public float MaxTime
		{
			get
			{
				return this._maxTime;
			}
			set
			{
				if (value != this._maxTime)
				{
					this._maxTime = value;
					base.OnPropertyChangedWithValue(value, "MaxTime");
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00012227 File Offset: 0x00010427
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0001222F File Offset: 0x0001042F
		[DataSourceProperty]
		public float CurrentTime
		{
			get
			{
				return this._currentTime;
			}
			set
			{
				if (value != this._currentTime)
				{
					this._currentTime = value;
					base.OnPropertyChangedWithValue(value, "CurrentTime");
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0001224D File Offset: 0x0001044D
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00012255 File Offset: 0x00010455
		[DataSourceProperty]
		public string CaptureShipText
		{
			get
			{
				return this._captureShipText;
			}
			set
			{
				if (value != this._captureShipText)
				{
					this._captureShipText = value;
					base.OnPropertyChangedWithValue<string>(value, "CaptureShipText");
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00012278 File Offset: 0x00010478
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00012280 File Offset: 0x00010480
		[DataSourceProperty]
		public bool IsCapturing
		{
			get
			{
				return this._isCapturing;
			}
			set
			{
				if (value != this._isCapturing)
				{
					this._isCapturing = value;
					base.OnPropertyChangedWithValue(value, "IsCapturing");
				}
			}
		}

		// Token: 0x04000172 RID: 370
		private float _maxTime;

		// Token: 0x04000173 RID: 371
		private float _currentTime;

		// Token: 0x04000174 RID: 372
		private string _captureShipText;

		// Token: 0x04000175 RID: 373
		private bool _isCapturing;
	}
}
