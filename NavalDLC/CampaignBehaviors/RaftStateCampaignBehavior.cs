using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000159 RID: 345
	public class RaftStateCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600163B RID: 5691 RVA: 0x00096E80 File Offset: 0x00095080
		public override void RegisterEvents()
		{
			CampaignEvents.OnMobilePartyRaftStateChangedEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyRaftStateChanged));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail, bool>(this.OnHeroPrisonerReleased));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnPartyLeftArmyEvent.AddNonSerializedListener(this, new Action<MobileParty, Army>(this.OnPartyLeftArmy));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.CanHaveCampaignIssuesEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHaveCampaignIssues));
			CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, MobileParty, bool>(this.OnPlayerCharacterChanged));
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00096F8C File Offset: 0x0009518C
		private void OnSessionLaunched(CampaignGameStarter gameStarter)
		{
			gameStarter.AddGameMenu("player_raft_state", "{=5ROdLNNo}You no longer have a seaworthy ship. Your party will land on the nearest shore.", new OnInitDelegate(this.player_raft_state_on_init), 0, 0, null);
			gameStarter.AddGameMenuOption("player_raft_state", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_continue_on_consequence), false, -1, false, null);
			gameStarter.AddGameMenu("player_raft_state_after_prisoner", "{=BF4ybrgP}You are no longer a prisoner. Since you don't have a seaworthy ship, your party will land on the nearest shore.", new OnInitDelegate(this.player_raft_state_on_init), 0, 0, null);
			gameStarter.AddGameMenuOption("player_raft_state_after_prisoner", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_continue_on_consequence), false, -1, false, null);
			gameStarter.AddWaitGameMenu("player_raft_state_wait", "{=nxA52tGB}Your party is stranded at sea.", null, null, null, new OnTickDelegate(this.player_raft_state_menu_on_tick), 3, 0, 0f, 0, null);
			gameStarter.AddGameMenu("player_raft_state_end", "{=iQkp5KSA}Your party has washed ashore.", null, 0, 0, null);
			gameStarter.AddGameMenuOption("player_raft_state_end", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_end_continue_on_consequence), false, -1, false, null);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x000970A6 File Offset: 0x000952A6
		[GameMenuInitializationHandler("player_raft_state")]
		[GameMenuInitializationHandler("player_raft_state_after_prisoner")]
		[GameMenuInitializationHandler("player_raft_state_wait")]
		public static void game_menu_player_raft_state_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("raft_state");
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000970B8 File Offset: 0x000952B8
		[GameMenuInitializationHandler("player_raft_state_end")]
		public static void game_menu_player_raft_state_end_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("captive_at_sea_escape");
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x000970CA File Offset: 0x000952CA
		private bool continue_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = 17;
			return true;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000970D5 File Offset: 0x000952D5
		private void player_raft_state_end_continue_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.ExitToLast();
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000970DC File Offset: 0x000952DC
		private void player_raft_state_menu_on_tick(MenuCallbackArgs args, CampaignTime dt)
		{
			if (!MobileParty.MainParty.IsCurrentlyAtSea)
			{
				GameMenu.SwitchToMenu("player_raft_state_end");
				MobileParty.MainParty.SetMoveGoToPoint(MobileParty.MainParty.Position, MobileParty.MainParty.NavigationCapability);
			}
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00097112 File Offset: 0x00095312
		private void player_raft_state_continue_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.TimeControlMode = 4;
			if (!MobileParty.MainParty.IsInRaftState)
			{
				RaftStateCampaignBehavior.HandleRaftStateActivate(MobileParty.MainParty, null);
			}
			GameMenu.SwitchToMenu("player_raft_state_wait");
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00097140 File Offset: 0x00095340
		private void player_raft_state_on_init(MenuCallbackArgs args)
		{
			Campaign.Current.TimeControlMode = 0;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00097150 File Offset: 0x00095350
		private static void HandleRaftStateActivate(MobileParty mobileParty, MapEvent mapEvent)
		{
			if (mobileParty.HasLandNavigationCapability)
			{
				RaftStateChangeAction.ActivateRaftStateForParty(mobileParty);
				return;
			}
			if (mobileParty.IsCaravan && mobileParty.LeaderHero != null)
			{
				mobileParty.LeaderHero.ChangeState(2);
			}
			DestroyPartyAction.Apply((mapEvent != null) ? mapEvent.Winner.LeaderParty : null, mobileParty);
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x0009719F File Offset: 0x0009539F
		private bool ShouldActivateRaftStateForMobileParty(MobileParty mobileParty)
		{
			return mobileParty.IsCurrentlyAtSea && !mobileParty.IsInRaftState && !mobileParty.HasNavalNavigationCapability && mobileParty.IsActive;
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x000971C1 File Offset: 0x000953C1
		private void ConsiderMemberAndArmyRaftStateStatus(MobileParty party, Army army)
		{
			if (this.ShouldActivateRaftStateForMobileParty(party))
			{
				RaftStateCampaignBehavior.HandleRaftStateActivate(party, party.MapEvent);
			}
			if (army != null && army.LeaderParty.IsCurrentlyAtSea && !army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(army);
			}
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000971FB File Offset: 0x000953FB
		private void ConsiderArmyRaftState(MobileParty mobileParty)
		{
			if (!mobileParty.Army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(mobileParty.Army);
				return;
			}
			mobileParty.Army = null;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00097222 File Offset: 0x00095422
		private void OnHourlyTickParty(MobileParty mobileParty)
		{
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00097224 File Offset: 0x00095424
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			foreach (PartyBase partyBase in mapEvent.InvolvedParties.ToList<PartyBase>())
			{
				if (partyBase.IsMobile && this.ShouldActivateRaftStateForMobileParty(partyBase.MobileParty))
				{
					if (partyBase.MobileParty.Army != null)
					{
						this.ConsiderMemberAndArmyRaftStateStatus(partyBase.MobileParty, partyBase.MobileParty.Army);
					}
					else
					{
						RaftStateCampaignBehavior.HandleRaftStateActivate(partyBase.MobileParty, mapEvent);
					}
				}
			}
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000972C0 File Offset: 0x000954C0
		private void OnShipDestroyed(PartyBase owner, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			if (owner != null && owner.MapEvent == null && owner.IsMobile && this.ShouldActivateRaftStateForMobileParty(owner.MobileParty))
			{
				if (owner.MobileParty.Army != null)
				{
					this.ConsiderMemberAndArmyRaftStateStatus(owner.MobileParty, owner.MobileParty.Army);
					return;
				}
				RaftStateCampaignBehavior.HandleRaftStateActivate(owner.MobileParty, null);
			}
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x0009731F File Offset: 0x0009551F
		private void OnPartyLeftArmy(MobileParty party, Army army)
		{
			if (party.IsCurrentlyAtSea || army.LeaderParty.IsCurrentlyAtSea)
			{
				this.ConsiderMemberAndArmyRaftStateStatus(party, army);
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0009733E File Offset: 0x0009553E
		private void OnHeroPrisonerTaken(PartyBase party, Hero hero)
		{
			if (hero == Hero.MainHero && MobileParty.MainParty.IsInRaftState)
			{
				RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
			}
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x0009735E File Offset: 0x0009555E
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsInRaftState)
			{
				Debug.FailedAssert("this should not be possible natively.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\RaftStateCampaignBehavior.cs", "OnSettlementEntered", 232);
				RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
			}
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0009738E File Offset: 0x0009558E
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail, bool showNotification = true)
		{
			if (prisoner != Hero.MainHero)
			{
				MakeHeroFugitiveAction.Apply(prisoner, false);
				return;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea && !MobileParty.MainParty.HasNavalNavigationCapability)
			{
				GameMenu.ActivateGameMenu("player_raft_state_after_prisoner");
			}
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000973C4 File Offset: 0x000955C4
		public void OnPlayerCharacterChanged(Hero oldPlayer, Hero newPlayer, MobileParty newMainParty, bool isMainPartyChanged)
		{
			if (this.ShouldActivateRaftStateForMobileParty(newMainParty))
			{
				RaftStateChangeAction.ActivateRaftStateForParty(newMainParty);
			}
			Army army = newMainParty.Army;
			if (army != null && army.LeaderParty.IsCurrentlyAtSea && !army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(army);
			}
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x0009740A File Offset: 0x0009560A
		private void OnMobilePartyRaftStateChanged(MobileParty mobileParty)
		{
			if (mobileParty.IsMainParty && mobileParty.IsActive && mobileParty.IsInRaftState)
			{
				GameMenu.ActivateGameMenu("player_raft_state");
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0009742E File Offset: 0x0009562E
		private void CanHaveCampaignIssues(Hero hero, ref bool canHaveCampaignIssues)
		{
			if (hero.PartyBelongedTo != null & canHaveCampaignIssues)
			{
				canHaveCampaignIssues = !hero.PartyBelongedTo.IsCurrentlyAtSea;
			}
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x0009744E File Offset: 0x0009564E
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
