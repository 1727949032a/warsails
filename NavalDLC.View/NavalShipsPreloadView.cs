using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.View
{
	// Token: 0x0200000A RID: 10
	public class NavalShipsPreloadView : MissionView
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00003B08 File Offset: 0x00001D08
		public override void OnBehaviorInitialize()
		{
			Mission.Current.Scene.SetDoNotAddEntitiesToTickList(true);
			DefaultNavalMissionLogic missionBehavior = base.Mission.GetMissionBehavior<DefaultNavalMissionLogic>();
			if (missionBehavior != null)
			{
				if (missionBehavior.PlayerShips != null)
				{
					foreach (IShipOrigin ship in missionBehavior.PlayerShips)
					{
						this.PreloadShip(ship);
					}
				}
				if (missionBehavior.PlayerAllyShips != null)
				{
					foreach (IShipOrigin ship2 in missionBehavior.PlayerAllyShips)
					{
						this.PreloadShip(ship2);
					}
				}
				if (missionBehavior.PlayerEnemyShips != null)
				{
					foreach (IShipOrigin ship3 in missionBehavior.PlayerEnemyShips)
					{
						this.PreloadShip(ship3);
					}
				}
				this._helperInstance.PreloadMeshesAndPhysics();
			}
			Mission.Current.Scene.SetDoNotAddEntitiesToTickList(false);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003C38 File Offset: 0x00001E38
		public override void OnSceneRenderingStarted()
		{
			this._helperInstance.WaitForMeshesToBeLoaded();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003C48 File Offset: 0x00001E48
		public void PreloadShip(IShipOrigin ship)
		{
			MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(ship.OriginShipId);
			GameEntity gameEntity = GameEntity.Instantiate(base.Mission.Scene, @object.Prefab, MatrixFrame.Identity, false, "");
			MissionShipFactory.CleanNonExistingUpgrades(gameEntity.WeakEntity, ship.GetShipVisualSlotInfos());
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			gameEntity.WeakEntity.GetChildrenRecursive(ref list);
			list.Add(gameEntity.WeakEntity);
			this._helperInstance.PreloadEntities(list);
			gameEntity.Remove(76);
		}

		// Token: 0x0400001B RID: 27
		private PreloadHelper _helperInstance = new PreloadHelper();
	}
}
