using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009C RID: 156
	[ScriptComponentParams("ship_visual_only", "sail_visual")]
	public class SailVisual : ScriptComponentBehavior
	{
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00050E79 File Offset: 0x0004F079
		public float TotalFoldDuration
		{
			get
			{
				return this._totalFoldDuration;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00050E81 File Offset: 0x0004F081
		public float TotalUnfoldDuration
		{
			get
			{
				return this._totalUnfoldDuration;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00050E89 File Offset: 0x0004F089
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00050E91 File Offset: 0x0004F091
		public ClothSimulatorComponent SailClothComponent { get; private set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00050E9A File Offset: 0x0004F09A
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x00050EA2 File Offset: 0x0004F0A2
		public GameEntity SailSkeletonEntity { get; private set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00050EAB File Offset: 0x0004F0AB
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00050EB3 File Offset: 0x0004F0B3
		public GameEntity SailYawRotationEntity { get; private set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00050EBC File Offset: 0x0004F0BC
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x00050EC4 File Offset: 0x0004F0C4
		public ClothSimulatorComponent SailTopBannerClothComponent { get; private set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00050ECD File Offset: 0x0004F0CD
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x00050ED5 File Offset: 0x0004F0D5
		public GameEntity SailTopBannerEntity { get; private set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00050EDE File Offset: 0x0004F0DE
		public SailVisual.SailType Type
		{
			get
			{
				return this._sailType;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00050EE6 File Offset: 0x0004F0E6
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x00050EEE File Offset: 0x0004F0EE
		public ShipVisual ShipVisual { get; private set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00050EF7 File Offset: 0x0004F0F7
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00050EFF File Offset: 0x0004F0FF
		public bool SailEnabled { get; set; } = true;

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00050F08 File Offset: 0x0004F108
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00050F10 File Offset: 0x0004F110
		public bool SoundsEnabled { get; set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00050F19 File Offset: 0x0004F119
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00050F21 File Offset: 0x0004F121
		public bool FoldAnimationEnabled { get; set; } = true;

		// Token: 0x06000B88 RID: 2952 RVA: 0x00050F2C File Offset: 0x0004F12C
		internal SailVisual()
		{
			this._ongoingAnimationData.CurrentProgress = 0f;
			this._ongoingAnimationData.RealProgress = 0f;
			this._ongoingAnimationData.FoldIsOngoing = false;
			this._ongoingAnimationData.UnfoldIsOngoing = false;
			this._ongoingAnimationData.LeftVertexPositions = null;
			this._ongoingAnimationData.RightVertexPositions = null;
			this._ongoingAnimationData.CenterVertexPositions = null;
			this._ongoingAnimationData.NumberOfMorphKeys = -1;
			this._ongoingAnimationData.CurrentLeftFreeBonePosition = Vec3.Zero;
			this._ongoingAnimationData.CurrentRightFreeBonePosition = Vec3.Zero;
			this._ongoingAnimationData.CurrentCenterFreeBonePosition = Vec3.Zero;
			this._ongoingAnimationData.FoldUnfoldSoundEvent = null;
			this._ongoingAnimationData.ShouldMakeFoldUnfoldSound = false;
			this._ongoingAnimationData.ShouldStopFoldUnfoldSound = false;
			this._lateenSailData = default(SailVisual.LateenSailData);
			this._lateenSailData.RollRotationEntity = null;
			this._lateenSailData.YardShiftEntity = null;
			this._lateenSailData.LastYawSection = 0f;
			this._lateenSailData.RollRotationAnimProgress = 0f;
			this._lateenSailData.RollRotationRealDt = 0f;
			this._lateenSailData.RollRotationInProgress = false;
			this._lateenSailData.RollRotationInitial = 0f;
			this._lateenSailData.RollRotationTarget = 0f;
			this._lateenSailData.YardShiftInitial = 0f;
			this._lateenSailData.YardShiftTarget = 0f;
			this._lateenSailData.RollAnimationSoundEvent = null;
			this._captureTheFlagAnimation = new SailVisual.FlagCaptureAnimation();
			this._captureTheFlagAnimation.AnimationInProgress = false;
			this._captureTheFlagAnimation.NewBannerTexture = null;
			this._captureTheFlagAnimation.DtTillStart = 0f;
			this._captureTheFlagAnimation.MaterialSet = false;
			this._captureTheFlagAnimation.BannerWindFactor = 1f;
			MBDebug.Print(string.Format("{0}", this._topFlagRopePosition), 0, 12, 17592186044416UL);
			MBDebug.Print(string.Format("{0}", this._captureTheFlagBottomPosition), 0, 12, 17592186044416UL);
			this._topFlagRope = default(SailVisual.SimpleRopeRecord);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00051300 File Offset: 0x0004F500
		protected override void OnEditorInit()
		{
			this.SoundsEnabled = true;
			this._editorOnlyLevelSelection = SailVisual.LevelForEditor.None;
			this._editorOnlyShipHealth = 1f;
			this.FetchEntities();
			this.UpdatePreviousYardFrame();
			if (this._yardEntity != null)
			{
				MatrixFrame globalFrame = this._yardEntity.GetGlobalFrame();
				this._previousSailYardFrame = base.GameEntity.GetGlobalFrame().TransformToLocalNonOrthogonal(ref globalFrame);
			}
			if (this._sailType == SailVisual.SailType.LateenSail)
			{
				this.InitLateenSailData();
			}
			this.InitSailFoldAnimationResources();
			if (this._sailSkeleton != null)
			{
				this._sailSkeleton.EnableScriptDrivenPostIntegrateCallback();
			}
			ClothSimulatorComponent sailTopBannerClothComponent = this.SailTopBannerClothComponent;
			if (sailTopBannerClothComponent != null)
			{
				sailTopBannerClothComponent.SetForcedGustStrength(0f);
			}
			ClothSimulatorComponent sailClothComponent = this.SailClothComponent;
			if (sailClothComponent != null)
			{
				sailClothComponent.SetForcedGustStrength(0f);
			}
			this.UpdateTotalFoldDuration();
			this.UpdateTotalUnfoldDuration();
			this.ComputeMastClipPlane();
			this.PlaceClothFragmentsRandomly((int)(Time.ApplicationTime * 100f));
			this.PlaceTopFlag(this._topFlagRopePosition);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000513F4 File Offset: 0x0004F5F4
		protected override void OnEditorTick(float dt)
		{
			this._cumulativeDt += dt;
			this.FetchEntities();
			if (this._ongoingAnimationData.NumberOfMorphKeys == -1)
			{
				this.InitSailFoldAnimationResources();
			}
			this.ComputeMastClipPlane();
			if (!this._isBurning)
			{
				this.HandleLOD();
			}
			this.CheckFoldAnimationState(dt);
			if (this._sailType == SailVisual.SailType.LateenSail)
			{
				this.TickLateenSail(dt);
			}
			if (this.SailSkeletonEntity != null)
			{
				this.SetButtomRopePositions(dt, false);
			}
			if (!this._ropesAreInvisibleThisFrame)
			{
				this.TickRopesAndPulleys();
			}
			if (Input.IsKeyReleased(61))
			{
				this.SailEnabled = false;
			}
			else if (Input.IsKeyReleased(62))
			{
				this.SailEnabled = true;
			}
			this.FoldUnfoldSoundEventTick();
			if (this._editorOnlyLevelSelection == SailVisual.LevelForEditor.None)
			{
				int num = this.FetchSailLevel();
				if (num != this._currentSailLevelUsed)
				{
					this.AdjustLevelOfSail(num);
					this._currentSailLevelUsed = num;
				}
			}
			this.CheckClothResetTimer();
			if (this._sailSkeleton != null)
			{
				this._sailSkeleton.EnableScriptDrivenPostIntegrateCallback();
			}
			if (this._isBurning && !this._burningRecord.BurningFinished)
			{
				this.TickFire(dt);
			}
			this.UpdateMastClipPlane();
			if (this._captureTheFlagAnimation.AnimationInProgress)
			{
				this.TickFlagCaptureAnimation(dt);
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0005151C File Offset: 0x0004F71C
		protected override void OnInit()
		{
			this.ShipVisual = base.GameEntity.Root.GetFirstScriptOfType<ShipVisual>();
			ShipVisual shipVisual = this.ShipVisual;
			if (shipVisual != null)
			{
				List<ScriptComponentBehavior> sailVisuals = shipVisual.SailVisuals;
				if (sailVisuals != null)
				{
					sailVisuals.Add(this);
				}
			}
			this._editorOnlyLevelSelection = SailVisual.LevelForEditor.None;
			this._editorOnlyShipHealth = 1f;
			this.FetchEntities();
			this.UpdatePreviousYardFrame();
			if (this._yardEntity != null)
			{
				MatrixFrame globalFrame = this._yardEntity.GetGlobalFrame();
				this._previousSailYardFrame = base.GameEntity.GetGlobalFrame().TransformToLocalNonOrthogonal(ref globalFrame);
			}
			if (this._sailType == SailVisual.SailType.LateenSail)
			{
				this.InitLateenSailData();
			}
			this.InitSailFoldAnimationResources();
			int num = this.FetchSailLevel();
			this.AdjustLevelOfSail(num);
			this._currentSailLevelUsed = num;
			if (this._sailSkeleton != null)
			{
				this._sailSkeleton.EnableScriptDrivenPostIntegrateCallback();
			}
			ClothSimulatorComponent sailTopBannerClothComponent = this.SailTopBannerClothComponent;
			if (sailTopBannerClothComponent != null)
			{
				sailTopBannerClothComponent.SetForcedGustStrength(0f);
			}
			ClothSimulatorComponent sailClothComponent = this.SailClothComponent;
			if (sailClothComponent != null)
			{
				sailClothComponent.SetForcedGustStrength(0f);
			}
			this.UpdateTotalFoldDuration();
			this.UpdateTotalUnfoldDuration();
			this.ComputeMastClipPlane();
			int seed = (int)(Time.ApplicationTime * 100f);
			if (this.ShipVisual != null)
			{
				seed = this.ShipVisual.Seed;
			}
			this.PlaceClothFragmentsRandomly(seed);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00051664 File Offset: 0x0004F864
		protected override void OnTickParallel(float dt)
		{
			this._cumulativeDt += dt;
			if (this._ongoingAnimationData.NumberOfMorphKeys == -1)
			{
				this.InitSailFoldAnimationResources();
			}
			this.HandleLOD();
			if (this._remainingFramesForAnimation == 0)
			{
				this.CheckFoldAnimationState(dt);
			}
			else
			{
				this._remainingFramesForAnimation--;
			}
			if (this._sailType == SailVisual.SailType.LateenSail)
			{
				this.TickLateenSail(dt);
			}
			if (this.SailSkeletonEntity != null)
			{
				this.SetButtomRopePositions(dt, false);
			}
			if (!this._ropesAreInvisibleThisFrame)
			{
				this.TickRopesAndPulleys();
			}
			this.CheckClothResetTimer();
			if (this._isBurning && !this._burningRecord.BurningFinished)
			{
				this.TickFire(dt);
			}
			this.UpdateMastClipPlane();
			if (this._ballistaRopeEnableFrameCounter > 0)
			{
				this._ballistaRopeEnableFrameCounter--;
				if (this._ballistaRopeEnableFrameCounter == 0)
				{
					foreach (WeakGameEntity weakGameEntity in this._ballistaVisibilityRopes)
					{
						weakGameEntity.SetVisibilityExcludeParents(true);
					}
				}
			}
			if (this._captureTheFlagAnimation.AnimationInProgress)
			{
				this.TickFlagCaptureAnimation(dt);
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00051790 File Offset: 0x0004F990
		protected override void OnTick(float dt)
		{
			this.FoldUnfoldSoundEventTick();
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00051798 File Offset: 0x0004F998
		protected override void OnEditorVariableChanged(string variableName)
		{
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0005179C File Offset: 0x0004F99C
		protected override bool SkeletonPostIntegrateCallback(AnimResult result)
		{
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.BoneIndex != -1)
				{
					Vec3 origin = freeBoneRecord.CurrentLocalFrame.origin;
					sbyte parentBoneIndex = this._sailSkeleton.GetParentBoneIndex(freeBoneRecord.BoneIndex);
					Transformation entitialOutTransform = result.GetEntitialOutTransform(parentBoneIndex, this._sailSkeleton);
					result.SetOutBoneDisplacement(freeBoneRecord.BoneIndex, entitialOutTransform.TransformToLocal(origin), this._sailSkeleton);
				}
			}
			if (this._sailType == SailVisual.SailType.LateenSail && this._mastEntity != null)
			{
				sbyte b = 2;
				MatrixFrame globalFrame = this.SailSkeletonEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this._mastEntity.GetGlobalFrame();
				Vec3 u = globalFrame2.rotation.u;
				bool flag;
				MBMath.FindPlaneLineIntersectionPointWithNormal(globalFrame2.origin, u, globalFrame.origin, globalFrame.origin - u * 100f, ref flag);
				MatrixFrame globalFrame3 = this._yardEntity.GetGlobalFrame();
				globalFrame2.origin += globalFrame3.rotation.f * 0.25f * globalFrame.rotation.f.Length;
				MatrixFrame matrixFrame = globalFrame;
				matrixFrame.rotation.MakeUnit();
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = globalFrame.TransformToLocalNonOrthogonal(ref globalFrame2.origin);
				identity.rotation = matrixFrame.TransformToLocal(ref globalFrame2).rotation;
				sbyte parentBoneIndex2 = this._sailSkeleton.GetParentBoneIndex(b);
				Transformation transformation = result.GetEntitialOutTransform(parentBoneIndex2, this._sailSkeleton).TransformToLocal(Transformation.CreateFromMatrixFrame(identity));
				transformation.Rotate(-1.5707964f, Vec3.Forward);
				result.SetOutBoneDisplacement(b, transformation.Origin, this._sailSkeleton);
				result.SetOutQuat(b, transformation.Rotation, this._sailSkeleton);
			}
			return true;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000519B4 File Offset: 0x0004FBB4
		protected override void OnBoundingBoxValidate()
		{
			if (this._yardEntity == null || this._sailSkeleton == null)
			{
				return;
			}
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			BoundingBox boundingBox = default(BoundingBox);
			boundingBox.BeginRelaxation();
			BoundingBox localBoundingBox = this._yardEntity.GetLocalBoundingBox();
			Vec3 vec = this._yardEntity.GetGlobalFrame().origin;
			vec = globalFrame.TransformToLocalNonOrthogonal(ref vec);
			float num = localBoundingBox.radius * 1.1f;
			Vec3 vec2 = vec + Vec3.One * num;
			boundingBox.RelaxMinMaxWithPoint(ref vec2);
			vec2 = vec - Vec3.One * num;
			boundingBox.RelaxMinMaxWithPoint(ref vec2);
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.FoldSailPulley.PulleySystem != null)
				{
					freeBoneRecord.FoldSailPulley.PulleySystem.ApplyBoundingBox(globalFrame, ref boundingBox);
				}
				if (freeBoneRecord.RotatorPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
					{
						if (pulleyDataCache.PulleySystem != null)
						{
							pulleyDataCache.PulleySystem.ApplyBoundingBox(globalFrame, ref boundingBox);
						}
					}
				}
				if (freeBoneRecord.StabilityPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
					{
						if (pulleyDataCache2.PulleySystem != null)
						{
							pulleyDataCache2.PulleySystem.ApplyBoundingBox(globalFrame, ref boundingBox);
						}
					}
				}
				if (freeBoneRecord.StabilityRopes != null)
				{
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
					{
						if (simpleRopeRecord.RopeSegment != null)
						{
							simpleRopeRecord.RopeSegment.ApplyBoundingBox(globalFrame, ref boundingBox);
						}
					}
				}
			}
			if (this._simpleRopes != null)
			{
				foreach (SailVisual.SimpleRopeRecord simpleRopeRecord2 in this._simpleRopes)
				{
					if (simpleRopeRecord2.RopeSegment != null)
					{
						simpleRopeRecord2.RopeSegment.ApplyBoundingBox(globalFrame, ref boundingBox);
					}
				}
			}
			base.GameEntity.RelaxLocalBoundingBox(ref boundingBox);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00051C98 File Offset: 0x0004FE98
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			if (this._lateenSailData.RollAnimationSoundEvent != null)
			{
				this._lateenSailData.RollAnimationSoundEvent.Stop();
				this._lateenSailData.RollAnimationSoundEvent = null;
			}
			this._ongoingAnimationData.LeftVertexPositions = null;
			this._ongoingAnimationData.RightVertexPositions = null;
			this._ongoingAnimationData.CenterVertexPositions = null;
			this._ongoingAnimationData.ShouldMakeFoldUnfoldSound = false;
			this._ongoingAnimationData.ShouldStopFoldUnfoldSound = true;
			if (this._ongoingAnimationData.FoldUnfoldSoundEvent != null)
			{
				this._ongoingAnimationData.FoldUnfoldSoundEvent.Stop();
				this._ongoingAnimationData.FoldUnfoldSoundEvent = null;
			}
			this._freeBones.Clear();
			this._simpleRopes.Clear();
			this._mastRopes.Clear();
			bool flag = base.GameEntity.IsGhostObject();
			if (this._sailSkeleton != null && !flag)
			{
				base.GameEntity.Scene.RemoveAlwaysRenderedSkeleton(this._sailSkeleton);
			}
			this._sailSkeleton = null;
			this._yardEntity = null;
			this._foldedStaticSailEntity = null;
			this.SailClothComponent = null;
			this.SailTopBannerClothComponent = null;
			this.SailTopBannerEntity = null;
			this.SailSkeletonEntity = null;
			this.SailYawRotationEntity = null;
			this._mastEntity = null;
			this._isBurning = false;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00051DDA File Offset: 0x0004FFDA
		protected override bool OnCheckForProblems()
		{
			return this.CheckForProblemsInternal();
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00051DE2 File Offset: 0x0004FFE2
		protected override void OnSaveAsPrefab()
		{
			this.CheckForProblemsInternal();
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00051DEB File Offset: 0x0004FFEB
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 6;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00051DF0 File Offset: 0x0004FFF0
		public void RefreshSailVisual()
		{
			int num = this.FetchSailLevel();
			this.AdjustLevelOfSail(num);
			this._currentSailLevelUsed = num;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00051E14 File Offset: 0x00050014
		public void UpdateForcedWindOfSailsAndTopBanner(float dt, Vec3 globalBannerRelativeWindVelocity, in Vec3 sailRelativeGlobalWindVelocity, in Vec3 globalSailForce)
		{
			if (globalBannerRelativeWindVelocity.LengthSquared >= 100f)
			{
				globalBannerRelativeWindVelocity = globalBannerRelativeWindVelocity.NormalizedCopy() * 10f;
			}
			globalBannerRelativeWindVelocity /= Scene.MaximumWindSpeed;
			globalBannerRelativeWindVelocity *= this._captureTheFlagAnimation.BannerWindFactor;
			ClothSimulatorComponent sailTopBannerClothComponent = this.SailTopBannerClothComponent;
			if (sailTopBannerClothComponent != null)
			{
				sailTopBannerClothComponent.SetForcedWind(globalBannerRelativeWindVelocity, false);
			}
			Vec3 vec = globalSailForce;
			Vec3 vec2 = vec.RotateVectorToXYPlane().NormalizedCopy();
			vec = sailRelativeGlobalWindVelocity;
			Vec3 vec3 = vec.AsVec2.Length * vec2 * this._foldAnimWindReductionFactor;
			vec3 *= 2f;
			this._currentFrameGlobalWind = Vec3.Lerp(this._currentFrameGlobalWind, vec3, dt);
			if (this._currentFrameGlobalWind.LengthSquared >= 100f)
			{
				this._currentFrameGlobalWind = this._currentFrameGlobalWind.NormalizedCopy() * 10f;
			}
			this.SailClothComponent.SetForcedWind(this._currentFrameGlobalWind / Scene.MaximumWindSpeed, false);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00051F1D File Offset: 0x0005011D
		public void SetFoldSailDuration(float foldSailDuration)
		{
			this._foldSailDuration = foldSailDuration;
			this.UpdateTotalFoldDuration();
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00051F2C File Offset: 0x0005012C
		public void SetFoldSailStepMultiplier(float foldSailStepMultiplier)
		{
			this._foldSailStepMultiplier = foldSailStepMultiplier;
			this.UpdateTotalFoldDuration();
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00051F3B File Offset: 0x0005013B
		public void SetUnfoldSailDuration(float unfoldSailDuration)
		{
			this._unfoldSailDuration = unfoldSailDuration;
			this.UpdateTotalUnfoldDuration();
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00051F4C File Offset: 0x0005014C
		public void SetSailEntityAlpha(float alpha)
		{
			this._sailEntityAlpha = alpha;
			base.GameEntity.SetAlpha(alpha);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00051F6F File Offset: 0x0005016F
		public void InstantCloseSails()
		{
			this.SailEnabled = false;
			this._ongoingAnimationData.FoldIsOngoing = true;
			this._ongoingAnimationData.CurrentProgress = this._foldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration;
			this._ongoingAnimationData.UnfoldIsOngoing = false;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00051FB0 File Offset: 0x000501B0
		private bool CheckForProblemsInternal()
		{
			bool result = true;
			if (this.SailTopBannerClothComponent != null)
			{
				MetaMesh firstMetaMesh = this.SailTopBannerClothComponent.GetFirstMetaMesh();
				for (int i = 0; i < firstMetaMesh.MeshCount; i++)
				{
					Mesh meshAtIndex = firstMetaMesh.GetMeshAtIndex(i);
					if (meshAtIndex.HasCloth() && meshAtIndex.GetClothLinearVelocityMultiplier() != 0f)
					{
						string text = (base.GameEntity.Root != base.GameEntity) ? (base.GameEntity.Root.Name + "|" + base.GameEntity.Name) : base.GameEntity.Name;
						string text2 = string.Concat(new string[]
						{
							"Top banner (",
							meshAtIndex.Name,
							") of Sail Entity (",
							text,
							") has non-zero linear velocity cloth parameter."
						});
						MBEditor.AddEntityWarning(this.SailTopBannerClothComponent.GetEntity(), text2);
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x000520C0 File Offset: 0x000502C0
		private void PlaceKnobs()
		{
			string text = "";
			if (this._knobType == SailVisual.KnobTypeEnum.Bollard)
			{
				text = "bollard_a";
			}
			else if (this._knobType == SailVisual.KnobTypeEnum.Cleat)
			{
				text = "cleat_a";
			}
			else if (this._knobType == SailVisual.KnobTypeEnum.Belaying)
			{
				text = "belaying_pins_a";
			}
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			List<WeakGameEntity> list2 = new List<WeakGameEntity>();
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.RotatorPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
					{
						WeakGameEntity firstFixedEntity = pulleyDataCache.PulleySystem.FirstFixedEntity;
						if (firstFixedEntity.IsValid)
						{
							list2.Add(firstFixedEntity);
						}
					}
				}
				if (freeBoneRecord.StabilityPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
					{
						WeakGameEntity firstFixedEntity2 = pulleyDataCache2.PulleySystem.FirstFixedEntity;
						if (firstFixedEntity2.IsValid)
						{
							list2.Add(firstFixedEntity2);
						}
					}
				}
				if (freeBoneRecord.StabilityRopes != null)
				{
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
					{
						if (simpleRopeRecord.RopeEntity != null)
						{
							list2.Add(simpleRopeRecord.RopeEntity.WeakEntity);
						}
					}
				}
			}
			foreach (WeakGameEntity weakGameEntity in list2)
			{
				int num = weakGameEntity.ChildCount - 1;
				while (num >= 0 && num < weakGameEntity.ChildCount)
				{
					WeakGameEntity child = weakGameEntity.GetChild(num);
					if (!child.HasScriptComponent("rope_segment_cosmetics"))
					{
						weakGameEntity.RemoveChild(child, false, false, true, 37);
					}
					num--;
				}
				GameEntity gameEntity = GameEntity.Instantiate(base.GameEntity.Scene, text, true, true, "");
				if (gameEntity != null)
				{
					weakGameEntity.AddChild(gameEntity.WeakEntity, false);
					list.Clear();
					foreach (GameEntity gameEntity2 in gameEntity.GetChildren())
					{
						if (gameEntity2.HasTag("knot_point"))
						{
							list.Add(gameEntity2.WeakEntity);
						}
					}
					if (list.Count > 0)
					{
						MatrixFrame frame = list[MBRandom.RandomInt(list.Count)].GetFrame();
						frame.Fill();
						MatrixFrame matrixFrame = frame.Inverse();
						weakGameEntity.SetFrame(ref matrixFrame, true);
					}
					foreach (Mesh mesh in weakGameEntity.GetAllMeshesWithTag("auto_factor_color"))
					{
						mesh.Color = this._placeKnobColor.ToUnsignedInteger();
					}
				}
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00052484 File Offset: 0x00050684
		private void SetKnobColors()
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.RotatorPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
					{
						WeakGameEntity firstFixedEntity = pulleyDataCache.PulleySystem.FirstFixedEntity;
						if (firstFixedEntity != null)
						{
							list.Add(firstFixedEntity);
						}
					}
				}
				if (freeBoneRecord.StabilityPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
					{
						WeakGameEntity firstFixedEntity2 = pulleyDataCache2.PulleySystem.FirstFixedEntity;
						if (firstFixedEntity2 != null)
						{
							list.Add(firstFixedEntity2);
						}
					}
				}
				if (freeBoneRecord.StabilityRopes != null)
				{
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
					{
						if (simpleRopeRecord.RopeEntity != null)
						{
							list.Add(simpleRopeRecord.RopeEntity.WeakEntity);
						}
					}
				}
			}
			foreach (WeakGameEntity weakGameEntity in list)
			{
				foreach (Mesh mesh in weakGameEntity.GetAllMeshesWithTag("auto_factor_color"))
				{
					mesh.Color = this._placeKnobColor.ToUnsignedInteger();
				}
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000526D4 File Offset: 0x000508D4
		private int FetchSailLevel()
		{
			int num = -1;
			WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.GetFirstChildEntityWithTagRecursive("upgrade_slot");
			if (firstChildEntityWithTagRecursive != null)
			{
				using (IEnumerator<WeakGameEntity> enumerator = firstChildEntityWithTagRecursive.GetChildren().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						WeakGameEntity weakGameEntity = enumerator.Current;
						if (weakGameEntity.GetVisibilityExcludeParents())
						{
							if (weakGameEntity.HasTag("base"))
							{
								if (num != -1)
								{
									return -1;
								}
								num = 1;
							}
							else if (weakGameEntity.HasTag("lvl2"))
							{
								if (num != -1)
								{
									return -1;
								}
								num = 2;
							}
							else if (weakGameEntity.HasTag("lvl3"))
							{
								if (num != -1)
								{
									return -1;
								}
								num = 3;
							}
						}
					}
					return num;
				}
				return 1;
			}
			return 1;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0005279C File Offset: 0x0005099C
		private void CheckClothResetTimer()
		{
			if (this._resetClothMeshFrameCounter > 0)
			{
				this._resetClothMeshFrameCounter--;
				if (this._resetClothMeshFrameCounter == 0 && this.SailClothComponent != null)
				{
					this.SailClothComponent.SetResetRequired();
				}
			}
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000527D8 File Offset: 0x000509D8
		private void SetSailMaterialWrtLevel(Mesh mesh, int sailLevel, bool isEditorScene)
		{
			if (sailLevel == -1 && !isEditorScene)
			{
				return;
			}
			List<string> list = new List<string>();
			WeakGameEntity root = base.GameEntity.Root;
			int num = 0;
			if (isEditorScene)
			{
				num += (int)(this._cumulativeDt * 5f);
			}
			else
			{
				ShipVisual shipVisual = this.ShipVisual;
				num = ((shipVisual != null) ? shipVisual.Seed : ((int)((ulong)root.Pointer & (ulong)-1)));
			}
			float num2 = 1f;
			if (this.ShipVisual != null)
			{
				num2 = this.ShipVisual.Health;
			}
			else if (isEditorScene)
			{
				num2 = this._editorOnlyShipHealth;
			}
			Random random = new Random(num);
			if (this._sailType == SailVisual.SailType.SquareSail)
			{
				if (sailLevel == 1)
				{
					list.Add("00");
				}
				else if (sailLevel == 2)
				{
					list.Add("04");
					list.Add("05");
					list.Add("06");
					list.Add("10");
				}
				else if (sailLevel == 3)
				{
					list.Add("01");
					list.Add("02");
					list.Add("03");
					list.Add("07");
					list.Add("08");
					list.Add("09");
					list.Add("11");
				}
			}
			else if (sailLevel == 1)
			{
				list.Add("00");
			}
			else if (sailLevel == 2)
			{
				list.Add("04");
				list.Add("06");
			}
			else if (sailLevel == 3)
			{
				list.Add("01");
				list.Add("02");
				list.Add("03");
				list.Add("05");
				list.Add("07");
				list.Add("08");
				list.Add("09");
			}
			string text = "generated_";
			text += ((this._sailType == SailVisual.SailType.SquareSail) ? "square_" : "lateen_");
			if (sailLevel == 1)
			{
				if (num2 > 0.75f)
				{
					text += "l1_h4_";
				}
				else if (num2 > 0.5f)
				{
					text += "l1_h3_";
				}
				else if (num2 > 0.25f)
				{
					text += "l1_h2_";
				}
				else
				{
					text += "l1_h1_";
				}
			}
			else if (num2 > 0.75f)
			{
				text += "_h4_";
			}
			else if (num2 > 0.5f)
			{
				text += "_h3_";
			}
			else if (num2 > 0.25f)
			{
				text += "_h2_";
			}
			else
			{
				text += "_h1_";
			}
			if (list.Count > 0)
			{
				text += list[random.Next(list.Count)];
			}
			if (mesh.HasTag("faction_color"))
			{
				Material fromResource = Material.GetFromResource(text);
				if (fromResource != null)
				{
					mesh.SetMaterial(fromResource);
				}
				if (this.ShipVisual != null)
				{
					mesh.Color = this.ShipVisual.SailColors.Item1;
					mesh.Color2 = this.ShipVisual.SailColors.Item2;
				}
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00052AEC File Offset: 0x00050CEC
		private void AdjustSquareSailSpecificLevelData(int sailLevel, bool isEditorScene)
		{
			bool flag = sailLevel == 3;
			if ((flag && this._currentSailLevelUsed != 3) || (!flag && this._currentSailLevelUsed == 3))
			{
				float num = this._squareLvl3MastShift;
				if (this._currentSailLevelUsed == 3 && !flag)
				{
					num *= -1f;
				}
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenWithTagRecursive(list, "lvl3_shift_entity");
				foreach (WeakGameEntity weakGameEntity in list)
				{
					MatrixFrame frame = weakGameEntity.GetFrame();
					frame.origin.z = frame.origin.z + num;
					weakGameEntity.SetLocalFrame(ref frame, true);
				}
			}
			List<WeakGameEntity> list2 = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenWithTagRecursive(list2, "lvl3_lateens");
			foreach (WeakGameEntity weakGameEntity2 in list2)
			{
				weakGameEntity2.SetDoNotCheckVisibility(true);
				weakGameEntity2.SetVisibilityExcludeParents(flag);
			}
			foreach (WeakGameEntity weakGameEntity3 in this._topLateenSails)
			{
				weakGameEntity3.SetDoNotCheckVisibility(true);
				foreach (Mesh mesh in weakGameEntity3.GetAllMeshesWithTag("faction_color"))
				{
					this.SetSailMaterialWrtLevel(mesh, sailLevel, isEditorScene);
				}
			}
			foreach (WeakGameEntity weakGameEntity4 in this._topLateenFoldedSails)
			{
				weakGameEntity4.SetDoNotCheckVisibility(true);
				foreach (Mesh mesh2 in weakGameEntity4.GetAllMeshesWithTag("faction_color"))
				{
					this.SetSailMaterialWrtLevel(mesh2, sailLevel, isEditorScene);
				}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00052D38 File Offset: 0x00050F38
		private void AdjustLevelOfSail(int sailLevel)
		{
			if (this._sailSkeleton == null)
			{
				return;
			}
			bool isEditorScene = base.GameEntity.Scene.IsEditorScene();
			foreach (Mesh mesh in this._sailSkeleton.GetAllMeshes())
			{
				if (mesh.HasTag("faction_color"))
				{
					this.SetSailMaterialWrtLevel(mesh, sailLevel, isEditorScene);
				}
			}
			if (this._sailType == SailVisual.SailType.SquareSail)
			{
				this.AdjustSquareSailSpecificLevelData(sailLevel, isEditorScene);
			}
			if (this._foldedStaticSailEntity != null)
			{
				foreach (Mesh mesh2 in this._foldedStaticSailEntity.GetAllMeshesWithTag("faction_color"))
				{
					this.SetSailMaterialWrtLevel(mesh2, sailLevel, isEditorScene);
				}
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00052E28 File Offset: 0x00051028
		private void ApplyRandomWindToRope(ref Vec3 position, float factor)
		{
			Vec3 vec;
			vec..ctor((float)Math.Cos((double)(position.x * 2.5f + this._cumulativeDt * 4.5f)), (float)Math.Cos((double)(position.y * 1.2f + this._cumulativeDt * 6.5f)), (float)Math.Cos((double)(position.z * 3.5f + this._cumulativeDt * 3.5f)), -1f);
			position += vec * 0.1f * factor;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00052EC4 File Offset: 0x000510C4
		private void SetButtomRopePositions(float dt, bool disableWind)
		{
			Vec2 globalWindVelocityOfScene = base.GameEntity.GetGlobalWindVelocityOfScene();
			float num = MathF.Min(globalWindVelocityOfScene.Normalize(), 8f);
			float num2 = MathF.Min(num, 4f);
			float num3 = (float)Math.Pow((double)(num / 8f), 0.44999998807907104) * 8f;
			num2 = (float)Math.Pow((double)(num / 4f), 0.44999998807907104) * 4f;
			Vec3 vec;
			vec..ctor(globalWindVelocityOfScene, 0f, -1f);
			MatrixFrame globalFrame = this.SailSkeletonEntity.GetGlobalFrame();
			globalFrame.rotation.Orthonormalize();
			Vec3 vec2 = globalFrame.rotation.TransformToLocal(ref vec);
			if (vec2.Length > 0f)
			{
				vec2.Normalize();
			}
			if (this._yardEntity != null)
			{
				Vec3 f = this._yardEntity.GetGlobalFrame().rotation.f;
				f.Normalize();
				float num4 = MathF.Clamp(Vec3.DotProduct(vec, f), 0f, 1f);
				num3 *= 0.5f + 0.5f * num4;
				num2 *= 0.5f + 0.5f * num4;
			}
			float num5 = 0f;
			if (this._ongoingAnimationData.FoldIsOngoing)
			{
				num5 = this._ongoingAnimationData.CurrentProgress / this._foldFreeBoneResetDuration;
				num5 = MathF.Clamp(num5, 0f, 1f);
				num3 = MathF.Lerp(num3, 0f, num5, 1E-05f);
			}
			if (this._ongoingAnimationData.UnfoldIsOngoing)
			{
				num5 = MathF.Clamp((this._ongoingAnimationData.CurrentProgress - (this._unfoldSailDuration + this._foldedSailTransitionDuration)) / this._foldFreeBoneResetDuration, 0f, 1f);
				num3 = MathF.Lerp(0f, num3, num5, 1E-05f);
			}
			Vec3 vec3 = -Vec3.Up;
			Vec3 vec4 = globalFrame.rotation.TransformToLocal(ref vec3);
			vec4.Normalize();
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				MatrixFrame initialLocalFrame = freeBoneRecord.InitialLocalFrame;
				Vec3 origin = freeBoneRecord.InitialLocalFrame.origin;
				if (!disableWind && freeBoneRecord.BoneIndex != -1)
				{
					initialLocalFrame.origin += vec2 * num3 * 0.07f;
					if (this._sailType == SailVisual.SailType.SquareSail)
					{
						num2 = MathF.Lerp(num2, 0f, num5, 1E-05f);
						initialLocalFrame.origin += vec4 * num2 * 0.08f;
					}
					origin = initialLocalFrame.origin;
					this.ApplyRandomWindToRope(ref initialLocalFrame.origin, 0.1f);
				}
				if (freeBoneRecord.BoneIndex != -1)
				{
					bool flag = false;
					if (this._ongoingAnimationData.FoldIsOngoing && this._ongoingAnimationData.CurrentProgress > this._foldFreeBoneResetDuration)
					{
						flag = true;
					}
					else if (this._ongoingAnimationData.UnfoldIsOngoing && this._ongoingAnimationData.CurrentProgress < this._unfoldSailDuration)
					{
						flag = true;
					}
					else if (this._sailType == SailVisual.SailType.LateenSail && this._lateenSailData.RollRotationInProgress)
					{
						flag = true;
					}
					if (flag)
					{
						if (this._sailType == SailVisual.SailType.SquareSail)
						{
							if (freeBoneRecord.BoneType == SailVisual.FreeBoneType.Left)
							{
								initialLocalFrame.origin = this._ongoingAnimationData.CurrentLeftFreeBonePosition;
							}
							else
							{
								initialLocalFrame.origin = this._ongoingAnimationData.CurrentRightFreeBonePosition;
							}
						}
						else if (freeBoneRecord.BoneType == SailVisual.FreeBoneType.Left)
						{
							initialLocalFrame.origin = this._ongoingAnimationData.CurrentLeftFreeBonePosition;
						}
						else if (freeBoneRecord.BoneType == SailVisual.FreeBoneType.Right)
						{
							initialLocalFrame.origin = this._ongoingAnimationData.CurrentRightFreeBonePosition;
						}
						else
						{
							initialLocalFrame.origin = this._ongoingAnimationData.CurrentCenterFreeBonePosition;
						}
						origin = initialLocalFrame.origin;
					}
				}
				freeBoneRecord.CurrentLocalFrame = initialLocalFrame;
				freeBoneRecord.CurrentFrameWithoutRandomWind = origin;
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000532D8 File Offset: 0x000514D8
		private void FoldUnfoldSoundEventTick()
		{
			if (this._ongoingAnimationData.FoldUnfoldSoundEvent != null && this._ongoingAnimationData.FoldUnfoldSoundEvent.IsPlaying())
			{
				this._ongoingAnimationData.FoldUnfoldSoundEvent.SetPosition(base.GameEntity.GetGlobalFrame().origin);
			}
			if (this._ongoingAnimationData.ShouldMakeFoldUnfoldSound)
			{
				int num = this._ongoingAnimationData.UnfoldIsOngoing ? SailVisual.SailUnfoldSoundEventId : SailVisual.SailFoldSoundEventId;
				if (this._ongoingAnimationData.FoldUnfoldSoundEvent != null)
				{
					this._ongoingAnimationData.FoldUnfoldSoundEvent.Stop();
					this._ongoingAnimationData.FoldUnfoldSoundEvent = null;
				}
				this._ongoingAnimationData.ShouldMakeFoldUnfoldSound = false;
				this._ongoingAnimationData.FoldUnfoldSoundEvent = SoundEvent.CreateEvent(num, base.GameEntity.Scene);
				this._ongoingAnimationData.FoldUnfoldSoundEvent.SetPosition(base.GameEntity.GetGlobalFrame().origin);
				this._ongoingAnimationData.FoldUnfoldSoundEvent.Play();
			}
			if (this._ongoingAnimationData.ShouldStopFoldUnfoldSound)
			{
				this._ongoingAnimationData.FoldUnfoldSoundEvent.Stop();
				this._ongoingAnimationData.FoldUnfoldSoundEvent = null;
				this._ongoingAnimationData.ShouldStopFoldUnfoldSound = false;
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00053410 File Offset: 0x00051610
		private void TickRopesAndPulleys()
		{
			MatrixFrame matrixFrame = (this._yardEntity != null) ? this._yardEntity.GetGlobalFrame() : MatrixFrame.Identity;
			Vec2 globalWindVelocityOfScene = base.GameEntity.GetGlobalWindVelocityOfScene();
			globalWindVelocityOfScene.Normalize();
			bool flag = false;
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			flag = (Vec2.DotProduct(globalWindVelocityOfScene, matrixFrame.rotation.f.AsVec2) < 0f);
			if (this._knobParent != null)
			{
				MatrixFrame globalFrame2 = this._knobParent.GetGlobalFrame();
				for (int i = 0; i < this._knobConnectionPoints.Count; i++)
				{
					SailVisual.KnobConnectionPoint value = this._knobConnectionPoints[i];
					Vec3 vec = globalFrame2.TransformToParent(ref value.ShipLocalPosition);
					value.UpdateGlobalPosition(vec);
					bool value2 = Vec3.DotProduct(vec - matrixFrame.origin, matrixFrame.rotation.f) > 0f;
					value.UpdateRightOfYard(value2);
					this._knobConnectionPoints[i] = value;
				}
			}
			if (this.SailSkeletonEntity != null && this._yardEntity != null)
			{
				if (!this.SailYawRotationEntity.GetLocalFrame().NearlyEquals(this._previousYawEntityFrame, 0.0001f))
				{
					MatrixFrame globalFrame3 = base.GameEntity.GetGlobalFrame();
					MatrixFrame previousSailYardFrame = globalFrame3.TransformToLocalNonOrthogonal(ref matrixFrame);
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in this._simpleRopes)
					{
						if (simpleRopeRecord.StartPointAttachedToYard)
						{
							MatrixFrame globalFrame4 = simpleRopeRecord.RopeEntity.GetGlobalFrame();
							Vec3 vec2 = globalFrame3.TransformToLocalNonOrthogonal(ref globalFrame4.origin);
							Vec3 vec3 = this._previousSailYardFrame.TransformToLocalNonOrthogonal(ref vec2);
							globalFrame4.origin = previousSailYardFrame.TransformToParent(ref vec3);
							globalFrame4.origin = globalFrame3.TransformToParent(ref globalFrame4.origin);
							simpleRopeRecord.RopeEntity.SetGlobalFrame(ref globalFrame4, false);
						}
						if (simpleRopeRecord.EndPointAttachedToYard)
						{
							MatrixFrame globalFrame5 = simpleRopeRecord.TargetEntity.GetGlobalFrame();
							Vec3 vec4 = globalFrame3.TransformToLocalNonOrthogonal(ref globalFrame5.origin);
							Vec3 vec5 = this._previousSailYardFrame.TransformToLocalNonOrthogonal(ref vec4);
							globalFrame5.origin = previousSailYardFrame.TransformToParent(ref vec5);
							globalFrame5.origin = globalFrame3.TransformToParent(ref globalFrame5.origin);
							simpleRopeRecord.TargetEntity.SetGlobalFrame(ref globalFrame5, false);
						}
					}
					foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
					{
						if (freeBoneRecord.FoldSailPulley.PulleySystem != null)
						{
							foreach (RopeSegment ropeSegment in freeBoneRecord.FoldSailPulley.PulleySystem.TiedToYardSegments)
							{
								MatrixFrame globalFrame6 = ropeSegment.GameEntity.GetGlobalFrame();
								Vec3 vec6 = globalFrame3.TransformToLocalNonOrthogonal(ref globalFrame6.origin);
								Vec3 vec7 = this._previousSailYardFrame.TransformToLocalNonOrthogonal(ref vec6);
								Vec3 vec8 = previousSailYardFrame.TransformToParent(ref vec7);
								globalFrame6.origin = globalFrame3.TransformToParent(ref vec8);
								ropeSegment.GameEntity.SetGlobalFrame(ref globalFrame6, false);
							}
						}
					}
					this._previousSailYardFrame = previousSailYardFrame;
				}
				bool flag2 = !this._ongoingAnimationData.FoldIsOngoing && !this._ongoingAnimationData.UnfoldIsOngoing;
				MatrixFrame globalFrame7 = this.SailSkeletonEntity.GetGlobalFrame();
				foreach (SailVisual.FreeBoneRecord freeBoneRecord2 in this._freeBones)
				{
					Vec3 origin = globalFrame7.TransformToParent(ref freeBoneRecord2.CurrentLocalFrame).origin;
					Vec3 vec9 = globalFrame7.TransformToParent(ref freeBoneRecord2.CurrentFrameWithoutRandomWind);
					Vec3 shipLocalPosition = globalFrame.TransformToLocalNonOrthogonal(ref origin);
					if (freeBoneRecord2.ConnectionType != SailVisual.FreeBoneConnectionType.Closest)
					{
						bool flag3 = freeBoneRecord2.ConnectionType == SailVisual.FreeBoneConnectionType.ClosestTwo;
					}
					if (freeBoneRecord2.FoldSailPulley.PulleySystem != null)
					{
						freeBoneRecord2.FoldSailPulley.PulleySystem.SetEndTargetPosition(origin);
						if (this._ongoingAnimationData.FoldIsOngoing)
						{
							float num = MathF.Min(this._ongoingAnimationData.CurrentProgress / this._foldFreeBoneResetDuration, 1f);
							freeBoneRecord2.FoldSailPulley.PulleySystem.SetRuntimeLooseMultiplier(1f - num);
						}
						else if (this._ongoingAnimationData.UnfoldIsOngoing)
						{
							float num2 = MathF.Clamp((this._ongoingAnimationData.CurrentProgress - this._unfoldSailDuration) / this._foldFreeBoneResetDuration, 0f, 1f);
							freeBoneRecord2.FoldSailPulley.PulleySystem.SetRuntimeLooseMultiplier(1f - num2);
						}
						else
						{
							freeBoneRecord2.FoldSailPulley.PulleySystem.SetRuntimeLooseMultiplier(1f);
						}
					}
					if (freeBoneRecord2.RotatorPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord2.RotatorPulleys)
						{
							if (pulleyDataCache.PulleySystem != null)
							{
								pulleyDataCache.PulleySystem.SetEndTargetPosition(origin);
							}
						}
						if (this._knobConnectionPoints.Count > 1 && flag2)
						{
							if (freeBoneRecord2.RotatorPulleys.Count > 0)
							{
								ValueTuple<int, int> valueTuple = this.FindClosestTwoKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, true);
								if (valueTuple.Item1 != -1)
								{
									freeBoneRecord2.RotatorPulleys[0].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[valueTuple.Item1].GlobalPosition);
								}
								else
								{
									int num3 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num3 != -1)
									{
										freeBoneRecord2.RotatorPulleys[0].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[num3].GlobalPosition);
									}
								}
								if (valueTuple.Item2 != -1)
								{
									freeBoneRecord2.RotatorPulleys[0].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[valueTuple.Item2].GlobalPosition);
								}
								else
								{
									int num4 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num4 != -1)
									{
										freeBoneRecord2.RotatorPulleys[0].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[num4].GlobalPosition);
									}
								}
							}
							if (freeBoneRecord2.RotatorPulleys.Count > 1)
							{
								ValueTuple<int, int> valueTuple2 = this.FindClosestTwoKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, false);
								if (valueTuple2.Item1 != -1)
								{
									freeBoneRecord2.RotatorPulleys[1].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[valueTuple2.Item1].GlobalPosition);
								}
								else
								{
									int num5 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num5 != -1)
									{
										freeBoneRecord2.RotatorPulleys[1].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[num5].GlobalPosition);
									}
								}
								if (valueTuple2.Item2 != -1)
								{
									freeBoneRecord2.RotatorPulleys[1].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[valueTuple2.Item2].GlobalPosition);
								}
								else
								{
									int num6 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num6 != -1)
									{
										freeBoneRecord2.RotatorPulleys[1].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[num6].GlobalPosition);
									}
								}
								int num7 = flag ? 0 : 1;
								freeBoneRecord2.RotatorPulleys[num7].PulleySystem.SetRuntimeLooseMultiplier(0.0023f);
								freeBoneRecord2.RotatorPulleys[(num7 + 1) % 2].PulleySystem.SetRuntimeLooseMultiplier(0.1f);
							}
						}
					}
					if (freeBoneRecord2.StabilityPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord2.StabilityPulleys)
						{
							if (pulleyDataCache2.PulleySystem != null)
							{
								pulleyDataCache2.PulleySystem.SetEndTargetPosition(vec9);
								if (this._ongoingAnimationData.FoldIsOngoing)
								{
									float num8 = MathF.Clamp(this._ongoingAnimationData.CurrentProgress / (this._foldFreeBoneResetDuration + this._foldSailDuration), 0f, 1f);
									pulleyDataCache2.PulleySystem.SetRuntimeLooseMultiplier(0.5f * num8);
								}
								else if (this._ongoingAnimationData.UnfoldIsOngoing)
								{
									float num9 = MathF.Clamp(this._ongoingAnimationData.CurrentProgress / (this._foldFreeBoneResetDuration + this._unfoldSailDuration), 0f, 1f);
									pulleyDataCache2.PulleySystem.SetRuntimeLooseMultiplier(0.5f * (1f - num9));
								}
								else
								{
									pulleyDataCache2.PulleySystem.SetRuntimeLooseMultiplier(0.05f);
								}
							}
						}
						if (this._knobConnectionPoints.Count > 1 && flag2)
						{
							if (freeBoneRecord2.StabilityPulleys.Count > 0)
							{
								ValueTuple<int, int> valueTuple3 = this.FindClosestTwoKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, true);
								if (valueTuple3.Item1 != -1)
								{
									freeBoneRecord2.StabilityPulleys[0].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[valueTuple3.Item1].GlobalPosition);
								}
								else
								{
									int num10 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num10 != -1)
									{
										freeBoneRecord2.StabilityPulleys[0].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[num10].GlobalPosition);
									}
								}
								if (valueTuple3.Item2 != -1)
								{
									freeBoneRecord2.StabilityPulleys[0].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[valueTuple3.Item2].GlobalPosition);
								}
								else
								{
									int num11 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num11 != -1)
									{
										freeBoneRecord2.StabilityPulleys[0].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[num11].GlobalPosition);
									}
								}
							}
							if (freeBoneRecord2.StabilityPulleys.Count > 1)
							{
								ValueTuple<int, int> valueTuple4 = this.FindClosestTwoKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, false);
								if (valueTuple4.Item1 != -1)
								{
									freeBoneRecord2.StabilityPulleys[1].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[valueTuple4.Item1].GlobalPosition);
								}
								else
								{
									int num12 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num12 != -1)
									{
										freeBoneRecord2.StabilityPulleys[1].PulleySystem.SetFirstFixedGlobalPosition(this._knobConnectionPoints[num12].GlobalPosition);
									}
								}
								if (valueTuple4.Item2 != -1)
								{
									freeBoneRecord2.StabilityPulleys[1].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[valueTuple4.Item2].GlobalPosition);
								}
								else
								{
									int num13 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num13 != -1)
									{
										freeBoneRecord2.StabilityPulleys[1].PulleySystem.SetFirstFreeGlobalPosition(this._knobConnectionPoints[num13].GlobalPosition);
									}
								}
								int num14 = flag ? 0 : 1;
								freeBoneRecord2.StabilityPulleys[num14].PulleySystem.SetRuntimeLooseMultiplier(0.0023f);
								freeBoneRecord2.StabilityPulleys[(num14 + 1) % 2].PulleySystem.SetRuntimeLooseMultiplier(0.1f);
							}
						}
					}
					if (freeBoneRecord2.StabilityRopes != null)
					{
						foreach (SailVisual.SimpleRopeRecord simpleRopeRecord2 in freeBoneRecord2.StabilityRopes)
						{
							MatrixFrame globalFrame8 = simpleRopeRecord2.TargetEntity.GetGlobalFrame();
							globalFrame8.origin = origin;
							simpleRopeRecord2.TargetEntity.SetGlobalFrame(ref globalFrame8, false);
						}
						if (this._knobConnectionPoints.Count > 0 && flag2)
						{
							if (freeBoneRecord2.StabilityRopes.Count > 0)
							{
								int num15 = this.FindClosestKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, true);
								if (num15 != -1)
								{
									MatrixFrame globalFrame9 = freeBoneRecord2.StabilityRopes[0].RopeEntity.GetGlobalFrame();
									globalFrame9.origin = this._knobConnectionPoints[num15].GlobalPosition;
									freeBoneRecord2.StabilityRopes[0].RopeEntity.SetGlobalFrame(ref globalFrame9, true);
								}
								else
								{
									int num16 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num16 != -1)
									{
										MatrixFrame globalFrame10 = freeBoneRecord2.StabilityRopes[0].RopeEntity.GetGlobalFrame();
										globalFrame10.origin = this._knobConnectionPoints[num16].GlobalPosition;
										freeBoneRecord2.StabilityRopes[0].RopeEntity.SetGlobalFrame(ref globalFrame10, true);
									}
								}
							}
							if (freeBoneRecord2.StabilityRopes.Count > 1)
							{
								int num17 = this.FindClosestKnobPoint(vec9, shipLocalPosition, this._knobConnectionPoints, false);
								if (num17 != -1)
								{
									MatrixFrame globalFrame11 = freeBoneRecord2.StabilityRopes[1].RopeEntity.GetGlobalFrame();
									globalFrame11.origin = this._knobConnectionPoints[num17].GlobalPosition;
									freeBoneRecord2.StabilityRopes[1].RopeEntity.SetGlobalFrame(ref globalFrame11, true);
								}
								else
								{
									int num18 = this.FindClosestPointFallback(vec9, this._knobConnectionPoints);
									if (num18 != -1)
									{
										MatrixFrame globalFrame12 = freeBoneRecord2.StabilityRopes[1].RopeEntity.GetGlobalFrame();
										globalFrame12.origin = this._knobConnectionPoints[num18].GlobalPosition;
										freeBoneRecord2.StabilityRopes[1].RopeEntity.SetGlobalFrame(ref globalFrame12, true);
									}
								}
								int num19 = flag ? 0 : 1;
								freeBoneRecord2.StabilityRopes[num19].RopeSegment.SetRuntimeLooseMultiplier(0.005f);
								freeBoneRecord2.StabilityRopes[(num19 + 1) % 2].RopeSegment.SetRuntimeLooseMultiplier(0.2f);
							}
						}
					}
				}
			}
			this.UpdatePreviousYardFrame();
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00054294 File Offset: 0x00052494
		private int FindClosestPointFallback(Vec3 position, List<SailVisual.KnobConnectionPoint> records)
		{
			int result = -1;
			float num = 1E+12f;
			for (int i = 0; i < records.Count; i++)
			{
				float lengthSquared = (position - records[i].GlobalPosition).AsVec2.LengthSquared;
				if (lengthSquared < num)
				{
					result = i;
					num = lengthSquared;
				}
			}
			return result;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000542EC File Offset: 0x000524EC
		private int FindClosestKnobPointWind(Vec3 position, Vec3 shipLocalPosition, List<SailVisual.KnobConnectionPoint> records, bool sideOfYard, Vec2 windDirection)
		{
			int result = -1;
			float num = 0f;
			for (int i = 0; i < records.Count; i++)
			{
				if (records[i].RightOfYard == sideOfYard && (MathF.Sign(records[i].ShipLocalPosition.x) == MathF.Sign(shipLocalPosition.x) || this._sailType == SailVisual.SailType.LateenSail))
				{
					Vec3 vec = position - records[i].GlobalPosition;
					float length = vec.AsVec2.Length;
					vec.Normalize();
					float num2 = MathF.Abs(Vec2.DotProduct(vec.AsVec2, windDirection));
					if (num2 > num && length < this._ropeConnectionMaxDistance)
					{
						result = i;
						num = num2;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x000543B0 File Offset: 0x000525B0
		private ValueTuple<int, int> FindClosestTwoKnobPointWind(Vec3 position, Vec3 shipLocalPosition, List<SailVisual.KnobConnectionPoint> records, bool sideOfYard, Vec2 windDirection)
		{
			ValueTuple<int, int> valueTuple = new ValueTuple<int, int>(-1, -1);
			ValueTuple<float, float> valueTuple2 = new ValueTuple<float, float>(0f, 0f);
			for (int i = 0; i < records.Count; i++)
			{
				if (records[i].RightOfYard == sideOfYard && (MathF.Sign(records[i].ShipLocalPosition.x) == MathF.Sign(shipLocalPosition.x) || this._sailType == SailVisual.SailType.LateenSail))
				{
					Vec3 vec = position - records[i].GlobalPosition;
					float length = vec.AsVec2.Length;
					vec.Normalize();
					float num = MathF.Abs(Vec2.DotProduct(vec.AsVec2, windDirection));
					if (length < this._ropeConnectionMaxDistance)
					{
						if (num > valueTuple2.Item1)
						{
							valueTuple2.Item2 = valueTuple2.Item1;
							valueTuple.Item2 = valueTuple.Item1;
							valueTuple2.Item1 = num;
							valueTuple.Item1 = i;
						}
						else if (num > valueTuple2.Item2)
						{
							valueTuple2.Item2 = num;
							valueTuple.Item2 = i;
						}
					}
				}
			}
			return valueTuple;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000544CC File Offset: 0x000526CC
		private int FindClosestKnobPoint(Vec3 position, Vec3 shipLocalPosition, List<SailVisual.KnobConnectionPoint> records, bool sideOfYard)
		{
			float num = this._ropeConnectionMaxDistance * this._ropeConnectionMaxDistance;
			int result = -1;
			float num2 = 1E+12f;
			for (int i = 0; i < records.Count; i++)
			{
				if (records[i].RightOfYard == sideOfYard && (MathF.Sign(records[i].ShipLocalPosition.x) == MathF.Sign(shipLocalPosition.x) || this._sailType == SailVisual.SailType.LateenSail))
				{
					Vec3 vec = position - records[i].GlobalPosition;
					float lengthSquared = vec.LengthSquared;
					float lengthSquared2 = vec.AsVec2.LengthSquared;
					if (lengthSquared < num2 && lengthSquared < num)
					{
						result = i;
						num2 = lengthSquared2;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00054580 File Offset: 0x00052780
		private ValueTuple<int, int> FindClosestTwoKnobPoint(Vec3 position, Vec3 shipLocalPosition, List<SailVisual.KnobConnectionPoint> records, bool sideOfYard)
		{
			float num = this._ropeConnectionMaxDistance * this._ropeConnectionMaxDistance;
			ValueTuple<int, int> valueTuple = new ValueTuple<int, int>(-1, -1);
			ValueTuple<float, float> valueTuple2 = new ValueTuple<float, float>(1E+12f, 1E+12f);
			for (int i = 0; i < records.Count; i++)
			{
				if (records[i].RightOfYard == sideOfYard && (MathF.Sign(records[i].ShipLocalPosition.x) == MathF.Sign(shipLocalPosition.x) || this._sailType == SailVisual.SailType.LateenSail))
				{
					Vec3 vec = position - records[i].GlobalPosition;
					float lengthSquared = vec.LengthSquared;
					if (vec.AsVec2.LengthSquared < num)
					{
						if (lengthSquared < valueTuple2.Item1)
						{
							valueTuple2.Item2 = valueTuple2.Item1;
							valueTuple.Item2 = valueTuple.Item1;
							valueTuple2.Item1 = lengthSquared;
							valueTuple.Item1 = i;
						}
						else if (lengthSquared < valueTuple2.Item2)
						{
							valueTuple2.Item2 = lengthSquared;
							valueTuple.Item2 = i;
						}
					}
				}
			}
			return valueTuple;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00054694 File Offset: 0x00052894
		private void CheckFoldAnimationState(float dt)
		{
			if (!this._ongoingAnimationData.FoldIsOngoing && !this._ongoingAnimationData.UnfoldIsOngoing && !this.SailEnabled)
			{
				this.StartFoldAnimation();
			}
			if (this.HasFoldFinished() && !this._ongoingAnimationData.UnfoldIsOngoing && this.SailEnabled)
			{
				this.StartUnfoldAnimation();
			}
			if (!this._ongoingAnimationData.FoldIsOngoing)
			{
				if (this._ongoingAnimationData.UnfoldIsOngoing)
				{
					if (!this.SailEnabled)
					{
						this.CancelAnimation();
						this.TickFoldAnimation(dt);
						return;
					}
					this.TickUnfoldAnimation(dt);
				}
				return;
			}
			if (!this.HasFoldFinished() && this.SailEnabled)
			{
				this.CancelAnimation();
				this.TickUnfoldAnimation(dt);
				return;
			}
			this.TickFoldAnimation(dt);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00054749 File Offset: 0x00052949
		private void DisableMorphAnimation()
		{
			if (this.SailClothComponent != null)
			{
				this.SailClothComponent.DisableMorphAnimation();
			}
			this._lastMorphAnimKeySet = -1f;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00054770 File Offset: 0x00052970
		private void SetMorphAnimToCloth(float currentMorphKey)
		{
			if (this._lastMorphAnimKeySet == currentMorphKey)
			{
				return;
			}
			if (this.SailClothComponent != null)
			{
				this.SailClothComponent.SetMorphBuffer(currentMorphKey);
				int num = (int)currentMorphKey;
				int num2 = Math.Min(num + 1, this._ongoingAnimationData.NumberOfMorphKeys - 1);
				float num3 = currentMorphKey - (float)num;
				if (this._sailType == SailVisual.SailType.LateenSail)
				{
					if (this._ongoingAnimationData.CenterVertexPositions != null)
					{
						Vec3 vec = this._ongoingAnimationData.CenterVertexPositions[num];
						Vec3 vec2 = this._ongoingAnimationData.CenterVertexPositions[num2];
						this._ongoingAnimationData.CurrentCenterFreeBonePosition = Vec3.Lerp(vec, vec2, num3);
					}
				}
				else if (this._sailType == SailVisual.SailType.SquareSail)
				{
					if (this._ongoingAnimationData.LeftVertexPositions != null)
					{
						Vec3 vec3 = this._ongoingAnimationData.LeftVertexPositions[num];
						Vec3 vec4 = this._ongoingAnimationData.LeftVertexPositions[num2];
						this._ongoingAnimationData.CurrentLeftFreeBonePosition = Vec3.Lerp(vec3, vec4, num3);
					}
					if (this._ongoingAnimationData.RightVertexPositions != null)
					{
						Vec3 vec5 = this._ongoingAnimationData.RightVertexPositions[num];
						Vec3 vec6 = this._ongoingAnimationData.RightVertexPositions[num2];
						this._ongoingAnimationData.CurrentRightFreeBonePosition = Vec3.Lerp(vec5, vec6, num3);
					}
				}
			}
			this._lastMorphAnimKeySet = currentMorphKey;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000548BC File Offset: 0x00052ABC
		private void TickLateenSail(float dt)
		{
			if (this._lateenRollDegrees < 1E-06f && this._lateenYardShift < 1E-06f)
			{
				if (this._lateenSailData.RollRotationEntity != null)
				{
					MatrixFrame frame = this._lateenSailData.RollRotationEntity.GetFrame();
					if (Math.Abs(frame.rotation.GetEulerAngles().y * 57.29578f - this._lateenRollDegrees) > 0.001f)
					{
						float num = this._lateenRollDegrees * 0.017453292f;
						frame.rotation = Mat3.Identity;
						Vec3 vec = new Vec3(0f, num, 0f, -1f);
						frame.rotation.ApplyEulerAngles(ref vec);
						this._lateenSailData.RollRotationEntity.SetFrame(ref frame, true);
					}
				}
				if (this._lateenSailData.YardShiftEntity != null)
				{
					MatrixFrame frame2 = this._lateenSailData.YardShiftEntity.GetFrame();
					if (Math.Abs(frame2.origin.x - this._lateenYardShift) > 0.001f)
					{
						frame2.origin.x = this._lateenYardShift;
						this._lateenSailData.YardShiftEntity.SetFrame(ref frame2, true);
					}
				}
				return;
			}
			if (this._lateenSailData.RollRotationEntity != null && this.SailYawRotationEntity != null && this._lateenSailData.YardShiftEntity != null)
			{
				if (this._lateenSailData.RollRotationInProgress)
				{
					this._lateenSailData.RollRotationRealDt = this._lateenSailData.RollRotationRealDt + dt;
					float num2 = this._lateenSailData.RollRotationRealDt * this._lateenRollChangeAnimationStepMultiplier;
					num2 -= (float)((int)num2);
					float num3 = MathF.Lerp(0.35f, 2f, (float)Math.Pow((double)num2, 1.5), 1E-05f);
					num3 = Math.Min(num3, 1f);
					num3 = MathF.Clamp(num3 - 0.2f, 0f, 1f) * 1.6f;
					this._lateenSailData.RollRotationAnimProgress = this._lateenSailData.RollRotationAnimProgress + dt * num3 / this._lateenRollChangeAnimationStepMultiplier;
					float num4 = MathF.Clamp(this._lateenSailData.RollRotationAnimProgress / this._lateenRollChangeAnimationDuration, 0f, 1f);
					float num5 = MathF.Lerp(this._lateenSailData.RollRotationInitial, this._lateenSailData.RollRotationTarget, num4, 1E-05f);
					MatrixFrame frame3 = this._lateenSailData.RollRotationEntity.GetFrame();
					frame3.rotation = Mat3.Identity;
					Vec3 vec = new Vec3(0f, num5, 0f, -1f);
					frame3.rotation.ApplyEulerAngles(ref vec);
					this._lateenSailData.RollRotationEntity.SetFrame(ref frame3, true);
					float num6 = this._lateenRollChangeAnimationDuration - this._lateenRollChangeYardShiftStart;
					float num7 = (float)Math.Pow((double)MathF.Clamp((this._lateenSailData.RollRotationRealDt - num6) / this._lateenRollChangeYardShiftDuration, 0f, 1f), (double)this._lateenRollChangeYardShiftAcceleration);
					float x = MathF.Lerp(this._lateenSailData.YardShiftInitial, this._lateenSailData.YardShiftTarget, num7, 1E-05f);
					MatrixFrame frame4 = this._lateenSailData.YardShiftEntity.GetFrame();
					frame4.origin.x = x;
					this._lateenSailData.YardShiftEntity.SetFrame(ref frame4, true);
					if (this._lateenSailData.RollRotationAnimProgress >= this._lateenRollChangeAnimationDuration && num7 >= 1f)
					{
						this._lateenSailData.RollRotationInProgress = false;
					}
					if (this._lateenSailData.RollAnimationSoundEvent != null)
					{
						if (this._lateenSailData.RollRotationAnimProgress >= this._lateenRollChangeAnimationDuration * 0.9f && num7 >= 0.1f)
						{
							this._lateenSailData.RollAnimationSoundEvent.Stop();
							this._lateenSailData.RollAnimationSoundEvent = null;
						}
						else
						{
							this._lateenSailData.RollAnimationSoundEvent.SetPosition(base.GameEntity.GetGlobalFrame().origin);
						}
					}
					SailVisual.SailFoldProgress ongoingAnimationData = this._ongoingAnimationData;
					if (!this._lateenSailData.RollRotationInProgress)
					{
						this.DisableMorphAnimation();
						return;
					}
				}
				else
				{
					float num8 = this._lateenRollDegrees * 0.017453292f;
					float num9 = 0f;
					MatrixFrame frame5 = this.SailYawRotationEntity.GetFrame();
					float num10;
					for (num10 = frame5.rotation.GetEulerAngles().z * 57.29578f; num10 > 180f; num10 -= 180f)
					{
					}
					while (num10 < -180f)
					{
						num10 += 180f;
					}
					float num11 = this._lateenRollChangeDegreeLimit - 90f;
					float num12 = -this._lateenRollChangeDegreeLimit - 90f;
					float num13 = -this._lateenRollChangeDegreeLimit + 90f;
					float num14 = this._lateenRollChangeDegreeLimit + 90f;
					if (num10 < num12 || num10 > num14)
					{
						num9 = -1f;
					}
					else if (num10 > num11 && num10 < num13)
					{
						num9 = 1f;
					}
					frame5 = this._lateenSailData.RollRotationEntity.GetFrame();
					float num15 = frame5.rotation.GetEulerAngles().y * 57.29578f;
					float num16 = (num15 > 0f) ? 1f : -1f;
					if (num9 != 0f && num16 != num9)
					{
						this._lateenSailData.RollRotationInProgress = true;
						this._lateenSailData.RollRotationInitial = num15 * 0.017453292f;
						this._lateenSailData.RollRotationTarget = num9 * num8;
						this._lateenSailData.YardShiftInitial = this._lateenSailData.YardShiftEntity.GetFrame().origin.x;
						this._lateenSailData.YardShiftTarget = this._lateenYardShift * num9;
						this._lateenSailData.RollRotationAnimProgress = 0f;
						this._lateenSailData.RollRotationRealDt = 0f;
						if (this.SoundsEnabled)
						{
							this._lateenSailData.RollAnimationSoundEvent = SoundEvent.CreateEvent(SailVisual.LateenSailRollSoundEventId, base.GameEntity.Scene);
							this._lateenSailData.RollAnimationSoundEvent.Play();
						}
					}
				}
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00054EAC File Offset: 0x000530AC
		private void SetClothMeshMaxDistance(float value)
		{
			if (this.SailClothComponent != null)
			{
				this.SailClothComponent.SetMaxDistanceMultiplier(value);
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00054EC8 File Offset: 0x000530C8
		private void TickFoldAnimation(float dt)
		{
			if (this._ongoingAnimationData.CurrentProgress < this._foldFreeBoneResetDuration || this._ongoingAnimationData.CurrentProgress > this._foldSailDuration + this._foldFreeBoneResetDuration)
			{
				this._ongoingAnimationData.CurrentProgress = this._ongoingAnimationData.CurrentProgress + dt;
			}
			else
			{
				this._ongoingAnimationData.RealProgress = this._ongoingAnimationData.RealProgress + dt;
				if (this._sailType == SailVisual.SailType.LateenSail || !this.FoldAnimationEnabled)
				{
					this._ongoingAnimationData.CurrentProgress = this._ongoingAnimationData.CurrentProgress + dt;
				}
				else
				{
					this._ongoingAnimationData.CurrentProgress = this._ongoingAnimationData.CurrentProgress + dt * this.ComputeSquareSailProgressMultiplier(this._ongoingAnimationData.RealProgress);
				}
			}
			this._ongoingAnimationData.CurrentProgress = Math.Min(this._ongoingAnimationData.CurrentProgress, this._foldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration);
			if (this._ongoingAnimationData.CurrentProgress >= this._foldFreeBoneResetDuration)
			{
				float num = (this._ongoingAnimationData.CurrentProgress - this._foldFreeBoneResetDuration) / this._foldSailDuration;
				num = MathF.Clamp(num, 0f, 1f);
				float morphAnimToCloth = num * (float)(this._ongoingAnimationData.NumberOfMorphKeys - 1);
				this.SetMorphAnimToCloth(morphAnimToCloth);
				float num2 = 0f;
				float num3 = 1f;
				float num4 = 1f - (num - num2) / MathF.Max(num3 - num2, 0.01f);
				num4 = MathF.Clamp(num4, 0f, 1f);
				this.SetClothMeshMaxDistance(num4);
				float num5 = 0f;
				float num6 = 0.75f;
				float num7 = 1f - (num - num5) / MathF.Max(num6 - num5, 0.01f);
				num7 = MathF.Clamp(num7, 0f, 1f);
				this._foldAnimWindReductionFactor = num7;
				if (this._ongoingAnimationData.FoldUnfoldSoundEvent != null && num > 0.875f)
				{
					this._ongoingAnimationData.ShouldStopFoldUnfoldSound = true;
				}
				if (this._ongoingAnimationData.CurrentProgress > this._foldSailDuration + this._foldFreeBoneResetDuration)
				{
					float num8 = (this._ongoingAnimationData.CurrentProgress - (this._foldSailDuration + this._foldFreeBoneResetDuration)) / this._foldedSailTransitionDuration;
					num8 = MathF.Clamp(num8, 0f, 1f);
					if (this._foldedStaticSailEntity != null)
					{
						if (!this._isBurning)
						{
							this._foldedStaticSailEntity.SetVisibilityExcludeParents(true);
						}
						this._foldedStaticSailEntity.SetAlpha(num8 * this._sailEntityAlpha);
						this.SailSkeletonEntity.SetAlpha(num8);
						if (this._foldedStaticSailMesh != null && !this._isBurning)
						{
							this._foldedStaticSailMesh.SetVectorArgument(1f, 0f, 0f, 0f);
						}
						this.SailClothComponent.SetVectorArgument(-1f, 0f, 0f, 0f);
						if (num8 >= 0.99999f)
						{
							this.SailSkeletonEntity.SetVisibilityExcludeParents(false);
						}
					}
					if (this._currentSailLevelUsed != 3 || this._sailType != SailVisual.SailType.SquareSail)
					{
						return;
					}
					if (num8 < 0.99999f)
					{
						using (List<WeakGameEntity>.Enumerator enumerator = this._topLateenSails.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								WeakGameEntity weakGameEntity = enumerator.Current;
								weakGameEntity.SetVisibilityExcludeParents(true);
								weakGameEntity.SetAlpha(1f - num8);
							}
							goto IL_364;
						}
					}
					foreach (WeakGameEntity weakGameEntity2 in this._topLateenSails)
					{
						weakGameEntity2.SetVisibilityExcludeParents(false);
					}
					IL_364:
					using (List<WeakGameEntity>.Enumerator enumerator = this._topLateenFoldedSails.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							WeakGameEntity weakGameEntity3 = enumerator.Current;
							weakGameEntity3.SetVisibilityExcludeParents(true);
							weakGameEntity3.SetAlpha(num8);
						}
						return;
					}
				}
				foreach (WeakGameEntity weakGameEntity4 in this._topLateenSails)
				{
					weakGameEntity4.SetVisibilityExcludeParents(true);
					weakGameEntity4.SetAlpha(1f);
				}
				foreach (WeakGameEntity weakGameEntity5 in this._topLateenFoldedSails)
				{
					weakGameEntity5.SetVisibilityExcludeParents(false);
					weakGameEntity5.SetAlpha(0f);
				}
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00055348 File Offset: 0x00053548
		private void TickUnfoldAnimation(float dt)
		{
			this._ongoingAnimationData.CurrentProgress = this._ongoingAnimationData.CurrentProgress + dt;
			this._ongoingAnimationData.CurrentProgress = MathF.Min(this._ongoingAnimationData.CurrentProgress, this._unfoldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration);
			if (this.HasUnfoldFinished())
			{
				this._ongoingAnimationData.CurrentProgress = 0f;
				this._ongoingAnimationData.RealProgress = 0f;
				this._ongoingAnimationData.UnfoldIsOngoing = false;
				this._foldAnimWindReductionFactor = 1f;
				this.DisableMorphAnimation();
				this.SetClothMeshMaxDistance(1f);
				return;
			}
			if (this._ongoingAnimationData.CurrentProgress < this._foldedSailTransitionDuration)
			{
				float num = this._ongoingAnimationData.CurrentProgress / this._foldedSailTransitionDuration;
				num = MathF.Clamp(num, 0f, 1f) * this._sailEntityAlpha;
				this.SailSkeletonEntity.SetVisibilityExcludeParents(true);
				this.SailSkeletonEntity.SetAlpha(num);
				this.SailClothComponent.SetVectorArgument(1f, 0f, 0f, 0f);
				if (this._foldedStaticSailEntity != null)
				{
					this._foldedStaticSailEntity.SetVisibilityExcludeParents(true);
					this._foldedStaticSailEntity.SetAlpha(num);
					if (this._foldedStaticSailMesh != null)
					{
						this._foldedStaticSailMesh.SetVectorArgument(-1f, 0f, 0f, 0f);
					}
				}
				if (this._currentSailLevelUsed != 3 || this._sailType != SailVisual.SailType.SquareSail)
				{
					return;
				}
				if (num < 0.99999f)
				{
					foreach (WeakGameEntity weakGameEntity in this._topLateenSails)
					{
						weakGameEntity.SetVisibilityExcludeParents(true);
						weakGameEntity.SetAlpha(num);
					}
					using (List<WeakGameEntity>.Enumerator enumerator = this._topLateenFoldedSails.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							WeakGameEntity weakGameEntity2 = enumerator.Current;
							weakGameEntity2.SetVisibilityExcludeParents(true);
							weakGameEntity2.SetAlpha(1f - num);
						}
						return;
					}
				}
				foreach (WeakGameEntity weakGameEntity3 in this._topLateenSails)
				{
					weakGameEntity3.SetVisibilityExcludeParents(false);
				}
				using (List<WeakGameEntity>.Enumerator enumerator = this._topLateenFoldedSails.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						WeakGameEntity weakGameEntity4 = enumerator.Current;
						weakGameEntity4.SetVisibilityExcludeParents(true);
						weakGameEntity4.SetAlpha(1f);
					}
					return;
				}
			}
			if (this._foldedStaticSailEntity != null)
			{
				this._foldedStaticSailEntity.SetVisibilityExcludeParents(false);
			}
			foreach (WeakGameEntity weakGameEntity5 in this._topLateenFoldedSails)
			{
				weakGameEntity5.SetVisibilityExcludeParents(false);
				weakGameEntity5.SetAlpha(0f);
			}
			foreach (WeakGameEntity weakGameEntity6 in this._topLateenSails)
			{
				weakGameEntity6.SetVisibilityExcludeParents(true);
				weakGameEntity6.SetAlpha(1f);
			}
			this.SailSkeletonEntity.SetAlpha(this._sailEntityAlpha);
			float num2 = MathF.Clamp((this._ongoingAnimationData.CurrentProgress - this._foldedSailTransitionDuration) / this._unfoldSailDuration, 0f, 1f);
			if (num2 >= 1f)
			{
				if (this._ongoingAnimationData.FoldUnfoldSoundEvent != null)
				{
					this._ongoingAnimationData.ShouldStopFoldUnfoldSound = true;
				}
				this.DisableMorphAnimation();
			}
			else
			{
				float morphAnimToCloth = (1f - num2) * (float)(this._ongoingAnimationData.NumberOfMorphKeys - 1);
				this.SetMorphAnimToCloth(morphAnimToCloth);
			}
			float num3 = 0f;
			float num4 = 1f;
			float num5 = 1f - (1f - num2 - num3) / MathF.Max(num4 - num3, 0.01f);
			num5 = MathF.Clamp(num5, 0f, 1f);
			this.SetClothMeshMaxDistance(num5);
			float num6 = 0.25f;
			float num7 = 1f;
			float num8 = 1f - (1f - num2 - num6) / MathF.Max(num7 - num6, 0.01f);
			num8 = MathF.Clamp(num8, 0f, 1f);
			this._foldAnimWindReductionFactor = num8;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000557E4 File Offset: 0x000539E4
		private void InitSailFoldAnimationResources()
		{
			if (this.SailClothComponent != null)
			{
				this._ongoingAnimationData.NumberOfMorphKeys = this.SailClothComponent.GetNumberOfMorphKeys();
				if (this._ongoingAnimationData.NumberOfMorphKeys > 0)
				{
					if (this._sailType == SailVisual.SailType.SquareSail)
					{
						this._ongoingAnimationData.LeftVertexPositions = new Vec3[this._ongoingAnimationData.NumberOfMorphKeys];
						this.SailClothComponent.GetMorphAnimLeftPoints(this._ongoingAnimationData.LeftVertexPositions);
						this._ongoingAnimationData.RightVertexPositions = new Vec3[this._ongoingAnimationData.NumberOfMorphKeys];
						this.SailClothComponent.GetMorphAnimRightPoints(this._ongoingAnimationData.RightVertexPositions);
						return;
					}
					this._ongoingAnimationData.CenterVertexPositions = new Vec3[this._ongoingAnimationData.NumberOfMorphKeys];
					this.SailClothComponent.GetMorphAnimCenterPoints(this._ongoingAnimationData.CenterVertexPositions);
				}
			}
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000558C8 File Offset: 0x00053AC8
		private void StartFoldAnimation()
		{
			this._ongoingAnimationData.CurrentProgress = 0f;
			this._ongoingAnimationData.RealProgress = 0f;
			this._ongoingAnimationData.FoldIsOngoing = true;
			this._ongoingAnimationData.UnfoldIsOngoing = false;
			if (this.SoundsEnabled)
			{
				this._ongoingAnimationData.ShouldMakeFoldUnfoldSound = true;
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00055924 File Offset: 0x00053B24
		private void StartUnfoldAnimation()
		{
			this._ongoingAnimationData.CurrentProgress = 0f;
			this._ongoingAnimationData.RealProgress = 0f;
			this._ongoingAnimationData.FoldIsOngoing = false;
			this._ongoingAnimationData.UnfoldIsOngoing = true;
			if (this.SoundsEnabled)
			{
				this._ongoingAnimationData.ShouldMakeFoldUnfoldSound = true;
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00055980 File Offset: 0x00053B80
		private void CancelAnimation()
		{
			if (this._ongoingAnimationData.UnfoldIsOngoing)
			{
				float currentProgress;
				if (this._ongoingAnimationData.CurrentProgress < this._foldedSailTransitionDuration)
				{
					currentProgress = this._foldSailDuration + this._foldFreeBoneResetDuration + (this._foldedSailTransitionDuration - this._ongoingAnimationData.CurrentProgress);
				}
				else if (this._ongoingAnimationData.CurrentProgress < this._foldedSailTransitionDuration + this._unfoldSailDuration)
				{
					float num = (this._ongoingAnimationData.CurrentProgress - this._foldedSailTransitionDuration) / this._unfoldSailDuration;
					currentProgress = this._foldFreeBoneResetDuration + this._foldSailDuration * (1f - num);
				}
				else
				{
					currentProgress = (this._unfoldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration - this._ongoingAnimationData.CurrentProgress) * this._foldFreeBoneResetDuration / this._foldedSailTransitionDuration;
				}
				this.StartFoldAnimation();
				this._ongoingAnimationData.CurrentProgress = currentProgress;
				return;
			}
			if (this._ongoingAnimationData.FoldIsOngoing)
			{
				float currentProgress2;
				if (this._ongoingAnimationData.CurrentProgress < this._foldFreeBoneResetDuration)
				{
					currentProgress2 = this._unfoldSailDuration + this._foldFreeBoneResetDuration + (this._foldedSailTransitionDuration - this._ongoingAnimationData.CurrentProgress);
				}
				else if (this._ongoingAnimationData.CurrentProgress < this._foldSailDuration + this._foldFreeBoneResetDuration)
				{
					float num2 = (this._ongoingAnimationData.CurrentProgress - this._foldFreeBoneResetDuration) / this._foldSailDuration;
					currentProgress2 = this._foldedSailTransitionDuration + this._unfoldSailDuration * (1f - num2);
				}
				else
				{
					currentProgress2 = (this._foldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration - this._ongoingAnimationData.CurrentProgress) * this._foldedSailTransitionDuration / this._foldFreeBoneResetDuration;
				}
				this.StartUnfoldAnimation();
				this._ongoingAnimationData.CurrentProgress = currentProgress2;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00055B40 File Offset: 0x00053D40
		private bool HasFoldFinished()
		{
			return this._ongoingAnimationData.CurrentProgress >= this._foldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00055B66 File Offset: 0x00053D66
		private bool HasUnfoldFinished()
		{
			return this._ongoingAnimationData.CurrentProgress >= this._unfoldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00055B8C File Offset: 0x00053D8C
		private void UpdateTotalFoldDuration()
		{
			this._totalFoldDuration = this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration;
			if (this._sailType == SailVisual.SailType.LateenSail)
			{
				this._totalFoldDuration += this._foldSailDuration;
				return;
			}
			float num = this.EstimateSquareSailFoldAnimationDuration();
			this._totalFoldDuration += num;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00055BDE File Offset: 0x00053DDE
		private void UpdateTotalUnfoldDuration()
		{
			this._totalUnfoldDuration = this._unfoldSailDuration + this._foldFreeBoneResetDuration + this._foldedSailTransitionDuration;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00055BFC File Offset: 0x00053DFC
		private void HandleLOD()
		{
			Vec3 lastFinalRenderCameraPositionOfScene = base.GameEntity.GetLastFinalRenderCameraPositionOfScene();
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			float num = lastFinalRenderCameraPositionOfScene.DistanceSquared(origin);
			this._ropesAreInvisibleThisFrame = (num > 22500f);
			bool flag = num > 2025f;
			if (this._ropesWereInvisibleLastFrame != this._ropesAreInvisibleThisFrame || this._lodCheckFirstFrame)
			{
				foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
				{
					if (freeBoneRecord.FoldSailPulley.Entity != null)
					{
						freeBoneRecord.FoldSailPulley.Entity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
					}
					if (freeBoneRecord.RotatorPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
						{
							pulleyDataCache.Entity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
						}
					}
					if (freeBoneRecord.StabilityPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
						{
							pulleyDataCache2.Entity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
						}
					}
					if (freeBoneRecord.StabilityRopes != null)
					{
						foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
						{
							simpleRopeRecord.ParentEntity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
						}
					}
				}
				foreach (SailVisual.SimpleRopeRecord simpleRopeRecord2 in this._simpleRopes)
				{
					if (!simpleRopeRecord2.IsBigRope)
					{
						simpleRopeRecord2.RopeEntity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
					}
				}
				foreach (SailVisual.SimpleRopeRecord simpleRopeRecord3 in this._mastRopes)
				{
					if (!simpleRopeRecord3.IsBigRope)
					{
						simpleRopeRecord3.RopeEntity.SetVisibilityExcludeParents(!this._ropesAreInvisibleThisFrame);
					}
				}
			}
			if (this._ropesWereLinearLastFrame != flag || this._lodCheckFirstFrame)
			{
				foreach (SailVisual.FreeBoneRecord freeBoneRecord2 in this._freeBones)
				{
					if (freeBoneRecord2.FoldSailPulley.Entity != null)
					{
						freeBoneRecord2.FoldSailPulley.PulleySystem.SetLinearMode(flag);
					}
					if (freeBoneRecord2.RotatorPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache3 in freeBoneRecord2.RotatorPulleys)
						{
							pulleyDataCache3.PulleySystem.SetLinearMode(flag);
						}
					}
					if (freeBoneRecord2.StabilityPulleys != null)
					{
						foreach (SailVisual.PulleyDataCache pulleyDataCache4 in freeBoneRecord2.StabilityPulleys)
						{
							pulleyDataCache4.PulleySystem.SetLinearMode(flag);
						}
					}
					if (freeBoneRecord2.StabilityRopes != null)
					{
						foreach (SailVisual.SimpleRopeRecord simpleRopeRecord4 in freeBoneRecord2.StabilityRopes)
						{
							simpleRopeRecord4.RopeSegment.SetLinearMode(flag);
						}
					}
				}
				foreach (SailVisual.SimpleRopeRecord simpleRopeRecord5 in this._simpleRopes)
				{
					simpleRopeRecord5.RopeSegment.SetLinearMode(flag);
				}
				foreach (SailVisual.SimpleRopeRecord simpleRopeRecord6 in this._mastRopes)
				{
					simpleRopeRecord6.RopeSegment.SetLinearMode(flag);
				}
			}
			this._ropesWereInvisibleLastFrame = this._ropesAreInvisibleThisFrame;
			this._ropesWereLinearLastFrame = flag;
			this._lodCheckFirstFrame = false;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00056140 File Offset: 0x00054340
		private float ComputeSquareSailProgressMultiplier(float progress)
		{
			float num = progress * this._foldSailStepMultiplier;
			num -= (float)((int)num);
			return MathF.Clamp(Math.Min(MathF.Lerp(0f, 1f, num, 1E-05f), 1f) - 0.2f, 0f, 1f) * 1.6f / this._foldSailStepMultiplier;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000561A0 File Offset: 0x000543A0
		public float EstimateSquareSailFoldAnimationDuration()
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0.01f;
			while (num < this._foldSailDuration)
			{
				num += num3 * this.ComputeSquareSailProgressMultiplier(num2);
				num2 += num3;
				if (num2 > this._foldSailDuration * 10f)
				{
					break;
				}
			}
			return num2;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000561EC File Offset: 0x000543EC
		private SailVisual.SimpleRopeRecord FillSimpleRopeRecord(WeakGameEntity parentEntity)
		{
			SailVisual.SimpleRopeRecord simpleRopeRecord = new SailVisual.SimpleRopeRecord
			{
				StartPointAttachedToYard = false,
				EndPointAttachedToYard = false,
				ParentEntity = GameEntity.CreateFromWeakEntity(parentEntity),
				RopeSegment = null,
				IsBigRope = parentEntity.HasTag("big_rope"),
				RopeEntity = GameEntity.CreateFromWeakEntity(parentEntity.GetFirstChildEntityWithTagRecursive("simple_rope_start"))
			};
			if (simpleRopeRecord.RopeEntity != null)
			{
				simpleRopeRecord.StartPointAttachedToYard = simpleRopeRecord.RopeEntity.HasTag("attached_to_yard");
				simpleRopeRecord.RopeSegment = simpleRopeRecord.RopeEntity.GetFirstScriptOfType<RopeSegment>();
			}
			simpleRopeRecord.TargetEntity = GameEntity.CreateFromWeakEntity(parentEntity.GetFirstChildEntityWithTagRecursive("simple_rope_end"));
			if (simpleRopeRecord.TargetEntity != null)
			{
				simpleRopeRecord.EndPointAttachedToYard = simpleRopeRecord.TargetEntity.HasTag("attached_to_yard");
			}
			if (simpleRopeRecord.RopeSegment != null)
			{
				simpleRopeRecord.RopeSegment.SetUseDistanceAsRopeLength();
			}
			return simpleRopeRecord;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000562DC File Offset: 0x000544DC
		private void PlaceClothFragmentsRandomly(int seed)
		{
			MBFastRandom mbfastRandom = new MBFastRandom();
			mbfastRandom.SetSeed((uint)seed, 0U);
			List<RopeSegment> list = new List<RopeSegment>();
			float num = 0.04f;
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.FoldSailPulley.PulleySystem != null)
				{
					freeBoneRecord.FoldSailPulley.PulleySystem.GetAllRopeSegments(ref list, num);
				}
				if (freeBoneRecord.RotatorPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
					{
						pulleyDataCache.PulleySystem.GetAllRopeSegments(ref list, num);
					}
				}
				if (freeBoneRecord.StabilityPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
					{
						pulleyDataCache2.PulleySystem.GetAllRopeSegments(ref list, num);
					}
				}
				if (freeBoneRecord.StabilityRopes != null)
				{
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
					{
						if (simpleRopeRecord.RopeSegment.RopeMesh != null && simpleRopeRecord.RopeSegment.RopeMesh.GetVectorArgument().w < num)
						{
							list.Add(simpleRopeRecord.RopeSegment);
						}
					}
				}
			}
			foreach (SailVisual.SimpleRopeRecord simpleRopeRecord2 in this._simpleRopes)
			{
				if (simpleRopeRecord2.RopeSegment.RopeMesh != null && simpleRopeRecord2.RopeSegment.RopeMesh.GetVectorArgument().w < num)
				{
					list.Add(simpleRopeRecord2.RopeSegment);
				}
			}
			for (int i = MathF.Min(6, list.Count); i > 0; i--)
			{
				int index = mbfastRandom.Next(0, list.Count);
				RopeSegment ropeSegment = list[index];
				int num2 = 2 + (int)(mbfastRandom.NextFloat() * 1.5f);
				for (int j = 0; j < num2; j++)
				{
					string text = SailVisual.ClothFragmentPrefabs[mbfastRandom.Next(0, SailVisual.ClothFragmentPrefabs.Count<string>() - 1)];
					GameEntity gameEntity = GameEntity.Instantiate(base.GameEntity.Scene, text, true, true, "");
					ropeSegment.GameEntity.AddChild(gameEntity.WeakEntity, false);
					gameEntity.EntityFlags |= 131072;
					float num3 = 1f + mbfastRandom.NextFloat() * 1f;
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.ApplyScaleLocal(num3);
					gameEntity.SetLocalFrame(ref identity, false);
					RopeSegmentCosmetics firstScriptOfType = gameEntity.GetFirstScriptOfType<RopeSegmentCosmetics>();
					if (firstScriptOfType != null)
					{
						firstScriptOfType.RopeLocalPosition = mbfastRandom.NextFloat();
					}
				}
				list[index] = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00056678 File Offset: 0x00054878
		private void FetchEntities()
		{
			bool flag = this._yardEntity == null;
			bool flag2 = base.GameEntity.Scene.IsEditorScene();
			this._freeBones.Clear();
			this._simpleRopes.Clear();
			this._mastRopes.Clear();
			this._knobConnectionPoints.Clear();
			this.SailSkeletonEntity = null;
			this.SailClothComponent = null;
			this._sailSkeleton = null;
			this._yardEntity = null;
			this._foldedStaticSailEntity = null;
			this._foldedStaticSailMesh = null;
			this._burningSailEntity = null;
			this._burningSailMesh = null;
			this._topLateenSails.Clear();
			this._topLateenFoldedSails.Clear();
			this._ballistaVisibilityRopes.Clear();
			this.SailYawRotationEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("yaw_rotation_entity"));
			if (this.SailYawRotationEntity != null)
			{
				WeakGameEntity weakEntity = this.SailYawRotationEntity.WeakEntity;
				if (this._sailType == SailVisual.SailType.LateenSail)
				{
					this._lateenSailData.RollRotationEntity = this.SailYawRotationEntity.GetFirstChildEntityWithTagRecursive("roll_rotation_entity");
					if (this._lateenSailData.RollRotationEntity != null)
					{
						this._lateenSailData.YardShiftEntity = this._lateenSailData.RollRotationEntity.GetFirstChildEntityWithTag("yard_shift");
						if (this._lateenSailData.YardShiftEntity != null)
						{
							weakEntity = this._lateenSailData.YardShiftEntity.WeakEntity;
						}
					}
				}
				WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.GetFirstChildEntityWithTagRecursive("mast_entity");
				this._mastEntity = GameEntity.CreateFromWeakEntity(firstChildEntityWithTagRecursive);
				if (firstChildEntityWithTagRecursive.IsValid && firstChildEntityWithTagRecursive.Parent.IsValid)
				{
					foreach (WeakGameEntity parentEntity in firstChildEntityWithTagRecursive.Parent.GetChildren())
					{
						if (parentEntity.HasTag("simple_rope"))
						{
							SailVisual.SimpleRopeRecord item = this.FillSimpleRopeRecord(parentEntity);
							this._mastRopes.Add(item);
						}
					}
				}
				this.SailSkeletonEntity = GameEntity.CreateFromWeakEntity(weakEntity.GetFirstChildEntityWithTag("sail_mesh_entity"));
				if (this.SailSkeletonEntity != null)
				{
					this._sailSkeleton = this.SailSkeletonEntity.Skeleton;
					if (this._sailSkeleton != null)
					{
						this.SailClothComponent = (this._sailSkeleton.GetComponentAtIndex(3, 0) as ClothSimulatorComponent);
						this._sailSkeleton.EnableScriptDrivenPostIntegrateCallback();
						if (this._sailSkeleton != null)
						{
							base.GameEntity.Scene.AddAlwaysRenderedSkeleton(this._sailSkeleton);
						}
					}
				}
				this._burningSailEntity = GameEntity.CreateFromWeakEntity(weakEntity.GetFirstChildEntityWithTag("sail_mesh_free_entity"));
				if (this._burningSailEntity != null && this._burningSailEntity.Skeleton != null)
				{
					ClothSimulatorComponent clothSimulatorComponent = this._burningSailEntity.Skeleton.GetComponentAtIndex(3, 0) as ClothSimulatorComponent;
					if (clothSimulatorComponent != null)
					{
						this._burningSailMesh = clothSimulatorComponent.GetFirstMetaMesh().GetMeshAtIndex(0);
					}
				}
				this.SailTopBannerEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTagRecursive("bd_banner_b"));
				if (this.SailTopBannerEntity != null)
				{
					this.SailTopBannerClothComponent = this.SailTopBannerEntity.GetClothSimulator(0);
					this.SailTopBannerEntity.SetDoNotCheckVisibility(true);
				}
				this._yardEntity = GameEntity.CreateFromWeakEntity(weakEntity.GetFirstChildEntityWithTag("sail_yard"));
				this._foldedStaticSailEntity = GameEntity.CreateFromWeakEntity(weakEntity.GetFirstChildEntityWithTag("folded_static_entity"));
				weakEntity.GetChildrenWithTagRecursive(this._topLateenSails, "lvl3_lateens_entity");
				weakEntity.GetChildrenWithTagRecursive(this._topLateenFoldedSails, "lvl3_lateens_folded");
				if (this._foldedStaticSailEntity != null)
				{
					this._foldedStaticSailMesh = this._foldedStaticSailEntity.GetFirstMesh();
				}
				if (this._yardEntity != null)
				{
					WeakGameEntity firstChildEntityWithTagRecursive2 = this._yardEntity.WeakEntity.GetFirstChildEntityWithTagRecursive("yard_mesh");
					this._yardMesh = ((firstChildEntityWithTagRecursive2 != null) ? firstChildEntityWithTagRecursive2.GetFirstMesh() : null);
				}
				if (flag && this._yardEntity != null)
				{
					this.UpdatePreviousYardFrame();
					MatrixFrame globalFrame = this._yardEntity.GetGlobalFrame();
					this._previousSailYardFrame = base.GameEntity.GetGlobalFrame().TransformToLocalNonOrthogonal(ref globalFrame);
				}
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			if (this.SailSkeletonEntity != null)
			{
				Skeleton skeleton = this.SailSkeletonEntity.Skeleton;
				foreach (GameEntity gameEntity in this.SailSkeletonEntity.GetChildren())
				{
					if (gameEntity.HasTag("free_bone") && !dictionary.ContainsKey(gameEntity.Name))
					{
						SailVisual.FreeBoneRecord freeBoneRecord = new SailVisual.FreeBoneRecord();
						freeBoneRecord.InitialLocalFrame = gameEntity.GetFrame();
						freeBoneRecord.CurrentLocalFrame = freeBoneRecord.InitialLocalFrame;
						freeBoneRecord.BoneIndex = -1;
						freeBoneRecord.ConnectionType = SailVisual.FreeBoneConnectionType.All;
						freeBoneRecord.Entity = gameEntity;
						freeBoneRecord.FoldSailPulley.Entity = null;
						freeBoneRecord.FoldSailPulley.PulleySystem = null;
						if (gameEntity.HasTag("closest_pulley"))
						{
							freeBoneRecord.ConnectionType = SailVisual.FreeBoneConnectionType.Closest;
						}
						else if (gameEntity.HasTag("closest_two_pulleys"))
						{
							freeBoneRecord.ConnectionType = SailVisual.FreeBoneConnectionType.ClosestTwo;
						}
						if (this._sailType == SailVisual.SailType.SquareSail)
						{
							if (gameEntity.Name.Contains("_l"))
							{
								freeBoneRecord.BoneType = SailVisual.FreeBoneType.Left;
							}
							else if (gameEntity.Name.Contains("_r"))
							{
								freeBoneRecord.BoneType = SailVisual.FreeBoneType.Right;
							}
						}
						else if (this._sailType == SailVisual.SailType.LateenSail)
						{
							if (gameEntity.Name.Contains("_l"))
							{
								freeBoneRecord.BoneType = SailVisual.FreeBoneType.Left;
							}
							else if (gameEntity.Name.Contains("_r"))
							{
								freeBoneRecord.BoneType = SailVisual.FreeBoneType.Right;
							}
							else if (gameEntity.Name.Contains("_c"))
							{
								freeBoneRecord.BoneType = SailVisual.FreeBoneType.Center;
							}
						}
						if (skeleton != null)
						{
							string name = gameEntity.Name;
							for (int i = 0; i < (int)skeleton.GetBoneCount(); i++)
							{
								if (skeleton.GetBoneName((sbyte)i) == name)
								{
									freeBoneRecord.InitialLocalFrame = skeleton.GetBoneEntitialRestFrame((sbyte)i, false);
									freeBoneRecord.BoneIndex = (sbyte)i;
									break;
								}
							}
						}
						dictionary.Add(gameEntity.Name, this._freeBones.Count);
						this._freeBones.Add(freeBoneRecord);
					}
				}
			}
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("pulley_systems_parent");
			if (firstChildEntityWithTag != null)
			{
				firstChildEntityWithTag.SetDoNotCheckVisibility(true);
				WeakGameEntity firstChildEntityWithTag2 = firstChildEntityWithTag.GetFirstChildEntityWithTag("sail_fold_pulleys");
				if (firstChildEntityWithTag2 != null)
				{
					firstChildEntityWithTag2.SetDoNotCheckVisibility(true);
					foreach (WeakGameEntity weakGameEntity in firstChildEntityWithTag2.GetChildren())
					{
						foreach (string text in weakGameEntity.Tags)
						{
							if (text != "fold_pulley_system")
							{
								int index = -1;
								if (dictionary.TryGetValue(text, out index))
								{
									this._freeBones[index].FoldSailPulley.Entity = GameEntity.CreateFromWeakEntity(weakGameEntity);
									this._freeBones[index].FoldSailPulley.PulleySystem = weakGameEntity.GetFirstScriptOfType<PulleySystem>();
									break;
								}
							}
						}
					}
				}
				WeakGameEntity firstChildEntityWithTag3 = firstChildEntityWithTag.GetFirstChildEntityWithTag("sail_rotate_pulleys");
				if (firstChildEntityWithTag3 != null)
				{
					firstChildEntityWithTag3.SetDoNotCheckVisibility(true);
					foreach (WeakGameEntity weakGameEntity2 in firstChildEntityWithTag3.GetChildren())
					{
						foreach (string text2 in weakGameEntity2.Tags)
						{
							if (text2 != "pulley_system")
							{
								int index2 = -1;
								if (dictionary.TryGetValue(text2, out index2))
								{
									SailVisual.PulleyDataCache item2 = default(SailVisual.PulleyDataCache);
									item2.Entity = GameEntity.CreateFromWeakEntity(weakGameEntity2);
									item2.PulleySystem = weakGameEntity2.GetFirstScriptOfType<PulleySystem>();
									if (this._freeBones[index2].RotatorPulleys == null)
									{
										this._freeBones[index2].RotatorPulleys = new List<SailVisual.PulleyDataCache>();
									}
									this._freeBones[index2].RotatorPulleys.Add(item2);
									break;
								}
							}
						}
					}
				}
				WeakGameEntity firstChildEntityWithTag4 = firstChildEntityWithTag.GetFirstChildEntityWithTag("stability_ropes_parent");
				if (firstChildEntityWithTag4 != null)
				{
					firstChildEntityWithTag4.SetDoNotCheckVisibility(true);
					foreach (WeakGameEntity weakGameEntity3 in firstChildEntityWithTag4.GetChildren())
					{
						bool flag3 = weakGameEntity3.HasTag("simple_rope");
						string b = flag3 ? "simple_rope" : "pulley_system";
						foreach (string text3 in weakGameEntity3.Tags)
						{
							if (text3 != b)
							{
								int index3 = -1;
								if (dictionary.TryGetValue(text3, out index3))
								{
									if (flag3)
									{
										SailVisual.SimpleRopeRecord simpleRopeRecord = this.FillSimpleRopeRecord(weakGameEntity3);
										if (simpleRopeRecord.RopeSegment != null)
										{
											simpleRopeRecord.RopeSegment.SetAsDynamic();
										}
										if (this._freeBones[index3].StabilityRopes == null)
										{
											this._freeBones[index3].StabilityRopes = new List<SailVisual.SimpleRopeRecord>();
										}
										this._freeBones[index3].StabilityRopes.Add(simpleRopeRecord);
										break;
									}
									SailVisual.PulleyDataCache item3 = default(SailVisual.PulleyDataCache);
									item3.Entity = GameEntity.CreateFromWeakEntity(weakGameEntity3);
									item3.PulleySystem = weakGameEntity3.GetFirstScriptOfType<PulleySystem>();
									if (this._freeBones[index3].StabilityPulleys == null)
									{
										this._freeBones[index3].StabilityPulleys = new List<SailVisual.PulleyDataCache>();
									}
									this._freeBones[index3].StabilityPulleys.Add(item3);
									break;
								}
							}
						}
					}
				}
				WeakGameEntity firstChildEntityWithTag5 = firstChildEntityWithTag.GetFirstChildEntityWithTag("static_ropes_parent");
				if (firstChildEntityWithTag5 != null)
				{
					firstChildEntityWithTag5.SetDoNotCheckVisibility(true);
					foreach (WeakGameEntity weakGameEntity4 in firstChildEntityWithTag5.GetChildren())
					{
						if (weakGameEntity4.HasTag("simple_rope"))
						{
							SailVisual.SimpleRopeRecord simpleRopeRecord2 = this.FillSimpleRopeRecord(weakGameEntity4);
							if (simpleRopeRecord2.RopeSegment != null)
							{
								simpleRopeRecord2.RopeSegment.SetUseDistanceAsRopeLength();
							}
							this._simpleRopes.Add(simpleRopeRecord2);
						}
						if (weakGameEntity4.HasTag("ballista_visibility"))
						{
							this._ballistaVisibilityRopes.Add(weakGameEntity4);
						}
					}
				}
			}
			WeakGameEntity root = base.GameEntity.Root;
			this._knobParent = GameEntity.CreateFromWeakEntity(root.GetFirstChildEntityWithTagRecursive("knob_points_parent"));
			if (this._knobParent != null)
			{
				MatrixFrame globalFrame2 = root.GetGlobalFrame();
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				this._knobParent.WeakEntity.GetChildrenWithTagRecursive(list, "knot_point");
				foreach (WeakGameEntity weakGameEntity5 in list)
				{
					SailVisual.KnobConnectionPoint item4 = default(SailVisual.KnobConnectionPoint);
					item4.GlobalPosition = weakGameEntity5.GetGlobalFrame().origin;
					item4.ShipLocalPosition = globalFrame2.TransformToLocalNonOrthogonal(ref item4.GlobalPosition);
					item4.IsFixed = weakGameEntity5.HasTag("dynamic_knob");
					this._knobConnectionPoints.Add(item4);
					if (!flag2)
					{
						weakGameEntity5.Remove(79);
					}
				}
			}
			WeakGameEntity firstChildEntityWithTagRecursive3 = base.GameEntity.GetFirstChildEntityWithTagRecursive("flag_capture_rope");
			if (firstChildEntityWithTagRecursive3 != null)
			{
				this._topFlagRope = this.FillSimpleRopeRecord(firstChildEntityWithTagRecursive3);
			}
			base.GameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			base.GameEntity.SetBoundingboxDirty();
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00057314 File Offset: 0x00055514
		private void InitLateenSailData()
		{
			if (this.SailYawRotationEntity == null || this._lateenSailData.RollRotationEntity == null || this._lateenSailData.YardShiftEntity == null)
			{
				return;
			}
			float z = this.SailYawRotationEntity.GetFrame().rotation.GetEulerAngles().z;
			if (z > this._lateenRollChangeDegreeLimit)
			{
				float num = (z > 0.01f) ? 1f : -1f;
				float num2 = this._lateenRollDegrees * 0.017453292f;
				float num3 = num * num2;
				MatrixFrame frame = this._lateenSailData.RollRotationEntity.GetFrame();
				frame.rotation = Mat3.Identity;
				Vec3 vec = new Vec3(0f, num3, 0f, -1f);
				frame.rotation.ApplyEulerAngles(ref vec);
				this._lateenSailData.RollRotationEntity.SetFrame(ref frame, true);
				MatrixFrame frame2 = this._lateenSailData.YardShiftEntity.GetFrame();
				frame2.origin.x = num * this._lateenYardShift;
				this._lateenSailData.YardShiftEntity.SetFrame(ref frame2, true);
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00057437 File Offset: 0x00055637
		private void UpdatePreviousYardFrame()
		{
			this._previousYawEntityFrame = this.SailYawRotationEntity.GetLocalFrame();
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0005744C File Offset: 0x0005564C
		private void TickFire(float dt)
		{
			this._burningRecord.FireDt = this._burningRecord.FireDt + dt;
			float num = this._burningRecord.FireDt / this._burningAnimationDuration;
			bool burningFinished = true;
			foreach (BurningSystem burningSystem in this._burningRecord.SailFires)
			{
				burningSystem.Tick(dt);
			}
			if (this.SailClothComponent != null)
			{
				float num2 = 0.99f + MathF.Min(num, 1f) * 0.55f;
				if (this.SailEnabled)
				{
					if (this._burningSailMesh != null)
					{
						this._burningSailMesh.SetVectorArgument(num2, 0f, 0f, 0f);
					}
				}
				else
				{
					this._foldedStaticSailMesh.SetVectorArgument(num2, 0f, 0f, 0f);
				}
				if (num2 < 1.52f)
				{
					burningFinished = false;
				}
			}
			if (this._topLateenFireMaterial != null && this._currentSailLevelUsed == 3 && this._sailType == SailVisual.SailType.SquareSail)
			{
				float num3 = 0.99f + num * 1.01f;
				foreach (WeakGameEntity weakGameEntity in this._topLateenSails)
				{
					foreach (Mesh mesh in weakGameEntity.GetAllMeshesWithTag("faction_color"))
					{
						mesh.SetVectorArgument(num3, 0f, 0f, 0f);
					}
				}
				foreach (WeakGameEntity weakGameEntity2 in this._topLateenFoldedSails)
				{
					weakGameEntity2.SetDoNotCheckVisibility(true);
					foreach (Mesh mesh2 in weakGameEntity2.GetAllMeshesWithTag("faction_color"))
					{
						mesh2.SetVectorArgument(num3, 0f, 0f, 0f);
					}
				}
			}
			foreach (BurningSystem burningSystem2 in this._burningRecord.SailFires)
			{
				MBReadOnlyList<BurningNode> burningNodes = burningSystem2.BurningNodes;
				int num4 = (int)((num - 0.2f) * (float)burningNodes.Count);
				int num5 = 0;
				while (num5 < num4 && num5 < burningNodes.Count)
				{
					burningNodes[num5].CurrentFireProgress = 0f;
					num5++;
				}
			}
			if (this._burningRecord.MastFire != null)
			{
				this._burningRecord.MastFire.Tick(dt);
				float flameProgress = this._burningRecord.MastFire.GetFlameProgress();
				Color color = Color.Lerp(this._burningRecord.InitialYardMastColor, this._burningRecord.InitialYardMastColor * 0.75f, flameProgress);
				color.Alpha = 1f;
				this._mastEntity.SetFactorColor(color.ToUnsignedInteger());
				float num6 = this._burningAnimationDuration * 9f;
				float num7 = this._burningRecord.FireDt / num6;
				float num8 = MathF.Clamp(1f - (num7 - 0.75f) * 4f, 0f, 1f);
				this._burningRecord.MastFire.SetExternalFlameMultiplier(num8);
				if (num8 > 0f)
				{
					this._burningRecord.MastFire.CheckWater();
					burningFinished = false;
				}
			}
			if (this._burningRecord.FireDt > this._burningAnimationDuration * 0.5f)
			{
				if (this._burningRecord.YardFireStartDt == 0f)
				{
					this._burningRecord.YardFireStartDt = this._burningRecord.FireDt;
				}
				float num9 = 0f;
				if (this._burningRecord.YardRightFire != null)
				{
					this._burningRecord.YardRightFire.Tick(dt);
					num9 = Math.Max(num9, this._burningRecord.YardRightFire.GetFlameProgress());
					float num10 = this._burningAnimationDuration * 9f;
					float num11 = (this._burningRecord.FireDt - this._burningRecord.YardFireStartDt) / num10;
					float num12 = MathF.Clamp(1f - (num11 - 0.75f) * 4f, 0f, 1f);
					this._burningRecord.YardRightFire.SetExternalFlameMultiplier(num12);
					if (num12 > 0f)
					{
						this._burningRecord.YardRightFire.CheckWater();
						burningFinished = false;
					}
				}
				if (this._burningRecord.YardLeftFire != null)
				{
					this._burningRecord.YardLeftFire.Tick(dt);
					num9 = Math.Max(num9, this._burningRecord.YardLeftFire.GetFlameProgress());
					float num13 = this._burningAnimationDuration * 9f;
					float num14 = (this._burningRecord.FireDt - this._burningRecord.YardFireStartDt) / num13;
					float num15 = MathF.Clamp(1f - (num14 - 0.75f) * 4f, 0f, 1f);
					this._burningRecord.YardLeftFire.SetExternalFlameMultiplier(num15);
					if (num15 > 0f)
					{
						this._burningRecord.YardLeftFire.CheckWater();
						burningFinished = false;
					}
				}
				foreach (BurningSystem burningSystem3 in this._burningRecord.StaticRopeFires)
				{
					burningSystem3.Tick(dt);
					if (burningSystem3.BurnedRope != null)
					{
						float num16 = (this._burningRecord.FireDt - this._burningRecord.YardFireStartDt) / burningSystem3.GetBurningAnimationDuration();
						float num17 = 1f - (num16 - 0.4f);
						burningSystem3.BurnedRope.SetAlpha(MathF.Max(num17, 0.01f));
						burningSystem3.SetExternalFlameMultiplier(num17);
						if (num17 > 0f)
						{
							burningFinished = false;
							burningSystem3.CheckWater();
						}
					}
				}
				if (this._yardMesh != null)
				{
					Color color2 = Color.Lerp(this._burningRecord.InitialYardMastColor, this._burningRecord.InitialYardMastColor * 0.75f, num9);
					color2.Alpha = 1f;
					this._yardMesh.Color = color2.ToUnsignedInteger();
				}
			}
			if (this._burningRecord.FireDt > this._burningAnimationDuration * 0.25f)
			{
				foreach (BurningSystem burningSystem4 in this._burningRecord.RotatorFires)
				{
					burningSystem4.Tick(dt);
					if (burningSystem4.BurnedPulley != null)
					{
						float num18 = this._burningRecord.FireDt / burningSystem4.GetBurningAnimationDuration();
						float num19 = 1f - (num18 - 0.4f);
						burningSystem4.BurnedPulley.SetAlpha(MathF.Max(num19, 0.01f));
						burningSystem4.SetExternalFlameMultiplier(num19);
						if (num19 > 0f)
						{
							burningSystem4.CheckWater();
							burningFinished = false;
						}
					}
				}
			}
			foreach (BurningSystem burningSystem5 in this._burningRecord.FoldFires)
			{
				burningSystem5.Tick(dt);
				if (burningSystem5.BurnedPulley != null)
				{
					float num20 = this._burningRecord.FireDt / burningSystem5.GetBurningAnimationDuration();
					float num21 = 1f - (num20 - 0.4f);
					burningSystem5.BurnedPulley.SetAlpha(MathF.Max(num21, 0.01f));
					burningSystem5.SetExternalFlameMultiplier(num21);
					if (num21 > 0f)
					{
						burningSystem5.CheckWater();
						burningFinished = false;
					}
				}
			}
			foreach (BurningSystem burningSystem6 in this._burningRecord.StabilizerFires)
			{
				burningSystem6.Tick(dt);
				if (burningSystem6.BurnedRope != null)
				{
					float num22 = this._burningRecord.FireDt / burningSystem6.GetBurningAnimationDuration();
					float num23 = 1f - (num22 - 0.4f);
					burningSystem6.BurnedRope.SetAlpha(MathF.Max(num23, 0.01f));
					burningSystem6.SetExternalFlameMultiplier(num23);
					if (num23 > 0f)
					{
						burningSystem6.CheckWater();
						burningFinished = false;
					}
				}
			}
			this._burningRecord.BurningFinished = burningFinished;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00057D0C File Offset: 0x00055F0C
		private void PositionSailFireParticles()
		{
			Vec3 vec = Vec3.Zero;
			Vec3 vec2 = Vec3.Zero;
			Vec3 vec3 = Vec3.Zero;
			Vec3 vec4 = Vec3.Zero;
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.BoneIndex != -1)
				{
					if (freeBoneRecord.BoneType == SailVisual.FreeBoneType.Left)
					{
						vec = freeBoneRecord.CurrentLocalFrame.origin;
						vec3 = freeBoneRecord.InitialLocalFrame.origin;
					}
					else if (freeBoneRecord.BoneType == SailVisual.FreeBoneType.Right)
					{
						vec2 = freeBoneRecord.CurrentLocalFrame.origin;
						vec4 = freeBoneRecord.InitialLocalFrame.origin;
					}
				}
			}
			MatrixFrame globalFrame = this.SailSkeletonEntity.GetGlobalFrame();
			Vec3 vec5;
			vec5..ctor(-this._burningRecord.SailLengthX * 0.5f, 0f, this._burningRecord.SailLengthZ * 0.5f, -1f);
			Vec3 vec6 = new Vec3(this._burningRecord.SailLengthX * 0.5f, 0f, this._burningRecord.SailLengthZ * 0.5f, -1f);
			Vec3 vec7 = vec5 - vec3;
			Vec3 vec8 = vec6 - vec5;
			Vec3 vec9 = vec - vec3;
			Vec3 vec10 = vec2 - vec4;
			float num = 1f / (float)this._burningRecord.SailFires.Count;
			float num2 = 3.45f;
			float num3 = 0.62f;
			foreach (BurningSystem burningSystem in this._burningRecord.SailFires)
			{
				foreach (BurningNode burningNode in burningSystem.BurningNodes)
				{
					Vec3 vec11 = vec3;
					Vec2 sailStripLocation = burningNode.SailStripLocation;
					vec11 += vec8 * sailStripLocation.x;
					vec11 += vec7 * sailStripLocation.y;
					sailStripLocation.y = 1f - sailStripLocation.y;
					Vec3 vec12 = Vec3.Lerp(vec9, vec10, sailStripLocation.x);
					Vec3 vec13 = Vec3.Zero;
					if (sailStripLocation.y > num3)
					{
						float num4 = 1f - (sailStripLocation.y - num3) / MathF.Max(1f - num3, 0.01f);
						vec13 += vec12 * (1f + num2 * num4);
					}
					else
					{
						float num5 = sailStripLocation.y / MathF.Max(num3, 0.01f);
						vec13 += vec12 * num2 * num5;
					}
					if (sailStripLocation.x > 0.5f)
					{
						float num6 = 1f - (sailStripLocation.x - 0.5f) / 0.5f;
						vec13 += vec12 * 1.83f * num6;
					}
					else
					{
						float num7 = sailStripLocation.x / 0.5f;
						vec13 += vec12 * 1.83f * num7;
					}
					vec11 += vec13;
					MatrixFrame globalFrame2 = burningNode.GameEntity.GetGlobalFrame();
					globalFrame2.origin = globalFrame.TransformToParent(ref vec11);
					burningNode.GameEntity.SetGlobalFrame(ref globalFrame2, true);
				}
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x000580C0 File Offset: 0x000562C0
		private void PlaceTopFlag(float dx)
		{
			if (this._topFlagRope.RopeSegment != null && this.SailTopBannerEntity != null)
			{
				Vec3 origin = this._topFlagRope.RopeEntity.GetGlobalFrame().origin;
				Vec3 origin2 = this._topFlagRope.TargetEntity.GetGlobalFrame().origin;
				Vec3 vec = RopeSegment.CalculateAutoCurvePosition(origin, origin2, this._topFlagRope.RopeSegment.CurrentRopeLength, dx);
				MatrixFrame localFrame = this.SailTopBannerEntity.GetLocalFrame();
				Vec3 vec2 = this.SailTopBannerEntity.Parent.GetGlobalFrame().TransformToLocalNonOrthogonal(ref vec);
				localFrame.origin.z = vec2.z;
				this.SailTopBannerEntity.SetLocalFrame(ref localFrame, false);
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0005817C File Offset: 0x0005637C
		private void TickFlagCaptureAnimation(float dt)
		{
			this._captureTheFlagAnimation.DtTillStart += dt;
			if (this._captureTheFlagAnimation.DtTillStart < 4f)
			{
				float num = MathF.Clamp(this._captureTheFlagAnimation.DtTillStart / 4f, 0f, 1f);
				float dx = MathF.Lerp(this._topFlagRopePosition, this._captureTheFlagBottomPosition, num, 1E-05f);
				this.PlaceTopFlag(dx);
				this._captureTheFlagAnimation.BannerWindFactor = 0.15f;
				if (base.GameEntity.IsInEditorScene())
				{
					Vec3 vec = new Vec3(base.Scene.GetGlobalWindVelocity() * 0.15f, 0f, -1f) / Scene.MaximumWindSpeed;
					this.SailTopBannerClothComponent.SetForcedWind(vec, false);
					return;
				}
			}
			else if (this._captureTheFlagAnimation.DtTillStart < 5f)
			{
				if (this.SailTopBannerClothComponent != null && !this._captureTheFlagAnimation.MaterialSet)
				{
					Mesh meshAtIndex = this.SailTopBannerClothComponent.GetFirstMetaMesh().GetMeshAtIndex(0);
					Material material = meshAtIndex.GetMaterial();
					material = material.CreateCopy();
					material.SetTexture(1, this._captureTheFlagAnimation.NewBannerTexture);
					meshAtIndex.SetMaterial(material);
					this._captureTheFlagAnimation.MaterialSet = true;
				}
				this._captureTheFlagAnimation.BannerWindFactor = 0.15f;
				if (base.GameEntity.IsInEditorScene())
				{
					Vec3 vec2 = new Vec3(base.Scene.GetGlobalWindVelocity() * 0.15f, 0f, -1f) / Scene.MaximumWindSpeed;
					this.SailTopBannerClothComponent.SetForcedWind(vec2, false);
					return;
				}
			}
			else if (this._captureTheFlagAnimation.DtTillStart < 9f)
			{
				float num2 = MathF.Clamp((this._captureTheFlagAnimation.DtTillStart - 5f) / 4f, 0f, 1f);
				float dx2 = MathF.Lerp(this._captureTheFlagBottomPosition, this._topFlagRopePosition, num2, 1E-05f);
				this.PlaceTopFlag(dx2);
				float num3 = MathF.Clamp((num2 - 0.8f) / 0.2f, 0.15f, 1f);
				this._captureTheFlagAnimation.BannerWindFactor = num3;
				if (base.GameEntity.IsInEditorScene())
				{
					Vec3 vec3 = new Vec3(base.Scene.GetGlobalWindVelocity() * num3, 0f, -1f) / Scene.MaximumWindSpeed;
					this.SailTopBannerClothComponent.SetForcedWind(vec3, false);
					return;
				}
			}
			else
			{
				this._captureTheFlagAnimation.AnimationInProgress = false;
				this._captureTheFlagAnimation.BannerWindFactor = 1f;
				this.SailTopBannerClothComponent.DisableForcedWind();
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00058429 File Offset: 0x00056629
		public bool IsBurningFinished()
		{
			return this._burningRecord.BurningFinished;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00058436 File Offset: 0x00056636
		public bool IsBurning()
		{
			return this._isBurning;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00058440 File Offset: 0x00056640
		public void StartFire()
		{
			if (this._isBurning)
			{
				foreach (BurningSystem burningSystem in this._burningRecord.SailFires)
				{
					burningSystem.Remove();
				}
				if (this._burningRecord.YardLeftFire != null)
				{
					this._burningRecord.YardLeftFire.Remove();
				}
				if (this._burningRecord.YardRightFire != null)
				{
					this._burningRecord.YardRightFire.Remove();
				}
				if (this._burningRecord.MastFire != null)
				{
					this._burningRecord.MastFire.Remove();
				}
				foreach (BurningSystem burningSystem2 in this._burningRecord.RotatorFires)
				{
					burningSystem2.Remove();
				}
				foreach (BurningSystem burningSystem3 in this._burningRecord.StabilizerFires)
				{
					burningSystem3.Remove();
				}
				foreach (BurningSystem burningSystem4 in this._burningRecord.FoldFires)
				{
					burningSystem4.Remove();
				}
				foreach (BurningSystem burningSystem5 in this._burningRecord.StaticRopeFires)
				{
					burningSystem5.Remove();
				}
			}
			this._isBurning = true;
			this._burningRecord = new SailVisual.BurningRecord(true);
			Scene scene = base.GameEntity.Scene;
			bool flag = false;
			if (this.SailSkeletonEntity != null && this._sailSkeleton != null && flag)
			{
				MatrixFrame globalFrame = this.SailSkeletonEntity.GetGlobalFrame();
				Mesh mesh = null;
				using (IEnumerator<Mesh> enumerator2 = this._sailSkeleton.GetAllMeshes().GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						mesh = enumerator2.Current;
					}
				}
				if (mesh != null)
				{
					int num = 6;
					Vec3 boundingBoxMax = mesh.GetBoundingBoxMax();
					Vec3 boundingBoxMin = mesh.GetBoundingBoxMin();
					Vec3 vec = boundingBoxMax - boundingBoxMin;
					float num2 = 1f / (float)num;
					float num3 = 1f / (float)num;
					this._burningRecord.SailLengthX = vec.x;
					this._burningRecord.SailLengthZ = vec.z;
					string text = "burning_node";
					float num4 = this._burningAnimationDuration / (float)num;
					for (int i = 0; i < num; i++)
					{
						GameEntity gameEntity = GameEntity.CreateEmpty(scene, true, true, true);
						gameEntity.Name = string.Format("sail_strip_root_{0}", i);
						this.SailSkeletonEntity.AddChild(gameEntity, false);
						BurningSystem burningSystem6 = new BurningSystem(gameEntity, 1f / num4);
						for (int j = 0; j < num; j++)
						{
							Vec2 zero = Vec2.Zero;
							zero.x = ((float)i + 0.1f + MBRandom.RandomFloat * 0.8f) * num2;
							zero.y = ((float)j + 0.1f + MBRandom.RandomFloat * 0.8f) * num3;
							float x = zero.x * vec.x + boundingBoxMin.x;
							float z = zero.y * -vec.z + boundingBoxMax.z;
							GameEntity gameEntity2 = GameEntity.Instantiate(base.GameEntity.Scene, text, true, true, "");
							gameEntity2.EntityFlags |= 131072;
							gameEntity.AddChild(gameEntity2, false);
							MatrixFrame matrixFrame = MatrixFrame.Identity;
							matrixFrame.origin.x = x;
							matrixFrame.origin.z = z;
							matrixFrame = globalFrame.TransformToParent(ref matrixFrame);
							gameEntity2.SetGlobalFrame(ref matrixFrame, true);
							gameEntity2.UpdateTriadFrameForEditor();
							BurningNode firstScriptOfType = gameEntity2.GetFirstScriptOfType<BurningNode>();
							if (firstScriptOfType != null)
							{
								firstScriptOfType.SetSailStripLocation(zero);
								burningSystem6.AddNewNode(firstScriptOfType);
								if (MBRandom.RandomFloat > 0.82f)
								{
									firstScriptOfType.EnableSparks();
								}
							}
						}
						this._burningRecord.SailFires.Add(burningSystem6);
					}
				}
			}
			if (this._mastEntity != null)
			{
				MatrixFrame globalFrame2 = this._mastEntity.GetGlobalFrame();
				Mesh firstMesh = this._mastEntity.GetFirstMesh();
				if (firstMesh != null)
				{
					GameEntity gameEntity3 = GameEntity.CreateEmpty(scene, true, true, true);
					gameEntity3.Name = "mastFireRoot";
					this._mastEntity.AddChild(gameEntity3, false);
					float num5 = this._burningAnimationDuration * 0.25f;
					this._burningRecord.InitialYardMastColor = Color.FromUint(firstMesh.Color);
					this._burningRecord.InitialYardMastColor.Alpha = 1f;
					Vec3 boundingBoxMin2 = firstMesh.GetBoundingBoxMin();
					Vec3 boundingBoxMax2 = firstMesh.GetBoundingBoxMax();
					Vec3 vec2;
					vec2..ctor(0f, 0f, boundingBoxMax2.z, -1f);
					Vec3 vec3;
					vec3..ctor(0f, 0f, boundingBoxMin2.z, -1f);
					float num6 = vec3.z + 4.35f;
					WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("body_mesh");
					if (firstChildEntityWithTagRecursive != null)
					{
						Vec3 vec4 = globalFrame2.TransformToParent(ref vec2);
						Vec3 vec5 = globalFrame2.TransformToParent(ref vec3);
						Vec3 vec6 = vec4 - vec5;
						float num7 = vec6.Normalize();
						float num8 = -1f;
						if (firstChildEntityWithTagRecursive.RayHitEntity(vec2, vec6, num7, ref num8))
						{
							Vec3 vec7 = vec2 + vec6 * num8;
							vec3 = globalFrame2.TransformToLocalNonOrthogonal(ref vec7);
							num6 = vec3.z + 3f;
						}
					}
					float num9 = (vec3 - vec2).Normalize();
					float num10 = 2f;
					int num11 = (int)(num9 / num10);
					num11 = MathF.Max(0, num11 - 2);
					float num12 = num5 / (float)num11;
					this._burningRecord.MastFire = new BurningSystem(gameEntity3, 1f / num12);
					string text2 = "burning_node_yard";
					for (int k = 0; k < num11; k++)
					{
						GameEntity gameEntity4 = GameEntity.Instantiate(base.GameEntity.Scene, text2, true, true, "");
						if (!(gameEntity4 == null))
						{
							gameEntity3.AddChild(gameEntity4, false);
							BurningNode firstScriptOfType2 = gameEntity4.GetFirstScriptOfType<BurningNode>();
							if (firstScriptOfType2 != null)
							{
								this._burningRecord.MastFire.AddNewNode(firstScriptOfType2);
							}
							if (MBRandom.RandomFloat > 0.82f)
							{
								firstScriptOfType2.EnableSparks();
							}
							MatrixFrame identity = MatrixFrame.Identity;
							identity.origin.z = num6 + (float)k * num10;
							identity.rotation.RotateAboutForward(1.5707964f);
							gameEntity4.SetFrame(ref identity, true);
						}
					}
				}
			}
			if (this._yardMesh != null)
			{
				this._mastEntity.GetGlobalFrame();
				Vec3 boundingBoxMin3 = this._yardMesh.GetBoundingBoxMin();
				Vec3 boundingBoxMax3 = this._yardMesh.GetBoundingBoxMax();
				Vec3 vec8 = (boundingBoxMin3 + boundingBoxMax3) * 0.5f;
				string text3 = "burning_node_yard";
				GameEntity gameEntity5 = GameEntity.CreateEmpty(scene, true, true, true);
				gameEntity5.Name = "mastFireRootLeft";
				if (this._sailType == SailVisual.SailType.LateenSail)
				{
					this._lateenSailData.RollRotationEntity.AddChild(gameEntity5, false);
				}
				else
				{
					this._yardEntity.AddChild(gameEntity5, false);
				}
				float num13 = 2f;
				int num14 = (int)((vec8.x - boundingBoxMin3.x) / num13);
				float num15 = this._burningAnimationDuration * 0.25f / (float)num14;
				this._burningRecord.YardLeftFire = new BurningSystem(gameEntity5, 1f / num15);
				float y = vec8.y;
				for (int l = 0; l < num14; l++)
				{
					GameEntity gameEntity6 = GameEntity.Instantiate(base.GameEntity.Scene, text3, true, true, "");
					if (!(gameEntity6 == null))
					{
						gameEntity5.AddChild(gameEntity6, false);
						BurningNode firstScriptOfType3 = gameEntity6.GetFirstScriptOfType<BurningNode>();
						if (firstScriptOfType3 != null)
						{
							this._burningRecord.YardLeftFire.AddNewNode(firstScriptOfType3);
						}
						if (MBRandom.RandomFloat > 0.62f)
						{
							firstScriptOfType3.EnableSparks();
						}
						MatrixFrame identity2 = MatrixFrame.Identity;
						identity2.origin.x = y - (float)l * num13;
						gameEntity6.SetFrame(ref identity2, true);
					}
				}
				GameEntity gameEntity7 = GameEntity.CreateEmpty(scene, true, true, true);
				gameEntity7.Name = "mastFireRootRight";
				if (this._sailType == SailVisual.SailType.LateenSail)
				{
					this._lateenSailData.RollRotationEntity.AddChild(gameEntity7, false);
				}
				else
				{
					this._yardEntity.AddChild(gameEntity7, false);
				}
				float num16 = 2f;
				int num17 = (int)((boundingBoxMax3.x - vec8.x) / num16);
				float num18 = this._burningAnimationDuration * 0.25f / (float)num17;
				this._burningRecord.YardRightFire = new BurningSystem(gameEntity7, 1f / num18);
				float y2 = vec8.y;
				for (int m = 0; m < num17; m++)
				{
					GameEntity gameEntity8 = GameEntity.Instantiate(base.GameEntity.Scene, text3, true, true, "");
					if (!(gameEntity8 == null))
					{
						gameEntity7.AddChild(gameEntity8, false);
						BurningNode firstScriptOfType4 = gameEntity8.GetFirstScriptOfType<BurningNode>();
						if (firstScriptOfType4 != null)
						{
							this._burningRecord.YardRightFire.AddNewNode(firstScriptOfType4);
						}
						if (MBRandom.RandomFloat > 0.62f)
						{
							firstScriptOfType4.EnableSparks();
						}
						MatrixFrame identity3 = MatrixFrame.Identity;
						identity3.origin.x = y2 + (float)m * num16;
						gameEntity8.SetFrame(ref identity3, true);
					}
				}
			}
			this._burningRecord.RotatorFires = new List<BurningSystem>();
			foreach (SailVisual.FreeBoneRecord freeBoneRecord in this._freeBones)
			{
				if (freeBoneRecord.RotatorPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache in freeBoneRecord.RotatorPulleys)
					{
						BurningSystem burningSystem7 = new BurningSystem(null, 2.7f, pulleyDataCache.PulleySystem);
						this._burningRecord.RotatorFires.Add(burningSystem7);
						pulleyDataCache.PulleySystem.FillBurningRecord(burningSystem7);
						float num19 = this._burningAnimationDuration * 0.5f / (float)burningSystem7.BurningNodes.Count;
						burningSystem7.SpreadRate = 1f / num19;
					}
				}
				if (freeBoneRecord.StabilityPulleys != null)
				{
					foreach (SailVisual.PulleyDataCache pulleyDataCache2 in freeBoneRecord.StabilityPulleys)
					{
						BurningSystem burningSystem8 = new BurningSystem(null, 2.7f, pulleyDataCache2.PulleySystem);
						this._burningRecord.StabilizerFires.Add(burningSystem8);
						pulleyDataCache2.PulleySystem.FillBurningRecord(burningSystem8);
						float num20 = this._burningAnimationDuration * 0.5f / (float)burningSystem8.BurningNodes.Count;
						burningSystem8.SpreadRate = 1f / num20;
					}
				}
				if (freeBoneRecord.FoldSailPulley.PulleySystem != null)
				{
					BurningSystem burningSystem9 = new BurningSystem(null, 4.7f, freeBoneRecord.FoldSailPulley.PulleySystem);
					this._burningRecord.FoldFires.Add(burningSystem9);
					freeBoneRecord.FoldSailPulley.PulleySystem.FillBurningRecord(burningSystem9);
					float num21 = this._burningAnimationDuration * 0.5f / (float)burningSystem9.BurningNodes.Count;
					burningSystem9.SpreadRate = 1f / num21;
				}
				if (freeBoneRecord.StabilityRopes != null)
				{
					float nodeLength = 2f;
					string prefabName = "burning_node_rope";
					foreach (SailVisual.SimpleRopeRecord simpleRopeRecord in freeBoneRecord.StabilityRopes)
					{
						BurningSystem burningSystem10 = new BurningSystem(null, 1.2f, simpleRopeRecord.RopeSegment);
						simpleRopeRecord.RopeSegment.FillBurningRecordForSegment(burningSystem10, prefabName, nodeLength, true);
						simpleRopeRecord.RopeSegment.BurnedClipReverseMode = true;
						if (burningSystem10.BurningNodes.Count > 0)
						{
							this._burningRecord.StabilizerFires.Add(burningSystem10);
							float num22 = this._burningAnimationDuration * 0.5f / (float)burningSystem10.BurningNodes.Count;
							burningSystem10.SpreadRate = 1f / num22;
						}
					}
				}
			}
			float nodeLength2 = 2f;
			string prefabName2 = "burning_node_rope";
			foreach (SailVisual.SimpleRopeRecord simpleRopeRecord2 in this._simpleRopes)
			{
				if (MBRandom.RandomFloat >= 0.3f)
				{
					BurningSystem burningSystem11 = new BurningSystem(null, 1.4f, simpleRopeRecord2.RopeSegment);
					simpleRopeRecord2.RopeSegment.FillBurningRecordForSegment(burningSystem11, prefabName2, nodeLength2, false);
					if (burningSystem11.BurningNodes.Count > 0)
					{
						this._burningRecord.StaticRopeFires.Add(burningSystem11);
						float num23 = this._burningAnimationDuration * 0.5f / (float)burningSystem11.BurningNodes.Count;
						burningSystem11.SpreadRate = 1f / num23;
					}
				}
			}
			if (this.SailEnabled)
			{
				if (this._burningSailEntity != null)
				{
					this._burningSailEntity.SetVisibilityExcludeParents(true);
					this.SailSkeletonEntity.SetVisibilityExcludeParents(false);
				}
			}
			else if (this._burningSailMesh != null)
			{
				this._foldedStaticSailMesh.SetMaterial(this._burningSailMesh.GetMaterial());
				foreach (Mesh mesh2 in this._foldedStaticSailEntity.GetAllMeshesWithTag("static_ropes"))
				{
					mesh2.SetVisibilityMask(0);
				}
			}
			if (this._topLateenFireMaterial != null && this._currentSailLevelUsed == 3 && this._sailType == SailVisual.SailType.SquareSail)
			{
				foreach (WeakGameEntity weakGameEntity in this._topLateenSails)
				{
					weakGameEntity.SetDoNotCheckVisibility(true);
					foreach (Mesh mesh3 in weakGameEntity.GetAllMeshesWithTag("faction_color"))
					{
						mesh3.SetMaterial(this._topLateenFireMaterial);
					}
				}
				foreach (WeakGameEntity weakGameEntity2 in this._topLateenFoldedSails)
				{
					weakGameEntity2.SetDoNotCheckVisibility(true);
					foreach (Mesh mesh4 in weakGameEntity2.GetAllMeshesWithTag("faction_color"))
					{
						mesh4.SetMaterial(this._topLateenFireMaterial);
					}
				}
			}
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00059470 File Offset: 0x00057670
		private void ComputeMastClipPlane()
		{
			WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("body_mesh");
			if (firstChildEntityWithTagRecursive != null && this._mastEntity != null)
			{
				float num = 30f;
				MatrixFrame globalFrame = this._mastEntity.GetGlobalFrame();
				Vec3 u = globalFrame.rotation.u;
				Vec3 vec = globalFrame.origin - num * u;
				float num2 = -1f;
				if (firstChildEntityWithTagRecursive.RayHitEntity(vec, u, num * 2f, ref num2))
				{
					this._mastClipDistanceFromOrigin = num - num2;
				}
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00059508 File Offset: 0x00057708
		private void UpdateMastClipPlane()
		{
			if (this._mastEntity != null)
			{
				MatrixFrame globalFrame = this._mastEntity.GetGlobalFrame();
				Vec3 vec = globalFrame.origin - globalFrame.rotation.u * this._mastClipDistanceFromOrigin;
				this._mastEntity.SetCustomClipPlane(vec, globalFrame.rotation.u, false);
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0005956C File Offset: 0x0005776C
		public void GetDimensions(in MatrixFrame shipFrame, bool isLateen, out float width, out float height, out Vec3 center)
		{
			MatrixFrame globalFrame = this.SailSkeletonEntity.GetGlobalFrame();
			Vec3 scaleVector = globalFrame.rotation.GetScaleVector();
			BoundingBox boundingBox = this.SailClothComponent.GetFirstMetaMesh().GetBoundingBox();
			Vec3 vec = boundingBox.max - boundingBox.min;
			width = vec.x * scaleVector.x;
			height = vec.z * scaleVector.z;
			if (isLateen)
			{
				height = MathF.Sqrt(width * width + height * height) * 0.88f;
			}
			MatrixFrame matrixFrame = shipFrame;
			center = matrixFrame.TransformToLocalNonOrthogonal(ref globalFrame).TransformToParent(ref boundingBox.center);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0005961C File Offset: 0x0005781C
		public void SetBallistaRopeVisibility(bool value)
		{
			if (value)
			{
				this._ballistaRopeEnableFrameCounter = 2;
				return;
			}
			foreach (WeakGameEntity weakGameEntity in this._ballistaVisibilityRopes)
			{
				weakGameEntity.SetVisibilityExcludeParents(value);
			}
			this._ballistaRopeEnableFrameCounter = 0;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00059684 File Offset: 0x00057884
		public void StartFlagCaptureAnimation(Texture newTexture)
		{
			if (this.SailTopBannerClothComponent != null && this.SailTopBannerClothComponent.GetFirstMetaMesh().GetMeshAtIndex(0).GetMaterial().GetTexture(1) != newTexture)
			{
				this._captureTheFlagAnimation.AnimationInProgress = true;
				this._captureTheFlagAnimation.NewBannerTexture = newTexture;
				this._captureTheFlagAnimation.DtTillStart = 0f;
				this._captureTheFlagAnimation.MaterialSet = false;
			}
		}

		// Token: 0x040006A5 RID: 1701
		private const string SailMeshEntityTag = "sail_mesh_entity";

		// Token: 0x040006A6 RID: 1702
		private const string StaticFoldedSailMeshEntityTag = "folded_static_entity";

		// Token: 0x040006A7 RID: 1703
		private const string SailTopBannerTag = "bd_banner_b";

		// Token: 0x040006A8 RID: 1704
		private const string FreeBoneTag = "free_bone";

		// Token: 0x040006A9 RID: 1705
		private const string RollRotationEntityTag = "roll_rotation_entity";

		// Token: 0x040006AA RID: 1706
		private const string YawRotationEntityTag = "yaw_rotation_entity";

		// Token: 0x040006AB RID: 1707
		private const string YardShiftEntityTag = "yard_shift";

		// Token: 0x040006AC RID: 1708
		private const string SailYardEntityTag = "sail_yard";

		// Token: 0x040006AD RID: 1709
		private const string PulleySystemsParentTag = "pulley_systems_parent";

		// Token: 0x040006AE RID: 1710
		private const string FoldPulleysParentTag = "sail_fold_pulleys";

		// Token: 0x040006AF RID: 1711
		private const string RotatePulleysParentTag = "sail_rotate_pulleys";

		// Token: 0x040006B0 RID: 1712
		private const string StabilityRopesParentTag = "stability_ropes_parent";

		// Token: 0x040006B1 RID: 1713
		private const string StaticRopesParentTag = "static_ropes_parent";

		// Token: 0x040006B2 RID: 1714
		private const string MastEntityTag = "mast_entity";

		// Token: 0x040006B3 RID: 1715
		private const string SimpleRopeTag = "simple_rope";

		// Token: 0x040006B4 RID: 1716
		private const string SimpleRopeStartTag = "simple_rope_start";

		// Token: 0x040006B5 RID: 1717
		private const string SimpleRopeEndTag = "simple_rope_end";

		// Token: 0x040006B6 RID: 1718
		private const string AttachedToYardTag = "attached_to_yard";

		// Token: 0x040006B7 RID: 1719
		private const string KnobPointsParentTag = "knob_points_parent";

		// Token: 0x040006B8 RID: 1720
		private const string KnobPointTag = "knot_point";

		// Token: 0x040006B9 RID: 1721
		private const string KnobPointDynamicTag = "dynamic_knob";

		// Token: 0x040006BA RID: 1722
		private const string YardMeshEntity = "yard_mesh";

		// Token: 0x040006BB RID: 1723
		private const string SailMeshBurningEntity = "sail_mesh_free_entity";

		// Token: 0x040006BC RID: 1724
		private const string SquareSailLvl3ShiftEntityTag = "lvl3_shift_entity";

		// Token: 0x040006BD RID: 1725
		private const string SquareSailLvl3Visibilitytag = "lvl3_lateens";

		// Token: 0x040006BE RID: 1726
		private const string SquareSailLvl3MeshHoldertag = "lvl3_lateens_entity";

		// Token: 0x040006BF RID: 1727
		private const string SquareSailLvl3FoldedParentTag = "lvl3_lateens_folded";

		// Token: 0x040006C0 RID: 1728
		private const string BallistaVisibilityRopeTag = "ballista_visibility";

		// Token: 0x040006C1 RID: 1729
		private const string TopFlagRopeTag = "flag_capture_rope";

		// Token: 0x040006C2 RID: 1730
		private static readonly string[] ClothFragmentPrefabs = new string[]
		{
			"cloth_fragment_a",
			"cloth_fragment_b",
			"cloth_fragment_c",
			"cloth_fragment_e",
			"cloth_fragment_g",
			"cloth_fragment_i",
			"cloth_fragment_d",
			"cloth_fragment_h"
		};

		// Token: 0x040006C3 RID: 1731
		private const float InvisibleDistanceSquared = 22500f;

		// Token: 0x040006C4 RID: 1732
		private const float LinearDistanceSquared = 2025f;

		// Token: 0x040006C5 RID: 1733
		private static readonly int SailUnfoldSoundEventId = SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/sail/sail_open");

		// Token: 0x040006C6 RID: 1734
		private static readonly int SailFoldSoundEventId = SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/sail/sail_close");

		// Token: 0x040006C7 RID: 1735
		private static readonly int LateenSailRollSoundEventId = SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/sail/lateen_rotation");

		// Token: 0x040006C8 RID: 1736
		private List<SailVisual.KnobConnectionPoint> _knobConnectionPoints = new List<SailVisual.KnobConnectionPoint>();

		// Token: 0x040006C9 RID: 1737
		[EditableScriptComponentVariable(true, "Fold Sail Duration")]
		private float _foldSailDuration = 3f;

		// Token: 0x040006CA RID: 1738
		[EditableScriptComponentVariable(true, "Folded Sail Transition Duration")]
		private float _foldedSailTransitionDuration = 0.5f;

		// Token: 0x040006CB RID: 1739
		[EditableScriptComponentVariable(true, "Fold Free Bone Reset Duration")]
		private float _foldFreeBoneResetDuration = 1.2f;

		// Token: 0x040006CC RID: 1740
		[EditableScriptComponentVariable(true, "Unfold Sail Duration")]
		private float _unfoldSailDuration = 4f;

		// Token: 0x040006CD RID: 1741
		[EditableScriptComponentVariable(true, "Fold Sail Step Multiplier")]
		private float _foldSailStepMultiplier = 2f;

		// Token: 0x040006CE RID: 1742
		[EditableScriptComponentVariable(true, "Lateen Yard Shift")]
		private float _lateenYardShift;

		// Token: 0x040006CF RID: 1743
		[EditableScriptComponentVariable(true, "Lateen Roll Change Degree Limit")]
		private float _lateenRollChangeDegreeLimit = 20f;

		// Token: 0x040006D0 RID: 1744
		[EditableScriptComponentVariable(true, "Lateen Roll Change Animation Duration")]
		private float _lateenRollChangeAnimationDuration = 3f;

		// Token: 0x040006D1 RID: 1745
		[EditableScriptComponentVariable(true, "Lateen Roll Change Animation Step Multiplier")]
		private float _lateenRollChangeAnimationStepMultiplier = 1f;

		// Token: 0x040006D2 RID: 1746
		[EditableScriptComponentVariable(true, "Lateen Roll Change Yard Shift Start")]
		private float _lateenRollChangeYardShiftStart = 3f;

		// Token: 0x040006D3 RID: 1747
		[EditableScriptComponentVariable(true, "Lateen Roll Change Yard Shift Duration")]
		private float _lateenRollChangeYardShiftDuration = 4f;

		// Token: 0x040006D4 RID: 1748
		[EditableScriptComponentVariable(true, "Lateen Roll Change Yard Shift Acceleration")]
		private float _lateenRollChangeYardShiftAcceleration = 8f;

		// Token: 0x040006D5 RID: 1749
		[EditableScriptComponentVariable(true, "Lateen Roll Degrees")]
		private float _lateenRollDegrees = 45f;

		// Token: 0x040006D6 RID: 1750
		[EditableScriptComponentVariable(true, "Rope Connection Max Distance")]
		private float _ropeConnectionMaxDistance = 7f;

		// Token: 0x040006D7 RID: 1751
		[EditableScriptComponentVariable(true, "Knob Type")]
		private SailVisual.KnobTypeEnum _knobType;

		// Token: 0x040006D8 RID: 1752
		[EditableScriptComponentVariable(true, "Place Knobs")]
		private SimpleButton _placeKnobButton = new SimpleButton();

		// Token: 0x040006D9 RID: 1753
		[EditableScriptComponentVariable(true, "Knob Color")]
		private Color _placeKnobColor = Color.White;

		// Token: 0x040006DA RID: 1754
		[EditableScriptComponentVariable(true, "Start Fire")]
		private SimpleButton _startFireButton = new SimpleButton();

		// Token: 0x040006DB RID: 1755
		[EditableScriptComponentVariable(true, "Place Cloth Fragments")]
		private SimpleButton _placeClothFragments = new SimpleButton();

		// Token: 0x040006DC RID: 1756
		[EditableScriptComponentVariable(true, "Sail Type")]
		private SailVisual.SailType _sailType;

		// Token: 0x040006DD RID: 1757
		[EditableScriptComponentVariable(true, "Burning Animation Duration")]
		private float _burningAnimationDuration = 20f;

		// Token: 0x040006DE RID: 1758
		private SailVisual.LateenSailData _lateenSailData;

		// Token: 0x040006DF RID: 1759
		[EditableScriptComponentVariable(true, "Square Lvl3 Mast Shift")]
		private float _squareLvl3MastShift;

		// Token: 0x040006E0 RID: 1760
		[EditableScriptComponentVariable(true, "Editor Only Level Selection")]
		private SailVisual.LevelForEditor _editorOnlyLevelSelection;

		// Token: 0x040006E1 RID: 1761
		[EditableScriptComponentVariable(true, "Top Lateen Fire Material")]
		private Material _topLateenFireMaterial;

		// Token: 0x040006E2 RID: 1762
		[EditableScriptComponentVariable(true, "Editor Only Ship Health")]
		private float _editorOnlyShipHealth = 1f;

		// Token: 0x040006E3 RID: 1763
		[EditableScriptComponentVariable(true, "Top Flag Rope Position")]
		private float _topFlagRopePosition = 0.8f;

		// Token: 0x040006E4 RID: 1764
		[EditableScriptComponentVariable(true, "Capture Flag Bottom Rope Position")]
		private float _captureTheFlagBottomPosition = 0.25f;

		// Token: 0x040006E5 RID: 1765
		[EditableScriptComponentVariable(true, "Start Capture The Flag Animation")]
		private SimpleButton _startCaptureTheFlagAnimation = new SimpleButton();

		// Token: 0x040006E6 RID: 1766
		private SailVisual.SailFoldProgress _ongoingAnimationData;

		// Token: 0x040006E7 RID: 1767
		private readonly List<SailVisual.FreeBoneRecord> _freeBones = new List<SailVisual.FreeBoneRecord>();

		// Token: 0x040006E8 RID: 1768
		private readonly List<SailVisual.SimpleRopeRecord> _simpleRopes = new List<SailVisual.SimpleRopeRecord>();

		// Token: 0x040006E9 RID: 1769
		private readonly List<SailVisual.SimpleRopeRecord> _mastRopes = new List<SailVisual.SimpleRopeRecord>();

		// Token: 0x040006EA RID: 1770
		private Skeleton _sailSkeleton;

		// Token: 0x040006EB RID: 1771
		private float _totalFoldDuration;

		// Token: 0x040006EC RID: 1772
		private float _totalUnfoldDuration;

		// Token: 0x040006ED RID: 1773
		private float _mastClipDistanceFromOrigin = 100f;

		// Token: 0x040006F2 RID: 1778
		private GameEntity _mastEntity;

		// Token: 0x040006F3 RID: 1779
		private GameEntity _yardEntity;

		// Token: 0x040006F5 RID: 1781
		private Mesh _foldedStaticSailMesh;

		// Token: 0x040006F6 RID: 1782
		private GameEntity _foldedStaticSailEntity;

		// Token: 0x040006F7 RID: 1783
		private GameEntity _knobParent;

		// Token: 0x040006F8 RID: 1784
		private SailVisual.SimpleRopeRecord _topFlagRope;

		// Token: 0x040006F9 RID: 1785
		private GameEntity _burningSailEntity;

		// Token: 0x040006FA RID: 1786
		private Mesh _burningSailMesh;

		// Token: 0x040006FB RID: 1787
		private Vec3 _currentFrameGlobalWind = Vec3.Zero;

		// Token: 0x040006FC RID: 1788
		private Mesh _yardMesh;

		// Token: 0x040006FD RID: 1789
		private MatrixFrame _previousYawEntityFrame = MatrixFrame.Identity;

		// Token: 0x040006FE RID: 1790
		private MatrixFrame _previousSailYardFrame = MatrixFrame.Identity;

		// Token: 0x040006FF RID: 1791
		private float _cumulativeDt;

		// Token: 0x04000700 RID: 1792
		private int _resetClothMeshFrameCounter;

		// Token: 0x04000701 RID: 1793
		private bool _ropesAreInvisibleThisFrame;

		// Token: 0x04000702 RID: 1794
		private bool _ropesWereInvisibleLastFrame;

		// Token: 0x04000703 RID: 1795
		private bool _ropesWereLinearLastFrame;

		// Token: 0x04000704 RID: 1796
		private bool _lodCheckFirstFrame = true;

		// Token: 0x04000705 RID: 1797
		private List<WeakGameEntity> _topLateenSails = new List<WeakGameEntity>();

		// Token: 0x04000706 RID: 1798
		private List<WeakGameEntity> _topLateenFoldedSails = new List<WeakGameEntity>();

		// Token: 0x04000707 RID: 1799
		private List<WeakGameEntity> _ballistaVisibilityRopes = new List<WeakGameEntity>();

		// Token: 0x04000708 RID: 1800
		private int _ballistaRopeEnableFrameCounter;

		// Token: 0x04000709 RID: 1801
		private int _currentSailLevelUsed = -1;

		// Token: 0x0400070A RID: 1802
		private SailVisual.BurningRecord _burningRecord;

		// Token: 0x0400070B RID: 1803
		private bool _isBurning;

		// Token: 0x0400070C RID: 1804
		private float _sailEntityAlpha = 1f;

		// Token: 0x0400070D RID: 1805
		private float _lastMorphAnimKeySet = -1f;

		// Token: 0x0400070E RID: 1806
		private int _remainingFramesForAnimation = 3;

		// Token: 0x04000713 RID: 1811
		private float _foldAnimWindReductionFactor = 1f;

		// Token: 0x04000714 RID: 1812
		private SailVisual.FlagCaptureAnimation _captureTheFlagAnimation;

		// Token: 0x020001F0 RID: 496
		internal struct BurningRecord
		{
			// Token: 0x060018B4 RID: 6324 RVA: 0x000A1868 File Offset: 0x0009FA68
			internal BurningRecord(bool _ = false)
			{
				this.SailFires = new List<BurningSystem>();
				this.MastFire = null;
				this.YardLeftFire = null;
				this.YardRightFire = null;
				this.RotatorFires = new List<BurningSystem>();
				this.StabilizerFires = new List<BurningSystem>();
				this.FoldFires = new List<BurningSystem>();
				this.StaticRopeFires = new List<BurningSystem>();
				this.SailLengthX = 0f;
				this.SailLengthZ = 0f;
				this.FireDt = 0f;
				this.YardFireStartDt = 0f;
				this.RotatorFireStartDt = 0f;
				this.InitialYardMastColor = Color.White;
				this.BurningFinished = false;
			}

			// Token: 0x04000DA7 RID: 3495
			internal List<BurningSystem> SailFires;

			// Token: 0x04000DA8 RID: 3496
			internal BurningSystem MastFire;

			// Token: 0x04000DA9 RID: 3497
			internal float SailLengthZ;

			// Token: 0x04000DAA RID: 3498
			internal BurningSystem YardLeftFire;

			// Token: 0x04000DAB RID: 3499
			internal float FireDt;

			// Token: 0x04000DAC RID: 3500
			internal BurningSystem YardRightFire;

			// Token: 0x04000DAD RID: 3501
			internal float YardFireStartDt;

			// Token: 0x04000DAE RID: 3502
			internal List<BurningSystem> RotatorFires;

			// Token: 0x04000DAF RID: 3503
			internal float RotatorFireStartDt;

			// Token: 0x04000DB0 RID: 3504
			internal Color InitialYardMastColor;

			// Token: 0x04000DB1 RID: 3505
			internal List<BurningSystem> StabilizerFires;

			// Token: 0x04000DB2 RID: 3506
			internal bool BurningFinished;

			// Token: 0x04000DB3 RID: 3507
			internal List<BurningSystem> FoldFires;

			// Token: 0x04000DB4 RID: 3508
			internal List<BurningSystem> StaticRopeFires;

			// Token: 0x04000DB5 RID: 3509
			internal float SailLengthX;
		}

		// Token: 0x020001F1 RID: 497
		internal struct SailFoldProgress
		{
			// Token: 0x04000DB6 RID: 3510
			internal const float FoldUnfoldSoundEventAnimationDxStopThreshold = 0.875f;

			// Token: 0x04000DB7 RID: 3511
			internal float CurrentProgress;

			// Token: 0x04000DB8 RID: 3512
			internal float RealProgress;

			// Token: 0x04000DB9 RID: 3513
			internal bool FoldIsOngoing;

			// Token: 0x04000DBA RID: 3514
			internal bool UnfoldIsOngoing;

			// Token: 0x04000DBB RID: 3515
			internal int NumberOfMorphKeys;

			// Token: 0x04000DBC RID: 3516
			internal Vec3[] LeftVertexPositions;

			// Token: 0x04000DBD RID: 3517
			internal Vec3[] RightVertexPositions;

			// Token: 0x04000DBE RID: 3518
			internal Vec3[] CenterVertexPositions;

			// Token: 0x04000DBF RID: 3519
			internal Vec3 CurrentLeftFreeBonePosition;

			// Token: 0x04000DC0 RID: 3520
			internal Vec3 CurrentRightFreeBonePosition;

			// Token: 0x04000DC1 RID: 3521
			internal Vec3 CurrentCenterFreeBonePosition;

			// Token: 0x04000DC2 RID: 3522
			internal SoundEvent FoldUnfoldSoundEvent;

			// Token: 0x04000DC3 RID: 3523
			internal bool ShouldMakeFoldUnfoldSound;

			// Token: 0x04000DC4 RID: 3524
			internal bool ShouldStopFoldUnfoldSound;
		}

		// Token: 0x020001F2 RID: 498
		internal struct LateenSailData
		{
			// Token: 0x04000DC5 RID: 3525
			internal GameEntity RollRotationEntity;

			// Token: 0x04000DC6 RID: 3526
			internal GameEntity YardShiftEntity;

			// Token: 0x04000DC7 RID: 3527
			internal float LastYawSection;

			// Token: 0x04000DC8 RID: 3528
			internal float RollRotationAnimProgress;

			// Token: 0x04000DC9 RID: 3529
			internal float RollRotationRealDt;

			// Token: 0x04000DCA RID: 3530
			internal bool RollRotationInProgress;

			// Token: 0x04000DCB RID: 3531
			internal float RollRotationInitial;

			// Token: 0x04000DCC RID: 3532
			internal float RollRotationTarget;

			// Token: 0x04000DCD RID: 3533
			internal float YardShiftInitial;

			// Token: 0x04000DCE RID: 3534
			internal float YardShiftTarget;

			// Token: 0x04000DCF RID: 3535
			internal SoundEvent RollAnimationSoundEvent;
		}

		// Token: 0x020001F3 RID: 499
		internal struct PulleyDataCache
		{
			// Token: 0x04000DD0 RID: 3536
			internal GameEntity Entity;

			// Token: 0x04000DD1 RID: 3537
			internal PulleySystem PulleySystem;
		}

		// Token: 0x020001F4 RID: 500
		internal struct SimpleRopeRecord
		{
			// Token: 0x04000DD2 RID: 3538
			internal GameEntity ParentEntity;

			// Token: 0x04000DD3 RID: 3539
			internal GameEntity RopeEntity;

			// Token: 0x04000DD4 RID: 3540
			internal GameEntity TargetEntity;

			// Token: 0x04000DD5 RID: 3541
			internal RopeSegment RopeSegment;

			// Token: 0x04000DD6 RID: 3542
			internal bool StartPointAttachedToYard;

			// Token: 0x04000DD7 RID: 3543
			internal bool EndPointAttachedToYard;

			// Token: 0x04000DD8 RID: 3544
			internal bool IsBigRope;
		}

		// Token: 0x020001F5 RID: 501
		internal struct KnobConnectionPoint
		{
			// Token: 0x060018B5 RID: 6325 RVA: 0x000A190A File Offset: 0x0009FB0A
			internal void UpdateGlobalPosition(Vec3 pos)
			{
				this.GlobalPosition = pos;
			}

			// Token: 0x060018B6 RID: 6326 RVA: 0x000A1913 File Offset: 0x0009FB13
			internal void UpdateRightOfYard(bool value)
			{
				this.RightOfYard = value;
			}

			// Token: 0x04000DD9 RID: 3545
			internal Vec3 ShipLocalPosition;

			// Token: 0x04000DDA RID: 3546
			internal Vec3 GlobalPosition;

			// Token: 0x04000DDB RID: 3547
			internal bool IsFixed;

			// Token: 0x04000DDC RID: 3548
			internal bool RightOfYard;
		}

		// Token: 0x020001F6 RID: 502
		internal class FreeBoneRecord
		{
			// Token: 0x04000DDD RID: 3549
			internal MatrixFrame InitialLocalFrame;

			// Token: 0x04000DDE RID: 3550
			internal MatrixFrame CurrentLocalFrame;

			// Token: 0x04000DDF RID: 3551
			internal Vec3 CurrentFrameWithoutRandomWind;

			// Token: 0x04000DE0 RID: 3552
			internal GameEntity Entity;

			// Token: 0x04000DE1 RID: 3553
			internal SailVisual.PulleyDataCache FoldSailPulley;

			// Token: 0x04000DE2 RID: 3554
			internal List<SailVisual.PulleyDataCache> RotatorPulleys;

			// Token: 0x04000DE3 RID: 3555
			internal List<SailVisual.PulleyDataCache> StabilityPulleys;

			// Token: 0x04000DE4 RID: 3556
			internal List<SailVisual.SimpleRopeRecord> StabilityRopes;

			// Token: 0x04000DE5 RID: 3557
			internal sbyte BoneIndex;

			// Token: 0x04000DE6 RID: 3558
			internal SailVisual.FreeBoneConnectionType ConnectionType;

			// Token: 0x04000DE7 RID: 3559
			internal SailVisual.FreeBoneType BoneType;
		}

		// Token: 0x020001F7 RID: 503
		internal class FlagCaptureAnimation
		{
			// Token: 0x04000DE8 RID: 3560
			internal bool AnimationInProgress;

			// Token: 0x04000DE9 RID: 3561
			internal Texture NewBannerTexture;

			// Token: 0x04000DEA RID: 3562
			internal float DtTillStart;

			// Token: 0x04000DEB RID: 3563
			internal bool MaterialSet;

			// Token: 0x04000DEC RID: 3564
			internal float BannerWindFactor;
		}

		// Token: 0x020001F8 RID: 504
		internal enum FreeBoneConnectionType
		{
			// Token: 0x04000DEE RID: 3566
			All,
			// Token: 0x04000DEF RID: 3567
			Closest,
			// Token: 0x04000DF0 RID: 3568
			ClosestTwo
		}

		// Token: 0x020001F9 RID: 505
		public enum SailType
		{
			// Token: 0x04000DF2 RID: 3570
			SquareSail,
			// Token: 0x04000DF3 RID: 3571
			LateenSail
		}

		// Token: 0x020001FA RID: 506
		internal enum KnobTypeEnum
		{
			// Token: 0x04000DF5 RID: 3573
			Bollard,
			// Token: 0x04000DF6 RID: 3574
			Cleat,
			// Token: 0x04000DF7 RID: 3575
			Belaying
		}

		// Token: 0x020001FB RID: 507
		internal enum FreeBoneType
		{
			// Token: 0x04000DF9 RID: 3577
			Left,
			// Token: 0x04000DFA RID: 3578
			Right,
			// Token: 0x04000DFB RID: 3579
			Center
		}

		// Token: 0x020001FC RID: 508
		internal enum LevelForEditor
		{
			// Token: 0x04000DFD RID: 3581
			None,
			// Token: 0x04000DFE RID: 3582
			Lvl1,
			// Token: 0x04000DFF RID: 3583
			Lvl2,
			// Token: 0x04000E00 RID: 3584
			Lvl3
		}
	}
}
