using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000104 RID: 260
	public class NavalDLCIncidentModel : IncidentModel
	{
		// Token: 0x06001231 RID: 4657 RVA: 0x00081DA0 File Offset: 0x0007FFA0
		public override float GetIncidentTriggerGlobalProbability()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerGlobalProbability();
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00081DBA File Offset: 0x0007FFBA
		public override float GetIncidentTriggerProbabilityDuringSiege()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerProbabilityDuringSiege();
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00081DD4 File Offset: 0x0007FFD4
		public override float GetIncidentTriggerProbabilityDuringWait()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerProbabilityDuringWait();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00081DEE File Offset: 0x0007FFEE
		public override CampaignTime GetMaxGlobalCooldownTime()
		{
			return base.BaseModel.GetMaxGlobalCooldownTime();
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00081DFB File Offset: 0x0007FFFB
		public override CampaignTime GetMinGlobalCooldownTime()
		{
			return base.BaseModel.GetMinGlobalCooldownTime();
		}
	}
}
