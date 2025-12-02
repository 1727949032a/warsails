using System;
using NavalDLC.Storyline;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x02000023 RID: 35
	public class NavalStorylineAlleyFightCinematicView : MissionView
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x000075CC File Offset: 0x000057CC
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (!this._isInitialized)
			{
				this.InitializeView();
				return;
			}
			if (!Game.Current.GameStateManager.ActiveStateDisabledByUser)
			{
				this.UpdateCamera(dt);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000075FC File Offset: 0x000057FC
		public override bool IsPhotoModeAllowed()
		{
			return !this._isCinematicPartActive;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00007608 File Offset: 0x00005808
		private void GetCameraFrame(Vec3 position, Vec3 direction, out MatrixFrame cameraFrame)
		{
			cameraFrame.origin = position;
			cameraFrame.rotation.s = Vec3.Side;
			cameraFrame.rotation.f = Vec3.Up;
			cameraFrame.rotation.u = -direction;
			cameraFrame.rotation.Orthonormalize();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007658 File Offset: 0x00005858
		private void SetupCamera()
		{
			this._camera = Camera.CreateCamera();
			Camera combatCamera = base.MissionScreen.CombatCamera;
			if (combatCamera != null)
			{
				this._camera.FillParametersFrom(combatCamera);
			}
			else
			{
				Debug.FailedAssert("Combat camera is null.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\MissionViews\\NavalStorylineAlleyFightCinematicView.cs", "SetupCamera", 63);
			}
			Vec3 position;
			Vec3 direction;
			this._cinematicLogicController.GetCameraFrame(out position, out direction);
			this.GetCameraFrame(position, direction, out this._cameraFrame);
			this._camera.Frame = this._cameraFrame;
			base.MissionScreen.CustomCamera = this._camera;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000076E8 File Offset: 0x000058E8
		private void UpdateCamera(float dt)
		{
			if (this._camera != null)
			{
				Vec3 position;
				Vec3 direction;
				this._cinematicLogicController.GetCameraFrame(out position, out direction);
				this.GetCameraFrame(position, direction, out this._cameraFrame);
				this._camera.Frame = this._cameraFrame;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00007731 File Offset: 0x00005931
		private void ReleaseCamera()
		{
			base.MissionScreen.CustomCamera = null;
			this._camera.ReleaseCamera();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000774C File Offset: 0x0000594C
		private void OnCinematicStateChanged(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState state)
		{
			if (this._isInitialized)
			{
				float fadeDuration = this._cinematicLogicController.GetFadeDuration();
				if (state == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeOut)
				{
					base.Mission.GetMissionBehavior<MissionMainAgentController>().Disable();
					this._isCinematicPartActive = true;
					this._cameraFadeViewController.BeginFadeOutAndIn(fadeDuration, 0f, fadeDuration);
					return;
				}
				if (state == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeIn)
				{
					this.SetupCamera();
					return;
				}
				if (state == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.Completed)
				{
					base.Mission.GetMissionBehavior<MissionMainAgentController>().Enable();
					this._isCinematicPartActive = false;
					this.ReleaseCamera();
				}
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000077C7 File Offset: 0x000059C7
		private void OnFightEnded(float fadeInDuration, float blackDuration, float fadeOutDuration)
		{
			this._cameraFadeViewController.BeginFadeOutAndIn(fadeInDuration, blackDuration, fadeOutDuration);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000077D7 File Offset: 0x000059D7
		private void OnConversationSetup(Vec3 direction)
		{
			base.MissionScreen.CameraBearing = direction.RotationZ;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000077EC File Offset: 0x000059EC
		private void InitializeView()
		{
			this._cinematicLogicController = base.Mission.GetMissionBehavior<NavalStorylineAlleyFightCinematicController>();
			this._cameraFadeViewController = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
			this._isInitialized = (this._cinematicLogicController != null && this._cameraFadeViewController != null);
			if (this._cinematicLogicController != null)
			{
				this._cinematicLogicController.OnCinematicStateChanged += this.OnCinematicStateChanged;
				this._cinematicLogicController.OnFightEndedEvent += this.OnFightEnded;
				this._cinematicLogicController.OnConversationSetupEvent += this.OnConversationSetup;
			}
		}

		// Token: 0x04000059 RID: 89
		private bool _isInitialized;

		// Token: 0x0400005A RID: 90
		private bool _isCinematicPartActive;

		// Token: 0x0400005B RID: 91
		private NavalStorylineAlleyFightCinematicController _cinematicLogicController;

		// Token: 0x0400005C RID: 92
		private MissionCameraFadeView _cameraFadeViewController;

		// Token: 0x0400005D RID: 93
		private Camera _camera;

		// Token: 0x0400005E RID: 94
		private MatrixFrame _cameraFrame = MatrixFrame.Identity;
	}
}
