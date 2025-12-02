using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x02000007 RID: 7
	public class PortUpgradesPanelArrowWidget : Widget
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002BBB File Offset: 0x00000DBB
		public PortUpgradesPanelArrowWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002BCF File Offset: 0x00000DCF
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._targetSlot != null)
			{
				this.UpdateAnimation(dt);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002BE8 File Offset: 0x00000DE8
		private void UpdateAnimation(float dt)
		{
			base.VerticalAlignment = 0;
			float y = this._targetSlot.AreaRect.GetCenter().Y;
			float y2 = this.AreaRect.GetCenter().Y;
			float num = y * base._inverseScaleToUse - y2 * base._inverseScaleToUse;
			if (this._currentLerpSpeed > 0f)
			{
				float num2 = MathF.Lerp(0f, num, this._currentLerpSpeed * dt, 1E-05f);
				if (MathF.Abs(num - num2) < 1f)
				{
					this._currentLerpSpeed = -1f;
				}
				else
				{
					this._currentLerpSpeed += 10f * dt;
				}
				num = num2;
			}
			base.PositionYOffset += num;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C99 File Offset: 0x00000E99
		public void SetTargetSlot(Widget targetSlot)
		{
			if (this._targetSlot != targetSlot)
			{
				this._targetSlot = targetSlot;
				this._currentLerpSpeed = 10f;
			}
		}

		// Token: 0x0400001D RID: 29
		private Widget _targetSlot;

		// Token: 0x0400001E RID: 30
		private float _currentLerpSpeed = -1f;
	}
}
