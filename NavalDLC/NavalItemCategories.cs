using System;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x0200001E RID: 30
	public class NavalItemCategories
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00007F2D File Offset: 0x0000612D
		private static NavalItemCategories Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalItemCategories;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007F39 File Offset: 0x00006139
		public static ItemCategory WalrusTusk
		{
			get
			{
				return NavalItemCategories.Instance._itemCategoryWalrusTusk;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00007F45 File Offset: 0x00006145
		public static ItemCategory WhaleOil
		{
			get
			{
				return NavalItemCategories.Instance._itemCategoryWhaleOil;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00007F51 File Offset: 0x00006151
		public NavalItemCategories()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00007F65 File Offset: 0x00006165
		private static ItemCategory Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory(stringId));
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00007F7C File Offset: 0x0000617C
		private void RegisterAll()
		{
			this._itemCategoryWalrusTusk = NavalItemCategories.Create("walrus_tusk");
			this._itemCategoryWhaleOil = NavalItemCategories.Create("whale_oil");
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00007FA0 File Offset: 0x000061A0
		private void InitializeAll()
		{
			this._itemCategoryWalrusTusk.InitializeObject(true, 10, 38, 3, null, 0f, false, true);
			this._itemCategoryWhaleOil.InitializeObject(true, 10, 38, 3, null, 0f, false, true);
		}

		// Token: 0x0400008E RID: 142
		private ItemCategory _itemCategoryWalrusTusk;

		// Token: 0x0400008F RID: 143
		private ItemCategory _itemCategoryWhaleOil;
	}
}
