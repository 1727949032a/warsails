using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CF RID: 207
	public class WaveParametersComputerLogic : MissionLogic
	{
		// Token: 0x06000FD1 RID: 4049 RVA: 0x0007406C File Offset: 0x0007226C
		public static WaveParametersComputerLogic.WaterParameters AnalyzeHeightMap(Vec2 waveDirection, Scene scene)
		{
			waveDirection = waveDirection.Normalized();
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = 0f;
			float num4 = 0f;
			List<float> list = new List<float>();
			float num5 = 0f;
			bool flag = false;
			float num6 = 0.15f;
			float num7 = 0f;
			Vec2 vec;
			vec..ctor(num3, num4);
			float num8 = scene.GetWaterLevelAtPosition(vec, true, false);
			for (int i = 0; i < 1000; i++)
			{
				vec += waveDirection * num6;
				Vec2 vec2 = vec + waveDirection * num6;
				float waterLevelAtPosition = scene.GetWaterLevelAtPosition(vec, true, false);
				float waterLevelAtPosition2 = scene.GetWaterLevelAtPosition(vec2, true, false);
				if (waterLevelAtPosition > num8 && waterLevelAtPosition > waterLevelAtPosition2)
				{
					if (flag)
					{
						float item = num7 - num5;
						list.Add(item);
						num5 = num7;
					}
					else
					{
						flag = true;
						num5 = num7;
					}
				}
				num8 = waterLevelAtPosition;
				num7 += num6;
				if (waterLevelAtPosition < num)
				{
					num = waterLevelAtPosition;
				}
				if (waterLevelAtPosition > num2)
				{
					num2 = waterLevelAtPosition;
				}
			}
			float num11;
			if (list.Count >= 1)
			{
				float num9 = 0f;
				foreach (float num10 in list)
				{
					num9 += num10;
				}
				num11 = num9 / (float)list.Count;
			}
			else
			{
				num11 = 80f;
			}
			float amplitude = (num2 - num) * 0.5f;
			float num12 = 6.2831855f / num11;
			float omega = MathF.Sqrt(9.806f * num12);
			return new WaveParametersComputerLogic.WaterParameters
			{
				Amplitude = amplitude,
				Wavelength = num11,
				WaveNumber = num12,
				Omega = omega,
				WaveMax = num2,
				WaveMin = num
			};
		}

		// Token: 0x02000230 RID: 560
		public struct WaterParameters
		{
			// Token: 0x04000F28 RID: 3880
			public float Amplitude;

			// Token: 0x04000F29 RID: 3881
			public float Wavelength;

			// Token: 0x04000F2A RID: 3882
			public float WaveNumber;

			// Token: 0x04000F2B RID: 3883
			public float Omega;

			// Token: 0x04000F2C RID: 3884
			public float WaveMax;

			// Token: 0x04000F2D RID: 3885
			public float WaveMin;
		}
	}
}
