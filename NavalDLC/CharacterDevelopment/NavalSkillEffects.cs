using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000143 RID: 323
	public class NavalSkillEffects
	{
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0008C86E File Offset: 0x0008AA6E
		private static NavalSkillEffects Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalSkillEffects;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x0008C87A File Offset: 0x0008AA7A
		public static SkillEffect WindBonus
		{
			get
			{
				return NavalSkillEffects.Instance._effectWindBonus;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x0008C886 File Offset: 0x0008AA86
		public static SkillEffect NavalAutoBattleSimulationAdvantage
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalAutoBattleSimulationAdvantage;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x0008C892 File Offset: 0x0008AA92
		public static SkillEffect NavalAutoBattleCombatPenaltyNegation
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalAutoBattleCombatPenaltyNegation;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x0008C89E File Offset: 0x0008AA9E
		public static SkillEffect NavalBattleCombatPenaltyNegation
		{
			get
			{
				return NavalSkillEffects.Instance._effectNavalBattleCombatPenaltyNegation;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0008C8AA File Offset: 0x0008AAAA
		public static SkillEffect ShipDamageReduction
		{
			get
			{
				return NavalSkillEffects.Instance._effectShipDamageReduction;
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0008C8B6 File Offset: 0x0008AAB6
		public NavalSkillEffects()
		{
			this.RegisterAll();
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x0008C8C4 File Offset: 0x0008AAC4
		private void RegisterAll()
		{
			this._effectWindBonus = this.Create("WindBonus");
			this._effectNavalAutoBattleSimulationAdvantage = this.Create("NavalAutoBattleSimulationAdvantage");
			this._effectNavalAutoBattleCombatPenaltyNegation = this.Create("NavalAutoBattleCombatPenaltyNegation");
			this._effectNavalBattleCombatPenaltyNegation = this.Create("NavalBattleCombatPenaltyNegation");
			this._effectShipDamageReduction = this.Create("ShipDamageReduction");
			this.InitializeAll();
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0008C92C File Offset: 0x0008AB2C
		private SkillEffect Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<SkillEffect>(new SkillEffect(stringId));
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0008C944 File Offset: 0x0008AB44
		private void InitializeAll()
		{
			this._effectWindBonus.Initialize(new TextObject("{=LxA3WTjm}Sailing speed increased by {a0}%", null), NavalSkills.Shipmaster, 5, 0.0005f, 1, 0f, float.MinValue, float.MaxValue);
			this._effectNavalAutoBattleSimulationAdvantage.Initialize(new TextObject("{=Z2uaBxah}Naval simulation advantage: +{a0}%", null), NavalSkills.Mariner, 5, 0.001f, 1, 0f, float.MinValue, float.MaxValue);
			this._effectNavalAutoBattleCombatPenaltyNegation.Initialize(new TextObject("{=7XMyYI9e}Naval Auto Battle Combat Penalty Negation Effect", null), NavalSkills.Mariner, 5, 0.5f, 1, 0f, float.MinValue, float.MaxValue);
			this._effectNavalBattleCombatPenaltyNegation.Initialize(new TextObject("{=k6EubLby}Naval Battle Combat Penalty Negation Effect", null), NavalSkills.Mariner, 5, -0.005f, 1, 0f, float.MinValue, float.MaxValue);
			this._effectShipDamageReduction.Initialize(new TextObject("{=CyZvyfRa}Reduce ships' received damage by {a0}%", null), NavalSkills.Boatswain, 5, -0.0025f, 1, 0f, float.MinValue, float.MaxValue);
		}

		// Token: 0x04000AC8 RID: 2760
		private SkillEffect _effectWindBonus;

		// Token: 0x04000AC9 RID: 2761
		private SkillEffect _effectNavalAutoBattleSimulationAdvantage;

		// Token: 0x04000ACA RID: 2762
		private SkillEffect _effectNavalAutoBattleCombatPenaltyNegation;

		// Token: 0x04000ACB RID: 2763
		private SkillEffect _effectNavalBattleCombatPenaltyNegation;

		// Token: 0x04000ACC RID: 2764
		private SkillEffect _effectShipDamageReduction;
	}
}
