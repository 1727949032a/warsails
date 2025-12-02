using System;
using NavalDLC.Storyline.MissionControllers;
using NavalDLC.View.MissionViews;
using NavalDLC.View.MissionViews.Storyline;
using SandBox.View.Missions;
using SandBox.View.Missions.NameMarkers;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x0200001C RID: 28
	[OverrideView(typeof(Quest5SetPieceBattleMissionView))]
	public class MissionGauntletQuest5SetPieceBattleMissionView : Quest5SetPieceBattleMissionView
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x000075B7 File Offset: 0x000057B7
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			this.HandleOrderUISuspendStateChange();
			this.HandleShipMarkersSuspendStateChange();
			this.HandleStealthBarSuspendStateChange();
			this.HandleNameMarkersSuspendStateChange();
			this.HandleAgentBannerSuspendStateChange();
			this.HandleShipHighlightSuspendStateChange();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000075E4 File Offset: 0x000057E4
		public override void OnConversationEnd()
		{
			base.OnConversationEnd();
			this._disableOrderUI = false;
			this._disableShipMarkers = false;
			this._disableStealthBar = false;
			this._disableNameMarkers = false;
			this._disableAgentBanners = false;
			this._disableShipHighlights = false;
			this.HandleOrderUISuspendStateChange();
			this.HandleShipMarkersSuspendStateChange();
			this.HandleStealthBarSuspendStateChange();
			this.HandleNameMarkersSuspendStateChange();
			this.HandleAgentBannerSuspendStateChange();
			this.HandleShipHighlightSuspendStateChange();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007648 File Offset: 0x00005848
		public override void PassMissionStateOnTick(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState currentState)
		{
			base.PassMissionStateOnTick(currentState);
			if (!this._isShipCameraUpdatedAtTheStartOfApproachPhase && currentState == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
			{
				this.SetActiveCameraModeForShip(MissionShipControlView.CameraModes.Back);
				this._isShipCameraUpdatedAtTheStartOfApproachPhase = true;
			}
			if (!this._isShipCameraUpdatedAtTheStartOfPhase3 && currentState == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3InProgress)
			{
				this.SetActiveCameraModeForShip(MissionShipControlView.CameraModes.Back);
				this._isShipCameraUpdatedAtTheStartOfPhase3 = true;
			}
			switch (currentState)
			{
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.None:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part4:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Exit:
				break;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part1:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part2:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1SwimmingPhase:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart1:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart2:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1StealthPhase:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeShipInteriorPhase:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ShipInteriorPhase:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeOut:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeGoBackToShip:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = true;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1EscapePhase:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = false;
				this._disableNameMarkers = false;
				this._disableAgentBanners = true;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part2:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part3:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeIn:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = true;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress:
				this._disableOrderUI = true;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeOut:
				this._disableOrderUI = true;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part1:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part2:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part3:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeIn:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3InProgress:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeOut:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part1:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part2:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4InProgress:
				this._disableOrderUI = false;
				this._disableShipMarkers = false;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeOut:
				this._disableOrderUI = false;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeBossFight:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.StartBossFightConversation:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightConversationInProgress:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsDuel:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				return;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsAll:
				this._disableOrderUI = true;
				this._disableShipMarkers = true;
				this._disableStealthBar = true;
				this._disableNameMarkers = false;
				this._disableAgentBanners = false;
				this._disableShipHighlights = false;
				break;
			default:
				return;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00007DD0 File Offset: 0x00005FD0
		private void HandleOrderUISuspendStateChange()
		{
			if (this._disableOrderUI)
			{
				if (!this._isOrderUIDisabled)
				{
					GauntletOrderUIHandler missionBehavior = base.Mission.GetMissionBehavior<GauntletOrderUIHandler>();
					if (missionBehavior != null && missionBehavior.IsViewCreated)
					{
						this.SetMissionViewVisibility<GauntletOrderUIHandler>(false);
						this._isOrderUIDisabled = true;
						return;
					}
				}
			}
			else if (this._isOrderUIDisabled)
			{
				GauntletOrderUIHandler missionBehavior2 = base.Mission.GetMissionBehavior<GauntletOrderUIHandler>();
				if (missionBehavior2 != null && missionBehavior2.IsViewCreated)
				{
					this.SetMissionViewVisibility<GauntletOrderUIHandler>(true);
					this._isOrderUIDisabled = false;
				}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00007E40 File Offset: 0x00006040
		private void HandleShipMarkersSuspendStateChange()
		{
			if (this._disableShipMarkers)
			{
				if (!this._isShipMarkersDisabled)
				{
					MissionGauntletNavalShipMarker missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletNavalShipMarker>();
					if (missionBehavior != null && missionBehavior.IsViewCreated)
					{
						this.SetMissionViewVisibility<MissionGauntletNavalShipMarker>(false);
						this._isShipMarkersDisabled = true;
						return;
					}
				}
			}
			else if (this._isShipMarkersDisabled)
			{
				MissionGauntletNavalShipMarker missionBehavior2 = base.Mission.GetMissionBehavior<MissionGauntletNavalShipMarker>();
				if (missionBehavior2 != null && missionBehavior2.IsViewCreated)
				{
					this.SetMissionViewVisibility<MissionGauntletNavalShipMarker>(true);
					this._isShipMarkersDisabled = false;
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007EB0 File Offset: 0x000060B0
		private void HandleStealthBarSuspendStateChange()
		{
			if (this._disableStealthBar)
			{
				if (!this._isStealthBarDisabled)
				{
					MissionAgentAlarmStateView missionBehavior = base.Mission.GetMissionBehavior<MissionAgentAlarmStateView>();
					if (missionBehavior != null && missionBehavior.IsReady())
					{
						this.SetMissionViewVisibility<MissionAgentAlarmStateView>(false);
						this._isStealthBarDisabled = true;
						return;
					}
				}
			}
			else if (this._isStealthBarDisabled)
			{
				MissionAgentAlarmStateView missionBehavior2 = base.Mission.GetMissionBehavior<MissionAgentAlarmStateView>();
				if (missionBehavior2 != null && missionBehavior2.IsReady())
				{
					this.SetMissionViewVisibility<MissionAgentAlarmStateView>(true);
					this._isStealthBarDisabled = false;
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007F20 File Offset: 0x00006120
		private void HandleNameMarkersSuspendStateChange()
		{
			if (this._disableNameMarkers)
			{
				if (!this._isNameMarkersDisabled)
				{
					MissionNameMarkerUIHandler missionBehavior = base.Mission.GetMissionBehavior<MissionNameMarkerUIHandler>();
					if (missionBehavior != null && missionBehavior.IsReady())
					{
						this.SetMissionViewVisibility<MissionNameMarkerUIHandler>(false);
						this._isNameMarkersDisabled = true;
						return;
					}
				}
			}
			else if (this._isNameMarkersDisabled)
			{
				MissionNameMarkerUIHandler missionBehavior2 = base.Mission.GetMissionBehavior<MissionNameMarkerUIHandler>();
				if (missionBehavior2 != null && missionBehavior2.IsReady())
				{
					this.SetMissionViewVisibility<MissionNameMarkerUIHandler>(true);
					this._isNameMarkersDisabled = false;
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00007F90 File Offset: 0x00006190
		private void HandleAgentBannerSuspendStateChange()
		{
			if (this._disableAgentBanners)
			{
				if (!this._isAgentBannersDisabled)
				{
					MissionAgentLabelView missionBehavior = base.Mission.GetMissionBehavior<MissionAgentLabelView>();
					if (missionBehavior != null && missionBehavior.IsReady())
					{
						this.SetMissionViewVisibility<MissionAgentLabelView>(false);
						this._isAgentBannersDisabled = true;
						return;
					}
				}
			}
			else if (this._isAgentBannersDisabled)
			{
				MissionAgentLabelView missionBehavior2 = base.Mission.GetMissionBehavior<MissionAgentLabelView>();
				if (missionBehavior2 != null && missionBehavior2.IsReady())
				{
					this.SetMissionViewVisibility<MissionAgentLabelView>(true);
					this._isAgentBannersDisabled = false;
				}
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00008000 File Offset: 0x00006200
		private void HandleShipHighlightSuspendStateChange()
		{
			if (this._disableShipHighlights)
			{
				if (!this._isShipHighlightsDisabled)
				{
					MissionGauntletShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
					if (missionBehavior != null && missionBehavior.IsReady())
					{
						missionBehavior.SuspendFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ShipFocus);
						this._isShipHighlightsDisabled = true;
						return;
					}
				}
			}
			else if (this._isShipHighlightsDisabled)
			{
				MissionGauntletShipControlView missionBehavior2 = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
				if (missionBehavior2 != null && missionBehavior2.IsReady())
				{
					missionBehavior2.ResumeFeature(MissionGauntletShipControlView.ShipControlFeatureFlags.ShipFocus);
					this._isShipHighlightsDisabled = false;
				}
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00008070 File Offset: 0x00006270
		private void SetMissionViewVisibility<T>(bool isVisible) where T : MissionView
		{
			T missionBehavior = base.Mission.GetMissionBehavior<T>();
			if (missionBehavior == null)
			{
				Debug.FailedAssert("Trying to set visibility of mission view: " + typeof(T).Name + " but it does not exist in the mission!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.GauntletUI\\MissionViews\\MissionGauntletQuest5SetPieceBattleMissionView.cs", "SetMissionViewVisibility", 650);
				return;
			}
			if (isVisible)
			{
				missionBehavior.ResumeView();
				return;
			}
			missionBehavior.SuspendView();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000080E0 File Offset: 0x000062E0
		private void SetActiveCameraModeForShip(MissionShipControlView.CameraModes mode)
		{
			MissionGauntletShipControlView missionBehavior = base.Mission.GetMissionBehavior<MissionGauntletShipControlView>();
			if (missionBehavior != null && missionBehavior.IsReady())
			{
				missionBehavior.SetActiveCameraMode(mode);
			}
		}

		// Token: 0x04000059 RID: 89
		private bool _disableOrderUI;

		// Token: 0x0400005A RID: 90
		private bool _isOrderUIDisabled;

		// Token: 0x0400005B RID: 91
		private bool _disableShipMarkers;

		// Token: 0x0400005C RID: 92
		private bool _isShipMarkersDisabled;

		// Token: 0x0400005D RID: 93
		private bool _disableStealthBar;

		// Token: 0x0400005E RID: 94
		private bool _isStealthBarDisabled;

		// Token: 0x0400005F RID: 95
		private bool _disableNameMarkers;

		// Token: 0x04000060 RID: 96
		private bool _isNameMarkersDisabled;

		// Token: 0x04000061 RID: 97
		private bool _disableAgentBanners;

		// Token: 0x04000062 RID: 98
		private bool _isAgentBannersDisabled;

		// Token: 0x04000063 RID: 99
		private bool _disableShipHighlights;

		// Token: 0x04000064 RID: 100
		private bool _isShipHighlightsDisabled;

		// Token: 0x04000065 RID: 101
		private bool _isShipCameraUpdatedAtTheStartOfApproachPhase;

		// Token: 0x04000066 RID: 102
		private bool _isShipCameraUpdatedAtTheStartOfPhase3;
	}
}
