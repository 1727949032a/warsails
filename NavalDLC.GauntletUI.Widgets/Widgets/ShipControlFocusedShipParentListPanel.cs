using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x02000009 RID: 9
	public class ShipControlFocusedShipParentListPanel : ListPanel
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002E56 File Offset: 0x00001056
		public ShipControlFocusedShipParentListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002E5F File Offset: 0x0000105F
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible)
			{
				this.UpdateScreenPosition();
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002E78 File Offset: 0x00001078
		private void UpdateScreenPosition()
		{
			float num = this.Position.X - base.Size.X / 2f;
			float num2 = this.Position.X + base.Size.X / 2f;
			float num3 = this.Position.Y - base.Size.Y;
			float y = this.Position.Y;
			if (this.WSign <= 0 || num <= 0f || num2 >= base.Context.EventManager.PageSize.X || num3 <= 0f || y >= base.Context.EventManager.PageSize.Y)
			{
				Vec2 vec;
				vec..ctor(num, num3);
				Vector2 vector = base.Context.EventManager.PageSize - base.Size;
				Vec2 vec2 = vector / 2f;
				vec -= vec2;
				if (this.WSign < 0)
				{
					vec *= -1f;
				}
				float num4 = Mathf.Atan2(vec.y, vec.x) - 1.5707964f;
				float num5 = Mathf.Cos(num4);
				float num6 = Mathf.Sin(num4);
				float num7 = num5 / num6;
				Vec2 vec3 = vec2 * 1f;
				vec = ((num5 > 0f) ? new Vec2(-vec3.y / num7, vec2.y) : new Vec2(vec3.y / num7, -vec2.y));
				if (vec.x > vec3.x)
				{
					vec..ctor(vec3.x, -vec3.x * num7);
				}
				else if (vec.x < -vec3.x)
				{
					vec..ctor(-vec3.x, vec3.x * num7);
				}
				vec += vec2;
				base.ScaledPositionXOffset = Mathf.Clamp(vec.x, 0f, vector.X);
				base.ScaledPositionYOffset = Mathf.Clamp(vec.y, 0f, vector.Y);
				return;
			}
			base.ScaledPositionXOffset = num;
			base.ScaledPositionYOffset = num3;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000030C4 File Offset: 0x000012C4
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000030CC File Offset: 0x000012CC
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (this._wSign != value)
				{
					this._wSign = value;
					base.OnPropertyChanged(value, "WSign");
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000030EA File Offset: 0x000012EA
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000030F2 File Offset: 0x000012F2
		[DataSourceProperty]
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x04000024 RID: 36
		private int _wSign;

		// Token: 0x04000025 RID: 37
		private Vec2 _position;
	}
}
