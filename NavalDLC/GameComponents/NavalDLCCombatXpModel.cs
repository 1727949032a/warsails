using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000100 RID: 256
	public class NavalDLCCombatXpModel : CombatXpModel
	{
		// Token: 0x0600120D RID: 4621 RVA: 0x000816BC File Offset: 0x0007F8BC
		public override SkillObject GetSkillForWeapon(WeaponComponentData weapon, bool isSiegeEngineHit)
		{
			return base.BaseModel.GetSkillForWeapon(weapon, isSiegeEngineHit);
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x000816CC File Offset: 0x0007F8CC
		public override ExplainedNumber GetXpFromHit(CharacterObject attackerTroop, CharacterObject captain, CharacterObject attackedTroop, PartyBase attackerParty, int damage, bool isFatal, CombatXpModel.MissionTypeEnum missionType)
		{
			ExplainedNumber xpFromHit = base.BaseModel.GetXpFromHit(attackerTroop, captain, attackedTroop, attackerParty, damage, isFatal, missionType);
			if (((attackerParty != null) ? attackerParty.MapEvent : null) != null)
			{
				if (attackerParty.MapEvent.IsNavalMapEvent && attackerTroop.IsHero && attackerTroop.HeroObject.CompanionOf != null && attackerParty.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.NavalFightingTraining, attackerParty.MobileParty, true, ref xpFromHit, false);
				}
				Hero leaderHero = attackerParty.LeaderHero;
				bool flag;
				if (leaderHero == null)
				{
					flag = (null != null);
				}
				else
				{
					Clan clan = leaderHero.Clan;
					flag = (((clan != null) ? clan.Kingdom : null) != null);
				}
				if (flag && attackerParty.LeaderHero.Clan.Kingdom.HasPolicy(NavalPolicies.FraternalFleetDoctrine))
				{
					xpFromHit.AddFactor(-0.15f, NavalPolicies.FraternalFleetDoctrine.Name);
				}
			}
			return xpFromHit;
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00081799 File Offset: 0x0007F999
		public override float GetXpMultiplierFromShotDifficulty(float shotDifficulty)
		{
			return base.BaseModel.GetXpMultiplierFromShotDifficulty(shotDifficulty);
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x000817A7 File Offset: 0x0007F9A7
		public override float CaptainRadius
		{
			get
			{
				return base.BaseModel.CaptainRadius;
			}
		}
	}
}
