using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000038 RID: 56
	public class SailToTheGulfOfCharasQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001AEA9 File Offset: 0x000190A9
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0001AEB1 File Offset: 0x000190B1
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=LMRgfeFC}Sail to the Gulf of Charas", null);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0001AEBE File Offset: 0x000190BE
		private TextObject QuestStartLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=7i9UFPLB}Find {HERO.NAME} in her hunting grounds in the Gulf of Charas", null);
				TextObjectExtensions.SetCharacterProperties(textObject, "HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0001AEE1 File Offset: 0x000190E1
		private TextObject QuestSuccessLogText
		{
			get
			{
				return new TextObject("{=lY5770ox}You found the corsairs.", null);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0001AEEE File Offset: 0x000190EE
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest2;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001AEF1 File Offset: 0x000190F1
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_2_main_party_template";
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001AEF8 File Offset: 0x000190F8
		public SailToTheGulfOfCharasQuest(string questId, Hero questGiver, CampaignVec2 corsairSpawnPosition) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._corsairSpawnPosition = corsairSpawnPosition;
			this._willProgressStoryline = true;
			this._corsairHuntingGroundMarker = Campaign.Current.MapMarkerManager.CreateMapMarker(NavalStorylineData.CorsairBanner, new TextObject("{=QLrwlirp}Corsair Hunting Grounds", null), this._corsairSpawnPosition.AsVec3(), true, base.StringId);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001AF58 File Offset: 0x00019158
		protected override void SetDialogs()
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001AF5A File Offset: 0x0001915A
		protected override void OnStartQuestInternal()
		{
			this.InitializeQuestParty();
			base.AddLog(this.QuestStartLogText, false);
			base.AddTrackedObject(this._corsairHuntingGroundMarker);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001AF7C File Offset: 0x0001917C
		protected override void HourlyTick()
		{
			if (MobileParty.MainParty.SeeingRange > this._corsairSpawnPosition.Distance(MobileParty.MainParty.Position))
			{
				base.AddLog(this.QuestSuccessLogText, false);
				this._corsairHuntingGroundMarker.IsVisibleOnMap = false;
				Campaign.Current.TimeControlMode = 0;
				new HuntDownTheEmiraAlFahdaAndTheCorsairsQuest("naval_storyline_act3_quest2_2", NavalStorylineData.Gangradir, this._corsairSpawnPosition).StartQuest();
				TextObject textObject = new TextObject("{=tBigbw3U}You have reached the Gulf of Charas. Winds whip across the waves, carrying dust from the deserts, and visibility comes and goes. Lahar's ship keeps station several bowshots off of your port side, and together you comb the seas for the corsairs.", null);
				InformationManager.ShowInquiry(new InquiryData("", textObject.ToString(), true, false, GameTexts.FindText("str_continue", null).ToString(), GameTexts.FindText("str_no", null).ToString(), null, null, "", 0f, null, null, null), false, false);
				this._willProgressStoryline = false;
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001B050 File Offset: 0x00019250
		protected override void IsNavalQuestPartyInternal(PartyBase party, NavalStorylinePartyData data)
		{
			if (party == PartyBase.MainParty)
			{
				data.PartySize++;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001B068 File Offset: 0x00019268
		protected override void RegisterEventsInternal()
		{
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001B06A File Offset: 0x0001926A
		protected override void OnFinalizeInternal()
		{
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001B06C File Offset: 0x0001926C
		protected override void OnCanceledInternal()
		{
			EnterSettlementAction.ApplyForCharacterOnly(NavalStorylineData.Lahar, NavalStorylineData.HomeSettlement);
			NavalStorylineData.Lahar.Heal(NavalStorylineData.Lahar.MaxHitPoints, false);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001B094 File Offset: 0x00019294
		private void InitializeQuestParty()
		{
			NavalStorylineData.Lahar.ChangeState(1);
			NavalStorylineData.Lahar.Heal(NavalStorylineData.Lahar.MaxHitPoints, false);
			AddHeroToPartyAction.Apply(NavalStorylineData.Lahar, MobileParty.MainParty, true);
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.ShipHull.StringId == "ship_liburna_q2_storyline")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Hawk);
					this.AddShipUpgradePieces(ship, SailToTheGulfOfCharasQuest.LaharShipUpgradePieces);
				}
				else if (ship.ShipHull.StringId == "northern_medium_ship")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Dragon);
					this.AddShipUpgradePieces(ship, SailToTheGulfOfCharasQuest.GunnarShipUpgradePieces);
				}
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001B174 File Offset: 0x00019374
		private void AddShipUpgradePieces(Ship ship, Dictionary<string, string> upgradePieces)
		{
			using (Dictionary<string, string>.Enumerator enumerator = upgradePieces.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> kv = enumerator.Current;
					ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(kv.Value);
					if (ship.ShipHull.AvailableSlots.Any((KeyValuePair<string, ShipSlot> slot) => slot.Key == kv.Key))
					{
						ship.SetPieceAtSlot(kv.Key, @object);
					}
				}
			}
		}

		// Token: 0x04000235 RID: 565
		private const string LaharShipHullId = "ship_liburna_q2_storyline";

		// Token: 0x04000236 RID: 566
		private static readonly Dictionary<string, string> LaharShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			},
			{
				"bow",
				"bow_northern_reinforced_ram_lvl3"
			}
		};

		// Token: 0x04000237 RID: 567
		private const string GunnarShipHullId = "northern_medium_ship";

		// Token: 0x04000238 RID: 568
		private static readonly Dictionary<string, string> GunnarShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000239 RID: 569
		[SaveableField(1)]
		private readonly CampaignVec2 _corsairSpawnPosition;

		// Token: 0x0400023A RID: 570
		[SaveableField(2)]
		private readonly MapMarker _corsairHuntingGroundMarker;

		// Token: 0x0400023B RID: 571
		[SaveableField(3)]
		private bool _willProgressStoryline;
	}
}
