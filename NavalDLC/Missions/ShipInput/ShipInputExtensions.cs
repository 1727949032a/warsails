using System;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x02000083 RID: 131
	public static class ShipInputExtensions
	{
		// Token: 0x060008ED RID: 2285 RVA: 0x0003D38E File Offset: 0x0003B58E
		public static RowerLateralInput OppositeDirection(this RowerLateralInput input)
		{
			if (input == RowerLateralInput.Left)
			{
				return RowerLateralInput.Right;
			}
			if (input == RowerLateralInput.Right)
			{
				return RowerLateralInput.Left;
			}
			return input;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0003D39D File Offset: 0x0003B59D
		public static float RudderLateralInputOppositeDirection(float input)
		{
			return -input;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0003D3A1 File Offset: 0x0003B5A1
		public static float ToRudderInput(this RowerLateralInput input)
		{
			switch (input)
			{
			case RowerLateralInput.Right:
				return 1f;
			case RowerLateralInput.Left:
				return -1f;
			case RowerLateralInput.Stop:
				return 0f;
			}
			return 0f;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		public static SailInput Lower(this SailInput input, bool hasHybridSails = false)
		{
			int num = Math.Min((int)(input + 1), 2);
			if (num == 1 && !hasHybridSails)
			{
				num = Math.Min(num + 1, 2);
			}
			return (SailInput)num;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0003D400 File Offset: 0x0003B600
		public static SailInput Raise(this SailInput input, bool hasHybridSails = false)
		{
			int num = Math.Max(input - SailInput.SquareSailsRaised, 0);
			if (num == 1 && !hasHybridSails)
			{
				num = Math.Max(num - 1, 0);
			}
			return (SailInput)num;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0003D42C File Offset: 0x0003B62C
		public static SailInput Min(this SailInput input, bool hasHybridSails = false)
		{
			for (;;)
			{
				SailInput sailInput = input.Lower(hasHybridSails);
				if (sailInput == input)
				{
					break;
				}
				input = sailInput;
			}
			return input;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0003D44C File Offset: 0x0003B64C
		public static SailInput Max(this SailInput input, bool hasHybridSails = false)
		{
			for (;;)
			{
				SailInput sailInput = input.Raise(hasHybridSails);
				if (sailInput == input)
				{
					break;
				}
				input = sailInput;
			}
			return input;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0003D46B File Offset: 0x0003B66B
		public static bool IsMin(this SailInput input)
		{
			return input == input.Lower(false);
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0003D477 File Offset: 0x0003B677
		public static bool IsMax(this SailInput input)
		{
			return input == input.Raise(false);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0003D484 File Offset: 0x0003B684
		public static string ToShortText(this RowerLongitudinalInput input)
		{
			if (input != RowerLongitudinalInput.None)
			{
				return input.ToString()[0].ToString() ?? "";
			}
			return "-";
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0003D4C0 File Offset: 0x0003B6C0
		public static string ToShortText(this RowerLateralInput input)
		{
			if (input != RowerLateralInput.None)
			{
				return input.ToString()[0].ToString() ?? "";
			}
			return "-";
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0003D4FA File Offset: 0x0003B6FA
		public static string RudderLateralInputToShortText(float input)
		{
			return input.ToString();
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003D504 File Offset: 0x0003B704
		public static string ToShortText(this SailInput input)
		{
			return input.ToString()[0].ToString() ?? "";
		}
	}
}
