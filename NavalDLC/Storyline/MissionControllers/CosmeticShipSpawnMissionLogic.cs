using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000066 RID: 102
	public class CosmeticShipSpawnMissionLogic : MissionLogic
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x00024504 File Offset: 0x00022704
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("cosmetic_ship_spawn_point"))
			{
				this._cosmeticShipSpawnPointEntities.Enqueue(item);
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0002456C File Offset: 0x0002276C
		public override void AfterStart()
		{
			base.AfterStart();
			while (!Extensions.IsEmpty<GameEntity>(this._cosmeticShipSpawnPointEntities))
			{
				ShipHull @object = MBObjectManager.Instance.GetObject<ShipHull>(Extensions.GetRandomElement<string>(this._cosmeticShipIdList));
				this.SpawnShip(@object);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000245AC File Offset: 0x000227AC
		private void SpawnShip(ShipHull shipHull)
		{
			MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(shipHull.MissionShipObjectId);
			uint num = 4291609515U;
			uint num2 = 4291609515U;
			GameEntity gameEntity = VisualShipFactory.CreateVisualShip(@object.Prefab, base.Mission.Scene, new List<ShipVisualSlotInfo>(), MBRandom.RandomInt(), 1f, num, num2, true);
			MatrixFrame globalFrame = this._cosmeticShipSpawnPointEntities.Dequeue().GetGlobalFrame();
			globalFrame.rotation.MakeUnit();
			float waterLevelAtPosition = base.Mission.Scene.GetWaterLevelAtPosition(globalFrame.origin.AsVec2, true, true);
			globalFrame.origin.z = waterLevelAtPosition;
			gameEntity.SetFrame(ref globalFrame, true);
			List<SailVisual> sailVisuals = new List<SailVisual>();
			this.CollectSailVisuals(gameEntity.WeakEntity, sailVisuals);
			this.FoldSails(sailVisuals);
			this._spawnedShipVisuals.Add(gameEntity, globalFrame);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0002467C File Offset: 0x0002287C
		private void CollectSailVisuals(WeakGameEntity shipEntity, List<SailVisual> sailVisuals)
		{
			sailVisuals.Clear();
			ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
			if (firstScriptOfType != null)
			{
				using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SailVisual sailVisual;
						if ((sailVisual = (enumerator.Current as SailVisual)) != null)
						{
							sailVisual.SailEnabled = false;
							sailVisual.SetFoldSailStepMultiplier(0.3f);
							sailVisual.SetFoldSailDuration(0.4f);
							sailVisual.SetUnfoldSailDuration(0.2f);
							sailVisual.FoldAnimationEnabled = false;
							sailVisuals.Add(sailVisual);
						}
					}
				}
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00024718 File Offset: 0x00022918
		private void FoldSails(List<SailVisual> sailVisuals)
		{
			foreach (SailVisual sailVisual in sailVisuals)
			{
				sailVisual.SailEnabled = false;
			}
		}

		// Token: 0x04000317 RID: 791
		private const string CosmeticShipSpawnPointTag = "cosmetic_ship_spawn_point";

		// Token: 0x04000318 RID: 792
		private const float AnimationSpeedMultiplier = 0.1f;

		// Token: 0x04000319 RID: 793
		private List<string> _cosmeticShipIdList = new List<string>
		{
			"nord_medium_ship",
			"khuzait_heavy_ship",
			"eastern_medium_ship",
			"empire_trade_ship"
		};

		// Token: 0x0400031A RID: 794
		private Queue<GameEntity> _cosmeticShipSpawnPointEntities = new Queue<GameEntity>();

		// Token: 0x0400031B RID: 795
		private Dictionary<GameEntity, MatrixFrame> _spawnedShipVisuals = new Dictionary<GameEntity, MatrixFrame>();
	}
}
