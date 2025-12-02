using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003C RID: 60
	public class SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0001CF9A File Offset: 0x0001B19A
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001CFA2 File Offset: 0x0001B1A2
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=ugNRbWrI}Meet the Vlandian Merchants", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", this._targetSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0001CFC6 File Offset: 0x0001B1C6
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest1;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001CFC9 File Offset: 0x0001B1C9
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_1_main_party_template";
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0001CFD0 File Offset: 0x0001B1D0
		private TextObject _descriptionLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=eIGO7zhf}Locate the Vlandian merchant ship in the waters off {SETTLEMENT_LINK}.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", this._targetSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001CFF4 File Offset: 0x0001B1F4
		public SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest(string questId, Hero questGiver, Settlement targetSettlement) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._willProgressStoryline = true;
			this._targetSettlement = targetSettlement;
			base.AddTrackedObject(this._targetSettlement);
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001D02C File Offset: 0x0001B22C
		protected override void OnStartQuestInternal()
		{
			Ship ship = MobileParty.MainParty.Ships.FirstOrDefault<Ship>();
			if (ship != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest.PlayerShipUpgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.SetPieceAtSlot(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
				ship.ChangeFigurehead(DefaultFigureheads.Dragon);
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001D0C4 File Offset: 0x0001B2C4
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001D0C8 File Offset: 0x0001B2C8
		protected override void HourlyTick()
		{
			if (MobileParty.MainParty.Position.Distance(this._targetSettlement.PortPosition) <= MathF.Min(10f, MobileParty.MainParty.SeeingRange))
			{
				this._willProgressStoryline = false;
				new SetSailAndEscortTheFortuneSeekersQuest("naval_storyline_act3_quest1_2", NavalStorylineData.Gangradir, this._targetSettlement).StartQuest();
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001D12F File Offset: 0x0001B32F
		protected override void RegisterEventsInternal()
		{
		}

		// Token: 0x04000254 RID: 596
		public const float DistanceToSettlementToSpawnMerchantParty = 10f;

		// Token: 0x04000255 RID: 597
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

		// Token: 0x04000256 RID: 598
		[SaveableField(1)]
		private Settlement _targetSettlement;

		// Token: 0x04000257 RID: 599
		[SaveableField(2)]
		private bool _willProgressStoryline;
	}
}
