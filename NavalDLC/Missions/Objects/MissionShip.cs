using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.DWA;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.MountAndBlade.Objects.Usables;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000097 RID: 151
	public class MissionShip : MissionObject
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00045E72 File Offset: 0x00044072
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00045E79 File Offset: 0x00044079
		public static int MaxShipIndex { get; private set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00045E81 File Offset: 0x00044081
		public bool AnyActiveFormationTroopOnShip
		{
			get
			{
				return this._anyActiveFormationTroopOnShip.Value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x00045E8E File Offset: 0x0004408E
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x00045E96 File Offset: 0x00044096
		public int Index { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00045E9F File Offset: 0x0004409F
		public bool IsRemoved
		{
			get
			{
				return this._isRemoved;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00045EA8 File Offset: 0x000440A8
		public MatrixFrame GlobalFrame
		{
			get
			{
				return base.GameEntity.GetGlobalFrame();
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00045EC3 File Offset: 0x000440C3
		public MBReadOnlyList<MatrixFrame> OuterDeckLocalFrames
		{
			get
			{
				return this._outerDeckLocalFrames;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00045ECB File Offset: 0x000440CB
		public MBReadOnlyList<MatrixFrame> InnerDeckLocalFrames
		{
			get
			{
				return this._innerDeckLocalFrames;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00045ED3 File Offset: 0x000440D3
		public MBReadOnlyList<MatrixFrame> CrewSpawnLocalFrames
		{
			get
			{
				return this._crewSpawnLocalFrames;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00045EDB File Offset: 0x000440DB
		public int DeckFrameCount
		{
			get
			{
				return this._innerDeckLocalFrames.Count + this._outerDeckLocalFrames.Count;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00045EF4 File Offset: 0x000440F4
		public MBReadOnlyList<GameEntity> BannerEntities
		{
			get
			{
				return this._bannerEntities;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00045EFC File Offset: 0x000440FC
		public MBReadOnlyList<GameEntity> SailMeshEntities
		{
			get
			{
				return this._sailMeshEntities;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00045F04 File Offset: 0x00044104
		public Banner Banner
		{
			get
			{
				IShipOrigin shipOrigin = this.ShipOrigin;
				Formation formation = this.Formation;
				Banner result;
				if ((result = ShipHelper.GetShipBanner(shipOrigin, (formation != null) ? formation.Captain : null)) == null)
				{
					Team team = this.Team;
					if (team == null)
					{
						return null;
					}
					result = team.Banner;
				}
				return result;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00045F38 File Offset: 0x00044138
		[TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})]
		public ValueTuple<uint, uint> SailColors
		{
			[return: TupleElementNames(new string[]
			{
				"sailColor1",
				"sailColor2"
			})]
			get
			{
				IShipOrigin shipOrigin = this.ShipOrigin;
				Formation formation = this.Formation;
				return ShipHelper.GetSailColors(shipOrigin, (formation != null) ? formation.Captain : null);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00045F57 File Offset: 0x00044157
		public NavalPhysics Physics
		{
			get
			{
				return this._physics;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00045F5F File Offset: 0x0004415F
		public float MaxHealth
		{
			get
			{
				return this.ShipOrigin.MaxHitPoints;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00045F6C File Offset: 0x0004416C
		public float MaxFireHealth
		{
			get
			{
				return this.ShipOrigin.MaxFireHitPoints;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00045F79 File Offset: 0x00044179
		public float MaxPartialHealth
		{
			get
			{
				return this.MaxHealth * this._missionShipObject.PartialHitPointsRatio;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x00045F8D File Offset: 0x0004418D
		public int TotalCrewCapacity
		{
			get
			{
				return this.ShipOrigin.TotalCrewCapacity;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00045F9A File Offset: 0x0004419A
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00045FA2 File Offset: 0x000441A2
		public int CrewSizeOnMainDeck { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00045FAB File Offset: 0x000441AB
		public int CrewSizeOnLowerDeck
		{
			get
			{
				return this.ShipOrigin.TotalCrewCapacity - this.CrewSizeOnMainDeck;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00045FBF File Offset: 0x000441BF
		public bool HasController
		{
			get
			{
				return this.Controller != null;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00045FCA File Offset: 0x000441CA
		public AIShipController AIController
		{
			get
			{
				return (AIShipController)this.Controller;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00045FD7 File Offset: 0x000441D7
		public bool IsAIControlled
		{
			get
			{
				return this.HasController && this.Controller.IsAIControlled;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00045FEE File Offset: 0x000441EE
		public bool IsPlayerControlled
		{
			get
			{
				return this.HasController && this.Controller.IsPlayerControlled;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00046005 File Offset: 0x00044205
		public bool IsFormationAndShipAIControlled
		{
			get
			{
				return this.Formation != null && this.Formation.IsAIControlled && this.IsAIControlled;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00046024 File Offset: 0x00044224
		public PlayerShipController PlayerController
		{
			get
			{
				return (PlayerShipController)this.Controller;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00046031 File Offset: 0x00044231
		public FormationClass FormationIndex
		{
			get
			{
				Formation formation = this.Formation;
				if (formation == null)
				{
					return 0;
				}
				return formation.FormationIndex;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00046044 File Offset: 0x00044244
		public BattleSideEnum BattleSide
		{
			get
			{
				Team team = this.Team;
				if (team == null)
				{
					return -1;
				}
				return team.Side;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00046057 File Offset: 0x00044257
		public MissionShipObject MissionShipObject
		{
			get
			{
				return this._missionShipObject;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0004605F File Offset: 0x0004425F
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00046067 File Offset: 0x00044267
		public NavalShipsLogic ShipsLogic { get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00046070 File Offset: 0x00044270
		public Team Team
		{
			get
			{
				Formation formation = this.Formation;
				if (formation == null)
				{
					return null;
				}
				return formation.Team;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00046083 File Offset: 0x00044283
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x0004608B File Offset: 0x0004428B
		public Formation Formation { get; private set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00046094 File Offset: 0x00044294
		public Agent Captain
		{
			get
			{
				Formation formation = this.Formation;
				if (formation == null)
				{
					return null;
				}
				return formation.Captain;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x000460A7 File Offset: 0x000442A7
		public bool IsInitialized
		{
			get
			{
				return this._missionShipObject != null;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000460B2 File Offset: 0x000442B2
		public bool IsRetreating
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x000460B5 File Offset: 0x000442B5
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x000460BD File Offset: 0x000442BD
		public MissionShip.SailState ShipSailState { get; private set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000460C6 File Offset: 0x000442C6
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000460CE File Offset: 0x000442CE
		public bool HasCustomSailSetting { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x000460D7 File Offset: 0x000442D7
		public bool IsSinking
		{
			get
			{
				return this._physics.NavalSinkingState == NavalPhysics.SinkingState.Sinking || this._physics.NavalSinkingState == NavalPhysics.SinkingState.Sunk;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x000460F7 File Offset: 0x000442F7
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x000460FF File Offset: 0x000442FF
		public ShipOrder ShipOrder { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00046108 File Offset: 0x00044308
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x00046110 File Offset: 0x00044310
		public IShipOrigin ShipOrigin { get; private set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00046119 File Offset: 0x00044319
		public bool IsPlayerShip
		{
			get
			{
				Agent main = Agent.Main;
				MissionShip missionShip;
				if (main == null)
				{
					missionShip = null;
				}
				else
				{
					AgentNavalComponent component = main.GetComponent<AgentNavalComponent>();
					missionShip = ((component != null) ? component.FormationShip : null);
				}
				return missionShip == this;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0004613B File Offset: 0x0004433B
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00046143 File Offset: 0x00044343
		public MatrixFrame RallyFrame { get; private set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0004614C File Offset: 0x0004434C
		public float HitPoints
		{
			get
			{
				return this.ShipOrigin.HitPoints;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00046159 File Offset: 0x00044359
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00046161 File Offset: 0x00044361
		public float FireHitPoints { get; private set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0004616A File Offset: 0x0004436A
		public float VisualRudderRotationPercentage
		{
			get
			{
				return this._actuators.VisualRudderLocalRotation / this.MissionShipObject.RudderRotationMax;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00046183 File Offset: 0x00044383
		public float VisualRudderRotation
		{
			get
			{
				return this._actuators.VisualRudderLocalRotation;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00046190 File Offset: 0x00044390
		public float SailTargetSetting
		{
			get
			{
				MissionSail missionSail = this._actuators.Sails.FirstOrDefault<MissionSail>();
				if (missionSail == null)
				{
					return 0f;
				}
				return missionSail.TargetSailSetting;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x000461B1 File Offset: 0x000443B1
		public MBReadOnlyList<MissionSail> Sails
		{
			get
			{
				return this._actuators.Sails;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000461BE File Offset: 0x000443BE
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x000461C6 File Offset: 0x000443C6
		public ulong ShipUniqueBitwiseID { get; private set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000461CF File Offset: 0x000443CF
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x000461D7 File Offset: 0x000443D7
		public ulong ShipIslandCombinedID { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x000461E0 File Offset: 0x000443E0
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x000461E8 File Offset: 0x000443E8
		public bool IsShipOrderActive { get; private set; } = true;

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x000461F1 File Offset: 0x000443F1
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x000461F9 File Offset: 0x000443F9
		public bool IsClimbingMachineStandAloneTickingActive { get; private set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00046202 File Offset: 0x00044402
		public MBReadOnlyList<ShipAttachmentMachine> AttachmentMachines
		{
			get
			{
				return this._attachmentMachines;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0004620A File Offset: 0x0004440A
		public MBReadOnlyList<ShipAttachmentPointMachine> AttachmentPointMachines
		{
			get
			{
				return this._attachmentPointMachines;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00046212 File Offset: 0x00044412
		public MBReadOnlyList<ShipShieldComponent> Shields
		{
			get
			{
				return this._shields;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0004621A File Offset: 0x0004441A
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x00046222 File Offset: 0x00044422
		public ClimbingMachineDetachment ClimbingMachineDetachment { get; private set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0004622B File Offset: 0x0004442B
		public MBReadOnlyList<ShipAttachmentMachine> ShipAttachmentMachines
		{
			get
			{
				return this._shipAttachmentMachines;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00046233 File Offset: 0x00044433
		public MBReadOnlyList<ShipOarMachine> LeftSideShipOarMachines
		{
			get
			{
				return this._leftSideShipOarMachines;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0004623B File Offset: 0x0004443B
		public MBReadOnlyList<ShipOarMachine> RightSideShipOarMachines
		{
			get
			{
				return this._rightSideShipOarMachines;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00046243 File Offset: 0x00044443
		public MBReadOnlyList<ShipOarMachine> ShipOarMachines
		{
			get
			{
				return this._shipOarMachines;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0004624B File Offset: 0x0004444B
		public MBReadOnlyList<ClimbingMachine> ClimbingMachines
		{
			get
			{
				return this._climbingMachines;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00046253 File Offset: 0x00044453
		public MBReadOnlyList<ShipUnmannedOar> ShipUnmannedOars
		{
			get
			{
				return this._shipUnmannedOars;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0004625B File Offset: 0x0004445B
		public MBReadOnlyList<DestructableComponent> AllDestructableComponents
		{
			get
			{
				return this._allDestructibleComponents;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00046263 File Offset: 0x00044463
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0004626B File Offset: 0x0004446B
		public ShipControllerMachine ShipControllerMachine { get; private set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00046274 File Offset: 0x00044474
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0004627C File Offset: 0x0004447C
		public SoundEvent SailBurningSoundEvent { get; private set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00046285 File Offset: 0x00044485
		public ShipInputRecord InputRecord
		{
			get
			{
				return this._inputRecord;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0004628D File Offset: 0x0004448D
		public float MaxSailHitPoints
		{
			get
			{
				return this.ShipOrigin.MaxSailHitPoints;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0004629A File Offset: 0x0004449A
		public float SailHitPoints
		{
			get
			{
				return this.ShipOrigin.SailHitPoints;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x000462A7 File Offset: 0x000444A7
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x000462AF File Offset: 0x000444AF
		public bool IsDeployed { get; private set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x000462B8 File Offset: 0x000444B8
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x000462C0 File Offset: 0x000444C0
		public bool CanBeTakenOver { get; private set; } = true;

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x000462C9 File Offset: 0x000444C9
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000462D1 File Offset: 0x000444D1
		public Agent SailBurnerAgent { get; private set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000462DA File Offset: 0x000444DA
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000462E2 File Offset: 0x000444E2
		public ShipController Controller { get; private set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x000462EB File Offset: 0x000444EB
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x000462F3 File Offset: 0x000444F3
		public RangedSiegeWeapon ShipSiegeWeapon { get; private set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x000462FC File Offset: 0x000444FC
		public bool HasDWAAgent
		{
			get
			{
				return this._dwaAgentDelegate != null;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00046307 File Offset: 0x00044507
		public int DWAAgentId
		{
			get
			{
				return this._dwaAgentDelegate.Id;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00046314 File Offset: 0x00044514
		public ref readonly DWAAgentState DWAAgentState
		{
			get
			{
				return this._dwaAgentDelegate.State;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00046321 File Offset: 0x00044521
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x00046329 File Offset: 0x00044529
		public ShipPlacementDetachment ShipPlacementDetachment { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00046332 File Offset: 0x00044532
		public override TextObject HitObjectName
		{
			get
			{
				return new TextObject("{=1nbU1tV5}Ship", null);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0004633F File Offset: 0x0004453F
		public static uint MissionShipScriptNameHash
		{
			get
			{
				return MissionShip._missionShipScriptNameHash;
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00046348 File Offset: 0x00044548
		public MissionShip()
		{
			this._anyActiveFormationTroopOnShip = new QueryData<bool>(delegate()
			{
				if (this.Formation == null || this.Formation.CountOfUnits <= 0)
				{
					return false;
				}
				using (List<IFormationUnit>.Enumerator enumerator = this.Formation.Arrangement.GetAllUnits().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Agent agent;
						if ((agent = (enumerator.Current as Agent)) != null)
						{
							AgentMovementMode agentMovementMode = agent.MovementMode & 3;
							if (agentMovementMode != 2 && agentMovementMode != 3)
							{
								return true;
							}
						}
					}
				}
				using (List<Agent>.Enumerator enumerator2 = this.Formation.DetachedUnits.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Agent agent2;
						if ((agent2 = enumerator2.Current) != null)
						{
							AgentMovementMode agentMovementMode2 = agent2.MovementMode & 3;
							if (agentMovementMode2 != 2 && agentMovementMode2 != 3)
							{
								return true;
							}
						}
					}
				}
				return false;
			}, 5f);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000463E0 File Offset: 0x000445E0
		public void BreakAllExistingConnections()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._shipAttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null)
				{
					shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					shipAttachmentPointMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
				}
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00046490 File Offset: 0x00044690
		public bool IsConnectionBlocked()
		{
			return this._connectionBlockedShipTime > Mission.Current.CurrentTime;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000464A4 File Offset: 0x000446A4
		public bool IsConnectionPermanentlyBlocked()
		{
			return MBMath.ApproximatelyEqualsTo(this._connectionBlockedShipTime, float.MaxValue, 1E-05f);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000464BB File Offset: 0x000446BB
		public bool IsDisconnectionBlocked()
		{
			return this._disconnectionBlockedShipTime > Mission.Current.CurrentTime;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000464CF File Offset: 0x000446CF
		public void BlockConnection()
		{
			this._connectionBlockedShipTime = float.MaxValue;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000464DC File Offset: 0x000446DC
		public void ResetDisconnectionBlock()
		{
			this._disconnectionBlockedShipTime = 0f;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x000464E9 File Offset: 0x000446E9
		public void ResetConnectionBlock()
		{
			this._connectionBlockedShipTime = 0f;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x000464F6 File Offset: 0x000446F6
		public void SetShipOrderActive(bool isOrderActive)
		{
			this.IsShipOrderActive = isOrderActive;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000464FF File Offset: 0x000446FF
		public void SetShipClimbingOrderStandAloneTickingActive(bool isShipClimbingMachineStandaloneTickingActive)
		{
			this.IsClimbingMachineStandAloneTickingActive = isShipClimbingMachineStandaloneTickingActive;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00046508 File Offset: 0x00044708
		public void SetFoldSailsOnBridgeConnection(bool value)
		{
			this._foldSailsOnBridgeConnection = value;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00046514 File Offset: 0x00044714
		public void OnShipConnected(ShipAttachmentMachine.ShipAttachment currentAttachment)
		{
			if (currentAttachment.AttachmentTarget.OwnerShip == this && currentAttachment.AttachmentSource.OwnerShip.BattleSide != this.BattleSide)
			{
				bool flag = true;
				foreach (ShipAttachmentMachine shipAttachmentMachine in this.ShipAttachmentMachines)
				{
					if (shipAttachmentMachine.CurrentAttachment != currentAttachment)
					{
						ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentMachine.CurrentAttachment;
						MissionShip missionShip;
						if (currentAttachment2 == null)
						{
							missionShip = null;
						}
						else
						{
							ShipAttachmentPointMachine attachmentTarget = currentAttachment2.AttachmentTarget;
							missionShip = ((attachmentTarget != null) ? attachmentTarget.OwnerShip : null);
						}
						if (missionShip == this && shipAttachmentMachine.CurrentAttachment.AttachmentSource.OwnerShip.BattleSide != this.BattleSide)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					this._disconnectionBlockedShipTime = Mission.Current.CurrentTime + 30f;
					this._connectionBlockedShipTime = 0f;
				}
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00046600 File Offset: 0x00044800
		public void OnShipDisconnected(ShipAttachmentMachine.ShipAttachment currentAttachment)
		{
			if (this.ShipsLogic.CanHaveConnectionCooldown && currentAttachment.AttachmentTarget.OwnerShip == this && this._connectionBlockedShipTime <= 0f)
			{
				this._connectionBlockedShipTime = Mission.Current.CurrentTime + 30f;
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00046640 File Offset: 0x00044840
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (this._isRemoved)
			{
				return 0;
			}
			ScriptComponentBehavior.TickRequirement tickRequirement = 52;
			if (Mission.Current != null)
			{
				tickRequirement |= 2;
			}
			return tickRequirement;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00046668 File Offset: 0x00044868
		public override void OnDeploymentFinished()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				shipAttachmentMachine.OnDeploymentFinished();
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				shipAttachmentPointMachine.OnDeploymentFinished();
			}
			foreach (ShipOarMachine shipOarMachine in this._leftSideShipOarMachines)
			{
				shipOarMachine.OnDeploymentFinished();
			}
			foreach (ShipOarMachine shipOarMachine2 in this._rightSideShipOarMachines)
			{
				shipOarMachine2.OnDeploymentFinished();
			}
			foreach (ClimbingMachine climbingMachine in this._climbingMachines)
			{
				climbingMachine.OnDeploymentFinished();
			}
			this.ShipControllerMachine.OnDeploymentFinished();
			RangedSiegeWeapon shipSiegeWeapon = this.ShipSiegeWeapon;
			if (shipSiegeWeapon != null)
			{
				shipSiegeWeapon.OnDeploymentFinished();
			}
			foreach (AmmoBarrelBase ammoBarrelBase in this._ammoBarrels)
			{
				ammoBarrelBase.OnDeploymentFinished();
			}
			MissionShipRam ram = this._ram;
			if (ram != null)
			{
				ram.OnDeploymentFinished();
			}
			this.SetSiegeWeaponsInitialAmmoCount();
			this.CrewSizeOnMainDeck = MissionGameModels.Current.MissionShipParametersModel.CalculateMainDeckCrewSize(this.ShipOrigin, this.Captain);
			this.SetAnchor(false, false, 1f);
			ShipWaterEffects firstScriptOfTypeRecursive = base.GameEntity.GetFirstScriptOfTypeRecursive<ShipWaterEffects>();
			if (firstScriptOfTypeRecursive != null)
			{
				firstScriptOfTypeRecursive.EnableWakeAndParticles();
			}
			this.IsDeployed = true;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00046878 File Offset: 0x00044A78
		private void SetSiegeWeaponsInitialAmmoCount()
		{
			if (this.ShipSiegeWeapon != null)
			{
				int startAmmo = MissionGameModels.Current.MissionSiegeEngineCalculationModel.CalculateShipSiegeWeaponAmmoCount(this.ShipOrigin, this.Captain, this.ShipSiegeWeapon);
				this.ShipSiegeWeapon.SetStartAmmo(startAmmo);
			}
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000468BC File Offset: 0x00044ABC
		public override void SetAbilityOfFaces(bool enabled)
		{
			if (this.DynamicNavmeshIdStart > 0)
			{
				for (int i = 0; i < 50; i++)
				{
					base.GameEntity.Scene.SetAbilityOfFacesWithId(this.DynamicNavmeshIdStart + i, enabled);
				}
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000468FC File Offset: 0x00044AFC
		public bool IsAgentOnShipNavmesh(int testedNavmeshID)
		{
			return testedNavmeshID >= this.DynamicNavmeshIdStart && testedNavmeshID < this.DynamicNavmeshIdStart + 50;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00046915 File Offset: 0x00044B15
		public float GetPartialHitPoints(int index)
		{
			return this._partialHitPoints[index];
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00046920 File Offset: 0x00044B20
		public void SetController(ShipControllerType controllerType, bool autoUpdateController = true)
		{
			this._autoUpdateController = autoUpdateController;
			if ((this.HasController ? this.Controller.ControllerType : ShipControllerType.None) != controllerType)
			{
				switch (controllerType)
				{
				case ShipControllerType.AI:
					this.Controller = new AIShipController(this);
					goto IL_57;
				case ShipControllerType.Player:
					this.Controller = new PlayerShipController(this);
					goto IL_57;
				}
				this.Controller = null;
				IL_57:
				this.ShipsLogic.OnShipControllerChanged(this);
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00046990 File Offset: 0x00044B90
		public void SetCanBeTakenOver(bool value)
		{
			this.CanBeTakenOver = value;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0004699C File Offset: 0x00044B9C
		public MBReadOnlyList<MissionShip> GetShipsConnectedWithBridges()
		{
			this._temporaryMissionShipContainer.Clear();
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._temporaryMissionShipContainer.IndexOf(shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip) < 0)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && shipAttachmentPointMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._temporaryMissionShipContainer.IndexOf(shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip) < 0)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip);
				}
			}
			return this._temporaryMissionShipContainer;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00046AD4 File Offset: 0x00044CD4
		public void SetInputRecord(in ShipInputRecord record)
		{
			this._inputRecord = record;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00046AE2 File Offset: 0x00044CE2
		public void SetOarAppliedForceMultiplierForStoryMission(float forceMultiplier)
		{
			this._actuators.SetOarAppliedForceMultiplierForStoryMission(forceMultiplier);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00046AF0 File Offset: 0x00044CF0
		public bool SearchShipConnection(MissionShip soughtShip, bool isDirect, bool findEnemy, bool enforceActive, bool acceptNotBridgedConnections)
		{
			this._temporaryMissionShipQueue.Clear();
			this._visitedMissionShips.Clear();
			bool flag = false;
			foreach (MissionShip missionShip in (acceptNotBridgedConnections ? this.GetConnectedShips() : this.GetShipsConnectedWithBridges()))
			{
				if (missionShip != this && missionShip.Team != null)
				{
					if (missionShip == soughtShip)
					{
						flag = true;
					}
					if (isDirect)
					{
						if (missionShip != soughtShip)
						{
							Team team = this.Team;
							bool? flag2 = (team != null) ? new bool?(team.IsEnemyOf(missionShip.Team)) : null;
							if (!(findEnemy == flag2.GetValueOrDefault() & flag2 != null) || (enforceActive && !missionShip.AnyActiveFormationTroopOnShip))
							{
								goto IL_BE;
							}
						}
						this._temporaryMissionShipQueue.Clear();
						this._visitedMissionShips.Clear();
						return true;
					}
					IL_BE:
					this._temporaryMissionShipQueue.Enqueue(missionShip);
				}
			}
			this._visitedMissionShips.Add(this);
			while (this._temporaryMissionShipQueue.Count > 0)
			{
				MissionShip missionShip2 = this._temporaryMissionShipQueue.Dequeue();
				this._visitedMissionShips.Add(missionShip2);
				if (flag || missionShip2 != soughtShip)
				{
					if (missionShip2.Team != null)
					{
						Team team2 = this.Team;
						bool? flag2 = (team2 != null) ? new bool?(team2.IsEnemyOf(missionShip2.Team)) : null;
						if ((findEnemy == flag2.GetValueOrDefault() & flag2 != null) && (!enforceActive || missionShip2.AnyActiveFormationTroopOnShip))
						{
							goto IL_16D;
						}
					}
					foreach (MissionShip item in (acceptNotBridgedConnections ? missionShip2.GetConnectedShips() : missionShip2.GetShipsConnectedWithBridges()))
					{
						if (!this._visitedMissionShips.Contains(item))
						{
							this._temporaryMissionShipQueue.Enqueue(item);
						}
					}
					continue;
				}
				IL_16D:
				this._temporaryMissionShipQueue.Clear();
				this._visitedMissionShips.Clear();
				return true;
			}
			this._temporaryMissionShipQueue.Clear();
			this._visitedMissionShips.Clear();
			return false;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00046D24 File Offset: 0x00044F24
		public void SetFormation(Formation newFormation)
		{
			if (this.Formation != newFormation)
			{
				if (newFormation == null)
				{
					this.ShipOrder.FormationLeaveShip();
					this.Formation.OnUnitAttached -= this.OnUnitAttached;
					this.Formation = newFormation;
					return;
				}
				if (this.Formation != null)
				{
					this.ShipOrder.FormationLeaveShip();
					this.Formation.OnUnitAttached -= this.OnUnitAttached;
				}
				this.Formation = newFormation;
				this.ShipOrder.FormationJoinShip(this.Formation);
				this.Formation.OnUnitAttached += this.OnUnitAttached;
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00046DC4 File Offset: 0x00044FC4
		private void InitializeLocalPhysicsBoundingXYPlane()
		{
			this._localPhysicsBoundingBoxXYPlaneVertices = new Vec2[4];
			Vec3 min = this.Physics.PhysicsBoundingBoxWithoutChildren.min;
			Vec3 max = this.Physics.PhysicsBoundingBoxWithoutChildren.max;
			this._localPhysicsBoundingBoxXYPlaneVertices[0] = new Vec2(min.x, min.y);
			this._localPhysicsBoundingBoxXYPlaneVertices[1] = new Vec2(min.x, max.y);
			this._localPhysicsBoundingBoxXYPlaneVertices[2] = new Vec2(max.x, max.y);
			this._localPhysicsBoundingBoxXYPlaneVertices[3] = new Vec2(max.x, min.y);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00046E74 File Offset: 0x00045074
		public Vec2[] CalculateBoundingXYGlobalPlaneFromLocal(in MatrixFrame shipFrame)
		{
			Vec2[] physicsBoundingBoxXYPlaneVertices = this._physicsBoundingBoxXYPlaneVertices;
			int num = 0;
			MatrixFrame matrixFrame = shipFrame;
			physicsBoundingBoxXYPlaneVertices[num] = matrixFrame.TransformToParent(ref this._localPhysicsBoundingBoxXYPlaneVertices[0]);
			Vec2[] physicsBoundingBoxXYPlaneVertices2 = this._physicsBoundingBoxXYPlaneVertices;
			int num2 = 1;
			matrixFrame = shipFrame;
			physicsBoundingBoxXYPlaneVertices2[num2] = matrixFrame.TransformToParent(ref this._localPhysicsBoundingBoxXYPlaneVertices[1]);
			Vec2[] physicsBoundingBoxXYPlaneVertices3 = this._physicsBoundingBoxXYPlaneVertices;
			int num3 = 2;
			matrixFrame = shipFrame;
			physicsBoundingBoxXYPlaneVertices3[num3] = matrixFrame.TransformToParent(ref this._localPhysicsBoundingBoxXYPlaneVertices[2]);
			Vec2[] physicsBoundingBoxXYPlaneVertices4 = this._physicsBoundingBoxXYPlaneVertices;
			int num4 = 3;
			matrixFrame = shipFrame;
			physicsBoundingBoxXYPlaneVertices4[num4] = matrixFrame.TransformToParent(ref this._localPhysicsBoundingBoxXYPlaneVertices[3]);
			return this._physicsBoundingBoxXYPlaneVertices;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00046F1F File Offset: 0x0004511F
		public Vec2[] GetLocalPhysicsBoundingBoxXYPlaneVertices()
		{
			return this._localPhysicsBoundingBoxXYPlaneVertices;
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00046F28 File Offset: 0x00045128
		public void SetSinkingState(NavalPhysics.SinkingState state)
		{
			if (state != NavalPhysics.SinkingState.Sinking)
			{
				if (state == NavalPhysics.SinkingState.Sunk)
				{
					base.SetDisabled(true);
				}
			}
			else
			{
				for (int i = 0; i < this._partialHitPoints.Length; i++)
				{
					this._partialHitPoints[i] = 0f;
					this._physics.SetTargetDurabilityOfPart(i, 0f);
				}
				base.GameEntity.AddBodyFlags(1073741824, true);
				foreach (UsableMachine usableMachine in MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<UsableMachine>(base.GameEntity))
				{
					usableMachine.SetScriptComponentToTick(usableMachine.GetTickRequirement());
				}
				this.SetController(ShipControllerType.None, true);
				if (this.Team != null)
				{
					if (this.Team == Mission.Current.PlayerTeam || this.Team == Mission.Current.PlayerAllyTeam)
					{
						MBInformationManager.AddQuickInformation(MissionShip.PlayerSideShipSinkingText, 0, null, null, "");
					}
					else if (this.Team == Mission.Current.PlayerEnemyTeam)
					{
						MBInformationManager.AddQuickInformation(MissionShip.EnemySideShipSinkingText, 0, null, null, "");
					}
				}
				this.ClimbingMachineDetachment.Deactivate();
			}
			this._physics.SetSinkingState(state);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00047064 File Offset: 0x00045264
		public void SetAnchor(bool isAnchored, bool anchorInPlace = false, float forceMultiplier = 1f)
		{
			this._physics.SetAnchor(isAnchored, anchorInPlace, forceMultiplier);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00047074 File Offset: 0x00045274
		public void SetAnchorFrame(in Vec2 position, in Vec2 direction, float forceMultiplier = 1f)
		{
			this._physics.SetAnchorFrame(position, direction, forceMultiplier);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00047084 File Offset: 0x00045284
		public void DealRammingDamage(MissionShip rammingShip, Vec3 point, float damage)
		{
			int num2;
			int modifiedDamage;
			DamageTypes damageType;
			bool isFatalDamage;
			float num = this.DealDamage(damage, rammingShip, out num2, out modifiedDamage, out damageType, out isFatalDamage);
			bool flag = rammingShip != null && rammingShip.IsPlayerShip;
			if (Agent.Main != null && Agent.Main.IsActive() && (flag || this.IsPlayerShip) && num2 > 0)
			{
				CombatLogData combatLogData;
				combatLogData..ctor(false, flag, flag, false, false, false, this.IsPlayerShip, this.IsPlayerShip, false, false, false, false, this, false, false, false, 0f);
				combatLogData.InflictedDamage = num2;
				combatLogData.ModifiedDamage = modifiedDamage;
				combatLogData.DamageType = damageType;
				combatLogData.IsFatalDamage = isFatalDamage;
				combatLogData.IsRammingDamage = true;
				Mission.Current.AddCombatLogSafe(null, null, combatLogData);
			}
			NavalAgentMoraleInteractionLogic moraleInteractionLogic = this._moraleInteractionLogic;
			if (moraleInteractionLogic != null)
			{
				moraleInteractionLogic.OnShipRammed(rammingShip, this);
			}
			Vec3 vec = base.GameEntity.GetBodyWorldTransform().TransformToLocal(ref point);
			int partIndexAtPosition = this._physics.GetPartIndexAtPosition(vec);
			if (partIndexAtPosition < 0 || partIndexAtPosition >= this._partialHitPoints.Length)
			{
				Debug.FailedAssert(string.Format("DealRammingDamage: GetPartIndexAtPosition for localPos {0} returned {1}.", vec, partIndexAtPosition), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Objects\\MissionShip.cs", "DealRammingDamage", 973);
				return;
			}
			this._partialHitPoints[partIndexAtPosition] = MathF.Max(0f, this._partialHitPoints[partIndexAtPosition] - num);
			this._physics.SetTargetDurabilityOfPart(partIndexAtPosition, this._partialHitPoints[partIndexAtPosition] / this.MaxPartialHealth);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000471EC File Offset: 0x000453EC
		public void ResetFormationPositioning()
		{
			WorldPosition value;
			this.GetWorldPositionOnDeck(out value);
			this.Formation.SetPositioning(new WorldPosition?(value), new Vec2?(this.GlobalFrame.rotation.f.AsVec2), null);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00047238 File Offset: 0x00045438
		public float DealDamage(float rawDamage, MissionShip rammingShip, out int inflictedDamage, out int modifiedDamage, out DamageTypes damageType, out bool isFatalDamage)
		{
			float hitPoints = this.HitPoints;
			float num;
			this.ShipOrigin.OnShipDamaged(rawDamage, (rammingShip != null) ? rammingShip.ShipOrigin : null, ref num);
			modifiedDamage = (int)num;
			float result = hitPoints - this.HitPoints;
			damageType = 2;
			isFatalDamage = false;
			if (this.HitPoints <= 0f && this._physics.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				this.SetSinkingState(NavalPhysics.SinkingState.Sinking);
				NavalAgentMoraleInteractionLogic moraleInteractionLogic = this._moraleInteractionLogic;
				if (moraleInteractionLogic != null)
				{
					moraleInteractionLogic.OnShipSunk(this);
				}
				isFatalDamage = true;
			}
			if (this.HitPoints / this.ShipOrigin.MaxHitPoints <= 0.1f && hitPoints / this.ShipOrigin.MaxHitPoints > 0.1f)
			{
				this.ShipsLogic.OnShipLowHealth(this);
			}
			inflictedDamage = (int)rawDamage;
			return result;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000472F0 File Offset: 0x000454F0
		public float DealDamageToSails(Agent attackerAgent, float damage, MissionSail sailHit)
		{
			float sailHitPoints = this.SailHitPoints;
			this.ShipOrigin.OnSailDamaged(damage);
			float result = sailHitPoints - this.SailHitPoints;
			if (sailHit != null)
			{
				sailHit.OnSailHit(attackerAgent, damage, out result);
			}
			if (this.SailHitPoints <= 0f && this.ShipSailState == MissionShip.SailState.Intact)
			{
				foreach (MissionSail missionSail in this.Sails)
				{
					missionSail.StartFire();
				}
				this.SailBurnerAgent = attackerAgent;
				this.ShipSailState = MissionShip.SailState.Burning;
				if (!this.SailBurningSoundEvent.IsPlaying())
				{
					this.SailBurningSoundEvent.Play();
				}
			}
			return result;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000473A4 File Offset: 0x000455A4
		public bool GetIsConnected()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				bool flag;
				if (currentAttachment == null)
				{
					flag = (null != null);
				}
				else
				{
					ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
					flag = (((attachmentTarget != null) ? attachmentTarget.OwnerShip : null) != null);
				}
				if (flag)
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
				bool flag2;
				if (currentAttachment2 == null)
				{
					flag2 = (null != null);
				}
				else
				{
					ShipAttachmentMachine attachmentSource = currentAttachment2.AttachmentSource;
					flag2 = (((attachmentSource != null) ? attachmentSource.OwnerShip : null) != null);
				}
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00047474 File Offset: 0x00045674
		public bool HasPendingBridgeConnections()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				if (((currentAttachment != null) ? currentAttachment.AttachmentTarget : null) != null && shipAttachmentMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
				if (((currentAttachment2 != null) ? currentAttachment2.AttachmentSource : null) != null && shipAttachmentPointMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00047550 File Offset: 0x00045750
		public bool GetIsConnectedToEnemyWithoutBridges()
		{
			bool result = false;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				bool flag;
				if (currentAttachment == null)
				{
					flag = (null != null);
				}
				else
				{
					ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
					if (attachmentTarget == null)
					{
						flag = (null != null);
					}
					else
					{
						MissionShip ownerShip = attachmentTarget.OwnerShip;
						flag = (((ownerShip != null) ? ownerShip.Team : null) != null);
					}
				}
				if (flag && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip.Team.IsEnemyOf(this.Team))
				{
					if (shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						return false;
					}
					result = true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
				bool flag2;
				if (currentAttachment2 == null)
				{
					flag2 = (null != null);
				}
				else
				{
					ShipAttachmentMachine attachmentSource = currentAttachment2.AttachmentSource;
					flag2 = (((attachmentSource != null) ? attachmentSource.OwnerShip : null) != null);
				}
				if (flag2 && shipAttachmentPointMachine.CurrentAttachment.AttachmentTarget.OwnerShip.Team.IsEnemyOf(this.Team))
				{
					if (shipAttachmentPointMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || shipAttachmentPointMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						return false;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x000476BC File Offset: 0x000458BC
		public bool HasThrownOrActiveBridgeConnections()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				if (((currentAttachment != null) ? currentAttachment.AttachmentTarget : null) != null)
				{
					ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state = shipAttachmentMachine.CurrentAttachment.State;
					if (state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						return true;
					}
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
				if (((currentAttachment2 != null) ? currentAttachment2.AttachmentSource : null) != null)
				{
					ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state2 = shipAttachmentPointMachine.CurrentAttachment.State;
					if (state2 == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || state2 == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000477A8 File Offset: 0x000459A8
		public bool HasMachine(UsableMachine usableMachine)
		{
			return this.ShipControllerMachine == usableMachine || (this._shipOarMachines != null && this._shipOarMachines.Contains(usableMachine)) || this.ShipSiegeWeapon == usableMachine || (this._attachmentMachines != null && this._attachmentMachines.Contains(usableMachine)) || (this._attachmentPointMachines != null && this._attachmentPointMachines.Contains(usableMachine)) || (this._shipAttachmentMachines != null && this._shipAttachmentMachines.Contains(usableMachine)) || (this._climbingMachines != null && this._climbingMachines.Contains(usableMachine));
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00047844 File Offset: 0x00045A44
		public bool IsShipInCriticalZoneBetween(MissionShip ship2, MBReadOnlyList<MissionShip> allShips)
		{
			Vec2[] criticalZoneVerticesBetween = this.GetCriticalZoneVerticesBetween(ship2);
			foreach (MissionShip missionShip in allShips)
			{
				if (missionShip != this && missionShip != ship2)
				{
					MatrixFrame bodyWorldTransform = missionShip.GameEntity.GetBodyWorldTransform();
					Vec2[] array = missionShip.CalculateBoundingXYGlobalPlaneFromLocal(bodyWorldTransform);
					if (MBMath.CheckPolygonIntersection(criticalZoneVerticesBetween, array))
					{
						return true;
					}
					if (MBMath.CheckPointInsidePolygon(ref criticalZoneVerticesBetween[0], ref criticalZoneVerticesBetween[1], ref criticalZoneVerticesBetween[2], ref criticalZoneVerticesBetween[3], ref array[0]))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000478F8 File Offset: 0x00045AF8
		public Vec2[] GetCriticalZoneVerticesBetween(MissionShip otherShip)
		{
			float num = 6.35f;
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame bodyWorldTransform2 = otherShip.GameEntity.GetBodyWorldTransform();
			Vec2[] array = this.CalculateBoundingXYGlobalPlaneFromLocal(bodyWorldTransform);
			Vec2[] array2 = otherShip.CalculateBoundingXYGlobalPlaneFromLocal(bodyWorldTransform2);
			Vec2 vec = array[0];
			Vec2 vec2 = array[3];
			Vec2 vec3 = array[0];
			Vec2 vec4 = array[1];
			Vec2 vec5 = array[3];
			Vec2 vec6 = array[2];
			Vec2 vec7 = array2[0];
			Vec2 vec8 = array2[1];
			Vec2 vec9 = array2[3];
			Vec2 vec10 = array2[2];
			float distanceSquareOfPointToLineSegment = MBMath.GetDistanceSquareOfPointToLineSegment(ref vec7, ref vec8, vec);
			float distanceSquareOfPointToLineSegment2 = MBMath.GetDistanceSquareOfPointToLineSegment(ref vec7, ref vec8, vec2);
			Vec2 vec11;
			Vec2 vec12;
			if (distanceSquareOfPointToLineSegment < distanceSquareOfPointToLineSegment2)
			{
				vec11 = vec3;
				vec12 = vec4;
			}
			else
			{
				vec11 = vec5;
				vec12 = vec6;
			}
			distanceSquareOfPointToLineSegment2 = MBMath.GetDistanceSquareOfPointToLineSegment(ref vec9, ref vec10, vec);
			Vec2 vec13;
			Vec2 vec14;
			if (distanceSquareOfPointToLineSegment < distanceSquareOfPointToLineSegment2)
			{
				vec13 = vec7;
				vec14 = vec8;
			}
			else
			{
				vec13 = vec9;
				vec14 = vec10;
			}
			Vec2 vec15 = MBMath.ProjectPointOntoLine(vec13, vec11, vec12);
			Vec2 vec16 = MBMath.ProjectPointOntoLine(vec14, vec11, vec12);
			Vec2 vec17 = MBMath.ProjectPointOntoLine(vec11, vec13, vec14);
			Vec2 vec18 = MBMath.ProjectPointOntoLine(vec12, vec13, vec14);
			Vec3 f = bodyWorldTransform.rotation.f;
			Vec3 f2 = bodyWorldTransform2.rotation.f;
			int num2 = (Vec3.DotProduct(f, f2) < 0f) ? -1 : 1;
			vec15 = MBMath.ClampToAxisAlignedRectangle(vec15, vec11, vec12);
			vec16 = MBMath.ClampToAxisAlignedRectangle(vec16, vec11, vec12);
			vec17 = MBMath.ClampToAxisAlignedRectangle(vec17, vec13, vec14);
			vec18 = MBMath.ClampToAxisAlignedRectangle(vec18, vec13, vec14);
			Vec2 vec19 = (vec12 - vec11).Normalized();
			Vec2 vec20 = (vec14 - vec13).Normalized();
			vec15 += num * vec19 * (float)num2;
			vec16 -= num * vec19 * (float)num2;
			vec17 += num * vec20 * (float)num2;
			vec18 -= num * vec20 * (float)num2;
			if (num2 > 0)
			{
				this._criticalZoneVertices[0] = vec15;
				this._criticalZoneVertices[1] = vec17;
				this._criticalZoneVertices[2] = vec18;
				this._criticalZoneVertices[3] = vec16;
			}
			else
			{
				this._criticalZoneVertices[0] = vec17;
				this._criticalZoneVertices[1] = vec16;
				this._criticalZoneVertices[2] = vec15;
				this._criticalZoneVertices[3] = vec18;
			}
			return this._criticalZoneVertices;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00047B84 File Offset: 0x00045D84
		public bool GetIsConnectedToEnemy()
		{
			Team team = this.Team;
			if (team != null)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
					bool flag;
					if (currentAttachment == null)
					{
						flag = false;
					}
					else
					{
						ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
						bool? flag2;
						if (attachmentTarget == null)
						{
							flag2 = null;
						}
						else
						{
							Team team2 = attachmentTarget.OwnerShip.Team;
							flag2 = ((team2 != null) ? new bool?(team2.IsEnemyOf(team)) : null);
						}
						bool? flag3 = flag2;
						bool flag4 = true;
						flag = (flag3.GetValueOrDefault() == flag4 & flag3 != null);
					}
					if (flag)
					{
						return true;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
					bool flag5;
					if (currentAttachment2 == null)
					{
						flag5 = false;
					}
					else
					{
						Team team3 = currentAttachment2.AttachmentSource.OwnerShip.Team;
						bool? flag3 = (team3 != null) ? new bool?(team3.IsEnemyOf(team)) : null;
						bool flag6 = true;
						flag5 = (flag3.GetValueOrDefault() == flag6 & flag3 != null);
					}
					if (flag5)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00047CD4 File Offset: 0x00045ED4
		public bool GetIsConnectedToEnemy(out MissionShip connectedEnemyShip)
		{
			Team team = this.Team;
			if (team != null)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
					bool flag;
					if (currentAttachment == null)
					{
						flag = false;
					}
					else
					{
						ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
						bool? flag2;
						if (attachmentTarget == null)
						{
							flag2 = null;
						}
						else
						{
							Team team2 = attachmentTarget.OwnerShip.Team;
							flag2 = ((team2 != null) ? new bool?(team2.IsEnemyOf(team)) : null);
						}
						bool? flag3 = flag2;
						bool flag4 = true;
						flag = (flag3.GetValueOrDefault() == flag4 & flag3 != null);
					}
					if (flag)
					{
						connectedEnemyShip = shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip;
						return true;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
					bool flag5;
					if (currentAttachment2 == null)
					{
						flag5 = false;
					}
					else
					{
						Team team3 = currentAttachment2.AttachmentSource.OwnerShip.Team;
						bool? flag3 = (team3 != null) ? new bool?(team3.IsEnemyOf(team)) : null;
						bool flag6 = true;
						flag5 = (flag3.GetValueOrDefault() == flag6 & flag3 != null);
					}
					if (flag5)
					{
						connectedEnemyShip = shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip;
						return true;
					}
				}
			}
			connectedEnemyShip = null;
			return false;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00047E5C File Offset: 0x0004605C
		public bool GetIsConnectedToEnemyWithSide(out Vec2 direction)
		{
			direction = Vec2.Zero;
			bool flag = false;
			if (this.Team != null)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
					bool flag2;
					if (currentAttachment == null)
					{
						flag2 = false;
					}
					else
					{
						ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
						bool? flag3;
						if (attachmentTarget == null)
						{
							flag3 = null;
						}
						else
						{
							Team team = attachmentTarget.OwnerShip.Team;
							flag3 = ((team != null) ? new bool?(team.IsEnemyOf(this.Team)) : null);
						}
						bool? flag4 = flag3;
						bool flag5 = true;
						flag2 = (flag4.GetValueOrDefault() == flag5 & flag4 != null);
					}
					if (flag2)
					{
						flag = true;
						MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
						Vec3 globalPosition = shipAttachmentMachine.GameEntity.GlobalPosition;
						Vec2 asVec = globalFrame.TransformToLocal(ref globalPosition).AsVec2;
						if (direction.x * asVec.x < 0f)
						{
							direction = Vec2.Zero;
							return true;
						}
						direction += asVec;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
					bool flag6;
					if (currentAttachment2 == null)
					{
						flag6 = false;
					}
					else
					{
						Team team2 = currentAttachment2.AttachmentSource.OwnerShip.Team;
						bool? flag4 = (team2 != null) ? new bool?(team2.IsEnemyOf(this.Team)) : null;
						bool flag7 = true;
						flag6 = (flag4.GetValueOrDefault() == flag7 & flag4 != null);
					}
					if (flag6)
					{
						flag = true;
						MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
						Vec3 globalPosition = shipAttachmentPointMachine.GameEntity.GlobalPosition;
						Vec2 asVec = globalFrame.TransformToLocal(ref globalPosition).AsVec2;
						if (direction.x * asVec.x < 0f)
						{
							direction = Vec2.Zero;
							return true;
						}
						direction += asVec;
					}
				}
				if (flag)
				{
					direction.Normalize();
				}
				return flag;
			}
			return false;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000480B8 File Offset: 0x000462B8
		public void OnShipObjectUpdated()
		{
			this._actuators.OnShipObjectUpdated();
			this.InitializeNavalPhysics();
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000480CC File Offset: 0x000462CC
		public MBReadOnlyList<MissionShip> GetConnectedShips()
		{
			this._temporaryMissionShipContainer.Clear();
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				bool flag;
				if (currentAttachment == null)
				{
					flag = (null != null);
				}
				else
				{
					ShipAttachmentPointMachine attachmentTarget = currentAttachment.AttachmentTarget;
					flag = (((attachmentTarget != null) ? attachmentTarget.OwnerShip : null) != null);
				}
				if (flag)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
				bool flag2;
				if (currentAttachment2 == null)
				{
					flag2 = (null != null);
				}
				else
				{
					ShipAttachmentMachine attachmentSource = currentAttachment2.AttachmentSource;
					flag2 = (((attachmentSource != null) ? attachmentSource.OwnerShip : null) != null);
				}
				if (flag2)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip);
				}
			}
			return this._temporaryMissionShipContainer;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000481DC File Offset: 0x000463DC
		public int GetDynamicNavmeshIdStart()
		{
			return this.DynamicNavmeshIdStart;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000481E4 File Offset: 0x000463E4
		public bool GetBridgeWithEnemyActive()
		{
			using (List<ShipAttachmentMachine>.Enumerator enumerator = this._attachmentMachines.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsShipAttachmentMachineBridgeWithEnemy())
					{
						return true;
					}
				}
			}
			using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._attachmentPointMachines.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.IsShipAttachmentMachinePointBridgeWithEnemy())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00048284 File Offset: 0x00046484
		public bool GetIsAnyBridgeActive()
		{
			using (List<ShipAttachmentMachine>.Enumerator enumerator = this._attachmentMachines.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsShipAttachmentMachineBridged())
					{
						return true;
					}
				}
			}
			using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._attachmentPointMachines.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.IsShipAttachmentPointBridged())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00048324 File Offset: 0x00046524
		public void GetWorldPositionOnDeck(out WorldPosition worldPosition)
		{
			if (this._isCachedWorldPositionOnDeckDirty)
			{
				MatrixFrame globalFrame = this.GlobalFrame;
				MatrixFrame rallyFrame = this.RallyFrame;
				this._cachedWorldPositionOnDeck = ModuleExtensions.ToWorldPosition(ModuleExtensions.ToWorldPosition(globalFrame.TransformToParent(ref rallyFrame).origin).GetNavMeshVec3());
				this._isCachedWorldPositionOnDeckDirty = false;
			}
			worldPosition = this._cachedWorldPositionOnDeck;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00048380 File Offset: 0x00046580
		public NavalState GetNavalState(in NavalVec localOffset)
		{
			MatrixFrame globalFrame = this.GlobalFrame;
			Vec2 vec = globalFrame.rotation.s.AsVec2.Normalized();
			Vec2 vec2 = globalFrame.rotation.f.AsVec2.Normalized();
			Vec2 asVec = this.GlobalFrame.origin.AsVec2;
			NavalVec navalVec = localOffset;
			Vec2 vec3 = asVec + navalVec.DeltaPosition.x * vec;
			navalVec = localOffset;
			Vec2 vec4 = vec3 + navalVec.DeltaPosition.y * vec2;
			Vec2 vec5 = vec2;
			navalVec = localOffset;
			vec5.RotateCCW(navalVec.DeltaOrientation);
			float num = Vec2.DotProduct(this._physics.LinearVelocity.AsVec2, vec2);
			float num2 = num;
			navalVec = localOffset;
			num = num2 + navalVec.DeltaSpeed;
			return new NavalState(ref vec4, ref vec5, num);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00048474 File Offset: 0x00046674
		public FacingOrder GetFacingOrderToRallyPoint()
		{
			MatrixFrame matrixFrame;
			if (this.RallyFrame.IsZero)
			{
				matrixFrame = this.GlobalFrame;
			}
			else
			{
				MatrixFrame globalFrame = this.GlobalFrame;
				MatrixFrame rallyFrame = this.RallyFrame;
				matrixFrame = globalFrame.TransformToParent(ref rallyFrame);
			}
			MatrixFrame matrixFrame2 = matrixFrame;
			return FacingOrder.FacingOrderLookAtDirection(matrixFrame2.rotation.f.AsVec2.Normalized());
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x000484D0 File Offset: 0x000466D0
		public MovementOrder GetMovementOrderToRallyPoint()
		{
			MatrixFrame matrixFrame;
			if (this.RallyFrame.IsZero)
			{
				matrixFrame = this.GlobalFrame;
			}
			else
			{
				MatrixFrame globalFrame = this.GlobalFrame;
				MatrixFrame rallyFrame = this.RallyFrame;
				matrixFrame = globalFrame.TransformToParent(ref rallyFrame);
			}
			return MovementOrder.MovementOrderMove(ModuleExtensions.ToWorldPosition(matrixFrame.origin));
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0004851C File Offset: 0x0004671C
		public void SetPositioningOrdersToRallyPoint(bool applyToPlayerFormation, bool playersOrder)
		{
			if (applyToPlayerFormation || this.Formation.PlayerOwner != Mission.Current.MainAgent || !this.Formation.HasPlayerControlledTroop)
			{
				MatrixFrame matrixFrame;
				if (this.RallyFrame.IsZero)
				{
					matrixFrame = this.GlobalFrame;
				}
				else
				{
					MatrixFrame globalFrame = this.GlobalFrame;
					MatrixFrame rallyFrame = this.RallyFrame;
					matrixFrame = globalFrame.TransformToParent(ref rallyFrame);
				}
				MatrixFrame matrixFrame2 = matrixFrame;
				WorldPosition worldPosition = ModuleExtensions.ToWorldPosition(matrixFrame2.origin);
				Vec2 vec = matrixFrame2.rotation.f.AsVec2.Normalized();
				this.Formation.SetMovementOrder(MovementOrder.MovementOrderMove(worldPosition));
				this.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
				this.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(vec));
			}
			if (applyToPlayerFormation)
			{
				this.ShipOrder.JoinPlayerFormationToPlacementDetachment(playersOrder);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000485EC File Offset: 0x000467EC
		public MBReadOnlyList<MissionShip> GetNavmeshConnectedShips()
		{
			this._temporaryMissionShipContainer.Clear();
			ulong num = 0UL;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.IsNavmeshConnected)
				{
					MissionShip ownerShip = shipAttachmentMachine.CurrentAttachment.AttachmentSource.OwnerShip;
					MissionShip ownerShip2 = shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip;
					if (ownerShip != this)
					{
						if ((num & ownerShip.ShipUniqueBitwiseID) == 0UL)
						{
							this._temporaryMissionShipContainer.Add(ownerShip);
							num |= ownerShip.ShipUniqueBitwiseID;
						}
					}
					else if ((num & ownerShip2.ShipUniqueBitwiseID) == 0UL)
					{
						this._temporaryMissionShipContainer.Add(ownerShip2);
						num |= ownerShip2.ShipUniqueBitwiseID;
					}
				}
			}
			return this._temporaryMissionShipContainer;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x000486D4 File Offset: 0x000468D4
		public int ComputeActiveShipAttachmentCount()
		{
			int num = 0;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
				if (((currentAttachment != null) ? currentAttachment.AttachmentTarget : null) != null)
				{
					num++;
				}
			}
			using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._attachmentPointMachines.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.CurrentAttachment != null)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00048780 File Offset: 0x00046980
		public void UpdateSailBurningSoundPosition()
		{
			Vec3 vec = Vec3.Zero;
			if (this.Sails.Count > 0)
			{
				foreach (MissionSail missionSail in this.Sails)
				{
					vec += missionSail.CenterOfSailForceShipLocal;
				}
				vec /= (float)this.Sails.Count;
			}
			else
			{
				vec = base.GameEntity.CenterOfMass;
			}
			Vec3 position = base.GameEntity.GetGlobalFrame().TransformToParent(ref vec);
			this.SailBurningSoundEvent.SetPosition(position);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0004883C File Offset: 0x00046A3C
		public void SetPostponeOnUnitAttached()
		{
			this._postponeOnUnitAttached = true;
			this.ResetPostponeOnUnitAttachedTimer();
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0004884B File Offset: 0x00046A4B
		protected override void OnSaveAsPrefab()
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00048850 File Offset: 0x00046A50
		public MissionShip GetOutermostConnectedShipFromSide(bool rightSide, out bool effectiveSideOfOutermostShip, ulong aggregateShipUniqueID)
		{
			if ((aggregateShipUniqueID & this.ShipUniqueBitwiseID) != 0UL)
			{
				effectiveSideOfOutermostShip = rightSide;
				return this;
			}
			aggregateShipUniqueID |= this.ShipUniqueBitwiseID;
			MatrixFrame globalFrame = this.GlobalFrame;
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				bool flag = !rightSide;
				MatrixFrame globalFrame2 = shipAttachmentMachine.GameEntity.GetGlobalFrame();
				if (flag ^ globalFrame.TransformToLocal(ref globalFrame2).origin.x > 0f)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment = shipAttachmentMachine.CurrentAttachment;
					if (((currentAttachment != null) ? currentAttachment.AttachmentTarget : null) != null)
					{
						MissionShip ownerShip = shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip;
						MissionShip missionShip = ownerShip;
						Vec2 asVec = globalFrame.rotation.f.AsVec2;
						globalFrame2 = ownerShip.GlobalFrame;
						return missionShip.GetOutermostConnectedShipFromSide((asVec.DotProduct(globalFrame2.rotation.f.AsVec2) >= 0f) ? rightSide : (!rightSide), out effectiveSideOfOutermostShip, aggregateShipUniqueID);
					}
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				bool flag2 = !rightSide;
				MatrixFrame globalFrame2 = shipAttachmentPointMachine.GameEntity.GetGlobalFrame();
				if (flag2 ^ globalFrame.TransformToLocal(ref globalFrame2).origin.x > 0f)
				{
					ShipAttachmentMachine.ShipAttachment currentAttachment2 = shipAttachmentPointMachine.CurrentAttachment;
					if (((currentAttachment2 != null) ? currentAttachment2.AttachmentSource : null) != null)
					{
						MissionShip ownerShip2 = shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip;
						MissionShip missionShip2 = ownerShip2;
						Vec2 asVec = globalFrame.rotation.f.AsVec2;
						globalFrame2 = ownerShip2.GlobalFrame;
						return missionShip2.GetOutermostConnectedShipFromSide((asVec.DotProduct(globalFrame2.rotation.f.AsVec2) >= 0f) ? rightSide : (!rightSide), out effectiveSideOfOutermostShip, aggregateShipUniqueID);
					}
				}
			}
			effectiveSideOfOutermostShip = rightSide;
			return this;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00048A60 File Offset: 0x00046C60
		protected override void OnFixedTick(float fixedDt)
		{
			bool isRemoved = this._isRemoved;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00048A6C File Offset: 0x00046C6C
		protected override void OnInit()
		{
			this._attachmentMachines = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ShipAttachmentMachine>(base.GameEntity);
			this._attachmentPointMachines = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ShipAttachmentPointMachine>(base.GameEntity);
			if (base.GameEntity.GetScriptComponents<MissionShip>().Count<MissionShip>() != 1)
			{
				return;
			}
			this.InitializeLists(false);
			base.GameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			base.OnInit();
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00048AD0 File Offset: 0x00046CD0
		protected override void OnBoundingBoxValidate()
		{
			base.GameEntity.RelaxLocalBoundingBox(ref this._localBoundingBoxCached);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00048AF4 File Offset: 0x00046CF4
		public bool GetIsAgentOnShip(Agent agent)
		{
			if (!agent.IsInWater())
			{
				AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
				if (((component != null) ? component.SteppedShip : null) != null)
				{
					int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
					return this.IsAgentOnShipNavmesh(currentNavigationFaceId);
				}
			}
			return false;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00048B30 File Offset: 0x00046D30
		public bool GetNextCrewSpawnGlobalFrame(out MatrixFrame crewSpawnGlobalFrame)
		{
			if (this._crewSpawnLocalFrames != null && !Extensions.IsEmpty<MatrixFrame>(this._crewSpawnLocalFrames))
			{
				int nextCrewSpawnFrameIndex = this._nextCrewSpawnFrameIndex;
				this._nextCrewSpawnFrameIndex = (this._nextCrewSpawnFrameIndex + 1) % this._crewSpawnLocalFrames.Count;
				MatrixFrame globalFrame = this.GlobalFrame;
				MatrixFrame matrixFrame = this._crewSpawnLocalFrames[nextCrewSpawnFrameIndex];
				crewSpawnGlobalFrame = globalFrame.TransformToParent(ref matrixFrame);
				return true;
			}
			crewSpawnGlobalFrame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00048BA4 File Offset: 0x00046DA4
		public MatrixFrame GetNextOuterInnerSpawnGlobalFrame()
		{
			int nextDeckSpawnFrameIndex = this._nextDeckSpawnFrameIndex;
			this._nextDeckSpawnFrameIndex = (this._nextDeckSpawnFrameIndex + 1) % this.DeckFrameCount;
			MatrixFrame globalFrame = this.GlobalFrame;
			MatrixFrame matrixFrame = (nextDeckSpawnFrameIndex >= this.OuterDeckLocalFrames.Count) ? this.InnerDeckLocalFrames[nextDeckSpawnFrameIndex - this.OuterDeckLocalFrames.Count] : this.OuterDeckLocalFrames[nextDeckSpawnFrameIndex];
			return globalFrame.TransformToParent(ref matrixFrame);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00048C14 File Offset: 0x00046E14
		public MatrixFrame GetMiddleInnerSpawnGlobalFrame()
		{
			MatrixFrame globalFrame = this.GlobalFrame;
			MatrixFrame matrixFrame = this.InnerDeckLocalFrames[this.InnerDeckLocalFrames.Count / 2];
			return globalFrame.TransformToParent(ref matrixFrame);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00048C4C File Offset: 0x00046E4C
		public MatrixFrame GetCaptainSpawnGlobalFrame()
		{
			MatrixFrame globalFrame = this.GlobalFrame;
			MatrixFrame matrixFrame = this.InnerDeckLocalFrames[this.InnerDeckLocalFrames.Count - 1];
			return globalFrame.TransformToParent(ref matrixFrame);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00048C84 File Offset: 0x00046E84
		public NavalState GetNavalState()
		{
			MatrixFrame globalFrame = this.GlobalFrame;
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			Vec2 vec = asVec.Normalized();
			float speed = Vec2.DotProduct(this._physics.LinearVelocity.AsVec2, vec);
			asVec = globalFrame.origin.AsVec2;
			return new NavalState(ref asVec, ref vec, speed);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00048CE4 File Offset: 0x00046EE4
		public bool GetIsThereActiveBridgeTo(MissionShip targetShip)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this.AttachmentMachines)
			{
				if (shipAttachmentMachine.IsShipAttachmentMachineBridged() && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip == targetShip)
				{
					return true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in targetShip.AttachmentMachines)
			{
				if (shipAttachmentMachine2.IsShipAttachmentMachineBridged() && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget.OwnerShip == this)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00048DAC File Offset: 0x00046FAC
		public MBReadOnlyList<MissionShip> GetFullyConnectedShips()
		{
			this._temporaryMissionShipContainer.Clear();
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._temporaryMissionShipContainer.IndexOf(shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip) < 0)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && shipAttachmentPointMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._temporaryMissionShipContainer.IndexOf(shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip) < 0)
				{
					this._temporaryMissionShipContainer.Add(shipAttachmentPointMachine.CurrentAttachment.AttachmentSource.OwnerShip);
				}
			}
			return this._temporaryMissionShipContainer;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00048EE4 File Offset: 0x000470E4
		protected override void AttachDynamicNavmeshToEntity()
		{
			if (Mission.Current != null && this.NavMeshPrefabName.Length > 0)
			{
				this.DynamicNavmeshIdStart = Mission.Current.GetNextDynamicNavMeshIdStart();
				base.GameEntity.Scene.ImportNavigationMeshPrefab(this.NavMeshPrefabName, this.DynamicNavmeshIdStart);
				this.AttachDynamicNavmeshFromMachines(this._attachmentMachines, this._attachmentPointMachines);
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00048F48 File Offset: 0x00047148
		public GameEntity CheckHitSails(Agent attackerAgent, GameEntity alreadyHitEntityToIgnore, int missileIndex, in Vec3 missileOldPosition, in Vec3 missilePosition, in MissionWeapon missileWeapon)
		{
			if (!base.IsDisabled && this.Team != null && this.Team.IsEnemyOf(attackerAgent.Team))
			{
				MissionWeapon missionWeapon = missileWeapon;
				if (missionWeapon.CurrentUsageItem != null)
				{
					missionWeapon = missileWeapon;
					if (Extensions.HasAnyFlag<WeaponFlags>(missionWeapon.CurrentUsageItem.WeaponFlags, 32768L))
					{
						foreach (MissionSail missionSail in this.Sails)
						{
							if (alreadyHitEntityToIgnore != missionSail.SailEntity && missionSail.GetVisualSailEnabled() && missionSail.IntersectLineSegmentWithSail(missileOldPosition, missilePosition))
							{
								bool flag = this.ShipsLogic.IsMissileFromShipSiegeEngine(missileIndex);
								AgentApplyDamageModel agentApplyDamageModel = MissionGameModels.Current.AgentApplyDamageModel;
								IShipOrigin shipOrigin = this.ShipOrigin;
								missionWeapon = missileWeapon;
								float damage = agentApplyDamageModel.CalculateSailFireDamage(attackerAgent, shipOrigin, (float)missionWeapon.CurrentUsageItem.FireDamage, flag);
								this.DealDamageToSails(attackerAgent, damage, missionSail);
								return missionSail.SailEntity;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00049074 File Offset: 0x00047274
		protected override bool OnHit(Agent attackerAgent, int inflictedDamage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float finalDamage)
		{
			reportDamage = false;
			finalDamage = (float)inflictedDamage;
			if (!Mission.Current.DisableDying && !base.IsDisabled)
			{
				MissionWeapon missionWeapon = weapon;
				if (missionWeapon.CurrentUsageItem != null && this.Team != null && this.Team.IsEnemyOf(attackerAgent.Team))
				{
					missionWeapon = weapon;
					bool flag = Extensions.HasAnyFlag<WeaponFlags>(missionWeapon.CurrentUsageItem.WeaponFlags, 32768L);
					if (this.ShipsLogic.IsMissileFromShipSiegeEngine(affectorWeaponSlotOrMissileIndex))
					{
						inflictedDamage = MissionGameModels.Current.MissionSiegeEngineCalculationModel.CalculateDamage(attackerAgent, (float)inflictedDamage);
						int num;
						int num2;
						DamageTypes damageTypes;
						bool flag2;
						finalDamage = this.DealDamage((float)inflictedDamage, null, out num, out num2, out damageTypes, out flag2);
						reportDamage = true;
					}
					if (flag)
					{
						missionWeapon = weapon;
						int fireDamage = missionWeapon.CurrentUsageItem.FireDamage;
						using (List<MissionSail>.Enumerator enumerator = this.Sails.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current.GetVisualSailEnabled())
								{
									float damage = MissionGameModels.Current.AgentApplyDamageModel.CalculateSailFireDamage(attackerAgent, this.ShipOrigin, (float)fireDamage, true);
									this.DealDamageToSails(attackerAgent, damage, null);
									break;
								}
							}
						}
						if (this.FireHitPoints > 0f)
						{
							if (this.DealFireDamage((float)fireDamage) > 40f)
							{
								ShipBurningSystem firstScriptOfTypeRecursive = base.GameEntity.GetFirstScriptOfTypeRecursive<ShipBurningSystem>();
								if (firstScriptOfTypeRecursive != null)
								{
									firstScriptOfTypeRecursive.RegisterBlow(impactPosition);
								}
							}
							if (this.FireHitPoints <= 0f)
							{
								foreach (UsableMachine usableMachine in MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<UsableMachine>(base.GameEntity))
								{
									if (!(usableMachine is ShipAttachmentMachine))
									{
										usableMachine.SetIsDisabledForAI(true);
										usableMachine.SetScriptComponentToTick(usableMachine.GetTickRequirement());
									}
								}
								List<WeakGameEntity> list = new List<WeakGameEntity>();
								base.GameEntity.GetChildrenRecursive(ref list);
								foreach (WeakGameEntity weakGameEntity in list)
								{
									if (Extensions.HasAnyFlag<BodyFlags>(weakGameEntity.BodyFlag, 512) || Extensions.HasAnyFlag<BodyFlags>(weakGameEntity.BodyFlag, 1024) || Extensions.HasAnyFlag<BodyFlags>(weakGameEntity.BodyFlag, 256))
									{
										weakGameEntity.SetVisibilityExcludeParents(false);
									}
								}
								foreach (ShipAttachmentMachine shipAttachmentMachine in this.ShipAttachmentMachines)
								{
									shipAttachmentMachine.SetEnemyRangeToStopUsing(0f);
									shipAttachmentMachine.SetIsDisabledForAI(false);
									foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
									{
										if (standingPoint == shipAttachmentMachine.PilotStandingPoint)
										{
											standingPoint.LockUserFrames = true;
										}
										standingPoint.SetIsDisabledForPlayersSynched(true);
									}
									foreach (GameEntity gameEntity in shipAttachmentMachine.RampPhysicsList)
									{
										gameEntity.SetVisibilityExcludeParents(true);
									}
								}
								this.ShipOrder.StopUsingMachines(false);
								this.IsShipOrderActive = false;
								ShipBurningSystem firstScriptOfTypeRecursive2 = base.GameEntity.GetFirstScriptOfTypeRecursive<ShipBurningSystem>();
								if (firstScriptOfTypeRecursive2 != null)
								{
									firstScriptOfTypeRecursive2.StartFire();
								}
								this.SetController(ShipControllerType.None, true);
							}
						}
					}
				}
			}
			this.ShipsLogic.OnShipHit(this, attackerAgent, (int)finalDamage, impactPosition, impactDirection, weapon, affectorWeaponSlotOrMissileIndex);
			return true;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00049440 File Offset: 0x00047640
		public float DealFireDamage(float fireDamage)
		{
			float num = MissionGameModels.Current.AgentApplyDamageModel.CalculateHullFireDamage(fireDamage, this.ShipOrigin);
			this.FireHitPoints -= num;
			return num;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00049474 File Offset: 0x00047674
		protected override void OnTick(float dt)
		{
			this._isCachedWorldPositionOnDeckDirty = true;
			if (!this._isRemoved)
			{
				if (Mission.Current.IsDeploymentFinished)
				{
					if (this._autoUpdateController)
					{
						this.UpdateController();
					}
					if (this.IsShipOrderActive)
					{
						this.ShipOrder.Tick();
					}
					else if (this.IsClimbingMachineStandAloneTickingActive)
					{
						this.ShipOrder.TickClimbingMachines();
					}
				}
				if (this.HasController)
				{
					this._inputRecord = this.Controller.Update(dt);
				}
				if (this.HasCustomSailSetting)
				{
					this._inputRecord.SetSail(this._customSailSetting);
				}
				if (this._inputRecord.Sail != SailInput.Raised && this._foldSailsOnBridgeConnection && this.HasThrownOrActiveBridgeConnections())
				{
					this._inputRecord.SetSail(SailInput.Raised);
				}
				if (this._postponeOnUnitAttached && this._postponeOnUnitAttachedTimer.Check(Mission.Current.CurrentTime))
				{
					this._postponeOnUnitAttached = false;
					this.OnUnitAttached(null, null);
				}
				this.HandleCapsizing();
				float num = MathF.Max(this._physics.PhysicsBoundingBoxWithoutChildren.max.z, this._physics.PhysicsBoundingBoxSizeWithoutChildren.y * 0.5f);
				Vec3 globalPosition = base.GameEntity.GlobalPosition;
				if (this.Physics.NavalSinkingState != NavalPhysics.SinkingState.Sunk && globalPosition.z + num < Mission.Current.Scene.GetWaterLevelAtPosition(globalPosition.AsVec2, true, false))
				{
					this.SetSinkingState(NavalPhysics.SinkingState.Sunk);
					this.ShipSailState = MissionShip.SailState.Destroyed;
					if (this.SailBurningSoundEvent.IsPlaying() && this.SailBurningSoundEvent != null)
					{
						this.SailBurningSoundEvent.Stop();
					}
					this.ShipsLogic.OnShipSunk(this);
				}
				bool flag = this.IsShipUpsideDown();
				if (flag != this._isShipNavmeshDisabled)
				{
					this.SetAbilityOfShipNavmeshFaces(!flag);
					this._isShipNavmeshDisabled = flag;
				}
				this.UpdateSailBurningSoundPosition();
				if (this.ShipSailState == MissionShip.SailState.Burning)
				{
					bool flag2 = true;
					using (List<MissionSail>.Enumerator enumerator = this.Sails.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (!enumerator.Current.IsBurningFinished())
							{
								flag2 = false;
							}
						}
					}
					if (flag2)
					{
						this.ShipSailState = MissionShip.SailState.Destroyed;
						if (this.SailBurningSoundEvent.IsPlaying() && this.SailBurningSoundEvent != null)
						{
							this.SailBurningSoundEvent.Stop();
						}
						this.ShipsLogic.OnSailsDead(this);
					}
				}
				if (this.FireHitPoints <= 0f && !this.IsSinking && Mission.Current.CurrentTime > this._nextPermanentBurnDamageTime && !Mission.Current.DisableDying)
				{
					int num2;
					int num3;
					DamageTypes damageTypes;
					bool flag3;
					this.DealDamage(this.MaxHealth * 0.01f, null, out num2, out num3, out damageTypes, out flag3);
					this._nextPermanentBurnDamageTime = Mission.Current.CurrentTime + 1f;
				}
				if (this.FireHitPoints > 0f && this.FireHitPoints < this.MaxFireHealth && Mission.Current.CurrentTime > this._nextFireHitPointRestoreTime)
				{
					this.FireHitPoints += this.MaxFireHealth * 0.005f;
					if (this.FireHitPoints > this.MaxFireHealth)
					{
						this.FireHitPoints = this.MaxFireHealth;
					}
					this._nextFireHitPointRestoreTime = Mission.Current.CurrentTime + 1f;
				}
				if (this.IsDisconnectionBlocked())
				{
					bool flag4 = false;
					using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this.AttachmentPointMachines.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.IsShipAttachmentPointConnectedToEnemy())
							{
								flag4 = true;
								break;
							}
						}
					}
					if (!flag4)
					{
						this.ResetDisconnectionBlock();
					}
				}
			}
			this._actuators.Update(dt);
			if (this._localBoundingBoxCacheInvalid)
			{
				this.ComputeStaticLocalBoundingBox();
				base.GameEntity.RecomputeBoundingBox();
				this._localBoundingBoxCacheInvalid = false;
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00049828 File Offset: 0x00047A28
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this.ShouldUpdateSoundPos = (SoundManager.GetListenerFrame().origin.DistanceSquared(base.GameEntity.GetBodyWorldTransform().origin) < 2500f);
			ShipActuatorRecord shipActuatorRecord = this._inputProcessor.OnParallelFixedTick(fixedDt, this._inputRecord);
			ShipForceRecord shipForceRecord = this._actuators.OnParallelFixedTick(fixedDt, shipActuatorRecord);
			this._physics.SetShipForceRecord(shipForceRecord);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00049898 File Offset: 0x00047A98
		protected override void OnPhysicsCollision(ref PhysicsContact contactPairList, WeakGameEntity entity0, WeakGameEntity entity1, bool isFirstShape)
		{
			SoundEvent soundEvent = null;
			Vec3 vec;
			vec..ctor(0f, 0f, 0f, -1f);
			Vec3 vec2;
			vec2..ctor(0f, 0f, 0f, -1f);
			int num = 0;
			int num2 = -1;
			bool flag = false;
			StackArray.StackArray3Int stackArray3Int = default(StackArray.StackArray3Int);
			Vec3 vec3 = Vec3.Zero;
			MissionShip missionShip = (entity1 != null) ? (entity1.GetFirstScriptWithNameHash(MissionShip.MissionShipScriptNameHash) as MissionShip) : null;
			for (int i = 0; i < contactPairList.NumberOfContactPairs; i++)
			{
				int num3 = contactPairList[i].ContactEventType;
				int num4 = stackArray3Int[num3];
				stackArray3Int[num3] = num4 + 1;
				for (int j = 0; j < contactPairList[i].NumberOfContacts; j++)
				{
					num++;
					vec += contactPairList[i][j].Position;
					vec2 += contactPairList[i][j].Normal;
					vec3 += contactPairList[i][j].Impulse;
				}
			}
			int num5 = -1;
			for (int k = 0; k < this._currentCollisionStatesToShips.Count; k++)
			{
				if (this._currentCollisionStatesToShips[k].Item1 == entity1)
				{
					num5 = k;
					break;
				}
			}
			if (contactPairList.NumberOfContactPairs > 0)
			{
				PhysicsEventType physicsEventType = (num5 < 0) ? 2 : this._currentCollisionStatesToShips[num5].Item2;
				switch (physicsEventType)
				{
				case 0:
					if (stackArray3Int[1] > 0)
					{
						physicsEventType = 1;
					}
					else if (stackArray3Int[0] == 0 && stackArray3Int[2] > 0)
					{
						physicsEventType = 2;
					}
					break;
				case 1:
					if (stackArray3Int[0] == 0 && stackArray3Int[1] == 0)
					{
						physicsEventType = 2;
					}
					break;
				case 2:
					if (stackArray3Int[0] > 0 || stackArray3Int[1] > 0)
					{
						physicsEventType = 0;
					}
					break;
				}
				if (num5 >= 0)
				{
					this._currentCollisionStatesToShips[num5] = new ValueTuple<GameEntity, PhysicsEventType>(this._currentCollisionStatesToShips[num5].Item1, physicsEventType);
				}
				else
				{
					this._currentCollisionStatesToShips.Add(new ValueTuple<GameEntity, PhysicsEventType>(GameEntity.CreateFromWeakEntity(entity1), physicsEventType));
				}
				flag = (physicsEventType != 2 && missionShip != null);
			}
			vec /= (float)num;
			vec2 /= (float)num;
			StackArray.StackArray3Int stackArray3Int2 = default(StackArray.StackArray3Int);
			for (int l = 0; l < this._currentCollisionStatesToShips.Count; l++)
			{
				int num4 = this._currentCollisionStatesToShips[l].Item2;
				int num3 = stackArray3Int2[num4];
				stackArray3Int2[num4] = num3 + 1;
			}
			PhysicsEventType currentCollisionState = this._currentCollisionState;
			switch (this._currentCollisionState)
			{
			case 0:
				if (stackArray3Int2[1] > 0)
				{
					this._currentCollisionState = 1;
				}
				else if (stackArray3Int2[0] == 0 && stackArray3Int2[2] > 0)
				{
					this._currentCollisionState = 2;
				}
				break;
			case 1:
				if (stackArray3Int2[0] == 0 && stackArray3Int2[1] == 0)
				{
					this._currentCollisionState = 2;
				}
				break;
			case 2:
				if (stackArray3Int2[0] > 0 || stackArray3Int2[1] > 0)
				{
					this._currentCollisionState = 0;
				}
				break;
			}
			if (missionShip != null)
			{
				for (int m = 0; m < this._scrapeSoundEvents.Count; m++)
				{
					if (this._scrapeSoundEvents[m].Item1 == missionShip.Index)
					{
						soundEvent = this._scrapeSoundEvents[m].Item2;
						num2 = m;
						break;
					}
				}
				if (flag)
				{
					if (soundEvent == null)
					{
						soundEvent = SoundEvent.CreateEvent(MissionShip._scrapeSoundEventID, base.GameEntity.Scene);
						this._scrapeSoundEvents.Add(new ValueTuple<int, SoundEvent>(missionShip.Index, soundEvent));
						missionShip._scrapeSoundEvents.Add(new ValueTuple<int, SoundEvent>(this.Index, soundEvent));
					}
					if (!soundEvent.IsPlaying())
					{
						soundEvent.Play();
					}
					Vec3 vec4 = vec2.CrossProductWithUp();
					float num6 = Vec3.DotProduct(vec4, this.Physics.LinearVelocity);
					float num7 = Vec3.DotProduct(vec4, missionShip.Physics.LinearVelocity);
					float num8 = MathF.Min(MathF.Abs(num6 - num7) / 10f, 1f);
					soundEvent.SetParameter("ForceContinuous", num8);
					soundEvent.SetPosition(vec);
					if (!this.IsPlayerControlled && !missionShip.IsPlayerControlled)
					{
						soundEvent.SetParameter("VibrationSend", 0f);
					}
				}
				else
				{
					if (soundEvent != null && soundEvent.IsPlaying())
					{
						soundEvent.Stop();
					}
					if (num2 != -1 && num2 < this._scrapeSoundEvents.Count)
					{
						this._scrapeSoundEvents.RemoveAt(num2);
					}
				}
			}
			if (num > 0 && this.ShipsLogic != null)
			{
				bool flag2 = currentCollisionState == 2 && this._currentCollisionState == 0;
				if (flag2 && missionShip != null && this.CanDealDamage(missionShip))
				{
					MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
					MatrixFrame bodyWorldTransform2 = missionShip.GameEntity.GetBodyWorldTransform();
					Vec3 vec5 = bodyWorldTransform.TransformToParent(ref this.Physics.PhysicsBoundingBoxWithoutChildren.center);
					Vec3 vec6 = vec - vec5;
					vec6.z = 0f;
					vec6.Normalize();
					float num9 = Vec3.DotProduct(vec6, bodyWorldTransform.rotation.f);
					if (num9 > 0f && MathF.Acos(num9) * 57.295776f < this.MissionShipObject.BowAngleLimitFromCenterline)
					{
						Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity, vec);
						Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody2 = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(missionShip.GameEntity, vec);
						linearVelocityAtGlobalPointForEntityWithDynamicBody - linearVelocityAtGlobalPointForEntityWithDynamicBody2;
						Vec3 vec7 = bodyWorldTransform.origin + Vec3.DotProduct(vec - bodyWorldTransform.origin, bodyWorldTransform.rotation.f) * bodyWorldTransform.rotation.f;
						Vec3 vec8 = (bodyWorldTransform2.origin + Vec3.DotProduct(vec - bodyWorldTransform2.origin, bodyWorldTransform2.rotation.f) * bodyWorldTransform2.rotation.f - vec7).NormalizedCopy();
						float num10 = Vec3.DotProduct(linearVelocityAtGlobalPointForEntityWithDynamicBody - linearVelocityAtGlobalPointForEntityWithDynamicBody2, vec8);
						if (num10 >= 2f)
						{
							float num11 = 12f * (float)Math.Sqrt((double)(this.Physics.Mass / 500f)) * 0.8f * num10;
							missionShip.DealRammingDamage(this, vec, num11);
							this.DealRammingDamage(missionShip, vec, num11 * 0.2f);
							this.UpdateDamageCooldown(missionShip);
						}
					}
				}
				this.ShipsLogic.OnShipCollision(this, entity1, vec, vec3, flag2);
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00049F5C File Offset: 0x0004815C
		public bool CanDealDamage(MissionShip targetShip)
		{
			float currentTime = Mission.Current.CurrentTime;
			float num;
			return !this._shipDamageCooldowns.TryGetValue(targetShip, out num) || currentTime - num >= 2f;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00049F94 File Offset: 0x00048194
		public void UpdateDamageCooldown(MissionShip targetShip)
		{
			float currentTime = Mission.Current.CurrentTime;
			this._shipDamageCooldowns[targetShip] = currentTime;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00049FB9 File Offset: 0x000481B9
		protected override bool OnCheckForProblems()
		{
			this.InitializeLists(true);
			return false;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00049FC4 File Offset: 0x000481C4
		internal void InitForMission(int shipIndex, ulong shipUniqueBitwiseID, ShipAssignment shipAssignment, NavalShipsLogic shipsLogic)
		{
			if (!this.IsInitialized)
			{
				this.ShipsLogic = shipsLogic;
				this.ValidateShipAndDescendantEntitiesAndBoundingBoxes();
				this.Index = shipIndex;
				MissionShip.MaxShipIndex = MathF.Max(this.Index, MissionShip.MaxShipIndex);
				this._shields = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ShipShieldComponent>(base.GameEntity);
				base.GameEntity.Scene.SetFixedTickCallbackActive(true);
				base.GameEntity.Scene.SetOnCollisionFilterCallbackActive(true);
				this._missionShipObject = shipAssignment.MissionShipObject;
				this.ShipOrigin = shipAssignment.ShipOrigin;
				this.ShipSailState = ((this.ShipOrigin.SailHitPoints > 250f) ? MissionShip.SailState.Intact : MissionShip.SailState.Destroyed);
				this.FireHitPoints = this.ShipOrigin.MaxFireHitPoints;
				GameEntity gameEntity = GameEntity.CreateFromWeakEntity(base.GameEntity.CollectChildrenEntitiesWithTag("rally_point")[0]);
				MatrixFrame globalFrame = this.GlobalFrame;
				MatrixFrame globalFrame2 = gameEntity.GetGlobalFrame();
				this.RallyFrame = globalFrame.TransformToLocal(ref globalFrame2);
				this.LoadSpawnPoints();
				this.LoadShipBanners();
				this._capsizeDamageTimer = new Timer(Mission.Current.CurrentTime, 0.5f, true);
				MBList<ClimbingMachine> mblist = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ClimbingMachine>(base.GameEntity);
				this.ClimbingMachineDetachment = new ClimbingMachineDetachment(ref mblist);
				Team team = Mission.GetTeam(shipAssignment.TeamSide);
				this.Formation = team.GetFormation(shipAssignment.FormationIndex);
				this._inputRecord = ShipInputRecord.None();
				this.Formation.OnUnitRemoved += this.OnFormationUnitRemoved;
				this.SetController(ShipControllerType.AI, true);
				this._inputProcessor = new ShipInputProcessor(this);
				this._actuators = new ShipActuators(this);
				foreach (MissionSail missionSail in this._actuators.Sails)
				{
					missionSail.ForceFold();
				}
				this.InitializeNavalPhysics();
				this._visitedMissionShips = new HashSet<MissionShip>();
				this.InitializeLocalPhysicsBoundingXYPlane();
				this._physicsBoundingBoxXYPlaneVertices = new Vec2[4];
				this._criticalZoneVertices = new Vec2[4];
				float element = this.MaxPartialHealth - (this.MaxHealth - this.HitPoints) / 6f;
				this._partialHitPoints = Enumerable.Repeat<float>(element, 6).ToArray<float>();
				this.InitializePartialDurabilities();
				this._moraleInteractionLogic = Mission.Current.GetMissionBehavior<NavalAgentMoraleInteractionLogic>();
				this.ShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
				this.ShipsLogic.ShipTransferredToFormationEvent += this.OnShipTransferred;
				this.ShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
				this.ShipOrder = new ShipOrder(this, this.Formation);
				this.ResetFormationPositioning();
				this._scrapeSoundEvents = new MBList<ValueTuple<int, SoundEvent>>();
				int eventIdFromString = SoundEvent.GetEventIdFromString("event:/mission/ambient/detail/fire/fire_big");
				this.SailBurningSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				this.UpdateSailBurningSoundPosition();
				RangedSiegeWeapon shipSiegeWeapon = this.ShipSiegeWeapon;
				if (shipSiegeWeapon != null)
				{
					shipSiegeWeapon.SetForcedUse(false);
				}
				this.InitializeShipBoundingBox();
				this._shipEventListeners = new MBList<IShipEventListener>();
				using (List<ScriptComponentBehavior>.Enumerator enumerator2 = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ScriptComponentBehavior>(base.GameEntity).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IShipEventListener item;
						if ((item = (enumerator2.Current as IShipEventListener)) != null)
						{
							this._shipEventListeners.Add(item);
						}
					}
				}
				this.ShipUniqueBitwiseID = shipUniqueBitwiseID;
				this.ShipIslandCombinedID = this.ShipUniqueBitwiseID;
				this.Formation.OnUnitAttached += this.OnUnitAttached;
				if (base.GameEntity.IsInEditorScene())
				{
					return;
				}
				this.ClearFloaterVolumes();
				WeakGameEntity firstChildEntityWithName = MBExtensions.GetFirstChildEntityWithName(base.GameEntity, "knobs_holder");
				if (firstChildEntityWithName.IsValid)
				{
					firstChildEntityWithName.SetEntityFlags(firstChildEntityWithName.EntityFlags | 536870912);
				}
				WeakGameEntity firstChildEntityWithName2 = MBExtensions.GetFirstChildEntityWithName(base.GameEntity, "brazier_holder");
				if (firstChildEntityWithName2.IsValid)
				{
					firstChildEntityWithName2.SetEntityFlags(firstChildEntityWithName2.EntityFlags | 536870912);
				}
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref list);
				using (List<WeakGameEntity>.Enumerator enumerator3 = list.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						WeakGameEntity weakGameEntity = enumerator3.Current;
						weakGameEntity.SetForceDecalsToRender(true);
						weakGameEntity.SetForceNotAffectedBySeason(true);
					}
					return;
				}
			}
			Debug.FailedAssert("The ship is already initialized", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Objects\\MissionShip.cs", "InitForMission", 2831);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0004A448 File Offset: 0x00048648
		private void OnFormationUnitRemoved(Formation formation, Agent agent)
		{
			if (this.BattleSide != Mission.Current.PlayerTeam.Side && formation.CountOfUnits == 0)
			{
				this.ShipControllerMachine.PilotStandingPoint.SetUsableByPlayerOnly();
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0004A47C File Offset: 0x0004867C
		private void InitializeNavalPhysics()
		{
			ShipPhysicsReference physicsReference = this._missionShipObject.PhysicsReference;
			NavalPhysics.NavalPhysicsParameters physicsParameters = new NavalPhysics.NavalPhysicsParameters
			{
				OverrideMass = this._missionShipObject.Mass,
				MassMultiplier = 1f + ((this.ShipOrigin != null) ? this.ShipOrigin.ShipWeightFactor : 0f),
				MomentOfInertiaMultiplier = this._missionShipObject.MomentOfInertiaMultiplier,
				FloatingForceMultiplier = this._missionShipObject.FloatingForceMultiplier,
				MaximumSubmergedVolumeRatio = this._missionShipObject.MaximumSubmergedVolumeRatio,
				ForwardDragMultiplier = 1f + ((this.ShipOrigin != null) ? this.ShipOrigin.ForwardDragFactor : 0f),
				LinearFrictionMultiplier = this._missionShipObject.LinearFrictionMultiplier,
				AngularFrictionMultiplier = this._missionShipObject.AngularFrictionMultiplier,
				TorqueMultiplierOfLateralBuoyantForces = this._missionShipObject.TorqueMultiplierOfLateralBuoyantForces,
				TorqueMultiplierOfVerticalBuoyantForces = this._missionShipObject.TorqueMultiplierOfVerticalBuoyantForces,
				UpSideDownFrictionMultiplier = 3f,
				MaxLinearSpeedForLateralDragCenterShift = this._missionShipObject.MaxLinearSpeed,
				MaxLateralDragShift = this._missionShipObject.MaxLateralDragShift,
				LateralDragShiftCriticalAngle = this._missionShipObject.LateralDragShiftCriticalAngle,
				StepAgentWeightMultiplier = 2f,
				MakeAgentsStepToEntityEvenUnderWater = true
			};
			this._physics = base.GameEntity.GetFirstScriptOfType<NavalPhysics>();
			this._physics.Initialize(physicsParameters, physicsReference);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0004A5F4 File Offset: 0x000487F4
		internal void OnShipSpawned(MissionShip spawnedShip)
		{
			foreach (IShipEventListener shipEventListener in this._shipEventListeners)
			{
				shipEventListener.OnShipSpawned(spawnedShip);
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0004A648 File Offset: 0x00048848
		internal void OnShipRemoved(MissionShip removedShip)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null)
				{
					shipAttachmentMachine.CurrentAttachment.Destroy();
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					shipAttachmentPointMachine.CurrentAttachment.Destroy();
				}
			}
			foreach (IShipEventListener shipEventListener in this._shipEventListeners)
			{
				shipEventListener.OnShipRemoved(removedShip);
			}
			if (this.IsAIControlled)
			{
				this.AIController.RemoveShipFromCollisionIgnoreList(removedShip);
			}
			this._actuators.OnShipRemoved(removedShip);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0004A758 File Offset: 0x00048958
		protected override void OnTickParallel(float dt)
		{
			this._actuators.OnTickParallel(dt);
			Formation formation = this.Formation;
			if (formation != null && formation.CountOfUnits > 0)
			{
				this._physics.SetContinuousDriftSpeed(0f);
				return;
			}
			this._physics.SetContinuousDriftSpeed(1f);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0004A7AC File Offset: 0x000489AC
		private void ClearFloaterVolumes()
		{
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			foreach (WeakGameEntity weakGameEntity2 in base.GameEntity.GetChildren())
			{
				if (weakGameEntity2.Name == "floater_volume_holder")
				{
					weakGameEntity = weakGameEntity2;
					break;
				}
			}
			if (weakGameEntity.IsValid)
			{
				weakGameEntity.RemoveAllChildren();
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0004A828 File Offset: 0x00048A28
		internal void SetRemoved(bool value)
		{
			this._isRemoved = value;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0004A834 File Offset: 0x00048A34
		internal void OnShipTransferred(MissionShip ship, Formation oldFormation)
		{
			foreach (IShipEventListener shipEventListener in this._shipEventListeners)
			{
				shipEventListener.OnShipTransferred(ship, oldFormation);
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0004A888 File Offset: 0x00048A88
		public IDWAAgentDelegate CreateDWAAgent(in DWASimulatorParameters parameters)
		{
			if (this._dwaAgentDelegate == null)
			{
				this._dwaAgentDelegate = new ShipDWAAgentDelegate(this, ref parameters);
			}
			else
			{
				((IDWAAgentDelegate)this._dwaAgentDelegate).SetParameters(parameters);
			}
			return this._dwaAgentDelegate;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0004A8B4 File Offset: 0x00048AB4
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this.ShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this.ShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
			this.ShipsLogic.ShipTransferredToFormationEvent -= this.OnShipTransferred;
			this.ShipOrder.OnOwnerShipRemoved();
			ShipWaterEffects firstScriptOfTypeRecursive = base.GameEntity.GetFirstScriptOfTypeRecursive<ShipWaterEffects>();
			if (firstScriptOfTypeRecursive != null)
			{
				firstScriptOfTypeRecursive.DeregisterWaterMeshMaterials();
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0004A930 File Offset: 0x00048B30
		public void MoveShipToTheTargetWithDirection(MatrixFrame currentFrame, Vec2 targetPosition, Vec2 targetDirection, float maxAcceleration, float maxAngularAcceleration, float fixedDt)
		{
			float num = MathF.Atan2(targetDirection.y, targetDirection.x);
			Vec3 origin = currentFrame.origin;
			Vec3 linearVelocity = this.Physics.LinearVelocity;
			Vec3 angularVelocity = this.Physics.AngularVelocity;
			float mass = this.Physics.Mass;
			float num2 = MathF.Atan2(currentFrame.rotation.f.y, currentFrame.rotation.f.x);
			Vec2 vec = (targetPosition - origin.AsVec2) / fixedDt;
			float num3 = MBMath.WrapAngle(num - num2) / fixedDt;
			Vec2 vec2 = (vec - linearVelocity.AsVec2) / fixedDt;
			vec2.ClampMagnitude(0f, maxAcceleration);
			float num4 = (num3 - angularVelocity.z) / fixedDt;
			float num5 = (float)MathF.Sign(num4);
			float num6 = MathF.Clamp(num4 * num5, 0f, maxAngularAcceleration);
			num4 = num5 * num6;
			Vec2 vec3 = vec2 * mass;
			NavalPhysics physics = this.Physics;
			Vec3 vec4 = vec3.ToVec3(0f);
			physics.ApplyForceToDynamicBody(vec4, 0);
			NavalPhysics physics2 = this.Physics;
			vec4 = new Vec3(0f, 0f, num4, -1f);
			physics2.ApplyTorque(vec4, 3);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0004AA68 File Offset: 0x00048C68
		internal void UpdateController()
		{
			if (!this.IsSinking)
			{
				if (this.ShipControllerMachine.PilotAgent != null && this.ShipControllerMachine.PilotAgent.IsPlayerControlled)
				{
					if (!this.IsPlayerControlled)
					{
						this.SetController(ShipControllerType.Player, true);
						this.PlayerController.SetInput(this._inputRecord);
						return;
					}
				}
				else if (this.IsPlayerShip)
				{
					if (this.HasController)
					{
						this.SetController(ShipControllerType.None, true);
						return;
					}
				}
				else if (!this.IsAIControlled)
				{
					this.SetController(ShipControllerType.AI, true);
				}
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0004AAE8 File Offset: 0x00048CE8
		private void HandleCapsizing()
		{
			bool flag = Vec3.DotProduct(base.GameEntity.GetLocalFrame().rotation.u, Vec3.Up) < -0.5f;
			if (this._isCapsized != flag)
			{
				this._isCapsized = flag;
				if (flag)
				{
					this._capsizeDamageTimer.Reset(Mission.Current.CurrentTime);
				}
			}
			if (this._isCapsized && this._capsizeDamageTimer.Check(Mission.Current.CurrentTime) && !Mission.Current.DisableDying)
			{
				int num;
				int num2;
				DamageTypes damageTypes;
				bool flag2;
				this.DealDamage(this.MaxHealth * 0.05f, null, out num, out num2, out damageTypes, out flag2);
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0004AB90 File Offset: 0x00048D90
		private void ValidateShipAndDescendantEntitiesAndBoundingBoxes()
		{
			base.GameEntity.ValidateBoundingBox();
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0004ABAB File Offset: 0x00048DAB
		private void OnUnitAttached(Formation formation, Agent agent)
		{
			if (!this._postponeOnUnitAttached && formation.GetReadonlyMovementOrderReference().OrderEnum == 7)
			{
				this.SetPositioningOrdersToRallyPoint(true, false);
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0004ABCC File Offset: 0x00048DCC
		private void ComputeStaticLocalBoundingBox()
		{
			this._localBoundingBoxCached.BeginRelaxation();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				weakGameEntity.ValidateBoundingBox();
				BoundingBox localBoundingBox = weakGameEntity.GetLocalBoundingBox();
				this._localBoundingBoxCached.RelaxWithBoundingBox(localBoundingBox);
			}
			this._localBoundingBoxCacheInvalid = false;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0004AC48 File Offset: 0x00048E48
		private void InitializePartialDurabilities()
		{
			for (int i = 0; i < 6; i++)
			{
				this._physics.SetTargetDurabilityOfPart(i, this._partialHitPoints[i] / this.MaxPartialHealth);
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0004AC7C File Offset: 0x00048E7C
		private void InitializeShipBoundingBox()
		{
			foreach (ShipOarMachine shipOarMachine in this._leftSideShipOarMachines)
			{
				shipOarMachine.ArrangeOarBoundingBox();
			}
			foreach (ShipOarMachine shipOarMachine2 in this._rightSideShipOarMachines)
			{
				shipOarMachine2.ArrangeOarBoundingBox();
			}
			foreach (ShipUnmannedOar shipUnmannedOar in this._shipUnmannedOars)
			{
				shipUnmannedOar.ArrangeOarBoundingBox();
			}
			foreach (MissionSail missionSail in this._actuators.Sails)
			{
				List<GameEntity> list = new List<GameEntity>();
				missionSail.SailEntity.GetChildrenRecursive(ref list);
				foreach (GameEntity gameEntity in list)
				{
					gameEntity.EntityFlags |= 4096;
				}
				missionSail.SailEntity.SetHasCustomBoundingBoxValidationSystem(true);
				missionSail.SailEntity.SetBoundingboxDirty();
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0004AE00 File Offset: 0x00049000
		private void RecalculateShipIsland()
		{
			this.ShipIslandCombinedID = 0UL;
			this._temporaryMissionShipContainer2.Clear();
			this._temporaryMissionShipContainer2.Add(this);
			for (int i = 0; i < this._temporaryMissionShipContainer2.Count; i++)
			{
				MissionShip missionShip = this._temporaryMissionShipContainer2[i];
				if ((this.ShipIslandCombinedID & missionShip.ShipUniqueBitwiseID) == 0UL)
				{
					this.ShipIslandCombinedID |= missionShip.ShipUniqueBitwiseID;
					foreach (MissionShip missionShip2 in missionShip.GetNavmeshConnectedShips())
					{
						if ((this.ShipIslandCombinedID & missionShip2.ShipUniqueBitwiseID) == 0UL)
						{
							this._temporaryMissionShipContainer2.Add(missionShip2);
						}
					}
				}
			}
			foreach (MissionShip missionShip3 in this._temporaryMissionShipContainer2)
			{
				missionShip3.ShipIslandCombinedID = this.ShipIslandCombinedID;
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0004AF14 File Offset: 0x00049114
		private void ResetPostponeOnUnitAttachedTimer()
		{
			this._postponeOnUnitAttachedTimer = new Timer(Mission.Current.CurrentTime, 2f, true);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0004AF34 File Offset: 0x00049134
		private bool IsShipUpsideDown()
		{
			return base.GameEntity.GetLocalFrame().rotation.u.z <= 0.35f;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0004AF68 File Offset: 0x00049168
		private void SetAbilityOfShipNavmeshFaces(bool enable)
		{
			Mission.Current.Scene.SetAbilityOfFacesWithId(this.DynamicNavmeshIdStart, enable);
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._attachmentPointMachines)
			{
				int num = this.DynamicNavmeshIdStart + shipAttachmentPointMachine.RelatedShipNavmeshOffset;
				Mission.Current.Scene.SetAbilityOfFacesWithId(num, enable);
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0004AFEC File Offset: 0x000491EC
		private void AttachDynamicNavmeshFromMachines(MBList<ShipAttachmentMachine> shipAttachmentMachines, MBList<ShipAttachmentPointMachine> shipAttachmentPointMachines)
		{
			this.SetAbilityOfFaces(base.GameEntity.IsValid && GameEntityPhysicsExtensions.GetPhysicsState(base.GameEntity));
			for (int i = 0; i < shipAttachmentPointMachines.Count; i++)
			{
				int num = this.DynamicNavmeshIdStart + shipAttachmentPointMachines[i].RelatedShipNavmeshOffset;
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(num, false, false, false, false, false);
			}
			this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart, false, false, false, false, true);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0004B070 File Offset: 0x00049270
		private bool CheckAttachedNavmeshSanity(bool isEditorMode)
		{
			bool result = true;
			if (isEditorMode)
			{
				base.GameEntity.Scene.ClearNavMesh();
				base.GameEntity.Scene.ImportNavigationMeshPrefabWithFrame(this.NavMeshPrefabName, base.GameEntity.GetGlobalFrame());
			}
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			MBList<ShipAttachmentMachine> mblist = new MBList<ShipAttachmentMachine>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				foreach (ShipAttachmentMachine item in weakGameEntity.GetScriptComponents<ShipAttachmentMachine>())
				{
					mblist.Add(item);
				}
			}
			MBList<ShipAttachmentPointMachine> mblist2 = new MBList<ShipAttachmentPointMachine>();
			foreach (WeakGameEntity weakGameEntity2 in list)
			{
				foreach (ShipAttachmentPointMachine item2 in weakGameEntity2.GetScriptComponents<ShipAttachmentPointMachine>())
				{
					mblist2.Add(item2);
				}
			}
			if (!this.CheckAttachedNavmeshSanityAux(mblist, mblist2, isEditorMode))
			{
				result = false;
			}
			if (!this.CheckSpawnPointsNavMeshSanityAux(isEditorMode))
			{
				result = false;
			}
			if (isEditorMode)
			{
				base.GameEntity.Scene.ClearNavMesh();
			}
			return result;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0004B210 File Offset: 0x00049410
		private bool CheckPhysicsOfChildren()
		{
			bool result = true;
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				int physicsTriangleCount = GameEntityPhysicsExtensions.GetPhysicsTriangleCount(weakGameEntity);
				if (physicsTriangleCount > 4000)
				{
					string text = string.Format("Physics body has too much polygon {0} for ship part: '{1}' - '{2}'.", physicsTriangleCount, base.GameEntity.Name, weakGameEntity.Name);
					MBEditor.AddEntityWarning(base.GameEntity, text);
				}
			}
			return result;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0004B2B8 File Offset: 0x000494B8
		private bool CheckSpawnPoints(bool fromEditor)
		{
			bool result = true;
			if (MBObjectManager.Instance == null)
			{
				return result;
			}
			MBReadOnlyList<MissionShipObject> objects = MBObjectManager.Instance.GetObjects<MissionShipObject>((MissionShipObject x) => x.Prefab == this.GameEntity.Name);
			if (objects.Count == 0)
			{
				return result;
			}
			MissionShipObject missionShipObject = objects[0];
			MBReadOnlyList<ShipHull> objects2 = MBObjectManager.Instance.GetObjects<ShipHull>((ShipHull x) => x.MissionShipObjectId == missionShipObject.StringId);
			if (objects2.Count == 0)
			{
				return result;
			}
			ShipHull shipHull = objects2[0];
			if (shipHull.TotalCrewCapacity != shipHull.MainDeckCrewCapacity && Extensions.ToMBList<WeakGameEntity>(base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_crew_spawn")).Count == 0)
			{
				string text = "Ship with reinforcements '" + base.GameEntity.Name + "' does not have any crew spawn point.";
				if (fromEditor)
				{
					MBEditor.AddEntityWarning(base.GameEntity, text);
				}
			}
			List<WeakGameEntity> list = Extensions.ToMBList<WeakGameEntity>(base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_outer_deck"));
			MBList<WeakGameEntity> mblist = Extensions.ToMBList<WeakGameEntity>(base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_inner_deck"));
			int num = list.Count + mblist.Count;
			if (base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_captain").Count == 0)
			{
				string text2 = "Ship '" + base.GameEntity.Name + "' must have at least one captain spawn entity.";
				if (fromEditor)
				{
					MBEditor.AddEntityWarning(base.GameEntity, text2);
				}
			}
			else
			{
				num++;
			}
			float num2 = 1f + Math.Max(NavalPerks.Boatswain.PopularCaptain.PrimaryBonus, NavalPerks.Boatswain.PopularCaptain.SecondaryBonus);
			int num3 = (int)((float)shipHull.MainDeckCrewCapacity * num2);
			if (num < num3)
			{
				string text3 = string.Format("Ship '{0}': Main deck crew spawn point count {1}", base.GameEntity.Name, num) + string.Format("should be equal or greater than the value set in ship hull xml (including perks): {0}.", num3);
				if (fromEditor)
				{
					MBEditor.AddEntityWarning(base.GameEntity, text3);
				}
			}
			return result;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0004B4AC File Offset: 0x000496AC
		private bool CheckOarCount(bool fromEditor)
		{
			bool result = true;
			if (MBObjectManager.Instance == null)
			{
				return result;
			}
			MBReadOnlyList<MissionShipObject> objects = MBObjectManager.Instance.GetObjects<MissionShipObject>((MissionShipObject x) => x.Prefab == base.GameEntity.Name);
			if (objects.Count == 0)
			{
				return result;
			}
			int oarCount = objects[0].OarCount;
			int count = base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_left").Count;
			int count2 = base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_right").Count;
			if (count + count2 != oarCount)
			{
				string text = "Oar count set in prefab does not match oar count set in mission ship xml for ship '" + base.GameEntity.Name + "'.";
				if (fromEditor)
				{
					MBEditor.AddEntityWarning(base.GameEntity, text);
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0004B560 File Offset: 0x00049760
		private bool CheckSpawnPointsNavMeshSanityAux(bool fromEditor)
		{
			bool result = true;
			int num;
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.CollectChildrenEntitiesWithTag("rally_point"))
			{
				Vec3 origin = weakGameEntity.GetGlobalFrame().origin;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref origin, ref num, 1.5f, false) == UIntPtr.Zero)
				{
					string text = string.Concat(new string[]
					{
						"Rally point '",
						weakGameEntity.Name,
						"' is not on any navigation mesh face in ship '",
						base.GameEntity.Name,
						"'."
					});
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity, text);
					}
					result = false;
				}
			}
			foreach (WeakGameEntity weakGameEntity2 in base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_captain"))
			{
				Vec3 origin2 = weakGameEntity2.GetGlobalFrame().origin;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref origin2, ref num, 1.5f, false) == UIntPtr.Zero)
				{
					string text2 = string.Concat(new string[]
					{
						"Captain spawn point '",
						weakGameEntity2.Name,
						"' is not on any navigation mesh face in ship '",
						base.GameEntity.Name,
						"'."
					});
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity2, text2);
					}
					result = false;
				}
			}
			foreach (WeakGameEntity weakGameEntity3 in base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_outer_deck"))
			{
				Vec3 origin3 = weakGameEntity3.GetGlobalFrame().origin;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref origin3, ref num, 1.5f, false) == UIntPtr.Zero)
				{
					string text3 = string.Concat(new string[]
					{
						"Outer deck spawn point '",
						weakGameEntity3.Name,
						"' is not on any navigation mesh face in ship '",
						base.GameEntity.Name,
						"'."
					});
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity3, text3);
					}
					result = false;
				}
			}
			foreach (WeakGameEntity weakGameEntity4 in base.GameEntity.CollectChildrenEntitiesWithTag("sp_troop_inner_deck"))
			{
				Vec3 origin4 = weakGameEntity4.GetGlobalFrame().origin;
				int num2;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref origin4, ref num2, 1.5f, false) == UIntPtr.Zero)
				{
					string text4 = string.Concat(new string[]
					{
						"Inner deck spawn point '",
						weakGameEntity4.Name,
						"' is not on any navigation mesh face in ship '",
						base.GameEntity.Name,
						"'."
					});
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity4, text4);
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0004B8C4 File Offset: 0x00049AC4
		private bool CheckAttachedNavmeshSanityAux(MBList<ShipAttachmentMachine> shipAttachmentMachines, MBList<ShipAttachmentPointMachine> shipAttachmentPointMachines, bool fromEditor)
		{
			bool result = true;
			PathFaceRecord[] array = new PathFaceRecord[fromEditor ? base.GameEntity.Scene.GetNavMeshFaceCount() : base.GameEntity.GetAttachedNavmeshFaceCount()];
			if (fromEditor)
			{
				base.GameEntity.Scene.GetAllNavmeshFaceRecords(array);
			}
			else
			{
				base.GameEntity.GetAttachedNavmeshFaceRecords(array);
			}
			HashSet<int> uniqueIdsFaces = new HashSet<int>();
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<int> hashSet2 = new HashSet<int>();
			PathFaceRecord[] array2 = new PathFaceRecord[base.GameEntity.Scene.GetNavmeshFaceCountBetweenTwoIds(this.DynamicNavmeshIdStart, this.DynamicNavmeshIdStart + 50)];
			base.GameEntity.Scene.GetNavmeshFaceRecordsBetweenTwoIds(this.DynamicNavmeshIdStart, this.DynamicNavmeshIdStart + 50, array2);
			foreach (PathFaceRecord pathFaceRecord in array2)
			{
				if (pathFaceRecord.FaceGroupIndex < this.DynamicNavmeshIdStart || pathFaceRecord.FaceGroupIndex > this.DynamicNavmeshIdStart + 50)
				{
					string text = string.Format("The face with id {0} must not be attached to {1}. Ids must be between 0 and {2}.", pathFaceRecord.FaceGroupIndex - this.DynamicNavmeshIdStart, base.GameEntity.Name, 50);
					if (fromEditor)
					{
						MBEditor.AddNavMeshWarning(base.GameEntity.Scene, pathFaceRecord, text);
					}
					result = false;
				}
				else if (pathFaceRecord.FaceGroupIndex > this.DynamicNavmeshIdStart && !uniqueIdsFaces.Add(pathFaceRecord.FaceGroupIndex))
				{
					string text2 = string.Format("Attached navmesh must have faces with unique group ids. Id: {0} is not unique", pathFaceRecord.FaceGroupIndex - this.DynamicNavmeshIdStart);
					if (fromEditor)
					{
						MBEditor.AddNavMeshWarning(base.GameEntity.Scene, pathFaceRecord, text2);
					}
					result = false;
				}
			}
			foreach (PathFaceRecord pathFaceRecord2 in array2)
			{
				if (pathFaceRecord2.FaceGroupIndex != this.DynamicNavmeshIdStart && !base.GameEntity.Scene.HasNavmeshFaceUnsharedEdges(ref pathFaceRecord2))
				{
					string text3 = string.Format("The face with id {0} must not be fully enclosed; it must have at least one unshared edge.", pathFaceRecord2.FaceGroupIndex - this.DynamicNavmeshIdStart);
					if (fromEditor)
					{
						MBEditor.AddNavMeshWarning(base.GameEntity.Scene, pathFaceRecord2, text3);
					}
					result = false;
				}
			}
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			string name = base.GameEntity.Name;
			bool flag = false;
			foreach (ShipAttachmentMachine shipAttachmentMachine in shipAttachmentMachines)
			{
				int num = this.DynamicNavmeshIdStart + shipAttachmentMachine.RelatedShipNavmeshOffset;
				if (num <= this.DynamicNavmeshIdStart || num > this.DynamicNavmeshIdStart + 50)
				{
					string text4 = string.Format("{0}: Every {1}'s RelatedShipNavmeshOffset must be between 1 and {2}.", name, shipAttachmentMachine.GameEntity.Name, 50);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentMachine.GameEntity, text4);
					}
					result = false;
				}
				if (!hashSet.Add(shipAttachmentMachine.RelatedShipNavmeshOffset))
				{
					flag = true;
					list.Add(shipAttachmentMachine.GameEntity);
				}
				if (uniqueIdsFaces.Contains(shipAttachmentMachine.RelatedShipNavmeshOffset + this.DynamicNavmeshIdStart))
				{
					uniqueIdsFaces.Remove(shipAttachmentMachine.RelatedShipNavmeshOffset + this.DynamicNavmeshIdStart);
				}
				MatrixFrame globalFrame = shipAttachmentMachine.GameEntity.GetGlobalFrame();
				int num2;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref globalFrame.origin, ref num2, 1.5f, false) == UIntPtr.Zero)
				{
					string text5 = string.Format("{0}: shipAttachmentMachine with related id {1} is not on any navmesh face", name, shipAttachmentMachine.RelatedShipNavmeshOffset);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentMachine.GameEntity, text5);
					}
					result = false;
				}
				else if (num2 != num)
				{
					string text6 = string.Format("{0}: ShipAttachmentMachine script with nav mesh id {1} is not on a face with the same id. Current face id: {2}", name, shipAttachmentMachine.RelatedShipNavmeshOffset, num2);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentMachine.GameEntity, text6);
					}
					result = false;
				}
			}
			if (flag)
			{
				foreach (WeakGameEntity weakGameEntity in list)
				{
					string text7 = name + ": shipAttachmentMachine '" + weakGameEntity.Name + "' must have a unique RelatedShipNavmeshOffset with respect to other ShipAttachmentMachines";
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity, text7);
					}
					result = false;
				}
				flag = false;
				list.Clear();
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in shipAttachmentPointMachines)
			{
				int num3 = this.DynamicNavmeshIdStart + shipAttachmentPointMachine.RelatedShipNavmeshOffset;
				if (num3 <= this.DynamicNavmeshIdStart || num3 > this.DynamicNavmeshIdStart + 50)
				{
					string text8 = string.Format("{0}: Every {1}'s RelatedShipNavmeshOffset must be between 1 and {2}.", name, shipAttachmentPointMachine.GameEntity.Name, 50);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentPointMachine.GameEntity, text8);
					}
					result = false;
				}
				if (!hashSet2.Add(shipAttachmentPointMachine.RelatedShipNavmeshOffset))
				{
					flag = true;
					list.Add(shipAttachmentPointMachine.GameEntity);
				}
				if (uniqueIdsFaces.Contains(shipAttachmentPointMachine.RelatedShipNavmeshOffset + this.DynamicNavmeshIdStart))
				{
					uniqueIdsFaces.Remove(shipAttachmentPointMachine.RelatedShipNavmeshOffset + this.DynamicNavmeshIdStart);
				}
				MatrixFrame globalFrame2 = shipAttachmentPointMachine.GameEntity.GetGlobalFrame();
				int num4;
				if (base.GameEntity.Scene.GetNavigationMeshForPosition(ref globalFrame2.origin, ref num4, 1.5f, false) == UIntPtr.Zero)
				{
					string text9 = string.Format("{0}: shipAttachmentPointMachine with related id {1} is not on any navmesh face", name, shipAttachmentPointMachine.RelatedShipNavmeshOffset);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentPointMachine.GameEntity, text9);
					}
					result = false;
				}
				else if (num4 != num3)
				{
					string text10 = string.Format("{0}: ShipAttachmentPointMachine script with nav mesh face id {1} is not on a face with the same id. Current face id: {2}", name, shipAttachmentPointMachine.RelatedShipNavmeshOffset, num4);
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(shipAttachmentPointMachine.GameEntity, text10);
					}
					result = false;
				}
			}
			foreach (PathFaceRecord pathFaceRecord3 in (from record in array2
			where uniqueIdsFaces.Contains(record.FaceGroupIndex)
			select record).ToList<PathFaceRecord>())
			{
				string text11 = string.Format("{0}: The face with id {1} has not been attached to {2}. ", name, pathFaceRecord3.FaceGroupIndex - this.DynamicNavmeshIdStart, base.GameEntity.Name) + string.Format("There should be a shipAttachmentMachine or a shipAttachmentPointMachine with RelatedShipNavmeshOffset: {0}", pathFaceRecord3.FaceGroupIndex - this.DynamicNavmeshIdStart);
				if (fromEditor)
				{
					MBEditor.AddNavMeshWarning(base.GameEntity.Scene, pathFaceRecord3, text11);
				}
				result = false;
			}
			if (flag)
			{
				foreach (WeakGameEntity weakGameEntity2 in list)
				{
					string text12 = name + ": ShipAttachmentPointMachine '" + weakGameEntity2.Name + "' must have a unique RelatedShipNavmeshOffset with respect to other ShipAttachmentPoints";
					if (fromEditor)
					{
						MBEditor.AddEntityWarning(weakGameEntity2, text12);
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0004C044 File Offset: 0x0004A244
		private int DeckSpawnFrameSortingFunction(MatrixFrame deckFrame1, MatrixFrame deckFrame2)
		{
			float value = Vec3.DotProduct(deckFrame1.origin, Vec3.Forward);
			return -Vec3.DotProduct(deckFrame2.origin, Vec3.Forward).CompareTo(value);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0004C07C File Offset: 0x0004A27C
		private void InitializeLists(bool isForCheckingForProblems)
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			this._rightSideShipOarMachines = new MBList<ShipOarMachine>();
			this._leftSideShipOarMachines = new MBList<ShipOarMachine>();
			this._shipOarMachines = new MBList<ShipOarMachine>();
			this._shipUnmannedOars = new MBList<ShipUnmannedOar>();
			this._climbingMachines = new MBList<ClimbingMachine>();
			this.ShipSiegeWeapon = null;
			this._allDestructibleComponents = new MBList<DestructableComponent>();
			this._ammoBarrels = new MBList<AmmoBarrelBase>();
			foreach (WeakGameEntity weakGameEntity in list)
			{
				if (weakGameEntity.HasScriptOfType<ShipOarMachine>())
				{
					if (weakGameEntity.GetLocalFrame().origin.AsVec2.DotProduct(Vec2.Side) > 0f)
					{
						this._rightSideShipOarMachines.Add(weakGameEntity.GetFirstScriptOfType<ShipOarMachine>());
					}
					else
					{
						this._leftSideShipOarMachines.Add(weakGameEntity.GetFirstScriptOfType<ShipOarMachine>());
					}
				}
				else if (weakGameEntity.HasScriptOfType<ShipControllerMachine>())
				{
					this.ShipControllerMachine = weakGameEntity.GetFirstScriptOfType<ShipControllerMachine>();
				}
				else if (weakGameEntity.HasScriptOfType<ClimbingMachine>())
				{
					this._climbingMachines.Add(weakGameEntity.GetFirstScriptOfType<ClimbingMachine>());
				}
				else if (weakGameEntity.HasScriptOfType<ShipUnmannedOar>())
				{
					this._shipUnmannedOars.Add(weakGameEntity.GetFirstScriptOfType<ShipUnmannedOar>());
				}
				else if (weakGameEntity.HasScriptOfType<RangedSiegeWeapon>())
				{
					this.ShipSiegeWeapon = weakGameEntity.GetFirstScriptOfType<RangedSiegeWeapon>();
				}
				else if (weakGameEntity.HasScriptOfType<MissionShipRam>())
				{
					this._ram = weakGameEntity.GetFirstScriptOfType<MissionShipRam>();
				}
				else if (weakGameEntity.HasScriptOfType<AmmoBarrelBase>())
				{
					this._ammoBarrels.Add(weakGameEntity.GetFirstScriptOfType<AmmoBarrelBase>());
				}
				if (weakGameEntity.HasScriptOfType<DestructableComponent>())
				{
					this._allDestructibleComponents.Add(weakGameEntity.GetFirstScriptOfType<DestructableComponent>());
				}
			}
			this._leftSideShipOarMachines.Sort(delegate(ShipOarMachine oar1, ShipOarMachine oar2)
			{
				float y3 = oar1.GameEntity.GetLocalFrame().origin.y;
				float y4 = oar2.GameEntity.GetLocalFrame().origin.y;
				return y4.CompareTo(y3);
			});
			this._rightSideShipOarMachines.Sort(delegate(ShipOarMachine oar1, ShipOarMachine oar2)
			{
				float y3 = oar1.GameEntity.GetLocalFrame().origin.y;
				float y4 = oar2.GameEntity.GetLocalFrame().origin.y;
				return y4.CompareTo(y3);
			});
			for (int i = 0; i < this._leftSideShipOarMachines.Count; i++)
			{
				ShipOarMachine shipOarMachine = this._leftSideShipOarMachines[i];
				ShipOarMachine shipOarMachine2 = this._rightSideShipOarMachines[i];
				float y = shipOarMachine.GameEntity.GetLocalFrame().origin.y;
				float y2 = shipOarMachine2.GameEntity.GetLocalFrame().origin.y;
				Math.Abs(y - y2);
				this._shipOarMachines.Add(shipOarMachine);
				this._shipOarMachines.Add(shipOarMachine2);
			}
			MBList<ShipControllerMachine> mblist = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ShipControllerMachine>(base.GameEntity);
			this.ShipControllerMachine = ((mblist.Count > 0) ? mblist[0] : null);
			this._shipAttachmentMachines = Extensions.ToMBList<ShipAttachmentMachine>(from ce in list
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>());
			this._sailVisuals = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<SailVisual>(base.GameEntity);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0004C3CC File Offset: 0x0004A5CC
		private void LoadSpawnPoints()
		{
			GameEntity gameEntity = GameEntity.CreateFromWeakEntity(base.GameEntity);
			this._outerDeckLocalFrames = new MBList<MatrixFrame>();
			MatrixFrame globalFrame;
			MatrixFrame globalFrame2;
			foreach (GameEntity gameEntity2 in Extensions.ToMBList<GameEntity>(MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "sp_troop_outer_deck")))
			{
				globalFrame = gameEntity.GetGlobalFrame();
				globalFrame2 = gameEntity2.GetGlobalFrame();
				MatrixFrame item = globalFrame.TransformToLocal(ref globalFrame2);
				this._outerDeckLocalFrames.Add(item);
			}
			this._innerDeckLocalFrames = new MBList<MatrixFrame>();
			foreach (GameEntity gameEntity3 in Extensions.ToMBList<GameEntity>(MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "sp_troop_inner_deck")))
			{
				globalFrame2 = gameEntity.GetGlobalFrame();
				globalFrame = gameEntity3.GetGlobalFrame();
				MatrixFrame item2 = globalFrame2.TransformToLocal(ref globalFrame);
				this._innerDeckLocalFrames.Add(item2);
			}
			this._crewSpawnLocalFrames = new MBList<MatrixFrame>();
			foreach (GameEntity gameEntity4 in Extensions.ToMBList<GameEntity>(MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "sp_troop_crew_spawn")))
			{
				globalFrame = gameEntity.GetGlobalFrame();
				globalFrame2 = gameEntity4.GetGlobalFrame();
				MatrixFrame item3 = globalFrame.TransformToLocal(ref globalFrame2);
				this._crewSpawnLocalFrames.Add(item3);
			}
			this._outerDeckLocalFrames.Sort(new Comparison<MatrixFrame>(this.DeckSpawnFrameSortingFunction));
			this._innerDeckLocalFrames.Sort(new Comparison<MatrixFrame>(this.DeckSpawnFrameSortingFunction));
			List<GameEntity> list = MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "sp_troop_captain");
			List<MatrixFrame> innerDeckLocalFrames = this._innerDeckLocalFrames;
			globalFrame2 = gameEntity.GetGlobalFrame();
			globalFrame = list[0].GetGlobalFrame();
			innerDeckLocalFrames.Add(globalFrame2.TransformToLocal(ref globalFrame));
			this.CrewSizeOnMainDeck = MathF.Min(this.DeckFrameCount, this.ShipOrigin.MainDeckCrewCapacity);
			this.ShipPlacementDetachment = new ShipPlacementDetachment(ref this);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0004C5E4 File Offset: 0x0004A7E4
		protected override bool CanPhysicsCollideBetweenTwoEntities(WeakGameEntity myEntity, WeakGameEntity otherEntity)
		{
			BodyFlags bodyFlags = otherEntity.IsValid ? otherEntity.BodyFlag : 0;
			return !Extensions.HasAnyFlag<BodyFlags>(bodyFlags, 16) || Extensions.HasAnyFlag<BodyFlags>(bodyFlags, 8);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0004C620 File Offset: 0x0004A820
		private void LoadShipBanners()
		{
			GameEntity gameEntity = GameEntity.CreateFromWeakEntity(base.GameEntity);
			this._bannerEntities = Extensions.ToMBList<GameEntity>(MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "banner_with_faction_color"));
			this._sailMeshEntities = Extensions.ToMBList<GameEntity>(MBExtensions.CollectChildrenEntitiesWithTag(gameEntity, "sail_mesh_entity"));
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0004C665 File Offset: 0x0004A865
		public static bool AreShipsConnected(MissionShip ship1, MissionShip ship2)
		{
			return (ship1.ShipIslandCombinedID & ship2.ShipIslandCombinedID) > 0UL;
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0004C678 File Offset: 0x0004A878
		public void OnSetRangedWeaponControlMode(bool value)
		{
			if (this.ShipSiegeWeapon != null)
			{
				(this.ShipSiegeWeapon.Ai as ShipBallistaAI).SetIsUnderDirectControl(value);
			}
			foreach (SailVisual sailVisual in this._sailVisuals)
			{
				sailVisual.SetBallistaRopeVisibility(!value);
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0004C6EC File Offset: 0x0004A8EC
		public bool IsAgentUsingSiegeWeapon(Agent agent)
		{
			return this.ShipSiegeWeapon != null && this.ShipSiegeWeapon.PilotAgent == agent;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0004C706 File Offset: 0x0004A906
		public void SetCustomSailSetting(bool enableCustomSailSetting, SailInput customSailSetting)
		{
			this.HasCustomSailSetting = enableCustomSailSetting;
			this._customSailSetting = customSailSetting;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0004C716 File Offset: 0x0004A916
		public void ShootBallista()
		{
			this.ShipSiegeWeapon.Shoot();
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0004C724 File Offset: 0x0004A924
		public void TryToMaintainConnectionToAnotherShip(MissionShip otherShip, bool forceBridge = true, bool unbreakableBridge = false)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment == null)
				{
					shipAttachmentMachine.SetPreferredTargetShip(otherShip);
					if (shipAttachmentMachine.LinkedAttachmentPointMachine.CurrentAttachment == null)
					{
						shipAttachmentMachine.SetCanConnectToFriends(true);
						ShipAttachmentPointMachine bestEnemyAttachment = shipAttachmentMachine.GetBestEnemyAttachment(true, false);
						if (bestEnemyAttachment != null)
						{
							shipAttachmentMachine.ConnectWithAttachmentPointMachine(bestEnemyAttachment, forceBridge, unbreakableBridge);
						}
					}
				}
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0004C7A8 File Offset: 0x0004A9A8
		public void DisconnectedWithShip(MissionShip otherShip)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.GetPreferredTargetShip() == otherShip)
				{
					shipAttachmentMachine.SetPreferredTargetShip(null);
					if (shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip == otherShip)
					{
						shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
				}
			}
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0004C82C File Offset: 0x0004AA2C
		public void InvalidateLocalBoundingBoxCached()
		{
			this._localBoundingBoxCacheInvalid = true;
			base.GameEntity.SetBoundingboxDirty();
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0004C84E File Offset: 0x0004AA4E
		public void ResetActiveFormationTroopOnShipCache()
		{
			this._anyActiveFormationTroopOnShip.Expire();
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0004C85B File Offset: 0x0004AA5B
		public void InvalidateActiveFormationTroopOnShipCache()
		{
			this._anyActiveFormationTroopOnShip.Expire();
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0004C868 File Offset: 0x0004AA68
		internal static void SeparateShipIslands(MissionShip ship1, MissionShip ship2)
		{
			bool flag = false;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship1._attachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && shipAttachmentMachine.CurrentAttachment.ShipIslandsConnected && (shipAttachmentMachine.CurrentAttachment.AttachmentSource.OwnerShip == ship2 || shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip == ship2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ship1.RecalculateShipIsland();
				if ((ship1.ShipIslandCombinedID & ship2.ShipUniqueBitwiseID) == 0UL)
				{
					ship2.RecalculateShipIsland();
				}
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0004C924 File Offset: 0x0004AB24
		internal static void MergeShipIslands(MissionShip ship1, MissionShip ship2)
		{
			if (ship1.ShipIslandCombinedID != ship2.ShipIslandCombinedID)
			{
				ulong num = ship1.ShipIslandCombinedID | ship2.ShipIslandCombinedID;
				ship1._temporaryMissionShipQueue.Clear();
				ship1._temporaryMissionShipQueue.Enqueue(ship1);
				while (ship1._temporaryMissionShipQueue.Count > 0)
				{
					MissionShip missionShip = ship1._temporaryMissionShipQueue.Dequeue();
					if (missionShip.ShipIslandCombinedID != num)
					{
						missionShip.ShipIslandCombinedID |= num;
						num = missionShip.ShipIslandCombinedID;
						foreach (MissionShip missionShip2 in missionShip.GetNavmeshConnectedShips())
						{
							if (missionShip2.ShipIslandCombinedID != num)
							{
								ship1._temporaryMissionShipQueue.Enqueue(missionShip2);
							}
						}
					}
				}
			}
		}

		// Token: 0x040005EE RID: 1518
		private const float DamageCooldownForShipInSeconds = 2f;

		// Token: 0x040005EF RID: 1519
		private const float CollisionDirectionSpeedThresholdToDamage = 2f;

		// Token: 0x040005F0 RID: 1520
		private const float MaxSoundPositionUpdateDistanceSquared = 2500f;

		// Token: 0x040005F2 RID: 1522
		public const string OuterDeckTroopSpTag = "sp_troop_outer_deck";

		// Token: 0x040005F3 RID: 1523
		public const string InnerDeckTroopSpTag = "sp_troop_inner_deck";

		// Token: 0x040005F4 RID: 1524
		public const string CaptainTroopSpTag = "sp_troop_captain";

		// Token: 0x040005F5 RID: 1525
		public const string CrewTroopSpTag = "sp_troop_crew_spawn";

		// Token: 0x040005F6 RID: 1526
		public const string RallyPointTag = "rally_point";

		// Token: 0x040005F7 RID: 1527
		public const string BannerTag = "banner_with_faction_color";

		// Token: 0x040005F8 RID: 1528
		public const string SailMeshTag = "sail_mesh_entity";

		// Token: 0x040005F9 RID: 1529
		public const float NavmeshDisableLimit = 0.35f;

		// Token: 0x040005FA RID: 1530
		private static TextObject PlayerSideShipSinkingText = new TextObject("{=jX6yqP3T}A friendly ship has started to sink!", null);

		// Token: 0x040005FB RID: 1531
		private static TextObject EnemySideShipSinkingText = new TextObject("{=nvTWWBib}An enemy ship has started to sink!", null);

		// Token: 0x040005FC RID: 1532
		private readonly MBList<MissionShip> _temporaryMissionShipContainer = new MBList<MissionShip>();

		// Token: 0x040005FD RID: 1533
		private readonly MBList<MissionShip> _temporaryMissionShipContainer2 = new MBList<MissionShip>();

		// Token: 0x040005FE RID: 1534
		private readonly MBQueue<MissionShip> _temporaryMissionShipQueue = new MBQueue<MissionShip>();

		// Token: 0x040005FF RID: 1535
		private static readonly int _scrapeSoundEventID = SoundEvent.GetEventIdFromString("event:/physics/vessel/ship_scraping");

		// Token: 0x04000600 RID: 1536
		private readonly QueryData<bool> _anyActiveFormationTroopOnShip;

		// Token: 0x04000611 RID: 1553
		private MBList<ValueTuple<int, SoundEvent>> _scrapeSoundEvents;

		// Token: 0x04000613 RID: 1555
		public bool ShouldUpdateSoundPos;

		// Token: 0x04000617 RID: 1559
		private SailInput _customSailSetting;

		// Token: 0x04000618 RID: 1560
		private MissionShipObject _missionShipObject;

		// Token: 0x04000619 RID: 1561
		private NavalAgentMoraleInteractionLogic _moraleInteractionLogic;

		// Token: 0x0400061A RID: 1562
		private MBList<MatrixFrame> _outerDeckLocalFrames;

		// Token: 0x0400061B RID: 1563
		private MBList<MatrixFrame> _innerDeckLocalFrames;

		// Token: 0x0400061C RID: 1564
		private MBList<MatrixFrame> _crewSpawnLocalFrames;

		// Token: 0x0400061D RID: 1565
		private int _nextDeckSpawnFrameIndex;

		// Token: 0x0400061E RID: 1566
		private int _nextCrewSpawnFrameIndex;

		// Token: 0x0400061F RID: 1567
		private bool _autoUpdateController = true;

		// Token: 0x04000621 RID: 1569
		private MBList<ShipAttachmentMachine> _attachmentMachines;

		// Token: 0x04000622 RID: 1570
		private MBList<IShipEventListener> _shipEventListeners;

		// Token: 0x04000623 RID: 1571
		private bool _isCapsized;

		// Token: 0x04000624 RID: 1572
		private MBList<ShipAttachmentPointMachine> _attachmentPointMachines;

		// Token: 0x04000625 RID: 1573
		private bool _postponeOnUnitAttached;

		// Token: 0x04000626 RID: 1574
		private Timer _postponeOnUnitAttachedTimer;

		// Token: 0x04000628 RID: 1576
		private MBList<ShipShieldComponent> _shields;

		// Token: 0x04000629 RID: 1577
		private Timer _capsizeDamageTimer;

		// Token: 0x0400062A RID: 1578
		private MBList<GameEntity> _bannerEntities;

		// Token: 0x0400062B RID: 1579
		private MBList<GameEntity> _sailMeshEntities;

		// Token: 0x0400062C RID: 1580
		private WorldPosition _cachedWorldPositionOnDeck;

		// Token: 0x0400062D RID: 1581
		private bool _isCachedWorldPositionOnDeckDirty = true;

		// Token: 0x0400062E RID: 1582
		private bool _isShipNavmeshDisabled;

		// Token: 0x0400062F RID: 1583
		private bool _isRemoved;

		// Token: 0x04000630 RID: 1584
		private float _nextFireHitPointRestoreTime;

		// Token: 0x04000631 RID: 1585
		private float _nextPermanentBurnDamageTime;

		// Token: 0x04000632 RID: 1586
		private bool _foldSailsOnBridgeConnection = true;

		// Token: 0x04000633 RID: 1587
		private HashSet<MissionShip> _visitedMissionShips;

		// Token: 0x04000634 RID: 1588
		private Vec2[] _localPhysicsBoundingBoxXYPlaneVertices;

		// Token: 0x04000635 RID: 1589
		private Vec2[] _physicsBoundingBoxXYPlaneVertices;

		// Token: 0x04000636 RID: 1590
		private Vec2[] _criticalZoneVertices;

		// Token: 0x04000637 RID: 1591
		private ShipInputProcessor _inputProcessor;

		// Token: 0x04000638 RID: 1592
		private ShipActuators _actuators;

		// Token: 0x04000639 RID: 1593
		private ShipInputRecord _inputRecord;

		// Token: 0x0400063A RID: 1594
		private NavalPhysics _physics;

		// Token: 0x0400063B RID: 1595
		private float[] _partialHitPoints;

		// Token: 0x0400063C RID: 1596
		private MBList<ShipAttachmentMachine> _shipAttachmentMachines;

		// Token: 0x0400063D RID: 1597
		private MBList<ShipOarMachine> _leftSideShipOarMachines;

		// Token: 0x0400063E RID: 1598
		private MBList<ShipOarMachine> _rightSideShipOarMachines;

		// Token: 0x0400063F RID: 1599
		private MBList<ShipOarMachine> _shipOarMachines;

		// Token: 0x04000640 RID: 1600
		private MBList<ShipUnmannedOar> _shipUnmannedOars;

		// Token: 0x04000641 RID: 1601
		private MBList<ClimbingMachine> _climbingMachines;

		// Token: 0x04000642 RID: 1602
		private MBList<DestructableComponent> _allDestructibleComponents;

		// Token: 0x04000643 RID: 1603
		private ShipDWAAgentDelegate _dwaAgentDelegate;

		// Token: 0x04000644 RID: 1604
		private MissionShipRam _ram;

		// Token: 0x04000645 RID: 1605
		private MBList<AmmoBarrelBase> _ammoBarrels;

		// Token: 0x04000646 RID: 1606
		private float _connectionBlockedShipTime;

		// Token: 0x04000647 RID: 1607
		private float _disconnectionBlockedShipTime;

		// Token: 0x04000648 RID: 1608
		private MBList<SailVisual> _sailVisuals;

		// Token: 0x04000649 RID: 1609
		private BoundingBox _localBoundingBoxCached;

		// Token: 0x0400064A RID: 1610
		private bool _localBoundingBoxCacheInvalid = true;

		// Token: 0x0400064C RID: 1612
		private List<ValueTuple<GameEntity, PhysicsEventType>> _currentCollisionStatesToShips = new List<ValueTuple<GameEntity, PhysicsEventType>>();

		// Token: 0x0400064D RID: 1613
		private PhysicsEventType _currentCollisionState = 2;

		// Token: 0x0400064E RID: 1614
		private readonly Dictionary<MissionShip, float> _shipDamageCooldowns = new Dictionary<MissionShip, float>();

		// Token: 0x0400064F RID: 1615
		private static uint _missionShipScriptNameHash = Managed.GetStringHashCode("MissionShip");

		// Token: 0x020001E7 RID: 487
		public enum ShipInstanceType
		{
			// Token: 0x04000D88 RID: 3464
			None,
			// Token: 0x04000D89 RID: 3465
			MissionShip,
			// Token: 0x04000D8A RID: 3466
			EditorShip
		}

		// Token: 0x020001E8 RID: 488
		public enum SailState : byte
		{
			// Token: 0x04000D8C RID: 3468
			Intact,
			// Token: 0x04000D8D RID: 3469
			Burning,
			// Token: 0x04000D8E RID: 3470
			Destroyed
		}
	}
}
