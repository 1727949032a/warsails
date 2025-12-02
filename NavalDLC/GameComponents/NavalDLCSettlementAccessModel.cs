using System;
using NavalDLC.Storyline;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000117 RID: 279
	public class NavalDLCSettlementAccessModel : SettlementAccessModel
	{
		// Token: 0x060012D5 RID: 4821 RVA: 0x000847BC File Offset: 0x000829BC
		public override bool CanMainHeroAccessLocation(Settlement settlement, string locationId, out bool disableOption, out TextObject disabledText)
		{
			if (locationId.Equals("center"))
			{
				if (NavalStorylineData.IsNavalStoryLineActive())
				{
					disableOption = true;
					disabledText = new TextObject("{=ILnr9eCQ}Door is locked!", null);
					return false;
				}
			}
			else if (locationId == "port")
			{
				if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)) && Mission.Current != null)
				{
					disableOption = true;
					disabledText = new TextObject("{=UjERCi2F}This feature is disabled.", null);
					return false;
				}
				disableOption = false;
				disabledText = null;
				return true;
			}
			return base.BaseModel.CanMainHeroAccessLocation(settlement, locationId, ref disableOption, ref disabledText);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00084857 File Offset: 0x00082A57
		public override void CanMainHeroEnterSettlement(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterSettlement(settlement, ref accessDetails);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00084866 File Offset: 0x00082A66
		public override void CanMainHeroEnterLordsHall(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterLordsHall(settlement, ref accessDetails);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00084875 File Offset: 0x00082A75
		public override void CanMainHeroEnterDungeon(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterDungeon(settlement, ref accessDetails);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00084884 File Offset: 0x00082A84
		public override bool CanMainHeroDoSettlementAction(Settlement settlement, SettlementAccessModel.SettlementAction settlementAction, out bool disableOption, out TextObject disabledText)
		{
			return base.BaseModel.CanMainHeroDoSettlementAction(settlement, settlementAction, ref disableOption, ref disabledText);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00084896 File Offset: 0x00082A96
		public override bool IsRequestMeetingOptionAvailable(Settlement settlement, out bool disableOption, out TextObject disabledText)
		{
			return base.BaseModel.IsRequestMeetingOptionAvailable(settlement, ref disableOption, ref disabledText);
		}
	}
}
