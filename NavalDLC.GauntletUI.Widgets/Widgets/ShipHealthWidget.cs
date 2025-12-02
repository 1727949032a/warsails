using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x0200000C RID: 12
	public class ShipHealthWidget : Widget
	{
		// Token: 0x0600005D RID: 93 RVA: 0x000033FE File Offset: 0x000015FE
		public ShipHealthWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003420 File Offset: 0x00001620
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.HealthBar != null && base.IsVisible)
			{
				this.HealthBar.MaxAmount = this.MaxHealth;
				this.HealthBar.InitialAmount = this.Health;
				if (this.ChangeVisualWidget != null && this.HealthBar.ChangeWidget != null)
				{
					this.ChangeVisualWidget.PositionYOffset = -this.HealthBar.ChangeWidget.PositionYOffset;
				}
				if (this.DividerWidget != null && this.DividerVisualWidget != null && this.HealthBar.FillWidget != null)
				{
					this.DividerWidget.PositionYOffset = this.DividerWidget.Size.Y * base._inverseScaleToUse - this.HealthBar.FillWidget.Size.Y * base._inverseScaleToUse;
					this.DividerVisualWidget.PositionYOffset = -this.DividerWidget.PositionYOffset;
				}
				this.AnimateHealthDrop(dt);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003517 File Offset: 0x00001717
		private void OnHealthDrop(int previousValue)
		{
			if (this._smoothedCurrentAmount == (float)previousValue)
			{
				this._animationStartHealth = (float)previousValue;
			}
			else
			{
				this._animationStartHealth = this._smoothedCurrentAmount;
			}
			this._currentAmountAnimationDelta = 0f;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003544 File Offset: 0x00001744
		private void AnimateHealthDrop(float dt)
		{
			if (this._currentAmountAnimationDelta < this.AnimationDelay + this.AnimationDuration)
			{
				this._currentAmountAnimationDelta += dt;
				float num = MathF.Clamp((this._currentAmountAnimationDelta - this.AnimationDelay) / this.AnimationDuration, 0f, 1f);
				num = AnimationInterpolation.Ease(2, 0, num);
				this._smoothedCurrentAmount = MathF.Lerp(this._animationStartHealth, (float)this.Health, num, 1E-05f);
			}
			else
			{
				this._smoothedCurrentAmount = (float)this.Health;
			}
			this.HealthBar.CurrentAmount = (int)this._smoothedCurrentAmount;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000035E0 File Offset: 0x000017E0
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000035E8 File Offset: 0x000017E8
		[Editor(false)]
		public int Health
		{
			get
			{
				return this._health;
			}
			set
			{
				if (this._health != value)
				{
					int health = this._health;
					this._health = value;
					base.OnPropertyChanged(value, "Health");
					if (this._health < health)
					{
						this.OnHealthDrop(health);
					}
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003628 File Offset: 0x00001828
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003630 File Offset: 0x00001830
		[Editor(false)]
		public int MaxHealth
		{
			get
			{
				return this._maxHealth;
			}
			set
			{
				if (this._maxHealth != value)
				{
					this._maxHealth = value;
					base.OnPropertyChanged(value, "MaxHealth");
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000364E File Offset: 0x0000184E
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003656 File Offset: 0x00001856
		[Editor(false)]
		public FillBarVerticalWidget HealthBar
		{
			get
			{
				return this._healthBar;
			}
			set
			{
				if (this._healthBar != value)
				{
					this._healthBar = value;
					base.OnPropertyChanged<FillBarVerticalWidget>(value, "HealthBar");
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003674 File Offset: 0x00001874
		// (set) Token: 0x06000068 RID: 104 RVA: 0x0000367C File Offset: 0x0000187C
		[Editor(false)]
		public Widget ChangeVisualWidget
		{
			get
			{
				return this._changeVisualWidget;
			}
			set
			{
				if (this._changeVisualWidget != value)
				{
					this._changeVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "ChangeVisualWidget");
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000369A File Offset: 0x0000189A
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000036A2 File Offset: 0x000018A2
		[Editor(false)]
		public Widget DividerWidget
		{
			get
			{
				return this._dividerWidget;
			}
			set
			{
				if (this._dividerWidget != value)
				{
					this._dividerWidget = value;
					base.OnPropertyChanged<Widget>(value, "DividerWidget");
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000036C0 File Offset: 0x000018C0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000036C8 File Offset: 0x000018C8
		[Editor(false)]
		public Widget DividerVisualWidget
		{
			get
			{
				return this._dividerVisualWidget;
			}
			set
			{
				if (this._dividerVisualWidget != value)
				{
					this._dividerVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "DividerVisualWidget");
				}
			}
		}

		// Token: 0x0400002C RID: 44
		public float AnimationDelay = 0.2f;

		// Token: 0x0400002D RID: 45
		public float AnimationDuration = 0.8f;

		// Token: 0x0400002E RID: 46
		private float _animationStartHealth;

		// Token: 0x0400002F RID: 47
		private float _smoothedCurrentAmount;

		// Token: 0x04000030 RID: 48
		private float _currentAmountAnimationDelta;

		// Token: 0x04000031 RID: 49
		private int _health;

		// Token: 0x04000032 RID: 50
		private int _maxHealth;

		// Token: 0x04000033 RID: 51
		private FillBarVerticalWidget _healthBar;

		// Token: 0x04000034 RID: 52
		private Widget _changeVisualWidget;

		// Token: 0x04000035 RID: 53
		private Widget _dividerWidget;

		// Token: 0x04000036 RID: 54
		private Widget _dividerVisualWidget;
	}
}
