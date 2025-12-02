using System;
using System.Collections.Generic;
using StoryMode;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000F5 RID: 245
	public class NavalDLCBanditDensityModel : BanditDensityModel
	{
		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0007F14B File Offset: 0x0007D34B
		private Clan DeserterClan
		{
			get
			{
				if (this._deserterClan == null)
				{
					this._deserterClan = Clan.FindFirst((Clan x) => x.StringId == "deserters");
				}
				return this._deserterClan;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0007F185 File Offset: 0x0007D385
		public override int NumberOfMinimumBanditPartiesInAHideoutToInfestIt
		{
			get
			{
				return base.BaseModel.NumberOfMinimumBanditPartiesInAHideoutToInfestIt;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0007F192 File Offset: 0x0007D392
		public override int NumberOfMaximumBanditPartiesInEachHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumBanditPartiesInEachHideout;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x0007F19F File Offset: 0x0007D39F
		public override int NumberOfMaximumBanditPartiesAroundEachHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumBanditPartiesAroundEachHideout;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x0007F1AC File Offset: 0x0007D3AC
		public override int NumberOfMinimumBanditTroopsInHideoutMission
		{
			get
			{
				return base.BaseModel.NumberOfMinimumBanditTroopsInHideoutMission;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0007F1BC File Offset: 0x0007D3BC
		public override int NumberOfInitialHideoutsAtEachBanditFaction
		{
			get
			{
				StoryModeManager storyModeManager = StoryModeManager.Current;
				bool flag;
				if (storyModeManager == null)
				{
					flag = false;
				}
				else
				{
					MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
					bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
					bool flag3 = true;
					flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				if (flag)
				{
					return 0;
				}
				return 8;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0007F210 File Offset: 0x0007D410
		public override int NumberOfMaximumHideoutsAtEachBanditFaction
		{
			get
			{
				StoryModeManager storyModeManager = StoryModeManager.Current;
				bool flag;
				if (storyModeManager == null)
				{
					flag = false;
				}
				else
				{
					MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
					bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
					bool flag3 = true;
					flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				if (flag)
				{
					return 0;
				}
				return 9;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0007F262 File Offset: 0x0007D462
		public override int NumberOfMaximumTroopCountForFirstFightInHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumTroopCountForFirstFightInHideout;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0007F26F File Offset: 0x0007D46F
		public override int NumberOfMaximumTroopCountForBossFightInHideout
		{
			get
			{
				return base.BaseModel.NumberOfMaximumTroopCountForBossFightInHideout;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0007F27C File Offset: 0x0007D47C
		public override float SpawnPercentageForFirstFightInHideoutMission
		{
			get
			{
				return base.BaseModel.SpawnPercentageForFirstFightInHideoutMission;
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0007F289 File Offset: 0x0007D489
		public override int GetMaximumTroopCountForHideoutMission(MobileParty party)
		{
			return base.BaseModel.GetMaximumTroopCountForHideoutMission(party);
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0007F298 File Offset: 0x0007D498
		public override bool IsPositionInsideNavalSafeZone(CampaignVec2 position)
		{
			if (position.IsValid() && !position.IsOnLand)
			{
				Settlement item = Campaign.Current.Models.MapDistanceModel.GetClosestEntranceToFace(position.Face, 2).Item1;
				if (Campaign.Current.Models.MapDistanceModel.GetDistance(item, ref position, true, 2) < 15f)
				{
					return true;
				}
				foreach (KeyValuePair<Village, CampaignVec2> keyValuePair in NavalDLCManager.Instance.NavalMapSceneWrapper.GetAllDropOffLocations())
				{
					if (keyValuePair.Value.DistanceSquared(position) < 49f)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0007F368 File Offset: 0x0007D568
		public override int GetMaxSupportedNumberOfLootersForClan(Clan clan)
		{
			StoryModeManager storyModeManager = StoryModeManager.Current;
			bool flag;
			if (storyModeManager == null)
			{
				flag = false;
			}
			else
			{
				MainStoryLine mainStoryLine = storyModeManager.MainStoryLine;
				bool? flag2 = (mainStoryLine != null) ? new bool?(mainStoryLine.IsPlayerInteractionRestricted) : null;
				bool flag3 = true;
				flag = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
			}
			if (flag)
			{
				return 0;
			}
			if (clan.HasNavalNavigationCapability)
			{
				return NavalDLCManager.Instance.NavalMapSceneWrapper.GetSpawnPoints(clan.StringId).Count;
			}
			if (clan.StringId == "looters")
			{
				return 300 - ((this.DeserterClan != null) ? this.DeserterClan.WarPartyComponents.Count : 0);
			}
			return base.BaseModel.GetMaxSupportedNumberOfLootersForClan(clan);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0007F41B File Offset: 0x0007D61B
		public override int GetMinimumTroopCountForHideoutMission(MobileParty party)
		{
			return base.BaseModel.GetMinimumTroopCountForHideoutMission(party);
		}

		// Token: 0x040009EB RID: 2539
		private const float GetNavalSafeZoneRadiusForSettlementPort = 15f;

		// Token: 0x040009EC RID: 2540
		private const float GetNavalSafeZoneRadiusForVillageDropOff = 7f;

		// Token: 0x040009ED RID: 2541
		private Clan _deserterClan;
	}
}
