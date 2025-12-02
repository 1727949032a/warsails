using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C8 RID: 200
	public class NavalShipsLogic : MissionLogic, IVehicleHandler, IMissionBehavior
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000EA7 RID: 3751 RVA: 0x0006D990 File Offset: 0x0006BB90
		// (remove) Token: 0x06000EA8 RID: 3752 RVA: 0x0006D9C8 File Offset: 0x0006BBC8
		public event Action<MissionShip> ShipSpawnedEvent;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000EA9 RID: 3753 RVA: 0x0006DA00 File Offset: 0x0006BC00
		// (remove) Token: 0x06000EAA RID: 3754 RVA: 0x0006DA38 File Offset: 0x0006BC38
		public event Action<MissionShip, Formation> BeforeShipTransferredToFormationEvent;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000EAB RID: 3755 RVA: 0x0006DA70 File Offset: 0x0006BC70
		// (remove) Token: 0x06000EAC RID: 3756 RVA: 0x0006DAA8 File Offset: 0x0006BCA8
		public event Action<MissionShip, Formation> ShipTransferredToFormationEvent;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000EAD RID: 3757 RVA: 0x0006DAE0 File Offset: 0x0006BCE0
		// (remove) Token: 0x06000EAE RID: 3758 RVA: 0x0006DB18 File Offset: 0x0006BD18
		public event Action<MissionShip, Team, Formation> BeforeShipTransferredToTeamEvent;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000EAF RID: 3759 RVA: 0x0006DB50 File Offset: 0x0006BD50
		// (remove) Token: 0x06000EB0 RID: 3760 RVA: 0x0006DB88 File Offset: 0x0006BD88
		public event Action<MissionShip, Team, Formation> ShipTransferredToTeamEvent;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000EB1 RID: 3761 RVA: 0x0006DBC0 File Offset: 0x0006BDC0
		// (remove) Token: 0x06000EB2 RID: 3762 RVA: 0x0006DBF8 File Offset: 0x0006BDF8
		public event Action<MissionShip, MissionShip, Formation, Formation> ShipsSwappedBetweenFormationsEvent;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000EB3 RID: 3763 RVA: 0x0006DC30 File Offset: 0x0006BE30
		// (remove) Token: 0x06000EB4 RID: 3764 RVA: 0x0006DC68 File Offset: 0x0006BE68
		public event Action<MissionShip> ShipSunkEvent;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000EB5 RID: 3765 RVA: 0x0006DCA0 File Offset: 0x0006BEA0
		// (remove) Token: 0x06000EB6 RID: 3766 RVA: 0x0006DCD8 File Offset: 0x0006BED8
		public event Action<ShipAttachmentMachine, ShipAttachmentPointMachine> ShipAttachmentBrokenEvent;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000EB7 RID: 3767 RVA: 0x0006DD10 File Offset: 0x0006BF10
		// (remove) Token: 0x06000EB8 RID: 3768 RVA: 0x0006DD48 File Offset: 0x0006BF48
		public event Action<MissionShip, MatrixFrame, MatrixFrame> ShipTeleportedEvent;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000EB9 RID: 3769 RVA: 0x0006DD80 File Offset: 0x0006BF80
		// (remove) Token: 0x06000EBA RID: 3770 RVA: 0x0006DDB8 File Offset: 0x0006BFB8
		public event Action<MissionShip> BeforeShipRemovedEvent;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000EBB RID: 3771 RVA: 0x0006DDF0 File Offset: 0x0006BFF0
		// (remove) Token: 0x06000EBC RID: 3772 RVA: 0x0006DE28 File Offset: 0x0006C028
		public event Action<MissionShip> ShipRemovedEvent;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000EBD RID: 3773 RVA: 0x0006DE60 File Offset: 0x0006C060
		// (remove) Token: 0x06000EBE RID: 3774 RVA: 0x0006DE98 File Offset: 0x0006C098
		public event Action<MissionShip> ShipControllerChanged;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000EBF RID: 3775 RVA: 0x0006DED0 File Offset: 0x0006C0D0
		// (remove) Token: 0x06000EC0 RID: 3776 RVA: 0x0006DF08 File Offset: 0x0006C108
		public event Action<MissionShip, MissionShip, float, bool, CapsuleData, int> ShipRammingEvent;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000EC1 RID: 3777 RVA: 0x0006DF40 File Offset: 0x0006C140
		// (remove) Token: 0x06000EC2 RID: 3778 RVA: 0x0006DF78 File Offset: 0x0006C178
		public event Action<MissionShip, MissionShip> ShipsConnectedEvent;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000EC3 RID: 3779 RVA: 0x0006DFB0 File Offset: 0x0006C1B0
		// (remove) Token: 0x06000EC4 RID: 3780 RVA: 0x0006DFE8 File Offset: 0x0006C1E8
		public event Action<MissionShip, WeakGameEntity, Vec3, Vec3, bool> ShipCollisionEvent;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000EC5 RID: 3781 RVA: 0x0006E020 File Offset: 0x0006C220
		// (remove) Token: 0x06000EC6 RID: 3782 RVA: 0x0006E058 File Offset: 0x0006C258
		public event Action<MissionShip, MissionShip> ShipHookThrowEvent;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000EC7 RID: 3783 RVA: 0x0006E090 File Offset: 0x0006C290
		// (remove) Token: 0x06000EC8 RID: 3784 RVA: 0x0006E0C8 File Offset: 0x0006C2C8
		public event Action MissionEndEvent;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000EC9 RID: 3785 RVA: 0x0006E100 File Offset: 0x0006C300
		// (remove) Token: 0x06000ECA RID: 3786 RVA: 0x0006E138 File Offset: 0x0006C338
		public event Action<MissionShip, Agent, int, Vec3, Vec3, MissionWeapon, int> ShipHitEvent;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000ECB RID: 3787 RVA: 0x0006E170 File Offset: 0x0006C370
		// (remove) Token: 0x06000ECC RID: 3788 RVA: 0x0006E1A8 File Offset: 0x0006C3A8
		public event Action<MissionShip> SailsDeadEvent;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000ECD RID: 3789 RVA: 0x0006E1E0 File Offset: 0x0006C3E0
		// (remove) Token: 0x06000ECE RID: 3790 RVA: 0x0006E218 File Offset: 0x0006C418
		public event Action<MissionShip> ShipLowHealthEvent;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000ECF RID: 3791 RVA: 0x0006E250 File Offset: 0x0006C450
		// (remove) Token: 0x06000ED0 RID: 3792 RVA: 0x0006E288 File Offset: 0x0006C488
		public event Action<MissionShip, MissionShip, float, float> ShipAboutToBeRammedEvent;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000ED1 RID: 3793 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
		// (remove) Token: 0x06000ED2 RID: 3794 RVA: 0x0006E2F8 File Offset: 0x0006C4F8
		public event Action<MissionShip, MissionShip> ShipAttachmentLostEvent;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000ED3 RID: 3795 RVA: 0x0006E330 File Offset: 0x0006C530
		// (remove) Token: 0x06000ED4 RID: 3796 RVA: 0x0006E368 File Offset: 0x0006C568
		public event Action<MissionShip, MissionShip> BridgeConnectedEvent;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000ED5 RID: 3797 RVA: 0x0006E3A0 File Offset: 0x0006C5A0
		// (remove) Token: 0x06000ED6 RID: 3798 RVA: 0x0006E3D8 File Offset: 0x0006C5D8
		public event Action<MissionShip> CutLooseOrderEvent;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000ED7 RID: 3799 RVA: 0x0006E410 File Offset: 0x0006C610
		// (remove) Token: 0x06000ED8 RID: 3800 RVA: 0x0006E448 File Offset: 0x0006C648
		public event Action<MissionShip, MissionShip> BoardingOrderEvent;

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0006E47D File Offset: 0x0006C67D
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x0006E485 File Offset: 0x0006C685
		public MissionShip PlayerControlledShip { get; private set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0006E48E File Offset: 0x0006C68E
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x0006E496 File Offset: 0x0006C696
		public bool SceneHasNavMeshForPathFinding { get; private set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x0006E49F File Offset: 0x0006C69F
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x0006E4A7 File Offset: 0x0006C6A7
		public bool IsTeleportingShips { get; private set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0006E4B0 File Offset: 0x0006C6B0
		// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x0006E4B8 File Offset: 0x0006C6B8
		public bool IsMissionEnding { get; private set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x0006E4C1 File Offset: 0x0006C6C1
		// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x0006E4C9 File Offset: 0x0006C6C9
		public bool IsDeploymentMode { get; private set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x0006E4D2 File Offset: 0x0006C6D2
		public MBReadOnlyList<MissionShip> AllShips
		{
			get
			{
				return this._allShips;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0006E4DA File Offset: 0x0006C6DA
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0006E4E2 File Offset: 0x0006C6E2
		public bool CanHaveConnectionCooldown { get; private set; } = true;

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0006E4EC File Offset: 0x0006C6EC
		public NavalShipsLogic()
		{
			this._shipIndexGenerator = 0;
			this._allShips = new MBList<MissionShip>();
			this._tmpCollisionFreeFrameSearchQueue = new PriorityQueue<int, ValueTuple<int, Vec2i>>();
			this._removedShipsPool = new MBList<MissionShip>();
			this._shipAssignments = new ShipAssignment[3, 11];
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					this._shipAssignments[i, j] = ShipAssignment.Create(i, j, null);
				}
			}
			int num = 3;
			this._teamDeploymentLimits = new NavalShipDeploymentLimit[num];
			for (int k = 0; k < num; k++)
			{
				this._teamDeploymentLimits[k] = NavalShipDeploymentLimit.Invalid();
			}
			this._shipSiegeEngineMissileDictionary = new Dictionary<int, Mission.Missile>();
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0006E5A0 File Offset: 0x0006C7A0
		public bool IsMissileFromShipSiegeEngine(int missileIndex)
		{
			return this._shipSiegeEngineMissileDictionary.ContainsKey(missileIndex);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0006E5AE File Offset: 0x0006C7AE
		public void AddShipSiegeEngineMissile(Mission.Missile missile)
		{
			if (!this._shipSiegeEngineMissileDictionary.ContainsKey(missile.Index))
			{
				this._shipSiegeEngineMissileDictionary.Add(missile.Index, missile);
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0006E5D5 File Offset: 0x0006C7D5
		public override void OnMissileRemoved(int MissileIndex)
		{
			base.OnMissileRemoved(MissileIndex);
			if (this._shipSiegeEngineMissileDictionary.ContainsKey(MissileIndex))
			{
				this._shipSiegeEngineMissileDictionary.Remove(MissileIndex);
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0006E5FC File Offset: 0x0006C7FC
		public override void OnDeploymentFinished()
		{
			foreach (MissionShip missionShip in this._allShips)
			{
				missionShip.OnDeploymentFinished();
			}
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0006E64C File Offset: 0x0006C84C
		public override void OnBehaviorInitialize()
		{
			Mission.Current.OnMissileRemovedEvent += this.OnMissileRemoved;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0006E665 File Offset: 0x0006C865
		public override void AfterStart()
		{
			base.AfterStart();
			MissionShipFactory.ResetShipUniqueBitwiseIDNext();
			this.SceneHasNavMeshForPathFinding = (base.Mission.Scene.SetAbilityOfFacesWithId(1, false) > 0);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0006E68D File Offset: 0x0006C88D
		public override void OnMissionTick(float dt)
		{
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0006E690 File Offset: 0x0006C890
		protected override void OnEndMission()
		{
			base.OnEndMission();
			this.IsMissionEnding = true;
			Action missionEndEvent = this.MissionEndEvent;
			if (missionEndEvent != null)
			{
				missionEndEvent();
			}
			foreach (MissionShip ship in this._allShips.ToList<MissionShip>())
			{
				this.RemoveShip(ship);
			}
			this.SetDeploymentMode(false);
			Mission.Current.OnMissileRemovedEvent -= this.OnMissileRemoved;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0006E724 File Offset: 0x0006C924
		public void OnShipControllerChanged(MissionShip ship)
		{
			if (ship.IsPlayerControlled && this.PlayerControlledShip != ship)
			{
				this.PlayerControlledShip = ship;
			}
			else if (!ship.IsPlayerControlled && this.PlayerControlledShip == ship)
			{
				this.PlayerControlledShip = null;
			}
			Action<MissionShip> shipControllerChanged = this.ShipControllerChanged;
			if (shipControllerChanged == null)
			{
				return;
			}
			shipControllerChanged(ship);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0006E774 File Offset: 0x0006C974
		public void OnShipSunk(MissionShip ship)
		{
			Action<MissionShip> shipSunkEvent = this.ShipSunkEvent;
			if (shipSunkEvent == null)
			{
				return;
			}
			shipSunkEvent(ship);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0006E787 File Offset: 0x0006C987
		public void OnAttachmentBroken(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			Action<ShipAttachmentMachine, ShipAttachmentPointMachine> shipAttachmentBrokenEvent = this.ShipAttachmentBrokenEvent;
			if (shipAttachmentBrokenEvent == null)
			{
				return;
			}
			shipAttachmentBrokenEvent(attachmentMachine, attachmentPointMachine);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0006E79B File Offset: 0x0006C99B
		public void OnShipCollision(MissionShip ship, WeakGameEntity targetEntity, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			Action<MissionShip, WeakGameEntity, Vec3, Vec3, bool> shipCollisionEvent = this.ShipCollisionEvent;
			if (shipCollisionEvent == null)
			{
				return;
			}
			shipCollisionEvent(ship, targetEntity, averageContactPoint, totalImpulseOnShip, isFirstImpact);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0006E7B4 File Offset: 0x0006C9B4
		public void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			Action<MissionShip, MissionShip, float, bool, CapsuleData, int> shipRammingEvent = this.ShipRammingEvent;
			if (shipRammingEvent == null)
			{
				return;
			}
			shipRammingEvent(rammingShip, rammedShip, damagePercent, isFirstImpact, capsuleData, ramQuality);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0006E7CF File Offset: 0x0006C9CF
		public void OnShipsConnected(MissionShip ownerShip, MissionShip targetShip)
		{
			Action<MissionShip, MissionShip> shipsConnectedEvent = this.ShipsConnectedEvent;
			if (shipsConnectedEvent == null)
			{
				return;
			}
			shipsConnectedEvent(ownerShip, targetShip);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0006E7E3 File Offset: 0x0006C9E3
		public void OnSuccessfulHookThrow(MissionShip hookingShip, MissionShip hookedShip)
		{
			Action<MissionShip, MissionShip> shipHookThrowEvent = this.ShipHookThrowEvent;
			if (shipHookThrowEvent == null)
			{
				return;
			}
			shipHookThrowEvent(hookingShip, hookedShip);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0006E7F7 File Offset: 0x0006C9F7
		public void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex)
		{
			Action<MissionShip, Agent, int, Vec3, Vec3, MissionWeapon, int> shipHitEvent = this.ShipHitEvent;
			if (shipHitEvent == null)
			{
				return;
			}
			shipHitEvent(ship, attackerAgent, damage, impactPosition, impactDirection, weapon, affectorWeaponSlotOrMissileIndex);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0006E819 File Offset: 0x0006CA19
		public void OnShipAttachmentLost(MissionShip hookingShip, MissionShip hookedShip)
		{
			Action<MissionShip, MissionShip> shipAttachmentLostEvent = this.ShipAttachmentLostEvent;
			if (shipAttachmentLostEvent == null)
			{
				return;
			}
			shipAttachmentLostEvent(hookingShip, hookedShip);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0006E82D File Offset: 0x0006CA2D
		public void OnSailsDead(MissionShip ship)
		{
			Action<MissionShip> sailsDeadEvent = this.SailsDeadEvent;
			if (sailsDeadEvent == null)
			{
				return;
			}
			sailsDeadEvent(ship);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0006E840 File Offset: 0x0006CA40
		public void OnShipLowHealth(MissionShip ship)
		{
			Action<MissionShip> shipLowHealthEvent = this.ShipLowHealthEvent;
			if (shipLowHealthEvent == null)
			{
				return;
			}
			shipLowHealthEvent(ship);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0006E853 File Offset: 0x0006CA53
		public void OnShipAboutToBeRammed(MissionShip rammingShip, MissionShip rammedShip, float distance, float speedInRamDirection)
		{
			Action<MissionShip, MissionShip, float, float> shipAboutToBeRammedEvent = this.ShipAboutToBeRammedEvent;
			if (shipAboutToBeRammedEvent == null)
			{
				return;
			}
			shipAboutToBeRammedEvent(rammingShip, rammedShip, distance, speedInRamDirection);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0006E86A File Offset: 0x0006CA6A
		public void OnCutLooseOrder(MissionShip ship)
		{
			Action<MissionShip> cutLooseOrderEvent = this.CutLooseOrderEvent;
			if (cutLooseOrderEvent == null)
			{
				return;
			}
			cutLooseOrderEvent(ship);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0006E87D File Offset: 0x0006CA7D
		public void OnBoardingOrder(MissionShip boardingShip, MissionShip boardedShip)
		{
			Action<MissionShip, MissionShip> boardingOrderEvent = this.BoardingOrderEvent;
			if (boardingOrderEvent == null)
			{
				return;
			}
			boardingOrderEvent(boardingShip, boardedShip);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0006E891 File Offset: 0x0006CA91
		public void OnBridgeConnected(MissionShip sourceShip, MissionShip targetShip)
		{
			Action<MissionShip, MissionShip> bridgeConnectedEvent = this.BridgeConnectedEvent;
			if (bridgeConnectedEvent == null)
			{
				return;
			}
			bridgeConnectedEvent(sourceShip, targetShip);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0006E8A8 File Offset: 0x0006CAA8
		public void SetDeploymentMode(bool value)
		{
			if (value != this.IsDeploymentMode)
			{
				this.IsDeploymentMode = value;
				if (!value)
				{
					foreach (MissionShip missionShip in this._removedShipsPool)
					{
						base.Mission.Scene.RemoveEntity(missionShip.GameEntity, 121);
					}
					this._removedShipsPool.Clear();
				}
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0006E92C File Offset: 0x0006CB2C
		public int GetNumTeamShips(TeamSideEnum teamSide)
		{
			int num = 0;
			for (int i = 0; i < 11; i++)
			{
				if (this._shipAssignments[teamSide, i].HasMissionShip)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0006E961 File Offset: 0x0006CB61
		public bool GetShip(Formation formation, out MissionShip ship)
		{
			return this.GetShip(formation.Team.TeamSide, formation.FormationIndex, out ship);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0006E97C File Offset: 0x0006CB7C
		public bool GetShip(TeamSideEnum teamSide, FormationClass formationIndex, out MissionShip ship)
		{
			ShipAssignment shipAssignment = this.GetShipAssignment(teamSide, formationIndex);
			if (shipAssignment.HasMissionShip)
			{
				ship = shipAssignment.MissionShip;
				return true;
			}
			ship = null;
			return false;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0006E9A8 File Offset: 0x0006CBA8
		public void FillTeamShips(TeamSideEnum teamSide, MBList<MissionShip> teamShips)
		{
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					teamShips.Add(shipAssignment.MissionShip);
				}
			}
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0006E9E4 File Offset: 0x0006CBE4
		public ShipAssignment GetShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex)
		{
			return this._shipAssignments[teamSide, formationIndex];
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0006E9F4 File Offset: 0x0006CBF4
		public bool GetShipAssignmentWithShipIndex(int shipIndex, out ShipAssignment shipAssignment)
		{
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment2 = shipAssignments[i, j];
					if (shipAssignment2.HasMissionShip && shipAssignment2.MissionShip.Index == shipIndex)
					{
						shipAssignment = shipAssignment2;
						return true;
					}
				}
			}
			shipAssignment = null;
			return false;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0006EA70 File Offset: 0x0006CC70
		public int GetCountOfSetShipAssignments(TeamSideEnum teamSide)
		{
			int num = 0;
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment = shipAssignments[i, j];
					if (shipAssignment.TeamSide == teamSide && shipAssignment.IsSet)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
		public bool GetShipWithShipIndex(int shipIndex, out MissionShip missionShip)
		{
			ShipAssignment shipAssignment;
			if (this.GetShipAssignmentWithShipIndex(shipIndex, out shipAssignment))
			{
				missionShip = shipAssignment.MissionShip;
				return true;
			}
			missionShip = null;
			return false;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0006EB10 File Offset: 0x0006CD10
		internal MissionShip GetConnectedTeamShip(TeamSideEnum teamSide, ulong shipUniqueBitwiseID)
		{
			MissionShip result = null;
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					MissionShip missionShip = shipAssignment.MissionShip;
					if ((missionShip.ShipIslandCombinedID & shipUniqueBitwiseID) != 0UL)
					{
						if (missionShip.ShipUniqueBitwiseID == shipUniqueBitwiseID)
						{
							return missionShip;
						}
						result = missionShip;
					}
				}
			}
			return result;
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0006EB64 File Offset: 0x0006CD64
		internal MissionShip GetNearestTeamShip(TeamSideEnum teamSide, in Vec3 position, float maxDistance = 3.4028235E+38f, Func<MissionShip, bool> shipFilter = null)
		{
			MissionShip result = null;
			float num = maxDistance;
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					MissionShip missionShip = shipAssignment.MissionShip;
					if (shipFilter == null || shipFilter(missionShip))
					{
						float num2 = missionShip.GlobalFrame.origin.DistanceSquared(position);
						if (num2 <= num)
						{
							num = num2;
							result = missionShip;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0006EBD8 File Offset: 0x0006CDD8
		public void FillClosestShips(in MatrixFrame shipEntityGlobalFrame, float distanceLimit, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> closestShips, MissionShip ignoreShip = null)
		{
			foreach (MissionShip missionShip in this._allShips)
			{
				if (missionShip != null && missionShip != ignoreShip)
				{
					BoundingBox physicsBoundingBoxWithChildren = missionShip.Physics.PhysicsBoundingBoxWithChildren;
					Vec2 vec = Vec2.Abs(physicsBoundingBoxWithChildren.max.AsVec2);
					physicsBoundingBoxWithChildren = missionShip.Physics.PhysicsBoundingBoxWithChildren;
					float num = distanceLimit + Vec2.Max(vec, Vec2.Abs(physicsBoundingBoxWithChildren.min.AsVec2)).Length;
					Vec3 origin = missionShip.GameEntity.GetBodyWorldTransform().origin;
					Vec3 origin2 = shipEntityGlobalFrame.origin;
					if (origin2.DistanceSquared(origin) <= num * num)
					{
						Vec3 vec2 = origin - shipEntityGlobalFrame.origin;
						OarSidePhaseController.OarSide item = (Vec3.CrossProduct(shipEntityGlobalFrame.rotation.f, vec2).z >= 0f) ? OarSidePhaseController.OarSide.Left : OarSidePhaseController.OarSide.Right;
						closestShips.Add(new ValueTuple<MissionShip, OarSidePhaseController.OarSide>(missionShip, item));
					}
				}
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0006ECF4 File Offset: 0x0006CEF4
		public MatrixFrame GetMeanFrameOfTeamShips(TeamSideEnum teamSide)
		{
			Vec3 vec = Vec3.Zero;
			Vec3 vec2 = Vec3.Forward;
			int num = 0;
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment = shipAssignments[i, j];
					if (shipAssignment.HasMissionShip && shipAssignment.TeamSide == teamSide)
					{
						MatrixFrame globalFrame = shipAssignment.MissionShip.GlobalFrame;
						vec += globalFrame.origin;
						float num2 = 1f / ((float)num + 1f);
						vec2 = Vec3.Slerp(vec2, globalFrame.rotation.f, num2);
						num++;
					}
				}
			}
			Mat3 identity = Mat3.Identity;
			identity.f = vec2;
			identity.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			return new MatrixFrame(ref identity, ref vec);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0006EDE4 File Offset: 0x0006CFE4
		public bool GetCollisionFreeShipFrame(in Vec2 globalPosition, in Vec2 forward, in Vec2 localDimensions, out MatrixFrame collisionFreeFrame, bool checkBoundaries = true, NavalShipsLogic.NavalBoundaryCheckType boundaryToCheck = NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, Team team = null, float searchCellWidth = 10f, int searchCellDistance = 10, float clearanceMargin = 1f, int ignoreShipIndex = -1)
		{
			searchCellWidth = MathF.Max(1f, searchCellWidth);
			searchCellDistance = MathF.Max(0, searchCellDistance);
			clearanceMargin = MathF.Max(0f, clearanceMargin);
			this._tmpCollisionFreeFrameSearchQueue.Clear();
			this._tmpCollisionFreeFrameSearchQueue.Enqueue(0, new ValueTuple<int, Vec2i>(0, Vec2i.Zero));
			Oriented2DArea oriented2DArea = new Oriented2DArea(ref Vec2.Zero, ref forward, ref localDimensions);
			bool flag2;
			do
			{
				ValueTuple<int, Vec2i> value = this._tmpCollisionFreeFrameSearchQueue.Dequeue().Value;
				Vec2i item = value.Item2;
				Vec2 vec = globalPosition + oriented2DArea.GlobalForward.RightVec() * searchCellWidth * (float)item.X + oriented2DArea.GlobalForward * searchCellWidth * (float)item.Y;
				oriented2DArea.SetGlobalCenter(ref vec);
				bool flag = !checkBoundaries || NavalShipsLogic.IsPositionInsideBoundaries(vec, boundaryToCheck, team);
				flag2 = (flag && this.IsAreaFreeOfShipCollision(oriented2DArea, clearanceMargin, ignoreShipIndex));
				if (!flag2 && value.Item1 < searchCellDistance)
				{
					int num = value.Item1 + 1;
					int num2 = num + (flag ? 0 : searchCellDistance);
					if (item.X <= 0)
					{
						this._tmpCollisionFreeFrameSearchQueue.Enqueue(num2, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X - 1, item.Y)));
					}
					if (item.X >= 0)
					{
						this._tmpCollisionFreeFrameSearchQueue.Enqueue(num2, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X + 1, item.Y)));
					}
					if (item.X == 0)
					{
						if (item.Y >= 0)
						{
							this._tmpCollisionFreeFrameSearchQueue.Enqueue(num2, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X, item.Y + 1)));
						}
						if (item.Y <= 0)
						{
							this._tmpCollisionFreeFrameSearchQueue.Enqueue(num2, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X, item.Y - 1)));
						}
					}
				}
			}
			while (!Extensions.IsEmpty<KeyValuePair<int, ValueTuple<int, Vec2i>>>(this._tmpCollisionFreeFrameSearchQueue) && !flag2);
			collisionFreeFrame = MatrixFrame.Identity;
			if (flag2)
			{
				Vec3 origin = oriented2DArea.GlobalCenter.ToVec3(0f);
				origin.z = base.Mission.Scene.GetWaterLevelAtPosition(oriented2DArea.GlobalCenter, true, false);
				collisionFreeFrame.origin = origin;
				Vec2 vec2 = forward;
				collisionFreeFrame.rotation.f = vec2.ToVec3(0f);
				collisionFreeFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			return flag2;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0006F078 File Offset: 0x0006D278
		public int GetBattleSizeFromShipAssignments()
		{
			float num = 0f;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					ShipAssignment shipAssignment = this._shipAssignments[i, j];
					if (shipAssignment.IsSet)
					{
						num += (float)shipAssignment.ShipOrigin.TotalCrewCapacity;
					}
				}
			}
			num *= 2.5f;
			return (int)num;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0006F0D4 File Offset: 0x0006D2D4
		public bool FindAssignmentOfShipOrigin(IShipOrigin shipOrigin, out ShipAssignment shipAssignment)
		{
			shipAssignment = null;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					ShipAssignment shipAssignment2 = this._shipAssignments[i, j];
					if (shipAssignment2.HasMissionShip && shipAssignment2.MissionShip.ShipOrigin == shipOrigin)
					{
						shipAssignment = shipAssignment2;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0006F127 File Offset: 0x0006D327
		public void SetTeleportShips(bool value)
		{
			this.IsTeleportingShips = value;
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0006F130 File Offset: 0x0006D330
		public void TeleportShip(MissionShip ship, MatrixFrame targetFrame, bool checkFreeArea, bool anchorShip = false, bool snapToWater = true)
		{
			MatrixFrame globalFrame = ship.GameEntity.GetGlobalFrame();
			this.TeleportShipAux(ship, ref targetFrame, checkFreeArea, anchorShip, snapToWater);
			Action<MissionShip, MatrixFrame, MatrixFrame> shipTeleportedEvent = this.ShipTeleportedEvent;
			if (shipTeleportedEvent == null)
			{
				return;
			}
			shipTeleportedEvent(ship, globalFrame, targetFrame);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0006F170 File Offset: 0x0006D370
		public bool IsAreaFreeOfShipCollision(in Oriented2DArea area, float clearanceMargin = 1f, int ignoreShipIndex = -1)
		{
			foreach (MissionShip missionShip in this._allShips)
			{
				if (missionShip.Index != ignoreShipIndex && missionShip.Physics.NavalSinkingState != NavalPhysics.SinkingState.Sunk)
				{
					Oriented2DArea globalMaximal2DArea = missionShip.Physics.GetGlobalMaximal2DArea();
					Oriented2DArea oriented2DArea = area;
					if (oriented2DArea.Overlaps(ref globalMaximal2DArea, clearanceMargin))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0006F1FC File Offset: 0x0006D3FC
		public bool IsAShipAssignedToFormation(Formation formation)
		{
			return this.GetShipAssignment(formation.Team.TeamSide, formation.FormationIndex).HasMissionShip;
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0006F21C File Offset: 0x0006D41C
		public bool IsShipAssignedToFormation(MissionShip ship, Formation formation)
		{
			ShipAssignment shipAssignment = this.GetShipAssignment(formation.Team.TeamSide, formation.FormationIndex);
			return shipAssignment.HasMissionShip && shipAssignment.MissionShip == ship;
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0006F254 File Offset: 0x0006D454
		public void ClearShipAssignments()
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					TeamSideEnum teamSide = i;
					this.ClearShipAssignment(teamSide, j);
				}
			}
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0006F284 File Offset: 0x0006D484
		public ShipAssignment SetShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
			ShipAssignment shipAssignment = this._shipAssignments[teamSide, formationIndex];
			shipAssignment.Set(shipOrigin);
			return shipAssignment;
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0006F29C File Offset: 0x0006D49C
		public MissionShip SpawnShip(IShipOrigin shipOrigin, in MatrixFrame shipFrame, Team team, Formation formation = null, bool spawnAnchored = false, FormationClass formationSearchRange = 8, bool checkForFreeArea = true)
		{
			if (formation == null)
			{
				formation = this.FindFirstFormationWithoutShip(team, formationSearchRange);
			}
			TeamSideEnum teamSide = team.TeamSide;
			FormationClass formationIndex = formation.FormationIndex;
			this.GetShipAssignment(teamSide, formationIndex).Set(shipOrigin);
			return this.SpawnShip(formation, shipFrame, spawnAnchored, checkForFreeArea);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0006F2E4 File Offset: 0x0006D4E4
		public MissionShip SpawnShip(Formation formation, in MatrixFrame spawnFrame, bool spawnAnchored = true, bool checkForFreeArea = true)
		{
			TeamSideEnum teamSide = formation.Team.TeamSide;
			FormationClass formationIndex = formation.FormationIndex;
			int num = teamSide;
			ShipAssignment shipAssignment = this._shipAssignments[num, formationIndex];
			MatrixFrame matrixFrame = spawnFrame;
			IMissionDeploymentPlan deploymentPlan = base.Mission.DeploymentPlan;
			bool flag = deploymentPlan.IsPlanMade(formation.Team);
			if (matrixFrame.IsZero && flag)
			{
				matrixFrame = deploymentPlan.GetDeploymentFrame(formation.Team);
			}
			if (matrixFrame.IsZero)
			{
				matrixFrame = this.GetMeanFrameOfTeamShips(teamSide);
			}
			if (checkForFreeArea)
			{
				Vec2 asVec = matrixFrame.origin.AsVec2;
				Vec2 vec = matrixFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				Vec2 deploymentArea = shipAssignment.MissionShipObject.DeploymentArea;
				MatrixFrame matrixFrame2;
				if (this.GetCollisionFreeShipFrame(asVec, vec, deploymentArea, out matrixFrame2, true, flag ? NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary : NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, formation.Team, 1f, 400, 1f, -1))
				{
					matrixFrame = matrixFrame2;
				}
			}
			float waterLevelAtPosition = base.Mission.Scene.GetWaterLevelAtPosition(matrixFrame.origin.AsVec2, true, true);
			matrixFrame.origin.z = waterLevelAtPosition;
			MissionShip missionShip = LinQuick.FirstOrDefaultQ<MissionShip>(this._removedShipsPool, (MissionShip ship) => ship.ShipOrigin == shipAssignment.ShipOrigin);
			MissionShip missionShip2;
			if (missionShip != null)
			{
				this._removedShipsPool.Remove(missionShip);
				missionShip.SetFormation(formation);
				missionShip.SetRemoved(false);
				missionShip.SetEnabledAndMakeVisible(true, true);
				shipAssignment.SetMissionShip(missionShip);
				missionShip2 = missionShip;
				missionShip2.ResetFormationPositioning();
			}
			else
			{
				MissionShipFactory.CreateMissionShip(this._shipIndexGenerator, shipAssignment, this, matrixFrame);
				this._shipIndexGenerator++;
				missionShip2 = shipAssignment.MissionShip;
			}
			this._allShips.Add(missionShip2);
			if (missionShip != null)
			{
				this.TeleportShipAux(missionShip2, ref matrixFrame, false, false, true);
			}
			if (spawnAnchored)
			{
				missionShip2.SetAnchor(true, true, 1f);
			}
			Action<MissionShip> shipSpawnedEvent = this.ShipSpawnedEvent;
			if (shipSpawnedEvent != null)
			{
				shipSpawnedEvent(missionShip2);
			}
			return missionShip2;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0006F4E8 File Offset: 0x0006D6E8
		public void RemoveShip(MissionShip ship)
		{
			ShipAssignment shipAssignment;
			this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			if (shipAssignment != null)
			{
				this.RemoveShipAux(shipAssignment);
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0006F510 File Offset: 0x0006D710
		public void RemoveShip(Formation formation)
		{
			TeamSideEnum teamSide = formation.Team.TeamSide;
			ShipAssignment shipAssignment = this.GetShipAssignment(teamSide, formation.FormationIndex);
			this.RemoveShipAux(shipAssignment);
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x0006F540 File Offset: 0x0006D740
		public void TransferShipToFormation(MissionShip ship, Formation toFormation)
		{
			ShipAssignment shipAssignment;
			this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			this.TransferShipToFormation(ship.ShipOrigin, shipAssignment.Formation, toFormation);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x0006F570 File Offset: 0x0006D770
		public void TransferShipToTeam(MissionShip ship, Team targetTeam, Formation targetFormation = null, FormationClass searchRange = 8)
		{
			ShipAssignment shipAssignment;
			bool flag = this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			if (targetFormation == null)
			{
				targetFormation = this.FindFirstFormationWithoutShip(targetTeam, searchRange);
			}
			Action<MissionShip, Team, Formation> beforeShipTransferredToTeamEvent = this.BeforeShipTransferredToTeamEvent;
			if (beforeShipTransferredToTeamEvent != null)
			{
				beforeShipTransferredToTeamEvent(ship, targetTeam, targetFormation);
			}
			Team team = ship.Team;
			Formation formation = ship.Formation;
			ShipAssignment shipAssignment2 = this.GetShipAssignment(targetFormation.Team.TeamSide, targetFormation.FormationIndex);
			if (flag)
			{
				shipAssignment.RemoveShip();
				shipAssignment.Clear();
			}
			shipAssignment2.Set(ship.ShipOrigin);
			shipAssignment2.SetMissionShip(ship);
			ship.SetFormation(targetFormation);
			Action<MissionShip, Team, Formation> shipTransferredToTeamEvent = this.ShipTransferredToTeamEvent;
			if (shipTransferredToTeamEvent == null)
			{
				return;
			}
			shipTransferredToTeamEvent(ship, team, formation);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0006F610 File Offset: 0x0006D810
		private void RefreshTeamAIBehaviorShipReferences(Team team)
		{
			foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.AI != null)
				{
					for (int i = 0; i < formation.AI.BehaviorCount; i++)
					{
						NavalBehaviorComponent navalBehaviorComponent;
						if ((navalBehaviorComponent = (formation.AI.GetBehaviorAtIndex(i) as NavalBehaviorComponent)) != null)
						{
							navalBehaviorComponent.RefreshShipReferences();
						}
					}
				}
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0006F698 File Offset: 0x0006D898
		public void SwapShipsBetweenTeams(MissionShip ship, Formation targetFormation)
		{
			Formation formation = ship.Formation;
			ShipAssignment shipAssignment;
			this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			ShipAssignment shipAssignment2 = this.GetShipAssignment(targetFormation.Team.TeamSide, targetFormation.FormationIndex);
			shipAssignment.SetMissionShip(shipAssignment2.MissionShip);
			shipAssignment2.SetMissionShip(ship);
			shipAssignment.MissionShip.SetFormation(null);
			shipAssignment2.MissionShip.SetFormation(null);
			shipAssignment.MissionShip.SetFormation(formation);
			shipAssignment2.MissionShip.SetFormation(targetFormation);
			ShipController controller = shipAssignment.MissionShip.Controller;
			ShipControllerType controllerType = (controller != null) ? controller.ControllerType : ShipControllerType.None;
			MissionShip missionShip = shipAssignment.MissionShip;
			ShipController controller2 = shipAssignment2.MissionShip.Controller;
			missionShip.SetController((controller2 != null) ? controller2.ControllerType : ShipControllerType.None, true);
			shipAssignment2.MissionShip.SetController(controllerType, true);
			foreach (MissionShip missionShip2 in this.AllShips)
			{
				missionShip2.ShipOrder.OnShipSwappedBetweenTeams(shipAssignment.MissionShip, shipAssignment2.MissionShip);
			}
			((TeamAINavalComponent)formation.Team.TeamAI).TeamNavalQuerySystem.ForceExpireAll();
			((TeamAINavalComponent)targetFormation.Team.TeamAI).TeamNavalQuerySystem.ForceExpireAll();
			Action<MissionShip, MissionShip, Formation, Formation> shipsSwappedBetweenFormationsEvent = this.ShipsSwappedBetweenFormationsEvent;
			if (shipsSwappedBetweenFormationsEvent != null)
			{
				shipsSwappedBetweenFormationsEvent(ship, shipAssignment.MissionShip, formation, targetFormation);
			}
			this.RefreshTeamAIBehaviorShipReferences(formation.Team);
			this.RefreshTeamAIBehaviorShipReferences(targetFormation.Team);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0006F81C File Offset: 0x0006DA1C
		public Formation FindFirstFormationWithoutShip(Team team, FormationClass searchRange = 8)
		{
			int teamSide = team.TeamSide;
			FormationClass formationClass = 11;
			for (int i = 0; i < searchRange; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[teamSide, i];
				if (!shipAssignment.IsSet && !shipAssignment.HasMissionShip)
				{
					formationClass = shipAssignment.FormationIndex;
					break;
				}
			}
			Formation result;
			if (formationClass != 11)
			{
				result = team.GetFormation(formationClass);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0006F87C File Offset: 0x0006DA7C
		public void SetTeamShipDeploymentLimit(TeamSideEnum teamSide, NavalShipDeploymentLimit deploymentLimit)
		{
			this._teamDeploymentLimits[teamSide] = deploymentLimit;
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0006F88C File Offset: 0x0006DA8C
		public void TransferShipToFormation(IShipOrigin shipOrigin, Formation fromFormation, Formation toFormation)
		{
			int teamSide = fromFormation.Team.TeamSide;
			int formationIndex = fromFormation.FormationIndex;
			int formationIndex2 = toFormation.FormationIndex;
			ShipAssignment shipAssignment = this._shipAssignments[teamSide, formationIndex];
			ShipAssignment shipAssignment2 = this._shipAssignments[teamSide, formationIndex2];
			MissionShip missionShip = shipAssignment.MissionShip;
			Action<MissionShip, Formation> beforeShipTransferredToFormationEvent = this.BeforeShipTransferredToFormationEvent;
			if (beforeShipTransferredToFormationEvent != null)
			{
				beforeShipTransferredToFormationEvent(missionShip, toFormation);
			}
			if (!shipAssignment2.IsSet)
			{
				shipAssignment2.Set(missionShip.ShipOrigin);
			}
			shipAssignment2.SetMissionShip(missionShip);
			shipAssignment.RemoveShip();
			shipAssignment.Clear();
			missionShip.SetFormation(toFormation);
			missionShip.ResetFormationPositioning();
			Action<MissionShip, Formation> shipTransferredToFormationEvent = this.ShipTransferredToFormationEvent;
			if (shipTransferredToFormationEvent == null)
			{
				return;
			}
			shipTransferredToFormationEvent(missionShip, fromFormation);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0006F934 File Offset: 0x0006DB34
		public void OnAgentSteppedShipChanged(Agent agent, MissionShip newShip)
		{
			agent.UpdateAgentStats();
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0006F93C File Offset: 0x0006DB3C
		public int GetShipDeploymentLimit(TeamSideEnum teamSide, out NavalShipDeploymentLimit deploymentLimit)
		{
			deploymentLimit = this._teamDeploymentLimits[teamSide];
			return deploymentLimit.NetDeploymentLimit;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0006F956 File Offset: 0x0006DB56
		public void SetCanHaveConnectionCooldown(bool value)
		{
			this.CanHaveConnectionCooldown = value;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0006F960 File Offset: 0x0006DB60
		private void ClearShipAssignment(TeamSideEnum teamSide, int formationIndex)
		{
			this._shipAssignments[teamSide, formationIndex];
			this._shipAssignments[teamSide, formationIndex].Clear();
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0006F990 File Offset: 0x0006DB90
		bool IVehicleHandler.IsAgentInVehicle(Agent agent, out WeakGameEntity vehicleEntity)
		{
			foreach (MissionShip missionShip in this.AllShips)
			{
				if (missionShip.GetIsAgentOnShip(agent))
				{
					vehicleEntity = missionShip.GameEntity;
					return true;
				}
			}
			vehicleEntity = WeakGameEntity.Invalid;
			return false;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0006FA04 File Offset: 0x0006DC04
		private void RemoveShipAux(ShipAssignment shipAssignment)
		{
			MissionShip shipToRemove = shipAssignment.MissionShip;
			Action<MissionShip> beforeShipRemovedEvent = this.BeforeShipRemovedEvent;
			if (beforeShipRemovedEvent != null)
			{
				beforeShipRemovedEvent(shipToRemove);
			}
			shipAssignment.RemoveShip();
			shipAssignment.Clear();
			this._allShips.RemoveAll((MissionShip s) => s == shipToRemove);
			Action<MissionShip> shipRemovedEvent = this.ShipRemovedEvent;
			if (shipRemovedEvent != null)
			{
				shipRemovedEvent(shipToRemove);
			}
			shipToRemove.SetFormation(null);
			shipToRemove.SetRemoved(true);
			WeakGameEntity gameEntity = shipToRemove.GameEntity;
			if (this.IsDeploymentMode && !this.IsMissionEnding)
			{
				MatrixFrame globalFrame = shipToRemove.GlobalFrame;
				globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				gameEntity.SetGlobalFrame(ref globalFrame, true);
				GameEntityPhysicsExtensions.SetAngularVelocity(gameEntity, Vec3.Zero);
				GameEntityPhysicsExtensions.SetLinearVelocity(gameEntity, Vec3.Zero);
				shipToRemove.SetDisabledAndMakeInvisible(true, true);
				this._removedShipsPool.Add(shipToRemove);
				return;
			}
			base.Mission.Scene.RemoveEntity(gameEntity, 121);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0006FB14 File Offset: 0x0006DD14
		private void TeleportShipAux(MissionShip ship, ref MatrixFrame targetFrame, bool checkFreeArea, bool anchorShip = false, bool snapToWater = true)
		{
			if (checkFreeArea)
			{
				Vec2 asVec = targetFrame.origin.AsVec2;
				Vec2 vec = targetFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				Vec2 deploymentArea = ship.MissionShipObject.DeploymentArea;
				MatrixFrame matrixFrame;
				if (this.GetCollisionFreeShipFrame(asVec, vec, deploymentArea, out matrixFrame, true, (base.Mission.Mode == 6) ? NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary : NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, ship.Team, 1f, 400, 1f, ship.Index))
				{
					targetFrame = matrixFrame;
				}
			}
			if (snapToWater)
			{
				targetFrame.origin.z = base.Mission.Scene.GetWaterLevelAtPosition(new Vec2(targetFrame.origin.x, targetFrame.origin.y), true, false);
				targetFrame.origin.z = targetFrame.origin.z - ship.Physics.StabilitySubmergedHeightOfShip;
			}
			ship.GameEntity.SetGlobalFrame(ref targetFrame, true);
			ship.GameEntity.UpdateAttachedNavigationMeshFaces();
			ship.ResetFormationPositioning();
			if (anchorShip)
			{
				ship.SetAnchor(true, true, 1f);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0006FC27 File Offset: 0x0006DE27
		public static bool IsPositionInsideBoundaries(in Vec2 position, NavalShipsLogic.NavalBoundaryCheckType boundaryType = NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, Team team = null)
		{
			if (boundaryType == NavalShipsLogic.NavalBoundaryCheckType.HardBoundary)
			{
				return Mission.Current.IsPositionInsideHardBoundaries(position);
			}
			return boundaryType == NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary && Mission.Current.DeploymentPlan.IsPositionInsideDeploymentBoundaries(team, ref position);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0006FC54 File Offset: 0x0006DE54
		private static bool FindAndRemoveClosestDeckFrameToPosition(MBList<MatrixFrame> deckFrames, in Vec3 position, out MatrixFrame foundFrame)
		{
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < deckFrames.Count; i++)
			{
				float lengthSquared = (deckFrames[i].origin - position).LengthSquared;
				if (lengthSquared <= num2)
				{
					num = i;
					num2 = lengthSquared;
				}
			}
			if (num >= 0)
			{
				foundFrame = deckFrames[num];
				Vec3 vec = 1f * Vec3.Up;
				foundFrame.origin += vec;
				deckFrames.RemoveAt(num);
				return true;
			}
			foundFrame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x040008E3 RID: 2275
		public const float NavalBattleSizeFactor = 2.5f;

		// Token: 0x040008E4 RID: 2276
		public const int MaxTeamShipDeploymentLimit = 8;

		// Token: 0x040008EA RID: 2282
		private readonly Dictionary<int, Mission.Missile> _shipSiegeEngineMissileDictionary;

		// Token: 0x040008EB RID: 2283
		private readonly ShipAssignment[,] _shipAssignments;

		// Token: 0x040008EC RID: 2284
		private readonly MBList<MissionShip> _allShips;

		// Token: 0x040008ED RID: 2285
		private readonly NavalShipDeploymentLimit[] _teamDeploymentLimits;

		// Token: 0x040008EE RID: 2286
		private readonly MBList<MissionShip> _removedShipsPool;

		// Token: 0x040008EF RID: 2287
		private int _shipIndexGenerator;

		// Token: 0x040008F0 RID: 2288
		[TupleElementNames(new string[]
		{
			"distance",
			"index"
		})]
		private readonly PriorityQueue<int, ValueTuple<int, Vec2i>> _tmpCollisionFreeFrameSearchQueue;

		// Token: 0x02000221 RID: 545
		public enum NavalBoundaryCheckType
		{
			// Token: 0x04000F0E RID: 3854
			HardBoundary,
			// Token: 0x04000F0F RID: 3855
			DeploymentBoundary
		}

		// Token: 0x02000222 RID: 546
		// (Invoke) Token: 0x06001940 RID: 6464
		public delegate bool ShipFilter(ShipAssignment assignment);
	}
}
