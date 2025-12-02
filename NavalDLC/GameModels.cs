using System;
using System.Collections.Generic;
using NavalDLC.ComponentInterfaces;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x02000014 RID: 20
	public sealed class GameModels : GameModelsManager
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006724 File Offset: 0x00004924
		public static GameModels Instance
		{
			get
			{
				return NavalDLCManager.Instance.GameModels;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00006730 File Offset: 0x00004930
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00006738 File Offset: 0x00004938
		public ShipPhysicsParametersModel ShipPhysicsParametersModel { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00006741 File Offset: 0x00004941
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00006749 File Offset: 0x00004949
		public ClanShipOwnershipModel ClanShipOwnershipModel { get; private set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00006752 File Offset: 0x00004952
		// (set) Token: 0x060000DD RID: 221 RVA: 0x0000675A File Offset: 0x0000495A
		public ShipDistributionModel ShipDistributionModel { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00006763 File Offset: 0x00004963
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000676B File Offset: 0x0000496B
		public ShipDeploymentModel ShipDeploymentModel { get; private set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00006774 File Offset: 0x00004974
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x0000677C File Offset: 0x0000497C
		public MapStormModel MapStormModel { get; private set; }

		// Token: 0x060000E2 RID: 226 RVA: 0x00006785 File Offset: 0x00004985
		public GameModels(IEnumerable<GameModel> inputComponents) : base(inputComponents)
		{
			this.GetDefaultGameModels();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006794 File Offset: 0x00004994
		private void GetDefaultGameModels()
		{
			this.ShipPhysicsParametersModel = base.GetGameModel<ShipPhysicsParametersModel>();
			this.ClanShipOwnershipModel = base.GetGameModel<ClanShipOwnershipModel>();
			this.ShipDistributionModel = base.GetGameModel<ShipDistributionModel>();
			this.ShipDeploymentModel = base.GetGameModel<ShipDeploymentModel>();
			this.MapStormModel = base.GetGameModel<MapStormModel>();
		}
	}
}
