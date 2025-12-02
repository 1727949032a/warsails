using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B0 RID: 176
	public class ShipControllerMachine : UsableMachine
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x0006432E File Offset: 0x0006252E
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x00064336 File Offset: 0x00062536
		public MissionShip AttachedShip { get; private set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x0006433F File Offset: 0x0006253F
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x00064347 File Offset: 0x00062547
		public GameEntity ControllerEntity { get; private set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00064350 File Offset: 0x00062550
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x00064358 File Offset: 0x00062558
		public GameEntity HandTargetEntity { get; private set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00064361 File Offset: 0x00062561
		public float CaptureTimer
		{
			get
			{
				return this._captureTimer;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00064369 File Offset: 0x00062569
		public Vec3 BackCameraOffset
		{
			get
			{
				return this._cameraOffset;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00064371 File Offset: 0x00062571
		public Vec3 ShoulderCameraOffset
		{
			get
			{
				return this._shoulderCameraOffset;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00064379 File Offset: 0x00062579
		public Vec3 FrontCameraOffset
		{
			get
			{
				return this._frontCameraOffset;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00064381 File Offset: 0x00062581
		public float ShoulderCameraDistance
		{
			get
			{
				return this._shoulderCameraDistance;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00064389 File Offset: 0x00062589
		public float FrontCameraDistance
		{
			get
			{
				return this._frontCameraDistance;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00064391 File Offset: 0x00062591
		public float BackCameraFovMultiplier
		{
			get
			{
				return this._cameraFovMultiplier;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00064399 File Offset: 0x00062599
		public float ShoulderCameraFovMultiplier
		{
			get
			{
				return this._shoulderCameraFovMultiplier;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x000643A1 File Offset: 0x000625A1
		public float FrontCameraFovMultiplier
		{
			get
			{
				return this._frontCameraFovMultiplier;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000643A9 File Offset: 0x000625A9
		public Vec3 BackCameraTargetLocalPosition
		{
			get
			{
				GameEntity cameraTargetEntity = this._cameraTargetEntity;
				if (cameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return cameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000643C5 File Offset: 0x000625C5
		public Vec3 ShoulderCameraTargetLocalPosition
		{
			get
			{
				GameEntity shoulderCameraTargetEntity = this._shoulderCameraTargetEntity;
				if (shoulderCameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return shoulderCameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000643E1 File Offset: 0x000625E1
		public Vec3 FrontCameraTargetLocalPosition
		{
			get
			{
				GameEntity frontCameraTargetEntity = this._frontCameraTargetEntity;
				if (frontCameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return frontCameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00064400 File Offset: 0x00062600
		protected override void OnInit()
		{
			base.OnInit();
			this.AttachedShip = base.GameEntity.GetFirstScriptOfTypeInFamily<MissionShip>();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				if (weakGameEntity.Name == "controller")
				{
					this.ControllerEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
					this._rudderRotationEntity = this.ControllerEntity;
					this._rudderRotationEntityInitialLocalFrame = this._rudderRotationEntity.GetFrame();
					using (IEnumerator<WeakGameEntity> enumerator2 = weakGameEntity.GetChildren().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							WeakGameEntity weakGameEntity2 = enumerator2.Current;
							if (weakGameEntity2.Name == "hand_position")
							{
								this.HandTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity2);
							}
						}
						continue;
					}
				}
				if (weakGameEntity.Name == "hand_position")
				{
					this.HandTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
				else if (weakGameEntity.Name == "camera_target")
				{
					this._cameraTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
				else if (weakGameEntity.Name == "shoulder_camera_target")
				{
					this._shoulderCameraTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
				else if (weakGameEntity.Name == "front_camera_target")
				{
					this._frontCameraTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
			}
			if (this._rudderRotationEntity == null)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.Root.GetChildrenWithTagRecursive(list, "rudder_rotation_entity");
				foreach (WeakGameEntity weakGameEntity3 in list)
				{
					this._rudderRotationEntity = GameEntity.CreateFromWeakEntity(weakGameEntity3);
					this._rudderRotationEntityInitialLocalFrame = this._rudderRotationEntity.GetFrame();
				}
			}
			this._shipControlActionIndex = ActionIndexCache.Create(this._shipControlAction);
			this._shipCaptureActionIndex = ActionIndexCache.Create(this._shipCaptureAction);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.EnemyRangeToStopUsing = 5f;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0006466C File Offset: 0x0006286C
		public bool CheckControllerMachineFlags(bool editMode)
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			bool flag = false;
			list.Add(base.GameEntity);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				if (!Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 131072) && !Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 4096))
				{
					flag = true;
				}
			}
			if (flag)
			{
				string text = string.Format("In Root Entity {0}, {1}'s every descendant including itself must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name);
				if (editMode)
				{
					MBEditor.AddEntityWarning(base.GameEntity, text);
				}
			}
			return flag;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00064744 File Offset: 0x00062944
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00064748 File Offset: 0x00062948
		protected override void OnEditorTick(float dt)
		{
			if (!base.GameEntity.IsGhostObject())
			{
				this.UpdateVisualizer();
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0006476C File Offset: 0x0006296C
		public override void OnDeploymentFinished()
		{
			this.EnsureStandingPointComponents();
			if (this.AttachedShip.BattleSide != Mission.Current.PlayerTeam.Side)
			{
				base.PilotStandingPoint.SetUsableByAIOnly();
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x000647C6 File Offset: 0x000629C6
		private void EnsureStandingPointComponents()
		{
			if (base.PilotStandingPoint.GetComponent<ResetAnimationOnStopUsageComponent>() == null)
			{
				base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
				base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000647FC File Offset: 0x000629FC
		public override void OnPilotAssignedDuringSpawn()
		{
			this.EnsureStandingPointComponents();
			bool flag = MBAnimation.GetAnimationBlendsWithActionIndex(MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, ref this._shipControlActionIndex)) >= 0f;
			base.PilotAgent.SetActionChannel(1, ref this._shipControlActionIndex, false, 71L, flag ? 0.5f : 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			base.PilotAgent.TeleportToPosition(globalFrame.origin);
			base.PilotAgent.DisableScriptedMovement();
			Agent pilotAgent = base.PilotAgent;
			Vec2 vec = globalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			pilotAgent.SetMovementDirection(ref vec);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x000648D0 File Offset: 0x00062AD0
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			float num = this.AttachedShip.VisualRudderRotationPercentage * (float)MathF.Sign(base.GameEntity.GetGlobalScale().x);
			if (this._rudderRotationEntity != null)
			{
				MatrixFrame rudderRotationEntityInitialLocalFrame = this._rudderRotationEntityInitialLocalFrame;
				rudderRotationEntityInitialLocalFrame.rotation.RotateAboutUp(this.AttachedShip.VisualRudderRotation);
				this._rudderRotationEntity.SetLocalFrame(ref rudderRotationEntityInitialLocalFrame, false);
			}
			if (this._navalShipsLogic != null && base.PilotAgent == null)
			{
				Agent main = Agent.Main;
				bool flag;
				if (main == null)
				{
					flag = (null != null);
				}
				else
				{
					Formation formation = main.Formation;
					flag = (((formation != null) ? formation.Team : null) != null);
				}
				if (flag && this.AttachedShip.BattleSide != Agent.Main.Formation.Team.Side)
				{
					base.PilotStandingPoint.IsDisabledForPlayers = (!this.AttachedShip.CanBeTakenOver || !this.IsAttachedShipVacant() || !MissionShip.AreShipsConnected(this._navalShipsLogic.GetShipAssignment(Agent.Main.Formation.Team.TeamSide, Agent.Main.Formation.FormationIndex).MissionShip, this.AttachedShip));
				}
			}
			if (base.PilotAgent == null)
			{
				this._captureTimer = -1f;
			}
			if (base.PilotAgent != null)
			{
				if (this.IsAttachedShipVacant() && base.PilotAgent.Formation != null)
				{
					MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.PilotAgent.Formation.Team.TeamSide, base.PilotAgent.Formation.FormationIndex).MissionShip;
					if (!MissionShip.AreShipsConnected(missionShip, this.AttachedShip))
					{
						this._captureTimer = -1f;
						base.PilotAgent.StopUsingGameObject(true, 1);
						return;
					}
					if (base.PilotAgent.SetActionChannel(0, ref this._shipCaptureActionIndex, false, 0L, 0.5f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (this._captureTimer <= 0f)
						{
							this._captureTimer = 3f;
							return;
						}
						this._captureTimer -= dt;
						if (this._captureTimer <= 0f)
						{
							Agent pilotAgent = base.PilotAgent;
							base.PilotAgent.StopUsingGameObject(true, 1);
							this.OnShipCapturedByAgent(pilotAgent);
							missionShip.InvalidateActiveFormationTroopOnShipCache();
							this.AttachedShip.InvalidateActiveFormationTroopOnShipCache();
							return;
						}
					}
				}
				else
				{
					num = MBMath.Map(num, -1f, 1f, 0.95f, 0.05f);
					int animationIndexOfAction = MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, ref this._shipControlActionIndex);
					bool flag2 = MBAnimation.GetAnimationBlendsWithActionIndex(animationIndexOfAction) >= 0f;
					if (base.PilotAgent.SetActionChannel(1, ref this._shipControlActionIndex, false, 71L, flag2 ? num : 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (this.HandTargetEntity != null)
						{
							Vec3 origin = this.HandTargetEntity.GetGlobalFrame().origin;
							float currentActionProgress = base.PilotAgent.GetCurrentActionProgress(1);
							MatrixFrame frame = base.PilotAgent.Frame;
							MatrixFrame matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.MainHandBoneIndex, animationIndexOfAction, currentActionProgress);
							MatrixFrame matrixFrame2 = frame.TransformToParent(ref matrixFrame);
							matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.OffHandBoneIndex, animationIndexOfAction, currentActionProgress);
							MatrixFrame matrixFrame3 = frame.TransformToParent(ref matrixFrame);
							if (this._isLeftHandOnly)
							{
								matrixFrame3.origin = origin;
								Agent pilotAgent2 = base.PilotAgent;
								matrixFrame = MatrixFrame.Identity;
								pilotAgent2.SetHandInverseKinematicsFrame(ref matrixFrame3, ref matrixFrame);
								return;
							}
							if (this._isRightHandOnly)
							{
								matrixFrame2.origin = origin;
								Agent pilotAgent3 = base.PilotAgent;
								matrixFrame = MatrixFrame.Identity;
								pilotAgent3.SetHandInverseKinematicsFrame(ref matrixFrame, ref matrixFrame2);
								return;
							}
							Vec3 vec;
							if (!(this.ControllerEntity != null))
							{
								matrixFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
								vec = matrixFrame.rotation.s.NormalizedCopy();
							}
							else
							{
								matrixFrame = this.ControllerEntity.GetGlobalFrame();
								vec = matrixFrame.rotation.s.NormalizedCopy();
							}
							Vec3 vec2 = vec;
							float num2 = Vec3.DotProduct(vec2, matrixFrame2.origin - matrixFrame3.origin);
							matrixFrame2.origin = origin + 0.5f * num2 * vec2;
							matrixFrame3.origin = origin - 0.5f * num2 * vec2;
							base.PilotAgent.SetHandInverseKinematicsFrame(ref matrixFrame3, ref matrixFrame2);
							return;
						}
					}
					else
					{
						if (base.PilotAgent.IsInBeingStruckAction)
						{
							base.PilotAgent.ClearHandInverseKinematics();
							return;
						}
						base.PilotAgent.StopUsingGameObject(true, 1);
					}
				}
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00064D8F File Offset: 0x00062F8F
		private void OnShipCapturedByAgent(Agent captorAgent)
		{
			if (this._navalShipsLogic != null)
			{
				this._navalShipsLogic.SwapShipsBetweenTeams(this.AttachedShip, captorAgent.Formation);
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00064DB0 File Offset: 0x00062FB0
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00064DDF File Offset: 0x00062FDF
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00064DE8 File Offset: 0x00062FE8
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.AttachedShip.BattleSide == Mission.Current.PlayerTeam.Side)
			{
				return new TextObject("{=6PmvlYcT}Control the Ship", null);
			}
			if (!this.IsAttachedShipVacant())
			{
				return new TextObject("{=UrBktTYi}Clear the crew to capture the ship", null);
			}
			if (MissionShip.AreShipsConnected(this._navalShipsLogic.GetShipAssignment(Agent.Main.Formation.Team.TeamSide, Agent.Main.Formation.FormationIndex).MissionShip, this.AttachedShip))
			{
				return new TextObject("{=fOX1aVDv}Capture the ship", null);
			}
			if (this._overridenDescriptionForActiveEnemyShipControllerMachine != null)
			{
				return this._overridenDescriptionForActiveEnemyShipControllerMachine;
			}
			return new TextObject("{=lS53LgyN}You need to be boarded to capture the ship", null);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00064E9D File Offset: 0x0006309D
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipControllerMachineAI(this);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00064EA8 File Offset: 0x000630A8
		private void UpdateVisualizer()
		{
			WeakGameEntity weakGameEntity = base.GameEntity.GetFirstChildEntityWithTag("visualizer");
			StandingPoint firstScriptOfTypeRecursive = base.GameEntity.GetFirstScriptOfTypeRecursive<StandingPoint>();
			bool flag = false;
			if (this._shipControlActionIndex == ActionIndexCache.act_none || this._shipControlActionIndex.GetName() != this._shipControlAction)
			{
				this._shipControlActionIndex = ActionIndexCache.Create(this._shipControlAction);
				if (this._shipControlActionIndex != ActionIndexCache.act_none)
				{
					flag = (MBAnimation.GetAnimationBlendsWithActionIndex(MBActionSet.GetAnimationIndexOfAction(MBActionSet.GetActionSetWithIndex(0), ref this._shipControlActionIndex)) >= 0f);
				}
			}
			if (this._shipControlActionIndex != ActionIndexCache.act_none && firstScriptOfTypeRecursive != null)
			{
				WeakGameEntity gameEntity = firstScriptOfTypeRecursive.GameEntity;
				if (!weakGameEntity.IsValid)
				{
					GameEntity gameEntity2 = GameEntity.CreateEmpty(base.GameEntity.Scene, false, true, true);
					weakGameEntity = gameEntity2.WeakEntity;
					weakGameEntity.SetEntityFlags(weakGameEntity.EntityFlags | 131072);
					weakGameEntity.SetName("visualizer");
					weakGameEntity.AddTag("visualizer");
					MBActionSet actionSetWithIndex = MBActionSet.GetActionSetWithIndex(0);
					GameEntityExtensions.CreateAgentSkeleton(weakGameEntity, "human_skeleton", true, actionSetWithIndex, "human", MBObjectManager.Instance.GetObject<Monster>("human"));
					MBSkeletonExtensions.SetAgentActionChannel(weakGameEntity.Skeleton, 0, ref this._shipControlActionIndex, 0f, 0f, true, flag ? 0.5f : 0f);
					weakGameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("roman_cloth_tunic_a", true, false));
					weakGameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("casual_02_boots", true, false));
					weakGameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("hands_male_a", true, false));
					weakGameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("head_male_a", true, false));
					base.GameEntity.AddChild(gameEntity2.WeakEntity, false);
				}
			}
			if (weakGameEntity.IsValid)
			{
				MatrixFrame globalFrame = firstScriptOfTypeRecursive.GameEntity.GetGlobalFrame();
				weakGameEntity.SetGlobalFrame(ref globalFrame, true);
				if (MBSkeletonExtensions.GetActionAtChannel(weakGameEntity.Skeleton, 0) != this._shipControlActionIndex)
				{
					MBSkeletonExtensions.SetAgentActionChannel(weakGameEntity.Skeleton, 0, ref this._shipControlActionIndex, 0f, 0f, true, flag ? 0.5f : 0f);
				}
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000650E5 File Offset: 0x000632E5
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000650E8 File Offset: 0x000632E8
		public bool IsAttachedShipVacant()
		{
			return this.AttachedShip.Formation == null || (!this.AttachedShip.AnyActiveFormationTroopOnShip && this._navalAgentsLogic.GetReservedTroopsCountOfShip(this.AttachedShip) <= 0);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0006511F File Offset: 0x0006331F
		public override void OnMissionEnded()
		{
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00065121 File Offset: 0x00063321
		public void SetOverridenDescriptionForActiveEnemyShipControllerMachine(TextObject description)
		{
			this._overridenDescriptionForActiveEnemyShipControllerMachine = description;
		}

		// Token: 0x04000817 RID: 2071
		public const float CaptureTime = 3f;

		// Token: 0x04000818 RID: 2072
		private const string ControllerEntityName = "controller";

		// Token: 0x04000819 RID: 2073
		private const string HandTargetEntityName = "hand_position";

		// Token: 0x0400081A RID: 2074
		private const string CameraTargetEntityName = "camera_target";

		// Token: 0x0400081B RID: 2075
		private const string ShoulderCameraTargetEntityName = "shoulder_camera_target";

		// Token: 0x0400081C RID: 2076
		private const string FrontCameraTargetEntityName = "front_camera_target";

		// Token: 0x0400081D RID: 2077
		private const string RudderRotationEntityTag = "rudder_rotation_entity";

		// Token: 0x04000820 RID: 2080
		public GameEntity _rudderRotationEntity;

		// Token: 0x04000822 RID: 2082
		private MatrixFrame _rudderRotationEntityInitialLocalFrame;

		// Token: 0x04000823 RID: 2083
		private GameEntity _cameraTargetEntity;

		// Token: 0x04000824 RID: 2084
		private GameEntity _shoulderCameraTargetEntity;

		// Token: 0x04000825 RID: 2085
		private GameEntity _frontCameraTargetEntity;

		// Token: 0x04000826 RID: 2086
		private ActionIndexCache _shipControlActionIndex = ActionIndexCache.act_none;

		// Token: 0x04000827 RID: 2087
		private ActionIndexCache _shipCaptureActionIndex = ActionIndexCache.act_none;

		// Token: 0x04000828 RID: 2088
		private TextObject _overridenDescriptionForActiveEnemyShipControllerMachine;

		// Token: 0x04000829 RID: 2089
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400082A RID: 2090
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400082B RID: 2091
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _cameraOffset = new Vec3(0f, -20f, 5f, -1f);

		// Token: 0x0400082C RID: 2092
		[EditableScriptComponentVariable(true, "")]
		private string _shipControlAction = "act_ship_control_rudder_push_to_left_right_idle";

		// Token: 0x0400082D RID: 2093
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _shoulderCameraOffset = new Vec3(0f, 0f, 0f, -1f);

		// Token: 0x0400082E RID: 2094
		[EditableScriptComponentVariable(true, "")]
		private string _shipCaptureAction = "act_ship_control_rudder_push_to_left_right_idle";

		// Token: 0x0400082F RID: 2095
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _frontCameraOffset = new Vec3(0f, -10f, 2f, -1f);

		// Token: 0x04000830 RID: 2096
		[EditableScriptComponentVariable(true, "")]
		private float _shoulderCameraDistance = 2f;

		// Token: 0x04000831 RID: 2097
		[EditableScriptComponentVariable(true, "")]
		private bool _isLeftHandOnly;

		// Token: 0x04000832 RID: 2098
		[EditableScriptComponentVariable(true, "")]
		private float _frontCameraDistance = 10f;

		// Token: 0x04000833 RID: 2099
		[EditableScriptComponentVariable(true, "")]
		private bool _isRightHandOnly;

		// Token: 0x04000834 RID: 2100
		[EditableScriptComponentVariable(true, "")]
		private float _cameraFovMultiplier = 1f;

		// Token: 0x04000835 RID: 2101
		[EditableScriptComponentVariable(true, "")]
		private float _frontCameraFovMultiplier = 1f;

		// Token: 0x04000836 RID: 2102
		[EditableScriptComponentVariable(true, "")]
		private float _shoulderCameraFovMultiplier = 1f;

		// Token: 0x04000837 RID: 2103
		private float _captureTimer = -1f;
	}
}
