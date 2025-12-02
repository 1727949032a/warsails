using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000056 RID: 86
	internal class CheckpointObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00020037 File Offset: 0x0001E237
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0002003F File Offset: 0x0001E23F
		public GameEntity GameEntity { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00020048 File Offset: 0x0001E248
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00020050 File Offset: 0x0001E250
		public bool Active { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00020059 File Offset: 0x0001E259
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00020061 File Offset: 0x0001E261
		public VolumeBox VolumeBox { get; private set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0002006A File Offset: 0x0001E26A
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00020072 File Offset: 0x0001E272
		public float Radius { get; private set; } = 20f;

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0002007B File Offset: 0x0001E27B
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00020083 File Offset: 0x0001E283
		public TextObject Name { get; private set; }

		// Token: 0x0600055D RID: 1373 RVA: 0x0002008C File Offset: 0x0001E28C
		public CheckpointObjectiveTarget(GameEntity gameEntity)
		{
			this.GameEntity = gameEntity;
			GameEntity gameEntity2 = this.GameEntity;
			this.VolumeBox = ((gameEntity2 != null) ? gameEntity2.GetFirstScriptOfType<VolumeBox>() : null);
			this.Active = false;
			this.Name = TextObject.GetEmpty();
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000200DB File Offset: 0x0001E2DB
		public void SetActive(bool isActive)
		{
			this.Active = isActive;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000200E4 File Offset: 0x0001E2E4
		public void SetRadius(float radius)
		{
			this.Radius = radius;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000200ED File Offset: 0x0001E2ED
		public void SetName(TextObject name)
		{
			this.Name = name;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000200F6 File Offset: 0x0001E2F6
		public override Vec3 GetGlobalPosition()
		{
			return this.GameEntity.GlobalPosition;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00020104 File Offset: 0x0001E304
		public bool IsInside(Vec3 position)
		{
			if (this.VolumeBox != null)
			{
				return this.VolumeBox.IsPointIn(position);
			}
			return this.GetGlobalPosition().DistanceSquared(position) <= this.Radius * this.Radius;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00020147 File Offset: 0x0001E347
		public override TextObject GetName()
		{
			return this.Name;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0002014F File Offset: 0x0001E34F
		public override bool IsActive()
		{
			return this.Active;
		}
	}
}
