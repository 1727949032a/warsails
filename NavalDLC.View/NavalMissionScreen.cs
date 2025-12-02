using System;
using NavalDLC.HotKeyCategories;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Engine.Screens;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.View
{
	// Token: 0x02000009 RID: 9
	[GameStateScreen(typeof(NavalMissionState))]
	internal class NavalMissionScreen : MissionScreen
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003975 File Offset: 0x00001B75
		public NavalMissionScreen(MissionState missionState) : base(missionState)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000397E File Offset: 0x00001B7E
		protected override void InitializeMissionView()
		{
			base.InitializeMissionView();
			SceneLayer sceneLayer = base.FindLayer<SceneLayer>();
			if (sceneLayer != null)
			{
				sceneLayer.Input.RegisterHotKeyCategory(new NavalCheatsHotKeyCategory());
			}
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000039B2 File Offset: 0x00001BB2
		protected override bool CanViewCharacter()
		{
			return this._navalShipsLogic == null || this._navalShipsLogic.PlayerControlledShip == null;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000039CC File Offset: 0x00001BCC
		protected override bool CanToggleCamera()
		{
			NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
			return ((navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null) == null && base.CanToggleCamera();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000039EC File Offset: 0x00001BEC
		public override void TeleportMainAgentToCameraFocusForCheat()
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			MissionShip missionShip = (missionBehavior != null) ? missionBehavior.PlayerControlledShip : null;
			if (missionShip != null)
			{
				MatrixFrame globalFrame = missionShip.GlobalFrame;
				MatrixFrame lastFinalRenderCameraFrame = base.Mission.Scene.LastFinalRenderCameraFrame;
				float num = globalFrame.origin.Z - lastFinalRenderCameraFrame.origin.Z;
				Vec3 vec = -lastFinalRenderCameraFrame.rotation.u;
				float num2 = num / vec.Z;
				Vec3 f = lastFinalRenderCameraFrame.rotation.f;
				f.z = 0f;
				f.Normalize();
				if (num2 <= 400f)
				{
					vec *= num2;
					globalFrame.origin = lastFinalRenderCameraFrame.origin + vec;
					globalFrame.origin = new Vec3(globalFrame.origin.AsVec2, Mission.Current.Scene.GetWaterLevelAtPosition(globalFrame.origin.AsVec2, true, false), -1f);
					globalFrame.rotation = Mat3.CreateMat3WithForward(ref f);
					missionBehavior.TeleportShip(missionShip, globalFrame, false, false, true);
					return;
				}
			}
			else
			{
				base.TeleportMainAgentToCameraFocusForCheat();
			}
		}

		// Token: 0x0400001A RID: 26
		private NavalShipsLogic _navalShipsLogic;
	}
}
