using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x0200000D RID: 13
	public class ShipThumbnailWidget : Widget
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000036E8 File Offset: 0x000018E8
		public ShipThumbnailWidget(UIContext context) : base(context)
		{
			base.ClipContents = true;
			base.DoNotPassEventsToChildren = true;
			base.UpdateChildrenStates = true;
			this._childWidget = new BrushWidget(context)
			{
				IsVisible = false,
				WidthSizePolicy = 0,
				HeightSizePolicy = 0,
				HorizontalAlignment = 1,
				VerticalAlignment = 1
			};
			base.AddChild(this._childWidget);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000374C File Offset: 0x0000194C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.Size != this._previousSize)
			{
				this._previousSize = base.Size;
				this._shouldUpdateSprite = true;
			}
			if (this._shouldUpdateSprite && (base.Size.X != 0f || base.WidthSizePolicy == 2) && (base.Size.Y != 0f || base.HeightSizePolicy == 2))
			{
				this._shouldUpdateSprite = false;
				this.UpdateSprite();
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000037DC File Offset: 0x000019DC
		private void UpdateSprite()
		{
			object obj;
			if (!string.IsNullOrEmpty(this.PrefabId))
			{
				Brush spriteBrush = this.SpriteBrush;
				if (spriteBrush == null)
				{
					obj = null;
				}
				else
				{
					BrushLayer layer = spriteBrush.GetLayer(this.PrefabId);
					obj = ((layer != null) ? layer.Sprite : null);
				}
			}
			else
			{
				obj = null;
			}
			object obj2;
			if ((obj2 = obj) == null)
			{
				Brush spriteBrush2 = this.SpriteBrush;
				if (spriteBrush2 == null)
				{
					obj2 = null;
				}
				else
				{
					BrushLayer defaultLayer = spriteBrush2.DefaultLayer;
					obj2 = ((defaultLayer != null) ? defaultLayer.Sprite : null);
				}
			}
			Sprite sprite = obj2;
			this._childWidget.Brush.DefaultLayer.Sprite = sprite;
			if (sprite != null)
			{
				this._childWidget.IsVisible = true;
				float num;
				float num2;
				if (base.WidthSizePolicy == 2 && base.HeightSizePolicy == 2)
				{
					num = (float)sprite.Width;
					num2 = (float)sprite.Height;
				}
				else if (base.WidthSizePolicy == 2)
				{
					num2 = base.Size.Y * base._inverseScaleToUse;
					num = num2 * (float)sprite.Width / (float)sprite.Height;
				}
				else if (base.HeightSizePolicy == 2)
				{
					num = base.Size.X * base._inverseScaleToUse;
					num2 = num * (float)sprite.Height / (float)sprite.Width;
				}
				else
				{
					float num3 = base.Size.X * base._inverseScaleToUse;
					float num4 = base.Size.Y * base._inverseScaleToUse;
					float val = num3 / (float)sprite.Width;
					float val2 = num4 / (float)sprite.Height;
					float num5 = Math.Max(val, val2);
					num = (float)sprite.Width * num5;
					num2 = (float)sprite.Height * num5;
				}
				this._childWidget.SuggestedWidth = num;
				this._childWidget.SuggestedHeight = num2;
				return;
			}
			this._childWidget.IsVisible = false;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003972 File Offset: 0x00001B72
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000397A File Offset: 0x00001B7A
		[Editor(false)]
		public string PrefabId
		{
			get
			{
				return this._prefabId;
			}
			set
			{
				if (this._prefabId != value)
				{
					this._prefabId = value;
					base.OnPropertyChanged<string>(value, "PrefabId");
					this._shouldUpdateSprite = true;
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000039A4 File Offset: 0x00001BA4
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000039AC File Offset: 0x00001BAC
		[Editor(false)]
		public Brush SpriteBrush
		{
			get
			{
				return this._spriteBrush;
			}
			set
			{
				if (this._spriteBrush != value)
				{
					this._spriteBrush = value;
					base.OnPropertyChanged<Brush>(value, "SpriteBrush");
					this._shouldUpdateSprite = true;
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000039D1 File Offset: 0x00001BD1
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000039D9 File Offset: 0x00001BD9
		[Editor(false)]
		public Brush StyleBrush
		{
			get
			{
				return this._styleBrush;
			}
			set
			{
				if (this._styleBrush != value)
				{
					this._styleBrush = value;
					base.OnPropertyChanged<Brush>(value, "StyleBrush");
					this._childWidget.Brush = value;
					this._shouldUpdateSprite = true;
				}
			}
		}

		// Token: 0x04000037 RID: 55
		private readonly BrushWidget _childWidget;

		// Token: 0x04000038 RID: 56
		private bool _shouldUpdateSprite;

		// Token: 0x04000039 RID: 57
		private Vec2 _previousSize;

		// Token: 0x0400003A RID: 58
		private string _prefabId;

		// Token: 0x0400003B RID: 59
		private Brush _spriteBrush;

		// Token: 0x0400003C RID: 60
		private Brush _styleBrush;
	}
}
