using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012C RID: 300
	public class NavalSettlementPatrolModel : SettlementPatrolModel
	{
		// Token: 0x06001376 RID: 4982 RVA: 0x00087BA4 File Offset: 0x00085DA4
		public override bool CanSettlementHavePatrolParties(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return settlement.OwnerClan != null && !settlement.OwnerClan.IsRebelClan && settlement.IsTown && settlement.HasPort && settlement.OwnerClan.Kingdom != null && this.HasCoastalEdict(settlement.OwnerClan.Kingdom);
			}
			return base.BaseModel.CanSettlementHavePatrolParties(settlement, naval);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x00087C07 File Offset: 0x00085E07
		public override PartyTemplateObject GetPartyTemplateForPatrolParty(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateNaval;
			}
			return base.BaseModel.GetPartyTemplateForPatrolParty(settlement, naval);
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00087C2C File Offset: 0x00085E2C
		public override CampaignTime GetPatrolPartySpawnDuration(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return CampaignTime.Days(RandomOwnerExtensions.RandomFloatWithSeed(settlement, (uint)CampaignTime.Now.ElapsedMillisecondsUntilNow, 5f, 7f));
			}
			return base.BaseModel.GetPatrolPartySpawnDuration(settlement, naval);
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00087C6D File Offset: 0x00085E6D
		private bool HasCoastalEdict(Kingdom kingdom)
		{
			return kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict);
		}
	}
}
