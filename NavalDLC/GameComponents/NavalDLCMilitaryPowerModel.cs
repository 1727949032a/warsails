using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000109 RID: 265
	public class NavalDLCMilitaryPowerModel : MilitaryPowerModel
	{
		// Token: 0x06001263 RID: 4707 RVA: 0x00083068 File Offset: 0x00081268
		public override float GetPowerOfParty(PartyBase party, BattleSideEnum side, MapEvent.PowerCalculationContext context)
		{
			if (context != 9 && context != 10 && context != 11)
			{
				return base.BaseModel.GetPowerOfParty(party, side, context);
			}
			if (party.Ships.Count == 0)
			{
				return 0f;
			}
			float powerOfParty = base.BaseModel.GetPowerOfParty(party, side, context);
			float num = LinQuick.AverageQ<Ship>(party.Ships, (Ship x) => x.GetCombatFactor());
			float num2 = powerOfParty * num;
			float num3 = 1f;
			float num4 = (float)LinQuick.SumQ<Ship>(party.Ships, (Ship x) => x.TotalCrewCapacity);
			if ((float)party.NumberOfAllMembers > num4)
			{
				num3 = num4 / (float)party.NumberOfAllMembers;
			}
			return num2 * num3;
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0008312C File Offset: 0x0008132C
		public override float GetContextModifier(CharacterObject troop, BattleSideEnum battleSideEnum, MapEvent.PowerCalculationContext context)
		{
			if (context == 9 || context == 10 || context == 11)
			{
				return 0f;
			}
			return base.BaseModel.GetContextModifier(troop, battleSideEnum, context);
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00083154 File Offset: 0x00081354
		public override float GetContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (context == 9 || context == 10 || context == 11)
			{
				switch (ship.ShipHull.Type)
				{
				case 0:
					return this.GetLightShipContextModifier(ship, battleSide, context);
				case 1:
					return this.GetMediumShipContextModifier(ship, battleSide, context);
				case 2:
					return this.GetHeavyShipContextModifier(ship, battleSide, context);
				default:
					Debug.FailedAssert("unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCMilitaryPowerModel.cs", "GetContextModifier", 115);
					break;
				}
			}
			return base.BaseModel.GetContextModifier(ship, battleSide, context);
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000831D2 File Offset: 0x000813D2
		public override MapEvent.PowerCalculationContext GetContextForPosition(CampaignVec2 position)
		{
			return base.BaseModel.GetContextForPosition(position);
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x000831E0 File Offset: 0x000813E0
		public override float GetDefaultTroopPower(CharacterObject troop)
		{
			return base.BaseModel.GetDefaultTroopPower(troop);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x000831EE File Offset: 0x000813EE
		public override float GetPowerModifierOfHero(Hero leaderHero)
		{
			return base.BaseModel.GetPowerModifierOfHero(leaderHero);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000831FC File Offset: 0x000813FC
		public override float GetTroopPower(CharacterObject troop, BattleSideEnum side, MapEvent.PowerCalculationContext context, float leaderModifier)
		{
			return base.BaseModel.GetTroopPower(troop, side, context, leaderModifier);
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0008320E File Offset: 0x0008140E
		private float GetLightShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != 1)
			{
				return NavalDLCMilitaryPowerModel._lightShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._lightShipAttackerModifiers[context];
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x0008322B File Offset: 0x0008142B
		private float GetMediumShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != 1)
			{
				return NavalDLCMilitaryPowerModel._mediumShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._mediumShipAttackerModifiers[context];
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00083248 File Offset: 0x00081448
		private float GetHeavyShipContextModifier(Ship ship, BattleSideEnum battleSide, MapEvent.PowerCalculationContext context)
		{
			if (battleSide != 1)
			{
				return NavalDLCMilitaryPowerModel._heavyShipDefenderModifiers[context];
			}
			return NavalDLCMilitaryPowerModel._heavyShipAttackerModifiers[context];
		}

		// Token: 0x04000A04 RID: 2564
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _lightShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				0.2f
			},
			{
				10,
				-0.2f
			},
			{
				11,
				0.2f
			}
		};

		// Token: 0x04000A05 RID: 2565
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _lightShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				0.2f
			},
			{
				10,
				-0.2f
			},
			{
				11,
				0.2f
			}
		};

		// Token: 0x04000A06 RID: 2566
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _mediumShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				0f
			},
			{
				10,
				0f
			},
			{
				11,
				0f
			}
		};

		// Token: 0x04000A07 RID: 2567
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _mediumShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				0f
			},
			{
				10,
				0f
			},
			{
				11,
				0f
			}
		};

		// Token: 0x04000A08 RID: 2568
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _heavyShipAttackerModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				-0.2f
			},
			{
				10,
				0.2f
			},
			{
				11,
				-0.2f
			}
		};

		// Token: 0x04000A09 RID: 2569
		private static readonly Dictionary<MapEvent.PowerCalculationContext, float> _heavyShipDefenderModifiers = new Dictionary<MapEvent.PowerCalculationContext, float>
		{
			{
				9,
				-0.2f
			},
			{
				10,
				0.2f
			},
			{
				11,
				-0.2f
			}
		};
	}
}
