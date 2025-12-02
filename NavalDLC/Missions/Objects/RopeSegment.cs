using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009A RID: 154
	[ScriptComponentParams("ship_visual_only", "rope_segment")]
	internal class RopeSegment : ScriptComponentBehavior
	{
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x0004F5DC File Offset: 0x0004D7DC
		public float RuntimeLooseMultiplier { get; private set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0004F5E5 File Offset: 0x0004D7E5
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x0004F5ED File Offset: 0x0004D7ED
		public bool UseDistanceAsRopeLength { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0004F5F6 File Offset: 0x0004D7F6
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0004F5FE File Offset: 0x0004D7FE
		public float BurnedClipFactor { get; set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0004F607 File Offset: 0x0004D807
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0004F60F File Offset: 0x0004D80F
		public bool BurnedClipReverseMode { get; set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0004F618 File Offset: 0x0004D818
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0004F620 File Offset: 0x0004D820
		public Mesh RopeMesh
		{
			get
			{
				return this._ropeMesh;
			}
			private set
			{
				this._ropeMesh = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0004F629 File Offset: 0x0004D829
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0004F631 File Offset: 0x0004D831
		public float CurrentRopeLength { get; private set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0004F63A File Offset: 0x0004D83A
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x0004F642 File Offset: 0x0004D842
		public bool LinearMode { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0004F64B File Offset: 0x0004D84B
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x0004F653 File Offset: 0x0004D853
		public float LooseAmount
		{
			get
			{
				return this._looseAmount;
			}
			private set
			{
				this._looseAmount = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0004F65C File Offset: 0x0004D85C
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x0004F664 File Offset: 0x0004D864
		public bool IsFixed
		{
			get
			{
				return this._isFixed;
			}
			private set
			{
				this._isFixed = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0004F66D File Offset: 0x0004D86D
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0004F675 File Offset: 0x0004D875
		public int SegmentIndex
		{
			get
			{
				return this._segmentIndex;
			}
			private set
			{
				this._segmentIndex = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0004F67E File Offset: 0x0004D87E
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0004F686 File Offset: 0x0004D886
		public float DefaultRopeLength
		{
			get
			{
				return this._defaultRopeLength;
			}
			private set
			{
				this._defaultRopeLength = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0004F68F File Offset: 0x0004D88F
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0004F69C File Offset: 0x0004D89C
		public WeakGameEntity EndEntity
		{
			get
			{
				return this._endEntity.WeakEntity;
			}
			private set
			{
				this._endEntity = GameEntity.CreateFromWeakEntity(value);
				this._externalEndEntitySet = (value != null);
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0004F6B8 File Offset: 0x0004D8B8
		private RopeSegment()
		{
			this.RuntimeLooseMultiplier = 1f;
			this.CurrentRopeLength = 12.95f;
			this.UseDistanceAsRopeLength = false;
			this.LinearMode = false;
			this.BurnedClipFactor = 0f;
			this.BurnedClipReverseMode = false;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0004F78C File Offset: 0x0004D98C
		protected override void OnEditorInit()
		{
			this.FetchEntities();
			if (this._usesPhysicsBody)
			{
				this._physicsEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("rope_physics_body"));
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0004F7D0 File Offset: 0x0004D9D0
		protected override void OnEditorTick(float dt)
		{
			RopeSegment._physicsCheckPoints[0] = 0.15f;
			RopeSegment._physicsCheckPoints[1] = 0.5f;
			RopeSegment._physicsCheckPoints[2] = 0.85f;
			this.FetchEntities();
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux(dt);
				return;
			}
			this._firstTick = true;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0004F828 File Offset: 0x0004DA28
		protected override void OnInit()
		{
			this.FetchEntities();
			if (this._usesPhysicsBody)
			{
				this._physicsEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("rope_physics_body"));
			}
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0004F86C File Offset: 0x0004DA6C
		protected override void OnTickParallel3(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux(dt);
				return;
			}
			this._firstTick = true;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0004F898 File Offset: 0x0004DA98
		protected override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "Default Rope Length")
			{
				this.CurrentRopeLength = this._defaultRopeLength * 0.5f;
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0004F8B9 File Offset: 0x0004DAB9
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._endEntity = null;
			this._physicsEntity = null;
			this._ropeMesh = null;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0004F8D7 File Offset: 0x0004DAD7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 64;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0004F8DC File Offset: 0x0004DADC
		private void FetchEntities()
		{
			this._ropeSegmentCosmetics.Clear();
			this._physicsEntity = null;
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				RopeSegmentCosmetics firstScriptOfType = weakGameEntity.GetFirstScriptOfType<RopeSegmentCosmetics>();
				if (firstScriptOfType != null)
				{
					this._ropeSegmentCosmetics.Add(firstScriptOfType);
					firstScriptOfType.GameEntity.SetDoNotCheckVisibility(true);
				}
			}
			if (base.GameEntity.Parent != null && !this._externalEndEntitySet)
			{
				this._endEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.Parent.GetFirstChildEntityWithTag("simple_rope_end"));
			}
			this._ropeMesh = base.GameEntity.GetFirstMesh();
			if (this._ropeMesh != null)
			{
				this._ropeMesh.SetupAdditionalBoneBuffer(2);
			}
			base.GameEntity.SetBoundingboxDirty();
			base.GameEntity.SetDoNotCheckVisibility(true);
			if (this._ropeMesh != null)
			{
				Mesh ropeMesh = this._ropeMesh;
				int num = 1;
				MatrixFrame matrixFrame = MatrixFrame.Identity;
				ropeMesh.SetAdditionalBoneFrame(num, ref matrixFrame);
			}
			if (this._ropeMesh != null && this._endEntity != null && this._ropeSegmentCosmetics.Count > 0)
			{
				this._ropeSegmentCosmeticsDxCached.Clear();
				Vec3 startPosition;
				startPosition..ctor(0f, 0f, 0f, -1f);
				MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame();
				Vec3 vec = matrixFrame.TransformToLocalNonOrthogonal(ref this._endEntity.GetGlobalFrame().origin);
				Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
				float num2 = vectorArgument.x * vectorArgument.z;
				this.FillBridgeCurveAccessData(startPosition, vec, num2);
				foreach (RopeSegmentCosmetics ropeSegmentCosmetics in this._ropeSegmentCosmetics)
				{
					float currentLength = MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f) * num2;
					this._ropeSegmentCosmeticsDxCached.Add(this.GetCurveDxFromDt(startPosition, currentLength));
				}
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0004FB30 File Offset: 0x0004DD30
		private void TickAux(float dt)
		{
			if (this._endEntity == null || this._ropeMesh == null)
			{
				return;
			}
			this._cumulativeTime += dt;
			Vec3 vec;
			vec..ctor(0f, 0f, 0f, -1f);
			Vec3 vec2 = base.GameEntity.GetGlobalFrame().TransformToLocalNonOrthogonal(ref this._endEntity.GetGlobalFrame().origin);
			this.SetRopeShaderParams(vec, vec2);
			this.TickSwingPhysics(dt, vec, vec2);
			this.TickCosmetics(vec, vec2);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0004FBC8 File Offset: 0x0004DDC8
		private void SetRopeShaderParams(Vec3 startPosition, Vec3 endPosition)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.s = startPosition;
			identity.origin = endPosition;
			float num = (endPosition - startPosition).Normalize();
			this._ropeMesh.SetAdditionalBoneFrame(0, ref identity);
			float num2 = 0f;
			if (!this.LinearMode)
			{
				num2 = this._looseAmount;
			}
			float x = base.GameEntity.GetGlobalFrame().rotation.GetScaleVector().x;
			num2 = num2 * this.RuntimeLooseMultiplier * x;
			num2 = MathF.Max(0.005f, num2);
			float w = this._ropeMesh.GetVectorArgument().w;
			if (this._isFixed || this.UseDistanceAsRopeLength)
			{
				this._ropeMesh.SetVectorArgument(num + num2, 25.9f, 1f, w);
				return;
			}
			float num3 = num + num2;
			float num4 = this._defaultRopeLength - num3;
			float num5 = 1f - num4 / this._defaultRopeLength;
			this._ropeMesh.SetVectorArgument(num3, 25.9f, num5, w);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0004FCD4 File Offset: 0x0004DED4
		private float GetCurveDxFromDt(Vec3 startPosition, float currentLength)
		{
			int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), RopeSegment._cacheCompareDelegate);
			float num2 = 0.14285715f;
			if (num >= 0)
			{
				return (float)num * num2;
			}
			int num3 = ~num;
			int num4 = num3 - 1;
			KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num4];
			KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num3];
			return ((currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key) + (float)num4) * num2;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0004FD50 File Offset: 0x0004DF50
		private Vec3 GetCurvePositionFromLength(Vec3 startPosition, float currentLength)
		{
			int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), RopeSegment._cacheCompareDelegate);
			if (num >= 0)
			{
				return this._bridgeCurveLinearAccessCache[num].Value;
			}
			int num2 = ~num;
			int num3 = num2 - 1;
			KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num3];
			KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num2];
			float num4 = (currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key);
			Vec3 vec = Vec3.Lerp(keyValuePair.Value, keyValuePair2.Value, num4);
			if (!this.LinearMode)
			{
				Vec3 vec2 = vec - startPosition;
				vec = this._currentFrameSwingFrame.TransformToLocal(ref vec2) + startPosition;
			}
			return vec;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0004FE0C File Offset: 0x0004E00C
		private void FillBridgeCurveAccessData(in Vec3 plankTargetOrigin, in Vec3 plankSourceOrigin, in float curvedLength)
		{
			this._bridgeCurveLinearAccessCache[0] = new KeyValuePair<float, Vec3>(0f, plankTargetOrigin);
			Vec3 vec = plankTargetOrigin;
			float num = 0.14285715f;
			float num2 = 0f;
			for (int i = 1; i < 7; i++)
			{
				Vec3 vec2 = RopeSegment.CalculateAutoCurvePosition(plankTargetOrigin, plankSourceOrigin, curvedLength, (float)i * num);
				float num3 = vec2.Distance(vec);
				num2 += num3;
				this._bridgeCurveLinearAccessCache[i] = new KeyValuePair<float, Vec3>(num2, vec2);
				vec = vec2;
			}
			this._bridgeCurveLinearAccessCache[7] = new KeyValuePair<float, Vec3>(curvedLength, plankSourceOrigin);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0004FEAC File Offset: 0x0004E0AC
		private void TickCosmetics(Vec3 startPoint, Vec3 endPoint)
		{
			Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
			float num = vectorArgument.x * vectorArgument.z;
			if (this._ropeSegmentCosmetics.Count > 0 && !this.LinearMode && this._dynamicMode)
			{
				this.FillBridgeCurveAccessData(startPoint, endPoint, num);
			}
			for (int i = 0; i < this._ropeSegmentCosmetics.Count; i++)
			{
				RopeSegmentCosmetics ropeSegmentCosmetics = this._ropeSegmentCosmetics[i];
				WeakGameEntity gameEntity = ropeSegmentCosmetics.GameEntity;
				MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
				Vec3 vec = Vec3.Zero;
				MatrixFrame globalFrame2;
				if (this.LinearMode)
				{
					vec = Vec3.Lerp(startPoint, endPoint, MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f));
					if (ropeSegmentCosmetics.IsBurningNode)
					{
						Vec3 s = endPoint - startPoint;
						globalFrame2 = base.GameEntity.GetGlobalFrame();
						s = globalFrame2.rotation.TransformToParent(ref s);
						if ((double)s.LengthSquared > 0.0001)
						{
							s.Normalize();
							globalFrame.rotation.s = s;
							globalFrame.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
							globalFrame.rotation.f.Normalize();
							globalFrame.rotation.u = Vec3.CrossProduct(globalFrame.rotation.s, globalFrame.rotation.f);
						}
					}
				}
				else
				{
					float num2 = MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f) * num;
					if (this._dynamicMode)
					{
						vec = this.GetCurvePositionFromLength(startPoint, num2);
					}
					else
					{
						float dx = this._ropeSegmentCosmeticsDxCached[i];
						vec = RopeSegment.CalculateAutoCurvePosition(startPoint, endPoint, num, dx);
						Vec3 vec2 = vec - startPoint;
						vec = this._currentFrameSwingFrame.TransformToLocal(ref vec2) + startPoint;
					}
					if (ropeSegmentCosmetics.IsBurningNode)
					{
						Vec3 s2 = this.GetCurvePositionFromLength(startPoint, MathF.Min(num2 + 0.1f, num)) - vec;
						globalFrame2 = base.GameEntity.GetGlobalFrame();
						s2 = globalFrame2.rotation.TransformToParent(ref s2);
						if ((double)s2.LengthSquared > 1E-06)
						{
							s2.Normalize();
							globalFrame.rotation.s = s2;
							globalFrame.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
							globalFrame.rotation.f.Normalize();
							globalFrame.rotation.u = Vec3.CrossProduct(globalFrame.rotation.s, globalFrame.rotation.f);
						}
					}
				}
				globalFrame2 = base.GameEntity.GetGlobalFrame();
				globalFrame.origin = globalFrame2.TransformToParent(ref vec);
				gameEntity.SetGlobalFrame(ref globalFrame, true);
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0005018C File Offset: 0x0004E38C
		private bool CheckPhysicsEntity(in Vec3 startPosition, in Vec3 endPosition, float currentRotation, float nextRotation, float ropeLength)
		{
			Vec3 vec = endPosition - startPosition;
			vec.Normalize();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.RotateAboutAnArbitraryVector(ref vec, currentRotation);
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.rotation.RotateAboutAnArbitraryVector(ref vec, nextRotation);
			foreach (float dx in RopeSegment._physicsCheckPoints)
			{
				Vec3 vec2 = RopeSegment.CalculateAutoCurvePosition(startPosition, endPosition, ropeLength, dx);
				Vec3 vec3 = vec2;
				Vec3 vec4 = vec2 - startPosition;
				vec2 = identity.TransformToParent(ref vec4) + startPosition;
				vec4 = vec3 - startPosition;
				vec3 = identity2.TransformToParent(ref vec4) + startPosition;
				Vec3 vec5 = vec3 - vec2;
				float num = vec5.Normalize();
				if (num >= 0.0001f)
				{
					num += 0.02f;
					float num2 = 0f;
					if (this._physicsEntity.RayHitEntity(base.GameEntity.GetGlobalFrame().TransformToParent(ref vec2), vec5, num, ref num2) && num > num2)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000502CC File Offset: 0x0004E4CC
		private void TickSwingPhysics(float dt, Vec3 startPoint, Vec3 endPoint)
		{
			if (this._ropeMesh == null || this._endEntity == null || (double)this._looseAmount < 1E-07 || dt == 0f)
			{
				this._currentFrameSwingFrame = MatrixFrame.Identity;
				return;
			}
			if (this._tickRemainingForPhysics > 0)
			{
				this._tickRemainingForPhysics--;
				return;
			}
			WeakGameEntity parent = base.GameEntity.Parent;
			if (parent != null && dt > 0f && !this.LinearMode)
			{
				MatrixFrame globalFrame = parent.Root.GetGlobalFrame();
				Vec3 vec = endPoint - startPoint;
				Vec3 vec2 = base.GameEntity.GetLocalFrame().TransformToParent(ref startPoint);
				vec.Normalize();
				if ((double)vec.Length < 1E-09)
				{
					return;
				}
				Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
				float num = vectorArgument.x * vectorArgument.z;
				bool firstTick = this._firstTick;
				if (this._firstTick)
				{
					Vec3 previousPosition = vec2;
					this._previousPosition = previousPosition;
					this._prevParentFrame = globalFrame;
					this._firstTick = false;
				}
				Vec3 vec3 = vec.CrossProductWithUp();
				vec3.Normalize();
				if (false)
				{
					Vec3 vec4 = this._prevParentFrame.TransformToLocalNonOrthogonal(ref globalFrame).TransformToParent(ref vec2) - vec2;
					if (firstTick)
					{
						this._previousChangeDueToShip = vec4;
					}
					Vec3 vec5 = (vec4 - this._previousChangeDueToShip) * 0.0003f / dt;
					this._previousChangeDueToShip = vec4;
					float num2 = vec5.Normalize();
					num2 = MathF.Clamp(num2, 0f, 1f);
					float num3 = Vec3.DotProduct(-vec5, vec3);
					if (MathF.IsValidValue(num3))
					{
						if (MathF.Abs(num3) > 0f)
						{
							float num4 = (float)MathF.Sign(num3);
							num3 = MathF.Max((MathF.Abs(num3) - 0.6f) * 2.5f, 0f) * num4 * num2;
						}
						this._pendulumVelocity -= num3 * this._swingMultiplier * 0.25f;
					}
				}
				if (this._pendulumCurrentRotation > 0f)
				{
					float num5 = MBMath.SmoothStep(0f, 0.1f, this._pendulumCurrentRotation);
					this._pendulumVelocity -= dt * 2f * num5 * 1.027f * 0.3f;
				}
				else
				{
					float num6 = MBMath.SmoothStep(0f, -0.1f, this._pendulumCurrentRotation);
					this._pendulumVelocity += dt * 2f * num6 * 1.027f * 0.3f;
				}
				float num7 = MathF.Lerp(1f, 0.5f, dt * 4f, 1E-05f);
				this._pendulumVelocity *= num7;
				Vec3 vec6;
				vec6..ctor(MathF.Pow(MathF.Cos(startPoint.x * 0.5f + this._cumulativeTime * 0.45f), 10f), MathF.Pow(MathF.Cos(startPoint.y * 1.2f + this._cumulativeTime * 0.65f), 10f), MathF.Pow(MathF.Cos(startPoint.z * 3.5f + this._cumulativeTime * 0.35f), 10f), -1f);
				vec6.Normalize();
				float num8 = MathF.Clamp(MathF.Cos(startPoint.x * 0.5f + this._cumulativeTime * 2.5f) - 0.95f, 0f, 1f) * 4.5f;
				num8 = MathF.Max(num8, 0f);
				float num9 = MathF.Clamp(MathF.Cos(startPoint.y * 0.9f + this._cumulativeTime * 2.5f) - 0.95f, 0f, 1f) * 4.9f;
				num9 = MathF.Max(num9, 0f);
				float num10 = 1f + MathF.Cos(startPoint.z * 0.3f + this._cumulativeTime * 0.345f);
				float num11 = MathF.Min(base.GameEntity.GetGlobalWindStrengthVectorOfScene().Length, 5f) * MathF.Max(num8, num9) * num10 * dt / MathF.Max(1f, num);
				this._pendulumVelocity += num11 * 6.8f * this._swingMultiplier;
				float num12 = this._pendulumVelocity * dt * 50f;
				if (this._physicsEntity != null && !this.CheckPhysicsEntity(startPoint, endPoint, this._pendulumCurrentRotation, this._pendulumCurrentRotation + num12, num))
				{
					this._pendulumVelocity *= -0.95f;
					num12 *= -1.25f;
				}
				float num13 = (float)MathF.Sign(this._pendulumVelocity);
				float num14 = MathF.Abs(this._pendulumVelocity);
				num14 = MathF.Min(num14, 0.06f);
				this._pendulumVelocity = num14 * num13;
				this._pendulumCurrentRotation += num12;
				if (!MathF.IsValidValue(this._pendulumCurrentRotation))
				{
					this._pendulumCurrentRotation = 0f;
				}
				if (!MathF.IsValidValue(this._pendulumVelocity))
				{
					this._pendulumVelocity = 0f;
				}
				for (;;)
				{
					if (this._pendulumCurrentRotation > 3.1415927f)
					{
						this._pendulumCurrentRotation -= 6.2831855f;
					}
					else
					{
						if (this._pendulumCurrentRotation >= -3.1415927f)
						{
							break;
						}
						this._pendulumCurrentRotation += 6.2831855f;
					}
				}
				this._previousVelocity = (startPoint - this._previousPosition) / dt;
				this._previousPosition = startPoint;
				this._prevParentFrame = globalFrame;
				Vec3 vec7 = startPoint - endPoint;
				vec7.Normalize();
				this._currentFrameSwingFrame = MatrixFrame.Identity;
				this._currentFrameSwingFrame.rotation.RotateAboutAnArbitraryVector(ref vec7, this._pendulumCurrentRotation);
			}
			else
			{
				this._currentFrameSwingFrame = MatrixFrame.Identity;
			}
			this._ropeMesh.SetAdditionalBoneFrame(1, ref this._currentFrameSwingFrame);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000508C8 File Offset: 0x0004EAC8
		public void ShiftRope(float meters)
		{
			Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
			float num = vectorArgument.z * vectorArgument.x;
			if (num > 0f)
			{
				float num2 = meters / num;
				foreach (RopeSegmentCosmetics ropeSegmentCosmetics in this._ropeSegmentCosmetics)
				{
					ropeSegmentCosmetics.RopeLocalPosition += num2;
				}
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00050948 File Offset: 0x0004EB48
		public void ApplyBoundingBox(MatrixFrame parentFrame, ref BoundingBox bb)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 vec = parentFrame.TransformToLocalNonOrthogonal(ref globalFrame.origin);
			Vec3 vec2 = vec + Vec3.One * 0.25f;
			bb.RelaxMinMaxWithPoint(ref vec2);
			vec2 = vec - Vec3.One * 0.25f;
			bb.RelaxMinMaxWithPoint(ref vec2);
			if (this._endEntity != null)
			{
				globalFrame = this._endEntity.GetGlobalFrame();
				Vec3 vec3 = parentFrame.TransformToLocalNonOrthogonal(ref globalFrame.origin);
				vec2 = vec3 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
				vec2 = vec3 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00050A17 File Offset: 0x0004EC17
		public void SetUseDistanceAsRopeLength()
		{
			this.UseDistanceAsRopeLength = true;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00050A20 File Offset: 0x0004EC20
		public void SetEndEntity(WeakGameEntity entity)
		{
			this._endEntity = GameEntity.CreateFromWeakEntity(entity);
			this._externalEndEntitySet = (entity != null);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00050A3B File Offset: 0x0004EC3B
		public void SetAsFixedEntity()
		{
			this._isFixed = true;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00050A44 File Offset: 0x0004EC44
		public void AddRope(float value)
		{
			this.CurrentRopeLength += value;
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00050A54 File Offset: 0x0004EC54
		public void SetLinearMode(bool value)
		{
			this.LinearMode = value;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00050A5D File Offset: 0x0004EC5D
		public void SetRuntimeLooseMultiplier(float value)
		{
			this.RuntimeLooseMultiplier = value;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00050A68 File Offset: 0x0004EC68
		public void FillBurningRecordForSegment(BurningSystem system, string prefabName, float nodeLength, bool reversePlacement)
		{
			float num = base.GameEntity.GetGlobalFrame().origin.Distance(this._endEntity.GetGlobalFrame().origin);
			int num2 = (int)(num / nodeLength);
			float num3 = nodeLength / (num * 2f);
			for (int i = 0; i < num2; i++)
			{
				GameEntity gameEntity = GameEntity.Instantiate(base.GameEntity.Scene, prefabName, true, true, "");
				if (!(gameEntity == null))
				{
					base.GameEntity.AddChild(gameEntity.WeakEntity, false);
					BurningNode firstScriptOfType = gameEntity.GetFirstScriptOfType<BurningNode>();
					if (firstScriptOfType != null)
					{
						system.AddNewNode(firstScriptOfType);
					}
					if (MBRandom.RandomFloat > 0.82f)
					{
						firstScriptOfType.EnableSparks();
					}
					gameEntity.CreateAndAddScriptComponent("rope_segment_cosmetics", true);
					RopeSegmentCosmetics firstScriptOfType2 = gameEntity.GetFirstScriptOfType<RopeSegmentCosmetics>();
					firstScriptOfType2.RopeLocalPosition = num3 + (float)i * nodeLength / num;
					this._ropeSegmentCosmetics.Add(firstScriptOfType2);
					if (reversePlacement)
					{
						firstScriptOfType2.RopeLocalPosition = 1f - firstScriptOfType2.RopeLocalPosition;
					}
				}
			}
			this._dynamicMode = true;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00050B81 File Offset: 0x0004ED81
		public bool DeregisterRopeSegmentCosmetics(RopeSegmentCosmetics cosmetics)
		{
			if (this._ropeSegmentCosmetics.IndexOf(cosmetics) != -1)
			{
				this._ropeSegmentCosmetics.Remove(cosmetics);
				return true;
			}
			return false;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00050BA2 File Offset: 0x0004EDA2
		public void SetAsDynamic()
		{
			this._dynamicMode = true;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00050BAC File Offset: 0x0004EDAC
		public void SetAlpha(float value)
		{
			if (this._ropeMesh != null)
			{
				if (value <= 0f)
				{
					base.GameEntity.SetVisibilityExcludeParents(false);
					return;
				}
				base.GameEntity.SetVisibilityExcludeParents(true);
				this._ropeMesh.SetColorAlpha((uint)(MathF.Clamp(value, 0f, 1f) * 255f));
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00050C10 File Offset: 0x0004EE10
		public static Vec3 CalculateAutoCurvePosition(Vec3 startPos, Vec3 endPos, float ropeLength, float dx)
		{
			Vec2 vec = startPos.AsVec2 - endPos.AsVec2;
			float num = MathF.Clamp((vec.Length - 0.4f) / 0.2f, 0f, 1f);
			Vec3 vec2 = Vec3.Lerp(startPos, endPos, dx);
			if (num < 1E-06f)
			{
				return vec2;
			}
			if (startPos.z > endPos.z)
			{
				Vec3 vec3 = startPos;
				startPos = endPos;
				endPos = vec3;
				dx = 1f - dx;
				vec *= -1f;
			}
			ropeLength = MathF.Max(ropeLength, vec.Length);
			float length = vec.Length;
			float num2 = (startPos.z - endPos.z) / length;
			ropeLength /= length;
			float num3 = MathF.Sqrt(ropeLength * ropeLength - num2 * num2);
			float num4 = 1f;
			for (int i = 0; i < 10; i++)
			{
				float num5 = num4;
				float num6 = (float)Math.Sinh((double)num5);
				float num7 = (float)Math.Cosh((double)num5);
				float num8 = num5 - (num3 - num6 / num5) / (num6 / (num5 * num5) - num7 / num5);
				if (!MathF.IsValidValue(num8))
				{
					break;
				}
				num4 = num8;
			}
			float num9 = 1f / (2f * num4);
			float num10 = (1f - MathF.Log((ropeLength - num2) / (ropeLength + num2)) * num9) * 0.5f;
			float num11 = -Math.Abs(num2) * 0.5f - ropeLength * 0.5f * (1f / (float)Math.Tanh((double)num4));
			float num12 = num9 * (float)Math.Cosh((double)((dx - num10) / num9)) + num11;
			Vec3 vec4 = Vec3.Lerp(startPos, endPos, dx);
			vec4.z = endPos.z + num12 * length;
			if (!vec4.IsValid)
			{
				return vec2;
			}
			return Vec3.Lerp(vec2, vec4, num);
		}

		// Token: 0x04000681 RID: 1665
		private const int BridgeCurveLinearSampleCount = 8;

		// Token: 0x04000682 RID: 1666
		private const string PhysicsEntityTag = "rope_physics_body";

		// Token: 0x04000683 RID: 1667
		private static readonly Comparer<KeyValuePair<float, Vec3>> _cacheCompareDelegate = Comparer<KeyValuePair<float, Vec3>>.Create((KeyValuePair<float, Vec3> x, KeyValuePair<float, Vec3> y) => x.Key.CompareTo(y.Key));

		// Token: 0x04000684 RID: 1668
		private static float[] _physicsCheckPoints = new float[]
		{
			0.05f,
			0.5f,
			0.93f
		};

		// Token: 0x04000685 RID: 1669
		[EditableScriptComponentVariable(true, "Segment Index")]
		private int _segmentIndex;

		// Token: 0x04000686 RID: 1670
		[EditableScriptComponentVariable(true, "Is Fixed")]
		private bool _isFixed;

		// Token: 0x04000687 RID: 1671
		[EditableScriptComponentVariable(true, "Loose Amount")]
		private float _looseAmount = 0.1f;

		// Token: 0x04000688 RID: 1672
		[EditableScriptComponentVariable(true, "Default Rope Length")]
		private float _defaultRopeLength = 25.9f;

		// Token: 0x04000689 RID: 1673
		[EditableScriptComponentVariable(true, "Uses Physics Body")]
		private bool _usesPhysicsBody;

		// Token: 0x0400068A RID: 1674
		[EditableScriptComponentVariable(true, "Swing Multiplier")]
		private float _swingMultiplier = 1f;

		// Token: 0x0400068B RID: 1675
		private KeyValuePair<float, Vec3>[] _bridgeCurveLinearAccessCache = new KeyValuePair<float, Vec3>[8];

		// Token: 0x0400068C RID: 1676
		private bool _firstTick = true;

		// Token: 0x0400068D RID: 1677
		private Vec3 _previousPosition = Vec3.Zero;

		// Token: 0x0400068E RID: 1678
		private Vec3 _previousVelocity = Vec3.Zero;

		// Token: 0x0400068F RID: 1679
		private MatrixFrame _prevParentFrame = MatrixFrame.Identity;

		// Token: 0x04000690 RID: 1680
		private float _pendulumVelocity;

		// Token: 0x04000691 RID: 1681
		private float _pendulumCurrentRotation;

		// Token: 0x04000692 RID: 1682
		private int _tickRemainingForPhysics = 30;

		// Token: 0x04000693 RID: 1683
		private GameEntity _endEntity;

		// Token: 0x04000694 RID: 1684
		private GameEntity _physicsEntity;

		// Token: 0x04000695 RID: 1685
		private Mesh _ropeMesh;

		// Token: 0x04000696 RID: 1686
		private bool _externalEndEntitySet;

		// Token: 0x04000697 RID: 1687
		private float _cumulativeTime;

		// Token: 0x04000698 RID: 1688
		private MatrixFrame _currentFrameSwingFrame = MatrixFrame.Identity;

		// Token: 0x04000699 RID: 1689
		private Vec3 _previousChangeDueToShip = Vec3.Zero;

		// Token: 0x0400069A RID: 1690
		private List<RopeSegmentCosmetics> _ropeSegmentCosmetics = new List<RopeSegmentCosmetics>();

		// Token: 0x0400069B RID: 1691
		private bool _dynamicMode;

		// Token: 0x0400069C RID: 1692
		private List<float> _ropeSegmentCosmeticsDxCached = new List<float>();
	}
}
