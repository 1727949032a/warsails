using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000152 RID: 338
	public class NavalOrderOfBattleCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060015C3 RID: 5571 RVA: 0x00094103 File Offset: 0x00092303
		public NavalOrderOfBattleCampaignBehavior()
		{
			this._navalBattleFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>();
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x00094116 File Offset: 0x00092316
		public override void RegisterEvents()
		{
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnHeroUnregisteredEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroUnregistered));
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x00094146 File Offset: 0x00092346
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>>("_navalBattleFormationInfos", ref this._navalBattleFormationInfos);
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0009415A File Offset: 0x0009235A
		public NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData GetFormationDataAtIndex(int formationIndex)
		{
			if (this._navalBattleFormationInfos.Count > formationIndex)
			{
				return this._navalBattleFormationInfos[formationIndex];
			}
			return null;
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x00094178 File Offset: 0x00092378
		public void SetFormationInfos(List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> formationInfos)
		{
			this._navalBattleFormationInfos = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>(formationInfos);
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00094188 File Offset: 0x00092388
		private void OnShipDestroyed(PartyBase owner, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			for (int i = this._navalBattleFormationInfos.Count - 1; i >= 0; i--)
			{
				if (this._navalBattleFormationInfos[i].Ship == ship)
				{
					this._navalBattleFormationInfos.RemoveAt(i);
				}
			}
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x000941D0 File Offset: 0x000923D0
		private void OnHeroUnregistered(Hero hero)
		{
			for (int i = this._navalBattleFormationInfos.Count - 1; i >= 0; i--)
			{
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData navalOrderOfBattleFormationData = this._navalBattleFormationInfos[i];
				if (navalOrderOfBattleFormationData.Captain == hero)
				{
					this._navalBattleFormationInfos[i] = new NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData(null, navalOrderOfBattleFormationData.Ship, navalOrderOfBattleFormationData.FormationClass, navalOrderOfBattleFormationData.Filters);
				}
			}
		}

		// Token: 0x04000AFD RID: 2813
		private List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> _navalBattleFormationInfos;

		// Token: 0x02000262 RID: 610
		public class NavalOrderOfBattleFormationData
		{
			// Token: 0x06001A50 RID: 6736 RVA: 0x000A90E8 File Offset: 0x000A72E8
			public NavalOrderOfBattleFormationData(Hero captain, Ship ship, DeploymentFormationClass formationClass, Dictionary<FormationFilterType, bool> filters)
			{
				this.Captain = captain;
				this.Ship = ship;
				this.FormationClass = formationClass;
				this.Filters = new Dictionary<FormationFilterType, bool>();
				foreach (FormationFilterType key in filters.Keys)
				{
					this.Filters.Add(key, filters[key]);
				}
			}

			// Token: 0x04000FD5 RID: 4053
			[SaveableField(1)]
			public readonly Hero Captain;

			// Token: 0x04000FD6 RID: 4054
			[SaveableField(2)]
			public readonly Ship Ship;

			// Token: 0x04000FD7 RID: 4055
			[SaveableField(3)]
			public readonly DeploymentFormationClass FormationClass;

			// Token: 0x04000FD8 RID: 4056
			[SaveableField(4)]
			public readonly Dictionary<FormationFilterType, bool> Filters;
		}
	}
}
