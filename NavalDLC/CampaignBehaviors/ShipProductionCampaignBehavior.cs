using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200015C RID: 348
	public class ShipProductionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001662 RID: 5730 RVA: 0x0009A628 File Offset: 0x00098828
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, new Action<Town>(this.DailyTickTown));
			CampaignEvents.OnShipCreatedEvent.AddNonSerializedListener(this, new Action<Ship, Settlement>(this.OnShipCreated));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0009A6C0 File Offset: 0x000988C0
		private void Tick(float obj)
		{
			if (ShipProductionCampaignBehavior.DebugShipyards)
			{
				foreach (Town town in Town.AllTowns)
				{
					if (town.Settlement.HasPort)
					{
						Vec3 vec = town.Settlement.Position.AsVec3() + Vec3.Up * 3.75f;
						vec.x -= 1f;
						Building shipyard = town.GetShipyard();
						string str = string.Format("Ship Count: {0}\nShipyard level: {1}", town.AvailableShips.Count, shipyard.CurrentLevel);
						foreach (Ship ship in town.AvailableShips)
						{
							str = str + "\n" + ship.ShipHull.Name.ToString();
							vec = new Vec3(vec.x, vec.y + 0.25f, vec.z, -1f);
						}
					}
				}
				List<MobileParty> list = Extensions.ToMBList<MobileParty>((from x in MobileParty.AllLordParties
				orderby x.Ships.Count descending
				select x).Take(5));
				int num = 140;
				foreach (MobileParty mobileParty in list)
				{
					num += 20;
				}
			}
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x0009A8AC File Offset: 0x00098AAC
		private void DailyTickTown(Town town)
		{
			if (town.IsTown && !town.IsUnderSiege && town.Settlement.Party.MapEvent == null && town.Settlement.HasPort)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0.5f, false, null);
				PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.StreamlinedOperations, town, ref explainedNumber);
				int maxShipCountForTown = ShipProductionCampaignBehavior.GetMaxShipCountForTown(town);
				if (town.AvailableShips.Count < maxShipCountForTown && MBRandom.RandomFloat < explainedNumber.ResultNumber)
				{
					int num = 0;
					while (num < 10 && town.AvailableShips.Count < maxShipCountForTown)
					{
						this.CreateShip(town);
						num++;
					}
				}
				int idealShipCountForTown = ShipProductionCampaignBehavior.GetIdealShipCountForTown(town);
				if (town.AvailableShips.Count >= idealShipCountForTown)
				{
					ShipProductionCampaignBehavior.TryRemoveExcessShipsFromTown(town);
				}
			}
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0009A96C File Offset: 0x00098B6C
		private static void TryRemoveExcessShipsFromTown(Town town)
		{
			int idealShipCountForTown = ShipProductionCampaignBehavior.GetIdealShipCountForTown(town);
			int num = town.AvailableShips.Count - idealShipCountForTown;
			if (num <= 0)
			{
				return;
			}
			List<Ship> shipsOfOtherCulture = (from x in town.AvailableShips
			where !town.Culture.AvailableShipHulls.Contains(x.ShipHull)
			select x).ToList<Ship>();
			foreach (Ship ship in shipsOfOtherCulture)
			{
				if (MBRandom.RandomFloat < 0.7f)
				{
					DestroyShipAction.Apply(ship);
					num--;
					if (num < 0)
					{
						break;
					}
				}
			}
			if (num > 0)
			{
				foreach (Ship ship2 in (from x in town.AvailableShips
				where !shipsOfOtherCulture.Contains(x)
				select x).ToList<Ship>())
				{
					if (MBRandom.RandomFloat < 0.3f)
					{
						DestroyShipAction.Apply(ship2);
						num--;
						if (num < 0)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x0009AAA8 File Offset: 0x00098CA8
		private void CreateShip(Town town)
		{
			ShipHull randomShipHull = this.GetRandomShipHull(town);
			if (randomShipHull != null)
			{
				Ship ship = new Ship(randomShipHull);
				List<ShipUpgradePiece> availableShipUpgradePieces = town.GetAvailableShipUpgradePieces();
				Extensions.Shuffle<ShipUpgradePiece>(availableShipUpgradePieces);
				foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
				{
					if (MBRandom.RandomFloat > 0.5f)
					{
						int num = MBRandom.RandomInt(availableShipUpgradePieces.Count);
						for (int i = 0; i < availableShipUpgradePieces.Count; i++)
						{
							ShipUpgradePiece shipUpgradePiece = availableShipUpgradePieces[(i + num) % availableShipUpgradePieces.Count];
							if (shipUpgradePiece.DoesPieceMatchSlot(keyValuePair.Value))
							{
								ship.SetPieceAtSlot(keyValuePair.Key, shipUpgradePiece);
								break;
							}
						}
					}
				}
				ChangeShipOwnerAction.ApplyByProduction(town.Settlement.Party, ship);
				CampaignEventDispatcher.Instance.OnShipCreated(ship, town.Settlement);
			}
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x0009ABA4 File Offset: 0x00098DA4
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail changeDetail)
		{
			if (ship.Owner.IsSettlement)
			{
				RepairShipAction.ApplyForFree(ship);
			}
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0009ABBC File Offset: 0x00098DBC
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			foreach (Town town in Town.AllTowns)
			{
				this.DailyTickTown(town);
			}
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0009AC10 File Offset: 0x00098E10
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x0009AC14 File Offset: 0x00098E14
		private void OnShipCreated(Ship ship, Settlement settlement)
		{
			if (settlement.IsFortification && settlement.Town.Governor != null && settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.MerchantFleet))
			{
				float secondaryBonus = NavalPerks.Boatswain.MerchantFleet.SecondaryBonus;
				if (secondaryBonus > 0f)
				{
					GainKingdomInfluenceAction.ApplyForDefault(settlement.Owner, secondaryBonus);
				}
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x0009AC6C File Offset: 0x00098E6C
		private void OnShipDestroyed(PartyBase party, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			if (detail == 1 && party.IsMobile && party.MobileParty.HasPerk(NavalPerks.Boatswain.Salvage, false))
			{
				float num = ship.HitPoints * 0.01f;
				if (num > 0f)
				{
					GainKingdomInfluenceAction.ApplyForDefault(party.LeaderHero, num);
				}
			}
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x0009ACB9 File Offset: 0x00098EB9
		private ShipHull GetRandomShipHull(Town town)
		{
			MBList<ValueTuple<ShipHull, float>> availableShipHullsForTown = this.GetAvailableShipHullsForTown(town);
			if (availableShipHullsForTown.Count == 0)
			{
				Debug.FailedAssert("Could not find ships to create.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\ShipProductionCampaignBehavior.cs", "GetRandomShipHull", 231);
			}
			return MBRandom.ChooseWeighted<ShipHull>(availableShipHullsForTown);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0009ACE8 File Offset: 0x00098EE8
		private MBList<ValueTuple<ShipHull, float>> GetAvailableShipHullsForTown(Town town)
		{
			MBList<ValueTuple<ShipHull, float>> mblist = new MBList<ValueTuple<ShipHull, float>>();
			foreach (ShipHull shipHull in town.Culture.AvailableShipHulls)
			{
				if (this.CanTownCreateShipFromHull(town, shipHull))
				{
					mblist.Add(new ValueTuple<ShipHull, float>(shipHull, shipHull.ProductionBuildWeight));
				}
			}
			return mblist;
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0009AD5C File Offset: 0x00098F5C
		private bool CanTownCreateShipFromHull(Town town, ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case 0:
				return town.GetShipyard().CurrentLevel > 0;
			case 1:
				return town.GetShipyard().CurrentLevel > 1;
			case 2:
				return town.GetShipyard().CurrentLevel == 3;
			default:
				return false;
			}
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0009ADB4 File Offset: 0x00098FB4
		private static int GetMaxShipCountForTown(Town town)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			town.AddEffectOfBuildings(28, ref explainedNumber);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0009ADDB File Offset: 0x00098FDB
		private static int GetIdealShipCountForTown(Town town)
		{
			return MathF.Max(ShipProductionCampaignBehavior.GetMaxShipCountForTown(town) - 2, 0);
		}

		// Token: 0x04000B10 RID: 2832
		private const float ShipGenerationChance = 0.5f;

		// Token: 0x04000B11 RID: 2833
		private const float ShipGenerationUpgradePieceAddingChance = 0.5f;

		// Token: 0x04000B12 RID: 2834
		private const int ShipGenerationDailyCount = 10;

		// Token: 0x04000B13 RID: 2835
		public static bool DebugShipyards;
	}
}
