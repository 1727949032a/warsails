using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC
{
	// Token: 0x02000013 RID: 19
	public class FishingPartyComponent : VillagerPartyComponent
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000651A File Offset: 0x0000471A
		public static MobileParty CreateFishingParty(string stringId, Village village)
		{
			return MobileParty.CreateParty(stringId, new FishingPartyComponent(village));
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006528 File Offset: 0x00004728
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00006530 File Offset: 0x00004730
		public bool IsFishing
		{
			get
			{
				return this._isFishing;
			}
			set
			{
				if (this._isFishing != value)
				{
					this._isFishing = value;
					if (this._isFishing)
					{
						this.FishingWaitStartTime = CampaignTime.Now;
						return;
					}
					this.FishingWaitStartTime = CampaignTime.Never;
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00006561 File Offset: 0x00004761
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00006569 File Offset: 0x00004769
		public bool IsRoaming
		{
			get
			{
				return this._isRoaming;
			}
			set
			{
				if (this._isRoaming != value)
				{
					this._isRoaming = value;
					if (this._isRoaming)
					{
						this.RoamingStartTime = CampaignTime.Now;
						return;
					}
					this.RoamingStartTime = CampaignTime.Never;
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000659A File Offset: 0x0000479A
		// (set) Token: 0x060000CF RID: 207 RVA: 0x000065A2 File Offset: 0x000047A2
		[SaveableProperty(3)]
		public CampaignTime FishingWaitStartTime { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000065AB File Offset: 0x000047AB
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x000065B3 File Offset: 0x000047B3
		[SaveableProperty(4)]
		public CampaignTime RoamingStartTime { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000065BC File Offset: 0x000047BC
		public override TextObject Name
		{
			get
			{
				if (this._cachedName == null)
				{
					this._cachedName = new TextObject("{=a9TivyGv}Fishers of {VILLAGE_NAME}", null);
					this._cachedName.SetTextVariable("VILLAGE_NAME", base.Village.Name);
				}
				return this._cachedName;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000660A File Offset: 0x0000480A
		protected FishingPartyComponent(Village village) : base(village, null)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006614 File Offset: 0x00004814
		protected override void OnMobilePartySetOnCreation()
		{
			base.MobileParty.Aggressiveness = 0f;
			base.MobileParty.InitializePartyTrade(0);
			PartyTemplateObject fishingPartyTemplate = base.Village.Settlement.Culture.FishingPartyTemplate;
			CampaignVec2 campaignVec = base.Village.DropOffLocation();
			base.MobileParty.InitializeMobilePartyAroundPosition(fishingPartyTemplate, campaignVec, 1f, 0f);
			base.Party.SetVisualAsDirty();
			base.MobileParty.SetLandNavigationAccess(false);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006690 File Offset: 0x00004890
		protected override void OnInitialize()
		{
			List<FishingPartyComponent> list;
			if (!NavalDLCManager.Instance.FishingParties.TryGetValue(base.Village, out list))
			{
				list = new List<FishingPartyComponent>();
				NavalDLCManager.Instance.FishingParties.Add(base.Village, list);
			}
			list.Add(this);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000066DC File Offset: 0x000048DC
		protected override void OnFinalize()
		{
			List<FishingPartyComponent> list;
			if (NavalDLCManager.Instance.FishingParties.TryGetValue(base.Village, out list))
			{
				list.Remove(this);
				return;
			}
			Debug.FailedAssert("parties.Contains(fishingParty)", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\FishingPartyComponent.cs", "OnFinalize", 136);
		}

		// Token: 0x0400006A RID: 106
		[SaveableField(1)]
		private bool _isFishing;

		// Token: 0x0400006B RID: 107
		[SaveableField(2)]
		private bool _isRoaming;
	}
}
