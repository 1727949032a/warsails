using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x020000FA RID: 250
	public class NavalDLCCampaignShipParametersModel : CampaignShipParametersModel
	{
		// Token: 0x060011D1 RID: 4561 RVA: 0x00080368 File Offset: 0x0007E568
		public override float GetDefaultCombatFactor(ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case 0:
				return 1f;
			case 1:
				return 1.2f;
			case 2:
				return 1.4f;
			default:
				Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCampaignShipParametersModel.cs", "GetDefaultCombatFactor", 25);
				return 1f;
			}
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x000803C0 File Offset: 0x0007E5C0
		public override float GetShipSizeWeatherFactor(ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case 0:
				return 35f;
			case 1:
				return 70f;
			case 2:
				return 105f;
			default:
				Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCampaignShipParametersModel.cs", "GetShipSizeWeatherFactor", 41);
				return 0.1f;
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00080418 File Offset: 0x0007E618
		public override float GetCampaignSpeedBonusFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null && pieceAtSlot.CampaignSpeedBonusMultiplier > 0f)
				{
					num += pieceAtSlot.CampaignSpeedBonusMultiplier;
				}
			}
			if (ship.Figurehead != null && ship.Figurehead == DefaultFigureheads.Horse)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x000804BC File Offset: 0x0007E6BC
		public override float GetCrewCapacityBonusFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewCapacityBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00080530 File Offset: 0x0007E730
		public override float GetShipWeightFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ShipWeightBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x000805A4 File Offset: 0x0007E7A4
		public override float GetForwardDragFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.DecreaseForwardDragMultiplier;
				}
			}
			return -num;
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00080618 File Offset: 0x0007E818
		public override float GetCrewShieldHitPointsFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewShieldHitPointsBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Turtle)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000806A8 File Offset: 0x0007E8A8
		public override int GetAdditionalAmmoBonus(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.AdditionalAmmoBonus;
				}
			}
			return num;
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00080718 File Offset: 0x0007E918
		public override float GetMaxOarPowerFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.MaxOarPowerBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0008078C File Offset: 0x0007E98C
		public override float GetMaxOarForceFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.MaxOarForceBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Deer)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x0008081C File Offset: 0x0007EA1C
		public override float GetSailForceFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.SailForceBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Swan)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000808AC File Offset: 0x0007EAAC
		public override float GetCrewMeleeDamageFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewMeleeDamageBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00080920 File Offset: 0x0007EB20
		public override int GetAdditionalArcherQuivers(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ArcherQuiverBonus;
				}
			}
			return num;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00080990 File Offset: 0x0007EB90
		public override int GetAdditionalThrowingWeaponStack(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ThrowingWeaponStackBonus;
				}
			}
			return num;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00080A00 File Offset: 0x0007EC00
		public override float GetSailRotationSpeedFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.SailRotationSpeedBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00080A74 File Offset: 0x0007EC74
		public override float GetFurlUnfurlSpeedFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.FurlUnfurlSpeedBonusMultiplier;
				}
			}
			return num;
		}
	}
}
