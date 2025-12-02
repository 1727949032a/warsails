using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000067 RID: 103
	public class LightScriptedFiresMissionController : MissionLogic
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x000247C4 File Offset: 0x000229C4
		public override void AfterStart()
		{
			base.AfterStart();
			List<GameEntity> list = Mission.Current.Scene.FindEntitiesWithTagExpression("light_scripted_fire(_\\d+)*").ToList<GameEntity>();
			GameEntity[] array = new GameEntity[list.Count];
			foreach (GameEntity gameEntity in list)
			{
				gameEntity.SetVisibilityExcludeParents(false);
				string[] array2 = gameEntity.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				});
				int num = int.Parse(array2[array2.Length - 1]);
				array[num - 1] = gameEntity;
			}
			foreach (GameEntity item in array)
			{
				this._fireEntities.Enqueue(item);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00024894 File Offset: 0x00022A94
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._isFiringTriggered)
			{
				if (this._fireTimer == null)
				{
					this._fireTimer = new MissionTimer(3f);
					return;
				}
				if (this._fireTimer.Check(false))
				{
					this._fireTimer = null;
					this._fireEntities.Dequeue().SetVisibilityExcludeParents(true);
					if (Extensions.IsEmpty<GameEntity>(this._fireEntities))
					{
						this._isFiringTriggered = false;
					}
				}
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00024903 File Offset: 0x00022B03
		public void TriggerFiring()
		{
			if (!Extensions.IsEmpty<GameEntity>(this._fireEntities))
			{
				this._isFiringTriggered = true;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0002491C File Offset: 0x00022B1C
		public void PutOutFires()
		{
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTagExpression("light_scripted_fire(_\\d+)*").ToList<GameEntity>())
			{
				gameEntity.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x0400031C RID: 796
		private const string FireTagExpression = "light_scripted_fire(_\\d+)*";

		// Token: 0x0400031D RID: 797
		private const float FireTimerAsSeconds = 3f;

		// Token: 0x0400031E RID: 798
		private Queue<GameEntity> _fireEntities = new Queue<GameEntity>();

		// Token: 0x0400031F RID: 799
		private MissionTimer _fireTimer;

		// Token: 0x04000320 RID: 800
		private bool _isFiringTriggered;
	}
}
