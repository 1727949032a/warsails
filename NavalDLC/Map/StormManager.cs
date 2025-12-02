using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Handlers;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Map
{
	// Token: 0x020000EB RID: 235
	public class StormManager : ICustomSystemManager
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0007C6E8 File Offset: 0x0007A8E8
		public MBReadOnlyList<Storm> SpawnedStorms
		{
			get
			{
				return this._spawnedStorms;
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0007C6F0 File Offset: 0x0007A8F0
		public StormManager()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.CampaignTick));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0007C73C File Offset: 0x0007A93C
		private void HourlyTick()
		{
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				this._spawnedStorms[i].HourlyTick();
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0007C770 File Offset: 0x0007A970
		private void CampaignTick(float campaignDt)
		{
			if (campaignDt > 0f)
			{
				for (int i = this._spawnedStorms.Count - 1; i >= 0; i--)
				{
					Storm storm = this._spawnedStorms[i];
					if (storm.IsReadyToBeFinalized)
					{
						storm.SetVisualDirty();
						this._spawnedStorms.RemoveAt(i);
					}
					else
					{
						storm.Tick(campaignDt);
					}
				}
				this.StormCollisionTick();
			}
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0007C7D4 File Offset: 0x0007A9D4
		private void StormCollisionTick()
		{
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				for (int j = i + 1; j < this._spawnedStorms.Count; j++)
				{
					Storm storm = this._spawnedStorms[i];
					Storm storm2 = this._spawnedStorms[j];
					if (storm.CurrentPosition.Distance(storm2.CurrentPosition) < storm.EffectRadius + storm2.EffectRadius)
					{
						((storm.EffectRadius > storm2.EffectRadius) ? storm2 : storm).ForceDeactivate();
					}
				}
			}
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0007C864 File Offset: 0x0007AA64
		public void CreateStormAtPosition(Vec2 position)
		{
			Storm storm = new Storm(position, NavalDLCManager.Instance.GameModels.MapStormModel.GetSpawnedStormTypeForPosition(position));
			this._spawnedStorms.Add(storm);
			NavalDLCEvents.Instance.OnStormCreated(storm);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0007C8A4 File Offset: 0x0007AAA4
		public void CreateStormAtPosition(Vec2 position, Storm.StormTypes stormType)
		{
			Storm storm = new Storm(position, stormType);
			this._spawnedStorms.Add(storm);
			NavalDLCEvents.Instance.OnStormCreated(storm);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x0007C8D0 File Offset: 0x0007AAD0
		public void OnAfterLoad()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.CampaignTick));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				this._spawnedStorms[i].OnAfterLoad();
			}
		}

		// Token: 0x040009C2 RID: 2498
		[SaveableField(10)]
		private MBList<Storm> _spawnedStorms = new MBList<Storm>();

		// Token: 0x040009C3 RID: 2499
		public bool DebugVisualsEnabled;

		// Token: 0x040009C4 RID: 2500
		public bool DebugVisualsStopped;
	}
}
