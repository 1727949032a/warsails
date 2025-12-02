using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000154 RID: 340
	public class NavalStormriderCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060015D2 RID: 5586 RVA: 0x000945C0 File Offset: 0x000927C0
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.OnHourlyTick));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.TickEvent));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00094614 File Offset: 0x00092814
		private void TickEvent(float deltaTime)
		{
			if (this._playerLastStormEnterTime.ElapsedDaysUntilNow > 1f || this._playerLastStormEnterTime == CampaignTime.Never)
			{
				foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
				{
					if (MobileParty.MainParty.Position.DistanceSquared(storm.CurrentPosition) <= storm.EffectRadius * storm.EffectRadius)
					{
						this._playerLastStormEnterTime = CampaignTime.Now;
						NavalStormriderCampaignBehaviour.AddXpToTroops(MobileParty.MainParty, MathF.Round(NavalPerks.Shipmaster.Stormrider.PrimaryBonus));
					}
				}
			}
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000946DC File Offset: 0x000928DC
		private void OnHourlyTick()
		{
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(storm.CurrentPosition, storm.EffectRadius);
				MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
				while (mobileParty != null)
				{
					if (mobileParty == MobileParty.MainParty)
					{
						mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
					}
					else
					{
						if (mobileParty.IsCurrentlyAtSea && mobileParty.MapEvent == null && (!this._partiesEnteredStorm.ContainsKey(mobileParty) || this._partiesEnteredStorm[mobileParty].ElapsedDaysUntilNow > 1f))
						{
							this.OnPartyEnteredStorm(mobileParty);
						}
						mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
					}
				}
			}
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000947B4 File Offset: 0x000929B4
		private void OnPartyEnteredStorm(MobileParty party)
		{
			if (party.HasPerk(NavalPerks.Shipmaster.Stormrider, false))
			{
				this._partiesEnteredStorm[party] = CampaignTime.Now;
				NavalStormriderCampaignBehaviour.AddXpToTroops(party, MathF.Round(NavalPerks.Shipmaster.Stormrider.PrimaryBonus));
			}
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000947EC File Offset: 0x000929EC
		private static void AddXpToTroops(MobileParty party, int amount)
		{
			TroopRoster memberRoster = party.MemberRoster;
			for (int i = 0; i < memberRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = memberRoster.GetElementCopyAtIndex(i);
				int val;
				if (!elementCopyAtIndex.Character.IsHero && MobilePartyHelper.CanTroopGainXp(party.Party, elementCopyAtIndex.Character, ref val))
				{
					int num = Math.Min(val, amount);
					memberRoster.AddXpToTroopAtIndex(i, num);
				}
			}
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x0009484D File Offset: 0x00092A4D
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase party)
		{
			this._partiesEnteredStorm.Remove(mobileParty);
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x0009485C File Offset: 0x00092A5C
		private void DoCleanUp()
		{
			List<MobileParty> list = new List<MobileParty>();
			foreach (KeyValuePair<MobileParty, CampaignTime> keyValuePair in this._partiesEnteredStorm)
			{
				if (keyValuePair.Value.ElapsedDaysUntilNow > 1f)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (MobileParty key in list)
			{
				this._partiesEnteredStorm.Remove(key);
			}
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00094918 File Offset: 0x00092B18
		public override void SyncData(IDataStore dataStore)
		{
			this.DoCleanUp();
			dataStore.SyncData<Dictionary<MobileParty, CampaignTime>>("_partiesEnteredStorm", ref this._partiesEnteredStorm);
			dataStore.SyncData<CampaignTime>("_playerLastStormEnterTime", ref this._playerLastStormEnterTime);
		}

		// Token: 0x04000AFE RID: 2814
		private Dictionary<MobileParty, CampaignTime> _partiesEnteredStorm = new Dictionary<MobileParty, CampaignTime>();

		// Token: 0x04000AFF RID: 2815
		private CampaignTime _playerLastStormEnterTime = CampaignTime.Never;
	}
}
