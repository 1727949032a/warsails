using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000099 RID: 153
	[ScriptComponentParams("ship_visual_only", "pulley_system")]
	internal class PulleySystem : ScriptComponentBehavior
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
		public WeakGameEntity FirstFixedEntity
		{
			get
			{
				if (this._fixedSegments.Count > 0)
				{
					return this._fixedSegments[0].RopeEntity.WeakEntity;
				}
				return WeakGameEntity.Invalid;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x0004E020 File Offset: 0x0004C220
		public List<RopeSegment> TiedToYardSegments
		{
			get
			{
				return this._tiedToYardSegments;
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0004E028 File Offset: 0x0004C228
		private PulleySystem()
		{
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0004E079 File Offset: 0x0004C279
		protected override void OnEditorInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0004E084 File Offset: 0x0004C284
		protected override void OnEditorTick(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.FetchEntities();
				this.TickAux();
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0004E0AD File Offset: 0x0004C2AD
		protected override void OnInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0004E0B8 File Offset: 0x0004C2B8
		protected override void OnTickParallel2(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux();
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0004E0DC File Offset: 0x0004C2DC
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._pulleyEntity = null;
			this._pulleyWheelEntity = null;
			this._pulleyLeftRopeConnectionEntity = null;
			this._pulleyRightRopeConnectionEntity = null;
			this._tiedToYardSegments.Clear();
			this._freeSegments.Clear();
			this._fixedSegments.Clear();
			this._endPointRope.RopeEntity = null;
			this._endPointRope.RopeSegment = null;
			this._endTargetEntity = null;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0004E14C File Offset: 0x0004C34C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 8;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0004E150 File Offset: 0x0004C350
		private void FetchEntities()
		{
			this._tiedToYardSegments.Clear();
			this.FetchRopeSegmentsForSide(base.GameEntity, true, ref this._fixedSegments);
			this.FetchRopeSegmentsForSide(base.GameEntity, false, ref this._freeSegments);
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetUseDistanceAsRopeLength();
				segmentData.RopeSegment.SetAsDynamic();
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetAsDynamic();
			}
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				if (weakGameEntity.HasTag("pulley"))
				{
					this._pulleyEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
				else if (weakGameEntity.HasTag("end_point_rope"))
				{
					this._endPointRope.RopeEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
					this._endPointRope.RopeSegment = this._endPointRope.RopeEntity.GetFirstScriptOfType<RopeSegment>();
				}
				else if (weakGameEntity.HasTag("end_point_target"))
				{
					this._endTargetEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
				}
			}
			if (this._pulleyEntity != null)
			{
				this._pulleyRightRopeConnectionEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_right_point");
				this._pulleyLeftRopeConnectionEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_left_point");
				this._pulleyWheelEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_wheel");
				Mesh firstMesh = this._pulleyEntity.GetFirstMesh();
				if (firstMesh != null)
				{
					Vec3 vec = firstMesh.GetBoundingBoxMax() - firstMesh.GetBoundingBoxMin();
					this._endRopeConnectionOffset = vec.z;
				}
			}
			if (this._freeSegments.Count > 0)
			{
				int count = this._freeSegments.Count;
				for (int i = 0; i < count - 1; i++)
				{
					this._freeSegments[i].RopeSegment.SetEndEntity(this._freeSegments[i + 1].RopeEntity.WeakEntity);
				}
				this._freeSegments[count - 1].RopeSegment.SetEndEntity(this._pulleyLeftRopeConnectionEntity.WeakEntity);
			}
			if (this._fixedSegments.Count > 0)
			{
				int count2 = this._fixedSegments.Count;
				for (int j = 0; j < count2 - 1; j++)
				{
					this._fixedSegments[j].RopeSegment.SetEndEntity(this._fixedSegments[j + 1].RopeEntity.WeakEntity);
				}
				this._fixedSegments[count2 - 1].RopeSegment.SetEndEntity(this._pulleyRightRopeConnectionEntity.WeakEntity);
			}
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.SetEndEntity(this._endTargetEntity.WeakEntity);
				this._endPointRope.RopeSegment.SetAsFixedEntity();
				this._endPointRope.RopeSegment.SetAsDynamic();
			}
			base.GameEntity.SetDoNotCheckVisibility(true);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0004E4D0 File Offset: 0x0004C6D0
		private void TickAux()
		{
			if (this._pulleyEntity == null || this._freeSegments.Count == 0 || this._fixedSegments.Count == 0 || this._pulleyLeftRopeConnectionEntity == null || this._pulleyRightRopeConnectionEntity == null || this._endTargetEntity == null)
			{
				return;
			}
			Vec3 origin = this._endTargetEntity.GetGlobalFrame().origin;
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			Vec3 zero = Vec3.Zero;
			Vec3 vec = (this._freeSegments[this._freeSegments.Count - 1].RopeEntity.GetGlobalFrame().origin + this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.GetGlobalFrame().origin) * 0.5f - origin;
			vec.Normalize();
			MatrixFrame globalFrame2 = this._pulleyEntity.GetGlobalFrame();
			float x = globalFrame2.rotation.GetScaleVector().x;
			float num = this._endRopeLength * x;
			globalFrame2.origin = origin + vec * num;
			this._pulleyEntity.SetGlobalFrame(ref globalFrame2, true);
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation = globalFrame.rotation;
			Vec3 vec2 = identity.TransformToLocalNonOrthogonal(ref vec);
			Vec3 vec3 = globalFrame.TransformToLocalNonOrthogonal(ref origin);
			if (this._firstTick)
			{
				this._targetPositionLocalPrevFrame = vec3;
				this._firstTick = false;
			}
			Vec3 vec4 = vec3 - this._targetPositionLocalPrevFrame;
			float num2 = vec4.Length;
			if (Vec3.DotProduct(vec2, vec4) < 0f)
			{
				num2 *= -1f;
			}
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < this._freeSegments.Count - 1; i++)
			{
				WeakGameEntity weakEntity = this._freeSegments[i + 1].RopeEntity.WeakEntity;
				this.SetRopeParamsForSegment(weakEntity, this._freeSegments[i], true, num2 * 2f, true, false);
			}
			num3 += this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._freeSegments[this._freeSegments.Count - 1], true, num2 * 2f, true, false);
			for (int j = 0; j < this._fixedSegments.Count - 1; j++)
			{
				WeakGameEntity weakEntity2 = this._fixedSegments[j + 1].RopeEntity.WeakEntity;
				this.SetRopeParamsForSegment(weakEntity2, this._fixedSegments[j], true, num2 * 2f, false, false);
			}
			num4 += this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._fixedSegments[this._fixedSegments.Count - 1], true, num2 * 2f, false, false);
			this.ComputePulleyFrame(0f, (num3 + num4) * 0.5f);
			int num5 = 5;
			for (int k = 0; k < num5; k++)
			{
				this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._freeSegments[this._freeSegments.Count - 1], true, 0f, false, false);
				this.SetRopeParamsForSegment(this._pulleyRightRopeConnectionEntity.WeakEntity, this._fixedSegments[this._fixedSegments.Count - 1], true, 0f, false, false);
			}
			if (this._endPointRope.RopeEntity != null)
			{
				MatrixFrame globalFrame3 = this._pulleyEntity.GetGlobalFrame();
				Vec3 vec5 = globalFrame3.origin;
				vec5 += (this._endRopeConnectionOffset - 0.165f) * globalFrame3.rotation.u;
				MatrixFrame globalFrame4 = this._endPointRope.RopeEntity.GetGlobalFrame();
				globalFrame4.origin = vec5;
				this._endPointRope.RopeEntity.SetGlobalFrame(ref globalFrame4, true);
				this.SetRopeParamsForSegment(this._endTargetEntity.WeakEntity, this._endPointRope, true, 0f, false, true);
			}
			this._targetPositionLocalPrevFrame = vec3;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0004E8EC File Offset: 0x0004CAEC
		private void ComputePulleyFrame(float move_amount, float total_rope_length)
		{
			Vec3 vec = Vec3.Zero;
			float num = 0f;
			int num2 = 0;
			float num3 = 0f;
			RopeSegment ropeSegment = this._endPointRope.RopeSegment;
			Vec3 origin = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity.GetGlobalFrame().origin;
			Vec3 origin2 = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity.GetGlobalFrame().origin;
			vec += origin;
			RopeSegment ropeSegment2 = this._freeSegments[this._freeSegments.Count - 1].RopeSegment;
			if (ropeSegment2 != null)
			{
				num += MathF.Max(0.0005f, ropeSegment2.LooseAmount * this._looseAmountMultiplier);
				num2++;
			}
			vec += origin2;
			RopeSegment ropeSegment3 = this._fixedSegments[this._fixedSegments.Count - 1].RopeSegment;
			if (ropeSegment3 != null)
			{
				num += MathF.Max(0.0005f, ropeSegment3.LooseAmount * this._looseAmountMultiplier);
				num2++;
			}
			if (ropeSegment != null)
			{
				num3 = MathF.Max(0.0005f, ropeSegment.LooseAmount * this._looseAmountMultiplier);
			}
			vec *= 0.5f;
			if (num2 > 0)
			{
				num /= (float)num2;
			}
			Vec3 origin3 = this._endTargetEntity.GetGlobalFrame().origin;
			float num4 = vec.Distance(origin3);
			num4 += num + num3;
			float x = this._pulleyEntity.GetGlobalFrame().rotation.GetScaleVector().x;
			float num5 = this._endRopeLength * x;
			float num6 = 1f - num5 / num4;
			num6 = MathF.Clamp(num6, 0f, 1f);
			Vec3 vec2 = RopeSegment.CalculateAutoCurvePosition(vec, origin3, num4, num6);
			float dx = MathF.Min(num6 + 0.01f, 1f);
			Vec3 vec3 = RopeSegment.CalculateAutoCurvePosition(vec, origin3, num4, dx) - vec2;
			if (vec3.LengthSquared > 0f)
			{
				vec3.Normalize();
			}
			vec3 = vec3 * 0.5f + (origin3 - vec2) * 0.5f;
			vec3.Normalize();
			WeakGameEntity weakEntity = this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.WeakEntity;
			WeakGameEntity weakEntity2 = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity;
			Vec3 s = weakEntity.GetGlobalFrame().origin - weakEntity2.GetGlobalFrame().origin;
			if (s.Length < 1E-06f)
			{
				return;
			}
			s.Normalize();
			MatrixFrame frame = this._pulleyEntity.GetFrame();
			frame.rotation.u = vec3;
			frame.rotation.s = s;
			frame.rotation.f = Vec3.CrossProduct(frame.rotation.s, frame.rotation.u);
			frame.rotation.f.Normalize();
			frame.rotation.s = Vec3.CrossProduct(frame.rotation.f, frame.rotation.u);
			frame.rotation.s.Normalize();
			WeakGameEntity parent = this._pulleyEntity.WeakEntity.Parent;
			if (parent != null)
			{
				frame.rotation = parent.GetGlobalFrame().TransformToLocalNonOrthogonal(ref frame).rotation;
			}
			frame.rotation.Orthonormalize();
			this._pulleyEntity.SetFrame(ref frame, true);
			MatrixFrame globalFrame = this._pulleyEntity.GetGlobalFrame();
			globalFrame.origin = vec2;
			this._pulleyEntity.SetGlobalFrame(ref globalFrame, true);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0004ECCC File Offset: 0x0004CECC
		private float SetRopeParamsForSegment(WeakGameEntity pulleyRopeConnectPoint, PulleySystem.SegmentData segmentData, bool isFixed, float pull_amount, bool moveUV, bool is_end_rope)
		{
			pulleyRopeConnectPoint.GetGlobalFrame();
			segmentData.RopeEntity.GetGlobalFrame();
			if (moveUV)
			{
				Vec3 vectorArgument = segmentData.RopeSegment.RopeMesh.GetVectorArgument2();
				vectorArgument.w += pull_amount * 25.9f;
				segmentData.RopeSegment.RopeMesh.SetVectorArgument2(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
			}
			if (!isFixed || moveUV)
			{
				segmentData.RopeSegment.ShiftRope(-pull_amount);
			}
			return 25.9f;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0004ED5C File Offset: 0x0004CF5C
		public void SetEndTargetPosition(Vec3 position)
		{
			if (this._endTargetEntity != null)
			{
				MatrixFrame globalFrame = this._endTargetEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._endTargetEntity.SetGlobalFrame(ref globalFrame, true);
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0004ED9C File Offset: 0x0004CF9C
		public void SetLinearMode(bool value)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetLinearMode(value);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetLinearMode(value);
			}
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.SetLinearMode(value);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0004EE58 File Offset: 0x0004D058
		public bool DeregisterRopeSegmentCosmetics(RopeSegmentCosmetics cosmetics)
		{
			bool result = false;
			using (List<PulleySystem.SegmentData>.Enumerator enumerator = this._fixedSegments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
					{
						result = true;
					}
				}
			}
			using (List<PulleySystem.SegmentData>.Enumerator enumerator = this._freeSegments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
					{
						result = true;
					}
				}
			}
			if (this._endPointRope.RopeSegment != null && this._endPointRope.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0004EF20 File Offset: 0x0004D120
		private void FetchRopeSegmentsForSide(WeakGameEntity parentEntity, bool isFixed, ref List<PulleySystem.SegmentData> output)
		{
			output.Clear();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				RopeSegment firstScriptOfType = weakGameEntity.GetFirstScriptOfType<RopeSegment>();
				if (firstScriptOfType != null && firstScriptOfType.IsFixed == isFixed && !weakGameEntity.HasTag("end_point_rope"))
				{
					PulleySystem.SegmentData item = default(PulleySystem.SegmentData);
					item.RopeSegment = firstScriptOfType;
					item.RopeEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
					output.Add(item);
					if (weakGameEntity.HasTag("attached_to_yard"))
					{
						this._tiedToYardSegments.Add(firstScriptOfType);
					}
				}
			}
			output.Sort((PulleySystem.SegmentData a, PulleySystem.SegmentData b) => a.RopeSegment.SegmentIndex.CompareTo(b.RopeSegment.SegmentIndex));
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0004F000 File Offset: 0x0004D200
		public void SetRuntimeLooseMultiplier(float value)
		{
			this._looseAmountMultiplier = value;
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetRuntimeLooseMultiplier(value);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetRuntimeLooseMultiplier(value);
			}
			this._endPointRope.RopeSegment.SetRuntimeLooseMultiplier(value * 0.25f);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0004F0BC File Offset: 0x0004D2BC
		public void ApplyBoundingBox(MatrixFrame parentFrame, ref BoundingBox bb)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				MatrixFrame globalFrame = segmentData.RopeEntity.GetGlobalFrame();
				Vec3 vec = parentFrame.TransformToLocalNonOrthogonal(ref globalFrame.origin);
				Vec3 vec2 = vec + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
				vec2 = vec - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				MatrixFrame globalFrame = segmentData2.RopeEntity.GetGlobalFrame();
				Vec3 vec3 = parentFrame.TransformToLocalNonOrthogonal(ref globalFrame.origin);
				Vec3 vec2 = vec3 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
				vec2 = vec3 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
			}
			if (this._endTargetEntity != null)
			{
				MatrixFrame globalFrame = this._endTargetEntity.GetGlobalFrame();
				Vec3 vec4 = parentFrame.TransformToLocalNonOrthogonal(ref globalFrame.origin);
				Vec3 vec2 = vec4 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
				vec2 = vec4 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(ref vec2);
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0004F264 File Offset: 0x0004D464
		public Vec3 GetTiePointCenter()
		{
			if (this._freeSegments.Count == 0 || this._fixedSegments.Count == 0)
			{
				return Vec3.Zero;
			}
			return (this._freeSegments[this._freeSegments.Count - 1].RopeEntity.GetGlobalFrame().origin + this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.GetGlobalFrame().origin) * 0.5f;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0004F2F0 File Offset: 0x0004D4F0
		public void SetFirstFreeGlobalPosition(Vec3 position)
		{
			if (this._freeSegments.Count > 0)
			{
				MatrixFrame globalFrame = this._freeSegments[0].RopeEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._freeSegments[0].RopeEntity.SetGlobalFrame(ref globalFrame, true);
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0004F344 File Offset: 0x0004D544
		public void SetFirstFixedGlobalPosition(Vec3 position)
		{
			if (this._fixedSegments.Count > 0)
			{
				MatrixFrame globalFrame = this._fixedSegments[0].RopeEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._fixedSegments[0].RopeEntity.SetGlobalFrame(ref globalFrame, true);
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0004F398 File Offset: 0x0004D598
		public void FillBurningRecord(BurningSystem system)
		{
			float nodeLength = 2f;
			string prefabName = "burning_node_rope";
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.FillBurningRecordForSegment(system, prefabName, nodeLength, true);
				foreach (PulleySystem.SegmentData segmentData in ((MBRandom.RandomFloat > 0.5f) ? this._freeSegments : this._fixedSegments))
				{
					segmentData.RopeSegment.FillBurningRecordForSegment(system, prefabName, nodeLength, true);
				}
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0004F434 File Offset: 0x0004D634
		public void SetAlpha(float value)
		{
			if (value <= 0f)
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
				return;
			}
			base.GameEntity.SetVisibilityExcludeParents(true);
			base.GameEntity.SetAlpha(MathF.Clamp(value, 0f, 1f));
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0004F488 File Offset: 0x0004D688
		public void GetAllRopeSegments(ref List<RopeSegment> segments, float maximumRopeThickness)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				if (segmentData.RopeSegment.RopeMesh != null && segmentData.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
				{
					segments.Add(segmentData.RopeSegment);
				}
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				if (segmentData2.RopeSegment.RopeMesh != null && segmentData2.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
				{
					segments.Add(segmentData2.RopeSegment);
				}
			}
			if (this._endPointRope.RopeSegment != null && this._endPointRope.RopeSegment.RopeMesh != null && this._endPointRope.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
			{
				segments.Add(this._endPointRope.RopeSegment);
			}
		}

		// Token: 0x0400066B RID: 1643
		private const string PulleyTag = "pulley";

		// Token: 0x0400066C RID: 1644
		private const string PulleyWheelTag = "pulley_wheel";

		// Token: 0x0400066D RID: 1645
		private const string PulleyLeftPointTag = "pulley_left_point";

		// Token: 0x0400066E RID: 1646
		private const string PulleyRightPointTag = "pulley_right_point";

		// Token: 0x0400066F RID: 1647
		private const string EndPointRopeTag = "end_point_rope";

		// Token: 0x04000670 RID: 1648
		private const string EndPointTargetTag = "end_point_target";

		// Token: 0x04000671 RID: 1649
		private const string AttachedToYardTag = "attached_to_yard";

		// Token: 0x04000672 RID: 1650
		private const string FreePileTag = "free_pile";

		// Token: 0x04000673 RID: 1651
		[EditableScriptComponentVariable(true, "End Rope Length")]
		private float _endRopeLength = 2f;

		// Token: 0x04000674 RID: 1652
		private GameEntity _pulleyEntity;

		// Token: 0x04000675 RID: 1653
		private GameEntity _pulleyWheelEntity;

		// Token: 0x04000676 RID: 1654
		private GameEntity _pulleyLeftRopeConnectionEntity;

		// Token: 0x04000677 RID: 1655
		private GameEntity _pulleyRightRopeConnectionEntity;

		// Token: 0x04000678 RID: 1656
		private List<RopeSegment> _tiedToYardSegments = new List<RopeSegment>();

		// Token: 0x04000679 RID: 1657
		private List<PulleySystem.SegmentData> _fixedSegments = new List<PulleySystem.SegmentData>();

		// Token: 0x0400067A RID: 1658
		private List<PulleySystem.SegmentData> _freeSegments = new List<PulleySystem.SegmentData>();

		// Token: 0x0400067B RID: 1659
		private PulleySystem.SegmentData _endPointRope;

		// Token: 0x0400067C RID: 1660
		private GameEntity _endTargetEntity;

		// Token: 0x0400067D RID: 1661
		private Vec3 _targetPositionLocalPrevFrame = Vec3.Zero;

		// Token: 0x0400067E RID: 1662
		private float _endRopeConnectionOffset;

		// Token: 0x0400067F RID: 1663
		private float _looseAmountMultiplier;

		// Token: 0x04000680 RID: 1664
		private bool _firstTick = true;

		// Token: 0x020001ED RID: 493
		private struct SegmentData
		{
			// Token: 0x04000DA2 RID: 3490
			internal RopeSegment RopeSegment;

			// Token: 0x04000DA3 RID: 3491
			internal GameEntity RopeEntity;
		}
	}
}
