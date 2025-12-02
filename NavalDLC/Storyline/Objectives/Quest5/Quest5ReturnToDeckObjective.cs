using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004D RID: 77
	public class Quest5ReturnToDeckObjective : MissionObjective
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001FB93 File Offset: 0x0001DD93
		public override string UniqueId
		{
			get
			{
				return "quest_5_return_to_deck_objective";
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001FB9A File Offset: 0x0001DD9A
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=Cvwf3F6h}Return to Gunnar", null);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001FBA7 File Offset: 0x0001DDA7
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=ZRLg1dYM}Leave the hold to talk to Gunnar.", null);
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001FBB4 File Offset: 0x0001DDB4
		public Quest5ReturnToDeckObjective(Mission mission, GameEntity targetDoorEntity, GameEntity deckSpawnPointEntity) : base(mission)
		{
			this._deckSpawnPointEntity = deckSpawnPointEntity;
			this._targetDoor = new Quest5ReturnToDeckObjective.ReturnToDeckObjectiveTarget(targetDoorEntity);
			base.AddTarget(this._targetDoor);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001FBDC File Offset: 0x0001DDDC
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetDoor != null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001FBE8 File Offset: 0x0001DDE8
		protected override bool IsCompletionRequirementsMet()
		{
			return this._targetDoor != null && Agent.Main.Position.Distance(this._deckSpawnPointEntity.GlobalPosition) <= 3f;
		}

		// Token: 0x0400028C RID: 652
		private GameEntity _deckSpawnPointEntity;

		// Token: 0x0400028D RID: 653
		private Quest5ReturnToDeckObjective.ReturnToDeckObjectiveTarget _targetDoor;

		// Token: 0x020001A9 RID: 425
		private class ReturnToDeckObjectiveTarget : MissionObjectiveTarget<GameEntity>
		{
			// Token: 0x060017DF RID: 6111 RVA: 0x0009EACC File Offset: 0x0009CCCC
			public ReturnToDeckObjectiveTarget(GameEntity target) : base(target)
			{
			}

			// Token: 0x060017E0 RID: 6112 RVA: 0x0009EAD5 File Offset: 0x0009CCD5
			public override TextObject GetName()
			{
				return new TextObject("{=5MH4xtlD}Gunnar", null);
			}

			// Token: 0x060017E1 RID: 6113 RVA: 0x0009EAE2 File Offset: 0x0009CCE2
			public override Vec3 GetGlobalPosition()
			{
				return base.Target.GetGlobalFrame().origin + Vec3.Up;
			}

			// Token: 0x060017E2 RID: 6114 RVA: 0x0009EAFE File Offset: 0x0009CCFE
			public override bool IsActive()
			{
				return true;
			}
		}
	}
}
