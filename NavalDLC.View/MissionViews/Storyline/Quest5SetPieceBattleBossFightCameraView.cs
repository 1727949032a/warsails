using System;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews.Storyline
{
	// Token: 0x02000028 RID: 40
	public class Quest5SetPieceBattleBossFightCameraView : MissionView
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00007CD1 File Offset: 0x00005ED1
		public override void AfterStart()
		{
			base.AfterStart();
			this._quest5SetPieceBattleMissionController = Mission.Current.GetMissionBehavior<Quest5SetPieceBattleMissionController>();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007CEC File Offset: 0x00005EEC
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._quest5SetPieceBattleMissionController.State < Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightConversationInProgress)
			{
				return;
			}
			if (this._quest5SetPieceBattleMissionController.BossFightConversationCameraGameEntity != null)
			{
				if (this._bossFightCamera == null)
				{
					Vec3 invalid = Vec3.Invalid;
					this._bossFightCamera = Camera.CreateCamera();
					this._quest5SetPieceBattleMissionController.BossFightConversationCameraGameEntity.GetCameraParamsFromCameraScript(this._bossFightCamera, ref invalid);
					this._bossFightCamera.SetFovVertical(this._bossFightCamera.GetFovVertical(), Screen.AspectRatio, this._bossFightCamera.Near, this._bossFightCamera.Far);
				}
				else
				{
					this._bossFightCamera.Frame = this._quest5SetPieceBattleMissionController.BossFightConversationCameraGameEntity.GetGlobalFrame();
				}
				base.MissionScreen.CustomCamera = this._bossFightCamera;
				return;
			}
			if (base.MissionScreen.CustomCamera != null)
			{
				base.MissionScreen.CustomCamera = null;
			}
		}

		// Token: 0x0400006A RID: 106
		private Quest5SetPieceBattleMissionController _quest5SetPieceBattleMissionController;

		// Token: 0x0400006B RID: 107
		private Camera _bossFightCamera;
	}
}
