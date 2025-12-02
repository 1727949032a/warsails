using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000103 RID: 259
	public class NavalDLCHeroAgentLocationModel : HeroAgentLocationModel
	{
		// Token: 0x0600122E RID: 4654 RVA: 0x00081CC0 File Offset: 0x0007FEC0
		public override Location GetLocationForHero(Hero hero, Settlement settlement, out HeroAgentLocationModel.HeroLocationDetail heroSpawnDetail)
		{
			if (NavalStorylineData.IsNavalStorylineHero(hero))
			{
				if (NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5) && hero == NavalStorylineData.Gangradir && settlement.IsVillage && hero.Occupation == 31)
				{
					heroSpawnDetail = 6;
					return settlement.LocationComplex.GetLocationWithId("village_center");
				}
				heroSpawnDetail = 2;
				if (NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.None) && hero == NavalStorylineData.Purig && !hero.IsDead)
				{
					return settlement.LocationComplex.GetLocationWithId("tavern");
				}
				return settlement.LocationComplex.GetLocationWithId("port");
			}
			else
			{
				if (NavalStorylineData.IsNavalStoryLineActive())
				{
					heroSpawnDetail = 0;
					return null;
				}
				return base.BaseModel.GetLocationForHero(hero, settlement, ref heroSpawnDetail);
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00081D62 File Offset: 0x0007FF62
		public override bool WillBeListedInOverlay(LocationCharacter locationCharacter)
		{
			return (NavalStorylineData.IsNavalStoryLineActive() && locationCharacter.Character.IsHero && NavalStorylineData.IsNavalStorylineHero(locationCharacter.Character.HeroObject)) || base.BaseModel.WillBeListedInOverlay(locationCharacter);
		}
	}
}
