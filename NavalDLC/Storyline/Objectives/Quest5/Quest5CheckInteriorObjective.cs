using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000043 RID: 67
	public class Quest5CheckInteriorObjective : MissionObjective
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0001F566 File Offset: 0x0001D766
		public override string UniqueId
		{
			get
			{
				return "quest_5_check_interior_objective";
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001F56D File Offset: 0x0001D76D
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=eVJ4HNv1}Enter the hold", null);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0001F57A File Offset: 0x0001D77A
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=aKzRozvo}Enter the hold of the ship.", null);
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001F587 File Offset: 0x0001D787
		public Quest5CheckInteriorObjective(Mission mission, GameEntity targetDoor, GameEntity interiorSpawnPointEntity) : base(mission)
		{
			this._interiorSpawnPointEntity = interiorSpawnPointEntity;
			this._targetDoor = new Quest5CheckInteriorObjective.CheckInteriorObjectiveTarget(targetDoor);
			base.AddTarget(this._targetDoor);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001F5AF File Offset: 0x0001D7AF
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetDoor != null;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001F5BC File Offset: 0x0001D7BC
		protected override bool IsCompletionRequirementsMet()
		{
			return this._targetDoor != null && Agent.Main.Position.Distance(this._interiorSpawnPointEntity.GlobalPosition) <= 3f;
		}

		// Token: 0x0400027F RID: 639
		private readonly GameEntity _interiorSpawnPointEntity;

		// Token: 0x04000280 RID: 640
		private Quest5CheckInteriorObjective.CheckInteriorObjectiveTarget _targetDoor;

		// Token: 0x020001A2 RID: 418
		private class CheckInteriorObjectiveTarget : MissionObjectiveTarget<GameEntity>
		{
			// Token: 0x060017C4 RID: 6084 RVA: 0x0009E8F6 File Offset: 0x0009CAF6
			public CheckInteriorObjectiveTarget(GameEntity target) : base(target)
			{
			}

			// Token: 0x060017C5 RID: 6085 RVA: 0x0009E8FF File Offset: 0x0009CAFF
			public override TextObject GetName()
			{
				return new TextObject("{=i5ZKtbOR}Hold", null);
			}

			// Token: 0x060017C6 RID: 6086 RVA: 0x0009E90C File Offset: 0x0009CB0C
			public override Vec3 GetGlobalPosition()
			{
				return base.Target.GetGlobalFrame().origin + Vec3.Up;
			}

			// Token: 0x060017C7 RID: 6087 RVA: 0x0009E928 File Offset: 0x0009CB28
			public override bool IsActive()
			{
				return true;
			}
		}
	}
}
