using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000151 RID: 337
	public class NavalNimbleSurgeCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060015BD RID: 5565 RVA: 0x00093DBF File Offset: 0x00091FBF
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00093DEF File Offset: 0x00091FEF
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			this._lastTimeEntered.Remove(mobileParty);
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x00093DFE File Offset: 0x00091FFE
		public override void SyncData(IDataStore dataStore)
		{
			this.DoCleanUp();
			dataStore.SyncData<Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>>>("_lastTimeEntered", ref this._lastTimeEntered);
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00093E18 File Offset: 0x00092018
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && mobileParty.HasNavalNavigationCapability && settlement.IsFortification && settlement.Town.Governor != null && settlement.Town.BuildingsInProgress.Count > 0)
			{
				Town town = settlement.Town;
				if (town.Governor.GetPerkValue(NavalPerks.Shipmaster.NimbleSurge) && (!this._lastTimeEntered.ContainsKey(mobileParty) || !this._lastTimeEntered[mobileParty].ContainsKey(settlement) || this._lastTimeEntered[mobileParty][settlement].ElapsedDaysUntilNow > 1f))
				{
					if (!this._lastTimeEntered.ContainsKey(mobileParty))
					{
						this._lastTimeEntered[mobileParty] = new Dictionary<Settlement, CampaignTime>();
					}
					this._lastTimeEntered[mobileParty][settlement] = CampaignTime.Now;
					town.CurrentBuilding.BuildingProgress += 1f;
					BuildingHelper.CheckIfBuildingIsComplete(town.CurrentBuilding);
				}
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00093F2C File Offset: 0x0009212C
		private void DoCleanUp()
		{
			foreach (KeyValuePair<MobileParty, Dictionary<Settlement, CampaignTime>> keyValuePair in this._lastTimeEntered)
			{
				List<Settlement> list = new List<Settlement>();
				foreach (KeyValuePair<Settlement, CampaignTime> keyValuePair2 in keyValuePair.Value)
				{
					if (keyValuePair2.Value.ElapsedDaysUntilNow > 1f)
					{
						list.Add(keyValuePair2.Key);
					}
				}
				foreach (Settlement key in list)
				{
					keyValuePair.Value.Remove(key);
				}
			}
			List<MobileParty> list2 = new List<MobileParty>();
			foreach (KeyValuePair<MobileParty, Dictionary<Settlement, CampaignTime>> keyValuePair3 in this._lastTimeEntered)
			{
				if (this._lastTimeEntered[keyValuePair3.Key] == null || this._lastTimeEntered[keyValuePair3.Key].Count == 0)
				{
					list2.Add(keyValuePair3.Key);
				}
			}
			foreach (MobileParty key2 in list2)
			{
				this._lastTimeEntered.Remove(key2);
			}
		}

		// Token: 0x04000AFC RID: 2812
		private Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>> _lastTimeEntered = new Dictionary<MobileParty, Dictionary<Settlement, CampaignTime>>();
	}
}
