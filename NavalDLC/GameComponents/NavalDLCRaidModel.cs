using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000116 RID: 278
	public class NavalDLCRaidModel : RaidModel
	{
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x00084756 File Offset: 0x00082956
		public override int GoldRewardForEachLostHearth
		{
			get
			{
				return base.BaseModel.GoldRewardForEachLostHearth;
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00084764 File Offset: 0x00082964
		public override ExplainedNumber CalculateHitDamage(MapEventSide attackerSide, float settlementHitPoints)
		{
			ExplainedNumber result = base.BaseModel.CalculateHitDamage(attackerSide, settlementHitPoints);
			if (PartyBaseHelper.HasFeat(attackerSide.LeaderParty, NavalCulturalFeats.NordHostileActionSpeedFeat))
			{
				result.AddFactor(NavalCulturalFeats.NordHostileActionSpeedFeat.EffectBonus, null);
			}
			return result;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000847A4 File Offset: 0x000829A4
		public override MBReadOnlyList<ValueTuple<ItemObject, float>> GetCommonLootItemScores()
		{
			return base.BaseModel.GetCommonLootItemScores();
		}
	}
}
