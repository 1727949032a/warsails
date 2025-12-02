using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x0200000B RID: 11
	public class ShipFireContainerWidget : Widget
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00003216 File Offset: 0x00001416
		public ShipFireContainerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003220 File Offset: 0x00001420
		private void OnFireDamageUpdated()
		{
			if (base.ChildCount > 0)
			{
				float num = (this.MaxFireHitPoints != 0) ? ((float)(this.MaxFireHitPoints - this.FireHitPoints) / (float)this.MaxFireHitPoints * 100f) : 100f;
				num = MathF.Clamp(num, 0f, 100f);
				num = (float)MathF.Floor(num);
				float num2 = (float)(100 / base.ChildCount);
				for (int i = 0; i < base.ChildCount; i++)
				{
					float num3 = (num - (float)i * num2) / num2;
					num3 = MathF.Clamp(num3, 0f, 1f);
					Widget child = base.GetChild(i);
					if (num3 == 0f)
					{
						if (num == 0f)
						{
							child.SetState("Disabled");
						}
						else
						{
							child.SetState("Inactive");
						}
					}
					else if (num3 < 1f)
					{
						child.SetState("Default");
					}
					else if (num == 100f)
					{
						child.SetState("FastBurning");
					}
					else
					{
						child.SetState("SlowBurning");
					}
					FillBarVerticalWidget fillBarVerticalWidget;
					if ((fillBarVerticalWidget = (child as FillBarVerticalWidget)) != null)
					{
						fillBarVerticalWidget.InitialAmountAsFloat = num3;
						fillBarVerticalWidget.MaxAmountAsFloat = 1f;
					}
				}
				if (num == 100f)
				{
					Widget compassCenterWidget = this.CompassCenterWidget;
					if (compassCenterWidget == null)
					{
						return;
					}
					compassCenterWidget.SetState("Burning");
					return;
				}
				else
				{
					Widget compassCenterWidget2 = this.CompassCenterWidget;
					if (compassCenterWidget2 == null)
					{
						return;
					}
					compassCenterWidget2.SetState("Default");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000337A File Offset: 0x0000157A
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003382 File Offset: 0x00001582
		[Editor(false)]
		public int FireHitPoints
		{
			get
			{
				return this._fireHitPoints;
			}
			set
			{
				if (this._fireHitPoints != value)
				{
					this._fireHitPoints = value;
					base.OnPropertyChanged(value, "FireHitPoints");
					this.OnFireDamageUpdated();
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000033A6 File Offset: 0x000015A6
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000033AE File Offset: 0x000015AE
		[Editor(false)]
		public int MaxFireHitPoints
		{
			get
			{
				return this._maxFireHitPoints;
			}
			set
			{
				if (this._maxFireHitPoints != value)
				{
					this._maxFireHitPoints = value;
					base.OnPropertyChanged(value, "MaxFireHitPoints");
					this.OnFireDamageUpdated();
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000033D2 File Offset: 0x000015D2
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000033DA File Offset: 0x000015DA
		[Editor(false)]
		public Widget CompassCenterWidget
		{
			get
			{
				return this._compassCenterWidget;
			}
			set
			{
				if (this._compassCenterWidget != value)
				{
					this._compassCenterWidget = value;
					base.OnPropertyChanged<Widget>(value, "CompassCenterWidget");
					this.OnFireDamageUpdated();
				}
			}
		}

		// Token: 0x04000029 RID: 41
		private int _fireHitPoints;

		// Token: 0x0400002A RID: 42
		private int _maxFireHitPoints;

		// Token: 0x0400002B RID: 43
		private Widget _compassCenterWidget;
	}
}
