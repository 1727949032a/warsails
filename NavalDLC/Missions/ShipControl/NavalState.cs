using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x02000087 RID: 135
	public struct NavalState
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0003E848 File Offset: 0x0003CA48
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0003E850 File Offset: 0x0003CA50
		public float Orientation
		{
			get
			{
				return this._orientation;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0003E858 File Offset: 0x0003CA58
		public Vec2 Direction
		{
			get
			{
				return Vec2.FromRotation(this._orientation);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0003E865 File Offset: 0x0003CA65
		public float Speed
		{
			get
			{
				return this._speed;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0003E86D File Offset: 0x0003CA6D
		public static NavalState Zero
		{
			get
			{
				return new NavalState(ref Vec2.Zero, 0f, 0f);
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0003E883 File Offset: 0x0003CA83
		public NavalState(in Vec2 position, float orientation, float speed = 0f)
		{
			this._position = position;
			this._orientation = MBMath.WrapAngle(orientation);
			this._speed = speed;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0003E8A4 File Offset: 0x0003CAA4
		public NavalState(in Vec2 position, in Vec2 direction, float speed = 0f)
		{
			this._position = position;
			Vec2 vec = direction;
			this._orientation = vec.RotationInRadians;
			this._speed = speed;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0003E8D8 File Offset: 0x0003CAD8
		public NavalState(in Vec2 position)
		{
			this._position = position;
			this._orientation = 0f;
			this._speed = 0f;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0003E8FC File Offset: 0x0003CAFC
		public static NavalState operator +(in NavalState state, in NavalVec vector)
		{
			Vec2 position = state._position;
			NavalVec navalVec = vector;
			Vec2 vec = position + navalVec.DeltaPosition;
			float orientation = state._orientation;
			navalVec = vector;
			float orientation2 = orientation + navalVec.DeltaOrientation;
			NavalState navalState = state;
			float speed = navalState.Speed;
			navalVec = vector;
			float speed2 = speed + navalVec.DeltaSpeed;
			return new NavalState(ref vec, orientation2, speed2);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0003E964 File Offset: 0x0003CB64
		public static NavalState operator -(in NavalState state, in NavalVec vector)
		{
			Vec2 position = state._position;
			NavalVec navalVec = vector;
			Vec2 vec = position - navalVec.DeltaPosition;
			float orientation = state._orientation;
			navalVec = vector;
			float orientation2 = orientation - navalVec.DeltaOrientation;
			NavalState navalState = state;
			float speed = navalState.Speed;
			navalVec = vector;
			float speed2 = speed - navalVec.DeltaSpeed;
			return new NavalState(ref vec, orientation2, speed2);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0003E9CC File Offset: 0x0003CBCC
		public static NavalVec operator -(in NavalState toState, in NavalState fromState)
		{
			Vec2 vec = toState._position - fromState._position;
			float smallestDifferenceBetweenTwoAngles = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngle(fromState._orientation), MBMath.WrapAngle(toState._orientation));
			NavalState navalState = toState;
			float speed = navalState.Speed;
			navalState = fromState;
			float deltaSpeed = speed - navalState.Speed;
			return new NavalVec(ref vec, smallestDifferenceBetweenTwoAngles, deltaSpeed);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0003EA30 File Offset: 0x0003CC30
		public void SetTargetDirection(in Vec2 targetDirection)
		{
			Vec2 vec = targetDirection;
			this._orientation = vec.RotationInRadians;
		}

		// Token: 0x0400054E RID: 1358
		private Vec2 _position;

		// Token: 0x0400054F RID: 1359
		private float _orientation;

		// Token: 0x04000550 RID: 1360
		private float _speed;
	}
}
