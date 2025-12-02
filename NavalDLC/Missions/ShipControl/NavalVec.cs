using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x02000088 RID: 136
	public struct NavalVec
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0003EA51 File Offset: 0x0003CC51
		public Vec2 DeltaPosition
		{
			get
			{
				return this._deltaPosition;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0003EA59 File Offset: 0x0003CC59
		public float DeltaOrientation
		{
			get
			{
				return this._deltaOrientation;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0003EA61 File Offset: 0x0003CC61
		public float DeltaSpeed
		{
			get
			{
				return this._deltaSpeed;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0003EA69 File Offset: 0x0003CC69
		public static NavalVec Zero
		{
			get
			{
				return new NavalVec(ref Vec2.Zero, 0f, 0f);
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0003EA7F File Offset: 0x0003CC7F
		public NavalVec(in Vec2 deltaPosition, float deltaRotation, float deltaSpeed = 0f)
		{
			this._deltaPosition = deltaPosition;
			this._deltaOrientation = deltaRotation;
			this._deltaSpeed = deltaSpeed;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0003EA9B File Offset: 0x0003CC9B
		public NavalVec(in Vec2 deltaPosition)
		{
			this._deltaPosition = deltaPosition;
			this._deltaOrientation = 0f;
			this._deltaSpeed = 0f;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0003EABF File Offset: 0x0003CCBF
		public void ClampAngle()
		{
			this._deltaOrientation = MathF.Clamp(this._deltaOrientation, -3.1415927f, 3.1415927f);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0003EADC File Offset: 0x0003CCDC
		public static NavalVec operator +(in NavalVec vec1, in NavalVec vec2)
		{
			NavalVec navalVec = vec1;
			Vec2 deltaPosition = navalVec.DeltaPosition;
			navalVec = vec2;
			Vec2 vec3 = deltaPosition + navalVec.DeltaPosition;
			navalVec = vec1;
			float deltaOrientation = navalVec.DeltaOrientation;
			navalVec = vec2;
			float deltaRotation = deltaOrientation + navalVec.DeltaOrientation;
			navalVec = vec1;
			float deltaSpeed = navalVec.DeltaSpeed;
			navalVec = vec2;
			return new NavalVec(ref vec3, deltaRotation, deltaSpeed + navalVec.DeltaSpeed);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0003EB4C File Offset: 0x0003CD4C
		public static NavalVec operator -(in NavalVec vec1, in NavalVec vec2)
		{
			NavalVec navalVec = vec1;
			Vec2 deltaPosition = navalVec.DeltaPosition;
			navalVec = vec2;
			Vec2 vec3 = deltaPosition - navalVec.DeltaPosition;
			navalVec = vec1;
			float deltaOrientation = navalVec.DeltaOrientation;
			navalVec = vec2;
			float deltaRotation = deltaOrientation - navalVec.DeltaOrientation;
			navalVec = vec1;
			float deltaSpeed = navalVec.DeltaSpeed;
			navalVec = vec2;
			return new NavalVec(ref vec3, deltaRotation, deltaSpeed - navalVec.DeltaSpeed);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0003EBBC File Offset: 0x0003CDBC
		public static NavalVec operator *(in NavalVec vector, float scalar)
		{
			NavalVec navalVec = vector;
			Vec2 vec = navalVec.DeltaPosition * scalar;
			navalVec = vector;
			float deltaRotation = navalVec.DeltaOrientation * scalar;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed * scalar);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0003EC08 File Offset: 0x0003CE08
		public static NavalVec operator *(float scalar, in NavalVec vector)
		{
			NavalVec navalVec = vector;
			Vec2 vec = scalar * navalVec.DeltaPosition;
			navalVec = vector;
			float deltaRotation = scalar * navalVec.DeltaOrientation;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, scalar * navalVec.DeltaSpeed);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0003EC54 File Offset: 0x0003CE54
		public static NavalVec operator *(in Vec3 vector, in NavalVec nVector)
		{
			float x = vector.x;
			NavalVec navalVec = nVector;
			Vec2 vec = x * navalVec.DeltaPosition;
			float y = vector.y;
			navalVec = nVector;
			float deltaRotation = y * navalVec.DeltaOrientation;
			float z = vector.z;
			navalVec = nVector;
			return new NavalVec(ref vec, deltaRotation, z * navalVec.DeltaSpeed);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0003ECAC File Offset: 0x0003CEAC
		public static NavalVec operator *(in NavalVec nVector, in Vec3 vector)
		{
			NavalVec navalVec = nVector;
			Vec2 vec = navalVec.DeltaPosition * vector.x;
			navalVec = nVector;
			float deltaRotation = navalVec.DeltaOrientation * vector.y;
			navalVec = nVector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed * vector.z);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0003ED04 File Offset: 0x0003CF04
		public static NavalVec operator /(in NavalVec vector, float scalar)
		{
			NavalVec navalVec = vector;
			Vec2 vec = navalVec.DeltaPosition / scalar;
			navalVec = vector;
			float deltaRotation = navalVec.DeltaOrientation / scalar;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed / scalar);
		}

		// Token: 0x04000551 RID: 1361
		private Vec2 _deltaPosition;

		// Token: 0x04000552 RID: 1362
		private float _deltaOrientation;

		// Token: 0x04000553 RID: 1363
		private float _deltaSpeed;
	}
}
