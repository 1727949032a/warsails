using System;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x0200000F RID: 15
	public struct NavalCustomBattleCompositionData
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00003FCE File Offset: 0x000021CE
		public NavalCustomBattleCompositionData(float rangedPercentage)
		{
			this.RangedPercentage = rangedPercentage;
			this.IsValid = true;
		}

		// Token: 0x0400003D RID: 61
		public readonly bool IsValid;

		// Token: 0x0400003E RID: 62
		public readonly float RangedPercentage;
	}
}
