using System;
using TaleWorlds.Core;

namespace NavalDLC.CustomBattle.CustomBattleObjects
{
	// Token: 0x02000026 RID: 38
	public class NavalCustomBattleBannerEffects
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001DF RID: 479 RVA: 0x000081A9 File Offset: 0x000063A9
		private static NavalCustomBattleBannerEffects Instance
		{
			get
			{
				return NavalCustomGame.Current.NavalCustomBattleBannerEffects;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000081B5 File Offset: 0x000063B5
		public static BannerEffect IncreasedMeleeDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedMeleeDamage;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000081C1 File Offset: 0x000063C1
		public static BannerEffect IncreasedMeleeDamageAgainstMountedTroops
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedMeleeDamageAgainstMountedTroops;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000081CD File Offset: 0x000063CD
		public static BannerEffect IncreasedRangedDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedRangedDamage;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x000081D9 File Offset: 0x000063D9
		public static BannerEffect IncreasedChargeDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedChargeDamage;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000081E5 File Offset: 0x000063E5
		public static BannerEffect DecreasedRangedWeaponAccuracy
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._decreasedRangedAccuracyPenalty;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000081F1 File Offset: 0x000063F1
		public static BannerEffect DecreasedMoraleShock
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._decreasedMoraleShock;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000081FD File Offset: 0x000063FD
		public static BannerEffect DecreasedMeleeAttackDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._decreasedMeleeAttackDamage;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00008209 File Offset: 0x00006409
		public static BannerEffect DecreasedRangedAttackDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._decreasedRangedAttackDamage;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00008215 File Offset: 0x00006415
		public static BannerEffect DecreasedShieldDamage
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._decreasedShieldDamage;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00008221 File Offset: 0x00006421
		public static BannerEffect IncreasedTroopMovementSpeed
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedTroopMovementSpeed;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000822D File Offset: 0x0000642D
		public static BannerEffect IncreasedMountMovementSpeed
		{
			get
			{
				return NavalCustomBattleBannerEffects.Instance._increasedMountMovementSpeed;
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008239 File Offset: 0x00006439
		public NavalCustomBattleBannerEffects()
		{
			this.RegisterAll();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00008248 File Offset: 0x00006448
		private void RegisterAll()
		{
			this._increasedMeleeDamage = this.Create("IncreasedMeleeDamage");
			this._increasedMeleeDamageAgainstMountedTroops = this.Create("IncreasedMeleeDamageAgainstMountedTroops");
			this._increasedRangedDamage = this.Create("IncreasedRangedDamage");
			this._increasedChargeDamage = this.Create("IncreasedChargeDamage");
			this._decreasedRangedAccuracyPenalty = this.Create("DecreasedRangedAccuracyPenalty");
			this._decreasedMoraleShock = this.Create("DecreasedMoraleShock");
			this._decreasedMeleeAttackDamage = this.Create("DecreasedMeleeAttackDamage");
			this._decreasedRangedAttackDamage = this.Create("DecreasedRangedAttackDamage");
			this._decreasedShieldDamage = this.Create("DecreasedShieldDamage");
			this._increasedTroopMovementSpeed = this.Create("IncreasedTroopMovementSpeed");
			this._increasedMountMovementSpeed = this.Create("IncreasedMountMovementSpeed");
			this.InitializeAll();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00008316 File Offset: 0x00006516
		private BannerEffect Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<BannerEffect>(new BannerEffect(stringId));
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00008330 File Offset: 0x00006530
		private void InitializeAll()
		{
			this._increasedMeleeDamage.Initialize("{=unaWKloT}Increased Melee Damage", "{=8ZNOgT8Z}{BONUS_AMOUNT}% melee damage to troops in your formation.", 0.05f, 0.1f, 0.15f, 1);
			this._increasedMeleeDamageAgainstMountedTroops.Initialize("{=2bHoiaoe}Increased Damage Against Mounted Troops", "{=9RZLSV3E}{BONUS_AMOUNT}% damage by melee troops in your formation against cavalry.", 0.1f, 0.2f, 0.3f, 1);
			this._increasedRangedDamage.Initialize("{=Ch5NpCd0}Increased Ranged Damage", "{=labbKop6}{BONUS_AMOUNT}% ranged damage to troops in your formation.", 0.04f, 0.06f, 0.08f, 1);
			this._decreasedRangedAccuracyPenalty.Initialize("{=MkBPRCuF}Decreased Ranged Accuracy Penalty", "{=Gu0Wxxul}{BONUS_AMOUNT}% accuracy penalty for ranged troops in your formation.", -0.04f, -0.06f, -0.08f, 1);
			this._increasedChargeDamage.Initialize("{=O2oBC9sH}Increased Charge Damage", "{=Z2xgnrDa}{BONUS_AMOUNT}% charge damage to mounted troops in your formation.", 0.1f, 0.2f, 0.3f, 1);
			this._decreasedMoraleShock.Initialize("{=nOMT0Cw6}Decreased Morale Shock", "{=W0agPHes}{BONUS_AMOUNT}% morale penalty from casualties to troops in your formation.", -0.1f, -0.2f, -0.3f, 1);
			this._decreasedMeleeAttackDamage.Initialize("{=a3Vc59WV}Decreased Taken Melee Attack Damage", "{=ORFrCYSn}{BONUS_AMOUNT}% damage by melee attacks to troops in your formation.", -0.05f, -0.1f, -0.15f, 1);
			this._decreasedRangedAttackDamage.Initialize("{=p0JFbL7G}Decreased Taken Ranged Attack Damage", "{=W0agPHes}{BONUS_AMOUNT}% morale penalty from casualties to troops in your formation.", -0.05f, -0.1f, -0.15f, 1);
			this._decreasedShieldDamage.Initialize("{=T79exjaP}Decreased Taken Shield Damage", "{=klGEDUmw}{BONUS_AMOUNT}% damage to shields of troops in your formation.", -0.15f, -0.25f, -0.3f, 1);
			this._increasedTroopMovementSpeed.Initialize("{=PbJAOKKZ}Increased Troop Movement Speed", "{=nqWulUTP}{BONUS_AMOUNT}% movement speed to infantry in your formation.", 0.15f, 0.25f, 0.3f, 1);
			this._increasedMountMovementSpeed.Initialize("{=nMfxbc0Y}Increased Mount Movement Speed", "{=g0l7W5xQ}{BONUS_AMOUNT}% movement speed to mounts in your formation.", 0.05f, 0.08f, 0.1f, 1);
		}

		// Token: 0x040000D3 RID: 211
		private BannerEffect _increasedMeleeDamage;

		// Token: 0x040000D4 RID: 212
		private BannerEffect _increasedMeleeDamageAgainstMountedTroops;

		// Token: 0x040000D5 RID: 213
		private BannerEffect _increasedRangedDamage;

		// Token: 0x040000D6 RID: 214
		private BannerEffect _increasedChargeDamage;

		// Token: 0x040000D7 RID: 215
		private BannerEffect _decreasedRangedAccuracyPenalty;

		// Token: 0x040000D8 RID: 216
		private BannerEffect _decreasedMoraleShock;

		// Token: 0x040000D9 RID: 217
		private BannerEffect _decreasedMeleeAttackDamage;

		// Token: 0x040000DA RID: 218
		private BannerEffect _decreasedRangedAttackDamage;

		// Token: 0x040000DB RID: 219
		private BannerEffect _decreasedShieldDamage;

		// Token: 0x040000DC RID: 220
		private BannerEffect _increasedTroopMovementSpeed;

		// Token: 0x040000DD RID: 221
		private BannerEffect _increasedMountMovementSpeed;
	}
}
