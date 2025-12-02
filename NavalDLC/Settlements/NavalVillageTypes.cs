using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.Settlements
{
	// Token: 0x02000077 RID: 119
	public class NavalVillageTypes
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00038250 File Offset: 0x00036450
		private static NavalVillageTypes Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalVillageTypes;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0003825C File Offset: 0x0003645C
		public static VillageType WalrusHunter
		{
			get
			{
				return NavalVillageTypes.Instance.VillageTypeWalrusHunter;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00038268 File Offset: 0x00036468
		public static VillageType Whaler
		{
			get
			{
				return NavalVillageTypes.Instance.VillageTypeWhaler;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00038274 File Offset: 0x00036474
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0003827C File Offset: 0x0003647C
		internal VillageType VillageTypeWalrusHunter { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00038285 File Offset: 0x00036485
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0003828D File Offset: 0x0003648D
		internal VillageType VillageTypeWhaler { get; private set; }

		// Token: 0x0600084D RID: 2125 RVA: 0x00038296 File Offset: 0x00036496
		public NavalVillageTypes()
		{
			this.RegisterAll();
			this.InitializeAll();
			this.AddProductions();
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000382B0 File Offset: 0x000364B0
		private VillageType Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<VillageType>(new VillageType(stringId));
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000382C7 File Offset: 0x000364C7
		private void RegisterAll()
		{
			this.VillageTypeWalrusHunter = this.Create("walrus_hunter");
			this.VillageTypeWhaler = this.Create("whaler");
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000382EB File Offset: 0x000364EB
		private ItemObject GetItemObject(string objectId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<ItemObject>(new ItemObject(objectId));
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00038304 File Offset: 0x00036504
		private void InitializeAll()
		{
			this.VillageTypeWalrusHunter.Initialize(new TextObject("{=Eg7KEtGg}Walrus Tusk Hunters", null), "kitchen_horn", "fisherman_ucon", "fisherman_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("fish"), 5f)
			});
			this.VillageTypeWhaler.Initialize(new TextObject("{=QdCFs5tT}Whalers", null), "bd_barrel_a", "fisherman_ucon", "fisherman_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("fish"), 5f)
			});
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000383A4 File Offset: 0x000365A4
		private void AddProductions()
		{
			this.VillageTypeWalrusHunter.AddProductions(new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("walrus_tusk"), 1.4f)
			});
			this.VillageTypeWhaler.AddProductions(new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("whale_oil"), 1.8f)
			});
		}
	}
}
