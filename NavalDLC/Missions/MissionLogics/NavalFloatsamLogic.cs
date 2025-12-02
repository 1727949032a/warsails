using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C4 RID: 196
	public class NavalFloatsamLogic : MissionLogic
	{
		// Token: 0x06000E5E RID: 3678 RVA: 0x0006C61E File Offset: 0x0006A81E
		public override void OnBehaviorInitialize()
		{
			Mission.Current.OnMissileRemovedEvent += this.OnMissileRemoved;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0006C637 File Offset: 0x0006A837
		public override void AfterStart()
		{
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0006C639 File Offset: 0x0006A839
		public override void OnMissionTick(float dt)
		{
			this.CheckFloatsamTimers();
			this.TickFadingOutEntities();
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0006C647 File Offset: 0x0006A847
		protected override void OnEndMission()
		{
			this._orderedEntities.Clear();
			this._fadingOutEntities.Clear();
			this._orderedEntities = null;
			this._fadingOutEntities = null;
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0006C670 File Offset: 0x0006A870
		public void RegisterFloatsamInstance(GameEntity entity)
		{
			if (this._orderedEntities.Count >= 40)
			{
				this._orderedEntities.Dequeue();
				NavalFloatsamLogic.FadingOutRecord item = default(NavalFloatsamLogic.FadingOutRecord);
				item.FloatsamEntity = entity;
				item.FadeOutTimer = new Timer(Mission.Current.CurrentTime, 1.5f, true);
				this._fadingOutEntities.Enqueue(item);
			}
			NavalFloatsamLogic.FloatSamRecord item2 = default(NavalFloatsamLogic.FloatSamRecord);
			item2.FloatsamEntity = entity;
			item2.DeSpawnTimer = new Timer(Mission.Current.CurrentTime, 15f, true);
			this._orderedEntities.Enqueue(item2);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0006C708 File Offset: 0x0006A908
		private void CheckFloatsamTimers()
		{
			while (this._orderedEntities.Count > 0)
			{
				NavalFloatsamLogic.FloatSamRecord floatSamRecord = this._orderedEntities.Peek();
				if (!floatSamRecord.DeSpawnTimer.Check(Mission.Current.CurrentTime))
				{
					break;
				}
				NavalFloatsamLogic.FadingOutRecord item = default(NavalFloatsamLogic.FadingOutRecord);
				item.FloatsamEntity = floatSamRecord.FloatsamEntity;
				item.FadeOutTimer = new Timer(Mission.Current.CurrentTime, 1.5f, true);
				this._fadingOutEntities.Enqueue(item);
				this._orderedEntities.Dequeue();
			}
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0006C794 File Offset: 0x0006A994
		private void TickFadingOutEntities()
		{
			float currentTime = Mission.Current.CurrentTime;
			while (this._fadingOutEntities.Count > 0)
			{
				NavalFloatsamLogic.FadingOutRecord fadingOutRecord = this._fadingOutEntities.Peek();
				if (!fadingOutRecord.FadeOutTimer.Check(currentTime))
				{
					break;
				}
				if (fadingOutRecord.FloatsamEntity.HasScene())
				{
					Mission.Current.Scene.RemoveEntity(fadingOutRecord.FloatsamEntity, 35);
				}
				this._fadingOutEntities.Dequeue();
			}
			foreach (NavalFloatsamLogic.FadingOutRecord fadingOutRecord2 in this._fadingOutEntities)
			{
				float alpha = 1f - MBMath.ClampFloat((fadingOutRecord2.FadeOutTimer.StartTime - currentTime) / 1.5f, 0f, 1f);
				fadingOutRecord2.FloatsamEntity.SetAlpha(alpha);
			}
		}

		// Token: 0x040008B3 RID: 2227
		private const int MaxNumberOfFloatsam = 40;

		// Token: 0x040008B4 RID: 2228
		private const float FloatsamAliveDuration = 15f;

		// Token: 0x040008B5 RID: 2229
		private const float FadeOutDuration = 1.5f;

		// Token: 0x040008B6 RID: 2230
		private Queue<NavalFloatsamLogic.FloatSamRecord> _orderedEntities = new Queue<NavalFloatsamLogic.FloatSamRecord>();

		// Token: 0x040008B7 RID: 2231
		private Queue<NavalFloatsamLogic.FadingOutRecord> _fadingOutEntities = new Queue<NavalFloatsamLogic.FadingOutRecord>();

		// Token: 0x0200021E RID: 542
		private struct FloatSamRecord
		{
			// Token: 0x04000F07 RID: 3847
			internal GameEntity FloatsamEntity;

			// Token: 0x04000F08 RID: 3848
			internal Timer DeSpawnTimer;
		}

		// Token: 0x0200021F RID: 543
		private struct FadingOutRecord
		{
			// Token: 0x04000F09 RID: 3849
			internal GameEntity FloatsamEntity;

			// Token: 0x04000F0A RID: 3850
			internal Timer FadeOutTimer;
		}
	}
}
