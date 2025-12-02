using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200014D RID: 333
	public class NavalFishingCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x0600158A RID: 5514 RVA: 0x000923F8 File Offset: 0x000905F8
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnDailyTickSettlement));
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00092428 File Offset: 0x00090628
		private void OnDailyTickSettlement(Settlement settlement)
		{
			if (settlement.IsVillage && settlement.Village.TradeBound != null)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, false, null);
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.NightRaider, settlement.Village.TradeBound.Town, ref explainedNumber);
				if (explainedNumber.RoundedResultNumber > 0)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("fish");
					int roundedResultNumber = explainedNumber.RoundedResultNumber;
					settlement.Village.Owner.ItemRoster.AddToCounts(@object, roundedResultNumber);
					CampaignEventDispatcher.Instance.OnItemProduced(@object, settlement.Village.Owner.Settlement, roundedResultNumber);
				}
			}
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x000924D0 File Offset: 0x000906D0
		private void OnHourlyTickParty(MobileParty party)
		{
			if (party.IsCurrentlyAtSea)
			{
				float num = 0f;
				if (party.HasPerk(NavalPerks.Shipmaster.MasterAngler, false))
				{
					num += NavalPerks.Shipmaster.MasterAngler.PrimaryBonus;
				}
				if (MBRandom.RandomFloat < num)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("fish");
					party.ItemRoster.AddToCounts(@object, 1);
				}
			}
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0009252C File Offset: 0x0009072C
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
