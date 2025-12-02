using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x02000005 RID: 5
	public class PortPieceTooltipPropertiesListPanel : ListPanel
	{
		// Token: 0x06000018 RID: 24 RVA: 0x000024EE File Offset: 0x000006EE
		public PortPieceTooltipPropertiesListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002500 File Offset: 0x00000700
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.ChildCount == 0 || !this._isDirty)
			{
				return;
			}
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < base.ChildCount; i++)
			{
				Widget widget = base.Children[i].Children[0];
				Widget widget2 = base.Children[i].Children[1];
				float num3 = widget.Size.X + widget.ScaledMarginLeft + widget.ScaledMarginRight;
				float num4 = widget2.Size.X + widget2.ScaledMarginLeft + widget2.ScaledMarginRight;
				if (num < num3)
				{
					num = num3;
				}
				if (num2 < num4)
				{
					num2 = num4;
				}
			}
			float num5 = 0.5f;
			if (num2 > 0f || num > 0f)
			{
				num5 = num2 / (num2 + num);
			}
			for (int j = 0; j < base.ChildCount; j++)
			{
				Widget widget3 = base.Children[j].Children[0];
				Widget widget4 = base.Children[j].Children[1];
				widget3.WidthSizePolicy = 1;
				widget4.WidthSizePolicy = 0;
				widget4.ScaledSuggestedWidth = base.Size.X * num5;
				widget4.MinWidth = base.Size.X * 1f / 6f * base._inverseScaleToUse;
				widget4.MaxWidth = base.Size.X * 2f / 3f * base._inverseScaleToUse;
				if (widget4.IsHidden)
				{
					(widget3 as TextWidget).Brush.TextHorizontalAlignment = 2;
				}
			}
			this._isDirty = false;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000026B9 File Offset: 0x000008B9
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			this._isDirty = true;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000026C9 File Offset: 0x000008C9
		protected override void OnAfterChildRemoved(Widget child, int previousIndexOfChild)
		{
			base.OnAfterChildRemoved(child, previousIndexOfChild);
			this._isDirty = true;
		}

		// Token: 0x0400000B RID: 11
		private bool _isDirty = true;
	}
}
