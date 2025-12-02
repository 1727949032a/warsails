using System;
using NavalDLC.Storyline.MissionControllers;
using SandBox.AI;
using SandBox.Objects.AnimationPoints;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.Objects
{
	// Token: 0x0200003F RID: 63
	public class BurnShipObject : UsableMachine
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001F102 File Offset: 0x0001D302
		public bool HasUser
		{
			get
			{
				return this._machineUsePoint.HasUser;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001F10F File Offset: 0x0001D30F
		public override bool IsDeactivated
		{
			get
			{
				return this._used;
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001F118 File Offset: 0x0001D318
		protected override void OnInit()
		{
			base.OnInit();
			this._controller = Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>();
			this._machineUsePoint = (DynamicObjectAnimationPoint)base.PilotStandingPoint;
			this._machineUsePoint.IsDeactivated = false;
			this._machineUsePoint.IsDisabledForPlayers = true;
			this._machineUsePoint.LockUserFrames = false;
			this._machineUsePoint.LockUserPositions = false;
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001F188 File Offset: 0x0001D388
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._hasUserCached != this.HasUser)
			{
				this._timer = 0f;
				this._hasUserCached = this.HasUser;
			}
			if (this._used)
			{
				return;
			}
			if (this._machineUsePoint.HasUser && !this._stateSet)
			{
				ActionIndexCache actionIndexCache = ActionIndexCache.Create(this._machineUsePoint.LoopStartAction);
				this._machineUsePoint.UserAgent.SetActionChannel(0, ref actionIndexCache, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				this._stateSet = true;
			}
			if (this._machineUsePoint.HasUser)
			{
				this._timer += dt;
			}
			if (this._stateSet && this._machineUsePoint.HasUser && this._timer > this.UseTime)
			{
				this.OnUse();
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001F273 File Offset: 0x0001D473
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=eAnAZNib}Barrel of oil", null);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001F280 File Offset: 0x0001D480
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2 | base.GetTickRequirement();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001F28A File Offset: 0x0001D48A
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = GameTexts.FindText("str_key_action", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001F2B9 File Offset: 0x0001D4B9
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new UsablePlaceAI(this);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001F2C1 File Offset: 0x0001D4C1
		private void OnUse()
		{
			this._machineUsePoint.UserAgent.StopUsingGameObject(true, 1);
			base.SetDisabled(true);
			this._used = true;
			this._controller.OnBurningMachineUsed(this);
		}

		// Token: 0x04000271 RID: 625
		public float UseTime = 5f;

		// Token: 0x04000272 RID: 626
		private DynamicObjectAnimationPoint _machineUsePoint;

		// Token: 0x04000273 RID: 627
		private BlockedEstuaryMissionController _controller;

		// Token: 0x04000274 RID: 628
		private bool _hasUserCached;

		// Token: 0x04000275 RID: 629
		private bool _stateSet;

		// Token: 0x04000276 RID: 630
		private bool _used;

		// Token: 0x04000277 RID: 631
		private float _timer;
	}
}
