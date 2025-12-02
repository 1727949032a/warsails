using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200014C RID: 332
	public class NavalDLCTutorialBoxCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00091DF2 File Offset: 0x0008FFF2
		public MBReadOnlyList<CampaignTutorial> AvailableTutorials
		{
			get
			{
				return this._availableTutorials;
			}
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x00091DFC File Offset: 0x0008FFFC
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnTutorialCompletedEvent.AddNonSerializedListener(this, new Action<string>(this.OnTutorialCompleted));
			CampaignEvents.CollectAvailableTutorialsEvent.AddNonSerializedListener(this, new Action<List<CampaignTutorial>>(this.OnTutorialListRequested));
			CampaignEvents.OnQuestStartedEvent.AddNonSerializedListener(this, new Action<QuestBase>(this.OnQuestStarted));
			CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			Game.Current.EventManager.RegisterEvent<ResetAllTutorialsEvent>(new Action<ResetAllTutorialsEvent>(this.OnResetAllTutorials));
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts));
			HotKeyManager.OnKeybindsChanged += new HotKeyManager.OnKeybindsChangedEvent(NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts);
			NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts();
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00091EE4 File Offset: 0x000900E4
		private void OnMissionEnded(IMission obj)
		{
			if (this._tutorialsToResetAfterMission.Count > 0)
			{
				foreach (CampaignTutorial campaignTutorial in this._tutorialsToResetAfterMission)
				{
					this._availableTutorials.Add(campaignTutorial);
					this._shownTutorials.Remove(campaignTutorial.TutorialTypeId);
					if (!this._tutorialBackup.ContainsKey(campaignTutorial.TutorialTypeId))
					{
						this._tutorialBackup.Add(campaignTutorial.TutorialTypeId, campaignTutorial.Priority);
					}
				}
				this._availableTutorials.Sort(delegate(CampaignTutorial x, CampaignTutorial y)
				{
					int priority = x.Priority;
					return priority.CompareTo(y.Priority);
				});
				this._tutorialsToResetAfterMission.Clear();
			}
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x00091FC0 File Offset: 0x000901C0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<string>>("_shownTutorials", ref this._shownTutorials);
			dataStore.SyncData<Dictionary<string, int>>("_tutorialBackup", ref this._tutorialBackup);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x00091FE8 File Offset: 0x000901E8
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddTutorial("ShipControlTutorial", 1);
			this.AddTutorial("ShipOarsmanTutorial", 2);
			this.AddTutorial("ShipCameraTutorial", 3);
			this.AddTutorial("ShipSailTutorial", 4);
			this.AddTutorial("ShipCloseSailTutorial", 5);
			this.AddTutorial("ShipBoardingApproachTutorial", 6);
			this.AddTutorial("ShipBoardingAttemptBoardingTutorial", 7);
			this.AddTutorial("ShipBoardingTroopChargeTutorial", 8);
			this.AddTutorial("ShipCutLooseTutorial", 9);
			this.AddTutorial("ShipCommandingShipsTutorial", 10);
			this._availableTutorials.Sort(delegate(CampaignTutorial x, CampaignTutorial y)
			{
				int priority = x.Priority;
				return priority.CompareTo(y.Priority);
			});
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00092099 File Offset: 0x00090299
		private void OnQuestStarted(QuestBase quest)
		{
			this._availableTutorials.Sort(delegate(CampaignTutorial x, CampaignTutorial y)
			{
				int priority = x.Priority;
				return priority.CompareTo(y.Priority);
			});
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x000920C5 File Offset: 0x000902C5
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails detail)
		{
			this._availableTutorials.Sort(delegate(CampaignTutorial x, CampaignTutorial y)
			{
				int priority = x.Priority;
				return priority.CompareTo(y.Priority);
			});
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000920F4 File Offset: 0x000902F4
		private void OnTutorialCompleted(string completedTutorialType)
		{
			CampaignTutorial campaignTutorial = this._availableTutorials.Find((CampaignTutorial t) => t.TutorialTypeId == completedTutorialType);
			if (campaignTutorial != null)
			{
				if (campaignTutorial.TutorialTypeId == "ShipControlTutorial" || campaignTutorial.TutorialTypeId == "ShipSailTutorial" || campaignTutorial.TutorialTypeId == "ShipOarsmanTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingApproachTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingAttemptBoardingTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingTroopChargeTutorial" || campaignTutorial.TutorialTypeId == "ShipCutLooseTutorial" || campaignTutorial.TutorialTypeId == "ShipCommandingShipsTutorial" || campaignTutorial.TutorialTypeId == "ShipCameraTutorial" || campaignTutorial.TutorialTypeId == "ShipCloseSailTutorial")
				{
					this._tutorialsToResetAfterMission.Add(campaignTutorial);
				}
				this._availableTutorials.Remove(campaignTutorial);
				this._shownTutorials.Add(completedTutorialType);
				this._tutorialBackup.Remove(completedTutorialType);
			}
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00092224 File Offset: 0x00090424
		private void OnTutorialListRequested(List<CampaignTutorial> campaignTutorials)
		{
			foreach (CampaignTutorial item in this.AvailableTutorials)
			{
				campaignTutorials.Add(item);
			}
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00092278 File Offset: 0x00090478
		private void BackupTutorial(string tutorialTypeId, int priority)
		{
			if (!this._shownTutorials.Contains(tutorialTypeId) && !this._tutorialBackup.ContainsKey(tutorialTypeId))
			{
				this._tutorialBackup.Add(tutorialTypeId, priority);
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000922A4 File Offset: 0x000904A4
		private void AddTutorial(string tutorialTypeId, int priority)
		{
			if (!this._shownTutorials.Contains(tutorialTypeId))
			{
				CampaignTutorial item = new CampaignTutorial(tutorialTypeId, priority);
				this._availableTutorials.Add(item);
				if (!this._tutorialBackup.ContainsKey(tutorialTypeId))
				{
					this._tutorialBackup.Add(tutorialTypeId, priority);
				}
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x000922EE File Offset: 0x000904EE
		public void OnResetAllTutorials(ResetAllTutorialsEvent obj)
		{
			this._shownTutorials.Clear();
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x000922FC File Offset: 0x000904FC
		private static void UpdateKeyTexts()
		{
			string keyHyperlinkText = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "ToggleSail"), 1f);
			GameTexts.SetVariable("TOGGLE_SAIL_KEY", keyHyperlinkText);
			string keyHyperlinkText2 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "ToggleOarsmen"), 1f);
			GameTexts.SetVariable("TOGGLE_OARSMEN_KEY", keyHyperlinkText2);
			string keyHyperlinkText3 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "ChangeCamera"), 1f);
			GameTexts.SetVariable("TOGGLE_CAMERA_KEY", keyHyperlinkText3);
			string keyHyperlinkText4 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "CutLoose"), 1f);
			GameTexts.SetVariable("CUT_LOOSE_KEY", keyHyperlinkText4);
			string keyHyperlinkText5 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "AttemptBoarding"), 1f);
			GameTexts.SetVariable("ATTEMPT_BOARDING_KEY", keyHyperlinkText5);
		}

		// Token: 0x04000AE9 RID: 2793
		private List<string> _shownTutorials = new List<string>();

		// Token: 0x04000AEA RID: 2794
		private readonly MBList<CampaignTutorial> _availableTutorials = new MBList<CampaignTutorial>();

		// Token: 0x04000AEB RID: 2795
		private Dictionary<string, int> _tutorialBackup = new Dictionary<string, int>();

		// Token: 0x04000AEC RID: 2796
		private List<CampaignTutorial> _tutorialsToResetAfterMission = new List<CampaignTutorial>();
	}
}
