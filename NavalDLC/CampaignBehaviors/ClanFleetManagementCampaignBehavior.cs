using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000146 RID: 326
	public class ClanFleetManagementCampaignBehavior : CampaignBehaviorBase, IFleetManagementCampaignBehavior
	{
		// Token: 0x060014CD RID: 5325 RVA: 0x0008CFF6 File Offset: 0x0008B1F6
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0008D028 File Offset: 0x0008B228
		private void HourlyTick()
		{
			if (Campaign.Current.Models.FleetManagementModel.CanTroopsReturn())
			{
				for (int i = this._sentTroops.Count - 1; i >= 0; i--)
				{
					if (this._sentTroops[i].TroopReturnTime.IsPast)
					{
						this.MakeTroopsReturn(this._sentTroops[i]);
						this._sentTroops.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x0008D09C File Offset: 0x0008B29C
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogs(starter);
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0008D0A5 File Offset: 0x0008B2A5
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<ClanFleetManagementCampaignBehavior.SentTroopsData>>("_sentTroops", ref this._sentTroops);
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0008D0BC File Offset: 0x0008B2BC
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("clan_party_manage_fleet", "hero_main_options", "clan_party_manage_fleet_screen", "{=7DdiFD9W}Let me inspect your ships.", new ConversationSentence.OnConditionDelegate(this.conversation_clan_member_manage_fleet_on_condition), null, 90, null, null);
			starter.AddDialogLine("clan_party_manage_fleet_screen", "clan_party_manage_fleet_screen", "lord_pretalk", "{=!}fleet screen goes here.", null, new ConversationSentence.OnConsequenceDelegate(this.conversation_clan_member_manage_fleet_on_consequence), 100, null);
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x0008D120 File Offset: 0x0008B320
		private void MakeTroopsReturn(ClanFleetManagementCampaignBehavior.SentTroopsData sentTroops)
		{
			MobileParty.MainParty.MemberRoster.Add(sentTroops.SentTroops);
			TextObject textObject = new TextObject("{=CC5Aa5VH}Your troops have returned from delivering {SHIP_NAME} to {PARTY_NAME}.", null);
			textObject.SetTextVariable("SHIP_NAME", sentTroops.ShipName);
			textObject.SetTextVariable("PARTY_NAME", sentTroops.PartyName);
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0008D19C File Offset: 0x0008B39C
		private bool conversation_clan_member_manage_fleet_on_condition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			return MobileParty.MainParty.MapEvent == null && oneToOneConversationHero != null && oneToOneConversationHero.Clan == Clan.PlayerClan && oneToOneConversationHero.PartyBelongedTo != null && oneToOneConversationHero.PartyBelongedTo.LeaderHero == oneToOneConversationHero && oneToOneConversationHero.PartyBelongedTo.MapEvent == null && !oneToOneConversationHero.PartyBelongedTo.IsCaravan && !oneToOneConversationHero.PartyBelongedTo.IsMilitia && !oneToOneConversationHero.PartyBelongedTo.IsVillager && !oneToOneConversationHero.PartyBelongedTo.IsPatrolParty && (oneToOneConversationHero.PartyBelongedTo.Ships.Count > 0 || MobileParty.MainParty.Ships.Count > 0);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0008D251 File Offset: 0x0008B451
		private void conversation_clan_member_manage_fleet_on_consequence()
		{
			PortStateHelper.OpenAsManageOtherFleet(Hero.OneToOneConversationHero.PartyBelongedTo.Party, new Action(this.OnManageOtherFleetDone));
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0008D273 File Offset: 0x0008B473
		private void OnManageOtherFleetDone()
		{
			Campaign.Current.ConversationManager.ContinueConversation();
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0008D284 File Offset: 0x0008B484
		public void SendShipToParty(Ship ship, MobileParty mobileParty)
		{
			TroopRoster troops = MobileParty.MainParty.MemberRoster.RemoveNumberOfNonHeroTroopsRandomly(Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips);
			this._sentTroops.Add(ClanFleetManagementCampaignBehavior.SentTroopsData.GetSentTroops(troops, Campaign.Current.Models.FleetManagementModel.GetReturnTimeForTroops(ship), ship.Name, mobileParty.Name));
			ChangeShipOwnerAction.ApplyByTransferring(mobileParty.Party, ship);
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0008D2F4 File Offset: 0x0008B4F4
		public void SendShipToClan(Ship ship, Clan clan)
		{
			float num = float.MinValue;
			MobileParty mobileParty = null;
			MBList<Ship> mblist = new MBList<Ship>();
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
			{
				if (NavalDLCManager.Instance.GameModels.ShipDistributionModel.CanSendShipToParty(ship, warPartyComponent.MobileParty) && (mobileParty == null || mobileParty.Ships.Count >= warPartyComponent.Party.Ships.Count))
				{
					mblist.Clear();
					mblist.AddRange(warPartyComponent.Party.Ships);
					float scoreForPartyShipComposition = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, mblist);
					mblist.Add(ship);
					float num2 = NavalDLCManager.Instance.GameModels.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, mblist) - scoreForPartyShipComposition;
					if (num2 > num)
					{
						mobileParty = warPartyComponent.MobileParty;
						num = num2;
					}
				}
			}
			if (mobileParty != null)
			{
				this.SendShipToParty(ship, mobileParty);
				return;
			}
			DestroyShipAction.Apply(ship);
		}

		// Token: 0x04000AD2 RID: 2770
		private List<ClanFleetManagementCampaignBehavior.SentTroopsData> _sentTroops = new List<ClanFleetManagementCampaignBehavior.SentTroopsData>();

		// Token: 0x02000259 RID: 601
		private class SentTroopsData
		{
			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x06001A2B RID: 6699 RVA: 0x000A8E3E File Offset: 0x000A703E
			// (set) Token: 0x06001A2C RID: 6700 RVA: 0x000A8E46 File Offset: 0x000A7046
			[SaveableProperty(0)]
			public TroopRoster SentTroops { get; private set; }

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x06001A2D RID: 6701 RVA: 0x000A8E4F File Offset: 0x000A704F
			// (set) Token: 0x06001A2E RID: 6702 RVA: 0x000A8E57 File Offset: 0x000A7057
			[SaveableProperty(1)]
			public CampaignTime TroopReturnTime { get; private set; }

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x06001A2F RID: 6703 RVA: 0x000A8E60 File Offset: 0x000A7060
			// (set) Token: 0x06001A30 RID: 6704 RVA: 0x000A8E68 File Offset: 0x000A7068
			[SaveableProperty(2)]
			public TextObject ShipName { get; private set; }

			// Token: 0x17000413 RID: 1043
			// (get) Token: 0x06001A31 RID: 6705 RVA: 0x000A8E71 File Offset: 0x000A7071
			// (set) Token: 0x06001A32 RID: 6706 RVA: 0x000A8E79 File Offset: 0x000A7079
			[SaveableProperty(3)]
			public TextObject PartyName { get; private set; }

			// Token: 0x06001A33 RID: 6707 RVA: 0x000A8E82 File Offset: 0x000A7082
			public static ClanFleetManagementCampaignBehavior.SentTroopsData GetSentTroops(TroopRoster troops, CampaignTime returnTime, TextObject shipName, TextObject partyName)
			{
				ClanFleetManagementCampaignBehavior.SentTroopsData sentTroopsData = new ClanFleetManagementCampaignBehavior.SentTroopsData();
				sentTroopsData.SentTroops = TroopRoster.CreateDummyTroopRoster();
				sentTroopsData.SentTroops.Add(troops);
				sentTroopsData.TroopReturnTime = returnTime;
				sentTroopsData.ShipName = shipName;
				sentTroopsData.PartyName = partyName;
				return sentTroopsData;
			}
		}

		// Token: 0x0200025A RID: 602
		public class ClanFleetManagementCampaignBehaviorTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x06001A35 RID: 6709 RVA: 0x000A8EBD File Offset: 0x000A70BD
			public ClanFleetManagementCampaignBehaviorTypeDefiner() : base(612504)
			{
			}

			// Token: 0x06001A36 RID: 6710 RVA: 0x000A8ECA File Offset: 0x000A70CA
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(List<ClanFleetManagementCampaignBehavior.SentTroopsData>));
			}

			// Token: 0x06001A37 RID: 6711 RVA: 0x000A8EDC File Offset: 0x000A70DC
			protected override void DefineClassTypes()
			{
				base.AddClassDefinition(typeof(ClanFleetManagementCampaignBehavior.SentTroopsData), 2, null);
			}
		}
	}
}
