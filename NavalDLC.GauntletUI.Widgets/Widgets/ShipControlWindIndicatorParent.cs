using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x0200000A RID: 10
	public class ShipControlWindIndicatorParent : Widget
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00003115 File Offset: 0x00001315
		public ShipControlWindIndicatorParent(UIContext context) : base(context)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003120 File Offset: 0x00001320
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.WindHandle != null)
			{
				Vec2 vec = this.ProjectedWindDirection.Normalized();
				this.WindHandle.PivotX = 0.5f;
				this.WindHandle.PivotY = 0.5f;
				this.WindHandle.Rotation = Mathf.Atan2(vec.x, vec.y) * 57.295776f - 90f;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003193 File Offset: 0x00001393
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000319B File Offset: 0x0000139B
		[Editor(false)]
		public Widget WindHandle
		{
			get
			{
				return this._windHandle;
			}
			set
			{
				if (value != this._windHandle)
				{
					this._windHandle = value;
					base.OnPropertyChanged<Widget>(value, "WindHandle");
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000031B9 File Offset: 0x000013B9
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000031C1 File Offset: 0x000013C1
		[Editor(false)]
		public string SailState
		{
			get
			{
				return this._sailState;
			}
			set
			{
				if (value != this._sailState)
				{
					this._sailState = value;
					base.OnPropertyChanged<string>(value, "SailState");
					this.SetState(value);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000031EB File Offset: 0x000013EB
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000031F3 File Offset: 0x000013F3
		[Editor(false)]
		public Vec2 ProjectedWindDirection
		{
			get
			{
				return this._projectedWindDirection;
			}
			set
			{
				if (value != this._projectedWindDirection)
				{
					this._projectedWindDirection = value;
					base.OnPropertyChanged(value, "ProjectedWindDirection");
				}
			}
		}

		// Token: 0x04000026 RID: 38
		private Widget _windHandle;

		// Token: 0x04000027 RID: 39
		private string _sailState;

		// Token: 0x04000028 RID: 40
		private Vec2 _projectedWindDirection;
	}
}
