using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000121 RID: 289
	public class NavalDLCShipStatModel : ShipStatModel
	{
		// Token: 0x0600131E RID: 4894 RVA: 0x000863A7 File Offset: 0x000845A7
		public override float GetShipFlagshipScore(Ship ship)
		{
			return this.GetShipTierf(ship) * MathF.Max(0.1f, ship.HitPoints / ship.MaxHitPoints);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000863C8 File Offset: 0x000845C8
		private float GetShipTierf(Ship ship)
		{
			int num = ship.ShipHull.Value;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					if (ship.ShipHull.Type == null)
					{
						num += pieceAtSlot.LightValue;
					}
					else if (ship.ShipHull.Type == 1)
					{
						num += pieceAtSlot.MediumValue;
					}
					else
					{
						num += pieceAtSlot.HeavyValue;
					}
				}
			}
			if (ship.Figurehead != null)
			{
				num += 15000;
			}
			return (float)num;
		}
	}
}
