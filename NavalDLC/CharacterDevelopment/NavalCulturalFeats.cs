using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000141 RID: 321
	public class NavalCulturalFeats
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x0008B2A1 File Offset: 0x000894A1
		public static NavalCulturalFeats Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalCulturalFeats;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x0008B2AD File Offset: 0x000894AD
		public static FeatObject NordHostileActionBonusFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordHostileActionBonusLootFeat;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x0008B2B9 File Offset: 0x000894B9
		public static FeatObject NordHostileActionSpeedFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordHostileActionSpeedFeat;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x0008B2C5 File Offset: 0x000894C5
		public static FeatObject NordShipMovementFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordShipMovementFeat;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x0008B2D1 File Offset: 0x000894D1
		public static FeatObject NordArmyCohesionFeat
		{
			get
			{
				return NavalCulturalFeats.Instance._nordArmyCohesionFeat;
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0008B2DD File Offset: 0x000894DD
		public NavalCulturalFeats()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0008B2F4 File Offset: 0x000894F4
		private void RegisterAll()
		{
			this._nordHostileActionBonusLootFeat = this.Create("nord_hostile_action_bonus");
			this._nordHostileActionSpeedFeat = this.Create("nord_hostile_action_speed");
			this._nordShipMovementFeat = this.Create("nord_ship_movemenet_increase");
			this._nordArmyCohesionFeat = this.Create("nord_decreased_cohesion_rate");
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0008B345 File Offset: 0x00089545
		private FeatObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<FeatObject>(new FeatObject(stringId));
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0008B35C File Offset: 0x0008955C
		private void InitializeAll()
		{
			this._nordHostileActionSpeedFeat.Initialize("{=!}nord_hostile_action_speed", "{=eI8zKXld}20% raid speed bonus while raiding.", 0.2f, true, 1);
			this._nordHostileActionBonusLootFeat.Initialize("{=!}nord_hostile_action_bonus", "{=hUSnaX6O}+30% more loot from villages, villagers and caravans.", 0.3f, true, 1);
			this._nordShipMovementFeat.Initialize("{=!}nord_ship_movemenet_increase", "{=bEw6FNpM}20% ship movement speed in rivers and coastal seas.", 0.1f, true, 1);
			this._nordArmyCohesionFeat.Initialize("{=!}nord_decreased_cohesion_rate", "{=AnanB4d6}Armies that are commanded by a Nord commander lose 30% more cohesion on land.", -0.3f, false, 1);
		}

		// Token: 0x04000A85 RID: 2693
		private FeatObject _nordHostileActionBonusLootFeat;

		// Token: 0x04000A86 RID: 2694
		private FeatObject _nordHostileActionSpeedFeat;

		// Token: 0x04000A87 RID: 2695
		private FeatObject _nordShipMovementFeat;

		// Token: 0x04000A88 RID: 2696
		private FeatObject _nordArmyCohesionFeat;
	}
}
