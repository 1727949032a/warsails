using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000033 RID: 51
	public class GoToSkatriaIslandsQuest : NavalStorylineQuestBase
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00018262 File Offset: 0x00016462
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=HEpykTDR}Go to the Skatria Islands", null);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0001826F File Offset: 0x0001646F
		private TextObject QuestSuccessLogText
		{
			get
			{
				return new TextObject("{=U6O5y26b}You found the Skatria Islands.", null);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0001827C File Offset: 0x0001647C
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest4;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0001827F File Offset: 0x0001647F
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00018287 File Offset: 0x00016487
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_4_main_party_template";
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0001828E File Offset: 0x0001648E
		private TextObject QuestStartLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=5ygak6Ob}Sail to the Skatria Islands off {SETTLEMENT_NAME}", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", NavalStorylineData.Act3Quest4TargetSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000182B4 File Offset: 0x000164B4
		public GoToSkatriaIslandsQuest(string questId, Hero questGiver, CampaignVec2 corsairSpawnPosition) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._corsairSpawnPosition = corsairSpawnPosition;
			this._willProgressStoryline = true;
			this._skatriaIslandMarker = Campaign.Current.MapMarkerManager.CreateMapMarker(NavalStorylineData.CorsairBanner, new TextObject("{=9EIh8xRM}Skatria Islands", null), this._corsairSpawnPosition.AsVec3(), true, base.StringId);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00018314 File Offset: 0x00016514
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0001832D File Offset: 0x0001652D
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001832F File Offset: 0x0001652F
		protected override void InitializeQuestOnGameLoadInternal()
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00018331 File Offset: 0x00016531
		protected override void OnStartQuestInternal()
		{
			this.InitializeQuestParty();
			base.AddLog(this.QuestStartLogText, false);
			this._skatriaIslandMarker.IsVisibleOnMap = true;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00018353 File Offset: 0x00016553
		protected override void OnFinalizeInternal()
		{
			base.OnFinalizeInternal();
			this._skatriaIslandMarker.IsVisibleOnMap = false;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00018368 File Offset: 0x00016568
		private void InitializeQuestParty()
		{
			NavalStorylineData.Bjolgur.ChangeState(1);
			AddHeroToPartyAction.Apply(NavalStorylineData.Bjolgur, MobileParty.MainParty, true);
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				foreach (KeyValuePair<string, string> keyValuePair in GoToSkatriaIslandsQuest.PlayerShipUpgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
				ship.ChangeFigurehead(DefaultFigureheads.Raven);
			}
			Ship ship2 = MobileParty.MainParty.Ships.FirstOrDefault<Ship>();
			if (ship2 != null)
			{
				ship2.ChangeFigurehead(DefaultFigureheads.Dragon);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00018464 File Offset: 0x00016664
		private void OnTick(float deltaTime)
		{
			if (MobileParty.MainParty.SeeingRange + 5f > this._corsairSpawnPosition.Distance(MobileParty.MainParty.Position) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(CaptureTheImperialMerchantPrusas)))
			{
				base.AddLog(this.QuestSuccessLogText, false);
				this._willProgressStoryline = false;
				this._skatriaIslandMarker.IsVisibleOnMap = false;
				base.CompleteQuestWithSuccess();
				new CaptureTheImperialMerchantPrusas("naval_storyline_act3_quest4_2", NavalStorylineData.Gangradir, this._corsairSpawnPosition).StartQuest();
			}
		}

		// Token: 0x0400020F RID: 527
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl2"
			}
		};

		// Token: 0x04000210 RID: 528
		[SaveableField(1)]
		private CampaignVec2 _corsairSpawnPosition;

		// Token: 0x04000211 RID: 529
		[SaveableField(2)]
		private readonly MapMarker _skatriaIslandMarker;

		// Token: 0x04000212 RID: 530
		[SaveableField(3)]
		private bool _willProgressStoryline;
	}
}
