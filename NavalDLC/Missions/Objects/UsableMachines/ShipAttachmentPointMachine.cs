using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.UsableMachineAIs;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000AE RID: 174
	public class ShipAttachmentPointMachine : UsableMachine
	{
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000636A4 File Offset: 0x000618A4
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x000636AC File Offset: 0x000618AC
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000636B5 File Offset: 0x000618B5
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x000636BD File Offset: 0x000618BD
		public ShipAttachmentMachine.ShipAttachment CurrentAttachment { get; private set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000636C6 File Offset: 0x000618C6
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x000636CE File Offset: 0x000618CE
		public Vec3 HookAttachLocalPosition { get; private set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x000636D7 File Offset: 0x000618D7
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x000636DF File Offset: 0x000618DF
		public GameEntity ConnectionClipPlaneEntity { get; private set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000636E8 File Offset: 0x000618E8
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x000636F0 File Offset: 0x000618F0
		public GameEntity RampBarrier { get; private set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000636F9 File Offset: 0x000618F9
		internal MBReadOnlyList<GameEntity> RampPhysicsList
		{
			get
			{
				return this._rampPhysicsList;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00063701 File Offset: 0x00061901
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00063709 File Offset: 0x00061909
		public GameEntity RampVisualEntity { get; private set; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x00063712 File Offset: 0x00061912
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x0006371A File Offset: 0x0006191A
		public ShipAttachmentMachine LinkedAttachmentMachine { get; private set; }

		// Token: 0x06000CDA RID: 3290 RVA: 0x00063724 File Offset: 0x00061924
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity parent = base.GameEntity.Parent;
			while (this.OwnerShip == null && parent.IsValid)
			{
				this.OwnerShip = parent.GetFirstScriptOfType<MissionShip>();
				parent = parent.Parent;
			}
			if (base.GameEntity.Parent.GetScriptCountOfTypeRecursive<ShipAttachmentMachine>() == 1)
			{
				this.LinkedAttachmentMachine = base.GameEntity.Parent.GetFirstScriptOfTypeRecursive<ShipAttachmentMachine>();
			}
			int childCount = base.GameEntity.ChildCount;
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			for (int i = 0; i < childCount; i++)
			{
				WeakGameEntity child = base.GameEntity.GetChild(i);
				if (child.Name == "hook_attach_point")
				{
					this.HookAttachLocalPosition = child.GetFrame().origin + 0.5f * child.GetFrame().rotation.u.NormalizedCopy();
					weakGameEntity = child;
				}
				else if (child.Name == "focus_object")
				{
					this._focusObject = GameEntity.CreateFromWeakEntity(child);
				}
			}
			if (weakGameEntity != WeakGameEntity.Invalid)
			{
				weakGameEntity.Remove(78);
			}
			this.ConnectionClipPlaneEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTagRecursive("connection_point"));
			this.RampBarrier = GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("connection_barrier"));
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenWithTagRecursive(list, "step_capsule");
			this._rampPhysicsList = new MBList<GameEntity>();
			foreach (WeakGameEntity weakGameEntity2 in list)
			{
				if (weakGameEntity2.GetVisibilityExcludeParents())
				{
					GameEntity gameEntity = GameEntity.CreateFromWeakEntity(weakGameEntity2);
					gameEntity.SetVisibilityExcludeParents(false);
					this._rampPhysicsList.Add(gameEntity);
				}
			}
			this.RampVisualEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTagRecursive("bridge_target"));
			this.RampVisualEntity.SetVisibilityExcludeParents(false);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.EnemyRangeToStopUsing = 5f;
			this.IsDisabledForAttackerAIDueToEnemyInRange = new QueryData<bool>(() => this.OwnerShip != null && this.OwnerShip.ShipOrder != null && this.OwnerShip.ShipOrder.IsEnemyOnShip, 1f);
			this.IsDisabledForDefenderAIDueToEnemyInRange = new QueryData<bool>(() => this.OwnerShip != null && this.OwnerShip.ShipOrder != null && this.OwnerShip.ShipOrder.IsEnemyOnShip, 1f);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000639B4 File Offset: 0x00061BB4
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2 | base.GetTickRequirement();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000639BE File Offset: 0x00061BBE
		public override void OnDeploymentFinished()
		{
			base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000639D8 File Offset: 0x00061BD8
		protected override void OnTick(float dt)
		{
			ShipAttachmentMachine linkedAttachmentMachine = this.LinkedAttachmentMachine;
			bool flag = ((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) != null || this.CurrentAttachment == null || (base.PilotAgent == null && (this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.OwnerShip.IsDisconnectionBlocked()));
			base.PilotStandingPoint.SetIsDeactivatedSynched(flag);
			if (this._focusObject.GetVisibilityExcludeParents() == flag)
			{
				this._focusObject.SetVisibilityExcludeParents(!flag);
			}
			if (base.PilotAgent != null && this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				if (base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_ship_connection_break, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
				{
					if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
					{
						this.CurrentAttachment.AttachmentSource.DisconnectAttachment();
						base.PilotAgent.StopUsingGameObject(true, 1);
						return;
					}
				}
				else
				{
					base.PilotAgent.StopUsingGameObject(true, 1);
				}
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00063AEE File Offset: 0x00061CEE
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00063AF5 File Offset: 0x00061CF5
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00063AF8 File Offset: 0x00061CF8
		public void AssignConnection(ShipAttachmentMachine.ShipAttachment shipAttachment)
		{
			this.CurrentAttachment = shipAttachment;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00063B01 File Offset: 0x00061D01
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=PUbT3s7W}{KEY} Cut Loose", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00063B30 File Offset: 0x00061D30
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentMachine linkedAttachmentMachine = this.LinkedAttachmentMachine;
				if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null || this.LinkedAttachmentMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return new TextObject("{=7zCPG8TR}Hook", null);
				}
			}
			return new TextObject("{=kCMGJl1W}Bridge", null);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00063B94 File Offset: 0x00061D94
		public bool IsShipAttachmentMachinePointBridgeWithEnemy()
		{
			if (this.CurrentAttachment != null)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = this.CurrentAttachment;
				Team team;
				if (currentAttachment == null)
				{
					team = null;
				}
				else
				{
					ShipAttachmentMachine attachmentSource = currentAttachment.AttachmentSource;
					if (attachmentSource == null)
					{
						team = null;
					}
					else
					{
						MissionShip ownerShip = attachmentSource.OwnerShip;
						team = ((ownerShip != null) ? ownerShip.Team : null);
					}
				}
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = this.CurrentAttachment;
				Team team2;
				if (currentAttachment2 == null)
				{
					team2 = null;
				}
				else
				{
					ShipAttachmentPointMachine attachmentTarget = currentAttachment2.AttachmentTarget;
					if (attachmentTarget == null)
					{
						team2 = null;
					}
					else
					{
						MissionShip ownerShip2 = attachmentTarget.OwnerShip;
						team2 = ((ownerShip2 != null) ? ownerShip2.Team : null);
					}
				}
				Team team3 = team2;
				return team.IsEnemyOf(team3) && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected;
			}
			return false;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00063C18 File Offset: 0x00061E18
		public bool IsShipAttachmentPointBridged()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00063C44 File Offset: 0x00061E44
		public bool IsShipAttachmentPointConnectedToEnemy()
		{
			if (this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) && this.CurrentAttachment.AttachmentSource.OwnerShip.Team != null && this.CurrentAttachment.AttachmentTarget.OwnerShip.Team != null && this.CurrentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(this.CurrentAttachment.AttachmentTarget.OwnerShip.Team))
			{
				Formation formation = this.CurrentAttachment.AttachmentSource.OwnerShip.Formation;
				return formation != null && formation.CountOfUnits > 0;
			}
			return false;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00063D0D File Offset: 0x00061F0D
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipAttachmentPointAI(this);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00063D15 File Offset: 0x00061F15
		protected override bool OnCheckForProblems()
		{
			return true;
		}

		// Token: 0x04000809 RID: 2057
		[EditableScriptComponentVariable(true, "")]
		public int RelatedShipNavmeshOffset;

		// Token: 0x0400080D RID: 2061
		private GameEntity _focusObject;

		// Token: 0x04000810 RID: 2064
		private MBList<GameEntity> _rampPhysicsList;
	}
}
