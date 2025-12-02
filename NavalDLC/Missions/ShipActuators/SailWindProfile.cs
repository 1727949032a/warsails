using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000090 RID: 144
	public class SailWindProfile
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0004284C File Offset: 0x00040A4C
		public static SailWindProfile Instance
		{
			get
			{
				return SailWindProfile._instance;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00042853 File Offset: 0x00040A53
		public static bool IsSailWindProfileInitialized
		{
			get
			{
				return SailWindProfile._instance != null;
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0004285D File Offset: 0x00040A5D
		public static void InitializeProfile()
		{
			SailWindProfile._instance = new SailWindProfile();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00042869 File Offset: 0x00040A69
		public static void InitializeProfileForEditor()
		{
			if (SailWindProfile._instance == null)
			{
				SailWindProfile._instance = new SailWindProfile();
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0004287C File Offset: 0x00040A7C
		public static void FinalizeProfile()
		{
			SailWindProfile._instance.Destroy();
			SailWindProfile._instance = null;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00042890 File Offset: 0x00040A90
		private void FillSailProfiles()
		{
			ValueTuple<float, float>[] array = this.GenerateSquareSailWindProfile();
			this._sailWindProfiles[0] = array;
			ValueTuple<float, float>[] array2 = this.GenerateLateenSailWindProfile();
			this._sailWindProfiles[1] = array2;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000428BD File Offset: 0x00040ABD
		private SailWindProfile()
		{
			this._sailWindProfiles = new ValueTuple<float, float>[2][];
			this.FillSailProfiles();
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000428D8 File Offset: 0x00040AD8
		private void Destroy()
		{
			for (int i = 0; i < 2; i++)
			{
				this._sailWindProfiles[i] = null;
			}
			this._sailWindProfiles = null;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00042901 File Offset: 0x00040B01
		public float ComputeSailThrustValue(SailType sailType, Vec2 sailDir, Vec2 desiredThrustDir, Vec2 windDir)
		{
			return Vec2.DotProduct(this.GetSailForceCoefficients(sailType, sailDir, windDir), desiredThrustDir);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00042914 File Offset: 0x00040B14
		public Vec2 GetMaximumSailForceCoefficients(SailType sailType)
		{
			float num = -3.1415927f;
			float num2 = -3.1415927f;
			Vec2 result;
			result..ctor(0f, 0f);
			float num3 = 0.17453292f;
			for (int i = 0; i < 36; i++)
			{
				Vec2 vec;
				vec..ctor(MathF.Cos(num), MathF.Sin(num));
				for (int j = 0; j < 36; j++)
				{
					Vec2 vec2;
					vec2..ctor(MathF.Cos(num2), MathF.Sin(num2));
					float angleOfAttack = SailWindProfile.GetAngleOfAttack(vec, vec2);
					ValueTuple<float, float> sailCoefs = this.GetSailCoefs(angleOfAttack, sailType);
					Vec2 vec3 = vec2.LeftVec();
					Vec2 vec4 = vec2 * sailCoefs.Item1 + vec3 * sailCoefs.Item2;
					if (vec4.LengthSquared >= result.LengthSquared)
					{
						result = vec4;
					}
					num2 += num3;
				}
				num += num3;
			}
			return result;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000429F0 File Offset: 0x00040BF0
		public Vec2 GetSailForceCoefficients(SailType sailType, Vec2 sailDir, Vec2 windDir)
		{
			float angleOfAttack = SailWindProfile.GetAngleOfAttack(sailDir, windDir);
			ValueTuple<float, float> sailCoefs = this.GetSailCoefs(angleOfAttack, sailType);
			Vec2 vec = windDir.LeftVec();
			return windDir * sailCoefs.Item1 + vec * sailCoefs.Item2;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00042A38 File Offset: 0x00040C38
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		public ValueTuple<float, float> GetSailCoefs(float angleOfAttackInRadians, SailType sailType)
		{
			float num = ((angleOfAttackInRadians < 0f) ? (angleOfAttackInRadians + 6.2831855f) : angleOfAttackInRadians) * 57.29578f;
			int num2 = (int)(num / 10f) % 36;
			int num3 = (num2 + 1) % 36;
			ValueTuple<float, float>[] array = this._sailWindProfiles[sailType];
			float num4 = num % 10f / 10f;
			float item = (1f - num4) * array[num2].Item1 + num4 * array[num3].Item1;
			float item2 = (1f - num4) * array[num2].Item2 + num4 * array[num3].Item2;
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00042AD8 File Offset: 0x00040CD8
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[] GenerateLateenSailWindProfile()
		{
			return new ValueTuple<float, float>[]
			{
				new ValueTuple<float, float>(0.02f, 0f),
				new ValueTuple<float, float>(0.06f, 0.08f),
				new ValueTuple<float, float>(0.08f, 0.12f),
				new ValueTuple<float, float>(0.12f, 0.1f),
				new ValueTuple<float, float>(0.13f, 0.08f),
				new ValueTuple<float, float>(0.17f, 0.06f),
				new ValueTuple<float, float>(0.28f, 0.04f),
				new ValueTuple<float, float>(0.41f, 0.03f),
				new ValueTuple<float, float>(0.46f, 0.02f),
				new ValueTuple<float, float>(0.6f, 0f),
				new ValueTuple<float, float>(0.46f, -0.02f),
				new ValueTuple<float, float>(0.41f, -0.03f),
				new ValueTuple<float, float>(0.28f, -0.04f),
				new ValueTuple<float, float>(0.17f, -0.06f),
				new ValueTuple<float, float>(0.13f, -0.08f),
				new ValueTuple<float, float>(0.12f, -0.1f),
				new ValueTuple<float, float>(0.08f, -0.12f),
				new ValueTuple<float, float>(0.06f, -0.08f),
				new ValueTuple<float, float>(0.02f, 0f),
				new ValueTuple<float, float>(0.06f, 0.12f),
				new ValueTuple<float, float>(0.08f, 0.38f),
				new ValueTuple<float, float>(0.14f, 0.36f),
				new ValueTuple<float, float>(0.26f, 0.24f),
				new ValueTuple<float, float>(0.34f, 0.16f),
				new ValueTuple<float, float>(0.56f, 0.12f),
				new ValueTuple<float, float>(0.82f, 0.09f),
				new ValueTuple<float, float>(0.92f, 0.03f),
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.92f, -0.03f),
				new ValueTuple<float, float>(0.82f, -0.09f),
				new ValueTuple<float, float>(0.56f, -0.12f),
				new ValueTuple<float, float>(0.34f, -0.16f),
				new ValueTuple<float, float>(0.26f, -0.24f),
				new ValueTuple<float, float>(0.14f, -0.36f),
				new ValueTuple<float, float>(0.08f, -0.38f),
				new ValueTuple<float, float>(0.06f, -0.12f)
			};
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00042E20 File Offset: 0x00041020
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[] GenerateSquareSailWindProfile()
		{
			return new ValueTuple<float, float>[]
			{
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.94f, -0.03f),
				new ValueTuple<float, float>(0.86f, -0.09f),
				new ValueTuple<float, float>(0.72f, -0.12f),
				new ValueTuple<float, float>(0.52f, -0.16f),
				new ValueTuple<float, float>(0.36f, -0.24f),
				new ValueTuple<float, float>(0.32f, -0.36f),
				new ValueTuple<float, float>(0.18f, -0.38f),
				new ValueTuple<float, float>(0.06f, -0.12f),
				new ValueTuple<float, float>(0.04f, --0f),
				new ValueTuple<float, float>(0.06f, 0.03f),
				new ValueTuple<float, float>(0.18f, 0.07f),
				new ValueTuple<float, float>(0.32f, 0.1f),
				new ValueTuple<float, float>(0.36f, 0.13f),
				new ValueTuple<float, float>(0.52f, 0.13f),
				new ValueTuple<float, float>(0.72f, 0.1f),
				new ValueTuple<float, float>(0.86f, 0.07f),
				new ValueTuple<float, float>(0.94f, 0.03f),
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.94f, -0.03f),
				new ValueTuple<float, float>(0.86f, -0.07f),
				new ValueTuple<float, float>(0.72f, -0.1f),
				new ValueTuple<float, float>(0.52f, -0.13f),
				new ValueTuple<float, float>(0.36f, -0.13f),
				new ValueTuple<float, float>(0.32f, -0.1f),
				new ValueTuple<float, float>(0.18f, -0.07f),
				new ValueTuple<float, float>(0.06f, -0.03f),
				new ValueTuple<float, float>(0.04f, 0f),
				new ValueTuple<float, float>(0.06f, 0.12f),
				new ValueTuple<float, float>(0.18f, 0.38f),
				new ValueTuple<float, float>(0.32f, 0.36f),
				new ValueTuple<float, float>(0.36f, 0.24f),
				new ValueTuple<float, float>(0.52f, 0.16f),
				new ValueTuple<float, float>(0.72f, 0.12f),
				new ValueTuple<float, float>(0.86f, 0.09f),
				new ValueTuple<float, float>(0.94f, 0.03f)
			};
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00043168 File Offset: 0x00041368
		public static float GetAngleOfAttack(in Vec2 sailDir, in Vec2 windDir)
		{
			Vec2 vec = sailDir;
			Vec3 vec2 = vec.ToVec3(0f);
			vec = windDir;
			Vec3 vec3 = Vec3.CrossProduct(vec2, vec.ToVec3(0f));
			float num = Vec2.DotProduct(sailDir, windDir);
			return MathF.Atan2(vec3.z, num);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000431BD File Offset: 0x000413BD
		public static float NormalizeThrustValue(float thrustValue, float minThrustValue, float maxThrustValue)
		{
			if (maxThrustValue == minThrustValue)
			{
				return 0f;
			}
			return (thrustValue - minThrustValue) / (maxThrustValue - minThrustValue);
		}

		// Token: 0x040005B1 RID: 1457
		private const int BinCount = 36;

		// Token: 0x040005B2 RID: 1458
		private const float BinAngleInDegrees = 10f;

		// Token: 0x040005B3 RID: 1459
		private static SailWindProfile _instance;

		// Token: 0x040005B4 RID: 1460
		[TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[][] _sailWindProfiles;
	}
}
