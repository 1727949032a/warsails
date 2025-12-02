using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Storyline;
using SandBox.GauntletUI.Tutorial;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GauntletUI.Tutorial
{
	// Token: 0x0200000B RID: 11
	[Tutorial("ShipCloseSailTutorial")]
	public class ShipCloseSailTutorial : TutorialItemBase
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000023FD File Offset: 0x000005FD
		public ShipCloseSailTutorial()
		{
			base.Placement = 1;
			base.HighlightedVisualElementID = "SailToggle";
			base.MouseRequired = false;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002420 File Offset: 0x00000620
		public override bool IsConditionsMetForCompletion()
		{
			Mission mission = Mission.Current;
			NavalStorylineCaptivityMissionController navalStorylineCaptivityMissionController = (mission != null) ? mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>() : null;
			MissionShip missionShip = (navalStorylineCaptivityMissionController != null) ? navalStorylineCaptivityMissionController.MissionShip : null;
			return missionShip != null && (navalStorylineCaptivityMissionController.IsReadyToCloseSails() && missionShip.IsPlayerControlled && missionShip.SailTargetSetting < 0.5f) && missionShip.Physics.LinearVelocity.Length <= navalStorylineCaptivityMissionController.GetStoppedShipSpeedThreshold();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002490 File Offset: 0x00000690
		public override bool IsConditionsMetForActivation()
		{
			if (Mission.Current == null || !Mission.Current.IsNavalBattle)
			{
				return false;
			}
			NavalStorylineCaptivityMissionController missionBehavior = Mission.Current.GetMissionBehavior<NavalStorylineCaptivityMissionController>();
			return missionBehavior != null && missionBehavior.IsReadyToCloseSails();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000024C8 File Offset: 0x000006C8
		public override TutorialContexts GetTutorialsRelevantContext()
		{
			return 8;
		}
	}
}
