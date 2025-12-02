using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200015A RID: 346
	public class SeaDamageCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x00097458 File Offset: 0x00095658
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.HourlyTickParty));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00097488 File Offset: 0x00095688
		private void Tick(float dt)
		{
			if (SeaDamageCampaignBehavior.DebugSeaDamage)
			{
				foreach (MobileParty mobileParty in MobileParty.All)
				{
					if (mobileParty.IsVisible && mobileParty.CurrentSettlement == null && mobileParty.IsCurrentlyAtSea && mobileParty.Ships.Any<Ship>())
					{
						Ship ship = mobileParty.Ships[0];
						float maxHitPoints = ship.MaxHitPoints;
						float hitPoints = ship.HitPoints;
						(mobileParty.Position.AsVec3() + Vec3.Up * 3.75f).x -= 1f;
						int num = 0;
						float num2 = (float)Campaign.Current.Models.CampaignShipDamageModel.GetHourlyShipDamage(mobileParty, ship);
						if (num2 > 0f)
						{
							num = (int)(ship.HitPoints / ship.MaxHitPoints / num2);
						}
						TerrainType faceGroupIndex = mobileParty.CurrentNavigationFace.FaceGroupIndex;
						string text = faceGroupIndex.ToString();
						string str = string.Format("Max Hitpoints: {0}\nHitpoints: {1}\nSeaworthiness: {2}\nTerrain: {3}\nEffected by: {4}", new object[]
						{
							maxHitPoints,
							hitPoints,
							ship.SeaWorthiness,
							text,
							Campaign.Current.Models.MapWeatherModel.GetWeatherEventInPosition(mobileParty.Position.ToVec2()).ToString()
						});
						if (num > 0)
						{
							str += string.Format("\nEstimated Hours: {0}", num);
						}
						else
						{
							str += "\nEstimated Hours: N/A";
						}
					}
				}
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00097664 File Offset: 0x00095864
		private void HourlyTickParty(MobileParty party)
		{
			if (party.IsActive && party.IsCurrentlyAtSea && !party.IsInRaftState && party.MapEvent == null)
			{
				for (int i = party.Ships.Count - 1; i >= 0; i--)
				{
					float num = (float)Campaign.Current.Models.CampaignShipDamageModel.GetHourlyShipDamage(party, party.Ships[i]);
					if (num > 0f)
					{
						float num2;
						party.Ships[i].OnShipDamaged(num, null, ref num2);
					}
				}
				if (party.HasPerk(NavalPerks.Shipmaster.MasterAndCommander, false))
				{
					SeaDamageCampaignBehavior.AddXpToTroops(party, MathF.Round(NavalPerks.Shipmaster.MasterAndCommander.PrimaryBonus));
				}
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00097718 File Offset: 0x00095918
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

		// Token: 0x06001658 RID: 5720 RVA: 0x00097779 File Offset: 0x00095979
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000B0D RID: 2829
		public static bool DebugSeaDamage;
	}
}
