using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000AC RID: 172
	public class ShipAttachmentMachine : UsableMachine
	{
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00061080 File Offset: 0x0005F280
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00061088 File Offset: 0x0005F288
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00061091 File Offset: 0x0005F291
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00061099 File Offset: 0x0005F299
		public ShipAttachmentMachine.ShipAttachment CurrentAttachment { get; private set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x000610A2 File Offset: 0x0005F2A2
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x000610AA File Offset: 0x0005F2AA
		public RopePileBaked RopeVisual { get; private set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x000610B3 File Offset: 0x0005F2B3
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x000610BB File Offset: 0x0005F2BB
		public ShipAttachmentPointMachine LinkedAttachmentPointMachine { get; private set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x000610C4 File Offset: 0x0005F2C4
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x000610CC File Offset: 0x0005F2CC
		public GameEntity ConnectionClipPlaneEntity { get; private set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x000610D5 File Offset: 0x0005F2D5
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x000610DD File Offset: 0x0005F2DD
		public GameEntity RampBarrier { get; private set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000610E6 File Offset: 0x0005F2E6
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x000610EE File Offset: 0x0005F2EE
		public float RopeMinLength { get; private set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x000610F7 File Offset: 0x0005F2F7
		internal MBReadOnlyList<GameEntity> RampPhysicsList
		{
			get
			{
				return this._rampPhysicsList;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000610FF File Offset: 0x0005F2FF
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00061107 File Offset: 0x0005F307
		internal GameEntity RampVisualEntity { get; private set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00061110 File Offset: 0x0005F310
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x00061118 File Offset: 0x0005F318
		public GameEntity BarrierSource { get; private set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00061121 File Offset: 0x0005F321
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x00061129 File Offset: 0x0005F329
		public GameEntity BarrierTarget { get; private set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00061132 File Offset: 0x0005F332
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x0006113A File Offset: 0x0005F33A
		public GameEntity VFoldSource { get; private set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00061143 File Offset: 0x0005F343
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x0006114B File Offset: 0x0005F34B
		public GameEntity Hook { get; private set; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00061154 File Offset: 0x0005F354
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x0006115C File Offset: 0x0005F35C
		public GameEntity VFoldTarget { get; private set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00061165 File Offset: 0x0005F365
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x0006116D File Offset: 0x0005F36D
		public GameEntity PlankBridgePhysicsEntity { get; private set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00061176 File Offset: 0x0005F376
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0006117E File Offset: 0x0005F37E
		public PlankBridgeSteppedAgentManager SteppedAgentManager { get; private set; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00061187 File Offset: 0x0005F387
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0006118F File Offset: 0x0005F38F
		public bool IsShipAttachmentJointPhysicsEnabled { get; private set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x00061198 File Offset: 0x0005F398
		public NavalShipsLogic NavalShipsLogicCached
		{
			get
			{
				if (this._navalShipsLogicCached == null)
				{
					this._navalShipsLogicCached = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				}
				return this._navalShipsLogicCached;
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000611B8 File Offset: 0x0005F3B8
		public void SetShipAttachmentJointPhysicsEnabled(bool enabled)
		{
			this.IsShipAttachmentJointPhysicsEnabled = enabled;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000611C1 File Offset: 0x0005F3C1
		public bool IsShipAttachmentMachineBridged()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000611EC File Offset: 0x0005F3EC
		public bool IsShipAttachmentMachineBridgeWithEnemy()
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

		// Token: 0x06000C9B RID: 3227 RVA: 0x00061270 File Offset: 0x0005F470
		public bool IsShipAttachmentMachineConnectedToEnemy()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) && this.CurrentAttachment.AttachmentSource.OwnerShip.Team != null && this.CurrentAttachment.AttachmentTarget.OwnerShip.Team != null && this.CurrentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(this.CurrentAttachment.AttachmentTarget.OwnerShip.Team);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00061314 File Offset: 0x0005F514
		public static bool DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(ShipAttachmentMachine.ShipAttachment currentAttachment)
		{
			if (currentAttachment != null && (currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && currentAttachment.AttachmentSource.OwnerShip.Team != null && currentAttachment.AttachmentTarget.OwnerShip.Team != null && currentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(currentAttachment.AttachmentTarget.OwnerShip.Team))
			{
				MissionShip ownerShip = currentAttachment.AttachmentSource.OwnerShip;
				MissionShip ownerShip2 = currentAttachment.AttachmentTarget.OwnerShip;
				Vec3 angularVelocity = ownerShip.Physics.AngularVelocity;
				Vec3 angularVelocity2 = ownerShip2.Physics.AngularVelocity;
				Vec3 origin = ownerShip.GameEntity.GetBodyWorldTransform().origin;
				Vec3 origin2 = ownerShip2.GameEntity.GetBodyWorldTransform().origin;
				Vec3 origin3 = currentAttachment.AttachmentSource.GameEntity.GetGlobalFrame().origin;
				Vec3 origin4 = currentAttachment.AttachmentTarget.GameEntity.GetGlobalFrame().origin;
				Vec3 vec = (origin3 - origin).NormalizedCopy();
				Vec3 vec2 = (origin4 - origin2).NormalizedCopy();
				Vec3 vec3 = ownerShip.Physics.LinearVelocity + Vec3.CrossProduct(vec, angularVelocity);
				Vec3 vec4 = ownerShip2.Physics.LinearVelocity + Vec3.CrossProduct(vec2, angularVelocity2) - vec3;
				float lengthSquared = (origin4 - origin3).LengthSquared;
				if (vec4.LengthSquared <= 16f && lengthSquared <= 64f)
				{
					foreach (ShipOarMachine shipOarMachine in ownerShip.LeftSideShipOarMachines)
					{
						if (MBRandom.RandomFloat > 0.6f)
						{
							Agent pilotAgent = shipOarMachine.PilotAgent;
							if (pilotAgent != null)
							{
								pilotAgent.YellAfterDelay(0.25f + MBRandom.RandomFloat);
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine2 in ownerShip.RightSideShipOarMachines)
					{
						if (MBRandom.RandomFloat > 0.6f)
						{
							Agent pilotAgent2 = shipOarMachine2.PilotAgent;
							if (pilotAgent2 != null)
							{
								pilotAgent2.YellAfterDelay(0.25f + MBRandom.RandomFloat);
							}
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00061588 File Offset: 0x0005F788
		private void YellOarAgents(int startInclusive, int endExclusive, MBReadOnlyList<ShipOarMachine> oarMachines)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				Agent pilotAgent = oarMachines[i].PilotAgent;
				if (pilotAgent != null)
				{
					pilotAgent.MakeVoice(SkinVoiceManager.VoiceType.Victory, 2);
				}
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000615C0 File Offset: 0x0005F7C0
		private void YellFormationAgents(int startInclusive, int endExclusive, MissionShip sourceShip)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				Formation formation = sourceShip.Formation;
				Agent agent = (formation != null) ? formation.GetUnitWithIndex(i) : null;
				if (agent != null && agent.IsUsingGameObject && sourceShip.GetIsAgentOnShip(agent))
				{
					agent.MakeVoice(SkinVoiceManager.VoiceType.Victory, 2);
				}
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0006160D File Offset: 0x0005F80D
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00061610 File Offset: 0x0005F810
		public override void Disable()
		{
			if (this.CurrentAttachment != null)
			{
				this.CurrentAttachment.Destroy();
				this.CurrentAttachment = null;
			}
			this.RemoveConnectionPhysicsEntities();
			base.Disable();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00061638 File Offset: 0x0005F838
		public void SetConnectionPhysicsEntitiesVisibility(bool visible)
		{
			if (this._physicsEntitiesVisibility != visible)
			{
				this.BarrierSource.SetVisibilityExcludeParents(visible);
				this.BarrierTarget.SetVisibilityExcludeParents(visible);
				this.VFoldSource.SetVisibilityExcludeParents(visible);
				this.VFoldTarget.SetVisibilityExcludeParents(visible);
				this.PlankBridgePhysicsEntity.SetVisibilityExcludeParents(visible);
				GameEntityPhysicsExtensions.SetPhysicsStateOnlyVariable(this.BarrierSource, visible, false);
				GameEntityPhysicsExtensions.SetPhysicsStateOnlyVariable(this.BarrierTarget, visible, false);
				GameEntityPhysicsExtensions.SetPhysicsStateOnlyVariable(this.VFoldSource, visible, false);
				GameEntityPhysicsExtensions.SetPhysicsStateOnlyVariable(this.VFoldTarget, visible, false);
				GameEntityPhysicsExtensions.SetPhysicsStateOnlyVariable(this.PlankBridgePhysicsEntity, visible, false);
				this._physicsEntitiesVisibility = visible;
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000616D8 File Offset: 0x0005F8D8
		private void RemoveConnectionPhysicsEntities()
		{
			this.BarrierSource.Remove(78);
			this.BarrierTarget.Remove(78);
			this.VFoldSource.Remove(78);
			this.VFoldTarget.Remove(78);
			this.PlankBridgePhysicsEntity.Remove(35);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00061728 File Offset: 0x0005F928
		private void InitializeConnectionPhysicsEntities()
		{
			PhysicsMaterial.GetFromName("wood_nonstick");
			this._defaultPhysicsQuad = new Vec3[4];
			this._defaultPhysicsQuad[0] = new Vec3(-0.5f, -0.5f, 0f, -1f);
			this._defaultPhysicsQuad[1] = new Vec3(0.5f, -0.5f, 0f, -1f);
			this._defaultPhysicsQuad[2] = new Vec3(0.5f, 0.5f, 0f, -1f);
			this._defaultPhysicsQuad[3] = new Vec3(-0.5f, 0.5f, 0f, -1f);
			this._defaultIndicesCached = new int[6];
			this._defaultIndicesCached[0] = 0;
			this._defaultIndicesCached[1] = 1;
			this._defaultIndicesCached[2] = 2;
			this._defaultIndicesCached[3] = 0;
			this._defaultIndicesCached[4] = 2;
			this._defaultIndicesCached[5] = 3;
			this.BarrierSource = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.BarrierSource.Name = "Bridge_barrier_source";
			this.BarrierTarget = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.BarrierTarget.Name = "Bridge_barrier_target";
			this.VFoldSource = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.VFoldSource.Name = "Bridge_vFold_source";
			this.VFoldTarget = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.VFoldTarget.Name = "Bridge_vFold_target";
			this.PlankBridgePhysicsEntity = GameEntity.CreateEmpty(Mission.Current.Scene, false, true, true);
			GameEntity plankBridgePhysicsEntity = this.PlankBridgePhysicsEntity;
			MatrixFrame identity = MatrixFrame.Identity;
			plankBridgePhysicsEntity.SetGlobalFrame(ref identity, true);
			this.PlankBridgePhysicsEntity.Name = "Plank Bridge Physics";
			this.PlankBridgePhysicsEntity.CreateAndAddScriptComponent("PlankBridgeSteppedAgentManager", true);
			this.SteppedAgentManager = this.PlankBridgePhysicsEntity.GetFirstScriptOfType<PlankBridgeSteppedAgentManager>();
			this.SetConnectionPhysicsEntitiesVisibility(false);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00061928 File Offset: 0x0005FB28
		public bool CheckAttachmentMachineFlags(bool editMode)
		{
			IEnumerable<WeakGameEntity> children = base.GameEntity.GetChildren();
			string[] source = new string[]
			{
				"hook",
				"pilot",
				"pile"
			};
			foreach (WeakGameEntity weakGameEntity in children)
			{
				if (!Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 131072) && source.Contains(weakGameEntity.Name) && !Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 4096))
				{
					string text = string.Format("Root Entity: {0} {1}'s child {2} must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name, weakGameEntity.Name);
					if (editMode)
					{
						MBEditor.AddEntityWarning(weakGameEntity, text);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00061A20 File Offset: 0x0005FC20
		protected override void OnRemoved(int removeReason)
		{
			this._navalShipsLogicCached = null;
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00061A2C File Offset: 0x0005FC2C
		protected override void OnInit()
		{
			base.OnInit();
			this.IsShipAttachmentJointPhysicsEnabled = true;
			this.InitializeConnectionPhysicsEntities();
			WeakGameEntity parent = base.GameEntity.Parent;
			while (this.OwnerShip == null && parent.IsValid)
			{
				this.OwnerShip = parent.GetFirstScriptOfType<MissionShip>();
				parent = parent.Parent;
			}
			if (base.GameEntity.Parent.GetScriptCountOfTypeRecursive<ShipAttachmentPointMachine>() == 1)
			{
				this.LinkedAttachmentPointMachine = base.GameEntity.Parent.GetFirstScriptOfTypeRecursive<ShipAttachmentPointMachine>();
			}
			int childCount = base.GameEntity.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				WeakGameEntity child = base.GameEntity.GetChild(i);
				if (child.Name == "hook")
				{
					this.Hook = GameEntity.CreateFromWeakEntity(child);
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					MatrixFrame globalFrame2 = child.GetGlobalFrame();
					this._initialHookLocalFrame = globalFrame.TransformToLocalNonOrthogonal(ref globalFrame2);
				}
				else if (child.Name == "focus_object")
				{
					this._focusObject = GameEntity.CreateFromWeakEntity(child);
				}
			}
			this._hookItem = Game.Current.ObjectManager.GetObject<ItemObject>("hook");
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.RopeVisual = MBExtensions.GetFirstScriptInFamilyDescending<RopePileBaked>(base.GameEntity);
			this._staticRopeVisual = base.GameEntity.GetFirstChildEntityWithTagRecursive("pile_hanged_static");
			if (this._staticRopeVisual == null)
			{
				this._staticRopeVisual = base.GameEntity.GetFirstChildEntityWithTagRecursive("pile_floor_static");
			}
			this.EnemyRangeToStopUsing = 5f;
			this.RampBarrier = GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTag("connection_barrier"));
			this.ConnectionClipPlaneEntity = GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTagRecursive("connection_point"));
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			this.LinkedAttachmentPointMachine.GameEntity.GetChildrenWithTagRecursive(list, "step_capsule");
			this._rampPhysicsList = new MBList<GameEntity>();
			foreach (WeakGameEntity weakGameEntity in list)
			{
				if (weakGameEntity.GetVisibilityExcludeParents())
				{
					this._rampPhysicsList.Add(GameEntity.CreateFromWeakEntity(weakGameEntity));
				}
			}
			this.RampVisualEntity = GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTagRecursive("bridge_source"));
			this.RampVisualEntity.SetVisibilityExcludeParents(false);
			this.IsDisabledForAttackerAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				MissionShip ownerShip = this.OwnerShip;
				return ((ownerShip != null) ? ownerShip.ShipOrder : null) != null && this.OwnerShip.ShipOrder.IsEnemyOnShip;
			}, 1f);
			this.IsDisabledForDefenderAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				MissionShip ownerShip = this.OwnerShip;
				return ((ownerShip != null) ? ownerShip.ShipOrder : null) != null && this.OwnerShip.ShipOrder.IsEnemyOnShip;
			}, 1f);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00061D0C File Offset: 0x0005FF0C
		public void CheckCurrentAttachmentAndInitializeRopeBoundingBox()
		{
			if (this.CurrentAttachment == null)
			{
				this.RopeVisual.SetRopeBoundingBoxToInitialState();
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00061D21 File Offset: 0x0005FF21
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00061D28 File Offset: 0x0005FF28
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 22 | base.GetTickRequirement();
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00061D33 File Offset: 0x0005FF33
		public void SetPreferredTargetShip(MissionShip newTarget)
		{
			this._preferredTargetShip = newTarget;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00061D3C File Offset: 0x0005FF3C
		public MissionShip GetPreferredTargetShip()
		{
			return this._preferredTargetShip;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00061D44 File Offset: 0x0005FF44
		public bool CalculateCanConnectToTargetShip(MissionShip targetShip)
		{
			if ((targetShip != null && targetShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Sinking) || (targetShip != null && targetShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Sunk))
			{
				return false;
			}
			MatrixFrame frame = this.OwnerShip.GameEntity.GetFrame();
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			Vec2 vec = frame.TransformToLocal(ref globalPosition).AsVec2.Normalized();
			frame = this.OwnerShip.GameEntity.GetFrame();
			globalPosition = targetShip.GameEntity.GlobalPosition;
			Vec2 asVec = frame.TransformToLocal(ref globalPosition).AsVec2;
			return asVec.Normalized().DotProduct(vec) >= 0.5f && asVec.LengthSquared <= 10000f;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00061E18 File Offset: 0x00060018
		public bool IsOnCorrectSide(MissionShip targetShip)
		{
			MatrixFrame frame = this.OwnerShip.GameEntity.GetFrame();
			Vec3 globalPosition = targetShip.GameEntity.GlobalPosition;
			Vec3 vec = frame.TransformToLocal(ref globalPosition);
			Vec2 asVec = vec.AsVec2;
			frame = this.OwnerShip.GameEntity.GetFrame();
			vec = base.GameEntity.GlobalPosition;
			return asVec.DotProduct(frame.TransformToLocal(ref vec).AsVec2) >= 0f;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00061EA1 File Offset: 0x000600A1
		public void SetCanConnectToFriends(bool canConnectToFriends)
		{
			this._checkedInitialConnections = false;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00061EAA File Offset: 0x000600AA
		public bool HasCheckedInitialConnections()
		{
			return this._checkedInitialConnections;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00061EB4 File Offset: 0x000600B4
		public void ConnectWithAttachmentPointMachine(ShipAttachmentPointMachine attachmentPointMachine, bool forceBridge = false, bool unbreakableBridge = false)
		{
			Agent pilotAgent = base.PilotAgent;
			Vec3 vec;
			if (pilotAgent == null)
			{
				vec = base.GameEntity.GlobalPosition;
			}
			else
			{
				MatrixFrame globalFrame = pilotAgent.AgentVisuals.GetGlobalFrame();
				MatrixFrame matrixFrame = base.PilotAgent.AgentVisuals.GetBoneEntitialFrame(base.PilotAgent.Monster.MainHandItemBoneIndex, false);
				vec = globalFrame.TransformToParent(ref matrixFrame.origin);
			}
			Vec3 vec2 = vec;
			Vec3 vec3 = vec2;
			Vec3 vec4 = vec2 - this.RopeVisual.GameEntity.GlobalPosition;
			vec4 = vec3 + vec4.NormalizedCopy() * 0.5f;
			Agent pilotAgent2 = base.PilotAgent;
			Vec3 vec5 = (pilotAgent2 != null) ? pilotAgent2.LookDirection : Vec3.Zero;
			ShipAttachmentMachine.ShipAttachment shipAttachment = new ShipAttachmentMachine.ShipAttachment(this, attachmentPointMachine, ref vec4, ref vec5, false);
			this.CurrentAttachment = shipAttachment;
			if (attachmentPointMachine != null)
			{
				attachmentPointMachine.AssignConnection(shipAttachment);
			}
			if (forceBridge)
			{
				Vec3 globalPosition = this.RopeVisual.GameEntity.GlobalPosition;
				MatrixFrame matrixFrame = attachmentPointMachine.GameEntity.GetGlobalFrame();
				vec4 = attachmentPointMachine.HookAttachLocalPosition;
				Vec3 attachmentTargetGlobalPosition = matrixFrame.TransformToParent(ref vec4);
				shipAttachment.InitializeShipAttachmentJoint(globalPosition, attachmentTargetGlobalPosition, unbreakableBridge);
				shipAttachment.CheckAndConnectBridge(true);
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00061FD0 File Offset: 0x000601D0
		public ShipAttachmentPointMachine GetBestEnemyAttachment(bool checkAttachmentAlreadyExists = false, bool checkInteractionDistance = true)
		{
			ShipAttachmentPointMachine result = null;
			float num = 0f;
			Vec3 origin = this.OwnerShip.GlobalFrame.origin;
			if (this._preferredTargetShip != null)
			{
				MatrixFrame globalFrame = this._preferredTargetShip.GlobalFrame;
				if (globalFrame.origin.DistanceSquared(origin) > 14400f || this._preferredTargetShip.IsConnectionBlocked())
				{
					return result;
				}
				using (List<ShipAttachmentPointMachine>.Enumerator enumerator = this._preferredTargetShip.AttachmentPointMachines.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ShipAttachmentPointMachine shipAttachmentPointMachine = enumerator.Current;
						if (shipAttachmentPointMachine.CurrentAttachment == null)
						{
							ShipAttachmentMachine linkedAttachmentMachine = shipAttachmentPointMachine.LinkedAttachmentMachine;
							if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
							{
								float num2 = ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine, checkInteractionDistance, false, true);
								if (num2 > num && (!checkAttachmentAlreadyExists || shipAttachmentPointMachine.CurrentAttachment == null))
								{
									num = num2;
									result = shipAttachmentPointMachine;
								}
							}
						}
					}
					return result;
				}
			}
			foreach (MissionShip missionShip in this.OwnerShip.ShipsLogic.AllShips)
			{
				if (missionShip != this.OwnerShip)
				{
					MatrixFrame globalFrame = missionShip.GlobalFrame;
					if (globalFrame.origin.DistanceSquared(origin) <= 14400f && !missionShip.IsConnectionBlocked() && !this.OwnerShip.SearchShipConnection(missionShip, false, false, false, false))
					{
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in missionShip.AttachmentPointMachines)
						{
							if (shipAttachmentPointMachine2.CurrentAttachment == null)
							{
								ShipAttachmentMachine linkedAttachmentMachine2 = shipAttachmentPointMachine2.LinkedAttachmentMachine;
								if (((linkedAttachmentMachine2 != null) ? linkedAttachmentMachine2.CurrentAttachment : null) == null && ((base.PilotAgent != null && !base.PilotAgent.IsAIControlled) || missionShip == this._preferredTargetShip || (this._preferredTargetShip == null && missionShip.BattleSide != this.OwnerShip.BattleSide) || (this._preferredTargetShip != null && this._preferredTargetShip.ShipIslandCombinedID == missionShip.ShipIslandCombinedID)))
								{
									float num3 = ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine2, true, false, true);
									if (num3 > num && (!checkAttachmentAlreadyExists || shipAttachmentPointMachine2.CurrentAttachment == null))
									{
										num = num3;
										result = shipAttachmentPointMachine2;
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0006226C File Offset: 0x0006046C
		public override void OnDeploymentFinished()
		{
			base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
			base.PilotStandingPoint.AddComponent(new RemoveExtraWeaponOnStopUsageComponent());
			base.PilotStandingPoint.LockUserFrames = false;
			base.PilotStandingPoint.LockUserPositions = true;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000622AC File Offset: 0x000604AC
		protected override void OnTickParallel(float dt)
		{
			if (Mission.Current == null)
			{
				return;
			}
			if (this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				this.CurrentAttachment.OnParallelTick(dt);
			}
			if (this.CurrentAttachment == null && base.PilotAgent == null)
			{
				RopePileBaked ropeVisual = this.RopeVisual;
				Vec3 globalPosition = this.RopeVisual.GameEntity.GlobalPosition;
				Vec3 globalPosition2 = this.RopeVisual.GameEntity.GlobalPosition;
				ropeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinearWithoutBoundingBoxUpdate(globalPosition, globalPosition2);
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0006232C File Offset: 0x0006052C
		protected override void OnTick(float dt)
		{
			if (Mission.Current == null)
			{
				return;
			}
			if (!Mission.Current.MissionEnded)
			{
				bool flag;
				if (this.OwnerShip.FireHitPoints > 0f)
				{
					ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
					flag = (((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) != null || (base.PilotAgent == null && this.CurrentAttachment != null && (this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.OwnerShip.IsDisconnectionBlocked())));
				}
				else
				{
					flag = false;
				}
				bool flag2 = flag;
				base.PilotStandingPoint.SetIsDeactivatedSynched(flag2);
				base.PilotStandingPoint.AutoSheathWeapons = (this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected);
				if (this._focusObject.GetVisibilityExcludeParents() == flag2)
				{
					this._focusObject.SetVisibilityExcludeParents(!flag2);
				}
			}
			if (base.PilotAgent != null)
			{
				if (this.OwnerShip.FireHitPoints <= 0f)
				{
					Vec3 f = base.PilotStandingPoint.GetUserFrameForAgent(base.PilotAgent).Rotation.f;
					f.Normalize();
					if (base.PilotAgent.GetCurrentAction(0) != ActionIndexCache.act_escape_jump)
					{
						MatrixFrame matrixFrame = base.PilotAgent.Frame;
						if (Vec3.DotProduct(matrixFrame.rotation.f.NormalizedCopy(), f) > 0.95f)
						{
							Agent pilotAgent = base.PilotAgent;
							base.PilotAgent.StopUsingGameObject(true, 1);
							Vec3 vec = pilotAgent.Position + f * 10f;
							pilotAgent.GetComponent<AgentNavalComponent>().SetupAgentToJumpOffABurningShip();
							pilotAgent.SetActionChannel(0, ref ActionIndexCache.act_escape_jump, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							Vec2 asVec = vec.AsVec2;
							pilotAgent.SetTargetPositionAndDirection(ref asVec, ref f);
							pilotAgent.ClearTargetFrame();
						}
					}
				}
				else if (this.CurrentAttachment == null)
				{
					base.PilotAgent.AgentVisuals.SetAttachedPositionForMeshAfterAnimationPostIntegrate(this.RopeVisual.GameEntity, base.PilotAgent.Monster.MainHandItemBoneIndex);
					if (base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_usage_hook_ready, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						this.RopeVisual.GameEntity.SetVisibilityExcludeParents(true);
						this.Hook.SetVisibilityExcludeParents(false);
						this._staticRopeVisual.SetVisibilityExcludeParents(false);
						if (base.PilotAgent.WieldedWeapon.Item != this._hookItem)
						{
							string text = "event:/mission/movement/vessel/hook_grab";
							Vec3 position = base.PilotAgent.Position;
							SoundManager.StartOneShotEvent(text, ref position);
							MissionWeapon missionWeapon;
							missionWeapon..ctor(this._hookItem, null, null);
							base.PilotAgent.EquipWeaponToExtraSlotAndWield(ref missionWeapon);
						}
						if (base.PilotAgent.IsAIControlled)
						{
							if (this.GetBestEnemyAttachment(false, true) != null && !base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_usage_hook_release, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
							{
								base.PilotAgent.StopUsingGameObject(true, 1);
							}
						}
						else if (base.PilotAgent.Mission.InputManager.IsGameKeyReleased(9) && Vec3.DotProduct(base.GameEntity.GetGlobalFrame().rotation.f, base.PilotAgent.LookRotation.f) >= 0f && !base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_usage_hook_release, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							base.PilotAgent.StopUsingGameObject(true, 1);
						}
						this._checkedInitialConnections = true;
					}
					else if (base.PilotAgent.GetCurrentAction(1) == ActionIndexCache.act_usage_hook_release)
					{
						if (base.PilotAgent.IsAIControlled)
						{
							ShipAttachmentPointMachine bestEnemyAttachment = this.GetBestEnemyAttachment(false, true);
							if (bestEnemyAttachment == null)
							{
								if (!base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_none, false, 12L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) || !base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_usage_hook_ready, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
								{
									base.PilotAgent.StopUsingGameObject(true, 1);
								}
							}
							else if (base.PilotAgent.GetCurrentActionProgress(1) > MBAnimation.GetAnimationParameter1("usage_hook_release"))
							{
								this.ConnectWithAttachmentPointMachine(bestEnemyAttachment, false, false);
								base.PilotAgent.RemoveEquippedWeapon(4);
								this.Hook.SetVisibilityExcludeParents(true);
							}
						}
						else if (base.PilotAgent.GetCurrentActionProgress(1) > MBAnimation.GetAnimationParameter1("usage_hook_release"))
						{
							this.ConnectWithAttachmentPointMachine(null, false, false);
							base.PilotAgent.RemoveEquippedWeapon(4);
							this.Hook.SetVisibilityExcludeParents(true);
						}
					}
					else if (!base.PilotAgent.IsInBeingStruckAction)
					{
						base.PilotAgent.StopUsingGameObject(true, 1);
					}
				}
				else if (base.PilotAgent.GetCurrentAction(1) == ActionIndexCache.act_usage_hook_release)
				{
					if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
					{
						base.PilotAgent.StopUsingGameObject(true, 1);
					}
				}
				else if (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					if (base.PilotAgent.SetActionChannel(1, ref ActionIndexCache.act_ship_connection_break, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
						{
							this.DisconnectAttachment();
							base.PilotAgent.StopUsingGameObject(true, 1);
						}
					}
					else
					{
						base.PilotAgent.StopUsingGameObject(true, 1);
					}
				}
			}
			else if (this.CurrentAttachment == null)
			{
				this.RopeVisual.GameEntity.SetVisibilityExcludeParents(false);
				this.Hook.SetVisibilityExcludeParents(true);
				this._staticRopeVisual.SetVisibilityExcludeParents(true);
			}
			if (this.CurrentAttachment != null)
			{
				bool flag3 = this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected;
				this.CurrentAttachment.OnTick(dt);
				if (!flag3 && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.CurrentAttachment.AttachmentSource.OwnerShip.OnShipConnected(this.CurrentAttachment);
					this.CurrentAttachment.AttachmentTarget.OwnerShip.OnShipConnected(this.CurrentAttachment);
				}
				if (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
				{
					this.CurrentAttachment.Destroy();
					this.CheckCurrentAttachmentAndInitializeRopeBoundingBox();
				}
			}
			if (this.Hook != null)
			{
				bool visibilityExcludeParents = this.Hook.GetVisibilityExcludeParents();
				if (visibilityExcludeParents)
				{
					if (this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading))
					{
						GameEntity hook = this.Hook;
						MatrixFrame matrixFrame = this.CurrentAttachment.HookGlobalFrame;
						hook.SetGlobalFrame(ref matrixFrame, true);
					}
					else
					{
						MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame();
						MatrixFrame matrixFrame2 = matrixFrame.TransformToParent(ref this._initialHookLocalFrame);
						if (!visibilityExcludeParents)
						{
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_grab_cancel", ref matrixFrame2.origin);
						}
						this.Hook.SetGlobalFrame(ref matrixFrame2, true);
					}
				}
			}
			if (Extensions.HasAllFlags<BodyFlags>(base.GameEntity.BodyFlag, 1073741824))
			{
				float num = base.GameEntity.GetGlobalFrame().origin.z + this.SinkingReferenceOffset;
				Scene scene = base.Scene;
				MatrixFrame matrixFrame = base.GameEntity.GetFrame();
				if (num < scene.GetWaterLevelAtPosition(matrixFrame.origin.AsVec2, true, false))
				{
					this.Disable();
				}
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00062B0C File Offset: 0x00060D0C
		public void DisconnectAttachment()
		{
			this.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
			this.CurrentAttachment.AttachmentSource.OwnerShip.OnShipDisconnected(this.CurrentAttachment);
			this.CurrentAttachment.AttachmentTarget.OwnerShip.OnShipDisconnected(this.CurrentAttachment);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00062B5C File Offset: 0x00060D5C
		private static bool CheckIntersectionsBetweenConnectionsAux(Vec2 attachmentMachineSourcePosition, Vec2 attachmentMachineTargetPosition, ShipAttachmentMachine.ShipAttachment testAttachment)
		{
			return MBMath.CheckLineSegmentToLineSegmentIntersection(attachmentMachineSourcePosition, attachmentMachineTargetPosition, testAttachment.AttachmentSource.GameEntity.GlobalPosition.AsVec2, testAttachment.AttachmentTarget.GameEntity.GlobalPosition.AsVec2);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00062BA8 File Offset: 0x00060DA8
		private static bool CheckIntersectionsBetweenConnectionsWithState(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state)
		{
			Vec2 asVec = attachmentMachine.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentPointMachine.GameEntity.GlobalPosition.AsVec2;
			MissionShip ownerShip = attachmentMachine.OwnerShip;
			MissionShip ownerShip2 = attachmentPointMachine.OwnerShip;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine != attachmentMachine && shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == state && shipAttachmentMachine.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ownerShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && shipAttachmentPointMachine.CurrentAttachment.State == state && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in ownerShip2.AttachmentMachines)
			{
				if (shipAttachmentMachine2.CurrentAttachment != null && shipAttachmentMachine2.CurrentAttachment.State == state && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip2.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine2 != attachmentPointMachine && shipAttachmentPointMachine2.CurrentAttachment != null && shipAttachmentPointMachine2.CurrentAttachment.State == state && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00062DD4 File Offset: 0x00060FD4
		private static bool CheckAttachmentsFacingEachOther(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			MatrixFrame globalFrame = attachmentMachine.GameEntity.GetGlobalFrame();
			MatrixFrame globalFrame2 = attachmentPointMachine.GameEntity.GetGlobalFrame();
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			Vec2 asVec2 = globalFrame2.rotation.f.AsVec2;
			Vec2 vec = globalFrame2.origin.AsVec2 - globalFrame.origin.AsVec2;
			return Vec2.DotProduct(asVec, asVec2) < 0f && Vec2.DotProduct(vec, asVec2) < 0f;
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00062E60 File Offset: 0x00061060
		private static bool CheckIntersectionsBetweenConnections(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			Vec2 asVec = attachmentMachine.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentPointMachine.GameEntity.GlobalPosition.AsVec2;
			MissionShip ownerShip = attachmentMachine.OwnerShip;
			MissionShip ownerShip2 = attachmentPointMachine.OwnerShip;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine != attachmentMachine && shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ownerShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in ownerShip2.AttachmentMachines)
			{
				if (shipAttachmentMachine2.CurrentAttachment != null && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip2.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine2 != attachmentPointMachine && shipAttachmentPointMachine2.CurrentAttachment != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00063050 File Offset: 0x00061250
		public static bool IsShipNearAttachmentMachines(MissionShip ship, MatrixFrame shipFrame, Vec2 sourceGlobalPos, Vec2 targetGlobalPos)
		{
			float radius = ship.Physics.PhysicsBoundingBoxWithoutChildren.radius;
			Vec3 center = ship.Physics.PhysicsBoundingBoxWithoutChildren.center;
			Vec2 asVec = shipFrame.TransformToParent(ref center).AsVec2;
			Vec2 vec = (sourceGlobalPos + targetGlobalPos) * 0.5f;
			float num = vec.Distance(sourceGlobalPos) + radius;
			return asVec.DistanceSquared(vec) <= num * num;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000630C4 File Offset: 0x000612C4
		public static bool IsShipBetweenAttachments(ShipAttachmentMachine attachmentMachineSource, ShipAttachmentPointMachine attachmentMachineTarget)
		{
			Vec2 asVec = attachmentMachineSource.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentMachineTarget.GameEntity.GlobalPosition.AsVec2;
			foreach (MissionShip missionShip in attachmentMachineSource.NavalShipsLogicCached.AllShips)
			{
				if (missionShip != attachmentMachineSource.OwnerShip && missionShip != attachmentMachineTarget.OwnerShip)
				{
					MatrixFrame globalFrame = missionShip.GameEntity.GetGlobalFrame();
					Vec2[] physicsBoundingBoxPointsOfShip = missionShip.CalculateBoundingXYGlobalPlaneFromLocal(globalFrame);
					if (ShipAttachmentMachine.EarlyCrossCheckForShipIntersectingAttachmentMachine(physicsBoundingBoxPointsOfShip, asVec, asVec2) && ShipAttachmentMachine.IsShipNearAttachmentMachines(missionShip, globalFrame, asVec, asVec2) && ShipAttachmentMachine.IsLineSegmentIntersectingShipBoundingXYPlane(physicsBoundingBoxPointsOfShip, asVec, asVec2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000631A4 File Offset: 0x000613A4
		private static bool EarlyCrossCheckForShipIntersectingAttachmentMachine(Vec2[] physicsBoundingBoxPointsOfShip, Vec2 attachmentSourceGlobalPosition, Vec2 attachmentTargetGlobalPosition)
		{
			Vec2 vec = attachmentSourceGlobalPosition - attachmentTargetGlobalPosition;
			float num = Vec2.CCW(physicsBoundingBoxPointsOfShip[0] - attachmentTargetGlobalPosition, vec);
			for (int i = 1; i < physicsBoundingBoxPointsOfShip.Length; i++)
			{
				float num2 = Vec2.CCW(physicsBoundingBoxPointsOfShip[i] - attachmentTargetGlobalPosition, vec);
				if (num * num2 <= 0f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000631FC File Offset: 0x000613FC
		public static bool IsLineSegmentIntersectingShipBoundingXYPlane(Vec2[] physicsBoundingBoxPointsOfShip, Vec2 attachment0Position, Vec2 attachment1Position)
		{
			return MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[0], physicsBoundingBoxPointsOfShip[1], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[1], physicsBoundingBoxPointsOfShip[2], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[2], physicsBoundingBoxPointsOfShip[3], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[3], physicsBoundingBoxPointsOfShip[0], attachment0Position, attachment1Position) || (MBMath.CheckPointInsidePolygon(ref physicsBoundingBoxPointsOfShip[0], ref physicsBoundingBoxPointsOfShip[1], ref physicsBoundingBoxPointsOfShip[2], ref physicsBoundingBoxPointsOfShip[3], ref attachment0Position) || MBMath.CheckPointInsidePolygon(ref physicsBoundingBoxPointsOfShip[0], ref physicsBoundingBoxPointsOfShip[1], ref physicsBoundingBoxPointsOfShip[2], ref physicsBoundingBoxPointsOfShip[3], ref attachment1Position));
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000632BC File Offset: 0x000614BC
		public static float ComputePotentialAttachmentValue(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, bool checkInteractionDistance, bool checkConnectionBlock, bool allowWiderAngleBetweenConnections)
		{
			if (!checkConnectionBlock || !attachmentSource.OwnerShip.IsConnectionBlocked())
			{
				MatrixFrame globalFrame = attachmentSource.GameEntity.GetGlobalFrame();
				Vec3 vec = globalFrame.rotation.f.NormalizedCopy();
				MatrixFrame globalFrame2 = attachmentTarget.GameEntity.GetGlobalFrame();
				Vec3 vec2 = globalFrame2.origin - globalFrame.origin;
				float num = vec2.Normalize();
				if (!checkInteractionDistance || num <= 40f)
				{
					float num2 = Vec3.DotProduct(vec2, vec);
					if (num2 > (allowWiderAngleBetweenConnections ? 0.1736f : 0.4226f))
					{
						if (ShipAttachmentMachine.IsShipBetweenAttachments(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						if (ShipAttachmentMachine.CheckIntersectionsBetweenConnections(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						if (!ShipAttachmentMachine.CheckAttachmentsFacingEachOther(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						Vec3 vec3 = globalFrame2.rotation.f.NormalizedCopy();
						float num3 = Vec3.DotProduct(-vec2, vec3);
						if (num3 > 0.1736f)
						{
							return 10000f * num2 * num3 / num;
						}
					}
				}
			}
			return -1f;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000633C1 File Offset: 0x000615C1
		protected override void OnFixedTick(float fixedDt)
		{
			if (this.CurrentAttachment != null)
			{
				this.CurrentAttachment.OnFixedTick(fixedDt);
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x000633D8 File Offset: 0x000615D8
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject;
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
				if (((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) == null || this.LinkedAttachmentPointMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
					goto IL_57;
				}
			}
			textObject = new TextObject("{=PUbT3s7W}{KEY} Cut Loose", null);
			IL_57:
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00063460 File Offset: 0x00061660
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
				if (((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) == null || this.LinkedAttachmentPointMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return new TextObject("{=7zCPG8TR}Hook", null);
				}
			}
			return new TextObject("{=kCMGJl1W}Bridge", null);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x000634C1 File Offset: 0x000616C1
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipAttachmentMachineAI(this);
		}

		// Token: 0x040007BB RID: 1979
		public const float AgentOarLeaveAttachmentLengthSquared = 64f;

		// Token: 0x040007BC RID: 1980
		public const float AgentOarLeaveRelativeSpeedThreshold = 4f;

		// Token: 0x040007BD RID: 1981
		public const float BridgeConnectionLengthSquared = 20.25f;

		// Token: 0x040007BE RID: 1982
		public const float MaximumRopeLength = 40f;

		// Token: 0x040007BF RID: 1983
		public const float MinimumBridgeDistanceToKeep = 2.2f;

		// Token: 0x040007C0 RID: 1984
		public const float BridgeDistanceToKeepFactor = 0.8f;

		// Token: 0x040007C1 RID: 1985
		public const float BridgeDistanceToKeepFromAttachmentOrientationFactor = 7f;

		// Token: 0x040007C2 RID: 1986
		public const float MaximumRopesPullingDuration = 30f;

		// Token: 0x040007C3 RID: 1987
		public const float BridgeConnectionRelativeSpeedThreshold = 2f;

		// Token: 0x040007C4 RID: 1988
		public const float RopesPullingFrequency = 1f;

		// Token: 0x040007C5 RID: 1989
		public const float RopesPullingRelaxSpeed = 0.05f;

		// Token: 0x040007C6 RID: 1990
		public const float RopesPullingRelaxThresholdRatio = 0.75f;

		// Token: 0x040007C7 RID: 1991
		public const float RopesPullingPullSpeed = 0.65f;

		// Token: 0x040007C8 RID: 1992
		public const float RopesPullingPullAcceleration = 0.25f;

		// Token: 0x040007C9 RID: 1993
		public const float RopesPullingWaveAmp = 0.6f;

		// Token: 0x040007CA RID: 1994
		public const float StiffnessRampTime = 5f;

		// Token: 0x040007CB RID: 1995
		public const float MaxDistanceError = 10f;

		// Token: 0x040007CC RID: 1996
		public const float MaxDistanceErrorBridge = 5f;

		// Token: 0x040007CD RID: 1997
		public const float MaxXYError = 2.75f;

		// Token: 0x040007CE RID: 1998
		public const float MaxAlignmentError = 0.95f;

		// Token: 0x040007CF RID: 1999
		public const float MaxAccumulatedAlignmentError = 20f;

		// Token: 0x040007D0 RID: 2000
		public const float InteractionDistance = 40f;

		// Token: 0x040007D1 RID: 2001
		public const float FatigueRate = 4f;

		// Token: 0x040007D2 RID: 2002
		public const float RopeBeta = 0.1f;

		// Token: 0x040007D3 RID: 2003
		public const float StretchLimit = 2f;

		// Token: 0x040007D4 RID: 2004
		public const float Damping = 0.1f;

		// Token: 0x040007D5 RID: 2005
		public const float RopeMaxAccelerationLowTension = 1.2f;

		// Token: 0x040007D6 RID: 2006
		public const float RopeMaxAccelerationHighTension = 5f;

		// Token: 0x040007D7 RID: 2007
		public const float BridgeDirectionDampingRatio = 0.3f;

		// Token: 0x040007D8 RID: 2008
		public const float BridgeDirectionTargetPeriod = 2f;

		// Token: 0x040007D9 RID: 2009
		public const float BridgeDirectionMaxAcceleration = 1.5f;

		// Token: 0x040007DA RID: 2010
		public const float AlignmentDampingRatio = 0.3f;

		// Token: 0x040007DB RID: 2011
		private const bool CanConnectToFriends = false;

		// Token: 0x040007DC RID: 2012
		public const float AlignmentTargetPeriod = 4f;

		// Token: 0x040007DD RID: 2013
		public const float AlignmentMaxAcceleration = 2f;

		// Token: 0x040007DE RID: 2014
		public const float XYDampingRatio = 0.5f;

		// Token: 0x040007DF RID: 2015
		public const float XYTargetPeriod = 3f;

		// Token: 0x040007E0 RID: 2016
		public const float XYMaxAcceleration = 2.5f;

		// Token: 0x040007E1 RID: 2017
		public const float MaxInclineAngle = 1.134464f;

		// Token: 0x040007E2 RID: 2018
		private const string HookItemID = "hook";

		// Token: 0x040007E3 RID: 2019
		private const string HookGrabSoundEvent = "event:/mission/movement/vessel/hook_grab";

		// Token: 0x040007E4 RID: 2020
		private const string HookGrabCancelSoundEvent = "event:/mission/movement/vessel/hook_grab_cancel";

		// Token: 0x040007E5 RID: 2021
		public const string ConnectionClipPointTag = "connection_point";

		// Token: 0x040007E6 RID: 2022
		public const string RampBarrierTag = "connection_barrier";

		// Token: 0x040007E7 RID: 2023
		public const string RampCapsulePhysicsTag = "step_capsule";

		// Token: 0x040007E8 RID: 2024
		public const string RampSourceVisualTag = "bridge_source";

		// Token: 0x040007E9 RID: 2025
		public const string RampTargetVisualTag = "bridge_target";

		// Token: 0x040007EA RID: 2026
		public const string PileHangedStaticVisualTag = "pile_hanged_static";

		// Token: 0x040007EB RID: 2027
		public const string PileFloorStaticVisualTag = "pile_floor_static";

		// Token: 0x040007EC RID: 2028
		[EditableScriptComponentVariable(true, "")]
		public int RelatedShipNavmeshOffset;

		// Token: 0x040007EE RID: 2030
		private MissionShip _preferredTargetShip;

		// Token: 0x040007EF RID: 2031
		private bool _checkedInitialConnections;

		// Token: 0x040007F2 RID: 2034
		private WeakGameEntity _staticRopeVisual;

		// Token: 0x040007F3 RID: 2035
		private ItemObject _hookItem;

		// Token: 0x040007F4 RID: 2036
		private GameEntity _focusObject;

		// Token: 0x040007F8 RID: 2040
		private MatrixFrame _initialHookLocalFrame;

		// Token: 0x040007F9 RID: 2041
		private MBList<GameEntity> _rampPhysicsList;

		// Token: 0x040007FC RID: 2044
		private bool _physicsEntitiesVisibility;

		// Token: 0x04000804 RID: 2052
		private Vec3[] _defaultPhysicsQuad;

		// Token: 0x04000805 RID: 2053
		private int[] _defaultIndicesCached;

		// Token: 0x04000806 RID: 2054
		private NavalShipsLogic _navalShipsLogicCached;

		// Token: 0x0200020D RID: 525
		public class ShipBridgeNavmeshHolder : MissionObject
		{
			// Token: 0x170003B8 RID: 952
			// (get) Token: 0x060018C0 RID: 6336 RVA: 0x000A1A27 File Offset: 0x0009FC27
			// (set) Token: 0x060018C1 RID: 6337 RVA: 0x000A1A2F File Offset: 0x0009FC2F
			public int BridgeNavmeshId { get; private set; }

			// Token: 0x060018C2 RID: 6338 RVA: 0x000A1A38 File Offset: 0x0009FC38
			public int GetFace1GroupIndex()
			{
				return this._face1PathFaceRecord.FaceGroupIndex;
			}

			// Token: 0x060018C3 RID: 6339 RVA: 0x000A1A45 File Offset: 0x0009FC45
			public int GetFace2GroupIndex()
			{
				return this._face2PathFaceRecord.FaceGroupIndex;
			}

			// Token: 0x060018C4 RID: 6340 RVA: 0x000A1A54 File Offset: 0x0009FC54
			public void Initialize(int bridgeNavmeshId, ShipAttachmentMachine attachmentSource)
			{
				this._face1PathFaceRecord = PathFaceRecord.NullFaceRecord;
				this._face2PathFaceRecord = PathFaceRecord.NullFaceRecord;
				this.BridgeNavmeshId = bridgeNavmeshId;
				this._currentAttachment = attachmentSource.CurrentAttachment;
				base.GameEntity.Scene.ImportNavigationMeshPrefab("ship_connection_plank_navmesh_1", this.BridgeNavmeshId);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 1, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 2, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 3, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 4, false, false, false, false, true);
				base.GameEntity.SetUpdateValidtyOnFrameChangedOfFacesWithId(this.BridgeNavmeshId + 1, true);
				base.GameEntity.SetUpdateValidtyOnFrameChangedOfFacesWithId(this.BridgeNavmeshId + 2, true);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this.BridgeNavmeshId + 3, false);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this.BridgeNavmeshId + 4, false);
				this._customVertexIndices = new int[6];
				this._bridgeCustomVertexPositionsArray = new Vec3[6];
				this._attachedFaceCount = base.GameEntity.GetAttachedNavmeshFaceCount();
				PathFaceRecord[] array = new PathFaceRecord[this._attachedFaceCount];
				base.GameEntity.GetAttachedNavmeshFaceRecords(array);
				foreach (PathFaceRecord pathFaceRecord in array)
				{
					if (pathFaceRecord.FaceGroupIndex == this.BridgeNavmeshId + 1)
					{
						this._face1PathFaceRecord = pathFaceRecord;
					}
					else if (pathFaceRecord.FaceGroupIndex == this.BridgeNavmeshId + 2)
					{
						this._face2PathFaceRecord = pathFaceRecord;
					}
				}
				int[] array3 = new int[4];
				int[] array4 = new int[4];
				base.GameEntity.GetAttachedNavmeshFaceVertexIndices(ref this._face1PathFaceRecord, array3);
				base.GameEntity.GetAttachedNavmeshFaceVertexIndices(ref this._face2PathFaceRecord, array4);
				int num = -1;
				int num2 = -1;
				int num3 = -1;
				int num4 = -1;
				for (int j = 0; j < 4; j++)
				{
					int k = 0;
					while (k < 4)
					{
						if (array3[j] == array4[k])
						{
							if (num == -1 && num3 == -1)
							{
								num = j;
								num3 = k;
								break;
							}
							num2 = j;
							num4 = k;
							break;
						}
						else
						{
							k++;
						}
					}
				}
				int num5 = (num + 1) % 4;
				int num6 = (num + 2) % 4;
				int num7 = (num4 + 1) % 4;
				int num8 = (num4 + 2) % 4;
				this.SetCustomNavmeshVertexIndices(array4[num7], array3[num2], array3[num6], array4[num8], array3[num], array3[num5]);
				this._currentAttachment.AttachmentSource.SteppedAgentManager.SetNavmeshHolder(this);
			}

			// Token: 0x060018C5 RID: 6341 RVA: 0x000A1D10 File Offset: 0x0009FF10
			public void SetCustomNavmeshVertexIndices(int v1, int v2, int v3, int v4, int v5, int v6)
			{
				this._customVertexIndices[0] = v1;
				this._customVertexIndices[1] = v2;
				this._customVertexIndices[2] = v3;
				this._customVertexIndices[3] = v4;
				this._customVertexIndices[4] = v5;
				this._customVertexIndices[5] = v6;
				base.GameEntity.SetCustomVertexPositionEnabled(true);
			}

			// Token: 0x060018C6 RID: 6342 RVA: 0x000A1D68 File Offset: 0x0009FF68
			public void SetShipBridgeStartEndPositions(Vec3 startLeftPosition, Vec3 startRightPosition, Vec3 endLeftPosition, Vec3 endRightPosition)
			{
				this._startLeftPosition = startLeftPosition;
				this._startRightPosition = startRightPosition;
				this._endLeftPosition = endLeftPosition;
				this._endRightPosition = endRightPosition;
				this._rightVector = this._endRightPosition - this._startRightPosition;
				this._leftVector = this._endLeftPosition - this._startLeftPosition;
			}

			// Token: 0x060018C7 RID: 6343 RVA: 0x000A1DC0 File Offset: 0x0009FFC0
			protected override void OnDynamicNavmeshVertexUpdate()
			{
				float num = 0.25f;
				for (int i = 1; i < 4; i++)
				{
					Vec3 vec = this._startRightPosition + this._rightVector * num;
					Vec3 vec2 = this._startLeftPosition + this._leftVector * num;
					Vec3 vec3 = (vec + vec2) * 0.5f;
					Vec3 vec4 = (vec2 - vec) * 0.5f;
					this._bridgeCustomVertexPositionsArray[i - 1] = vec3 - vec4 * 0.8f;
					this._bridgeCustomVertexPositionsArray[i + 2] = vec3 + vec4 * 0.8f;
					num += 0.25f;
				}
				base.GameEntity.SetPositionsForAttachedNavmeshVertices(this._customVertexIndices, 6, this._bridgeCustomVertexPositionsArray);
			}

			// Token: 0x04000E48 RID: 3656
			private const float StepWidth = 0.8f;

			// Token: 0x04000E4A RID: 3658
			private Vec3 _startLeftPosition;

			// Token: 0x04000E4B RID: 3659
			private Vec3 _startRightPosition;

			// Token: 0x04000E4C RID: 3660
			private Vec3 _endLeftPosition;

			// Token: 0x04000E4D RID: 3661
			private Vec3 _endRightPosition;

			// Token: 0x04000E4E RID: 3662
			private int[] _customVertexIndices;

			// Token: 0x04000E4F RID: 3663
			private Vec3[] _bridgeCustomVertexPositionsArray;

			// Token: 0x04000E50 RID: 3664
			private PathFaceRecord _face1PathFaceRecord;

			// Token: 0x04000E51 RID: 3665
			private PathFaceRecord _face2PathFaceRecord;

			// Token: 0x04000E52 RID: 3666
			private Vec3 _rightVector;

			// Token: 0x04000E53 RID: 3667
			private Vec3 _leftVector;

			// Token: 0x04000E54 RID: 3668
			private int _attachedFaceCount;

			// Token: 0x04000E55 RID: 3669
			private ShipAttachmentMachine.ShipAttachment _currentAttachment;
		}

		// Token: 0x0200020E RID: 526
		public class ShipBridge : MissionObject
		{
		}

		// Token: 0x0200020F RID: 527
		public class ShipAttachmentJoint
		{
			// Token: 0x170003B9 RID: 953
			// (get) Token: 0x060018CA RID: 6346 RVA: 0x000A1EB1 File Offset: 0x000A00B1
			// (set) Token: 0x060018CB RID: 6347 RVA: 0x000A1EB9 File Offset: 0x000A00B9
			public float AccumulatedDistanceError { get; private set; }

			// Token: 0x170003BA RID: 954
			// (get) Token: 0x060018CC RID: 6348 RVA: 0x000A1EC2 File Offset: 0x000A00C2
			// (set) Token: 0x060018CD RID: 6349 RVA: 0x000A1ECA File Offset: 0x000A00CA
			public float AccumulatedXYError { get; private set; }

			// Token: 0x170003BB RID: 955
			// (get) Token: 0x060018CE RID: 6350 RVA: 0x000A1ED3 File Offset: 0x000A00D3
			// (set) Token: 0x060018CF RID: 6351 RVA: 0x000A1EDB File Offset: 0x000A00DB
			public float AccumulatedAlignmentError { get; private set; }

			// Token: 0x170003BC RID: 956
			// (get) Token: 0x060018D0 RID: 6352 RVA: 0x000A1EE4 File Offset: 0x000A00E4
			// (set) Token: 0x060018D1 RID: 6353 RVA: 0x000A1EEC File Offset: 0x000A00EC
			public float CurrentXYError { get; private set; }

			// Token: 0x170003BD RID: 957
			// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000A1EF5 File Offset: 0x000A00F5
			// (set) Token: 0x060018D3 RID: 6355 RVA: 0x000A1EFD File Offset: 0x000A00FD
			public float CurrentAlignmentError { get; private set; }

			// Token: 0x170003BE RID: 958
			// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000A1F06 File Offset: 0x000A0106
			// (set) Token: 0x060018D5 RID: 6357 RVA: 0x000A1F0E File Offset: 0x000A010E
			public bool IsBroken { get; private set; }

			// Token: 0x170003BF RID: 959
			// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000A1F17 File Offset: 0x000A0117
			// (set) Token: 0x060018D7 RID: 6359 RVA: 0x000A1F1F File Offset: 0x000A011F
			public float CurrentDistanceError { get; private set; }

			// Token: 0x060018D8 RID: 6360 RVA: 0x000A1F28 File Offset: 0x000A0128
			public ShipAttachmentJoint(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, bool unbreakableJoint = false)
			{
				this._shipSource = GameEntity.CreateFromWeakEntity(attachmentSource.GameEntity.Root);
				this._shipTarget = GameEntity.CreateFromWeakEntity(attachmentTarget.GameEntity.Root);
				this._attachmentEntitySource = attachmentSource;
				this._attachmentEntityTarget = attachmentTarget;
				this._shipSourceScript = this._shipSource.GetFirstScriptOfType<MissionShip>();
				this._shipTargetScript = this._shipTarget.GetFirstScriptOfType<MissionShip>();
				this._unbreakableJoint = unbreakableJoint;
				this.InitializeJointParameters();
				this.UpdateRopeMinLength(false);
				this._currentPullSpeed = 0f;
				this._prevDistanceLambda = 0f;
				this._ropesPullDt = 0f;
				this._ropeStressSoundEvent = SoundEvent.CreateEvent(this.RopeStressSoundEventId, Mission.Current.Scene);
				this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			}

			// Token: 0x060018D9 RID: 6361 RVA: 0x000A2010 File Offset: 0x000A0210
			public void OnBreak()
			{
				if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
				{
					if (Agent.Main != null && Agent.Main.IsActive())
					{
						if (this._attachmentEntitySource.OwnerShip.GetIsAgentOnShip(Agent.Main))
						{
							string text = "event:/mission/movement/vessel/rope_snap";
							MatrixFrame globalFrameImpreciseForFixedTick = this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick();
							SoundManager.StartOneShotEvent(text, ref globalFrameImpreciseForFixedTick.origin, "isPlayer", 1f);
						}
						else if (this._attachmentEntitySource.OwnerShip.GetIsAgentOnShip(Agent.Main))
						{
							string text2 = "event:/mission/movement/vessel/rope_snap";
							MatrixFrame globalFrameImpreciseForFixedTick = this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick();
							SoundManager.StartOneShotEvent(text2, ref globalFrameImpreciseForFixedTick.origin, "isPlayer", 1f);
						}
					}
					else
					{
						Vec3 vec = (this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin + this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin) * 0.5f;
						SoundManager.StartOneShotEvent("event:/mission/movement/vessel/rope_snap", ref vec, "isPlayer", 0f);
					}
					if (this._ropeStressSoundEvent != null)
					{
						this._ropeStressSoundEvent.Stop();
						this._ropeStressSoundEvent = null;
					}
				}
				this._navalShipsLogic.OnShipAttachmentLost(this._attachmentEntitySource.OwnerShip, this._attachmentEntityTarget.OwnerShip);
			}

			// Token: 0x060018DA RID: 6362 RVA: 0x000A216C File Offset: 0x000A036C
			public void OnFixedTick(float fixedDt, ShipAttachmentMachine.ShipAttachment currentAttachment, ref float currentRopeLength)
			{
				if (this._attachmentEntitySource.IsShipAttachmentJointPhysicsEnabled)
				{
					this.StabilizeShipUps(15f);
					this.AlignShips();
					this.Update(fixedDt, ref currentRopeLength, currentAttachment);
					this.ReduceRelativeDrift(1f, 15f);
				}
				this.UpdateRopeLength(fixedDt, ref currentRopeLength, currentAttachment);
			}

			// Token: 0x060018DB RID: 6363 RVA: 0x000A21BC File Offset: 0x000A03BC
			private void StabilizeShipUps(float correctionTorqueCoefficient)
			{
				int num = this._shipSourceScript.ComputeActiveShipAttachmentCount();
				int num2 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
				Mat3 rotation = this._shipSource.GetBodyWorldTransform().rotation;
				Mat3 rotation2 = this._shipTarget.GetBodyWorldTransform().rotation;
				float mass = this._shipSourceScript.Physics.Mass;
				float mass2 = this._shipTargetScript.Physics.Mass;
				Vec3 u = rotation.u;
				Vec3 u2 = rotation2.u;
				Vec3 f = rotation.f;
				Vec3 f2 = rotation2.f;
				Vec3 vec = u.CrossProductWithUp() * (correctionTorqueCoefficient * mass * this._stiffness);
				Vec3 vec2 = u2.CrossProductWithUp() * (correctionTorqueCoefficient * mass2 * this._stiffness);
				vec = Vec3.DotProduct(vec, f) * f;
				vec2 = Vec3.DotProduct(vec2, f2) * f2;
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec3 = vec / (float)num;
				physics.ApplyTorque(vec3, 0);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec3 = vec2 / (float)num2;
				physics2.ApplyTorque(vec3, 0);
			}

			// Token: 0x060018DC RID: 6364 RVA: 0x000A22D8 File Offset: 0x000A04D8
			public void UpdateRopeMinLength(bool inFixedTick)
			{
				MatrixFrame matrixFrame;
				MatrixFrame matrixFrame2;
				Vec3 origin;
				Vec3 origin2;
				MatrixFrame matrixFrame3;
				MatrixFrame matrixFrame4;
				if (inFixedTick)
				{
					matrixFrame = this._shipSource.GetBodyWorldTransform();
					matrixFrame2 = this._shipTarget.GetBodyWorldTransform();
					origin = this._attachmentEntitySource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					origin2 = this._attachmentEntityTarget.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					matrixFrame3 = this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick();
					matrixFrame4 = this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick();
				}
				else
				{
					matrixFrame = this._shipSource.GetGlobalFrame();
					matrixFrame2 = this._shipTarget.GetGlobalFrame();
					origin = this._attachmentEntitySource.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
					origin2 = this._attachmentEntityTarget.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
					matrixFrame3 = this._attachmentEntitySource.GameEntity.GetGlobalFrame();
					matrixFrame4 = this._attachmentEntityTarget.GameEntity.GetGlobalFrame();
				}
				Vec3 vec = matrixFrame.TransformToLocal(ref origin);
				Vec3 vec2 = matrixFrame2.TransformToLocal(ref origin2);
				float num = vec.z - this._shipSourceScript.Physics.StabilitySubmergedHeightOfShip;
				float num2 = vec2.z - this._shipTargetScript.Physics.StabilitySubmergedHeightOfShip;
				float num3 = MathF.Abs(num - num2);
				MatrixFrame matrixFrame5 = matrixFrame.TransformToLocal(ref matrixFrame3);
				this._attachmentSourceLocalForward = matrixFrame5.rotation.f.NormalizedCopy();
				matrixFrame5 = matrixFrame2.TransformToLocal(ref matrixFrame4);
				this._attachmentTargetLocalForward = matrixFrame5.rotation.f.NormalizedCopy();
				float num4 = 1f - MathF.Abs(Vec3.DotProduct(this._attachmentSourceLocalForward, this._attachmentTargetLocalForward));
				this._attachmentEntitySource.RopeMinLength = 2.2f + num3 * 0.8f + num4 * 7f;
			}

			// Token: 0x060018DD RID: 6365 RVA: 0x000A249C File Offset: 0x000A069C
			public void InitializeJointParameters()
			{
				this._age = 0f;
				this._stiffness = 0f;
				this.AccumulatedDistanceError = 0f;
				this.AccumulatedXYError = 0f;
				this.AccumulatedAlignmentError = 0f;
				this.CurrentDistanceError = 0f;
				this.CurrentXYError = 0f;
				this.CurrentAlignmentError = 0f;
				this.IsBroken = false;
				this._ropeLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeDirectionLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeAlignmentLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeXYLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
			}

			// Token: 0x060018DE RID: 6366 RVA: 0x000A2584 File Offset: 0x000A0784
			private void SmoothApproachRopeLength(float dt, ref float currentLength, float target)
			{
				this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick();
				this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick();
				this._ropesPullDt += dt;
				float num = MathF.Sin(this._ropesPullDt * 2f * 3.1415927f * 1f) * 0.5f + 0.5f;
				float num2 = 0.25f * (1f + 0.6f * num);
				this._currentPullSpeed = MathF.Min(this._currentPullSpeed + num2 * dt, 0.65f);
				float num3 = this._currentPullSpeed * dt;
				currentLength = Math.Max(target, currentLength - num3);
			}

			// Token: 0x060018DF RID: 6367 RVA: 0x000A2634 File Offset: 0x000A0834
			private void UpdateRopeLength(float fixedDt, ref float currentRopeLength, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				if (currentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
				{
					currentRopeLength = Math.Max(this._attachmentEntitySource.RopeMinLength, currentRopeLength - 0.25f * fixedDt);
					return;
				}
				float currentDistanceError = this.CurrentDistanceError;
				float num = 10f;
				if (currentDistanceError > num * 0.75f)
				{
					float num2 = currentDistanceError / num;
					currentRopeLength = Math.Max(this._attachmentEntitySource.RopeMinLength, currentRopeLength + 0.05f * num2 * fixedDt);
					this._currentPullSpeed = 0f;
					return;
				}
				float ropeMinLength = this._attachmentEntitySource.RopeMinLength;
				this.SmoothApproachRopeLength(fixedDt, ref currentRopeLength, ropeMinLength);
			}

			// Token: 0x060018E0 RID: 6368 RVA: 0x000A26C4 File Offset: 0x000A08C4
			private void Update(float fixedDt, ref float currentRopeLength, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				if (!this.IsBroken)
				{
					this.UpdateRopeMinLength(true);
					this._ropeLeftoverImpulse *= 0.9f;
					this._bridgeDirectionLeftoverImpulse *= 0.9f;
					this._bridgeAlignmentLeftoverImpulse *= 0.9f;
					this._bridgeXYLeftoverImpulse *= 0.9f;
					if (currentAttachment.State != this._currentAttachmentState)
					{
						if (this._ropeStressSoundEvent != null && this._currentAttachmentState != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
						{
							this._ropeStressSoundEvent.Stop();
							this._ropeStressSoundEvent = null;
						}
						this.InitializeJointParameters();
						this._currentAttachmentState = currentAttachment.State;
						if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
						{
							this._navalShipsLogic.OnBridgeConnected(this._shipSourceScript, this._shipTargetScript);
						}
					}
					this._age += fixedDt;
					this._stiffness = MathF.Min(this._age / 5f, 1f);
					this.CurrentDistanceError = 0f;
					this.CurrentXYError = 0f;
					this.CurrentAlignmentError = 0f;
					MatrixFrame globalMassFrame = this._shipSourceScript.Physics.GetGlobalMassFrame();
					MatrixFrame globalMassFrame2 = this._shipTargetScript.Physics.GetGlobalMassFrame();
					Vec3 origin = this._attachmentEntitySource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					Vec3 origin2 = this._attachmentEntityTarget.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._shipSource, origin);
					Vec3 relativeVelocityVector = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._shipTarget, origin2) - linearVelocityAtGlobalPointForEntityWithDynamicBody;
					float mass = this._shipSourceScript.Physics.Mass;
					float mass2 = this._shipTargetScript.Physics.Mass;
					if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
					{
						this.UpdateRopeConstraint(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					else if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						this.UpdateBridgeConstraints(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					else if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						this.UpdateBridgeConstraints(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					if (!this._unbreakableJoint)
					{
						this.CheckBreaking(fixedDt, currentAttachment);
					}
				}
			}

			// Token: 0x060018E1 RID: 6369 RVA: 0x000A28EC File Offset: 0x000A0AEC
			private void AlignShips()
			{
				Mat3 rotation = this._shipSource.GetBodyWorldTransform().rotation;
				Mat3 rotation2 = this._shipTarget.GetBodyWorldTransform().rotation;
				float num = MathF.Atan2(rotation.f.y, rotation.f.x);
				float num2 = MathF.Atan2(rotation2.f.y, rotation2.f.x) - num;
				num2 = MBMath.WrapAngle(num2);
				if (MathF.Abs(num2) > 1.5707964f)
				{
					if (num2 > 0f)
					{
						num2 -= 3.1415927f;
					}
					else
					{
						num2 += 3.1415927f;
					}
				}
				if (MathF.Abs(num2) >= 0.017f)
				{
					int num3 = this._shipSourceScript.ComputeActiveShipAttachmentCount();
					int num4 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
					float num5 = num2 * 0.5f;
					float num6 = -num2 * 0.5f;
					float num7 = (this._shipSourceScript.Physics.Mass + this._shipTargetScript.Physics.Mass) * 0.5f;
					float num8 = num5 * num7 * 25f * this._stiffness;
					float num9 = num6 * num7 * 25f * this._stiffness;
					num8 -= this._shipSourceScript.Physics.AngularVelocity.z * num7 * 50f;
					num9 -= this._shipTargetScript.Physics.AngularVelocity.z * num7 * 50f;
					float num10 = (this._currentAttachmentState != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling) ? 1f : 0.25f;
					NavalPhysics physics = this._shipSourceScript.Physics;
					Vec3 vec = new Vec3(0f, 0f, num8 / (float)num3 * num10, -1f);
					physics.ApplyTorque(vec, 0);
					NavalPhysics physics2 = this._shipTargetScript.Physics;
					vec = new Vec3(0f, 0f, num9 / (float)num4 * num10, -1f);
					physics2.ApplyTorque(vec, 0);
				}
			}

			// Token: 0x060018E2 RID: 6370 RVA: 0x000A2AD0 File Offset: 0x000A0CD0
			private void UpdateRopeConstraint(float fixedDt, float currentRopeLength, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 sourceAttachmentPosition, Vec3 targetAttachmentPosition, float sourceShipMass, float targetShipMass, Vec3 relativeVelocityVector)
			{
				Vec3 vec = targetAttachmentPosition - sourceAttachmentPosition;
				if (vec.LengthSquared > currentRopeLength * currentRopeLength)
				{
					float num = vec.Normalize();
					float relativeVelocity = Vec3.DotProduct(relativeVelocityVector, vec);
					float num2 = num - currentRopeLength;
					this.CurrentDistanceError = num2;
					float num3 = 2f;
					float num4 = MathF.Clamp(num2 / num3, 0f, 1f);
					float num5 = MBMath.SmoothStep(0f, num3, num4);
					num5 = (float)MathF.Sign(num2) * num5;
					if (this._ropeStressSoundEvent != null)
					{
						if (num4 > 2f)
						{
							if (!this._ropeStressSoundEvent.IsPlaying())
							{
								this._ropeStressSoundEvent.Play();
							}
							else if (this._ropeStressSoundEvent.IsPaused())
							{
								this._ropeStressSoundEvent.Resume();
							}
							this._ropeStressSoundEvent.SetPosition((this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin + this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin) * 0.5f);
						}
						else if (this._ropeStressSoundEvent.IsPlaying())
						{
							this._ropeStressSoundEvent.Pause();
						}
					}
					float reducedMass = sourceShipMass * targetShipMass / (sourceShipMass + targetShipMass);
					float beta = 0.1f * this._stiffness;
					float damping = 0.1f;
					float num6 = MathF.Min(this.CurrentDistanceError / 10f, 1f);
					float num7 = sourceShipMass + targetShipMass;
					float num8 = MathF.Min(sourceShipMass, targetShipMass) * 2f / num7;
					float maxAcceleration = MathF.Lerp(1.2f, 5f, num6 * (1f - num8), 1E-05f);
					float num9 = this.SolveImpulseConstraint(relativeVelocity, num5, reducedMass, beta, damping, fixedDt);
					num9 = MathF.Abs(num9) * (float)MathF.Sign(num5);
					float num10 = MathF.Lerp(this._prevDistanceLambda, num9, fixedDt * 2f, 1E-05f);
					this._prevDistanceLambda = num10;
					this.ApplyConstraintImpulse(vec * num10, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, maxAcceleration, sourceShipMass, targetShipMass, fixedDt, ref this._ropeLeftoverImpulse);
				}
			}

			// Token: 0x060018E3 RID: 6371 RVA: 0x000A2CD4 File Offset: 0x000A0ED4
			public float SolveSpringMassSystemFromTargetPeriod(float dt, float reducedMass, float targetPeriod, float dampingRatio, float distance, float relativeSpeed)
			{
				float num = 6.2831855f / targetPeriod;
				float num2 = reducedMass * num * num;
				float num3 = 2f * reducedMass * dampingRatio * num;
				return (-num2 * distance - num3 * relativeSpeed) * dt;
			}

			// Token: 0x060018E4 RID: 6372 RVA: 0x000A2D08 File Offset: 0x000A0F08
			private void UpdateBridgeConstraints(float dt, float currentRopeLength, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 sourceAttachmentPosition, Vec3 targetAttachmentPosition, float sourceShipMass, float targetShipMass, Vec3 relativeVelocityVector)
			{
				float reducedMass = sourceShipMass * targetShipMass / (sourceShipMass + targetShipMass);
				Vec3 vec = targetAttachmentPosition - sourceAttachmentPosition;
				float num = vec.Normalize() - currentRopeLength;
				this.CurrentDistanceError = num;
				float relativeSpeed = Vec3.DotProduct(relativeVelocityVector, vec);
				float num2 = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 2f, 0.3f, num, relativeSpeed);
				this.ApplyConstraintImpulse(-num2 * vec * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, 1.5f, sourceShipMass, targetShipMass, dt, ref this._bridgeDirectionLeftoverImpulse);
				float num3 = Vec3.DotProduct(shipSourceGlobalFrame.rotation.f, shipTargetGlobalFrame.rotation.f);
				Vec3 vec2 = shipTargetGlobalFrame.rotation.f;
				if (num3 < 1E-05f)
				{
					vec2 = -1f * shipTargetGlobalFrame.rotation.f;
				}
				Vec3 vec3 = (shipSourceGlobalFrame.rotation.f.AsVec2.Normalized() + vec2.AsVec2.Normalized()).Normalized().ToVec3(0f);
				float num4 = Vec3.DotProduct(vec, vec3);
				this.CurrentAlignmentError = num4;
				float relativeSpeed2 = Vec3.DotProduct(relativeVelocityVector, vec3);
				float num5 = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 4f, 0.3f, num4, relativeSpeed2);
				this.ApplyConstraintImpulse(-num5 * vec3 * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, 2f, sourceShipMass, targetShipMass, dt, ref this._bridgeAlignmentLeftoverImpulse);
				Vec3 vec4 = targetAttachmentPosition - sourceAttachmentPosition;
				Vec2 vec5;
				vec5..ctor(vec4.x, vec4.y);
				float num6 = vec5.Normalize();
				float num7 = currentRopeLength * MathF.Sin(1.134464f) - num6;
				this.CurrentXYError = num7;
				if (num7 > 0f)
				{
					float num8 = Vec2.DotProduct(relativeVelocityVector.AsVec2, vec5);
					float num9 = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 3f, 0.5f, num7, -num8);
					this.ApplyConstraintImpulse(num9 * vec5.ToVec3(0f) * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, 2.5f, sourceShipMass, targetShipMass, dt, ref this._bridgeXYLeftoverImpulse);
				}
			}

			// Token: 0x060018E5 RID: 6373 RVA: 0x000A2F33 File Offset: 0x000A1133
			private float SolveImpulseConstraint(float relativeVelocity, float positionError, float reducedMass, float beta, float damping, float fixedDt)
			{
				return (-(beta / fixedDt) * positionError - damping * relativeVelocity) * reducedMass;
			}

			// Token: 0x060018E6 RID: 6374 RVA: 0x000A2F44 File Offset: 0x000A1144
			private void ApplyConstraintImpulse(Vec3 impulse, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 attachmentSourceGlobalPosition, Vec3 attachmentTargetGlobalPosition, float maxAcceleration, float sourceShipMass, float targetShipMass, float fixedDt, ref Vec3 leftoverImpulse)
			{
				float num = impulse.Normalize();
				Vec3 vec = impulse;
				float num2 = MathF.Abs(num);
				float num3 = sourceShipMass * maxAcceleration * fixedDt;
				float num4 = targetShipMass * maxAcceleration * fixedDt;
				float num5 = MathF.Min(num3, num4);
				float num6 = MathF.Min(num2, num5);
				float num7 = num6 * (float)MathF.Sign(num);
				float num8 = num2 - num6;
				leftoverImpulse += num8 * 0.5f * vec;
				Vec3 vec2 = vec * num7;
				Vec3 vec3 = -vec2;
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec4 = shipSourceGlobalFrame.TransformToLocal(ref attachmentSourceGlobalPosition);
				physics.ApplyGlobalForceAtLocalPos(vec4, vec2, 1);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec4 = shipTargetGlobalFrame.TransformToLocal(ref attachmentTargetGlobalPosition);
				physics2.ApplyGlobalForceAtLocalPos(vec4, vec3, 1);
			}

			// Token: 0x060018E7 RID: 6375 RVA: 0x000A3008 File Offset: 0x000A1208
			private void CheckBreaking(float dt, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				float num = (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) ? 5f : 10f;
				if (this.CurrentDistanceError > num * 0.5f)
				{
					this.AccumulatedDistanceError += this.CurrentDistanceError * 4f * dt;
					if (this.CurrentDistanceError > num || this.AccumulatedDistanceError > num)
					{
						this.IsBroken = true;
					}
				}
				if (this.CurrentAlignmentError > 0.95f)
				{
					this.AccumulatedAlignmentError += this.CurrentAlignmentError * 4f * dt;
					if (this.AccumulatedAlignmentError > 20f)
					{
						this.IsBroken = true;
					}
				}
				if (this.CurrentXYError > 2.0625f)
				{
					this.AccumulatedXYError += this.CurrentXYError * 4f * dt;
					if (this.CurrentXYError > 2.75f || this.AccumulatedXYError > 2.75f)
					{
						this.IsBroken = true;
					}
				}
				if (this.IsBroken)
				{
					this.OnBreak();
				}
			}

			// Token: 0x060018E8 RID: 6376 RVA: 0x000A310C File Offset: 0x000A130C
			private void ReduceRelativeDrift(float linearDamping, float angularDamping)
			{
				int num = this._shipSourceScript.ComputeActiveShipAttachmentCount();
				int num2 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
				int num3 = num + num2;
				Vec3 linearVelocity = this._shipSourceScript.Physics.LinearVelocity;
				Vec3 linearVelocity2 = this._shipTargetScript.Physics.LinearVelocity;
				Vec3 angularVelocity = this._shipSourceScript.Physics.AngularVelocity;
				Vec3 angularVelocity2 = this._shipTargetScript.Physics.AngularVelocity;
				float mass = this._shipSourceScript.Physics.Mass;
				float mass2 = this._shipTargetScript.Physics.Mass;
				Vec2 vec = (linearVelocity.AsVec2 * mass + linearVelocity2.AsVec2 * mass2) / (mass + mass2);
				Vec2 vec2 = vec * mass;
				Vec2 vec3 = vec * mass2;
				float num4 = 2f * mass * 9.806f;
				float num5 = 2f * mass2 * 9.806f;
				vec2.ClampMagnitude(0f, num4);
				vec3.ClampMagnitude(0f, num5);
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec4 = (-vec2 * linearDamping * this._stiffness / (float)num3).ToVec3(0f);
				physics.ApplyForceToDynamicBody(vec4, 0);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec4 = (-vec3 * linearDamping * this._stiffness / (float)num3).ToVec3(0f);
				physics2.ApplyForceToDynamicBody(vec4, 0);
				float num6 = (angularVelocity.z * mass + angularVelocity2.z * mass2) / (mass + mass2);
				if (num6 != 0f)
				{
					float num7 = num6 * mass;
					float num8 = num6 * mass2;
					float num9 = 0.34906587f * mass;
					float num10 = 0.34906587f * mass2;
					num7 = MathF.Clamp(num7, -num9, num9);
					num8 = MathF.Clamp(num8, -num10, num10);
					NavalPhysics physics3 = this._shipSourceScript.Physics;
					vec4 = new Vec3(0f, 0f, -num7, -1f) * angularDamping * this._stiffness / (float)num3;
					physics3.ApplyTorque(vec4, 0);
					NavalPhysics physics4 = this._shipTargetScript.Physics;
					vec4 = new Vec3(0f, 0f, -num8, -1f) * angularDamping * this._stiffness / (float)num3;
					physics4.ApplyTorque(vec4, 0);
				}
			}

			// Token: 0x04000E56 RID: 3670
			private const string RopeSnapSoundEvent = "event:/mission/movement/vessel/rope_snap";

			// Token: 0x04000E57 RID: 3671
			private const float LeftoverImpulseDecay = 0.9f;

			// Token: 0x04000E58 RID: 3672
			private readonly int RopeStressSoundEventId = SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rope_stress");

			// Token: 0x04000E59 RID: 3673
			private readonly GameEntity _shipSource;

			// Token: 0x04000E61 RID: 3681
			private readonly GameEntity _shipTarget;

			// Token: 0x04000E62 RID: 3682
			private readonly MissionShip _shipSourceScript;

			// Token: 0x04000E63 RID: 3683
			private readonly MissionShip _shipTargetScript;

			// Token: 0x04000E64 RID: 3684
			private readonly ShipAttachmentMachine _attachmentEntitySource;

			// Token: 0x04000E65 RID: 3685
			private readonly ShipAttachmentPointMachine _attachmentEntityTarget;

			// Token: 0x04000E66 RID: 3686
			private float _age;

			// Token: 0x04000E67 RID: 3687
			private float _stiffness;

			// Token: 0x04000E68 RID: 3688
			private bool _unbreakableJoint;

			// Token: 0x04000E69 RID: 3689
			private Vec3 _attachmentSourceLocalForward;

			// Token: 0x04000E6A RID: 3690
			private Vec3 _attachmentTargetLocalForward;

			// Token: 0x04000E6B RID: 3691
			private Vec3 _ropeLeftoverImpulse;

			// Token: 0x04000E6C RID: 3692
			private Vec3 _bridgeDirectionLeftoverImpulse;

			// Token: 0x04000E6D RID: 3693
			private Vec3 _bridgeAlignmentLeftoverImpulse;

			// Token: 0x04000E6E RID: 3694
			private Vec3 _bridgeXYLeftoverImpulse;

			// Token: 0x04000E6F RID: 3695
			private ShipAttachmentMachine.ShipAttachment.ShipAttachmentState _currentAttachmentState;

			// Token: 0x04000E70 RID: 3696
			private float _currentPullSpeed;

			// Token: 0x04000E71 RID: 3697
			private float _prevDistanceLambda;

			// Token: 0x04000E72 RID: 3698
			private float _ropesPullDt;

			// Token: 0x04000E73 RID: 3699
			private NavalShipsLogic _navalShipsLogic;

			// Token: 0x04000E74 RID: 3700
			private SoundEvent _ropeStressSoundEvent;
		}

		// Token: 0x02000210 RID: 528
		public class ShipAttachment
		{
			// Token: 0x170003C0 RID: 960
			// (get) Token: 0x060018E9 RID: 6377 RVA: 0x000A3386 File Offset: 0x000A1586
			// (set) Token: 0x060018EA RID: 6378 RVA: 0x000A338E File Offset: 0x000A158E
			public ShipAttachmentMachine AttachmentSource { get; private set; }

			// Token: 0x170003C1 RID: 961
			// (get) Token: 0x060018EB RID: 6379 RVA: 0x000A3397 File Offset: 0x000A1597
			// (set) Token: 0x060018EC RID: 6380 RVA: 0x000A339F File Offset: 0x000A159F
			public ShipAttachmentPointMachine AttachmentTarget { get; private set; }

			// Token: 0x170003C2 RID: 962
			// (get) Token: 0x060018ED RID: 6381 RVA: 0x000A33A8 File Offset: 0x000A15A8
			// (set) Token: 0x060018EE RID: 6382 RVA: 0x000A33B0 File Offset: 0x000A15B0
			public Vec3 CommittedWeightedPosition { get; private set; }

			// Token: 0x170003C3 RID: 963
			// (get) Token: 0x060018EF RID: 6383 RVA: 0x000A33B9 File Offset: 0x000A15B9
			// (set) Token: 0x060018F0 RID: 6384 RVA: 0x000A33C1 File Offset: 0x000A15C1
			public float CommittedTotalMass { get; private set; }

			// Token: 0x170003C4 RID: 964
			// (get) Token: 0x060018F1 RID: 6385 RVA: 0x000A33CA File Offset: 0x000A15CA
			// (set) Token: 0x060018F2 RID: 6386 RVA: 0x000A33D2 File Offset: 0x000A15D2
			public float CommittedAgentCount { get; private set; }

			// Token: 0x170003C5 RID: 965
			// (get) Token: 0x060018F3 RID: 6387 RVA: 0x000A33DB File Offset: 0x000A15DB
			// (set) Token: 0x060018F4 RID: 6388 RVA: 0x000A33E3 File Offset: 0x000A15E3
			public bool BridgeConnectionInteractionDistanceCheck { get; private set; }

			// Token: 0x170003C6 RID: 966
			// (get) Token: 0x060018F5 RID: 6389 RVA: 0x000A33EC File Offset: 0x000A15EC
			public ShipAttachmentMachine.ShipAttachment.ShipAttachmentState State
			{
				get
				{
					return this._state;
				}
			}

			// Token: 0x170003C7 RID: 967
			// (get) Token: 0x060018F6 RID: 6390 RVA: 0x000A33F4 File Offset: 0x000A15F4
			public MatrixFrame HookGlobalFrame
			{
				get
				{
					return this._hookGlobalFrame;
				}
			}

			// Token: 0x170003C8 RID: 968
			// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000A33FC File Offset: 0x000A15FC
			public bool IsNavmeshConnected
			{
				get
				{
					return this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._faceSwapSideOneDone && this._faceSwapSideTwoDone;
				}
			}

			// Token: 0x170003C9 RID: 969
			// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000A3417 File Offset: 0x000A1617
			// (set) Token: 0x060018F9 RID: 6393 RVA: 0x000A341F File Offset: 0x000A161F
			public bool ShipIslandsConnected { get; private set; } = true;

			// Token: 0x170003CA RID: 970
			// (get) Token: 0x060018FA RID: 6394 RVA: 0x000A3428 File Offset: 0x000A1628
			// (set) Token: 0x060018FB RID: 6395 RVA: 0x000A3430 File Offset: 0x000A1630
			public ShipAttachmentMachine.ShipAttachmentJoint ShipAttachmentJoint { get; private set; }

			// Token: 0x060018FC RID: 6396 RVA: 0x000A3439 File Offset: 0x000A1639
			public void ClearCommittedAgentInformation()
			{
				this.CommittedTotalMass = 0f;
				this.CommittedWeightedPosition = Vec3.Zero;
				this.CommittedAgentCount = 0f;
			}

			// Token: 0x060018FD RID: 6397 RVA: 0x000A345C File Offset: 0x000A165C
			public void SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state)
			{
				if (this._state != state)
				{
					ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state2 = this._state;
					this._state = state;
					this.UpdateAttachmentMachineEntityVisibilities(state2);
					if (state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
					{
						this.AttachmentSource.OwnerShip.ShipsLogic.OnAttachmentBroken(this.AttachmentSource, this.AttachmentTarget);
					}
				}
			}

			// Token: 0x060018FE RID: 6398 RVA: 0x000A34AC File Offset: 0x000A16AC
			public ShipAttachment(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, in Vec3 globalPosition, in Vec3 globalDirection, bool bridgeConnectionInteractionDistanceCheck = true)
			{
				this._state = ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown;
				this.AttachmentSource = attachmentSource;
				this.AttachmentTarget = attachmentTarget;
				this._ropesPullingTimer = new MissionTimer(30f);
				this._shipBetweenAttachmentsCheckTimer = 0.1f;
				this.BridgeConnectionInteractionDistanceCheck = bridgeConnectionInteractionDistanceCheck;
				if (this.AttachmentTarget != null)
				{
					MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
					Vec3 hookAttachLocalPosition = this.AttachmentTarget.HookAttachLocalPosition;
					Vec3 vec = globalFrame.TransformToParent(ref hookAttachLocalPosition);
					this.InitializeRopeFlightDataAccordingToTargetPoint(globalPosition, vec);
				}
				else
				{
					this.InitializeRopeFlightDataAccordingToTargetDirection(globalPosition, globalDirection);
				}
				this.AttachmentSource.RopeVisual.GameEntity.SetVisibilityExcludeParents(true);
				SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_throw", ref globalPosition);
				this.SpawnPlankEntities();
				this._woodPhysicsMaterialCached = PhysicsMaterial.GetFromName("wood_nonstick");
				this._defaultPhysicsMaterialCached = PhysicsMaterial.GetFromName("default");
				this._currentFramePlankPhysicsVerticesPinnedGCHandler = GCHandle.Alloc(this._currentFramePlankPhysicsVertices, GCHandleType.Pinned);
				this._currentFramePlankPhysicsVerticesPinnedPointer = (UIntPtr)((ulong)((long)this._currentFramePlankPhysicsVerticesPinnedGCHandler.AddrOfPinnedObject()));
				this._currentFramePlankPhysicsIndicesPinnedGCHandler = GCHandle.Alloc(this._currentFramePlankPhysicsIndices, GCHandleType.Pinned);
				this._currentFramePlankPhysicsIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._currentFramePlankPhysicsIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this._sideBarriersQuadPinnedGCHandler = GCHandle.Alloc(this._sideBarrierQuadsCached, GCHandleType.Pinned);
				this._sideBarriersQuadPinnedPointer = (UIntPtr)((ulong)((long)this._sideBarriersQuadPinnedGCHandler.AddrOfPinnedObject()));
				this._sideBarriersIndicesPinnedGCHandler = GCHandle.Alloc(this._sideBarrierIndicesCached, GCHandleType.Pinned);
				this._sideBarriersIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._sideBarriersIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this._vFoldQuadPinnedGCHandler = GCHandle.Alloc(this._vFoldQuadsCached, GCHandleType.Pinned);
				this._vFoldQuadPinnedPointer = (UIntPtr)((ulong)((long)this._vFoldQuadPinnedGCHandler.AddrOfPinnedObject()));
				this._vFoldIndicesPinnedGCHandler = GCHandle.Alloc(this._vFoldQuadsIndicesCached, GCHandleType.Pinned);
				this._vFoldIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._vFoldIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this.ClearCommittedAgentInformation();
			}

			// Token: 0x060018FF RID: 6399 RVA: 0x000A37B8 File Offset: 0x000A19B8
			private void UpdateAttachmentMachineEntityVisibilities(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState oldState)
			{
				bool flag;
				bool visibilityExcludeParents;
				bool visibilityExcludeParents2;
				bool connectionPhysicsEntitiesVisibility;
				switch (this._state)
				{
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown:
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling:
					flag = false;
					visibilityExcludeParents = true;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown:
					flag = true;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = true;
					this.SetOarsAvailability(false);
					this.SetShieldsVisibility(false);
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected:
					flag = true;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = true;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval:
					flag = false;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading:
					flag = false;
					visibilityExcludeParents = true;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				default:
					flag = false;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = false;
					break;
				}
				if (oldState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || (oldState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown && this._state != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected))
				{
					this.SetShieldsVisibility(true);
					this.SetOarsAvailability(true);
				}
				foreach (GameEntity gameEntity in this.AttachmentSource.RampPhysicsList)
				{
					gameEntity.SetVisibilityExcludeParents(flag);
				}
				this.AttachmentSource.RampVisualEntity.SetVisibilityExcludeParents(flag);
				this.AttachmentSource.RampBarrier.SetVisibilityExcludeParents(!flag);
				this.AttachmentSource.RopeVisual.GameEntity.SetVisibilityExcludeParents(visibilityExcludeParents);
				this.AttachmentSource.Hook.SetVisibilityExcludeParents(visibilityExcludeParents2);
				this.AttachmentSource.SetConnectionPhysicsEntitiesVisibility(connectionPhysicsEntitiesVisibility);
				if (this.AttachmentTarget != null)
				{
					this.AttachmentTarget.RampVisualEntity.SetVisibilityExcludeParents(flag);
					foreach (GameEntity gameEntity2 in this.AttachmentTarget.RampPhysicsList)
					{
						gameEntity2.SetVisibilityExcludeParents(flag);
					}
					this.AttachmentTarget.RampBarrier.SetVisibilityExcludeParents(!flag);
				}
			}

			// Token: 0x06001900 RID: 6400 RVA: 0x000A3970 File Offset: 0x000A1B70
			public bool ShouldLookForBetterConnections()
			{
				return this.AttachmentTarget != null;
			}

			// Token: 0x06001901 RID: 6401 RVA: 0x000A397B File Offset: 0x000A1B7B
			public void OnParallelTick(float dt)
			{
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.ArrangePlanksMT();
				}
			}

			// Token: 0x06001902 RID: 6402 RVA: 0x000A398C File Offset: 0x000A1B8C
			public void OnTick(float dt)
			{
				this.ClearCommittedAgentInformation();
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
				{
					RopePileBaked ropeVisual = this.AttachmentSource.RopeVisual;
					MatrixFrame globalFrame = this.AttachmentSource.RopeVisual.GameEntity.GetGlobalFrame();
					ropeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(globalFrame.origin, this.AttachmentSource.RopeVisual.GameEntity.GetGlobalFrame().origin);
					return;
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading)
				{
					this.UpdateRopeThrowingBehavior(dt);
				}
				else
				{
					MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
					Vec3 vec = this.AttachmentTarget.HookAttachLocalPosition;
					Vec3 vec2 = globalFrame.TransformToParent(ref vec);
					Vec3 origin = this.AttachmentSource.RopeVisual.GameEntity.GetGlobalFrame().origin;
					this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(origin, vec2);
					vec = vec2 - origin;
					this._hookGlobalFrame.rotation.f = vec.NormalizedCopy();
					vec = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
					this._hookGlobalFrame.rotation.s = vec.NormalizedCopy();
					this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
					this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
					if (this._currentRopeLengthFirstReachedFinalValue && MBMath.ApproximatelyEquals(this._currentRopeLength, this.AttachmentSource.RopeMinLength, 0.05f))
					{
						this._ropesPullingTimer.Reset();
						this._currentRopeLengthFirstReachedFinalValue = false;
					}
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
					{
						this.CheckAndConnectBridge(false);
					}
					else if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						this.TickThrownBridge(dt);
						this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
					}
					else if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						this.ArrangePlanks();
						this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
					}
				}
				if (this.AttachmentTarget != null)
				{
					this.CheckAndBreakAttachment(dt);
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					if ((!this._faceSwapSideOneDone || !this._faceSwapSideTwoDone) && this._bridgeSwapTimer.Check(Mission.Current.CurrentTime))
					{
						if (!this._faceSwapSideOneDone && Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 1, this._bridgeNavmeshId + 3, this.AttachmentTarget.RelatedShipNavmeshOffset + this.AttachmentTarget.OwnerShip.GetDynamicNavmeshIdStart(), true))
						{
							this._faceSwapSideOneDone = true;
						}
						if (!this._faceSwapSideTwoDone && Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 2, this._bridgeNavmeshId + 4, this.AttachmentSource.RelatedShipNavmeshOffset + this.AttachmentSource.OwnerShip.GetDynamicNavmeshIdStart(), true))
						{
							this._faceSwapSideTwoDone = true;
						}
						this._bridgeCreated = true;
					}
					if (this._faceSwapSideOneDone && this._faceSwapSideTwoDone && !this.ShipIslandsConnected)
					{
						MissionShip.MergeShipIslands(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
						this.ShipIslandsConnected = true;
					}
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.CommittedWeightedPosition = this.AttachmentSource.SteppedAgentManager.WeightedPosition;
					this.CommittedAgentCount = (float)this.AttachmentSource.SteppedAgentManager.AgentCount;
					this.CommittedTotalMass = this.AttachmentSource.SteppedAgentManager.TotalMass;
					this.AttachmentSource.SteppedAgentManager.ClearAgentWeightAndPositionInformation();
				}
			}

			// Token: 0x06001903 RID: 6403 RVA: 0x000A3D20 File Offset: 0x000A1F20
			private void CheckAndBreakAttachment(float dt)
			{
				this._shipBetweenAttachmentsCheckTimer -= dt;
				MatrixFrame globalFrame = this.AttachmentSource.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.GameEntity.GetGlobalFrame();
				if (globalFrame.rotation.u.z < 0.17364818f || globalFrame2.rotation.u.z < 0.17364818f)
				{
					this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					return;
				}
				if (this._shipBetweenAttachmentsCheckTimer <= 0f)
				{
					this._shipBetweenAttachmentsCheckTimer = MBRandom.RandomFloatRanged(0.1f, 0.15f);
					if (ShipAttachmentMachine.IsShipBetweenAttachments(this.AttachmentSource, this.AttachmentTarget))
					{
						this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
						return;
					}
				}
				if (!ShipAttachmentMachine.CheckAttachmentsFacingEachOther(this.AttachmentSource, this.AttachmentTarget))
				{
					this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					return;
				}
				ShipAttachmentMachine attachmentSource = this.AttachmentSource;
				bool flag;
				if (attachmentSource == null)
				{
					flag = true;
				}
				else
				{
					MissionShip ownerShip = attachmentSource.OwnerShip;
					NavalPhysics.SinkingState? sinkingState = (ownerShip != null) ? new NavalPhysics.SinkingState?(ownerShip.Physics.NavalSinkingState) : null;
					NavalPhysics.SinkingState sinkingState2 = NavalPhysics.SinkingState.Floating;
					flag = !(sinkingState.GetValueOrDefault() == sinkingState2 & sinkingState != null);
				}
				if (!flag)
				{
					ShipAttachmentPointMachine attachmentTarget = this.AttachmentTarget;
					bool flag2;
					if (attachmentTarget == null)
					{
						flag2 = true;
					}
					else
					{
						MissionShip ownerShip2 = attachmentTarget.OwnerShip;
						NavalPhysics.SinkingState? sinkingState = (ownerShip2 != null) ? new NavalPhysics.SinkingState?(ownerShip2.Physics.NavalSinkingState) : null;
						NavalPhysics.SinkingState sinkingState2 = NavalPhysics.SinkingState.Floating;
						flag2 = !(sinkingState.GetValueOrDefault() == sinkingState2 & sinkingState != null);
					}
					if (!flag2)
					{
						if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
						{
							if (this._ropesPullingTimer.Check(false) && (MBMath.ApproximatelyEquals(this._currentRopeLength, this.AttachmentSource.RopeMinLength, 0.05f) || (this.AttachmentSource.OwnerShip.Team != null && (this.AttachmentSource.OwnerShip.Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.IsAnyShipInCriticalZoneBetween(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip))))
							{
								this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
								return;
							}
							if (ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsWithState(this.AttachmentSource, this.AttachmentTarget, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected))
							{
								this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
								return;
							}
						}
						if (this.ShipAttachmentJoint != null && this.ShipAttachmentJoint.IsBroken)
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
							return;
						}
						return;
					}
				}
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
			}

			// Token: 0x06001904 RID: 6404 RVA: 0x000A3F54 File Offset: 0x000A2154
			public void InitializeRopeFlightDataAccordingToTargetPoint(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
			{
				float num = ShipAttachmentMachine.ShipAttachment.CalculateLaunchAngleDegree(sourceGlobalPosition, targetGlobalPosition, 20f);
				if (num == -3.4028235E+38f)
				{
					num = MathF.Clamp(num, Math.Min(44.9999f, ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(sourceGlobalPosition, targetGlobalPosition) + 0.1f), 45f);
				}
				ValueTuple<Vec3, float> valueTuple = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityAndTime(sourceGlobalPosition, targetGlobalPosition, num);
				this._launchFlightData = new ShipAttachmentMachine.ShipAttachment.FlightData(ref sourceGlobalPosition, ref targetGlobalPosition, ref valueTuple.Item1, num, valueTuple.Item2);
			}

			// Token: 0x06001905 RID: 6405 RVA: 0x000A3FD4 File Offset: 0x000A21D4
			public void InitializeRopeFlightDataAccordingToTargetDirection(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalDirection)
			{
				Vec3 vec = targetGlobalDirection * 25f;
				this._launchFlightData = new ShipAttachmentMachine.ShipAttachment.FlightData(ref sourceGlobalPosition, ref Vec3.Zero, ref vec, MathF.Asin(targetGlobalDirection.z) * 180f / 3.1415927f, 0f);
			}

			// Token: 0x06001906 RID: 6406 RVA: 0x000A4024 File Offset: 0x000A2224
			private Vec3 CalculateRelativeVelocityBetweenAttachments()
			{
				MissionShip ownerShip = this.AttachmentSource.OwnerShip;
				MissionShip ownerShip2 = this.AttachmentTarget.OwnerShip;
				MatrixFrame globalFrame = ownerShip.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = ownerShip2.GameEntity.GetGlobalFrame();
				Vec3 localCenterOfMass = ownerShip.Physics.LocalCenterOfMass;
				Vec3 vec = globalFrame.TransformToParent(ref localCenterOfMass);
				localCenterOfMass = ownerShip2.Physics.LocalCenterOfMass;
				Vec3 vec2 = globalFrame2.TransformToParent(ref localCenterOfMass);
				MatrixFrame globalFrame3 = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame4 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 vec3 = ownerShip.Physics.LinearVelocity + Vec3.CrossProduct(ownerShip.Physics.AngularVelocity, globalFrame3.origin - vec);
				return ownerShip2.Physics.LinearVelocity + Vec3.CrossProduct(ownerShip2.Physics.AngularVelocity, globalFrame4.origin - vec2) - vec3;
			}

			// Token: 0x06001907 RID: 6407 RVA: 0x000A4124 File Offset: 0x000A2324
			private void UpdateRopeMeshVisualAccordingToTargetPoint(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, float throwingAngleDegree)
			{
				throwingAngleDegree = MathF.Clamp(throwingAngleDegree, Math.Min(89.99f, ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(sourceGlobalPosition, targetGlobalPosition) + 0.1f), 89.999f);
				ValueTuple<Vec3, float> valueTuple = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityAndTime(sourceGlobalPosition, targetGlobalPosition, throwingAngleDegree);
				this._hookGlobalFrame = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPoint(sourceGlobalPosition, targetGlobalPosition, valueTuple.Item1, valueTuple.Item2);
			}

			// Token: 0x06001908 RID: 6408 RVA: 0x000A4190 File Offset: 0x000A2390
			public void CheckAndConnectBridge(bool forceBridge = false)
			{
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				float num = globalFrame.origin.DistanceSquared(globalFrame2.origin);
				Vec3 vec = this.CalculateRelativeVelocityBetweenAttachments();
				float lengthSquared = vec.LengthSquared;
				if ((forceBridge || num < 20.25f) && lengthSquared <= 2f)
				{
					Vec3 vec2 = globalFrame2.origin - globalFrame.origin;
					vec2.Normalize();
					if (forceBridge || (Vec2.DotProduct(globalFrame.rotation.f.AsVec2.Normalized(), vec2.AsVec2) >= 0.18f && Vec2.DotProduct(globalFrame2.rotation.f.AsVec2.Normalized(), -vec2.AsVec2) >= 0.18f))
					{
						this.StartBridgeThrowAnimation();
						string text = "event:/mission/movement/vessel/bridge_connect";
						vec = (globalFrame.origin + globalFrame2.origin) / 2f;
						SoundManager.StartOneShotEvent(text, ref vec);
					}
				}
			}

			// Token: 0x06001909 RID: 6409 RVA: 0x000A42B0 File Offset: 0x000A24B0
			public void InitializeShipAttachmentJoint(Vec3 attachmentSourceGlobalPosition, Vec3 attachmentTargetGlobalPosition, bool unbreakableJoint = false)
			{
				this._currentRopeLength = attachmentSourceGlobalPosition.AsVec2.Distance(attachmentTargetGlobalPosition.AsVec2) + 0.1f;
				this.ShipAttachmentJoint = new ShipAttachmentMachine.ShipAttachmentJoint(this.AttachmentSource, this.AttachmentTarget, unbreakableJoint);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling);
				GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[0], false, true, "");
				Vec3 vec = gameEntity.GetBoundingBoxMax() - gameEntity.GetBoundingBoxMin();
				this._plankVerticalSize = gameEntity.GetLocalScale().y * vec.y;
				this._plankHorizontalSize = gameEntity.GetLocalScale().x * vec.x;
				gameEntity.Remove(78);
				this._bridgeSwapTimer = new Timer(Mission.Current.CurrentTime, 0f, true);
				if (!unbreakableJoint && !this._hookAttachSoundAlreadyTriggered)
				{
					bool flag = Agent.Main != null && Agent.Main.IsActive() && (this.AttachmentSource.OwnerShip.GetIsAgentOnShip(Agent.Main) || this.AttachmentTarget.OwnerShip.GetIsAgentOnShip(Agent.Main));
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_attach", ref attachmentTargetGlobalPosition, "isPlayer", flag ? 1f : 0f);
				}
				this._hookAttachSoundAlreadyTriggered = false;
				this.AttachmentSource.OwnerShip.ShipsLogic.OnSuccessfulHookThrow(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
				this._sideBarrierIndicesCached[0] = 0;
				this._sideBarrierIndicesCached[1] = 1;
				this._sideBarrierIndicesCached[2] = 2;
				this._sideBarrierIndicesCached[3] = 0;
				this._sideBarrierIndicesCached[4] = 2;
				this._sideBarrierIndicesCached[5] = 3;
				this._vFoldQuadsIndicesCached[0] = 2;
				this._vFoldQuadsIndicesCached[1] = 1;
				this._vFoldQuadsIndicesCached[2] = 0;
				this._vFoldQuadsIndicesCached[3] = 3;
				this._vFoldQuadsIndicesCached[4] = 2;
				this._vFoldQuadsIndicesCached[5] = 0;
			}

			// Token: 0x0600190A RID: 6410 RVA: 0x000A4498 File Offset: 0x000A2698
			private void UpdateRopeThrowingBehavior(float dt)
			{
				this._ropeThrownTimer += dt;
				if (this._launchFlightData.GlobalPositionError.LengthSquared > 1.0000001E-06f)
				{
					this._launchFlightData.GlobalPositionError = this._launchFlightData.GlobalPositionError * (1f - dt * 8f);
				}
				else
				{
					this._launchFlightData.GlobalPositionError = Vec3.Zero;
				}
				Vec3 globalPosition = this.AttachmentSource.RopeVisual.GameEntity.GlobalPosition;
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading)
				{
					this._launchFlightData.GlobalVelocity = this._launchFlightData.GlobalVelocity * (1f - dt * (this._launchFlightData.IsUnderWater ? 8f : 1f)) + MBGlobals.GravitationalAcceleration * dt;
					Vec3 sourceGlobalPosition = this._launchFlightData.SourceGlobalPosition;
					this._launchFlightData.SourceGlobalPosition = this._launchFlightData.SourceGlobalPosition + this._launchFlightData.GlobalVelocity * dt;
					if (this._launchFlightData.SourceGlobalPosition.DistanceSquared(globalPosition) > 1600f)
					{
						Vec3 vec = globalPosition;
						Vec3 vec2 = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._launchFlightData.SourceGlobalPosition = vec + vec2.NormalizedCopy() * 40f;
						this._launchFlightData.GlobalVelocity = (this._launchFlightData.SourceGlobalPosition - sourceGlobalPosition) / dt;
					}
					if (this._launchFlightData.IsUnderWater)
					{
						this._launchFlightData.SourceGlobalPosition.z = Math.Min(this.AttachmentSource.Scene.GetWaterLevelAtPosition(this._launchFlightData.SourceGlobalPosition.AsVec2, true, false), this._launchFlightData.SourceGlobalPosition.z);
					}
					else if (this.AttachmentSource.Scene.GetWaterLevelAtPosition(this._launchFlightData.SourceGlobalPosition.AsVec2, true, false) > this._launchFlightData.SourceGlobalPosition.z)
					{
						this._launchFlightData.IsUnderWater = true;
					}
					if (this._currentRopeLength <= 0f)
					{
						if (!this._launchFlightData.IsUnderWater)
						{
							this._ropeThrownTimer -= dt * 0.8f;
						}
						float num = MathF.Clamp(MathF.Pow(this._ropeThrownTimer / this._launchFlightData.Time, 1.3f), 0f, 1f);
						if (num >= 1f)
						{
							this._currentRopeLength = globalPosition.Distance(this._launchFlightData.SourceGlobalPosition);
							this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(globalPosition, this._launchFlightData.SourceGlobalPosition);
							Vec3 vec2 = this._launchFlightData.SourceGlobalPosition - globalPosition;
							this._hookGlobalFrame.rotation.f = vec2.NormalizedCopy();
							vec2 = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
							this._hookGlobalFrame.rotation.s = vec2.NormalizedCopy();
							this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
							this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
							return;
						}
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, this._launchFlightData.SourceGlobalPosition, this._launchFlightData.AngleDegree - num * (this._launchFlightData.AngleDegree - ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(globalPosition, this._launchFlightData.SourceGlobalPosition) - 0.1f));
						return;
					}
					else
					{
						this._currentRopeLength -= dt * 4f;
						Vec3 vec3 = globalPosition;
						Vec3 vec2 = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._launchFlightData.SourceGlobalPosition = vec3 + vec2.NormalizedCopy() * this._currentRopeLength;
						this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(globalPosition, this._launchFlightData.SourceGlobalPosition);
						vec2 = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._hookGlobalFrame.rotation.f = vec2.NormalizedCopy();
						vec2 = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
						this._hookGlobalFrame.rotation.s = vec2.NormalizedCopy();
						this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
						this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
						if (this._currentRopeLength <= 0f)
						{
							this._currentRopeLength = 0f;
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
							return;
						}
					}
				}
				else
				{
					float num2 = this._launchFlightData.AngleDegree - this._ropeThrownTimer * 5f;
					if (this._launchFlightData.Time > 0f)
					{
						MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
						Vec3 vec2 = this.AttachmentTarget.HookAttachLocalPosition;
						Vec3 vec4 = globalFrame.TransformToParent(ref vec2);
						Vec3 vec5 = vec4 + this._launchFlightData.GlobalPositionError;
						if (this._ropeThrownTimer < this._launchFlightData.Time)
						{
							Vec3 vec6 = this.GetLaunchProjectileCurrentGlobalPosition(this._ropeThrownTimer);
							vec6 += vec5 - this._launchFlightData.TargetGlobalPosition;
							this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, vec6, num2);
							return;
						}
						float num3 = MathF.Clamp(MathF.Pow((this._ropeThrownTimer - this._launchFlightData.Time) / this._launchFlightData.Time, 1.3f), 0f, 1f);
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, vec5, num2 - num3 * (num2 - ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(globalPosition, vec5) - 0.1f));
						if (num3 >= 1f)
						{
							this.InitializeShipAttachmentJoint(globalPosition, vec4, false);
							return;
						}
					}
					else
					{
						Vec3 launchProjectileCurrentGlobalPosition = this.GetLaunchProjectileCurrentGlobalPosition(this._ropeThrownTimer);
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, launchProjectileCurrentGlobalPosition, num2);
						if (this.AttachmentSource.Scene.GetWaterLevelAtPosition(launchProjectileCurrentGlobalPosition.AsVec2, true, false) > launchProjectileCurrentGlobalPosition.z)
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = this._launchFlightData.GlobalVelocity + MBGlobals.GravitationalAcceleration * this._ropeThrownTimer;
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._launchFlightData.IsUnderWater = true;
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_water_splash", ref launchProjectileCurrentGlobalPosition);
							return;
						}
						if (launchProjectileCurrentGlobalPosition.DistanceSquared(globalPosition) > 1600f)
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = new Vec3(0f, 0f, this._launchFlightData.GlobalVelocity.z - 9.806f * this._ropeThrownTimer, -1f);
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_to_attach", ref launchProjectileCurrentGlobalPosition);
							return;
						}
						WeakGameEntity attachmentSourceHolderEntity = this.AttachmentSource.GameEntity.Parent;
						IEnumerable<WeakGameEntity> enumerable = from x in Mission.Current.GetActiveEntitiesWithScriptComponentOfType<ShipAttachmentPointMachine>()
						where x.Parent != attachmentSourceHolderEntity
						select x;
						ShipAttachmentPointMachine shipAttachmentPointMachine = null;
						float num4 = float.MaxValue;
						foreach (WeakGameEntity weakGameEntity in enumerable)
						{
							ShipAttachmentPointMachine firstScriptOfType = weakGameEntity.GetFirstScriptOfType<ShipAttachmentPointMachine>();
							if (firstScriptOfType.CurrentAttachment == null)
							{
								ShipAttachmentMachine linkedAttachmentMachine = firstScriptOfType.LinkedAttachmentMachine;
								if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
								{
									MatrixFrame globalFrame = weakGameEntity.GetGlobalFrame();
									Vec3 vec2 = firstScriptOfType.HookAttachLocalPosition;
									if (launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(ref vec2)) < 9f)
									{
										Vec3 f = firstScriptOfType.GameEntity.GetGlobalFrame().rotation.f;
										Vec3 vec7 = launchProjectileCurrentGlobalPosition;
										globalFrame = weakGameEntity.GetGlobalFrame();
										Vec3 hookAttachLocalPosition = firstScriptOfType.HookAttachLocalPosition;
										if (Vec3.DotProduct(f, vec7 - globalFrame.TransformToParent(ref hookAttachLocalPosition)) < 0f && ShipAttachmentMachine.ComputePotentialAttachmentValue(this.AttachmentSource, firstScriptOfType, false, true, true) > 0f)
										{
											shipAttachmentPointMachine = firstScriptOfType;
											globalFrame = weakGameEntity.GetGlobalFrame();
											vec2 = firstScriptOfType.HookAttachLocalPosition;
											num4 = launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(ref vec2));
											break;
										}
									}
								}
							}
						}
						if (shipAttachmentPointMachine != null)
						{
							Vec3 vec2;
							MatrixFrame globalFrame;
							foreach (WeakGameEntity weakGameEntity2 in enumerable)
							{
								ShipAttachmentPointMachine firstScriptOfType2 = weakGameEntity2.GetFirstScriptOfType<ShipAttachmentPointMachine>();
								if (firstScriptOfType2.CurrentAttachment == null)
								{
									ShipAttachmentMachine linkedAttachmentMachine2 = firstScriptOfType2.LinkedAttachmentMachine;
									if (((linkedAttachmentMachine2 != null) ? linkedAttachmentMachine2.CurrentAttachment : null) == null)
									{
										globalFrame = weakGameEntity2.GetGlobalFrame();
										vec2 = firstScriptOfType2.HookAttachLocalPosition;
										if (launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(ref vec2)) < num4 && ShipAttachmentMachine.ComputePotentialAttachmentValue(this.AttachmentSource, firstScriptOfType2, false, true, true) > 0f)
										{
											shipAttachmentPointMachine = firstScriptOfType2;
											globalFrame = weakGameEntity2.GetGlobalFrame();
											vec2 = firstScriptOfType2.HookAttachLocalPosition;
											num4 = launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(ref vec2));
										}
									}
								}
							}
							shipAttachmentPointMachine.AssignConnection(this);
							this.AttachmentTarget = shipAttachmentPointMachine;
							this.UpdateAttachmentMachineEntityVisibilities(this._state);
							this._launchFlightData.Time = this._ropeThrownTimer;
							globalFrame = shipAttachmentPointMachine.GameEntity.GetGlobalFrame();
							vec2 = shipAttachmentPointMachine.HookAttachLocalPosition;
							Vec3 vec8 = globalFrame.TransformToParent(ref vec2);
							this._launchFlightData.GlobalPositionError = launchProjectileCurrentGlobalPosition - vec8;
							if ((this.AttachmentSource.PilotStandingPoint.UserAgent != null && this.AttachmentSource.PilotStandingPoint.UserAgent.IsMainAgent) || (this.AttachmentSource.PilotStandingPoint.UserAgent == null && this.AttachmentSource.PilotStandingPoint.PreviousUserAgent != null && this.AttachmentSource.PilotStandingPoint.PreviousUserAgent.IsMainAgent))
							{
								this._hookAttachSoundAlreadyTriggered = SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_attach", ref vec8, "isPlayer", 1f);
							}
						}
						if (this.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsWithState(this.AttachmentSource, this.AttachmentTarget, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected))
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = new Vec3(0f, 0f, this._launchFlightData.GlobalVelocity.z - 9.806f * this._ropeThrownTimer, -1f);
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_to_attach", ref launchProjectileCurrentGlobalPosition);
						}
					}
				}
			}

			// Token: 0x0600190B RID: 6411 RVA: 0x000A5000 File Offset: 0x000A3200
			public void OnFixedTick(float fixedDt)
			{
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					this.ShipAttachmentJoint.OnFixedTick(fixedDt, this, ref this._currentRopeLength);
				}
				if ((this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && this.CommittedAgentCount > 0f && this.CommittedTotalMass > 0f && this.CommittedWeightedPosition != Vec3.Zero)
				{
					Vec3 vec = this.CommittedWeightedPosition / this.CommittedTotalMass;
					if (vec.DistanceSquared(this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin) < 25f)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick();
						Vec3 vec2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin - globalFrameImpreciseForFixedTick.origin;
						float num = vec2.Normalize();
						Vec3 vec3 = vec - globalFrameImpreciseForFixedTick.origin;
						float num2 = Vec3.DotProduct(vec2, vec3) / num;
						MissionShip ownerShip = this.AttachmentSource.OwnerShip;
						MissionShip ownerShip2 = this.AttachmentSource.OwnerShip;
						Vec3 vec4 = ownerShip.GameEntity.GetBodyWorldTransform().TransformToLocal(ref vec);
						Vec3 vec5 = ownerShip2.GameEntity.GetBodyWorldTransform().TransformToLocal(ref vec);
						float stepAgentWeightMultiplier = ownerShip.Physics.PhysicsParameters.StepAgentWeightMultiplier;
						float stepAgentWeightMultiplier2 = ownerShip2.Physics.PhysicsParameters.StepAgentWeightMultiplier;
						Vec3 vec6 = this.CommittedTotalMass * MBGlobals.GravitationalAcceleration;
						NavalPhysics physics = ownerShip.Physics;
						Vec3 vec7 = vec6 * ((1f - num2) * stepAgentWeightMultiplier);
						physics.ApplyGlobalForceAtLocalPos(vec4, vec7, 0);
						NavalPhysics physics2 = ownerShip2.Physics;
						vec7 = vec6 * (num2 * stepAgentWeightMultiplier2);
						physics2.ApplyGlobalForceAtLocalPos(vec5, vec7, 0);
					}
				}
				this.ClearCommittedAgentInformation();
			}

			// Token: 0x0600190C RID: 6412 RVA: 0x000A51E4 File Offset: 0x000A33E4
			private void ArrangeBarrier(GameEntity barrier, Vec3 startPosition, Vec3 endPosition, float height)
			{
				MatrixFrame matrixFrame;
				matrixFrame.origin = Vec3.Zero;
				matrixFrame.rotation = Mat3.Identity;
				Vec3[] sideBarrierQuadsCached = this._sideBarrierQuadsCached;
				int num = 0;
				Vec3 vec = startPosition + new Vec3(0f, 0f, height, -1f);
				sideBarrierQuadsCached[num] = matrixFrame.TransformToLocal(ref vec);
				Vec3[] sideBarrierQuadsCached2 = this._sideBarrierQuadsCached;
				int num2 = 1;
				vec = endPosition + new Vec3(0f, 0f, height, -1f);
				sideBarrierQuadsCached2[num2] = matrixFrame.TransformToLocal(ref vec);
				this._sideBarrierQuadsCached[2] = matrixFrame.TransformToLocal(ref endPosition);
				this._sideBarrierQuadsCached[3] = matrixFrame.TransformToLocal(ref startPosition);
				GameEntityPhysicsExtensions.ReplacePhysicsBodyWithQuadPhysicsBody(barrier, this._sideBarriersQuadPinnedPointer, 4, this._woodPhysicsMaterialCached, 272, this._sideBarriersIndicesPinnedPointer, 6);
				barrier.SetGlobalFrame(ref matrixFrame, true);
			}

			// Token: 0x0600190D RID: 6413 RVA: 0x000A52C0 File Offset: 0x000A34C0
			private void ConnectBridge()
			{
				for (int i = 0; i < 4; i++)
				{
					string text = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, text, MatrixFrame.Identity, true, "");
					this._bridge.AddChild(gameEntity, false);
					this._targetSafetyPlanks.Add(gameEntity);
				}
				for (int j = 0; j < 4; j++)
				{
					string text2 = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity2 = GameEntity.Instantiate(Mission.Current.Scene, text2, MatrixFrame.Identity, true, "");
					this._bridge.AddChild(gameEntity2, false);
					this._sourceSafetyPlanks.Add(gameEntity2);
				}
				this._bridgeNavmeshId = Mission.Current.GetNextDynamicNavMeshIdStart();
				this._navMeshBridge = GameEntity.Instantiate(Mission.Current.Scene, "ship_connection_nav_mesh_plank", MatrixFrame.Identity, true, "");
				this._navMeshBridgeNavMeshHolder = this._navMeshBridge.GetFirstChildEntityWithTag("navmesh_holder");
				this._navMeshBridgeNavMeshHolder.CreateAndAddScriptComponent("ShipBridgeNavmeshHolder", true);
				this._shipBridgeNavmeshHolder = this._navMeshBridgeNavMeshHolder.GetFirstScriptOfType<ShipAttachmentMachine.ShipBridgeNavmeshHolder>();
				this._shipBridgeNavmeshHolder.Initialize(this._bridgeNavmeshId, this.AttachmentSource);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected);
				this.ArrangePlanksMT();
				this.ArrangePlanks();
				this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
				this.AddRopesToBridge();
				this._bridge.CreateAndAddScriptComponent("ShipBridge", true);
				this._shipBridgeNavmeshHolder.GameEntity.UpdateAttachedNavigationMeshFaces();
				this._bridgeSwapTimer.Reset(Mission.Current.CurrentTime, 0.05f);
				this._faceSwapSideOneDone = false;
				this._faceSwapSideTwoDone = false;
				this.ShipIslandsConnected = false;
				this.AttachmentSource.OwnerShip.ShipsLogic.OnShipsConnected(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
			}

			// Token: 0x0600190E RID: 6414 RVA: 0x000A54B0 File Offset: 0x000A36B0
			private void SetShieldsVisibility(bool visible)
			{
				MBReadOnlyList<ShipShieldComponent> shields = this.AttachmentSource.OwnerShip.Shields;
				if (shields.Count > 0)
				{
					Vec3 origin = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
					foreach (ShipShieldComponent shipShieldComponent in shields)
					{
						if (shipShieldComponent.GameEntity.IsValid)
						{
							if (visible)
							{
								shipShieldComponent.DeregisterRampEntityDisablingShield(this.AttachmentSource.ConnectionClipPlaneEntity);
							}
							else
							{
								Vec3 origin2 = shipShieldComponent.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
								if (origin2.DistanceSquared(origin) < 3f)
								{
									shipShieldComponent.RegisterRampEntityDisablingShield(this.AttachmentSource.ConnectionClipPlaneEntity);
								}
							}
						}
					}
				}
				if (this.AttachmentTarget != null)
				{
					MBReadOnlyList<ShipShieldComponent> shields2 = this.AttachmentTarget.OwnerShip.Shields;
					if (shields2.Count > 0)
					{
						Vec3 origin3 = this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						foreach (ShipShieldComponent shipShieldComponent2 in shields2)
						{
							if (shipShieldComponent2.GameEntity.IsValid)
							{
								if (visible)
								{
									shipShieldComponent2.DeregisterRampEntityDisablingShield(this.AttachmentTarget.ConnectionClipPlaneEntity);
								}
								else
								{
									Vec3 origin4 = shipShieldComponent2.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
									if (origin4.DistanceSquared(origin3) < 3f)
									{
										shipShieldComponent2.RegisterRampEntityDisablingShield(this.AttachmentTarget.ConnectionClipPlaneEntity);
									}
								}
							}
						}
					}
				}
			}

			// Token: 0x0600190F RID: 6415 RVA: 0x000A5664 File Offset: 0x000A3864
			private void ArrangeNavmeshBridgeSideBarriersAndVFoldQuads()
			{
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 s = globalFrame.rotation.s;
				s.Normalize();
				Vec3 s2 = globalFrame2.rotation.s;
				s2.Normalize();
				Vec3 vec = globalFrame2.origin - s2 * this._plankHorizontalSize * 0.5f;
				Vec3 vec2 = globalFrame2.origin + s2 * this._plankHorizontalSize * 0.5f;
				Vec3 vec3 = globalFrame.origin + s * this._plankHorizontalSize * 0.5f;
				Vec3 vec4 = globalFrame.origin - s * this._plankHorizontalSize * 0.5f;
				Vec3 vec5 = vec - vec3;
				vec5.Normalize();
				Vec3 vec6 = vec2 - vec4;
				vec6.Normalize();
				vec += vec5 * 0.05f;
				vec2 += vec6 * 0.05f;
				vec3 -= vec5 * 0.05f;
				vec4 -= vec6 * 0.05f;
				this.ArrangeBarrier(this.AttachmentSource.BarrierSource, vec2, vec4, 6f);
				this.ArrangeBarrier(this.AttachmentSource.BarrierTarget, vec3, vec, 6f);
				this.ArrangeVFoldQuads(vec3, vec4, vec2, vec);
				this.ArrangeNavMeshBridge(vec3, vec4, vec, vec2);
			}

			// Token: 0x06001910 RID: 6416 RVA: 0x000A5808 File Offset: 0x000A3A08
			private void ArrangeVFoldQuads(Vec3 leftSource, Vec3 rightSource, Vec3 rightTarget, Vec3 leftTarget)
			{
				Vec3 vec = (rightSource - leftSource).NormalizedCopy();
				Vec3 vec2 = (leftTarget - leftSource).NormalizedCopy();
				Vec3 vec3 = (rightTarget - rightSource).NormalizedCopy();
				Vec3 vec4 = (leftSource - rightSource).NormalizedCopy();
				Vec3 vec5 = Vec3.CrossProduct(vec, vec2);
				Vec3 vec6 = Vec3.CrossProduct(vec3, vec4);
				Vec3 vec7 = (vec5 + vec6) * 1.5f;
				vec7.Normalize();
				Vec3 vec8 = (leftSource + leftTarget) * 0.5f + vec7 * 0.65f;
				Vec3 vec9 = (rightSource + rightTarget) * 0.5f + vec7 * 0.65f;
				MatrixFrame matrixFrame;
				matrixFrame.origin = Vec3.Zero;
				matrixFrame.rotation = Mat3.Identity;
				this._vFoldQuadsCached[0] = leftSource;
				this._vFoldQuadsCached[1] = vec8;
				this._vFoldQuadsCached[2] = vec9;
				this._vFoldQuadsCached[3] = rightSource;
				GameEntityPhysicsExtensions.ReplacePhysicsBodyWithQuadPhysicsBody(this.AttachmentSource.VFoldSource, this._vFoldQuadPinnedPointer, 4, this._defaultPhysicsMaterialCached, 2097168, this._vFoldIndicesPinnedPointer, 6);
				this.AttachmentSource.VFoldSource.SetGlobalFrame(ref matrixFrame, true);
				this._vFoldQuadsCached[0] = leftTarget;
				this._vFoldQuadsCached[1] = rightTarget;
				this._vFoldQuadsCached[2] = vec9;
				this._vFoldQuadsCached[3] = vec8;
				GameEntityPhysicsExtensions.ReplacePhysicsBodyWithQuadPhysicsBody(this.AttachmentSource.VFoldTarget, this._vFoldQuadPinnedPointer, 4, this._defaultPhysicsMaterialCached, 2097168, this._vFoldIndicesPinnedPointer, 6);
				this.AttachmentSource.VFoldTarget.SetGlobalFrame(ref matrixFrame, true);
			}

			// Token: 0x06001911 RID: 6417 RVA: 0x000A59C8 File Offset: 0x000A3BC8
			private void StartBridgeThrowAnimation()
			{
				this._targetSafetyPlanks.Clear();
				this._sourceSafetyPlanks.Clear();
				this._bridgeFlightData.DtSinceFlightStart = 0f;
				this._bridgeFlightData.CurveLerpVelocity = 0f;
				this._bridgeFlightData.CurveLerpValue = 0f;
				this._bridgeFlightData.ThrowFinishValue = 7f;
				this._currentRopeLength = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin.Distance(this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
			}

			// Token: 0x06001912 RID: 6418 RVA: 0x000A5A6C File Offset: 0x000A3C6C
			private void TickThrownBridge(float dt)
			{
				Vec3 origin = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
				Vec3 origin2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
				float launchSpeed = 10.327f;
				float num = ShipAttachmentMachine.ShipAttachment.CalculateLaunchAngleDegree(origin, origin2, launchSpeed);
				if (num == -3.4028235E+38f)
				{
					num = MathF.Clamp(num, MathF.Min(44.9999f, ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(origin, origin2) + 0.1f), 45f);
				}
				ValueTuple<Vec3, float> valueTuple = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityAndTime(origin, origin2, num);
				this._bridgeFlightData.CurrentFrameInitialVelocity = valueTuple.Item1;
				this._bridgeFlightData.CurrentFrameTotalLightTime = valueTuple.Item2;
				this._bridgeFlightData.DtSinceFlightStart = this._bridgeFlightData.DtSinceFlightStart + dt;
				this._bridgeFlightData.CurveLerpVelocity = this._bridgeFlightData.CurveLerpVelocity + dt * 3f;
				if (this._bridgeFlightData.CurrentFrameTotalLightTime <= this._bridgeFlightData.DtSinceFlightStart)
				{
					this._bridgeFlightData.CurveLerpValue = this._bridgeFlightData.CurveLerpValue + this._bridgeFlightData.CurveLerpVelocity * dt;
					if (this._bridgeFlightData.CurveLerpValue > this._bridgeFlightData.ThrowFinishValue)
					{
						this.ConnectBridge();
						return;
					}
				}
				this.ArrangePlanksMT();
				this.ArrangePlanks();
			}

			// Token: 0x06001913 RID: 6419 RVA: 0x000A5B94 File Offset: 0x000A3D94
			private void SetOarsAvailability(bool value)
			{
				Vec3 origin = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
				foreach (ShipOarMachine shipOarMachine in this.AttachmentSource.OwnerShip.LeftSideShipOarMachines)
				{
					if (value)
					{
						shipOarMachine.DeregisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
					}
					else
					{
						Vec3 origin2 = shipOarMachine.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						if (origin2.DistanceSquared(origin) < 9f)
						{
							shipOarMachine.RegisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
						}
					}
				}
				foreach (ShipOarMachine shipOarMachine2 in this.AttachmentSource.OwnerShip.RightSideShipOarMachines)
				{
					if (value)
					{
						shipOarMachine2.DeregisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
					}
					else
					{
						Vec3 origin3 = shipOarMachine2.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						if (origin3.DistanceSquared(origin) < 9f)
						{
							shipOarMachine2.RegisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
						}
					}
				}
				if (this.AttachmentTarget != null)
				{
					Vec3 origin4 = this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
					foreach (ShipOarMachine shipOarMachine3 in this.AttachmentTarget.OwnerShip.LeftSideShipOarMachines)
					{
						if (value)
						{
							shipOarMachine3.DeregisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
						}
						else
						{
							Vec3 origin5 = shipOarMachine3.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
							if (origin5.DistanceSquared(origin4) < 9f)
							{
								shipOarMachine3.RegisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine4 in this.AttachmentTarget.OwnerShip.RightSideShipOarMachines)
					{
						if (value)
						{
							shipOarMachine4.DeregisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
						}
						else
						{
							Vec3 origin6 = shipOarMachine4.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
							if (origin6.DistanceSquared(origin4) < 9f)
							{
								shipOarMachine4.RegisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
							}
						}
					}
				}
			}

			// Token: 0x06001914 RID: 6420 RVA: 0x000A5E30 File Offset: 0x000A4030
			private void AddRopesToBridge()
			{
				int numberOfPlanksNeeded = this._numberOfPlanksNeeded;
				int num = (int)((float)this._numberOfPlanksNeeded * 0.16f + MBRandom.RandomFloat * (float)this._numberOfPlanksNeeded * 0.16f);
				for (int i = 0; i < num; i++)
				{
					ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment = default(ShipAttachmentMachine.ShipAttachment.RopeSegment);
					int num2 = 1 + MBRandom.RandomInt(3);
					int num3 = this._numberOfPlanksNeeded - 5;
					ropeSegment.StartSegmentIndex = (int)(3f + MBRandom.RandomFloat * (float)(num3 - 3));
					ropeSegment.EndSegmentIndex = ropeSegment.StartSegmentIndex + num2;
					ropeSegment.SideStartShift = MBRandom.RandomFloat - 0.5f;
					ropeSegment.SideEndShift = MBRandom.RandomFloat - 0.5f;
					if (ropeSegment.StartSegmentIndex < ropeSegment.EndSegmentIndex && ropeSegment.StartSegmentIndex > 0 && ropeSegment.EndSegmentIndex > 0 && ropeSegment.StartSegmentIndex < this._numberOfPlanksNeeded && ropeSegment.EndSegmentIndex < this._numberOfPlanksNeeded)
					{
						GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, "simple_rope_nested", MatrixFrame.Identity, true, "");
						this._bridge.AddChild(gameEntity, false);
						ropeSegment.ParentEntity = gameEntity;
						ropeSegment.ParentEntity.SetDoNotCheckVisibility(true);
						ropeSegment.RopeStart = gameEntity.GetFirstChildEntityWithTag("simple_rope_start");
						ropeSegment.RopeEnd = gameEntity.GetFirstChildEntityWithTag("simple_rope_end");
						if (ropeSegment.RopeStart != null && ropeSegment.RopeEnd != null)
						{
							NavalDLC.Missions.Objects.RopeSegment firstScriptOfType = ropeSegment.RopeStart.GetFirstScriptOfType<NavalDLC.Missions.Objects.RopeSegment>();
							if (firstScriptOfType != null)
							{
								firstScriptOfType.SetAsFixedEntity();
								firstScriptOfType.SetRuntimeLooseMultiplier(2f);
							}
							this._ropes.Add(ropeSegment);
							if (MBRandom.RandomFloat > 0.6f)
							{
								int num4 = MBRandom.RandomInt(1, 2);
								for (int j = 0; j < num4; j++)
								{
									string text = ShipAttachmentMachine.ShipAttachment._ropeClothFragmentPrefabList[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._ropeClothFragmentPrefabList.Count - 1)];
									GameEntity gameEntity2 = GameEntity.Instantiate(Mission.Current.Scene, text, MatrixFrame.Identity, true, "");
									ropeSegment.RopeStart.AddChild(gameEntity2, false);
								}
							}
						}
					}
				}
			}

			// Token: 0x06001915 RID: 6421 RVA: 0x000A6058 File Offset: 0x000A4258
			private void ArrangeNavMeshBridge(Vec3 leftSource, Vec3 rightSource, Vec3 leftTarget, Vec3 rightTarget)
			{
				if (this._navMeshBridge == null || this.AttachmentSource == null || this.AttachmentTarget == null)
				{
					return;
				}
				Vec3 globalPosition = this.AttachmentSource.GameEntity.GlobalPosition;
				Vec3 globalPosition2 = this.AttachmentTarget.GameEntity.GlobalPosition;
				globalPosition.Distance(globalPosition2);
				MatrixFrame matrixFrame = MatrixFrame.CenterFrameOfTwoPoints(ref globalPosition, ref globalPosition2, Vec3.Up);
				matrixFrame.origin.z = matrixFrame.origin.z + 1.1f;
				matrixFrame.rotation.Orthonormalize();
				this._navMeshBridge.SetFrame(ref matrixFrame, true);
				this._shipBridgeNavmeshHolder.SetShipBridgeStartEndPositions(leftSource, rightSource, leftTarget, rightTarget);
				bool flag = this.IsNavmeshBridgeEntityUpsideDown();
				if (flag != this._isNavmeshBridgeDisabled)
				{
					this.SetAbilityOfNavmeshBridgeFaces(!flag);
					this._isNavmeshBridgeDisabled = flag;
				}
			}

			// Token: 0x06001916 RID: 6422 RVA: 0x000A6128 File Offset: 0x000A4328
			public void Destroy()
			{
				if (this._bridgeCreated)
				{
					if (this._faceSwapSideOneDone || this._faceSwapSideTwoDone)
					{
						MissionShip.SeparateShipIslands(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
					}
					if (this._faceSwapSideOneDone)
					{
						Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 1, this.AttachmentTarget.RelatedShipNavmeshOffset + this.AttachmentTarget.OwnerShip.GetDynamicNavmeshIdStart(), this._bridgeNavmeshId + 3, true);
						this._faceSwapSideOneDone = false;
					}
					if (this._faceSwapSideTwoDone)
					{
						Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 2, this.AttachmentSource.RelatedShipNavmeshOffset + this.AttachmentSource.OwnerShip.GetDynamicNavmeshIdStart(), this._bridgeNavmeshId + 4, true);
						this._faceSwapSideTwoDone = false;
					}
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/bridge_fall", ref this.AttachmentSource.PlankBridgePhysicsEntity.GetGlobalFrame().origin);
				}
				this.AttachmentSource.CurrentAttachment = null;
				ShipAttachmentPointMachine attachmentTarget = this.AttachmentTarget;
				if (attachmentTarget != null)
				{
					attachmentTarget.AssignConnection(null);
				}
				if (this._planks != null)
				{
					foreach (GameEntity gameEntity in this._planks)
					{
						gameEntity.Remove(78);
					}
					this._planks = null;
				}
				if (this._targetSafetyPlanks != null)
				{
					foreach (GameEntity gameEntity2 in this._targetSafetyPlanks)
					{
						gameEntity2.Remove(35);
					}
					this._targetSafetyPlanks = null;
				}
				if (this._sourceSafetyPlanks != null)
				{
					foreach (GameEntity gameEntity3 in this._sourceSafetyPlanks)
					{
						gameEntity3.Remove(35);
					}
					this._sourceSafetyPlanks = null;
				}
				if (this._navMeshBridge != null)
				{
					this._navMeshBridge.Remove(78);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 1, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 2, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 3, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 4, false);
					this._navMeshBridge = null;
				}
				this.AttachmentSource.SetConnectionPhysicsEntitiesVisibility(false);
				if (this._ropes != null)
				{
					foreach (ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment in this._ropes)
					{
						ropeSegment.ParentEntity.Remove(45);
					}
					this._ropes = null;
				}
				if (this._bridge != null)
				{
					this._bridge.Remove(78);
					this._bridge = null;
				}
				this._bridgeCurveLinearAccessCache = null;
				if (this._currentFramePlankPhysicsVerticesPinnedPointer != UIntPtr.Zero)
				{
					this._currentFramePlankPhysicsVerticesPinnedGCHandler.Free();
					this._currentFramePlankPhysicsVerticesPinnedPointer = UIntPtr.Zero;
				}
				if (this._currentFramePlankPhysicsIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._currentFramePlankPhysicsIndicesPinnedGCHandler.Free();
					this._currentFramePlankPhysicsIndicesPinnedPointer = UIntPtr.Zero;
				}
				if (this._sideBarriersQuadPinnedPointer != UIntPtr.Zero)
				{
					this._sideBarriersQuadPinnedGCHandler.Free();
					this._sideBarriersQuadPinnedPointer = UIntPtr.Zero;
				}
				if (this._sideBarriersIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._sideBarriersIndicesPinnedGCHandler.Free();
					this._sideBarriersIndicesPinnedPointer = UIntPtr.Zero;
				}
				if (this._vFoldQuadPinnedPointer != UIntPtr.Zero)
				{
					this._vFoldQuadPinnedGCHandler.Free();
					this._vFoldQuadPinnedPointer = UIntPtr.Zero;
				}
				if (this._vFoldIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._vFoldIndicesPinnedGCHandler.Free();
					this._vFoldIndicesPinnedPointer = UIntPtr.Zero;
				}
			}

			// Token: 0x06001917 RID: 6423 RVA: 0x000A6554 File Offset: 0x000A4754
			private Vec3 GetCurvePositionFromLength(float currentLength)
			{
				int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), ShipAttachmentMachine.ShipAttachment._cacheCompareDelegate);
				if (num >= 0)
				{
					return this._bridgeCurveLinearAccessCache[num].Value;
				}
				int num2 = ~num;
				int num3 = num2 - 1;
				KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num3];
				KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num2];
				float num4 = (currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key);
				return Vec3.Lerp(keyValuePair.Value, keyValuePair2.Value, num4);
			}

			// Token: 0x06001918 RID: 6424 RVA: 0x000A65E8 File Offset: 0x000A47E8
			private void SetRopeMeshParams(Mesh ropeMesh, Vec3 start, Vec3 end, float length)
			{
				if (ropeMesh != null)
				{
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.s = start;
					identity.origin = end;
					ropeMesh.SetAdditionalBoneFrame(0, ref identity);
					MatrixFrame identity2 = MatrixFrame.Identity;
					ropeMesh.SetAdditionalBoneFrame(1, ref identity2);
					Vec3 vectorArgument = ropeMesh.GetVectorArgument();
					vectorArgument.x = length;
					vectorArgument.y = 25.9f;
					vectorArgument.z = 1f;
					ropeMesh.SetVectorArgument(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
				}
			}

			// Token: 0x06001919 RID: 6425 RVA: 0x000A6677 File Offset: 0x000A4877
			private static Vec3 GetPositionAtProjectileCurveProgress(in Vec3 globalVelocity, in Vec3 sourceGlobalPosition, float time, float progressInterval)
			{
				time *= progressInterval;
				return sourceGlobalPosition + globalVelocity * time + 0.5f * MBGlobals.GravitationalAcceleration * time * time;
			}

			// Token: 0x0600191A RID: 6426 RVA: 0x000A66B8 File Offset: 0x000A48B8
			private void SetAbilityOfNavmeshBridgeFaces(bool enable)
			{
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 1, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 2, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 3, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 4, enable);
			}

			// Token: 0x0600191B RID: 6427 RVA: 0x000A6740 File Offset: 0x000A4940
			private bool IsNavmeshBridgeEntityUpsideDown()
			{
				return this._navMeshBridge.GetGlobalFrame().rotation.u.z <= 0.35f;
			}

			// Token: 0x0600191C RID: 6428 RVA: 0x000A6766 File Offset: 0x000A4966
			private void AddNewClipPlaneIntersectionPoint(ref int numberOfValidVertices, in Vec3 currentCorner)
			{
				if (numberOfValidVertices < 5)
				{
					this._registeredVerticesAfterPhysicsClipPlaneIntersection[numberOfValidVertices] = currentCorner;
					numberOfValidVertices++;
				}
			}

			// Token: 0x0600191D RID: 6429 RVA: 0x000A6788 File Offset: 0x000A4988
			private void ArrangePlankPhysicsWithClipPlanes(Vec3[] quadVerticesCCW, MatrixFrame firstClipFrame, MatrixFrame secondClipFrame)
			{
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[0] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[1] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[2] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[3] = 0;
				int num = 0;
				bool flag = false;
				for (int i = 0; i < 4; i++)
				{
					Vec3 vec = quadVerticesCCW[i];
					int num2 = (i + 1) % 4;
					Vec3 vec2 = quadVerticesCCW[num2];
					if (MBMath.PointLiesAheadOfPlane(ref firstClipFrame.rotation.f, ref firstClipFrame.origin, ref vec))
					{
						Vec3 vec3 = vec2 - vec;
						float num3 = vec3.Normalize();
						Vec3 vec4 = -firstClipFrame.rotation.f;
						float num4;
						if (MBMath.GetRayPlaneIntersectionPoint(ref vec4, ref firstClipFrame.origin, ref vec, ref vec3, ref num4) && num4 < num3)
						{
							Vec3 vec5 = vec + vec3 * num4;
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] = 1;
							}
							this.AddNewClipPlaneIntersectionPoint(ref num, vec5);
							flag = true;
						}
						else
						{
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] = 1;
							}
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec2);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] = 1;
							}
						}
					}
					else
					{
						flag = true;
						Vec3 vec6 = vec - vec2;
						float num5 = vec6.Normalize();
						Vec3 vec4 = -firstClipFrame.rotation.f;
						float num6;
						if (MBMath.GetRayPlaneIntersectionPoint(ref vec4, ref firstClipFrame.origin, ref vec2, ref vec6, ref num6) && num6 < num5)
						{
							Vec3 vec7 = vec2 + vec6 * num6;
							this.AddNewClipPlaneIntersectionPoint(ref num, vec7);
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec2);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] = 1;
							}
						}
					}
				}
				if (!flag)
				{
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[0] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[1] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[2] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[3] = 0;
					num = 0;
					for (int j = 0; j < 4; j++)
					{
						Vec3 vec8 = quadVerticesCCW[j];
						int num7 = (j + 1) % 4;
						Vec3 vec9 = quadVerticesCCW[num7];
						if (MBMath.PointLiesAheadOfPlane(ref secondClipFrame.rotation.f, ref secondClipFrame.origin, ref vec8))
						{
							Vec3 vec10 = vec9 - vec8;
							float num8 = vec10.Normalize();
							Vec3 vec4 = -secondClipFrame.rotation.f;
							float num9;
							if (MBMath.GetRayPlaneIntersectionPoint(ref vec4, ref secondClipFrame.origin, ref vec8, ref vec10, ref num9) && num9 < num8)
							{
								Vec3 vec11 = vec8 + vec10 * num9;
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec8);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] = 1;
								}
								this.AddNewClipPlaneIntersectionPoint(ref num, vec11);
							}
							else
							{
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec8);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] = 1;
								}
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec9);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] = 1;
								}
							}
						}
						else
						{
							Vec3 vec12 = vec8 - vec9;
							float num10 = vec12.Normalize();
							Vec3 vec4 = -secondClipFrame.rotation.f;
							float num11;
							if (MBMath.GetRayPlaneIntersectionPoint(ref vec4, ref secondClipFrame.origin, ref vec9, ref vec12, ref num11) && num11 < num10)
							{
								Vec3 vec13 = vec9 + vec12 * num11;
								this.AddNewClipPlaneIntersectionPoint(ref num, vec13);
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec9);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] = 1;
								}
							}
						}
					}
				}
				if (num >= 3)
				{
					bool flag2 = true;
					for (int k = 0; k < num; k++)
					{
						Vec3 vec14 = this._registeredVerticesAfterPhysicsClipPlaneIntersection[k];
						Vec3 vec15 = this._registeredVerticesAfterPhysicsClipPlaneIntersection[(k + 1) % num];
						if (vec14.DistanceSquared(vec15) < 1E-06f)
						{
							flag2 = false;
							break;
						}
					}
					if (flag2)
					{
						int num12 = 0;
						for (int l = 0; l < num; l++)
						{
							int num13 = this.AddNewVertexToPlankPhysics(this._registeredVerticesAfterPhysicsClipPlaneIntersection[l]);
							if (num13 == -1)
							{
								return;
							}
							if (l == 0)
							{
								num12 = num13;
							}
						}
						int num14 = num - 2;
						for (int m = 0; m < num14; m++)
						{
							this.AddNewIndexToPlankPhysics(num12);
							this.AddNewIndexToPlankPhysics(num12 + m + 1);
							this.AddNewIndexToPlankPhysics(num12 + m + 2);
						}
					}
				}
			}

			// Token: 0x0600191E RID: 6430 RVA: 0x000A6BC8 File Offset: 0x000A4DC8
			private int AddNewVertexToPlankPhysics(Vec3 vertex)
			{
				if (this._currentFramePlankPhysicsVertices.Length > this._currentFramePlankPhysicsVertexCount)
				{
					this._currentFramePlankPhysicsVertices[this._currentFramePlankPhysicsVertexCount] = vertex;
					int currentFramePlankPhysicsVertexCount = this._currentFramePlankPhysicsVertexCount;
					this._currentFramePlankPhysicsVertexCount++;
					return currentFramePlankPhysicsVertexCount;
				}
				return -1;
			}

			// Token: 0x0600191F RID: 6431 RVA: 0x000A6C02 File Offset: 0x000A4E02
			private void AddNewIndexToPlankPhysics(int index)
			{
				if (this._currentFramePlankPhysicsIndices.Length > this._currentFramePlankPhysicsIndexCount)
				{
					this._currentFramePlankPhysicsIndices[this._currentFramePlankPhysicsIndexCount] = index;
					this._currentFramePlankPhysicsIndexCount++;
				}
			}

			// Token: 0x06001920 RID: 6432 RVA: 0x000A6C30 File Offset: 0x000A4E30
			private void TransformCurrentFramePlankPhysicsVerticesToPhysicsEntityLocal(Vec3 physicsEntityGlobalPosition)
			{
				for (int i = 0; i < this._currentFramePlankPhysicsVertices.Length; i++)
				{
					this._currentFramePlankPhysicsVertices[i] -= physicsEntityGlobalPosition;
				}
			}

			// Token: 0x06001921 RID: 6433 RVA: 0x000A6C70 File Offset: 0x000A4E70
			private void SpawnPlankEntities()
			{
				this._bridge = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
				for (int i = this._planks.Count; i < 80; i++)
				{
					string text = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, text, MatrixFrame.Identity, true, "");
					this._bridge.AddChild(gameEntity, false);
					this._planks.Add(gameEntity);
					gameEntity.SetupAdditionalBoneBufferForMeshes(1);
				}
			}

			// Token: 0x06001922 RID: 6434 RVA: 0x000A6D08 File Offset: 0x000A4F08
			private void FillBridgeCurveAccessData(in Vec3 plankTargetOrigin, in Vec3 plankSourceOrigin, in float curvedLength)
			{
				this._bridgeCurveLinearAccessCache[0] = new KeyValuePair<float, Vec3>(0f, plankTargetOrigin);
				Vec3 vec = plankTargetOrigin;
				float num = 0.06666667f;
				float num2 = 0f;
				for (int i = 1; i < 15; i++)
				{
					Vec3 vec2 = NavalDLC.Missions.Objects.RopeSegment.CalculateAutoCurvePosition(plankTargetOrigin, plankSourceOrigin, curvedLength, (float)i * num);
					float num3 = vec2.Distance(vec);
					num2 += num3;
					this._bridgeCurveLinearAccessCache[i] = new KeyValuePair<float, Vec3>(num2, vec2);
					vec = vec2;
				}
				this._bridgeCurveLinearAccessCache[15] = new KeyValuePair<float, Vec3>(curvedLength, plankSourceOrigin);
			}

			// Token: 0x06001923 RID: 6435 RVA: 0x000A6DAC File Offset: 0x000A4FAC
			private void ArrangePlanksMT()
			{
				Vec3 localPosition = (this.AttachmentSource.GameEntity.GetGlobalFrame().origin + this.AttachmentTarget.GameEntity.GetGlobalFrame().origin) * 0.5f;
				this.AttachmentSource.PlankBridgePhysicsEntity.SetLocalPosition(localPosition);
				this._currentFramePlankPhysicsIndexCount = 0;
				this._currentFramePlankPhysicsVertexCount = 0;
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 origin = globalFrame.origin;
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 origin2 = globalFrame2.origin;
				Vec3 f = origin - origin2;
				f.Normalize();
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.f = f;
				identity.rotation.s = f.CrossProductWithUp();
				identity.rotation.s.Normalize();
				identity.rotation.u = Vec3.CrossProduct(identity.rotation.s, identity.rotation.f);
				identity.rotation.u.Normalize();
				float num = origin.Distance(origin2);
				float num2 = 1.035f;
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					float num3 = MathF.Sin(this._bridgeFlightData.CurveLerpVelocity * 3.1415927f);
					float num4 = (this._bridgeFlightData.ThrowFinishValue - this._bridgeFlightData.CurveLerpValue) / this._bridgeFlightData.ThrowFinishValue;
					float num5 = Math.Min((this._bridgeFlightData.CurveLerpValue - 0.5f) * 2f, 1f);
					num2 += num3 * num4 * num5 * 0.028f;
				}
				this._previousNumberOfPlanksNeeded = this._numberOfPlanksNeeded;
				float num6 = num * num2;
				this._numberOfPlanksNeeded = MathF.Max(MathF.Ceiling(num6 / this._plankVerticalSize), 2);
				this._numberOfPlanksNeeded = Math.Min(this._numberOfPlanksNeeded, 80);
				this.FillBridgeCurveAccessData(origin2, origin, num6);
				Vec3 vec = -globalFrame.rotation.s;
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.origin = this.GetCurvePositionFromLength(0f);
				Vec3 curvePositionFromLength = this.GetCurvePositionFromLength(MathF.Min(this._plankVerticalSize, num6));
				identity2.rotation.f = curvePositionFromLength - identity2.origin;
				identity2.rotation.f.Normalize();
				identity2.rotation.f.CrossProductWithUp().Normalize();
				Vec3 s = globalFrame2.rotation.s;
				s.Normalize();
				Vec3 vec2 = Vec3.CrossProduct(globalFrame.rotation.f, vec);
				vec2.Normalize();
				vec = Vec3.CrossProduct(vec2, globalFrame.rotation.f);
				vec.Normalize();
				float num7 = (float)Math.Acos((double)Vec3.DotProduct(vec, s));
				if (Vec3.DotProduct(Vec3.CrossProduct(s, vec), globalFrame.rotation.f) < 0f)
				{
					num7 *= -1f;
				}
				float num8 = num7 / (float)this._numberOfPlanksNeeded;
				Vec3 s2 = s;
				for (int i = 0; i < this._numberOfPlanksNeeded; i++)
				{
					bool visibilityExcludeParents = true;
					GameEntity gameEntity = this._planks[i];
					MatrixFrame matrixFrame = MatrixFrame.Identity;
					matrixFrame.origin = this.GetCurvePositionFromLength(MathF.Min((float)i * this._plankVerticalSize, num6));
					Vec3 curvePositionFromLength2 = this.GetCurvePositionFromLength(MathF.Min((float)(i + 1) * this._plankVerticalSize, num6));
					matrixFrame.rotation.f = curvePositionFromLength2 - matrixFrame.origin;
					if (matrixFrame.rotation.f.LengthSquared > 0f)
					{
						matrixFrame.rotation.f.Normalize();
					}
					else
					{
						matrixFrame.rotation.f = f;
					}
					matrixFrame.rotation.f = matrixFrame.rotation.f * 1.06f;
					matrixFrame.rotation.s = s2;
					matrixFrame.rotation.s.Normalize();
					matrixFrame.rotation.u = Vec3.CrossProduct(matrixFrame.rotation.s, matrixFrame.rotation.f);
					matrixFrame.rotation.u.Normalize();
					MatrixFrame identity3 = MatrixFrame.Identity;
					identity3.rotation.RotateAboutForward(num8);
					gameEntity.SetBoneFrameToAllMeshes(0, ref identity3);
					gameEntity.SetVectorArgument(1f / this._plankVerticalSize, 0f, 0f, 0f);
					s2 = Vec3.Lerp(s, vec, (float)i / (float)this._numberOfPlanksNeeded);
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						MatrixFrame identity4 = MatrixFrame.Identity;
						float time = MathF.Min(this._bridgeFlightData.DtSinceFlightStart, this._bridgeFlightData.CurrentFrameTotalLightTime);
						int num9 = this._numberOfPlanksNeeded - i - 1;
						float progressInterval = (float)num9 / (float)(this._numberOfPlanksNeeded - 1);
						identity4.origin = ShipAttachmentMachine.ShipAttachment.GetPositionAtProjectileCurveProgress(this._bridgeFlightData.CurrentFrameInitialVelocity, origin, time, progressInterval);
						float progressInterval2 = (float)(num9 - 1) / (float)(this._numberOfPlanksNeeded - 1);
						Vec3 positionAtProjectileCurveProgress = ShipAttachmentMachine.ShipAttachment.GetPositionAtProjectileCurveProgress(this._bridgeFlightData.CurrentFrameInitialVelocity, origin, time, progressInterval2);
						identity4.rotation.f = positionAtProjectileCurveProgress - identity4.origin;
						if ((double)identity4.rotation.f.LengthSquared < 0.1)
						{
							visibilityExcludeParents = false;
						}
						else
						{
							identity4.rotation.f.Normalize();
							identity4.rotation.s = identity4.rotation.f.CrossProductWithUp();
							identity4.rotation.s.Normalize();
							identity4.rotation.u = Vec3.CrossProduct(identity4.rotation.s, identity4.rotation.f);
							identity4.rotation.u.Normalize();
						}
						float num10 = Math.Min(this._bridgeFlightData.CurveLerpValue, 1f);
						matrixFrame = MatrixFrame.Lerp(ref identity4, ref matrixFrame, num10);
					}
					gameEntity.SetGlobalFrame(ref matrixFrame, true);
					gameEntity.SetVisibilityExcludeParents(visibilityExcludeParents);
					gameEntity.SetCustomClipPlane(Vec3.Zero, Vec3.Zero, true);
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						Vec3 vec3;
						vec3..ctor(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec3 = matrixFrame.TransformToParent(ref vec3);
						Vec3 vec4;
						vec4..ctor(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec4 = matrixFrame.TransformToParent(ref vec4);
						Vec3 vec5;
						vec5..ctor(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec5 = matrixFrame.TransformToParent(ref vec5);
						Vec3 vec6;
						vec6..ctor(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec6 = matrixFrame.TransformToParent(ref vec6);
						this._quadVerticesCCWCached[0] = vec3;
						this._quadVerticesCCWCached[1] = vec4;
						this._quadVerticesCCWCached[2] = vec6;
						this._quadVerticesCCWCached[3] = vec5;
						this.ArrangePlankPhysicsWithClipPlanes(this._quadVerticesCCWCached, globalFrame, globalFrame2);
					}
				}
				for (int j = this._numberOfPlanksNeeded; j < this._previousNumberOfPlanksNeeded; j++)
				{
					this._planks[j].SetVisibilityExcludeParents(false);
				}
				if ((this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && this._numberOfPlanksNeeded > 0)
				{
					MatrixFrame globalFrame3 = this._planks[this._numberOfPlanksNeeded - 1].GetGlobalFrame();
					Vec3 vec7 = globalFrame3.origin + globalFrame3.rotation.f * this._plankVerticalSize;
					MatrixFrame identity5 = MatrixFrame.Identity;
					identity5.rotation.u = globalFrame3.rotation.u;
					identity5.rotation.u.Normalize();
					identity5.rotation.s = Vec3.CrossProduct(globalFrame3.rotation.f, identity5.rotation.u);
					identity5.rotation.s.Normalize();
					identity5.rotation.f = Vec3.CrossProduct(identity5.rotation.u, identity5.rotation.s);
					identity5.rotation.f.Normalize();
					for (int k = 0; k < this._sourceSafetyPlanks.Count; k++)
					{
						GameEntity gameEntity2 = this._sourceSafetyPlanks[k];
						gameEntity2.SetVisibilityExcludeParents(false);
						MatrixFrame identity6 = MatrixFrame.Identity;
						identity6.origin = vec7 + identity5.rotation.f * this._plankVerticalSize * (float)k;
						identity6.rotation = identity5.rotation;
						gameEntity2.SetGlobalFrame(ref identity6, true);
						gameEntity2.SetCustomClipPlane(origin, globalFrame.rotation.f, true);
						Vec3 vec8;
						vec8..ctor(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec8 = identity6.TransformToParent(ref vec8);
						Vec3 vec9;
						vec9..ctor(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec9 = identity6.TransformToParent(ref vec9);
						Vec3 vec10;
						vec10..ctor(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec10 = identity6.TransformToParent(ref vec10);
						Vec3 vec11;
						vec11..ctor(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec11 = identity6.TransformToParent(ref vec11);
						this._quadVerticesCCWCached[0] = vec8;
						this._quadVerticesCCWCached[1] = vec9;
						this._quadVerticesCCWCached[2] = vec11;
						this._quadVerticesCCWCached[3] = vec10;
						this.ArrangePlankPhysicsWithClipPlanes(this._quadVerticesCCWCached, globalFrame, globalFrame2);
					}
					MatrixFrame globalFrame4 = this._planks[0].GetGlobalFrame();
					for (int l = 0; l < this._targetSafetyPlanks.Count; l++)
					{
						GameEntity gameEntity3 = this._targetSafetyPlanks[l];
						gameEntity3.SetVisibilityExcludeParents(false);
						MatrixFrame identity7 = MatrixFrame.Identity;
						identity7.origin = globalFrame4.origin - globalFrame4.rotation.f * this._plankVerticalSize * (float)(l + 1);
						identity7.rotation = globalFrame4.rotation;
						gameEntity3.SetGlobalFrame(ref identity7, true);
						gameEntity3.SetCustomClipPlane(origin2, globalFrame2.rotation.f, true);
						Vec3 vec12;
						vec12..ctor(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec12 = identity7.TransformToParent(ref vec12);
						Vec3 vec13;
						vec13..ctor(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec13 = identity7.TransformToParent(ref vec13);
						Vec3 vec14;
						vec14..ctor(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec14 = identity7.TransformToParent(ref vec14);
						Vec3 vec15;
						vec15..ctor(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec15 = identity7.TransformToParent(ref vec15);
						this.ArrangePlankPhysicsWithClipPlanes(new Vec3[]
						{
							vec12,
							vec13,
							vec15,
							vec14
						}, globalFrame, globalFrame2);
					}
				}
				int num11 = 0;
				while (num11 < 3 && num11 < this._planks.Count)
				{
					this._planks[num11].SetCustomClipPlane(origin2, globalFrame2.rotation.f, true);
					num11++;
				}
				for (int m = 0; m < 3; m++)
				{
					int num12 = this._numberOfPlanksNeeded - 1 - m;
					if (num12 >= 0)
					{
						this._planks[num12].SetCustomClipPlane(origin, globalFrame.rotation.f, true);
					}
				}
				foreach (ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment in this._ropes)
				{
					Vec3 vec16 = ropeSegment.SideStartShift * identity.rotation.s * this._plankHorizontalSize;
					Vec3 vec17 = ropeSegment.SideEndShift * identity.rotation.s * this._plankHorizontalSize;
					int startSegmentIndex = ropeSegment.StartSegmentIndex;
					int num13 = Math.Min(ropeSegment.EndSegmentIndex, this._numberOfPlanksNeeded - 1);
					if (startSegmentIndex >= num13)
					{
						ropeSegment.ParentEntity.SetVisibilityExcludeParents(false);
					}
					else
					{
						MatrixFrame globalFrame5 = ropeSegment.RopeStart.GetGlobalFrame();
						globalFrame5.origin = this._planks[startSegmentIndex].GetGlobalFrame().origin + vec16;
						ropeSegment.RopeStart.SetGlobalFrame(ref globalFrame5, true);
						MatrixFrame globalFrame6 = ropeSegment.RopeEnd.GetGlobalFrame();
						globalFrame6.origin = this._planks[num13].GetGlobalFrame().origin + vec17;
						ropeSegment.RopeEnd.SetGlobalFrame(ref globalFrame6, true);
						ropeSegment.ParentEntity.SetVisibilityExcludeParents(true);
					}
				}
				if (this._currentFramePlankPhysicsIndexCount > 0)
				{
					this.TransformCurrentFramePlankPhysicsVerticesToPhysicsEntityLocal(this.AttachmentSource.PlankBridgePhysicsEntity.GlobalPosition);
				}
			}

			// Token: 0x06001924 RID: 6436 RVA: 0x000A7B80 File Offset: 0x000A5D80
			private void ArrangePlanks()
			{
				if (this._currentFramePlankPhysicsIndexCount > 0)
				{
					GameEntityPhysicsExtensions.ReplacePhysicsBodyWithQuadPhysicsBody(this.AttachmentSource.PlankBridgePhysicsEntity, this._currentFramePlankPhysicsVerticesPinnedPointer, this._currentFramePlankPhysicsVertexCount, this._woodPhysicsMaterialCached, 2099220, this._currentFramePlankPhysicsIndicesPinnedPointer, this._currentFramePlankPhysicsIndexCount);
					BodyFlags physicsDescBodyFlag = this.AttachmentSource.PlankBridgePhysicsEntity.PhysicsDescBodyFlag;
					if (Extensions.HasAnyFlag<BodyFlags>(physicsDescBodyFlag, 1))
					{
						this.AttachmentSource.PlankBridgePhysicsEntity.SetBodyFlags(physicsDescBodyFlag & -2);
						return;
					}
				}
				else
				{
					BodyFlags physicsDescBodyFlag2 = this.AttachmentSource.PlankBridgePhysicsEntity.PhysicsDescBodyFlag;
					if (!Extensions.HasAnyFlag<BodyFlags>(physicsDescBodyFlag2, 1))
					{
						this.AttachmentSource.PlankBridgePhysicsEntity.SetBodyFlags(physicsDescBodyFlag2 | 1);
					}
				}
			}

			// Token: 0x06001925 RID: 6437 RVA: 0x000A7C28 File Offset: 0x000A5E28
			public Vec3 GetLaunchProjectileCurrentGlobalPosition(float time)
			{
				return this._launchFlightData.SourceGlobalPosition + this._launchFlightData.GlobalVelocity * time + 0.5f * MBGlobals.GravitationalAcceleration * time * time;
			}

			// Token: 0x06001926 RID: 6438 RVA: 0x000A7C78 File Offset: 0x000A5E78
			private static ValueTuple<Vec3, float> CalculateInitialVelocityAndTime(Vec3 initialPosition, Vec3 destination, float verticalLaunchAngleDegree)
			{
				float num = destination.x - initialPosition.x;
				float num2 = destination.y - initialPosition.y;
				float deltaZ = destination.z - initialPosition.z;
				float num3 = verticalLaunchAngleDegree * 3.1415927f / 180f;
				float num4 = (float)Math.Sqrt((double)(num * num + num2 * num2));
				float num5 = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityMagnitude(num4, deltaZ, num3);
				float num6 = (float)Math.Atan2((double)num2, (double)num);
				float num7 = num5 * (float)Math.Cos((double)num3) * (float)Math.Cos((double)num6);
				float num8 = num5 * (float)Math.Cos((double)num3) * (float)Math.Sin((double)num6);
				float num9 = num5 * (float)Math.Sin((double)num3);
				Vec3 item = new Vec3(num7, num8, num9, -1f);
				float item2 = num4 / (num5 * (float)Math.Cos((double)num3));
				return new ValueTuple<Vec3, float>(item, item2);
			}

			// Token: 0x06001927 RID: 6439 RVA: 0x000A7D48 File Offset: 0x000A5F48
			private static float CalculateLaunchAngleDegree(Vec3 initialPosition, Vec3 targetPosition, float launchSpeed)
			{
				Vec3 vec = targetPosition - initialPosition;
				float num = launchSpeed * launchSpeed;
				float length = vec.AsVec2.Length;
				float z = vec.z;
				float num2 = num * num;
				float num3 = 9.806f * (9.806f * length * length + 2f * z * num);
				if (num2 >= num3)
				{
					float num4 = MathF.Sqrt(num2 - num3);
					return MathF.Atan((num - num4) / (9.806f * length)) * 180f / 3.1415927f;
				}
				return float.MinValue;
			}

			// Token: 0x06001928 RID: 6440 RVA: 0x000A7DD0 File Offset: 0x000A5FD0
			private static float CalculateInitialVelocityMagnitude(float distanceXY, float deltaZ, float thetaZ)
			{
				float num = (float)Math.Tan((double)thetaZ);
				float num2 = (float)Math.Cos((double)thetaZ);
				double num3 = (double)(9.806f * distanceXY * distanceXY);
				float num4 = 2f * num2 * num2 * (distanceXY * num - deltaZ);
				return (float)Math.Sqrt(num3 / (double)num4);
			}

			// Token: 0x06001929 RID: 6441 RVA: 0x000A7E14 File Offset: 0x000A6014
			private static float CalculateDifferenceVectorAngle(in Vec3 initialPosition, in Vec3 destination)
			{
				Vec3 vec = destination - initialPosition;
				float length = vec.AsVec2.Length;
				return (float)Math.Atan2((double)vec.z, (double)length) * 57.295776f;
			}

			// Token: 0x04000E75 RID: 3701
			private const string NavMeshHolderTag = "navmesh_holder";

			// Token: 0x04000E76 RID: 3702
			private const string HookImpactWater = "event:/mission/movement/vessel/hook_impact_fail_water_splash";

			// Token: 0x04000E77 RID: 3703
			private const string HookImpactAttachSuccess = "event:/mission/movement/vessel/hook_impact_attach";

			// Token: 0x04000E78 RID: 3704
			private const string HookImpactAttachFail = "event:/mission/movement/vessel/hook_impact_fail_to_attach";

			// Token: 0x04000E79 RID: 3705
			private const string HookThrowingSoundEvent = "event:/mission/movement/vessel/hook_throw";

			// Token: 0x04000E7A RID: 3706
			private const string BridgeThrownSoundEvent = "event:/mission/movement/vessel/bridge_connect";

			// Token: 0x04000E7B RID: 3707
			private const string BridgeBrokenSoundEvent = "event:/mission/movement/vessel/bridge_fall";

			// Token: 0x04000E7C RID: 3708
			private const string HookBeforeAttachmentSoundEvent = "event:/mission/movement/vessel/hook_attach_point_snap";

			// Token: 0x04000E7D RID: 3709
			private const float ForwardRotationLimitAngleCos = 0.17364818f;

			// Token: 0x04000E7E RID: 3710
			private const float RopesPullingInteractionDistanceSquared = 2500f;

			// Token: 0x04000E7F RID: 3711
			private const float BridgeConnectedInteractionDistanceSquared = 100f;

			// Token: 0x04000E80 RID: 3712
			private const float BridgeConnectedAngleCosLimit = 0.18f;

			// Token: 0x04000E81 RID: 3713
			private const int BridgeCurveLinearSampleCount = 16;

			// Token: 0x04000E82 RID: 3714
			private const int MaximumPlankCount = 80;

			// Token: 0x04000E83 RID: 3715
			private static readonly Comparer<KeyValuePair<float, Vec3>> _cacheCompareDelegate = Comparer<KeyValuePair<float, Vec3>>.Create((KeyValuePair<float, Vec3> x, KeyValuePair<float, Vec3> y) => x.Key.CompareTo(y.Key));

			// Token: 0x04000E8A RID: 3722
			private static List<string> _shipConnectionPlankVariations = new List<string>
			{
				"ship_connection_plank_no_physics_a",
				"ship_connection_plank_no_physics_b",
				"ship_connection_plank_no_physics_c",
				"ship_connection_plank_no_physics_d"
			};

			// Token: 0x04000E8B RID: 3723
			private static List<string> _ropeClothFragmentPrefabList = new List<string>
			{
				"cloth_fragment_a",
				"cloth_fragment_b",
				"cloth_fragment_c",
				"cloth_fragment_g",
				"cloth_fragment_i",
				"cloth_fragment_d"
			};

			// Token: 0x04000E8C RID: 3724
			private float _shipBetweenAttachmentsCheckTimer;

			// Token: 0x04000E8D RID: 3725
			private MissionTimer _ropesPullingTimer;

			// Token: 0x04000E8E RID: 3726
			private GameEntity _bridge;

			// Token: 0x04000E8F RID: 3727
			private GameEntity _navMeshBridge;

			// Token: 0x04000E90 RID: 3728
			private GameEntity _navMeshBridgeNavMeshHolder;

			// Token: 0x04000E91 RID: 3729
			private ShipAttachmentMachine.ShipBridgeNavmeshHolder _shipBridgeNavmeshHolder;

			// Token: 0x04000E92 RID: 3730
			private int _bridgeNavmeshId;

			// Token: 0x04000E93 RID: 3731
			private List<GameEntity> _planks = new List<GameEntity>();

			// Token: 0x04000E94 RID: 3732
			private List<GameEntity> _targetSafetyPlanks = new List<GameEntity>();

			// Token: 0x04000E95 RID: 3733
			private List<GameEntity> _sourceSafetyPlanks = new List<GameEntity>();

			// Token: 0x04000E96 RID: 3734
			private KeyValuePair<float, Vec3>[] _bridgeCurveLinearAccessCache = new KeyValuePair<float, Vec3>[16];

			// Token: 0x04000E97 RID: 3735
			private int _previousNumberOfPlanksNeeded = 80;

			// Token: 0x04000E98 RID: 3736
			private int _numberOfPlanksNeeded = 80;

			// Token: 0x04000E99 RID: 3737
			private List<ShipAttachmentMachine.ShipAttachment.RopeSegment> _ropes = new List<ShipAttachmentMachine.ShipAttachment.RopeSegment>();

			// Token: 0x04000E9A RID: 3738
			private ShipAttachmentMachine.ShipAttachment.BridgeFlightData _bridgeFlightData;

			// Token: 0x04000E9B RID: 3739
			private bool _isNavmeshBridgeDisabled;

			// Token: 0x04000E9C RID: 3740
			private float _plankVerticalSize;

			// Token: 0x04000E9D RID: 3741
			private float _plankHorizontalSize;

			// Token: 0x04000E9E RID: 3742
			private ShipAttachmentMachine.ShipAttachment.ShipAttachmentState _state;

			// Token: 0x04000E9F RID: 3743
			private PhysicsMaterial _woodPhysicsMaterialCached;

			// Token: 0x04000EA0 RID: 3744
			private PhysicsMaterial _defaultPhysicsMaterialCached;

			// Token: 0x04000EA1 RID: 3745
			private Vec3[] _sideBarrierQuadsCached = new Vec3[4];

			// Token: 0x04000EA2 RID: 3746
			private UIntPtr _sideBarriersQuadPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EA3 RID: 3747
			private GCHandle _sideBarriersQuadPinnedGCHandler;

			// Token: 0x04000EA4 RID: 3748
			private UIntPtr _sideBarriersIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EA5 RID: 3749
			private GCHandle _sideBarriersIndicesPinnedGCHandler;

			// Token: 0x04000EA6 RID: 3750
			private int[] _sideBarrierIndicesCached = new int[6];

			// Token: 0x04000EA7 RID: 3751
			private Vec3[] _vFoldQuadsCached = new Vec3[4];

			// Token: 0x04000EA8 RID: 3752
			private UIntPtr _vFoldQuadPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EA9 RID: 3753
			private GCHandle _vFoldQuadPinnedGCHandler;

			// Token: 0x04000EAA RID: 3754
			private UIntPtr _vFoldIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EAB RID: 3755
			private GCHandle _vFoldIndicesPinnedGCHandler;

			// Token: 0x04000EAC RID: 3756
			private int[] _vFoldQuadsIndicesCached = new int[6];

			// Token: 0x04000EAD RID: 3757
			private int[] _alreadyAddedVertexDataForPhysicsClipPlaneIntersection = new int[4];

			// Token: 0x04000EAE RID: 3758
			private Vec3[] _registeredVerticesAfterPhysicsClipPlaneIntersection = new Vec3[5];

			// Token: 0x04000EAF RID: 3759
			private Vec3[] _quadVerticesCCWCached = new Vec3[4];

			// Token: 0x04000EB0 RID: 3760
			private Vec3[] _currentFramePlankPhysicsVertices = new Vec3[200];

			// Token: 0x04000EB1 RID: 3761
			private UIntPtr _currentFramePlankPhysicsVerticesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EB2 RID: 3762
			private GCHandle _currentFramePlankPhysicsVerticesPinnedGCHandler;

			// Token: 0x04000EB3 RID: 3763
			private int _currentFramePlankPhysicsVertexCount;

			// Token: 0x04000EB4 RID: 3764
			private int[] _currentFramePlankPhysicsIndices = new int[300];

			// Token: 0x04000EB5 RID: 3765
			private int _currentFramePlankPhysicsIndexCount;

			// Token: 0x04000EB6 RID: 3766
			private UIntPtr _currentFramePlankPhysicsIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04000EB7 RID: 3767
			private GCHandle _currentFramePlankPhysicsIndicesPinnedGCHandler;

			// Token: 0x04000EB8 RID: 3768
			private bool _faceSwapSideOneDone = true;

			// Token: 0x04000EB9 RID: 3769
			private bool _faceSwapSideTwoDone = true;

			// Token: 0x04000EBA RID: 3770
			private bool _bridgeCreated;

			// Token: 0x04000EBB RID: 3771
			private bool _hookAttachSoundAlreadyTriggered;

			// Token: 0x04000EBC RID: 3772
			private Timer _bridgeSwapTimer;

			// Token: 0x04000EBD RID: 3773
			private float _ropeThrownTimer;

			// Token: 0x04000EBE RID: 3774
			private MatrixFrame _hookGlobalFrame;

			// Token: 0x04000EBF RID: 3775
			private ShipAttachmentMachine.ShipAttachment.FlightData _launchFlightData;

			// Token: 0x04000EC0 RID: 3776
			private bool _currentRopeLengthFirstReachedFinalValue = true;

			// Token: 0x04000EC1 RID: 3777
			private float _currentRopeLength;

			// Token: 0x02000278 RID: 632
			public struct FlightData
			{
				// Token: 0x06001A80 RID: 6784 RVA: 0x000A9474 File Offset: 0x000A7674
				public FlightData(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, in Vec3 globalVelocity, float angleDegree, float time)
				{
					this.SourceGlobalPosition = sourceGlobalPosition;
					this.TargetGlobalPosition = targetGlobalPosition;
					this.GlobalVelocity = globalVelocity;
					this.AngleDegree = angleDegree;
					this.Time = time;
					this.GlobalPositionError = Vec3.Zero;
					this.IsUnderWater = false;
				}

				// Token: 0x0400100A RID: 4106
				public Vec3 SourceGlobalPosition;

				// Token: 0x0400100B RID: 4107
				public Vec3 TargetGlobalPosition;

				// Token: 0x0400100C RID: 4108
				public Vec3 GlobalPositionError;

				// Token: 0x0400100D RID: 4109
				public Vec3 GlobalVelocity;

				// Token: 0x0400100E RID: 4110
				public float AngleDegree;

				// Token: 0x0400100F RID: 4111
				public float Time;

				// Token: 0x04001010 RID: 4112
				public bool IsUnderWater;
			}

			// Token: 0x02000279 RID: 633
			internal struct BridgeFlightData
			{
				// Token: 0x04001011 RID: 4113
				internal float DtSinceFlightStart;

				// Token: 0x04001012 RID: 4114
				internal float CurveLerpVelocity;

				// Token: 0x04001013 RID: 4115
				internal float CurveLerpValue;

				// Token: 0x04001014 RID: 4116
				internal float ThrowFinishValue;

				// Token: 0x04001015 RID: 4117
				internal float CurrentFrameTotalLightTime;

				// Token: 0x04001016 RID: 4118
				internal Vec3 CurrentFrameInitialVelocity;
			}

			// Token: 0x0200027A RID: 634
			internal struct RopeSegment
			{
				// Token: 0x04001017 RID: 4119
				internal GameEntity ParentEntity;

				// Token: 0x04001018 RID: 4120
				internal GameEntity RopeStart;

				// Token: 0x04001019 RID: 4121
				internal GameEntity RopeEnd;

				// Token: 0x0400101A RID: 4122
				internal int StartSegmentIndex;

				// Token: 0x0400101B RID: 4123
				internal int EndSegmentIndex;

				// Token: 0x0400101C RID: 4124
				internal float SideStartShift;

				// Token: 0x0400101D RID: 4125
				internal float SideEndShift;
			}

			// Token: 0x0200027B RID: 635
			public enum ShipAttachmentState
			{
				// Token: 0x0400101F RID: 4127
				RopeThrown,
				// Token: 0x04001020 RID: 4128
				RopesPulling,
				// Token: 0x04001021 RID: 4129
				BridgeThrown,
				// Token: 0x04001022 RID: 4130
				BridgeConnected,
				// Token: 0x04001023 RID: 4131
				BrokenAndWaitingForRemoval,
				// Token: 0x04001024 RID: 4132
				RopeFailedAndReloading
			}
		}
	}
}
