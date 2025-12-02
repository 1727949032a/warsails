using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction;
using TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction.InteractionItems;

namespace NavalDLC.ViewModelCollection.Missions.ShipControl
{
	// Token: 0x0200002A RID: 42
	public class MissionShipControlVM : ViewModel
	{
		// Token: 0x06000367 RID: 871 RVA: 0x00011644 File Offset: 0x0000F844
		public MissionShipControlVM(IInteractionInterfaceHandler interactionInterfaceHandler)
		{
			this._interactionInterfaceHandler = interactionInterfaceHandler;
			this._selectShipMessage = new MissionGenericInteractionItemVM();
			this._attemptBoardingMessage = new MissionGenericInteractionItemVM();
			this._activeSailState = MissionShipControlVM.SailStateVisual.Invalid;
			this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Invalid;
			this.ShipHitPoints = new MissionHitPointPropertiesVM();
			this.SailHitPoints = new MissionHitPointPropertiesVM();
			this.FireHitPoints = new MissionHitPointPropertiesVM();
			Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChanged));
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000116C0 File Offset: 0x0000F8C0
		public override void RefreshValues()
		{
			base.RefreshValues();
			MissionShipControlVM.ShipControlInputKeyItemVM changeCameraKey = this.ChangeCameraKey;
			if (changeCameraKey != null)
			{
				changeCameraKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM cutLooseKey = this.CutLooseKey;
			if (cutLooseKey != null)
			{
				cutLooseKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleOarsmenKey = this.ToggleOarsmenKey;
			if (toggleOarsmenKey != null)
			{
				toggleOarsmenKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleSailKey = this.ToggleSailKey;
			if (toggleSailKey != null)
			{
				toggleSailKey.RefreshValues();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleBallistaKey = this.ToggleBallistaKey;
			if (toggleBallistaKey == null)
			{
				return;
			}
			toggleBallistaKey.RefreshValues();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00011728 File Offset: 0x0000F928
		public override void OnFinalize()
		{
			base.OnFinalize();
			MissionShipControlVM.ShipControlInputKeyItemVM changeCameraKey = this.ChangeCameraKey;
			if (changeCameraKey != null)
			{
				changeCameraKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM cutLooseKey = this.CutLooseKey;
			if (cutLooseKey != null)
			{
				cutLooseKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleOarsmenKey = this.ToggleOarsmenKey;
			if (toggleOarsmenKey != null)
			{
				toggleOarsmenKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleSailKey = this.ToggleSailKey;
			if (toggleSailKey != null)
			{
				toggleSailKey.OnFinalize();
			}
			MissionShipControlVM.ShipControlInputKeyItemVM toggleBallistaKey = this.ToggleBallistaKey;
			if (toggleBallistaKey != null)
			{
				toggleBallistaKey.OnFinalize();
			}
			this.UpdateAttemptBoardingInteraction(false, false);
			this.UpdateSelectShipInteraction(false);
			Game.Current.EventManager.UnregisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChanged));
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000117BC File Offset: 0x0000F9BC
		public void SetTargetedShip(MissionShip ship, float screenX = -5000f, float screenY = -5000f, float screenW = -1f)
		{
			if (ship == null)
			{
				this.HasTargetedShip = false;
				this.IsTargetedShipPlayerTeam = false;
				this.IsTargetedShipPlayerAllyTeam = false;
				this.IsTargetedShipEnemyTeam = false;
				this.TargetedShipPosition = new Vec2(-5000f, -5000f);
				this.TargetedShipWSign = -1;
				return;
			}
			this.HasTargetedShip = true;
			Team team = ship.Team;
			this.IsTargetedShipPlayerTeam = (team != null && team.TeamSide == 0);
			Team team2 = ship.Team;
			this.IsTargetedShipPlayerAllyTeam = (team2 != null && team2.TeamSide == 1);
			Team team3 = ship.Team;
			this.IsTargetedShipEnemyTeam = (team3 != null && team3.TeamSide == 2);
			this.TargetedShipPosition = new Vec2(screenX, screenY);
			this.TargetedShipWSign = ((screenW > 0f) ? 1 : -1);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00011880 File Offset: 0x0000FA80
		public void SetSailState(SailInput input)
		{
			MissionShipControlVM.SailStateVisual sailVisual = MissionShipControlVM.GetSailVisual(input);
			if (this._activeSailState == sailVisual)
			{
				return;
			}
			this.SailState = sailVisual.ToString();
			this._activeSailState = sailVisual;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x000118B8 File Offset: 0x0000FAB8
		public void SetOarsmanLevel(int level)
		{
			if (level == (int)this._activeOarsmenState)
			{
				return;
			}
			if (level == 0)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Idle;
			}
			else if (level == 1)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Normal;
			}
			else if (level == 2)
			{
				this._activeOarsmenState = MissionShipControlVM.OarsmenStateVisual.Fast;
			}
			else
			{
				Debug.FailedAssert(string.Format("Invalid oarsman state: {0}", level), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Missions\\ShipControl\\MissionShipControlVM.cs", "SetOarsmanLevel", 150);
			}
			this.OarsmenState = this._activeOarsmenState.ToString();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00011930 File Offset: 0x0000FB30
		public void SetSailType(bool hasLateenSail, bool hasSquareSail)
		{
			if (hasLateenSail && hasSquareSail)
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Hybrid;
			}
			else if (hasLateenSail)
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Lateen;
			}
			else
			{
				this._activeSailType = MissionShipControlVM.SailTypeVisual.Square;
			}
			this.SailType = (int)this._activeSailType;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0001195F File Offset: 0x0000FB5F
		private static MissionShipControlVM.SailStateVisual GetSailVisual(SailInput input)
		{
			switch (input)
			{
			case SailInput.Raised:
				return MissionShipControlVM.SailStateVisual.Raised;
			case SailInput.SquareSailsRaised:
				return MissionShipControlVM.SailStateVisual.SquareSailsRaised;
			case SailInput.Full:
				return MissionShipControlVM.SailStateVisual.Full;
			default:
				return MissionShipControlVM.SailStateVisual.Invalid;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001197C File Offset: 0x0000FB7C
		public void UpdateAttemptBoardingInteraction(bool canAttemptBoarding, bool isBoardingBlocked)
		{
			if (canAttemptBoarding)
			{
				TextObject textObject = GameTexts.FindText("str_key_action", null).SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "AttemptBoarding"), 1f)).SetTextVariable("ACTION", new TextObject("{=DJA4aQ8n}Attempt Boarding", null));
				this._attemptBoardingMessage.SetData(textObject, isBoardingBlocked);
			}
			if (canAttemptBoarding && !this._attemptBoardingMessage.IsDisplayed)
			{
				this._interactionInterfaceHandler.AddInteractionMessage(this._attemptBoardingMessage);
			}
			else if (!canAttemptBoarding && this._attemptBoardingMessage.IsDisplayed)
			{
				this._interactionInterfaceHandler.RemoveInteractionMessage(this._attemptBoardingMessage);
			}
			this._attemptBoardingMessage.IsDisabled = isBoardingBlocked;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011A30 File Offset: 0x0000FC30
		public void UpdateSelectShipInteraction(bool canSelectShip)
		{
			if (canSelectShip)
			{
				TextObject textObject = GameTexts.FindText("str_key_action", null).SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", "SelectShip"), 1f)).SetTextVariable("ACTION", new TextObject("{=QVlyuUu6}Select Ship", null));
				this._selectShipMessage.SetData(textObject, false);
			}
			if (canSelectShip && !this._selectShipMessage.IsDisplayed)
			{
				this._interactionInterfaceHandler.AddInteractionMessage(this._selectShipMessage);
				return;
			}
			if (!canSelectShip && this._selectShipMessage.IsDisplayed)
			{
				this._interactionInterfaceHandler.RemoveInteractionMessage(this._selectShipMessage);
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		private void OnTutorialNotificationElementIDChanged(TutorialNotificationElementChangeEvent obj)
		{
			this.IsSailHighlightActive = (obj.NewNotificationElementID == "SailToggle");
			this.IsOarsmenHighlightActive = (obj.NewNotificationElementID == "OarsmenToggle");
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00011B02 File Offset: 0x0000FD02
		public void SetChangeCameraKey(HotKey hotKey)
		{
			this.ChangeCameraKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromHotKey(hotKey, false));
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00011B16 File Offset: 0x0000FD16
		public void SetToggleSailKey(HotKey hotKey)
		{
			this.ToggleSailKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromHotKey(hotKey, false));
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00011B2A File Offset: 0x0000FD2A
		public void SetCutLooseKey(HotKey hotKey)
		{
			this.CutLooseKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromHotKey(hotKey, false));
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00011B3E File Offset: 0x0000FD3E
		public void SetToggleOarsmenKey(HotKey hotKey)
		{
			this.ToggleOarsmenKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromHotKey(hotKey, false));
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00011B52 File Offset: 0x0000FD52
		public void SetToggleBallistaKey(HotKey hotKey)
		{
			this.ToggleBallistaKey = new MissionShipControlVM.ShipControlInputKeyItemVM(InputKeyItemVM.CreateFromHotKey(hotKey, false));
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00011B66 File Offset: 0x0000FD66
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00011B6E File Offset: 0x0000FD6E
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ChangeCameraKey
		{
			get
			{
				return this._changeCameraKey;
			}
			set
			{
				if (value != this._changeCameraKey)
				{
					this._changeCameraKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ChangeCameraKey");
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00011B8C File Offset: 0x0000FD8C
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00011B94 File Offset: 0x0000FD94
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleSailKey
		{
			get
			{
				return this._toggleSailKey;
			}
			set
			{
				if (value != this._toggleSailKey)
				{
					this._toggleSailKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleSailKey");
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00011BB2 File Offset: 0x0000FDB2
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00011BBA File Offset: 0x0000FDBA
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM CutLooseKey
		{
			get
			{
				return this._cutLooseKey;
			}
			set
			{
				if (value != this._cutLooseKey)
				{
					this._cutLooseKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "CutLooseKey");
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00011BD8 File Offset: 0x0000FDD8
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00011BE0 File Offset: 0x0000FDE0
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleOarsmenKey
		{
			get
			{
				return this._toggleOarsmenKey;
			}
			set
			{
				if (value != this._toggleOarsmenKey)
				{
					this._toggleOarsmenKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleOarsmenKey");
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00011BFE File Offset: 0x0000FDFE
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00011C06 File Offset: 0x0000FE06
		[DataSourceProperty]
		public MissionShipControlVM.ShipControlInputKeyItemVM ToggleBallistaKey
		{
			get
			{
				return this._toggleBallistaKey;
			}
			set
			{
				if (value != this._toggleBallistaKey)
				{
					this._toggleBallistaKey = value;
					base.OnPropertyChangedWithValue<MissionShipControlVM.ShipControlInputKeyItemVM>(value, "ToggleBallistaKey");
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00011C24 File Offset: 0x0000FE24
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00011C2C File Offset: 0x0000FE2C
		[DataSourceProperty]
		public bool IsControllingShip
		{
			get
			{
				return this._isControllingShip;
			}
			set
			{
				if (value != this._isControllingShip)
				{
					this._isControllingShip = value;
					base.OnPropertyChangedWithValue(value, "IsControllingShip");
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00011C4A File Offset: 0x0000FE4A
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00011C52 File Offset: 0x0000FE52
		[DataSourceProperty]
		public bool IsUsingBallista
		{
			get
			{
				return this._isUsingBallista;
			}
			set
			{
				if (value != this._isUsingBallista)
				{
					this._isUsingBallista = value;
					base.OnPropertyChangedWithValue(value, "IsUsingBallista");
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00011C70 File Offset: 0x0000FE70
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00011C78 File Offset: 0x0000FE78
		[DataSourceProperty]
		public bool HasTargetedShip
		{
			get
			{
				return this._hasTargetedShip;
			}
			set
			{
				if (value != this._hasTargetedShip)
				{
					this._hasTargetedShip = value;
					base.OnPropertyChangedWithValue(value, "HasTargetedShip");
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00011C96 File Offset: 0x0000FE96
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00011C9E File Offset: 0x0000FE9E
		[DataSourceProperty]
		public bool IsTargetedShipPlayerTeam
		{
			get
			{
				return this._isTargetedShipPlayerTeam;
			}
			set
			{
				if (value != this._isTargetedShipPlayerTeam)
				{
					this._isTargetedShipPlayerTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipPlayerTeam");
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00011CBC File Offset: 0x0000FEBC
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		[DataSourceProperty]
		public bool IsTargetedShipPlayerAllyTeam
		{
			get
			{
				return this._isTargetedShipPlayerAllyTeam;
			}
			set
			{
				if (value != this._isTargetedShipPlayerAllyTeam)
				{
					this._isTargetedShipPlayerAllyTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipPlayerAllyTeam");
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00011CE2 File Offset: 0x0000FEE2
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00011CEA File Offset: 0x0000FEEA
		[DataSourceProperty]
		public bool IsTargetedShipEnemyTeam
		{
			get
			{
				return this._isTargetedShipEnemyTeam;
			}
			set
			{
				if (value != this._isTargetedShipEnemyTeam)
				{
					this._isTargetedShipEnemyTeam = value;
					base.OnPropertyChangedWithValue(value, "IsTargetedShipEnemyTeam");
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00011D08 File Offset: 0x0000FF08
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00011D10 File Offset: 0x0000FF10
		[DataSourceProperty]
		public bool TargetedShipHasAction
		{
			get
			{
				return this._targetedShipHasAction;
			}
			set
			{
				if (value != this._targetedShipHasAction)
				{
					this._targetedShipHasAction = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipHasAction");
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00011D2E File Offset: 0x0000FF2E
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00011D36 File Offset: 0x0000FF36
		[DataSourceProperty]
		public bool IsSailHighlightActive
		{
			get
			{
				return this._isSailHighlightActive;
			}
			set
			{
				if (value != this._isSailHighlightActive)
				{
					this._isSailHighlightActive = value;
					base.OnPropertyChangedWithValue(value, "IsSailHighlightActive");
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00011D54 File Offset: 0x0000FF54
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00011D5C File Offset: 0x0000FF5C
		[DataSourceProperty]
		public bool IsOarsmenHighlightActive
		{
			get
			{
				return this._isOarsmenHighlightActive;
			}
			set
			{
				if (value != this._isOarsmenHighlightActive)
				{
					this._isOarsmenHighlightActive = value;
					base.OnPropertyChangedWithValue(value, "IsOarsmenHighlightActive");
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00011D7A File Offset: 0x0000FF7A
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00011D82 File Offset: 0x0000FF82
		[DataSourceProperty]
		public MissionHitPointPropertiesVM ShipHitPoints
		{
			get
			{
				return this._shipHitPoints;
			}
			set
			{
				if (value != this._shipHitPoints)
				{
					this._shipHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "ShipHitPoints");
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00011DA0 File Offset: 0x0000FFA0
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		[DataSourceProperty]
		public MissionHitPointPropertiesVM SailHitPoints
		{
			get
			{
				return this._sailHitPoints;
			}
			set
			{
				if (value != this._sailHitPoints)
				{
					this._sailHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "SailHitPoints");
				}
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00011DC6 File Offset: 0x0000FFC6
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00011DCE File Offset: 0x0000FFCE
		[DataSourceProperty]
		public Vec2 TargetedShipPosition
		{
			get
			{
				return this._targetedShipPosition;
			}
			set
			{
				if (value != this._targetedShipPosition)
				{
					this._targetedShipPosition = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipPosition");
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00011DF1 File Offset: 0x0000FFF1
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00011DF9 File Offset: 0x0000FFF9
		[DataSourceProperty]
		public MissionHitPointPropertiesVM FireHitPoints
		{
			get
			{
				return this._fireHitPoints;
			}
			set
			{
				if (value != this._fireHitPoints)
				{
					this._fireHitPoints = value;
					base.OnPropertyChangedWithValue<MissionHitPointPropertiesVM>(value, "FireHitPoints");
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00011E17 File Offset: 0x00010017
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00011E1F File Offset: 0x0001001F
		[DataSourceProperty]
		public int TargetedShipWSign
		{
			get
			{
				return this._targetedShipWSign;
			}
			set
			{
				if (value != this._targetedShipWSign)
				{
					this._targetedShipWSign = value;
					base.OnPropertyChangedWithValue(value, "TargetedShipWSign");
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00011E3D File Offset: 0x0001003D
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00011E45 File Offset: 0x00010045
		[DataSourceProperty]
		public string SailState
		{
			get
			{
				return this._sailState;
			}
			set
			{
				if (value != this._sailState)
				{
					this._sailState = value;
					base.OnPropertyChangedWithValue<string>(value, "SailState");
				}
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00011E68 File Offset: 0x00010068
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00011E70 File Offset: 0x00010070
		[DataSourceProperty]
		public string OarsmenState
		{
			get
			{
				return this._oarsmenState;
			}
			set
			{
				if (value != this._oarsmenState)
				{
					this._oarsmenState = value;
					base.OnPropertyChangedWithValue<string>(value, "OarsmenState");
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00011E93 File Offset: 0x00010093
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00011E9B File Offset: 0x0001009B
		[DataSourceProperty]
		public Vec2 ProjectedWindDirection
		{
			get
			{
				return this._projectedWindDirection;
			}
			set
			{
				if (value != this._projectedWindDirection)
				{
					this._projectedWindDirection = value;
					base.OnPropertyChangedWithValue(value, "ProjectedWindDirection");
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00011EBE File Offset: 0x000100BE
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00011EC6 File Offset: 0x000100C6
		[DataSourceProperty]
		public int SailType
		{
			get
			{
				return this._sailType;
			}
			set
			{
				if (value != this._sailType)
				{
					this._sailType = value;
					base.OnPropertyChangedWithValue(value, "SailType");
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00011EE4 File Offset: 0x000100E4
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00011EEC File Offset: 0x000100EC
		[DataSourceProperty]
		public int BallistaAmmoCount
		{
			get
			{
				return this._ballistaAmmoCount;
			}
			set
			{
				if (value != this._ballistaAmmoCount)
				{
					this._ballistaAmmoCount = value;
					base.OnPropertyChangedWithValue(value, "BallistaAmmoCount");
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00011F0A File Offset: 0x0001010A
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00011F12 File Offset: 0x00010112
		[DataSourceProperty]
		public bool IsAmmoCountWarned
		{
			get
			{
				return this._isAmmoCountWarned;
			}
			set
			{
				if (value != this._isAmmoCountWarned)
				{
					this._isAmmoCountWarned = value;
					base.OnPropertyChangedWithValue(value, "IsAmmoCountWarned");
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00011F30 File Offset: 0x00010130
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00011F38 File Offset: 0x00010138
		[DataSourceProperty]
		public bool IsCutLooseOrderActive
		{
			get
			{
				return this._isCutLooseOrderActive;
			}
			set
			{
				if (value != this._isCutLooseOrderActive)
				{
					this._isCutLooseOrderActive = value;
					base.OnPropertyChangedWithValue(value, "IsCutLooseOrderActive");
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00011F56 File Offset: 0x00010156
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00011F5E File Offset: 0x0001015E
		[DataSourceProperty]
		public bool IsAttemptBoardingOrderActive
		{
			get
			{
				return this._isAttemptBoardingOrderActive;
			}
			set
			{
				if (value != this._isAttemptBoardingOrderActive)
				{
					this._isAttemptBoardingOrderActive = value;
					base.OnPropertyChangedWithValue(value, "IsAttemptBoardingOrderActive");
				}
			}
		}

		// Token: 0x04000150 RID: 336
		public const int WindSailSegmentCount = 24;

		// Token: 0x04000151 RID: 337
		private MissionShipControlVM.OarsmenStateVisual _activeOarsmenState;

		// Token: 0x04000152 RID: 338
		private MissionShipControlVM.SailStateVisual _activeSailState;

		// Token: 0x04000153 RID: 339
		private MissionShipControlVM.SailTypeVisual _activeSailType;

		// Token: 0x04000154 RID: 340
		private readonly IInteractionInterfaceHandler _interactionInterfaceHandler;

		// Token: 0x04000155 RID: 341
		private readonly MissionGenericInteractionItemVM _selectShipMessage;

		// Token: 0x04000156 RID: 342
		private readonly MissionGenericInteractionItemVM _attemptBoardingMessage;

		// Token: 0x04000157 RID: 343
		private MissionShipControlVM.ShipControlInputKeyItemVM _changeCameraKey;

		// Token: 0x04000158 RID: 344
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleSailKey;

		// Token: 0x04000159 RID: 345
		private MissionShipControlVM.ShipControlInputKeyItemVM _cutLooseKey;

		// Token: 0x0400015A RID: 346
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleOarsmenKey;

		// Token: 0x0400015B RID: 347
		private MissionShipControlVM.ShipControlInputKeyItemVM _toggleBallistaKey;

		// Token: 0x0400015C RID: 348
		private bool _isControllingShip;

		// Token: 0x0400015D RID: 349
		private bool _isUsingBallista;

		// Token: 0x0400015E RID: 350
		private bool _hasTargetedShip;

		// Token: 0x0400015F RID: 351
		private bool _isTargetedShipPlayerTeam;

		// Token: 0x04000160 RID: 352
		private bool _isTargetedShipPlayerAllyTeam;

		// Token: 0x04000161 RID: 353
		private bool _isTargetedShipEnemyTeam;

		// Token: 0x04000162 RID: 354
		private bool _targetedShipHasAction;

		// Token: 0x04000163 RID: 355
		private Vec2 _targetedShipPosition;

		// Token: 0x04000164 RID: 356
		private bool _isSailHighlightActive;

		// Token: 0x04000165 RID: 357
		private bool _isOarsmenHighlightActive;

		// Token: 0x04000166 RID: 358
		private int _targetedShipWSign;

		// Token: 0x04000167 RID: 359
		private string _sailState;

		// Token: 0x04000168 RID: 360
		private string _oarsmenState;

		// Token: 0x04000169 RID: 361
		private int _sailType;

		// Token: 0x0400016A RID: 362
		private Vec2 _projectedWindDirection;

		// Token: 0x0400016B RID: 363
		private int _ballistaAmmoCount;

		// Token: 0x0400016C RID: 364
		private bool _isAmmoCountWarned;

		// Token: 0x0400016D RID: 365
		private bool _isCutLooseOrderActive;

		// Token: 0x0400016E RID: 366
		private bool _isAttemptBoardingOrderActive;

		// Token: 0x0400016F RID: 367
		private MissionHitPointPropertiesVM _shipHitPoints;

		// Token: 0x04000170 RID: 368
		private MissionHitPointPropertiesVM _sailHitPoints;

		// Token: 0x04000171 RID: 369
		private MissionHitPointPropertiesVM _fireHitPoints;

		// Token: 0x02000070 RID: 112
		private enum SailStateVisual
		{
			// Token: 0x0400020D RID: 525
			Invalid = -1,
			// Token: 0x0400020E RID: 526
			Raised,
			// Token: 0x0400020F RID: 527
			SquareSailsRaised,
			// Token: 0x04000210 RID: 528
			Full
		}

		// Token: 0x02000071 RID: 113
		private enum OarsmenStateVisual
		{
			// Token: 0x04000212 RID: 530
			Invalid = -1,
			// Token: 0x04000213 RID: 531
			Idle,
			// Token: 0x04000214 RID: 532
			Normal,
			// Token: 0x04000215 RID: 533
			Fast
		}

		// Token: 0x02000072 RID: 114
		private enum SailTypeVisual
		{
			// Token: 0x04000217 RID: 535
			Square,
			// Token: 0x04000218 RID: 536
			Lateen,
			// Token: 0x04000219 RID: 537
			Hybrid
		}

		// Token: 0x02000073 RID: 115
		public class ShipControlInputKeyItemVM : ViewModel
		{
			// Token: 0x060004CF RID: 1231 RVA: 0x0001423D File Offset: 0x0001243D
			public ShipControlInputKeyItemVM(InputKeyItemVM key)
			{
				this.Key = key;
				this.RefreshValues();
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x00014252 File Offset: 0x00012452
			public override void RefreshValues()
			{
				base.RefreshValues();
				this.Key.RefreshValues();
			}

			// Token: 0x060004D1 RID: 1233 RVA: 0x00014265 File Offset: 0x00012465
			public override void OnFinalize()
			{
				base.OnFinalize();
				this.Key.OnFinalize();
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00014278 File Offset: 0x00012478
			// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00014280 File Offset: 0x00012480
			[DataSourceProperty]
			public bool IsVisible
			{
				get
				{
					return this._isVisible;
				}
				set
				{
					if (value != this._isVisible)
					{
						this._isVisible = value;
						base.OnPropertyChangedWithValue(value, "IsVisible");
					}
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001429E File Offset: 0x0001249E
			// (set) Token: 0x060004D5 RID: 1237 RVA: 0x000142A6 File Offset: 0x000124A6
			[DataSourceProperty]
			public bool IsDisabled
			{
				get
				{
					return this._isDisabled;
				}
				set
				{
					if (value != this._isDisabled)
					{
						this._isDisabled = value;
						base.OnPropertyChangedWithValue(value, "IsDisabled");
					}
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060004D6 RID: 1238 RVA: 0x000142C4 File Offset: 0x000124C4
			// (set) Token: 0x060004D7 RID: 1239 RVA: 0x000142CC File Offset: 0x000124CC
			[DataSourceProperty]
			public InputKeyItemVM Key
			{
				get
				{
					return this._key;
				}
				set
				{
					if (value != this._key)
					{
						this._key = value;
						base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "Key");
					}
				}
			}

			// Token: 0x0400021A RID: 538
			private bool _isVisible;

			// Token: 0x0400021B RID: 539
			private bool _isDisabled;

			// Token: 0x0400021C RID: 540
			private InputKeyItemVM _key;
		}
	}
}
