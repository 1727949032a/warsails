using System;
using NavalDLC.Storyline;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x02000024 RID: 36
	public class NavalStorylinePirateBattleMissionView : MissionView
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00007895 File Offset: 0x00005A95
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (!this._isInitialized)
			{
				this.InitializeView();
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000078AC File Offset: 0x00005AAC
		private void OnBeginScreenFade(float fadeDuration, float blackScreenDuration)
		{
			this._cameraFadeViewController.BeginFadeOutAndIn(fadeDuration, blackScreenDuration, fadeDuration);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000078BC File Offset: 0x00005ABC
		private void OnCameraBearingNeedsUpdate(float direction)
		{
			base.MissionScreen.CameraBearing = direction;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000078CC File Offset: 0x00005ACC
		private void InitializeView()
		{
			this._controller = base.Mission.GetMissionBehavior<PirateBattleMissionController>();
			this._cameraFadeViewController = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
			this._isInitialized = (this._controller != null && this._cameraFadeViewController != null);
			if (this._controller != null)
			{
				this._controller.OnBeginScreenFadeEvent += this.OnBeginScreenFade;
				this._controller.OnCameraBearingNeedsUpdateEvent += this.OnCameraBearingNeedsUpdate;
				this._controller.OnShipsInitializedEvent += this.OnShipsInitialized;
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00007962 File Offset: 0x00005B62
		private void OnShipsInitialized()
		{
			this.OnShipsInitializedInternal();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000796A File Offset: 0x00005B6A
		protected virtual void OnShipsInitializedInternal()
		{
		}

		// Token: 0x0400005F RID: 95
		private bool _isInitialized;

		// Token: 0x04000060 RID: 96
		private PirateBattleMissionController _controller;

		// Token: 0x04000061 RID: 97
		private MissionCameraFadeView _cameraFadeViewController;

		// Token: 0x04000062 RID: 98
		private MatrixFrame _cameraFrame = MatrixFrame.Identity;
	}
}
