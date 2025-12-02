using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B1 RID: 177
	public class ShipFireBallista : ShipBallista
	{
		// Token: 0x06000D24 RID: 3364 RVA: 0x0006520A File Offset: 0x0006340A
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.FireBallista;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00065214 File Offset: 0x00063414
		public override float ProcessTargetValue(float baseValue, TargetFlags flags)
		{
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 64))
			{
				return -1000f;
			}
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 512))
			{
				baseValue *= 2f;
			}
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 2))
			{
				baseValue *= 2f;
			}
			if (Extensions.HasAnyFlag<TargetFlags>(flags, 128))
			{
				baseValue *= 1000f;
			}
			return baseValue;
		}
	}
}
