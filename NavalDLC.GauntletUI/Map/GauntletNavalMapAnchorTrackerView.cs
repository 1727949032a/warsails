using System;
using NavalDLC.View.Map;
using NavalDLC.ViewModelCollection.Map;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace NavalDLC.GauntletUI.Map
{
	// Token: 0x0200001E RID: 30
	[OverrideView(typeof(NavalMapAnchorTrackerView))]
	public class GauntletNavalMapAnchorTrackerView : MapView
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x000093E9 File Offset: 0x000075E9
		protected override void OnMapConversationStart()
		{
			base.OnMapConversationStart();
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00009405 File Offset: 0x00007605
		protected override void OnMapConversationOver()
		{
			base.OnMapConversationOver();
			if (this._gauntletLayer != null)
			{
				ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00009424 File Offset: 0x00007624
		protected override void CreateLayout()
		{
			base.CreateLayout();
			this._dataSource = new MapAnchorTrackerVM(new Action(this.OnMoveCameraToAnchor));
			this._gauntletLayer = new GauntletLayer("NavalAnchorTracker", 15, false);
			base.Layer = this._gauntletLayer;
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(false, 3);
			this._gauntletLayer.LoadMovie("AnchorTracker", this._dataSource);
			base.MapScreen.AddLayer(base.Layer);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000094A8 File Offset: 0x000076A8
		private void OnMoveCameraToAnchor()
		{
			MobileParty mainParty = MobileParty.MainParty;
			bool flag;
			if (mainParty == null)
			{
				flag = false;
			}
			else
			{
				AnchorPoint anchor = mainParty.Anchor;
				bool? flag2 = (anchor != null) ? new bool?(anchor.IsValid) : null;
				bool flag3 = true;
				flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
			}
			if (flag)
			{
				base.MapScreen.FastMoveCameraToPosition(MobileParty.MainParty.Anchor.Position);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00009510 File Offset: 0x00007710
		protected override void OnFinalize()
		{
			base.OnFinalize();
			this._dataSource.OnFinalize();
			base.MapScreen.RemoveLayer(base.Layer);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00009534 File Offset: 0x00007734
		protected override void OnMapScreenUpdate(float dt)
		{
			base.OnMapScreenUpdate(dt);
			AnchorPoint anchor = MobileParty.MainParty.Anchor;
			float seeingRange = MobileParty.MainParty.SeeingRange;
			float num = anchor.Position.Distance(MobileParty.MainParty.Position);
			float num2 = base.MapScreen.MapCameraView.Camera.Position.Distance(MobileParty.MainParty.GetPositionAsVec3());
			float positionX = -5000f;
			float positionY = -5000f;
			float num3 = -5000f;
			if (anchor != null && anchor.IsValid && !anchor.IsDisabled && (num > seeingRange || num2 >= 110f))
			{
				this.GetAnchorScreenPosition(anchor, out positionX, out positionY, out num3);
			}
			this._dataSource.IsVisible = (num3 >= 0f);
			this._dataSource.PositionX = positionX;
			this._dataSource.PositionY = positionY;
			this._dataSource.PositionW = num3;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00009620 File Offset: 0x00007820
		private void GetAnchorScreenPosition(AnchorPoint anchor, out float screenX, out float screenY, out float screenW)
		{
			Vec3 position = anchor.GetPosition();
			screenX = -5000f;
			screenY = -5000f;
			screenW = -1f;
			MBWindowManager.WorldToScreenInsideUsableArea(base.MapScreen.MapCameraView.Camera, position, ref screenX, ref screenY, ref screenW);
		}

		// Token: 0x04000074 RID: 116
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000075 RID: 117
		private MapAnchorTrackerVM _dataSource;
	}
}
