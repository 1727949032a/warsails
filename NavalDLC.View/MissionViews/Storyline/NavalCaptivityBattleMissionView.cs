using System;
using NavalDLC.Storyline;
using NavalDLC.View.Missions;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Hints;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews.Storyline
{
	// Token: 0x02000027 RID: 39
	public class NavalCaptivityBattleMissionView : MissionView
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00007A79 File Offset: 0x00005C79
		private TextObject FreeHintText
		{
			get
			{
				return new TextObject("{=EThbCDao}Free yourself", null);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00007A86 File Offset: 0x00005C86
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00007A8E File Offset: 0x00005C8E
		public bool AreMarkersDirty { get; private set; }

		// Token: 0x06000103 RID: 259 RVA: 0x00007A98 File Offset: 0x00005C98
		public override void OnBehaviorInitialize()
		{
			MissionNameMarkerFactory.PushContext("NavalCaptivityBattleContext", false).AddProvider<NavalStorylineCaptivityMissionNameMarkerProvider>();
			this._captivityMissionController = base.Mission.GetMissionBehavior<NavalStorylineCaptivityMissionController>();
			this._missionHintLogic = base.Mission.GetMissionBehavior<MissionHintLogic>();
			this._cameraFadeViewController = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
			if (this._captivityMissionController != null)
			{
				NavalStorylineCaptivityMissionController captivityMissionController = this._captivityMissionController;
				captivityMissionController.OnMarkedObjectStatusChangedEvent = (Action)Delegate.Combine(captivityMissionController.OnMarkedObjectStatusChangedEvent, new Action(this.OnMarkersAreDirty));
				NavalStorylineCaptivityMissionController captivityMissionController2 = this._captivityMissionController;
				captivityMissionController2.OnPlayerStartedEscapeEvent = (Action)Delegate.Combine(captivityMissionController2.OnPlayerStartedEscapeEvent, new Action(this.OnPlayerStartedEscape));
				NavalStorylineCaptivityMissionController captivityMissionController3 = this._captivityMissionController;
				captivityMissionController3.OnConversationSetupEvent = (Action<Vec3>)Delegate.Combine(captivityMissionController3.OnConversationSetupEvent, new Action<Vec3>(this.OnConversationSetup));
				NavalStorylineCaptivityMissionController captivityMissionController4 = this._captivityMissionController;
				captivityMissionController4.OnStartFadeOutEvent = (Action<float, float, float>)Delegate.Combine(captivityMissionController4.OnStartFadeOutEvent, new Action<float, float, float>(this.OnStartFadeOut));
				NavalStorylineCaptivityMissionController captivityMissionController5 = this._captivityMissionController;
				captivityMissionController5.OnFirstHighlightClearedEvent = (Action)Delegate.Combine(captivityMissionController5.OnFirstHighlightClearedEvent, new Action(this.OnFirstHighlightCleared));
				NavalStorylineCaptivityMissionController captivityMissionController6 = this._captivityMissionController;
				captivityMissionController6.OnOarsmenLevelChanged = (Action<int>)Delegate.Combine(captivityMissionController6.OnOarsmenLevelChanged, new Action<int>(this.OnOarsmenLevelChanged));
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007BDD File Offset: 0x00005DDD
		public override void OnMissionScreenFinalize()
		{
			if (this._captivityMissionController != null)
			{
				NavalStorylineCaptivityMissionController captivityMissionController = this._captivityMissionController;
				captivityMissionController.OnMarkedObjectStatusChangedEvent = (Action)Delegate.Remove(captivityMissionController.OnMarkedObjectStatusChangedEvent, new Action(this.OnMarkersAreDirty));
			}
			MissionNameMarkerFactory.PopContext("NavalCaptivityBattleContext");
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007C18 File Offset: 0x00005E18
		public override void AfterStart()
		{
			this.ShowFreePlayerHintText();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007C20 File Offset: 0x00005E20
		private void OnPlayerStartedEscape()
		{
			this._missionHintLogic.Clear();
			this.OnPlayerStartedEscapeInternal();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00007C33 File Offset: 0x00005E33
		private void OnOarsmenLevelChanged(int level)
		{
			this.OnOarsmenLevelChangedInternal(level);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007C3C File Offset: 0x00005E3C
		private void OnStartFadeOut(float fadeInDuration, float blackDuration, float fadeOutDuration)
		{
			this._cameraFadeViewController.BeginFadeOutAndIn(fadeOutDuration, blackDuration, fadeInDuration);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007C4C File Offset: 0x00005E4C
		private void OnConversationSetup(Vec3 direction)
		{
			base.MissionScreen.CameraBearing = direction.RotationZ;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007C60 File Offset: 0x00005E60
		private void ShowFreePlayerHintText()
		{
			if (this._missionHintLogic.ActiveHint != null)
			{
				this._missionHintLogic.Clear();
			}
			MissionHint activeHint = MissionHint.CreateWithKeyAndAction(this.FreeHintText, HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13));
			this._missionHintLogic.SetActiveHint(activeHint);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00007CA9 File Offset: 0x00005EA9
		private void OnFirstHighlightCleared()
		{
			this.OnFirstHighlightClearedInternal();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00007CB1 File Offset: 0x00005EB1
		protected virtual void OnFirstHighlightClearedInternal()
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007CB3 File Offset: 0x00005EB3
		protected virtual void OnPlayerStartedEscapeInternal()
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007CB5 File Offset: 0x00005EB5
		protected virtual void OnOarsmenLevelChangedInternal(int level)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007CB7 File Offset: 0x00005EB7
		private void OnMarkersAreDirty()
		{
			this.AreMarkersDirty = true;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00007CC0 File Offset: 0x00005EC0
		public void OnDirtyMarkersHandled()
		{
			this.AreMarkersDirty = false;
		}

		// Token: 0x04000065 RID: 101
		private const int FreeHintHotKey = 13;

		// Token: 0x04000066 RID: 102
		private NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x04000067 RID: 103
		private MissionCameraFadeView _cameraFadeViewController;

		// Token: 0x04000068 RID: 104
		private MissionHintLogic _missionHintLogic;
	}
}
