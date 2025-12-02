using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A7 RID: 167
	public class SwingingObject : MissionObject
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x0005FC7C File Offset: 0x0005DE7C
		internal SwingingObject()
		{
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0005FCFD File Offset: 0x0005DEFD
		public void DummyFunc()
		{
			Debug.Print(this._resetSimulation.ToString(), 0, 12, 17592186044416UL);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0005FD1C File Offset: 0x0005DF1C
		private void InitAux()
		{
			this._swingingEntity = base.GameEntity.GetFirstChildEntityWithTag("swinging_entity");
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			MatrixFrame globalFrame2 = base.GameEntity.GetGlobalFrame();
			this._frameWrtDynamicRoot = globalFrame.TransformToLocalNonOrthogonal(ref globalFrame2);
			this._ownerSceneCached = base.GameEntity.Scene;
			Vec3 origin = MBExtensions.GetFirstChildEntityWithName(base.GameEntity, "collision_sphere").GetLocalFrame().origin;
			origin.x = 0f;
			origin.y = -origin.y;
			origin.Normalize();
			this._minLimitXRotation = -Vec3.DotProduct(origin, Vec3.Forward);
			if (this._minLimitXRotation < -1.0471976f)
			{
				this._minLimitXRotation = -1.0471976f;
			}
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0005FDF6 File Offset: 0x0005DFF6
		protected override void OnInit()
		{
			this.InitAux();
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0005FDFE File Offset: 0x0005DFFE
		protected override void OnParallelFixedTick(float fixedDt)
		{
			if (fixedDt > 0f)
			{
				this.HandleSwingMotion(fixedDt);
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0005FE10 File Offset: 0x0005E010
		protected override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "Reset Simulation")
			{
				this._prevSwing = Vec2.Zero;
				this._currSwing = Vec2.Zero;
				this._swingVelocity = Vec2.Zero;
				return;
			}
			if (variableName == "Test Collision")
			{
				this.InitAux();
				this._prevSwing.x = this._minLimitXRotation;
				this._currSwing.x = this._minLimitXRotation;
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0005FE81 File Offset: 0x0005E081
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 36;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0005FE88 File Offset: 0x0005E088
		protected override void OnTickParallel(float dt)
		{
			if (this._ownerSceneCached.GetEnginePhysicsEnabled())
			{
				float num;
				float num2;
				this._ownerSceneCached.GetInterpolationFactorForBodyWorldTransformSmoothing(ref num, ref num2);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.RotateAboutForward(MathF.Lerp(this._prevSwing.y, this._currSwing.y, num, 1E-05f));
				identity.rotation.RotateAboutSide(MathF.Lerp(this._prevSwing.x, this._currSwing.x, num, 1E-05f));
				this._swingingEntity.SetFrame(ref identity, true);
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0005FF20 File Offset: 0x0005E120
		private void HandleSwingMotion(float fixedDt)
		{
			MatrixFrame matrixFrame = base.GameEntity.Root.GetBodyWorldTransform();
			MatrixFrame matrixFrame2 = matrixFrame.TransformToParent(ref this._frameWrtDynamicRoot);
			Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity.Root, matrixFrame2.origin);
			Vec3 vec = (linearVelocityAtGlobalPointForEntityWithDynamicBody - this._parentPrevVelocity) / fixedDt;
			this._parentPrevVelocity = linearVelocityAtGlobalPointForEntityWithDynamicBody;
			Vec3 vec2 = MBGlobals.GravitationalAcceleration - vec + this._accumulatedAcceleration;
			this._accumulatedAcceleration = Vec3.Zero;
			matrixFrame = this._swingingEntity.GetFrame();
			MatrixFrame matrixFrame3 = matrixFrame2.TransformToParent(ref matrixFrame);
			Vec3 origin = matrixFrame3.origin;
			Vec3 vec3 = origin + matrixFrame3.rotation.u * this._centerOfMassHeight;
			Vec3 vec4 = matrixFrame3.TransformToLocalNonOrthogonal(ref origin);
			Vec3 vec5 = matrixFrame3.TransformToLocalNonOrthogonal(ref vec3);
			Vec3 vec6 = matrixFrame3.rotation.TransformToLocal(ref vec2);
			Vec3 vec7 = vec5 - vec4;
			Vec3 vec8 = vec6 * this._mass;
			Vec3 vec9 = Vec3.CrossProduct(vec7, vec8);
			float num = MathF.Max(this._momentOfInertia * this._mass, 0.001f);
			Vec3 side = Vec3.Side;
			float num2 = Vec3.DotProduct(vec9, side) / num;
			this._swingVelocity.x = this._swingVelocity.x + num2 * fixedDt;
			Vec3 forward = Vec3.Forward;
			float num3 = Vec3.DotProduct(vec9, forward) / num;
			this._swingVelocity.y = this._swingVelocity.y + num3 * fixedDt;
			if (MathF.Abs(this._swingVelocity.x) > 5f)
			{
				this._swingVelocity.x = 5f * (float)MathF.Sign(this._swingVelocity.x);
			}
			if (MathF.Abs(this._swingVelocity.y) > 5f)
			{
				this._swingVelocity.y = 5f * (float)MathF.Sign(this._swingVelocity.y);
			}
			this._prevSwing = this._currSwing;
			this._currSwing += this._swingVelocity * fixedDt;
			if (this._currSwing.x > 1.0471976f && this._swingVelocity.x > 0f)
			{
				this._swingVelocity.x = this._swingVelocity.x * -0.1f;
			}
			if (this._currSwing.x < this._minLimitXRotation)
			{
				this._currSwing.x = this._minLimitXRotation;
				if (this._swingVelocity.x < 0f)
				{
					this._swingVelocity.x = this._swingVelocity.x * -0.1f;
				}
			}
			if (this._currSwing.y > 1.0471976f)
			{
				this._currSwing.y = 1.0471976f;
				if (this._swingVelocity.y > 0f)
				{
					this._swingVelocity.y = this._swingVelocity.y * -0.1f;
				}
			}
			if (this._currSwing.y < -1.0471976f)
			{
				this._currSwing.y = -1.0471976f;
				if (this._swingVelocity.y < 0f)
				{
					this._swingVelocity.y = this._swingVelocity.y * -0.1f;
				}
			}
			Vec2 swingVelocity = this._swingVelocity;
			float num4 = swingVelocity.Normalize();
			float num5 = (this._damping * 0.2f * num4 + this._damping * 0.03f) / this._mass;
			if (num5 > num4)
			{
				this._swingVelocity = Vec2.Zero;
				return;
			}
			this._swingVelocity -= swingVelocity * num5;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x000602A4 File Offset: 0x0005E4A4
		protected override bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float finalDamage)
		{
			MissionWeapon missionWeapon = weapon;
			float num;
			if (missionWeapon.Item == null)
			{
				num = 1f;
			}
			else
			{
				missionWeapon = weapon;
				num = missionWeapon.GetWeight();
			}
			float num2 = num;
			num2 = MathF.Clamp(num2, 0.5f, 2f);
			Vec3 vec = impactDirection * num2 * 300f;
			this._accumulatedAcceleration += vec / this._mass;
			reportDamage = false;
			finalDamage = 0f;
			return true;
		}

		// Token: 0x0400079E RID: 1950
		[EditableScriptComponentVariable(true, "Damping")]
		public float _damping = 5f;

		// Token: 0x0400079F RID: 1951
		[EditableScriptComponentVariable(true, "Center of Mass Height")]
		public float _centerOfMassHeight = -0.8f;

		// Token: 0x040007A0 RID: 1952
		[EditableScriptComponentVariable(true, "Mass")]
		public float _mass = 1f;

		// Token: 0x040007A1 RID: 1953
		[EditableScriptComponentVariable(true, "Moment Of Inertia")]
		public float _momentOfInertia = 0.5f;

		// Token: 0x040007A2 RID: 1954
		[EditableScriptComponentVariable(true, "Reset Simulation")]
		public SimpleButton _resetSimulation = new SimpleButton();

		// Token: 0x040007A3 RID: 1955
		[EditableScriptComponentVariable(true, "Test Collision")]
		public SimpleButton _testCollision = new SimpleButton();

		// Token: 0x040007A4 RID: 1956
		private Vec2 _currSwing;

		// Token: 0x040007A5 RID: 1957
		private Vec2 _prevSwing;

		// Token: 0x040007A6 RID: 1958
		private Vec2 _swingVelocity;

		// Token: 0x040007A7 RID: 1959
		private float _minLimitXRotation;

		// Token: 0x040007A8 RID: 1960
		private Vec3 _accumulatedAcceleration = Vec3.Zero;

		// Token: 0x040007A9 RID: 1961
		private WeakGameEntity _swingingEntity = WeakGameEntity.Invalid;

		// Token: 0x040007AA RID: 1962
		private Vec3 _parentPrevVelocity = Vec3.Zero;

		// Token: 0x040007AB RID: 1963
		private MatrixFrame _frameWrtDynamicRoot = MatrixFrame.Identity;

		// Token: 0x040007AC RID: 1964
		private Scene _ownerSceneCached;
	}
}
