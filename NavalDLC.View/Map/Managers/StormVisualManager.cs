using System;
using System.Collections.Generic;
using NavalDLC.Map;
using NavalDLC.View.Map.Visuals;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;

namespace NavalDLC.View.Map.Managers
{
	// Token: 0x02000038 RID: 56
	public class StormVisualManager : EntityVisualManagerBase<Storm>
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000D47E File Offset: 0x0000B67E
		public static StormVisualManager Current
		{
			get
			{
				return SandBoxViewSubModule.SandBoxViewVisualManager.GetEntityComponent<StormVisualManager>();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000D48A File Offset: 0x0000B68A
		public override int Priority
		{
			get
			{
				return 80;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000D490 File Offset: 0x0000B690
		public StormVisualManager()
		{
			this._allStormVisuals = new List<StormVisual>();
			NavalDLCEvents.OnStormCreatedEvent.AddNonSerializedListener(this, new Action<Storm>(this.StormCreated));
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				StormVisual item = new StormVisual(storm);
				this._allStormVisuals.Add(item);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000D520 File Offset: 0x0000B720
		private void StormCreated(Storm storm)
		{
			this._allStormVisuals.Add(new StormVisual(storm));
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000D534 File Offset: 0x0000B734
		public override MapEntityVisual<Storm> GetVisualOfEntity(Storm entity)
		{
			foreach (StormVisual stormVisual in this._allStormVisuals)
			{
				if (stormVisual.MapEntity == entity)
				{
					return stormVisual;
				}
			}
			return null;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000D590 File Offset: 0x0000B790
		public override void OnVisualTick(MapScreen screen, float realDt, float dt)
		{
			for (int i = this._allStormVisuals.Count - 1; i >= 0; i--)
			{
				StormVisual stormVisual = this._allStormVisuals[i];
				stormVisual.Tick();
				if (stormVisual.IsReadyToBeReleased)
				{
					this._allStormVisuals.RemoveAt(i);
				}
			}
		}

		// Token: 0x040000CB RID: 203
		private readonly List<StormVisual> _allStormVisuals;
	}
}
