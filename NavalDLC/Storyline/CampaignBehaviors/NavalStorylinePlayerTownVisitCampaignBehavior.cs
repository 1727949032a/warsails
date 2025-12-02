using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000070 RID: 112
	public class NavalStorylinePlayerTownVisitCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060007AC RID: 1964 RVA: 0x00034E63 File Offset: 0x00033063
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00034E83 File Offset: 0x00033083
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00034E85 File Offset: 0x00033085
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddGameMenus(campaignGameSystemStarter);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00034E90 File Offset: 0x00033090
		private void AddGameMenus(CampaignGameStarter campaignGameSystemStarter)
		{
			campaignGameSystemStarter.AddGameMenu("naval_storyline_virtualport", "{=!}{VIRTUAL_PORT_TEXT}", new OnInitDelegate(this.virtual_port_menu_on_init), 2, 0, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "visit_port", "{=sq7Qoh4Z}Visit the port", new GameMenuOption.OnConditionDelegate(this.visit_port_menu_on_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_port_menu_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "repair_ships", "{=hqGD0o4E}Repair ships ({TOTAL_AMOUNT}{GOLD_ICON})", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_repair_ships_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_repair_ships_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "gather_reinforcements", "{=2NRLzk5K}Gather Reinforcements", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_gather_reinforcements_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_gather_reinforcements_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "trade", "{=GmcgoiGy}Trade", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_trade_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_trade_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "naval_storyline_exit", "{=0hA4wOqV}Exit Story Mode", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_naval_storyline_exit_on_condition), delegate(MenuCallbackArgs x)
			{
				GameMenu.SwitchToMenu("naval_storyline_exit");
			}, false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "port_leave", "{=fbCbFqyj}Set sail", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_leave_on_consequence), true, -1, false, null);
			campaignGameSystemStarter.AddGameMenu("naval_storyline_exit", "{=dV92VE8i}When you leave story mode, you will be returned to Ostican. You can speak to Gunnar in port to try again later. Do you wish to continue?", null, 2, 0, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_exit", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.naval_storyline_exit_continue_on_condition), delegate(MenuCallbackArgs x)
			{
				this.ExitStoryMode();
			}, true, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_exit", "cancel", "{=3CpNUnVl}Cancel", new GameMenuOption.OnConditionDelegate(this.naval_storyline_exit_cancel_on_condition), delegate(MenuCallbackArgs x)
			{
				GameMenu.SwitchToMenu("naval_storyline_virtualport");
			}, true, -1, false, null);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00035080 File Offset: 0x00033280
		public void virtual_port_menu_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("VIRTUAL_PORT_TEXT", new TextObject("{=2p7Z6OAb}You are at the port", null), false);
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			string backgroundMeshName = Settlement.CurrentSettlement.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
			args.MenuContext.SetAmbientSound("event:/map/ambient/node/settlements/2d/port");
			this.UpdateMenuLocations();
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				MBTextManager.SetTextVariable("VIRTUAL_PORT_TEXT", new TextObject("{=fs3uB3y4}Gunnar says to return after the siege is over.", null), false);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00035105 File Offset: 0x00033305
		private void UpdateMenuLocations()
		{
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00035143 File Offset: 0x00033343
		private static bool IsPortInteractionDisabled()
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			return currentSettlement == null || currentSettlement.IsUnderSiege;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00035158 File Offset: 0x00033358
		private bool visit_port_menu_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			List<Location> list = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
			MenuHelper.SetIssueAndQuestDataForLocations(args, list);
			args.optionLeaveType = 1;
			return true;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000351B4 File Offset: 0x000333B4
		private void visit_port_menu_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			Campaign.Current.GameMenuManager.NextLocation = LocationComplex.Current.GetLocationWithId("port");
			Campaign.Current.GameMenuManager.PreviousLocation = LocationComplex.Current.GetLocationWithId("center");
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(Campaign.Current.GameMenuManager.NextLocation, null, null, null);
			Campaign.Current.GameMenuManager.NextLocation = null;
			Campaign.Current.GameMenuManager.PreviousLocation = null;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00035240 File Offset: 0x00033440
		private bool virtual_port_menu_repair_ships_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			float goldCostToRepairShips = this.GetGoldCostToRepairShips();
			if (goldCostToRepairShips > 0f)
			{
				if (goldCostToRepairShips > (float)Hero.MainHero.Gold)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=d0kbtGYn}You don't have enough gold.", null);
				}
				MBTextManager.SetTextVariable("TOTAL_AMOUNT", (int)goldCostToRepairShips);
				return true;
			}
			return false;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0003529C File Offset: 0x0003349C
		private float GetGoldCostToRepairShips()
		{
			float num = 0f;
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					num += Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, PartyBase.MainParty);
				}
			}
			return num;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00035320 File Offset: 0x00033520
		private void virtual_port_menu_repair_ships_on_consequence(MenuCallbackArgs args)
		{
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.Apply(ship, Settlement.CurrentSettlement);
				}
			}
			args.MenuContext.Refresh();
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00035394 File Offset: 0x00033594
		private bool virtual_port_menu_gather_reinforcements_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			args.optionLeaveType = 37;
			NavalStorylinePartyData navalStorylinePartyData;
			if (MobileParty.MainParty.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData != null && navalStorylinePartyData.IsQuestParty)
			{
				int num = (from s in PartyBase.MainParty.Ships
				where s.IsUsedByQuest
				select s).Count<Ship>();
				int num2 = 0;
				foreach (ShipTemplateStack shipTemplateStack in navalStorylinePartyData.Template.ShipHulls)
				{
					num2 += shipTemplateStack.MaxValue;
				}
				if (MobileParty.MainParty.MemberRoster.TotalManCount >= MobileParty.MainParty.Party.PartySizeLimit && num2 <= num)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=Tbg46Xm3}Party does not need any more reinforcement.", null);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00035498 File Offset: 0x00033698
		private void virtual_port_menu_gather_reinforcements_on_consequence(MenuCallbackArgs args)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			if (MobileParty.MainParty.Party.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData != null && navalStorylinePartyData.IsQuestParty)
			{
				this.ReinforceMainParty(navalStorylinePartyData);
				args.MenuContext.Refresh();
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x000354D8 File Offset: 0x000336D8
		private void ReinforceMainParty(NavalStorylinePartyData data)
		{
			int totalManCount = MobileParty.MainParty.MemberRoster.TotalManCount;
			int num = data.PartySize - totalManCount;
			int num2 = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(data.Template).ResultNumber;
			float num3 = (float)num / (float)num2;
			foreach (PartyTemplateStack partyTemplateStack in data.Template.Stacks)
			{
				CharacterObject character = partyTemplateStack.Character;
				int num4 = MathF.Floor((float)partyTemplateStack.MaxValue * num3);
				num -= num4;
				MobileParty.MainParty.MemberRoster.AddToCounts(character, num4, false, 0, 0, true, -1);
			}
			for (int i = 0; i < num; i++)
			{
				int index = MBRandom.RandomInt(data.Template.Stacks.Count);
				CharacterObject character2 = data.Template.Stacks[index].Character;
				MobileParty.MainParty.MemberRoster.AddToCounts(character2, 1, false, 0, 0, true, -1);
			}
			List<Ship> source = (from s in PartyBase.MainParty.Ships
			where s.IsUsedByQuest
			select s).ToList<Ship>();
			using (List<ShipTemplateStack>.Enumerator enumerator2 = data.Template.ShipHulls.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ShipTemplateStack stack = enumerator2.Current;
					int num5 = (from s in source
					where s.ShipHull.StringId == stack.ShipHull.StringId
					select s).Count<Ship>();
					if (num5 < stack.MaxValue)
					{
						for (int j = 0; j < stack.MaxValue - num5; j++)
						{
							Ship ship = new Ship(stack.ShipHull)
							{
								IsTradeable = false,
								IsUsedByQuest = true
							};
							ChangeShipOwnerAction.ApplyByMobilePartyCreation(PartyBase.MainParty, ship);
						}
					}
				}
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000356EC File Offset: 0x000338EC
		private bool virtual_port_menu_trade_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, 5, ref flag2, ref textObject);
			args.optionLeaveType = 14;
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00035732 File Offset: 0x00033932
		private void virtual_port_menu_trade_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			InventoryScreenHelper.OpenScreenAsTrade(Settlement.CurrentSettlement.ItemRoster, Settlement.CurrentSettlement.Town, -1, null);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00035755 File Offset: 0x00033955
		private bool naval_storyline_exit_continue_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return true;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00035760 File Offset: 0x00033960
		private bool naval_storyline_exit_cancel_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 16;
			return true;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0003576C File Offset: 0x0003396C
		private bool virtual_port_menu_naval_storyline_exit_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			args.optionLeaveType = 21;
			Settlement encounterSettlement = PlayerEncounter.EncounterSettlement;
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				if (encounterSettlement.IsUnderSiege)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=aCXWRkVr}Cannot leave story mode due to ongoing siege.", null);
				}
				else if (FactionManager.IsAtWarAgainstFaction(encounterSettlement.MapFaction, MobileParty.MainParty.MapFaction))
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=AbGLbCsH}Cannot leave story mode due to war.", null);
				}
			}
			return true;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000357E9 File Offset: 0x000339E9
		private void ExitStoryMode()
		{
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000357F0 File Offset: 0x000339F0
		private bool virtual_port_menu_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 42;
			return true;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000357FB File Offset: 0x000339FB
		private void virtual_port_menu_leave_on_consequence(MenuCallbackArgs args)
		{
			MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
			PlayerEncounter.Finish(true);
		}
	}
}
