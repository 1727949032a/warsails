using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B3 RID: 179
	public class ShipOarMachine : UsableMachine, IShipOarScriptComponent
	{
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00065389 File Offset: 0x00063589
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00065391 File Offset: 0x00063591
		public ResetAnimationOnStopUsageComponent ResetAnimationOnStopUsageComponent { get; private set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0006539A File Offset: 0x0006359A
		public override bool IsFocusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000653A0 File Offset: 0x000635A0
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity weakGameEntity;
			WeakGameEntity weakGameEntity2;
			ShipOarDeck.LoadOarScriptEntity(base.GameEntity, out weakGameEntity, ref this._oarExtractedEntitialFrame, ref this._oarRetractedEntitialFrame, out weakGameEntity2);
			this._oarEntity = (weakGameEntity.IsValid ? GameEntity.CreateFromWeakEntity(weakGameEntity) : null);
			this._handTargetLocalFrame = (weakGameEntity2.IsValid ? weakGameEntity2.GetLocalFrame() : MatrixFrame.Identity);
			this._rowIdleActionIndex = ActionIndexCache.Create(this._rowIdleAction);
			this._rowLoopActionIndex = ActionIndexCache.Create(this._rowLoopAction);
			this._rowDeathActionIndex = ActionIndexCache.Create(this._rowDeathAction);
			this._rowSitDownActionIndex = ActionIndexCache.Create(this._rowSitDownAction);
			this._rowStandUpActionIndex = ActionIndexCache.Create(this._rowStandUpAction);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			base.GameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			this._oarMachineBaseBoundingBox = base.GameEntity.ComputeBoundingBoxFromLongestHalfDimension(2f);
			this.ResetAnimationOnStopUsageComponent = new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, true);
			this.EnemyRangeToStopUsing = 5f;
			base.PilotStandingPoint.SetIsDisabledForPlayersSynched(true);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000654B4 File Offset: 0x000636B4
		public void InitializeOar(MissionOar oar)
		{
			this._oar = oar;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x000654BD File Offset: 0x000636BD
		public override void OnDeploymentFinished()
		{
			this.EnsureStandingPointComponents();
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x000654C8 File Offset: 0x000636C8
		private void EnsureStandingPointComponents()
		{
			if (base.PilotStandingPoint.GetComponent<ResetAnimationOnStopUsageComponent>() == null)
			{
				base.PilotStandingPoint.AddComponent(this.ResetAnimationOnStopUsageComponent);
				base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
				base.PilotStandingPoint.AddComponent(new OverrideStrikeAndDeathActionDuringUsageComponent(ref ActionIndexCache.act_row_strike, ref this._rowDeathActionIndex));
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0006551E File Offset: 0x0006371E
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | 8;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00065528 File Offset: 0x00063728
		public void ArrangeOarBoundingBox()
		{
			base.GameEntity.SetManualLocalBoundingBox(ref this._oarMachineBaseBoundingBox);
			base.GameEntity.Parent.SetBoundingboxDirty();
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00065560 File Offset: 0x00063760
		protected override void OnBoundingBoxValidate()
		{
			BoundingBox boundingBox = base.GameEntity.ComputeBoundingBoxIncludeChildren();
			boundingBox.RelaxWithBoundingBox(this._oarMachineBaseBoundingBox);
			boundingBox.RecomputeRadius();
			base.GameEntity.RelaxLocalBoundingBox(ref boundingBox);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000655A0 File Offset: 0x000637A0
		public bool CheckOarMachineFlags(bool editMode)
		{
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				if (!Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 131072) && !Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 4096))
				{
					string text = string.Concat(new string[]
					{
						"Root Entity: ",
						base.GameEntity.Root.Name,
						" ",
						base.GameEntity.Name,
						"'s child ",
						weakGameEntity.Name,
						" must have Does not Affect Parent's Local Bounding Box flag."
					});
					if (editMode)
					{
						MBEditor.AddEntityWarning(weakGameEntity, text);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00065690 File Offset: 0x00063890
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._oar.SetSlowDownPhaseForDuration(slowDownMultiplier, slowDownDuration);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000656A0 File Offset: 0x000638A0
		public void RegisterRampEntityDisablingOar(GameEntity rampEntity)
		{
			if (this._disablingAttachmentRampEntities.Count == 0)
			{
				if (base.PilotStandingPoint.HasUser)
				{
					base.PilotStandingPoint.UserAgent.StopUsingGameObject(true, 1);
				}
				else if (base.PilotStandingPoint.HasAIMovingTo)
				{
					base.PilotStandingPoint.MovingAgent.StopUsingGameObject(true, 1);
				}
				base.PilotStandingPoint.SetIsDeactivatedSynched(true);
			}
			if (!this._disablingAttachmentRampEntities.Contains(rampEntity))
			{
				this._disablingAttachmentRampEntities.Add(rampEntity);
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00065720 File Offset: 0x00063920
		public void DeregisterRampEntityDisablingOar(GameEntity rampEntity)
		{
			if (this._disablingAttachmentRampEntities.Remove(rampEntity) && this._disablingAttachmentRampEntities.Count == 0)
			{
				base.PilotStandingPoint.SetIsDeactivatedSynched(false);
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00065749 File Offset: 0x00063949
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0006574C File Offset: 0x0006394C
		public override void OnPilotAssignedDuringSpawn()
		{
			this.EnsureStandingPointComponents();
			this._lastPilotAgent = base.PilotAgent;
			this._isPilotSitting = true;
			base.PilotAgent.SetActionChannel(0, ref this._rowIdleActionIndex, false, 0L, 0f, 1f, 0f, 0f, 1f, false, -0.2f, 0, true);
			Vec3 animationDisplacementAtProgress = MBAnimation.GetAnimationDisplacementAtProgress(MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, ref this._rowSitDownActionIndex), 1f);
			MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			globalFrame.rotation.Orthonormalize();
			Vec3 vec = globalFrame.TransformToParent(ref animationDisplacementAtProgress);
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			Vec2 vec2 = asVec.Normalized();
			base.PilotAgent.TeleportToPosition(vec);
			base.PilotAgent.DisableScriptedMovement();
			base.PilotAgent.SetMovementDirection(ref vec2);
			Agent pilotAgent = base.PilotAgent;
			asVec = vec.AsVec2;
			Vec3 vec3 = vec2.ToVec3(0f);
			pilotAgent.SetTargetPositionAndDirection(ref asVec, ref vec3);
			this._oar.SetOarForceMultiplierFromUserAgent(MissionGameModels.Current.MissionShipParametersModel.CalculateOarForceMultiplier(base.PilotAgent, 1f));
			this._oar.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0006588A File Offset: 0x00063A8A
		public void StartDelayedPilotRemoval(Agent.StopUsingGameObjectFlags flags)
		{
			if (this._pilotRemovalTime.Item1 <= 0f)
			{
				this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(Mission.Current.CurrentTime + MBRandom.RandomFloat * 2f, flags);
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x000658C0 File Offset: 0x00063AC0
		protected override void OnTickParallel2(float dt)
		{
			MatrixFrame matrixFrame;
			if (this._lastPilotAgent != base.PilotAgent)
			{
				UsableMissionObject pilotStandingPoint = base.PilotStandingPoint;
				matrixFrame = MatrixFrame.Identity;
				pilotStandingPoint.SetCustomLocalFrame(ref matrixFrame);
				base.PilotStandingPoint.LockUserFrames = true;
				this._isPilotSitting = false;
				if (base.PilotAgent != null)
				{
					WorldFrame userFrameForAgent = base.PilotStandingPoint.GetUserFrameForAgent(base.PilotAgent);
					Agent pilotAgent = base.PilotAgent;
					Vec2 vec = userFrameForAgent.Origin.AsVec2;
					pilotAgent.SetTargetPositionAndDirection(ref vec, ref userFrameForAgent.Rotation.f);
					base.PilotAgent.SetScriptedFlags(base.PilotAgent.GetScriptedFlags() | 2);
					this._oar.SetOarForceMultiplierFromUserAgent(MissionGameModels.Current.MissionShipParametersModel.CalculateOarForceMultiplier(base.PilotAgent, 1f));
				}
			}
			this._lastPilotAgent = base.PilotAgent;
			bool flag = base.PilotAgent != null;
			bool flag2 = false;
			this._oar.SetUsed(flag, flag ? base.PilotAgent.Index : -1);
			MissionOar oar = this._oar;
			matrixFrame = base.GameEntity.GetLocalFrame();
			MatrixFrame localFrame = this._oarEntity.GetLocalFrame();
			MatrixFrame matrixFrame2 = oar.ComputeOarEntityFrame(dt, matrixFrame, localFrame, this._oarExtractedEntitialFrame, this._oarRetractedEntitialFrame, this._lastIdleTime, false);
			this._oarEntity.SetLocalFrame(ref matrixFrame2, false);
			if (flag)
			{
				if (this._pilotRemovalTime.Item1 > 0f && this._pilotRemovalTime.Item1 < Mission.Current.CurrentTime)
				{
					base.PilotAgent.StopUsingGameObjectMT(true, this._pilotRemovalTime.Item2);
					this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(0f, 0);
				}
				else if (!this._isPilotSitting)
				{
					if (base.PilotAgent.GetCurrentAction(0) != this._rowStandUpActionIndex)
					{
						if (base.PilotAgent.MovementLockedState != null)
						{
							MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
							Agent pilotAgent2 = base.PilotAgent;
							Vec2 vec = globalFrame.origin.AsVec2;
							pilotAgent2.SetTargetPositionAndDirection(ref vec, ref globalFrame.rotation.f);
							base.PilotStandingPoint.LockUserFrames = true;
							vec = globalFrame.rotation.f.AsVec2;
							if (Vec2.DotProduct(vec.Normalized(), base.PilotAgent.GetMovementDirection() * 1.5f) > 0.99f)
							{
								vec = base.PilotAgent.GetTargetPosition();
								Vec3 vec2 = base.PilotAgent.Position;
								if (vec.DistanceSquared(vec2.AsVec2) < 0.01f)
								{
									base.PilotAgent.ClearTargetFrame();
									base.PilotAgent.SetActionChannel(0, ref this._rowSitDownActionIndex, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
									base.PilotStandingPoint.LockUserFrames = false;
								}
							}
						}
						else if (base.PilotAgent.GetCurrentAction(0) == this._rowSitDownActionIndex)
						{
							MatrixFrame globalFrame2 = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
							Agent pilotAgent3 = base.PilotAgent;
							Vec2 vec = globalFrame2.origin.AsVec2;
							pilotAgent3.SetTargetPositionAndDirection(ref vec, ref globalFrame2.rotation.f);
							base.PilotAgent.ClearTargetFrame();
							base.PilotStandingPoint.LockUserFrames = false;
							if (base.PilotAgent.GetCurrentActionProgress(0) > 0.99f)
							{
								this._isPilotSitting = true;
								base.PilotAgent.SetActionChannel(0, ref ActionIndexCache.act_usage_row_idle_no_hold, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
							else if (base.PilotAgent.GetCurrentActionProgress(0) > 0.25f)
							{
								flag2 = true;
							}
						}
						else
						{
							base.PilotAgent.StopUsingGameObjectMT(true, 1);
						}
					}
				}
				else
				{
					int animationIndexOfAction = MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, ref this._rowSitDownActionIndex);
					UsableMissionObject pilotStandingPoint2 = base.PilotStandingPoint;
					Mat3 identity = Mat3.Identity;
					Vec3 vec2 = MBAnimation.GetAnimationDisplacementAtProgress(animationIndexOfAction, 1f);
					matrixFrame = new MatrixFrame(ref identity, ref vec2);
					pilotStandingPoint2.SetCustomLocalFrame(ref matrixFrame);
					base.PilotStandingPoint.LockUserFrames = true;
					if (this._oar.IsExtracted)
					{
						float num = ((this._oar.VisualPhase + 1.5707964f) / 6.2831855f + 1f) % 1f;
						bool flag3 = this._oar.IsInRowingMotion();
						ActionIndexCache actionIndexCache = flag3 ? this._rowLoopActionIndex : this._rowIdleActionIndex;
						ActionIndexCache actionIndexCache2 = base.PilotAgent.GetCurrentAction(0);
						ActionIndexCache actionIndexCache3 = base.PilotAgent.GetCurrentAction(1);
						if (base.PilotAgent.SetActionChannel(0, ref actionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							actionIndexCache2 = actionIndexCache;
							if (flag3)
							{
								base.PilotAgent.SetCurrentActionProgress(0, num);
							}
						}
						bool isInBeingStruckAction = base.PilotAgent.IsInBeingStruckAction;
						if (!isInBeingStruckAction && base.PilotAgent.SetActionChannel(1, ref actionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							actionIndexCache3 = actionIndexCache;
							if (flag3)
							{
								base.PilotAgent.SetCurrentActionProgress(1, num);
							}
						}
						if (isInBeingStruckAction || (actionIndexCache2 == actionIndexCache && actionIndexCache3 == actionIndexCache))
						{
							MBActionSet actionSet = base.PilotAgent.ActionSet;
							ActionIndexCache actionIndexCache4 = (actionIndexCache3 != ActionIndexCache.act_none) ? actionIndexCache3 : actionIndexCache2;
							int animationIndexOfAction2 = MBActionSet.GetAnimationIndexOfAction(actionSet, ref actionIndexCache4);
							MatrixFrame frame = base.PilotAgent.Frame;
							matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.MainHandBoneIndex, animationIndexOfAction2, num);
							MatrixFrame matrixFrame3 = frame.TransformToParent(ref matrixFrame);
							matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.OffHandBoneIndex, animationIndexOfAction2, num);
							MatrixFrame matrixFrame4 = frame.TransformToParent(ref matrixFrame);
							matrixFrame = this._oarEntity.GetGlobalFrame();
							Vec3 vec3 = matrixFrame.rotation.f.NormalizedCopy();
							float num2 = Vec3.DotProduct(vec3, matrixFrame3.origin - matrixFrame4.origin);
							matrixFrame = this._oarEntity.GetGlobalFrame();
							MatrixFrame matrixFrame5 = matrixFrame.TransformToParent(ref this._handTargetLocalFrame);
							matrixFrame3.origin = matrixFrame5.origin + 0.5f * num2 * vec3;
							matrixFrame4.origin = matrixFrame5.origin - 0.5f * num2 * vec3;
							base.PilotAgent.SetHandInverseKinematicsFrame(ref matrixFrame4, ref matrixFrame3);
						}
						else
						{
							base.PilotAgent.ClearHandInverseKinematics();
							base.PilotAgent.StopUsingGameObjectMT(true, 1);
						}
					}
					else
					{
						base.PilotAgent.SetActionChannel(0, ref ActionIndexCache.act_usage_row_idle_no_hold, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						if (!base.PilotAgent.IsInBeingStruckAction)
						{
							base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_usage_row_idle_no_hold, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						}
						base.PilotAgent.ClearHandInverseKinematics();
					}
				}
			}
			else
			{
				UsableMissionObject pilotStandingPoint3 = base.PilotStandingPoint;
				matrixFrame = MatrixFrame.Identity;
				pilotStandingPoint3.SetCustomLocalFrame(ref matrixFrame);
				base.PilotStandingPoint.LockUserFrames = true;
				this._isPilotSitting = false;
				this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(0f, 0);
			}
			this.ResetAnimationOnStopUsageComponent.UpdateSuccessfulResetAction((base.PilotAgent != null && (this._isPilotSitting || flag2) && base.PilotAgent.Mission.Mode != 6) ? this._rowStandUpActionIndex : ActionIndexCache.act_none);
			if (!flag || !this._oar.IsExtracted)
			{
				this._lastIdleTime = Mission.Current.CurrentTime;
			}
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0006608F File Offset: 0x0006428F
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00066096 File Offset: 0x00064296
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x000660C5 File Offset: 0x000642C5
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=4b2SXZG8}Oar", null);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000660D2 File Offset: 0x000642D2
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipOarMachineAI(this);
		}

		// Token: 0x0400083B RID: 2107
		private GameEntity _oarEntity;

		// Token: 0x0400083C RID: 2108
		private MatrixFrame _handTargetLocalFrame;

		// Token: 0x0400083D RID: 2109
		private MatrixFrame _oarExtractedEntitialFrame;

		// Token: 0x0400083E RID: 2110
		private MatrixFrame _oarRetractedEntitialFrame;

		// Token: 0x0400083F RID: 2111
		private MissionOar _oar;

		// Token: 0x04000840 RID: 2112
		private float _lastIdleTime;

		// Token: 0x04000841 RID: 2113
		private ActionIndexCache _rowIdleActionIndex;

		// Token: 0x04000842 RID: 2114
		private ActionIndexCache _rowLoopActionIndex;

		// Token: 0x04000843 RID: 2115
		private ActionIndexCache _rowDeathActionIndex;

		// Token: 0x04000844 RID: 2116
		private ActionIndexCache _rowSitDownActionIndex;

		// Token: 0x04000845 RID: 2117
		private ActionIndexCache _rowStandUpActionIndex;

		// Token: 0x04000846 RID: 2118
		private bool _isPilotSitting;

		// Token: 0x04000848 RID: 2120
		private Agent _lastPilotAgent;

		// Token: 0x04000849 RID: 2121
		private ValueTuple<float, Agent.StopUsingGameObjectFlags> _pilotRemovalTime;

		// Token: 0x0400084A RID: 2122
		private readonly List<GameEntity> _disablingAttachmentRampEntities = new List<GameEntity>();

		// Token: 0x0400084B RID: 2123
		private BoundingBox _oarMachineBaseBoundingBox;

		// Token: 0x0400084C RID: 2124
		[EditableScriptComponentVariable(true, "")]
		private string _rowIdleAction = "act_usage_row_idle_right";

		// Token: 0x0400084D RID: 2125
		[EditableScriptComponentVariable(true, "")]
		private string _rowLoopAction = "act_usage_row_loop_right";

		// Token: 0x0400084E RID: 2126
		[EditableScriptComponentVariable(true, "")]
		private string _rowDeathAction = "act_row_death_right";

		// Token: 0x0400084F RID: 2127
		[EditableScriptComponentVariable(true, "")]
		private string _rowSitDownAction = "act_row_sit_down_right";

		// Token: 0x04000850 RID: 2128
		[EditableScriptComponentVariable(true, "")]
		private string _rowStandUpAction = "act_row_stand_up_right";
	}
}
