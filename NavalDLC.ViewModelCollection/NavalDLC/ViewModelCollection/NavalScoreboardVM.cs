using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection;
using TaleWorlds.MountAndBlade.ViewModelCollection.Scoreboard;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x02000006 RID: 6
	public class NavalScoreboardVM : SPScoreboardVM
	{
		// Token: 0x06000010 RID: 16 RVA: 0x0000419C File Offset: 0x0000239C
		public NavalScoreboardVM(BattleSimulation simulation) : base(simulation)
		{
			SPScoreboardShipVM.GetTooltip = new Func<SPScoreboardShipVM, List<TooltipProperty>>(this.GetShipTooltip);
			base.IsNavalBattle = true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000041C8 File Offset: 0x000023C8
		public override void Initialize(IMissionScreen missionScreen, Mission mission, Action releaseSimulationSources, Action<bool> onToggle)
		{
			base.Initialize(missionScreen, mission, releaseSimulationSources, onToggle);
			if (base.IsSimulation)
			{
				MobileParty mainParty = MobileParty.MainParty;
				bool flag;
				if (mainParty == null)
				{
					flag = true;
				}
				else
				{
					MapEvent mapEvent = mainParty.MapEvent;
					bool? flag2 = (mapEvent != null) ? new bool?(mapEvent.IsNavalMapEvent) : null;
					bool flag3 = true;
					flag = !(flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				if (flag)
				{
					Debug.FailedAssert("Naval scoreboard initialized in simulation mode, but the current map event isn't naval!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalScoreboardVM.cs", "Initialize", 37);
					return;
				}
			}
			if (!base.IsSimulation)
			{
				Mission mission2 = Mission.Current;
				if (mission2 == null || !mission2.IsNavalBattle)
				{
					Debug.FailedAssert("Naval scoreboard initialized in mission mode, but the current mission isn't naval!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalScoreboardVM.cs", "Initialize", 42);
					return;
				}
			}
			if (base.IsSimulation)
			{
				bool flag4 = MobileParty.MainParty.MapEvent.PlayerSide == 1;
				foreach (Ship ship in MobileParty.MainParty.MapEvent.AttackerSide.SimulationShipList)
				{
					TeamSideEnum teamSideEnum;
					if (flag4)
					{
						if (ship.Owner != PartyBase.MainParty)
						{
							Army army = MobileParty.MainParty.Army;
							if (army == null || !army.DoesLeaderPartyAndAttachedPartiesContain(ship.Owner.MobileParty))
							{
								teamSideEnum = 1;
								goto IL_129;
							}
						}
						teamSideEnum = 0;
					}
					else
					{
						teamSideEnum = 2;
					}
					IL_129:
					base.Attackers.GetShipAddIfNotExists(ship, ship.ShipHull.Type.ToString(), ship.Owner, teamSideEnum);
				}
				foreach (Ship ship2 in MobileParty.MainParty.MapEvent.DefenderSide.SimulationShipList)
				{
					TeamSideEnum teamSideEnum2;
					if (flag4)
					{
						teamSideEnum2 = 2;
					}
					else
					{
						if (ship2.Owner != PartyBase.MainParty)
						{
							Army army2 = MobileParty.MainParty.Army;
							if (army2 == null || !army2.DoesLeaderPartyAndAttachedPartiesContain(ship2.Owner.MobileParty))
							{
								teamSideEnum2 = 1;
								goto IL_1DF;
							}
						}
						teamSideEnum2 = 0;
					}
					IL_1DF:
					base.Defenders.GetShipAddIfNotExists(ship2, ship2.ShipHull.Type.ToString(), ship2.Owner, teamSideEnum2);
				}
				base.Attackers.Ships.Sort(this._scoreboardShipComparer);
				base.Defenders.Ships.Sort(this._scoreboardShipComparer);
				return;
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000445C File Offset: 0x0000265C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (base.IsSimulation)
			{
				for (int i = 0; i < base.Attackers.Ships.Count; i++)
				{
					base.Attackers.Ships[i].CurrentHealth = base.Attackers.Ships[i].Ship.HitPoints;
				}
				for (int j = 0; j < base.Defenders.Ships.Count; j++)
				{
					base.Defenders.Ships[j].CurrentHealth = base.Defenders.Ships[j].Ship.HitPoints;
				}
				return;
			}
			if (this._navalShipsLogic != null)
			{
				for (int k = 0; k < base.Attackers.Ships.Count; k++)
				{
					SPScoreboardShipVM spscoreboardShipVM = base.Attackers.Ships[k];
					ShipAssignment shipAssignment;
					bool flag = this._navalShipsLogic.FindAssignmentOfShipOrigin(spscoreboardShipVM.Ship, out shipAssignment);
					spscoreboardShipVM.CurrentHealth = (flag ? shipAssignment.MissionShip.HitPoints : 0f);
				}
				for (int l = 0; l < base.Defenders.Ships.Count; l++)
				{
					SPScoreboardShipVM spscoreboardShipVM2 = base.Defenders.Ships[l];
					ShipAssignment shipAssignment2;
					bool flag2 = this._navalShipsLogic.FindAssignmentOfShipOrigin(spscoreboardShipVM2.Ship, out shipAssignment2);
					spscoreboardShipVM2.CurrentHealth = (flag2 ? shipAssignment2.MissionShip.HitPoints : 0f);
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000045E5 File Offset: 0x000027E5
		public override void OnFinalize()
		{
			base.OnFinalize();
			SPScoreboardShipVM.GetTooltip = null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000045F3 File Offset: 0x000027F3
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this.UpdateTeamShips();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004604 File Offset: 0x00002804
		private void UpdateTeamShips()
		{
			for (int i = base.Attackers.Ships.Count - 1; i >= 0; i--)
			{
				ShipAssignment shipAssignment;
				if (!this._navalShipsLogic.FindAssignmentOfShipOrigin(base.Attackers.Ships[i].Ship, out shipAssignment))
				{
					base.Attackers.Ships.RemoveAt(i);
				}
			}
			for (int j = base.Defenders.Ships.Count - 1; j >= 0; j--)
			{
				ShipAssignment shipAssignment;
				if (!this._navalShipsLogic.FindAssignmentOfShipOrigin(base.Defenders.Ships[j].Ship, out shipAssignment))
				{
					base.Defenders.Ships.RemoveAt(j);
				}
			}
			MBList<MissionShip> mblist = new MBList<MissionShip>();
			this._navalShipsLogic.FillTeamShips(Mission.Current.AttackerTeam.TeamSide, mblist);
			MBList<MissionShip> mblist2 = new MBList<MissionShip>();
			if (Mission.Current.AttackerAllyTeam != null)
			{
				this._navalShipsLogic.FillTeamShips(Mission.Current.AttackerAllyTeam.TeamSide, mblist2);
			}
			MBList<MissionShip> mblist3 = new MBList<MissionShip>();
			this._navalShipsLogic.FillTeamShips(Mission.Current.DefenderTeam.TeamSide, mblist3);
			MBList<MissionShip> mblist4 = new MBList<MissionShip>();
			if (Mission.Current.DefenderAllyTeam != null)
			{
				this._navalShipsLogic.FillTeamShips(Mission.Current.DefenderAllyTeam.TeamSide, mblist4);
			}
			for (int k = 0; k < mblist.Count; k++)
			{
				MissionShip missionShip = mblist[k];
				base.Attackers.GetShipAddIfNotExists(missionShip.ShipOrigin, missionShip.ShipOrigin.Hull.Type.ToString(), (missionShip.ShipOrigin as Ship).Owner, Mission.Current.AttackerTeam.TeamSide);
			}
			for (int l = 0; l < mblist2.Count; l++)
			{
				MissionShip missionShip2 = mblist2[l];
				base.Attackers.GetShipAddIfNotExists(missionShip2.ShipOrigin, missionShip2.ShipOrigin.Hull.Type.ToString(), (missionShip2.ShipOrigin as Ship).Owner, Mission.Current.AttackerAllyTeam.TeamSide);
			}
			for (int m = 0; m < mblist3.Count; m++)
			{
				MissionShip missionShip3 = mblist3[m];
				base.Defenders.GetShipAddIfNotExists(missionShip3.ShipOrigin, missionShip3.ShipOrigin.Hull.Type.ToString(), (missionShip3.ShipOrigin as Ship).Owner, Mission.Current.DefenderTeam.TeamSide);
			}
			for (int n = 0; n < mblist4.Count; n++)
			{
				MissionShip missionShip4 = mblist4[n];
				base.Defenders.GetShipAddIfNotExists(missionShip4.ShipOrigin, missionShip4.ShipOrigin.Hull.Type.ToString(), (missionShip4.ShipOrigin as Ship).Owner, Mission.Current.DefenderAllyTeam.TeamSide);
			}
			base.Attackers.Ships.Sort(this._scoreboardShipComparer);
			base.Defenders.Ships.Sort(this._scoreboardShipComparer);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004954 File Offset: 0x00002B54
		private List<TooltipProperty> GetShipTooltip(SPScoreboardShipVM shipVM)
		{
			IShipOrigin ship = shipVM.Ship;
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(ship.Name.ToString(), string.Empty, 0, false, 4096)
			};
			if (shipVM.IsDestroyed)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=w8Yzf0F0}Destroyed", null).ToString(), -1, false, 0));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0));
			}
			if (shipVM.Owner != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_owner", null).ToString(), shipVM.Owner.Name.ToString(), 0, false, 0));
			}
			list.Add(new TooltipProperty(new TextObject("{=wEmx6fZi}Hull", null).ToString(), ship.Hull.Name.ToString(), 0, false, 0));
			list.Add(new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", ship.Hull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, 0));
			MissionShip missionShip = null;
			ShipAssignment shipAssignment;
			if (this._navalShipsLogic != null && this._navalShipsLogic.FindAssignmentOfShipOrigin(ship, out shipAssignment))
			{
				missionShip = shipAssignment.MissionShip;
			}
			if (missionShip == null)
			{
				string text = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)ship.HitPoints).SetTextVariable("RIGHT", (int)ship.MaxHitPoints).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), text, 0, false, 0));
			}
			else
			{
				string text2 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)missionShip.HitPoints).SetTextVariable("RIGHT", (int)ship.MaxHitPoints).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), text2, 0, false, 0));
				string text3 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (missionShip.Formation != null) ? missionShip.Formation.CountOfUnits : 0).SetTextVariable("RIGHT", missionShip.CrewSizeOnMainDeck).ToString();
				list.Add(new TooltipProperty(new TextObject("{=aClquusd}Troop Count", null).ToString(), text3, 0, false, 0));
			}
			List<ShipSlotAndPieceName> shipSlotAndPieceNames = ship.GetShipSlotAndPieceNames();
			if (shipSlotAndPieceNames.Count > 0)
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 1024)
				{
					OnlyShowWhenExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=zMvUzdKR}Ship Upgrades", null).ToString(), -1, false, 0)
				{
					OnlyShowWhenExtended = true
				});
				foreach (ShipSlotAndPieceName shipSlotAndPieceName in shipSlotAndPieceNames)
				{
					list.Add(new TooltipProperty(shipSlotAndPieceName.SlotName, shipSlotAndPieceName.PieceName, 0, false, 0)
					{
						OnlyShowWhenExtended = true
					});
				}
			}
			if (shipSlotAndPieceNames.Count > 0)
			{
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", GameKeyTextExtensions.GetHotKeyGameText(Game.Current.GameTextManager, "MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x04000006 RID: 6
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000007 RID: 7
		private NavalScoreboardVM.ScoreboardShipComparer _scoreboardShipComparer = new NavalScoreboardVM.ScoreboardShipComparer();

		// Token: 0x02000042 RID: 66
		private class ScoreboardShipComparer : IComparer<SPScoreboardShipVM>
		{
			// Token: 0x0600042F RID: 1071 RVA: 0x00013A04 File Offset: 0x00011C04
			public int Compare(SPScoreboardShipVM x, SPScoreboardShipVM y)
			{
				bool value = x.Owner == PartyBase.MainParty;
				int num = (y.Owner == PartyBase.MainParty).CompareTo(value);
				if (num != 0)
				{
					return num;
				}
				num = y.IsPlayerTeam.CompareTo(x.IsPlayerTeam);
				if (num != 0)
				{
					return num;
				}
				IBattleCombatant owner = x.Owner;
				string text = ((owner != null) ? owner.Name.ToString() : null) ?? string.Empty;
				IBattleCombatant owner2 = y.Owner;
				string strB = ((owner2 != null) ? owner2.Name.ToString() : null) ?? string.Empty;
				num = text.CompareTo(strB);
				if (num != 0)
				{
					return num;
				}
				return this.ResolveEquality(x, y);
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x00013AAC File Offset: 0x00011CAC
			private int ResolveEquality(SPScoreboardShipVM x, SPScoreboardShipVM y)
			{
				return (y.Ship as Ship).ShipHull.Value.CompareTo((x.Ship as Ship).ShipHull.Value);
			}
		}
	}
}
