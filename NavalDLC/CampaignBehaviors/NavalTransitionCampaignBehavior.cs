using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using NavalDLC.Storyline;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000155 RID: 341
	public class NavalTransitionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060015DB RID: 5595 RVA: 0x00094962 File Offset: 0x00092B62
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0009497B File Offset: 0x00092B7B
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddGameMenus(campaignGameSystemStarter);
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00094984 File Offset: 0x00092B84
		private void AddGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenuOption("town", "port", "{=JTZ3L8gS}Go to the port", new GameMenuOption.OnConditionDelegate(this.visit_port_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_port_consequence), false, 3, false, null);
			campaignGameStarter.AddGameMenu("port_menu", "{=AZajdfxc}You are at the port.", new OnInitDelegate(this.port_game_menu_on_init), 3, 0, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "enter_port", "{=PwV5gaLa}Take a walk around the port", new GameMenuOption.OnConditionDelegate(this.enter_port_condition), new GameMenuOption.OnConsequenceDelegate(this.enter_port_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "leave_option", "{=VJ4CUSE9}Go to the town center", new GameMenuOption.OnConditionDelegate(this.visit_town_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_town_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "call_fleet", "{=GsDF9PJb}Call fleet", new GameMenuOption.OnConditionDelegate(this.call_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.call_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "inspect_fleet", "{=KoV93aYE}Inspect shipyard", new GameMenuOption.OnConditionDelegate(this.inspect_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.inspect_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "manage_fleet", "{=rQp1JolW}Manage fleet", new GameMenuOption.OnConditionDelegate(this.manage_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.manage_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "repair_ships", "{=hqGD0o4E}Repair ships ({TOTAL_AMOUNT}{GOLD_ICON})", new GameMenuOption.OnConditionDelegate(this.repair_ships_condition), new GameMenuOption.OnConsequenceDelegate(this.repair_ships_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "trade", "{=GmcgoiGy}Trade", new GameMenuOption.OnConditionDelegate(this.trade_on_condition), new GameMenuOption.OnConsequenceDelegate(this.trade_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "port_wait", "{=zEoHYEUS}Wait here for some time", new GameMenuOption.OnConditionDelegate(this.wait_here_on_condition), new GameMenuOption.OnConsequenceDelegate(this.wait_here_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "sail_option", "{=fbCbFqyj}Set sail", new GameMenuOption.OnConditionDelegate(this.set_sail_condition), new GameMenuOption.OnConsequenceDelegate(this.set_sail_consequence), true, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("port_wait_menu", "{=VqVYMGIP}You are waiting at the port of {CURRENT_SETTLEMENT}.", new OnInitDelegate(this.wait_menu_on_init), new OnConditionDelegate(this.wait_menu_on_condition), null, delegate(MenuCallbackArgs args, CampaignTime dt)
			{
				this.SwitchToMenuIfThereIsAnInterrupt(args.MenuContext.GameMenu.StringId);
			}, 3, 3, 0f, 0, null);
			campaignGameStarter.AddGameMenuOption("port_wait_menu", "wait_leave", "{=UqDNAZqM}Stop waiting", new GameMenuOption.OnConditionDelegate(this.wait_menu_back_on_condition), delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Current.IsPlayerWaiting = false;
				GameMenu.SwitchToMenu("port_menu");
			}, true, -1, false, null);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x00094C1C File Offset: 0x00092E1C
		[GameMenuInitializationHandler("port_menu")]
		[GameMenuInitializationHandler("port_wait_menu")]
		public static void port_menu_on_init(MenuCallbackArgs args)
		{
			string backgroundMeshName = Settlement.CurrentSettlement.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
			args.MenuContext.SetAmbientSound("event:/map/ambient/node/settlements/2d/port");
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x00094C5F File Offset: 0x00092E5F
		private void call_fleet_consequence(MenuCallbackArgs args)
		{
			MobileParty.MainParty.Anchor.CallFleet(Settlement.CurrentSettlement);
			Campaign.Current.GameMenuManager.RefreshMenuOptions(args.MenuContext);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x00094C8C File Offset: 0x00092E8C
		private bool call_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 44;
			if (!this.CanMainPartySail())
			{
				args.Tooltip = new TextObject("{=Yu10hbHI}You don't own any ships!", null);
				args.IsEnabled = false;
			}
			else if (MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				args.Tooltip = new TextObject("{=wXsK2Dj6}Your fleet is already at this settlement.", null);
				args.IsEnabled = false;
			}
			else if (this.IsFleetMovingToCurrentSettlement())
			{
				int num = (int)Math.Ceiling((MobileParty.MainParty.Anchor.ArrivalTime - CampaignTime.Now).ToHours);
				TextObject textObject = new TextObject("{=aQnwaoXS}Your fleet will be here in {HOURS} {?(HOURS > 1)}hours{?}hour{\\?}!", null);
				textObject.SetTextVariable("HOURS", num);
				args.Tooltip = textObject;
				args.IsEnabled = false;
			}
			return true;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x00094D50 File Offset: 0x00092F50
		private void port_game_menu_on_init(MenuCallbackArgs args)
		{
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x00094DA4 File Offset: 0x00092FA4
		private bool visit_port_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 41;
			List<Location> list = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
			MenuHelper.SetIssueAndQuestDataForLocations(args, list);
			return MobileParty.MainParty.CurrentSettlement != null && MobileParty.MainParty.CurrentSettlement.HasPort && MobileParty.MainParty.CurrentSettlement.IsTown;
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00094E22 File Offset: 0x00093022
		private void visit_port_consequence(MenuCallbackArgs args)
		{
			GameMenu.ActivateGameMenu("port_menu");
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x00094E2E File Offset: 0x0009302E
		private bool CanMainPartySail()
		{
			return MobileParty.MainParty.HasNavalNavigationCapability;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x00094E3A File Offset: 0x0009303A
		private void SetSail()
		{
			MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
			PlayerEncounter.Finish(true);
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00094E56 File Offset: 0x00093056
		private bool IsFleetMovingToCurrentSettlement()
		{
			return MobileParty.MainParty.Anchor != null && MobileParty.MainParty.Anchor.IsMovingToPoint && MobileParty.MainParty.Anchor.IsTargetingSettlement(Settlement.CurrentSettlement);
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00094E8C File Offset: 0x0009308C
		private float GetGoldCostToRepairShips()
		{
			int num = 0;
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					num += (int)Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, PartyBase.MainParty);
				}
			}
			return (float)num;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x00094F0C File Offset: 0x0009310C
		private bool repair_ships_condition(MenuCallbackArgs args)
		{
			if (MobileParty.MainParty.Ships.Count == 0)
			{
				return false;
			}
			args.optionLeaveType = 46;
			if (MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				float goldCostToRepairShips = this.GetGoldCostToRepairShips();
				if (goldCostToRepairShips > 0f)
				{
					if (goldCostToRepairShips > (float)Hero.MainHero.Gold)
					{
						args.IsEnabled = false;
						args.Tooltip = new TextObject("{=d0kbtGYn}You don't have enough gold.", null);
					}
					MBTextManager.SetTextVariable("TOTAL_AMOUNT", goldCostToRepairShips, 2);
				}
				else if (goldCostToRepairShips == 0f)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=Zgv6NCze}None of your ships are damaged.", null);
					MBTextManager.SetTextVariable("TOTAL_AMOUNT", goldCostToRepairShips, 2);
				}
				else
				{
					Debug.FailedAssert("There is a problem in here with ship repair cost calculation", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\NavalTransitionCampaignBehavior.cs", "repair_ships_condition", 193);
				}
			}
			else
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("{=EtTUPPeM}None of your ships are docked at this port.", null);
				MBTextManager.SetTextVariable("TOTAL_AMOUNT", 0);
			}
			return true;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00095000 File Offset: 0x00093200
		private void repair_ships_consequence(MenuCallbackArgs args)
		{
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.Apply(ship, Settlement.CurrentSettlement);
				}
			}
			GameMenu.SwitchToMenu("port_menu");
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00095074 File Offset: 0x00093274
		private bool set_sail_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 42;
			if (!this.CanMainPartySail())
			{
				args.Tooltip = new TextObject("{=Yu10hbHI}You don't own any ships!", null);
				args.IsEnabled = false;
			}
			else if (!MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				args.Tooltip = new TextObject("{=LmTqrE8x}Your fleet is not docked at this settlement.", null);
				args.IsEnabled = false;
			}
			return true;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000950DA File Offset: 0x000932DA
		private void set_sail_consequence(MenuCallbackArgs args)
		{
			this.SetSail();
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000950E4 File Offset: 0x000932E4
		private bool enter_port_condition(MenuCallbackArgs args)
		{
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroAccessLocation(Settlement.CurrentSettlement, "port", ref flag2, ref textObject);
			List<Location> list = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
			MenuHelper.SetIssueAndQuestDataForLocations(args, list);
			args.optionLeaveType = 1;
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00095160 File Offset: 0x00093360
		private void enter_port_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)))
			{
				NavalMissions.OpenNavalFinalConversationMission();
				return;
			}
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("port"), null, null, null);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000951C0 File Offset: 0x000933C0
		private bool inspect_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 43;
			MBReadOnlyList<Ship> availableShips = Settlement.CurrentSettlement.Town.AvailableShips;
			bool flag = availableShips != null && availableShips.Count > 0;
			MBReadOnlyList<Ship> ships = MobileParty.MainParty.Ships;
			bool flag2 = ships != null && ships.Count > 0;
			if ((!MobileParty.MainParty.Anchor.IsMovingToPoint && MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement)) || !flag2)
			{
				return false;
			}
			if (!flag)
			{
				args.IsEnabled = false;
				TextObject textObject = new TextObject("{=kc2wu8UH}{SETTLEMENT} does not have any available ships and your fleet is away.", null);
				textObject.SetTextVariable("SETTLEMENT", Settlement.CurrentSettlement.Name.ToString());
				args.Tooltip = textObject;
			}
			else
			{
				args.Tooltip = new TextObject("{=CuhXWzub}You can only view ships at the port while your fleet is away.", null);
			}
			return true;
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00095289 File Offset: 0x00093489
		private void inspect_fleet_consequence(MenuCallbackArgs args)
		{
			PortStateHelper.OpenAsRestricted(Settlement.CurrentSettlement.Town, new TextObject("{=wkm1Jxap}Your fleet is not in this settlement", null));
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000952A8 File Offset: 0x000934A8
		private bool manage_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 43;
			MBReadOnlyList<Ship> availableShips = Settlement.CurrentSettlement.Town.AvailableShips;
			bool flag = availableShips != null && availableShips.Count > 0;
			MBReadOnlyList<Ship> ships = MobileParty.MainParty.Ships;
			bool flag2 = ships != null && ships.Count > 0;
			if ((MobileParty.MainParty.Anchor.IsMovingToPoint || !MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement)) && flag2)
			{
				return false;
			}
			if (!flag && !flag2)
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("{=bBT9xyQQ}Both you and the town have no available ships", null);
			}
			return true;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x00095346 File Offset: 0x00093546
		private void manage_fleet_consequence(MenuCallbackArgs args)
		{
			PortStateHelper.OpenAsTrade(Settlement.CurrentSettlement.Town);
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00095357 File Offset: 0x00093557
		private void visit_town_consequence(MenuCallbackArgs args)
		{
			GameMenu.ActivateGameMenu("town");
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00095363 File Offset: 0x00093563
		private bool visit_town_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 2;
			return true;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00095370 File Offset: 0x00093570
		private bool wait_here_on_condition(MenuCallbackArgs args)
		{
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, 6, ref flag2, ref textObject);
			args.optionLeaveType = 15;
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000953AD File Offset: 0x000935AD
		private void wait_here_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("port_wait_menu");
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000953BC File Offset: 0x000935BC
		private void wait_menu_on_init(MenuCallbackArgs args)
		{
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
			if (PlayerEncounter.Current != null)
			{
				PlayerEncounter.Current.IsPlayerWaiting = true;
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00095420 File Offset: 0x00093620
		private bool wait_menu_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 15;
			MBTextManager.SetTextVariable("CURRENT_SETTLEMENT", Settlement.CurrentSettlement.EncyclopediaLinkWithName, false);
			return true;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00095440 File Offset: 0x00093640
		private bool wait_menu_back_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0009544C File Offset: 0x0009364C
		private void SwitchToMenuIfThereIsAnInterrupt(string currentMenuId)
		{
			string text = Campaign.Current.Models.EncounterGameMenuModel.GetGenericStateMenu();
			if (text == "town_wait_menus")
			{
				text = "port_wait_menu";
			}
			if (text != currentMenuId)
			{
				if (!string.IsNullOrEmpty(text))
				{
					GameMenu.SwitchToMenu(text);
					return;
				}
				GameMenu.ExitToLast();
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000954A0 File Offset: 0x000936A0
		private bool trade_on_condition(MenuCallbackArgs args)
		{
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, 5, ref flag2, ref textObject);
			args.optionLeaveType = 14;
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000954DD File Offset: 0x000936DD
		private void trade_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			InventoryScreenHelper.OpenScreenAsTrade(Settlement.CurrentSettlement.ItemRoster, Settlement.CurrentSettlement.Town, -1, null);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00095500 File Offset: 0x00093700
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
