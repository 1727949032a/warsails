using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC
{
	// Token: 0x02000015 RID: 21
	public interface INavalMapSceneWrapper
	{
		// Token: 0x060000E4 RID: 228
		List<ValueTuple<CampaignVec2, float>> GetSpawnPoints(string tag);

		// Token: 0x060000E5 RID: 229
		CampaignVec2 GetDropOffLocation(Village village);

		// Token: 0x060000E6 RID: 230
		Dictionary<Village, CampaignVec2> GetAllDropOffLocations();

		// Token: 0x060000E7 RID: 231
		Vec2 GetWindAtPosition(Vec2 position);

		// Token: 0x060000E8 RID: 232
		void Tick(float dt);
	}
}
