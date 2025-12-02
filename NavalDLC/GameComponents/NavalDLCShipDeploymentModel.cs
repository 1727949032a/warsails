using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.ComponentInterfaces;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011D RID: 285
	public class NavalDLCShipDeploymentModel : ShipDeploymentModel
	{
		// Token: 0x06001306 RID: 4870 RVA: 0x00084FAC File Offset: 0x000831AC
		public override int GetShipDeploymentLimit(MobileParty party)
		{
			int num = ShipDeploymentModel.IgnoreDeploymentLimits ? 8 : 3;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)num, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.PortAuthority, party, true, ref explainedNumber, false);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.BlessingsOfTheSea, party, true, ref explainedNumber, false);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.MerchantFleet, party, true, ref explainedNumber, false);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.Stormrider, party, false, ref explainedNumber, false);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.MasterAndCommander, party, false, ref explainedNumber, false);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00085024 File Offset: 0x00083224
		public override void GetMapEventPartiesOfPlayerTeams(MBReadOnlyList<MapEventParty> playerSideMapEventParties, bool isPlayerSergeant, out MapEventParty playerMapEventParty, out MBList<MapEventParty> playerTeamMapEventParties, out MBList<MapEventParty> playerAllyTeamMapEventParties)
		{
			MobileParty mainParty = MobileParty.MainParty;
			playerMapEventParty = playerSideMapEventParties.FirstOrDefault((MapEventParty mep) => !mep.IsNpcParty);
			Army army = mainParty.Army;
			playerTeamMapEventParties = new MBList<MapEventParty>();
			playerAllyTeamMapEventParties = new MBList<MapEventParty>();
			IBattleCombatant battleCombatant;
			bool flag = MissionCombatantsLogic.SupportsAllyTeamOnPlayerSide(from mapEventParty in playerSideMapEventParties
			select mapEventParty.Party, playerMapEventParty.Party, isPlayerSergeant, ref battleCombatant);
			foreach (MapEventParty mapEventParty2 in playerSideMapEventParties)
			{
				if (PartyBase.IsPartyUnderPlayerCommand(mapEventParty2.Party) || !flag)
				{
					playerTeamMapEventParties.Add(mapEventParty2);
				}
				else
				{
					playerAllyTeamMapEventParties.Add(mapEventParty2);
				}
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00085108 File Offset: 0x00083308
		public override void GetShipDeploymentLimitsOfPlayerTeams(MBList<MapEventParty> playerTeamMapEventParties, MBList<MapEventParty> playerAllyTeamMapEventParties, out NavalShipDeploymentLimit playerTeamDeploymentLimit, out NavalShipDeploymentLimit playerAllyTeamDeploymentLimit)
		{
			if (!Extensions.IsEmpty<MapEventParty>(playerAllyTeamMapEventParties))
			{
				playerTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerTeamMapEventParties);
				playerAllyTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerAllyTeamMapEventParties);
				int netDeploymentLimit = playerTeamDeploymentLimit.NetDeploymentLimit;
				int netDeploymentLimit2 = playerAllyTeamDeploymentLimit.NetDeploymentLimit;
				int num = netDeploymentLimit + netDeploymentLimit2;
				if (num > 8)
				{
					num = 8;
					float num2 = (float)netDeploymentLimit / (float)(netDeploymentLimit + netDeploymentLimit2);
					int num3 = MathF.Min(MathF.Max(1, MathF.Round(num2 * (float)num)), netDeploymentLimit);
					int num4 = num - num3;
					if (num3 > playerTeamDeploymentLimit.SkeletalCrewLimit)
					{
						int num5 = num3 - playerTeamDeploymentLimit.SkeletalCrewLimit;
						num3 -= num5;
						num4 = MathF.Min(num4 + num5, playerAllyTeamDeploymentLimit.SkeletalCrewLimit);
					}
					if (num4 > playerAllyTeamDeploymentLimit.SkeletalCrewLimit)
					{
						int num6 = num4 - playerAllyTeamDeploymentLimit.SkeletalCrewLimit;
						num4 -= num6;
						num3 = MathF.Min(num3 + num6, playerTeamDeploymentLimit.SkeletalCrewLimit);
					}
					playerTeamDeploymentLimit = new NavalShipDeploymentLimit(playerTeamDeploymentLimit.PartiesLimit, playerTeamDeploymentLimit.SkeletalCrewLimit, num3);
					playerAllyTeamDeploymentLimit = new NavalShipDeploymentLimit(playerAllyTeamDeploymentLimit.PartiesLimit, playerAllyTeamDeploymentLimit.SkeletalCrewLimit, num4);
					return;
				}
			}
			else
			{
				playerTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerTeamMapEventParties);
				playerAllyTeamDeploymentLimit = NavalShipDeploymentLimit.Invalid();
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00085230 File Offset: 0x00083430
		public override NavalShipDeploymentLimit GetTeamShipDeploymentLimit(MBReadOnlyList<MapEventParty> teamMapEventParties)
		{
			int num = 0;
			MBList<Ship> mblist = new MBList<Ship>();
			int num2 = 0;
			foreach (MapEventParty mapEventParty in teamMapEventParties)
			{
				MobileParty mobileParty = mapEventParty.Party.MobileParty;
				if (mobileParty != null)
				{
					mblist.AddRange(mobileParty.Ships);
					num += mobileParty.Party.NumberOfHealthyMembers;
					num2 += NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetShipDeploymentLimit(mobileParty);
				}
			}
			mblist.Sort((Ship s1, Ship s2) => s1.SkeletalCrewCapacity.CompareTo(s2.SkeletalCrewCapacity));
			int num3 = num;
			int num4 = 0;
			foreach (Ship ship in mblist)
			{
				if (num3 < ship.SkeletalCrewCapacity)
				{
					break;
				}
				num3 -= ship.SkeletalCrewCapacity;
				num4++;
			}
			num4 = MathF.Min(MathF.Max(num4, 1), 8);
			num2 = MathF.Min(num2, 8);
			return new NavalShipDeploymentLimit(num2, num4, MathF.Max(num2, num4));
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0008536C File Offset: 0x0008356C
		public override Ship GetSuitablePlayerShip(MapEventParty playerMapEventParty, MBList<MapEventParty> playerTeamMapEventParties)
		{
			int playerTeamTroopCount = playerTeamMapEventParties.Sum((MapEventParty mep) => mep.Party.NumberOfHealthyMembers);
			Ship result;
			if (!Extensions.IsEmpty<Ship>(playerMapEventParty.Ships))
			{
				IEnumerable<Ship> enumerable = from s1 in playerMapEventParty.Ships
				where s1.SkeletalCrewCapacity <= playerTeamTroopCount
				select s1;
				if (!Extensions.IsEmpty<Ship>(enumerable))
				{
					result = Extensions.MaxBy<Ship, float>(enumerable, (Ship ship) => ship.GetCombatFactor());
				}
				else
				{
					result = Extensions.MinBy<Ship, int>(playerMapEventParty.Ships, (Ship ship) => ship.SkeletalCrewCapacity);
				}
			}
			else
			{
				MBList<Ship> mblist = new MBList<Ship>();
				foreach (MapEventParty mapEventParty in playerTeamMapEventParties)
				{
					mblist.AddRange(mapEventParty.Ships);
				}
				IEnumerable<Ship> enumerable2 = from s1 in mblist
				where s1.SkeletalCrewCapacity <= playerTeamTroopCount
				select s1;
				if (!Extensions.IsEmpty<Ship>(enumerable2))
				{
					result = Extensions.MinBy<Ship, float>(enumerable2, (Ship ship) => ship.GetCombatFactor());
				}
				else
				{
					result = Extensions.MinBy<Ship, int>(mblist, (Ship ship) => ship.SkeletalCrewCapacity);
				}
			}
			return result;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x000854F0 File Offset: 0x000836F0
		public override void FillShipsOfTeamParties(MBReadOnlyList<MapEventParty> teamMapEventParties, NavalShipDeploymentLimit shipDeploymentLimit, MBList<IShipOrigin> teamShips)
		{
			int netDeploymentLimit = shipDeploymentLimit.NetDeploymentLimit;
			IOrderedEnumerable<MapEventParty> orderedEnumerable = from teamEventParty in teamMapEventParties
			orderby NavalDLCShipDeploymentModel.GetNavalPartyPriority(teamEventParty.Party) descending
			select teamEventParty;
			int troopCount = orderedEnumerable.Sum((MapEventParty party) => party.Party.NumberOfHealthyMembers);
			MBList<ValueTuple<Ship, MapEventParty, bool>> candidateShips = new MBList<ValueTuple<Ship, MapEventParty, bool>>();
			foreach (IShipOrigin shipOrigin in teamShips)
			{
				foreach (MapEventParty mapEventParty in orderedEnumerable)
				{
					if (mapEventParty.Ships.Contains(shipOrigin))
					{
						candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>((Ship)shipOrigin, mapEventParty, true));
						break;
					}
				}
			}
			teamShips.Clear();
			int num = 0;
			Dictionary<MapEventParty, MBQueue<ValueTuple<Ship, bool>>> dictionary = new Dictionary<MapEventParty, MBQueue<ValueTuple<Ship, bool>>>();
			MBList<ValueTuple<Ship, bool>> mblist = new MBList<ValueTuple<Ship, bool>>();
			Predicate<ValueTuple<Ship, bool>> <>9__2;
			foreach (MapEventParty mapEventParty2 in orderedEnumerable)
			{
				foreach (Ship item in mapEventParty2.Ships)
				{
					mblist.Add(new ValueTuple<Ship, bool>(item, false));
				}
				if (!Extensions.IsEmpty<ValueTuple<Ship, MapEventParty, bool>>(candidateShips))
				{
					List<ValueTuple<Ship, bool>> list = mblist;
					Predicate<ValueTuple<Ship, bool>> match;
					if ((match = <>9__2) == null)
					{
						match = (<>9__2 = (([TupleElementNames(new string[]
						{
							"ship",
							"isReplaced"
						})] ValueTuple<Ship, bool> teamShipTuple) => candidateShips.Any(([TupleElementNames(new string[]
						{
							"ship",
							"party",
							"fixedShip"
						})] ValueTuple<Ship, MapEventParty, bool> candidateShipTuple) => candidateShipTuple.Item1 == teamShipTuple.Item1)));
					}
					list.RemoveAll(match);
				}
				mblist.Sort(([TupleElementNames(new string[]
				{
					"ship",
					"isReplaced"
				})] ValueTuple<Ship, bool> firstShipTuple, [TupleElementNames(new string[]
				{
					"ship",
					"isReplaced"
				})] ValueTuple<Ship, bool> secondShipTuple) => secondShipTuple.Item1.GetCombatFactor().CompareTo(firstShipTuple.Item1.GetCombatFactor()));
				num += mblist.Count;
				dictionary[mapEventParty2] = new MBQueue<ValueTuple<Ship, bool>>(mblist);
				mblist.Clear();
			}
			bool flag = true;
			while (flag && candidateShips.Count < netDeploymentLimit)
			{
				flag = false;
				foreach (MapEventParty mapEventParty3 in orderedEnumerable)
				{
					MBQueue<ValueTuple<Ship, bool>> mbqueue = dictionary[mapEventParty3];
					if (!Extensions.IsEmpty<ValueTuple<Ship, bool>>(mbqueue))
					{
						ValueTuple<Ship, bool> valueTuple = mbqueue.Dequeue();
						num--;
						candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>(valueTuple.Item1, mapEventParty3, false));
						flag = true;
					}
				}
			}
			if (num > 0)
			{
				int num2;
				bool flag2 = NavalDLCShipDeploymentModel.CanShipsBeFilled(troopCount, 0.65f, candidateShips, out num2);
				bool flag3 = true;
				while (flag3 && !flag2)
				{
					flag3 = false;
					for (int i = num2; i >= 0; i--)
					{
						ValueTuple<Ship, MapEventParty, bool> valueTuple2 = candidateShips[i];
						if (!valueTuple2.Item3)
						{
							MapEventParty item2 = valueTuple2.Item2;
							MBQueue<ValueTuple<Ship, bool>> mbqueue2 = dictionary[item2];
							if (!Extensions.IsEmpty<ValueTuple<Ship, bool>>(mbqueue2))
							{
								ValueTuple<Ship, bool> valueTuple3 = mbqueue2.Peek();
								if (!valueTuple3.Item2)
								{
									mbqueue2.Dequeue();
									mbqueue2.Enqueue(new ValueTuple<Ship, bool>(valueTuple2.Item1, true));
									candidateShips[i] = new ValueTuple<Ship, MapEventParty, bool>(valueTuple3.Item1, item2, false);
									flag3 = true;
								}
							}
						}
						flag2 = NavalDLCShipDeploymentModel.CanShipsBeFilled(troopCount, 0.65f, candidateShips, out num2);
						if (flag2)
						{
							break;
						}
					}
				}
			}
			if (num > 0)
			{
				flag = true;
				while (flag)
				{
					flag = false;
					foreach (MapEventParty mapEventParty4 in orderedEnumerable)
					{
						MBQueue<ValueTuple<Ship, bool>> mbqueue3 = dictionary[mapEventParty4];
						if (!Extensions.IsEmpty<ValueTuple<Ship, bool>>(mbqueue3))
						{
							ValueTuple<Ship, bool> valueTuple4 = mbqueue3.Dequeue();
							num--;
							candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>(valueTuple4.Item1, mapEventParty4, false));
							flag = true;
						}
					}
				}
			}
			dictionary.Clear();
			if (candidateShips.Count > netDeploymentLimit)
			{
				bool flag4 = false;
				bool flag5 = true;
				while (!flag4 && flag5)
				{
					flag5 = false;
					flag4 = NavalDLCShipDeploymentModel.IsSkeletalCrewLimitationSatisfied(candidateShips, troopCount, netDeploymentLimit);
					if (!flag4)
					{
						for (int j = netDeploymentLimit - 1; j >= 0; j--)
						{
							ValueTuple<Ship, MapEventParty, bool> valueTuple5 = candidateShips[j];
							if (!valueTuple5.Item3)
							{
								int skeletalCrewCapacity = valueTuple5.Item1.SkeletalCrewCapacity;
								int index = -1;
								if (NavalDLCShipDeploymentModel.FindBestSwapShipBelowSkeletalCrewLimit(candidateShips, valueTuple5, netDeploymentLimit, true, out index))
								{
									ValueTuple<Ship, MapEventParty, bool> value = candidateShips[j];
									candidateShips[j] = candidateShips[index];
									candidateShips[index] = value;
									flag5 = true;
									break;
								}
								if (NavalDLCShipDeploymentModel.FindBestSwapShipBelowSkeletalCrewLimit(candidateShips, valueTuple5, netDeploymentLimit, false, out index))
								{
									ValueTuple<Ship, MapEventParty, bool> value2 = candidateShips[j];
									candidateShips[j] = candidateShips[index];
									candidateShips[index] = value2;
									flag5 = true;
									break;
								}
							}
						}
					}
				}
			}
			if (candidateShips.Count > netDeploymentLimit)
			{
				MBList<ValueTuple<Ship, MapEventParty, bool>> mblist2 = Extensions.ToMBList<ValueTuple<Ship, MapEventParty, bool>>(candidateShips.Skip(netDeploymentLimit));
				candidateShips.RemoveRange(netDeploymentLimit, candidateShips.Count - netDeploymentLimit);
				mblist2.Sort(([TupleElementNames(new string[]
				{
					"ship",
					"party",
					"fixedShip"
				})] ValueTuple<Ship, MapEventParty, bool> s1, [TupleElementNames(new string[]
				{
					"ship",
					"party",
					"fixedShip"
				})] ValueTuple<Ship, MapEventParty, bool> s2) => s2.Item1.TotalCrewCapacity.CompareTo(s1.Item1.TotalCrewCapacity));
				candidateShips.AddRange(mblist2);
			}
			foreach (ValueTuple<Ship, MapEventParty, bool> valueTuple6 in candidateShips)
			{
				teamShips.Add(valueTuple6.Item1);
			}
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00085B00 File Offset: 0x00083D00
		public override void GetOrderedCaptainsForPlayerTeamShips(MBReadOnlyList<MapEventParty> playerTeamMapEventParties, MBReadOnlyList<IShipOrigin> playerTeamShips, out List<string> playerTeamCaptainsByPriority)
		{
			List<string> list = HeroHelper.OrderHeroesOnPlayerSideByPriority(true, true);
			playerTeamCaptainsByPriority = new List<string>(playerTeamShips.Count);
			using (List<IShipOrigin>.Enumerator enumerator = playerTeamShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IShipOrigin ship = enumerator.Current;
					MapEventParty shipParty = playerTeamMapEventParties.FirstOrDefault((MapEventParty mep) => mep.Ships.Contains(ship));
					string text = list.FirstOrDefault(delegate(string heroId)
					{
						Hero leaderHero = shipParty.Party.LeaderHero;
						return leaderHero != null && leaderHero.StringId.Equals(heroId);
					});
					if (text != null)
					{
						playerTeamCaptainsByPriority.Add(text);
						list.Remove(text);
					}
					else
					{
						playerTeamCaptainsByPriority.Add(string.Empty);
					}
				}
			}
			int num = 0;
			while (num < playerTeamCaptainsByPriority.Count && list.Count > 0)
			{
				if (Extensions.IsEmpty<char>(playerTeamCaptainsByPriority[num]))
				{
					playerTeamCaptainsByPriority[num] = list[0];
					list.RemoveAt(0);
				}
				num++;
			}
			int num2 = -1;
			int num3 = playerTeamCaptainsByPriority.Count - 1;
			while (num3 >= 0 && Extensions.IsEmpty<char>(playerTeamCaptainsByPriority[num3]))
			{
				num2 = num3;
				num3--;
			}
			if (num2 >= 0)
			{
				playerTeamCaptainsByPriority.RemoveRange(num2, playerTeamCaptainsByPriority.Count - num2);
			}
			int num4 = 0;
			for (int i = 0; i < playerTeamCaptainsByPriority.Count; i++)
			{
				if (Extensions.IsEmpty<char>(playerTeamCaptainsByPriority[i]))
				{
					for (int j = playerTeamCaptainsByPriority.Count - 1 - num4; j > i; j--)
					{
						if (!Extensions.IsEmpty<char>(playerTeamCaptainsByPriority[j]))
						{
							playerTeamCaptainsByPriority[i] = playerTeamCaptainsByPriority[j];
							playerTeamCaptainsByPriority[j] = string.Empty;
							num4++;
							break;
						}
					}
				}
			}
			playerTeamCaptainsByPriority.RemoveAll((string entry) => Extensions.IsEmpty<char>(entry));
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00085CEC File Offset: 0x00083EEC
		public override int[] GetMaximumDeployableTroopCountPerTeam(MBList<IShipOrigin> playerTeamShips, MBList<IShipOrigin> playerAllyTeamShips, MBList<IShipOrigin> enemyTeamShips)
		{
			int[] array = new int[3];
			List<IShipOrigin> list = (from ship in playerTeamShips
			orderby ship.TotalCrewCapacity descending
			select ship).ToList<IShipOrigin>();
			int num = MathF.Min(8, list.Count);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				num2 += list[i].TotalCrewCapacity;
			}
			array[0] = num2;
			if (playerAllyTeamShips != null && playerAllyTeamShips.Count > 0)
			{
				int num3 = MathF.Min(8, playerAllyTeamShips.Count);
				int num4 = 0;
				for (int j = 0; j < num3; j++)
				{
					num4 += playerAllyTeamShips[j].TotalCrewCapacity;
				}
				array[1] = num4;
			}
			int num5 = MathF.Min(8, enemyTeamShips.Count);
			int num6 = 0;
			for (int k = 0; k < num5; k++)
			{
				num6 += enemyTeamShips[k].TotalCrewCapacity;
			}
			array[2] = num6;
			return array;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00085DE0 File Offset: 0x00083FE0
		private static float GetNavalPartyPriority(PartyBase party)
		{
			float num = 0f;
			IFaction mapFaction = party.MapFaction;
			if (mapFaction != null && mapFaction.IsClan)
			{
				Clan clan = (Clan)mapFaction;
				Hero leaderHero = party.LeaderHero;
				Kingdom kingdom = clan.Kingdom;
				if (leaderHero != null)
				{
					if (kingdom != null && leaderHero == kingdom.Leader)
					{
						num += 100000f;
					}
					if (leaderHero == clan.Leader)
					{
						num += 10000f;
					}
				}
				int maxClanTier = Campaign.Current.Models.ClanTierModel.MaxClanTier;
				int minClanTier = Campaign.Current.Models.ClanTierModel.MinClanTier;
				float num2 = MathF.Clamp((float)(clan.Tier - minClanTier) / (float)maxClanTier, 0f, 1f);
				num += num2 * 1000f;
			}
			return num;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00085EA4 File Offset: 0x000840A4
		private static bool CanShipsBeFilled(int troopCount, float fillPercentage, [TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBReadOnlyList<ValueTuple<Ship, MapEventParty, bool>> ships, out int firstUnfilledIndex)
		{
			int num = troopCount;
			for (int i = ships.Count - 1; i >= 0; i--)
			{
				int num2 = (int)((float)ships[i].Item1.TotalCrewCapacity * fillPercentage);
				if (num < num2)
				{
					firstUnfilledIndex = i;
					return false;
				}
				num -= num2;
			}
			firstUnfilledIndex = -1;
			return true;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00085EF0 File Offset: 0x000840F0
		private static bool IsSkeletalCrewLimitationSatisfied([TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBList<ValueTuple<Ship, MapEventParty, bool>> ships, int troopCount, int shipsToProcessCount)
		{
			int num = MathF.Min(shipsToProcessCount, ships.Count);
			int num2 = troopCount;
			for (int i = 0; i < num; i++)
			{
				ValueTuple<Ship, MapEventParty, bool> valueTuple = ships[i];
				if (num2 < valueTuple.Item1.SkeletalCrewCapacity)
				{
					break;
				}
				num2 -= valueTuple.Item1.SkeletalCrewCapacity;
			}
			return num2 >= 0;
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00085F44 File Offset: 0x00084144
		private static bool FindBestSwapShipBelowSkeletalCrewLimit([TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBList<ValueTuple<Ship, MapEventParty, bool>> ships, [TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] ValueTuple<Ship, MapEventParty, bool> shipTupleToBeSwapped, int startIndex, bool checkTeamMatch, out int swapIndex)
		{
			swapIndex = -1;
			int num = 0;
			int skeletalCrewCapacity = shipTupleToBeSwapped.Item1.SkeletalCrewCapacity;
			for (int i = startIndex; i < ships.Count; i++)
			{
				ValueTuple<Ship, MapEventParty, bool> valueTuple = ships[i];
				if (!valueTuple.Item3 && (!checkTeamMatch || valueTuple.Item2 == shipTupleToBeSwapped.Item2))
				{
					int skeletalCrewCapacity2 = valueTuple.Item1.SkeletalCrewCapacity;
					if (skeletalCrewCapacity2 < skeletalCrewCapacity && skeletalCrewCapacity2 > num)
					{
						swapIndex = i;
						num = skeletalCrewCapacity2;
					}
				}
			}
			return swapIndex > -1;
		}

		// Token: 0x04000A1C RID: 2588
		private const int BaseShipDeploymentLimit = 3;

		// Token: 0x04000A1D RID: 2589
		private const int MaxShipDeploymentLimit = 8;
	}
}
