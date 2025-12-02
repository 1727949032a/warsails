using System;
using NavalDLC.Storyline.MissionControllers;
using SandBox.Conversation.MissionLogics;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews.Storyline
{
	// Token: 0x02000029 RID: 41
	public class Quest5SetPieceBattleInteriorConversationCameraView : MissionView
	{
		// Token: 0x06000115 RID: 277 RVA: 0x00007DE4 File Offset: 0x00005FE4
		public override void AfterStart()
		{
			base.AfterStart();
			this._quest5SetPieceBattleMissionController = Mission.Current.GetMissionBehavior<Quest5SetPieceBattleMissionController>();
			this._missionCameraFadeView = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007E10 File Offset: 0x00006010
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			switch (this._state)
			{
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.None:
				if (this._quest5SetPieceBattleMissionController.State != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ShipInteriorPhase)
				{
					return;
				}
				if (this._quest5SetPieceBattleMissionController.Phase1InteriorCameraSisterEntity != null)
				{
					this._state = Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.FadeOutBeforeConversation;
					return;
				}
				break;
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.FadeOutBeforeConversation:
				this._missionCameraFadeView.BeginFadeOutAndIn(0.25f, 0.25f, 0.25f);
				this._state = Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.ConversationInProgress;
				return;
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.ConversationInProgress:
				if (!(this._quest5SetPieceBattleMissionController.Phase1InteriorCameraSisterEntity != null))
				{
					this._state = Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.FadeOutAfterConversation;
					return;
				}
				if (this._missionCameraFadeView.FadeState == 2)
				{
					if (this._interiorConversationCamera == null)
					{
						Vec3 invalid = Vec3.Invalid;
						this._interiorConversationCamera = Camera.CreateCamera();
						this._quest5SetPieceBattleMissionController.Phase1InteriorCameraSisterEntity.GetCameraParamsFromCameraScript(this._interiorConversationCamera, ref invalid);
						this._interiorConversationCamera.SetFovVertical(this._interiorConversationCamera.GetFovVertical(), Screen.AspectRatio, this._interiorConversationCamera.Near, this._interiorConversationCamera.Far);
					}
					Agent.Main.AgentVisuals.SetVisible(false);
				}
				else if (this._missionCameraFadeView.FadeState == 3)
				{
					this._fadeInDuration -= dt;
				}
				if (this._fadeInDuration <= 0f && !this._sisterConversationStarted)
				{
					this._sisterConversationStarted = true;
					MissionConversationLogic missionBehavior = base.Mission.GetMissionBehavior<MissionConversationLogic>();
					missionBehavior.DisableStartConversation(false);
					missionBehavior.StartConversation(this._quest5SetPieceBattleMissionController.SisterAgent, false, false);
				}
				if (this._interiorConversationCamera != null)
				{
					this._interiorConversationCamera.Frame = this._quest5SetPieceBattleMissionController.Phase1InteriorCameraSisterEntity.GetGlobalFrame();
					base.MissionScreen.CustomCamera = this._interiorConversationCamera;
					return;
				}
				break;
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.FadeOutAfterConversation:
				this._missionCameraFadeView.BeginFadeOutAndIn(0.25f, 0.25f, 0.25f);
				this._state = Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.ChangeCameraBack;
				return;
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.ChangeCameraBack:
				if (this._missionCameraFadeView.FadeState == 2)
				{
					Agent.Main.AgentVisuals.SetVisible(true);
					base.MissionScreen.CustomCamera = null;
					this._state = Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.End;
				}
				break;
			case Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState.End:
				break;
			default:
				return;
			}
		}

		// Token: 0x0400006C RID: 108
		private Quest5SetPieceBattleMissionController _quest5SetPieceBattleMissionController;

		// Token: 0x0400006D RID: 109
		private MissionCameraFadeView _missionCameraFadeView;

		// Token: 0x0400006E RID: 110
		private float _fadeInDuration = 0.25f;

		// Token: 0x0400006F RID: 111
		private Camera _interiorConversationCamera;

		// Token: 0x04000070 RID: 112
		private Quest5SetPieceBattleInteriorConversationCameraView.CameraChangeState _state;

		// Token: 0x04000071 RID: 113
		private bool _sisterConversationStarted;

		// Token: 0x02000045 RID: 69
		private enum CameraChangeState
		{
			// Token: 0x040000FE RID: 254
			None,
			// Token: 0x040000FF RID: 255
			FadeOutBeforeConversation,
			// Token: 0x04000100 RID: 256
			ConversationInProgress,
			// Token: 0x04000101 RID: 257
			FadeOutAfterConversation,
			// Token: 0x04000102 RID: 258
			ChangeCameraBack,
			// Token: 0x04000103 RID: 259
			End
		}
	}
}
