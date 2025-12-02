using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Hints;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;

namespace NavalDLC.Storyline
{
	// Token: 0x02000029 RID: 41
	public class NavalStorylineAlleyFightCinematicController : MissionLogic
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000D861 File Offset: 0x0000BA61
		private TextObject SkipHintText
		{
			get
			{
				return new TextObject("{=FiSENWMB}Skip Cinematic", null);
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060001F4 RID: 500 RVA: 0x0000D870 File Offset: 0x0000BA70
		// (remove) Token: 0x060001F5 RID: 501 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		public event Action<NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState> OnCinematicStateChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060001F6 RID: 502 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
		// (remove) Token: 0x060001F7 RID: 503 RVA: 0x0000D918 File Offset: 0x0000BB18
		public event Action<float, float, float> OnFightEndedEvent;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060001F8 RID: 504 RVA: 0x0000D950 File Offset: 0x0000BB50
		// (remove) Token: 0x060001F9 RID: 505 RVA: 0x0000D988 File Offset: 0x0000BB88
		public event Action<Vec3> OnConversationSetupEvent;

		// Token: 0x060001FA RID: 506 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
		public override void OnMissionTick(float dt)
		{
			if (!this._isMissionInitialized)
			{
				this.Initialize();
			}
			this.TickCinematic(dt);
			if (this._isPostFightConversationQueued)
			{
				this._postFightDialogueFadeTimer += dt;
				if (!this._isConversationSetup && this._postFightDialogueFadeTimer >= 0.75f)
				{
					this._isConversationSetup = true;
					this._missionController.SetupConversation();
				}
				if (this._postFightDialogueFadeTimer >= 1.75f)
				{
					this._isPostFightConversationQueued = false;
					this._missionController.StartPostFightConversation();
				}
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000DA40 File Offset: 0x0000BC40
		private void Initialize()
		{
			this._isMissionInitialized = true;
			this.UpdateEntityReferences();
			this._missionController = base.Mission.GetMissionBehavior<NavalStorylineAlleyFightMissionController>();
			this._missionHintLogic = base.Mission.GetMissionBehavior<MissionHintLogic>();
			this._cinematicTriggerZone = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("trigger_cutscene"));
			this._cameraEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_camera"));
			this._cameraEntity2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_camera_2"));
			this._currentCameraEntity = this._cameraEntity;
			SoundManager.SetListenerFrame(this._currentCameraEntity.GetGlobalFrame(), this._currentCameraEntity.GlobalPosition);
			this._enemyCharacterObject = this._missionController.GetEnemyCharacterObject();
			this._allLines = new List<NavalStorylineAlleyFightCinematicController.ConversationLine>
			{
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=4nAQl8Vx}Listen, you lot, I'm in a bit of a hurry. If I give you a penny each will you stop pestering me?", null), NavalStorylineData.Gangradir.CharacterObject),
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=p7Gxhb6O}You're Gunnar of Lagshofn, aren't you? We've got a message from the Sea Hounds for you.", null), this._enemyCharacterObject),
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=G6NrtQuF}You’ve got a message from those curs? Out with it, then. What’s your message?", null), NavalStorylineData.Gangradir.CharacterObject),
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=OMpfszRu}The message... the message is that you will die, you damn fool.", null), this._enemyCharacterObject),
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=qtz4B25N}And how should I die, then? Of old age, while you three work up the courage to attack a wizened graybeard? Go on, you've delivered your message, now scamper off.", null), NavalStorylineData.Gangradir.CharacterObject),
				new NavalStorylineAlleyFightCinematicController.ConversationLine(new TextObject("{=Nmv85ZfP}We’ll send you down to the Pale One right now. Kill him, boys!", null), this._enemyCharacterObject)
			};
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000DC03 File Offset: 0x0000BE03
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000DC1B File Offset: 0x0000BE1B
		public void GetCameraFrame(out Vec3 position, out Vec3 forward)
		{
			if (!this._isMissionInitialized)
			{
				this.Initialize();
			}
			position = this._currentCameraEntity.GlobalPosition;
			forward = this._currentCameraEntity.GetGlobalFrame().rotation.f;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000DC57 File Offset: 0x0000BE57
		public float GetFadeDuration()
		{
			return 1f;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000DC5E File Offset: 0x0000BE5E
		private void SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState newState)
		{
			this._cinematicTimer = 0f;
			this._currentCinematicState = newState;
			this.OnCinematicStateChanged(this._currentCinematicState);
			if (newState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FirstCamera)
			{
				this.ShowSkipCinematicHintText();
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000DC90 File Offset: 0x0000BE90
		private void TickCinematic(float dt)
		{
			if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.Completed)
			{
				return;
			}
			if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.Ready && Agent.Main != null && this._cinematicTriggerZone.GlobalPosition.DistanceSquared(Agent.Main.Position) <= 9f)
			{
				if (Mission.Current.CameraIsFirstPerson)
				{
					Mission.Current.CameraIsFirstPerson = false;
				}
				this._missionController.OnCinematicStarted();
				this.SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeOut);
			}
			this._cinematicTimer += dt;
			if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeOut)
			{
				if (this._cinematicTimer >= 1f)
				{
					this.ActivatePlayerEavesdropAnimation();
					this.SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeIn);
				}
			}
			else if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.InitialFadeIn)
			{
				if (this._cinematicTimer >= 1f)
				{
					this.ActivatePlayerEavesdropAnimation();
					foreach (NavalStorylineAlleyFightCinematicController.ConversationLine conversationLine in this._allLines)
					{
						MBInformationManager.DialogNotificationHandle handle = CampaignInformationManager.AddDialogLine(conversationLine.Line, conversationLine.Speaker, conversationLine.Speaker.FirstCivilianEquipment, 0, 4);
						conversationLine.Handle = handle;
					}
					this.SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FirstCamera);
				}
			}
			else if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FirstCamera)
			{
				if (this._cinematicTimer >= 10f)
				{
					this._currentCameraEntity = this._cameraEntity2;
					this.SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FinalCamera);
					SoundManager.SetListenerFrame(this._currentCameraEntity.GetGlobalFrame(), this._currentCameraEntity.GlobalPosition);
				}
			}
			else if (this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FinalCamera)
			{
				if (this._allLines.TrueForAll((NavalStorylineAlleyFightCinematicController.ConversationLine x) => CampaignInformationManager.GetStatusOfDialogNotification(x.Handle) == 0))
				{
					this.FinishCinematic();
				}
			}
			this.HandleSkipCinematic();
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000DE54 File Offset: 0x0000C054
		private void ActivatePlayerEavesdropAnimation()
		{
			if (Agent.Main.GetCurrentAction(0) != ActionIndexCache.act_cutscene_npc_argue_player_1)
			{
				Agent.Main.TryToSheathWeaponInHand(1, 1);
				Agent.Main.TryToSheathWeaponInHand(0, 1);
				Agent.Main.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				Agent.Main.SetActionChannel(1, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_player_wait"));
				Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
				Agent.Main.SetActionChannel(0, ref ActionIndexCache.act_cutscene_npc_argue_player_1, true, 0L, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000DF70 File Offset: 0x0000C170
		private void FinishCinematic()
		{
			this.SetCinematicState(NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.Completed);
			this._missionController.StartFight();
			Agent.Main.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			this._missionHintLogic.Clear();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		private void HandleSkipCinematic()
		{
			if ((this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FirstCamera || this._currentCinematicState == NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState.FinalCamera) && Mission.Current.InputManager.IsGameKeyDown(14))
			{
				if (this._allLines.Any((NavalStorylineAlleyFightCinematicController.ConversationLine x) => CampaignInformationManager.GetStatusOfDialogNotification(x.Handle) > 0))
				{
					foreach (NavalStorylineAlleyFightCinematicController.ConversationLine conversationLine in this._allLines)
					{
						CampaignInformationManager.ClearDialogNotification(conversationLine.Handle, false);
					}
					this.FinishCinematic();
				}
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000E080 File Offset: 0x0000C280
		public void OnFightEnded()
		{
			this._isPostFightConversationQueued = true;
			this.OnFightEndedEvent(0.75f, 1f, 0.75f);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000E0A4 File Offset: 0x0000C2A4
		private void ShowSkipCinematicHintText()
		{
			if (this._missionHintLogic.ActiveHint != null)
			{
				this._missionHintLogic.Clear();
			}
			MissionHint activeHint = MissionHint.CreateWithKeyAndAction(this.SkipHintText, HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 14));
			this._missionHintLogic.SetActiveHint(activeHint);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000E0ED File Offset: 0x0000C2ED
		public void OnConversationSetup(Vec3 direction)
		{
			this.OnConversationSetupEvent(direction);
		}

		// Token: 0x0400011E RID: 286
		private const float CinematicTriggerRadius = 3f;

		// Token: 0x0400011F RID: 287
		private const float FadeDuration = 1f;

		// Token: 0x04000120 RID: 288
		private const float FirstCameraDuration = 10f;

		// Token: 0x04000121 RID: 289
		private const int SkipHotKey = 14;

		// Token: 0x04000122 RID: 290
		private bool _isMissionInitialized;

		// Token: 0x04000123 RID: 291
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x04000124 RID: 292
		private GameEntity _currentCameraEntity;

		// Token: 0x04000125 RID: 293
		private GameEntity _cameraEntity;

		// Token: 0x04000126 RID: 294
		private GameEntity _cameraEntity2;

		// Token: 0x04000127 RID: 295
		private GameEntity _cinematicTriggerZone;

		// Token: 0x04000128 RID: 296
		private NavalStorylineAlleyFightCinematicController.NavalAlleyFightCinematicState _currentCinematicState;

		// Token: 0x04000129 RID: 297
		private float _cinematicTimer;

		// Token: 0x0400012A RID: 298
		private NavalStorylineAlleyFightMissionController _missionController;

		// Token: 0x0400012B RID: 299
		private MissionHintLogic _missionHintLogic;

		// Token: 0x0400012C RID: 300
		private List<NavalStorylineAlleyFightCinematicController.ConversationLine> _allLines;

		// Token: 0x0400012D RID: 301
		private CharacterObject _enemyCharacterObject;

		// Token: 0x04000131 RID: 305
		private bool _isPostFightConversationQueued;

		// Token: 0x04000132 RID: 306
		private float _postFightDialogueFadeTimer;

		// Token: 0x04000133 RID: 307
		private bool _isConversationSetup;

		// Token: 0x04000134 RID: 308
		private const float PostFightDialogueFadeOutDuration = 0.75f;

		// Token: 0x04000135 RID: 309
		private const float PostFightDialogueBlackDuration = 1f;

		// Token: 0x04000136 RID: 310
		private const float PostFightDialogueFadeInDuration = 0.75f;

		// Token: 0x02000180 RID: 384
		public enum NavalAlleyFightCinematicState
		{
			// Token: 0x04000B77 RID: 2935
			Ready,
			// Token: 0x04000B78 RID: 2936
			InitialFadeOut,
			// Token: 0x04000B79 RID: 2937
			InitialFadeIn,
			// Token: 0x04000B7A RID: 2938
			FirstCamera,
			// Token: 0x04000B7B RID: 2939
			FinalCamera,
			// Token: 0x04000B7C RID: 2940
			Completed
		}

		// Token: 0x02000181 RID: 385
		private class ConversationLine
		{
			// Token: 0x06001717 RID: 5911 RVA: 0x0009DBC9 File Offset: 0x0009BDC9
			public ConversationLine(TextObject line, CharacterObject speaker)
			{
				this.Line = line;
				this.Speaker = speaker;
			}

			// Token: 0x04000B7D RID: 2941
			public TextObject Line;

			// Token: 0x04000B7E RID: 2942
			public CharacterObject Speaker;

			// Token: 0x04000B7F RID: 2943
			public MBInformationManager.DialogNotificationHandle Handle;
		}
	}
}
