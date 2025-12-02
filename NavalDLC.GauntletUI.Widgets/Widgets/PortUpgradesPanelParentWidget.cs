using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x02000008 RID: 8
	public class PortUpgradesPanelParentWidget : Widget
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002CB6 File Offset: 0x00000EB6
		public PortUpgradesPanelParentWidget(UIContext context) : base(context)
		{
			base.IsVisible = false;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002CD0 File Offset: 0x00000ED0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isFirstFrame)
			{
				this._fullMarginLeft = base.MarginLeft;
				this._isFirstFrame = false;
			}
			if (this.VisibilityCondition)
			{
				base.IsVisible = true;
				if (this._visibilityAnimationTimer < this._visibilityAnimationDuration)
				{
					float ratio = AnimationInterpolation.Ease(3, 4, MathF.Clamp(this._visibilityAnimationTimer / this._visibilityAnimationDuration, 0f, 1f));
					this.UpdateAnimation(ratio);
					this._visibilityAnimationTimer += dt;
					return;
				}
				this._visibilityAnimationTimer = this._visibilityAnimationDuration;
				this.UpdateAnimation(1f);
				return;
			}
			else
			{
				if (this._visibilityAnimationTimer > 0f)
				{
					float ratio2 = AnimationInterpolation.Ease(3, 4, MathF.Clamp(this._visibilityAnimationTimer / this._visibilityAnimationDuration, 0f, 1f));
					this.UpdateAnimation(ratio2);
					this._visibilityAnimationTimer -= dt;
					return;
				}
				this._visibilityAnimationTimer = 0f;
				this.UpdateAnimation(0f);
				base.IsVisible = false;
				return;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002DD2 File Offset: 0x00000FD2
		private void UpdateAnimation(float ratio)
		{
			base.MarginLeft = MathF.Lerp(this._fullMarginLeft / 2f, this._fullMarginLeft, ratio, 1E-05f);
			GauntletExtensions.SetGlobalAlphaRecursively(this, ratio * base.ParentWidget.AlphaFactor);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002E0A File Offset: 0x0000100A
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002E12 File Offset: 0x00001012
		[Editor(false)]
		public bool VisibilityCondition
		{
			get
			{
				return this._visibilityCondition;
			}
			set
			{
				if (value != this._visibilityCondition)
				{
					this._visibilityCondition = value;
					base.OnPropertyChanged(value, "VisibilityCondition");
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002E30 File Offset: 0x00001030
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002E38 File Offset: 0x00001038
		[Editor(false)]
		public float VisibilityAnimationDuration
		{
			get
			{
				return this._visibilityAnimationDuration;
			}
			set
			{
				if (value != this._visibilityAnimationDuration)
				{
					this._visibilityAnimationDuration = value;
					base.OnPropertyChanged(value, "VisibilityAnimationDuration");
				}
			}
		}

		// Token: 0x0400001F RID: 31
		private bool _isFirstFrame = true;

		// Token: 0x04000020 RID: 32
		private float _visibilityAnimationTimer;

		// Token: 0x04000021 RID: 33
		private float _fullMarginLeft;

		// Token: 0x04000022 RID: 34
		private bool _visibilityCondition;

		// Token: 0x04000023 RID: 35
		private float _visibilityAnimationDuration;
	}
}
