using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Quest4;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x02000027 RID: 39
	public class FloatingFortressSetPieceBattleMissionController : MissionLogic
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000095A9 File Offset: 0x000077A9
		public bool IsStartedFromCheckpoint { get; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000095B1 File Offset: 0x000077B1
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000095B9 File Offset: 0x000077B9
		public bool IsPhaseOneCompleted { get; private set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000095C2 File Offset: 0x000077C2
		public MBReadOnlyList<MissionShip> EnemyShipsOrdered
		{
			get
			{
				return this._enemyMissionShipsOrdered;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000095CC File Offset: 0x000077CC
		public FloatingFortressSetPieceBattleMissionController(bool startFromCheckpoint)
		{
			this.IsStartedFromCheckpoint = startFromCheckpoint;
			this._playerShipStandingStillLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=Liuo6bPa}Don’t sit still in the water for too long! The next shot might be the end of us!", 0f, 2),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=MvBoxokz}Keep rowing! Make us hard to hit!", 0f, 2),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=4a51lp3z}Row! Let’s not be sitting ducks here.", 0f, 2),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=jaKW2HIJ}Unless you want to swim back, I suggest we keep moving!", 0f, 2),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=lHyQQPLm}Standing still? You cold? You want some flaming pitch to warm you up?", 0f, 2)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 10f, false);
			this._playerShipHitLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=qA4pYH6z}That hit us! We’re still afloat, but the next time we might not be so lucky", 0f, 3),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=Yv3BQ7cT}Stamp out those sparks, lads! Let’s not get hit again.", 0f, 3)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 15f, false);
			this._playerTookMangonelDownLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=bdpsa5CC}One mangonel down!", 0f, 4),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=k5NjdC48}You smashed that mangonel! Look at it, like a broken toy!", 0f, 4)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 0f, true);
			this._playerTookAllMangonelsDownLine = new FloatingFortressSetPieceBattleMissionController.SequencedConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=75khXDaR}You silenced those mangonels! Now let’s all move in and board them!", 0f, 2),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Gangradir.CharacterObject, "{=4r2IhSCi}We’re right behind you! Row, lads, row!", 0f, 2)
			}, 10000f);
			this._playerShipTooCloseLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=tl473Yje}Let’s keep our distance! Their decks are packed with bowmen!", 15f, 2);
			this._playerShipLowHpLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=eAabzGkE}Our timbers are groaning like a sick man.", 10000f, 2);
			this._playerShipSailDestroyedLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=gzvtND1s}Our sail is down!", 10000f, 3);
			this._playerShipRemainingAmmoLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=O4oqNTAl}Choose your targets! Take out the mangonels before we run out of bolts!", 10000f, 3);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00009E38 File Offset: 0x00008038
		public override void AfterStart()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
			base.Mission.Scene.SetAtmosphereWithName("TOD_naval_09_00_Overcast");
			this._navalShipsLogic.ShipHitEvent += this.OnShipHit;
			base.Mission.Teams.Add(1, base.Mission.PlayerTeam.Color, base.Mission.PlayerTeam.Color2, base.Mission.PlayerTeam.Banner, true, false, true);
			this._navalAgentsLogic.UpdateTeamAgentsData();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00009EF4 File Offset: 0x000080F4
		public override void OnMissionTick(float dt)
		{
			if (!this._isPhaseOneInitialized)
			{
				this.TickPhaseOneInitialization();
			}
			if (this._shouldStartPhaseTwo && !this._isPhaseTwoInitialized)
			{
				this.TickPhaseTwoInitialization();
			}
			if (this._isPhaseOneInitialized && !this._isPhaseTwoInitialized)
			{
				this.TickPhaseOneLogic(dt);
			}
			if (this._isPhaseTwoInitialized)
			{
				this.TickPhaseTwoLogic(dt);
			}
			if (this._isPhaseOneInitialized && this.IsStartedFromCheckpoint && !this._isPhaseTwoInitialized)
			{
				Agent.Main.Controller = 2;
				this._shouldStartPhaseTwo = true;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00009F78 File Offset: 0x00008178
		private void TickPhaseOneInitialization()
		{
			this._currentPhaseOneInitializationTick++;
			if (this._currentPhaseOneInitializationTick == 1)
			{
				this.UpdateEntityReferences();
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_wind");
				if (gameEntity != null)
				{
					this.SetWindStrengthAndDirection(gameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized(), gameEntity.GetGlobalScale().z);
				}
				base.Mission.Scene.SetWaterStrength(2f);
				this.SpawnPlayerShip();
				this.SpawnEnemyShips();
				this.ConnectEnemyShips();
				using (List<MissionShip>.Enumerator enumerator = this._enemyMissionShipsOrdered.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Ship ship;
						if ((ship = (enumerator.Current.ShipOrigin as Ship)) != null)
						{
							ship.IsInvulnerable = true;
						}
					}
				}
				base.Mission.PlayerTeam.SetPlayerRole(true, true);
				this.UpdateEntityReferences();
			}
			if (this._currentPhaseOneInitializationTick == 2)
			{
				this.SpawnPlayerShipAgents();
				this.SpawnPlayer();
				for (int i = 0; i < this._enemyMissionShipsOrdered.Count; i++)
				{
					ValueTuple<string, int>[] source = this._initialEnemyShipAgents[i];
					this.SpawnEnemyShipAgents(this._enemyMissionShipsOrdered[i], source);
				}
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._playerShip, this._playerShip);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(0);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(2);
				if (Agent.Main != null && Agent.Main.IsUsingGameObject)
				{
					Agent.Main.StopUsingGameObject(true, 1);
				}
				this._navalShipsLogic.SetDeploymentMode(false);
				Mission.Current.OnDeploymentFinished();
				Mission.Current.OnAfterDeploymentFinished();
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					missionShip.SetAnchor(true, true, 1f);
					missionShip.BlockConnection();
				}
				this._playerShip.OnSetRangedWeaponControlMode(true);
				this._isPhaseOneInitialized = true;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000A1C0 File Offset: 0x000083C0
		private void TickPhaseOneLogic(float dt)
		{
			if (this._playerShip.IsSinking)
			{
				this.OnMissionFailed();
				return;
			}
			if (this._playerShip.SailHitPoints <= 0f)
			{
				this._playerShipSailDestroyedLine.TryPlayLine();
			}
			if (this._playerShip.HitPoints <= this._playerShip.MaxHealth * 0.65f)
			{
				this._playerShipLowHpLine.TryPlayLine();
			}
			if (this._enemySiegeWeaponDestructables.Count == 0)
			{
				return;
			}
			if (this._playerShip.ShipSiegeWeapon.DestructionComponent.IsDestroyed || this._playerShip.ShipSiegeWeapon.AmmoCount == 0)
			{
				this._playerLoseRemainingTime -= dt;
				if (this._playerLoseRemainingTime <= 0f)
				{
					this.OnMissionFailed();
					return;
				}
			}
			bool flag = this._playerShip.GameEntity.GlobalPosition.Distance(this._trailingTargetObject.GlobalPosition) < 15f;
			foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
			{
				if (Agent.Main != null && missionShip.GetIsAgentOnShip(Agent.Main))
				{
					this.OnMissionFailed();
				}
				if (this._playerShip.GameEntity.GlobalPosition.DistanceSquared(missionShip.GameEntity.GlobalPosition) <= 10000f)
				{
					this._playerShipTooCloseLine.TryPlayLine();
				}
				if (missionShip.ShipSiegeWeapon != null)
				{
					RangedSiegeWeapon shipSiegeWeapon = missionShip.ShipSiegeWeapon;
					if (!shipSiegeWeapon.IsDestroyed)
					{
						shipSiegeWeapon.GameEntity.SetContourColor(new uint?(new Color(1f, 0.68f, 0.44f, (MathF.Sin(base.Mission.CurrentTime * 2f) + 1f) / 2f).ToUnsignedInteger()), true);
					}
					if (flag && !shipSiegeWeapon.PilotStandingPoint.IsDisabled && shipSiegeWeapon.PilotAgent != null && shipSiegeWeapon.CanShootAtPoint(this._trailingTargetObject.GlobalPosition))
					{
						this._playerShipStandingStillLine.TryPlayLine();
					}
					if (!shipSiegeWeapon.IsDestroyed && !shipSiegeWeapon.PilotStandingPoint.IsDisabled && (shipSiegeWeapon.PilotStandingPoint.UserAgent == null || !shipSiegeWeapon.PilotStandingPoint.UserAgent.IsActive()) && !shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo && shipSiegeWeapon.State == null)
					{
						float num = 1000000f;
						Agent agent = null;
						foreach (Agent agent2 in this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip))
						{
							if (!agent2.IsHero && agent2.Detachment == null)
							{
								float num2 = agent2.Position.DistanceSquared(shipSiegeWeapon.GameEntity.GlobalPosition);
								if (num2 < num)
								{
									num = num2;
									agent = agent2;
								}
							}
						}
						if (agent != null)
						{
							shipSiegeWeapon.AddAgentAtSlotIndex(agent, shipSiegeWeapon.PilotStandingPointSlotIndex);
						}
					}
				}
			}
			RangedSiegeWeapon shipSiegeWeapon2 = this._playerShip.ShipSiegeWeapon;
			if (shipSiegeWeapon2 != null)
			{
				if ((float)shipSiegeWeapon2.AmmoCount <= (float)this._enemySiegeWeaponDestructables.Count * 3f)
				{
					this._playerShipRemainingAmmoLine.TryPlayLine();
				}
				if (shipSiegeWeapon2.AmmoCount == 0)
				{
					this.OnMissionFailed();
				}
				if (!shipSiegeWeapon2.IsDestroyed && (shipSiegeWeapon2.PilotStandingPoint.UserAgent == null || !shipSiegeWeapon2.PilotStandingPoint.UserAgent.IsActive()) && !shipSiegeWeapon2.PilotStandingPoint.HasAIMovingTo && shipSiegeWeapon2.State == null)
				{
					float num3 = 1000000f;
					Agent agent3 = null;
					foreach (Agent agent4 in this._navalAgentsLogic.GetActiveAgentsOfShip(this._playerShip))
					{
						if (!agent4.IsHero && agent4.Detachment == null)
						{
							float num4 = agent4.Position.DistanceSquared(shipSiegeWeapon2.GameEntity.GlobalPosition);
							if (num4 < num3)
							{
								num3 = num4;
								agent3 = agent4;
							}
						}
					}
					if (agent3 != null)
					{
						shipSiegeWeapon2.AddAgentAtSlotIndex(agent3, shipSiegeWeapon2.PilotStandingPointSlotIndex);
					}
				}
			}
			this._playerShipTargetObjectTrailController.RecordPosition(this._playerShip.GameEntity.GlobalPosition, base.Mission.CurrentTime);
			this._trailingTargetObject.WeakEntity.SetGlobalPosition(this._playerShipTargetObjectTrailController.GetTrailEndPosition(base.Mission.CurrentTime));
			if (flag)
			{
				this._playerShipTargetObject.GameEntity.SetGlobalPosition(this._playerShip.GameEntity.GlobalPosition);
				return;
			}
			if (this._lastRandomAttackPointPickTime + 1f < base.Mission.CurrentTime)
			{
				this._randomAttackPoint = this.GetRandomPointOnCircle(Vec3.Zero, 15f);
				this._lastRandomAttackPointPickTime = base.Mission.CurrentTime;
			}
			Vec3 globalPosition = this._playerShip.GameEntity.GlobalPosition + this._randomAttackPoint;
			this._playerShipTargetObject.GameEntity.SetGlobalPosition(globalPosition);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A740 File Offset: 0x00008940
		private void TickPhaseTwoLogic(float dt)
		{
			if (this._boardFloatingFortressObjective.IsCompleted && this._defeatTheEnemyCrewObjective == null)
			{
				this._defeatTheEnemyCrewObjective = new DefeatTheEnemyCrewObjective(base.Mission);
				this._missionObjectiveLogic.StartObjective(this._defeatTheEnemyCrewObjective);
			}
			for (int i = 0; i < this._playerAllyShipAnchorState.Count; i++)
			{
				ValueTuple<MissionShip, bool> valueTuple = this._playerAllyShipAnchorState[i];
				Vec3 globalPosition = valueTuple.Item1.GameEntity.GlobalPosition;
				if (valueTuple.Item2)
				{
					if (valueTuple.Item1.GetIsConnectedToEnemy() && valueTuple.Item1.Physics.IsAnchored)
					{
						valueTuple.Item1.SetAnchor(false, false, 1f);
					}
				}
				else if (valueTuple.Item1.Physics.IsAnchored)
				{
					if (valueTuple.Item1.Physics.AnchorGlobalFrame.origin.DistanceSquared(globalPosition) < 200f)
					{
						valueTuple.Item1.SetAnchor(true, true, 1f);
						valueTuple.Item2 = true;
						this._playerAllyShipAnchorState[i] = valueTuple;
					}
				}
				else
				{
					Vec3 globalPosition2 = valueTuple.Item1.ShipOrder.TargetShip.GameEntity.GlobalPosition;
					if (globalPosition.DistanceSquared(globalPosition2) < 900f)
					{
						Vec3 vec = (globalPosition2 - globalPosition).NormalizedCopy();
						valueTuple.Item1.SetAnchor(true, false, 1f);
						MissionShip item = valueTuple.Item1;
						Vec2 asVec = globalPosition2.AsVec2;
						Vec2 asVec2 = vec.AsVec2;
						item.SetAnchorFrame(asVec, asVec2, 0.2f);
					}
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000A8E4 File Offset: 0x00008AE4
		private void SpawnPlayerShip()
		{
			Formation formation = Mission.GetTeam(0).GetFormation(0);
			Ship ship = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>("naval_storyline_quest_4_player_medit_ship"))
			{
				IsTradeable = false,
				IsUsedByQuest = true,
				Owner = PartyBase.MainParty
			};
			foreach (KeyValuePair<string, string> keyValuePair in this._playerShipUpgradePieces)
			{
				ship.SetPieceAtSlot(keyValuePair.Key, Campaign.Current.ObjectManager.GetObject<ShipUpgradePiece>(keyValuePair.Value));
			}
			this._playerShip = this.CreateMissionShip(ship, this.IsStartedFromCheckpoint ? "sp_player_phase_two_start" : "sp_player_ship", formation);
			this._playerShip.SetShipOrderActive(false);
			this._trailingTargetObject = GameEntity.CreateEmpty(base.Mission.Scene, true, true, true);
			this._playerShipTargetObject = MBExtensions.GetFirstScriptInFamilyDescending<ShipTargetMissionObject>(this._playerShip.GameEntity);
			((ShipBallistaAI)this._playerShip.ShipSiegeWeapon.Ai).SetCanAiUpdateAim(false);
			this._playerShip.ShipSiegeWeapon.SetStartAmmo(30);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000AA20 File Offset: 0x00008C20
		private void TickPhaseTwoInitialization()
		{
			this._currentPhaseTwoInitializationTick++;
			if (this._currentPhaseTwoInitializationTick == 1)
			{
				if (!this.IsStartedFromCheckpoint)
				{
					InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=BWSp3Uyj}Checkpoint reached.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
					GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_player_phase_two_start"));
					this._navalShipsLogic.TeleportShip(this._playerShip, gameEntity.GetGlobalFrame(), false, false, true);
				}
				((ShipBallistaAI)this._playerShip.ShipSiegeWeapon.Ai).SetCanAiUpdateAim(true);
				using (List<MissionShip>.Enumerator enumerator = this._enemyMissionShipsOrdered.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Ship ship;
						if ((ship = (enumerator.Current.ShipOrigin as Ship)) != null)
						{
							ship.IsInvulnerable = false;
						}
					}
				}
				this.SpawnAllyShips();
				if (Agent.Main.CurrentlyUsedGameObject != null)
				{
					Agent.Main.StopUsingGameObject(true, 1);
				}
				this._playerShip.SetShipOrderActive(true);
			}
			if (this._currentPhaseTwoInitializationTick == 2)
			{
				for (int i = 0; i < this._playerAllyMissionShips.Count; i++)
				{
					this.SpawnAllyShipAgents(this._playerAllyMissionShips[i], this._allyShipAgents[i]);
				}
				for (int j = 0; j < this._enemyMissionShipsOrdered.Count; j++)
				{
					ValueTuple<string, int>[] source = this._reinforcementEnemyShipAgents[j];
					this.SpawnEnemyShipAgents(this._enemyMissionShipsOrdered[j], source);
				}
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					missionShip.ResetConnectionBlock();
					missionShip.ShipOrder.SetOrderOarsmenLevel(0);
					missionShip.ShipOrder.SetCutLoose(false);
				}
				List<MissionShip> list = this._enemyMissionShipsOrdered.ToList<MissionShip>();
				using (List<MissionShip>.Enumerator enumerator = this._playerAllyMissionShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MissionShip playerAllyMissionShip = enumerator.Current;
						MissionShip missionShip2 = Extensions.MinBy<MissionShip, float>(list, (MissionShip x) => x.GameEntity.GlobalPosition.DistanceSquared(playerAllyMissionShip.GameEntity.GlobalPosition));
						list.Remove(missionShip2);
						playerAllyMissionShip.ShipOrder.SetShipEngageOrder(missionShip2);
						playerAllyMissionShip.ShipOrder.SetBoardingTargetShip(missionShip2);
					}
				}
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(0);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(2);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(1);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				CampaignInformationManager.ClearAllDialogNotifications(false);
				this._playerTookAllMangonelsDownLine.TryPlayLine();
				this._boardFloatingFortressObjective = new BoardFloatingFortressObjective(base.Mission, this._playerShip, this._enemyMissionShipsOrdered);
				this._missionObjectiveLogic.StartObjective(this._boardFloatingFortressObjective);
				this._isPhaseTwoInitialized = true;
			}
			Agent.Main.Health = Agent.Main.HealthLimit;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000AD80 File Offset: 0x00008F80
		private void SpawnAllyShips()
		{
			List<Formation> list = (from x in Mission.GetTeam(1).FormationsIncludingEmpty
			where x != this._playerShip.Formation
			select x).ToList<Formation>();
			for (int i = 0; i < this._allyShipHulls.Count; i++)
			{
				ShipHull hull = Campaign.Current.ObjectManager.GetObject<ShipHull>(this._allyShipHulls[i]);
				Ship ship;
				if ((ship = PartyBase.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == hull)) == null)
				{
					Ship ship2 = new Ship(hull);
					ship2.IsTradeable = false;
					ship2.IsUsedByQuest = true;
					ship = ship2;
					ship2.Owner = PartyBase.MainParty;
				}
				Ship ship3 = ship;
				foreach (ValueTuple<string, string> valueTuple in FloatingFortressSetPieceBattleMissionController.AllyShipUpgrades[i])
				{
					string item = valueTuple.Item1;
					string item2 = valueTuple.Item2;
					if (ship3.HasSlot(item))
					{
						ship3.SetPieceAtSlot(item, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(item2));
					}
				}
				ship3.ChangeFigurehead(this._allyShipFigureheads[i]);
				string allySpawnPoint = FloatingFortressSetPieceBattleMissionController.GetAllySpawnPoint(i);
				MissionShip missionShip = this.CreateMissionShip(ship3, allySpawnPoint, list[i]);
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(allySpawnPoint);
				this._navalShipsLogic.TeleportShip(missionShip, gameEntity.GetGlobalFrame(), false, false, true);
				this._playerAllyMissionShips.Add(missionShip);
				this._playerAllyShipAnchorState.Add(new ValueTuple<MissionShip, bool>(missionShip, false));
			}
			foreach (MissionShip missionShip2 in this._playerAllyMissionShips)
			{
				missionShip2.OnDeploymentFinished();
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000AF48 File Offset: 0x00009148
		private void OnEnemyShipBallistaDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (this.IsPhaseOneCompleted)
			{
				return;
			}
			this._enemySiegeWeaponDestructables.Remove(target);
			this._playerTookMangonelDownLine.TryPlayLine();
			target.GameEntity.SetContourColor(null, true);
			if (this._enemySiegeWeaponDestructables.Count == 0)
			{
				this.IsPhaseOneCompleted = true;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AFA4 File Offset: 0x000091A4
		private void OnEnemyShipBallistaCoverDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			DestructableComponent destructableComponent = this._enemySiegeWeaponByCover[target];
			if (!destructableComponent.IsDestroyed)
			{
				int internalValue = (int)Game.Current.ObjectManager.GetObject<ItemObject>("ballista_projectile").Id.InternalValue;
				DestructableComponent destructableComponent2 = destructableComponent;
				Agent main = Agent.Main;
				int num = 10000;
				Vec3 globalPosition = destructableComponent.GameEntity.GlobalPosition;
				Vec3 one = Vec3.One;
				MissionWeapon missionWeapon = new MissionWeapon(ItemObject.GetItemFromWeaponKind(internalValue), null, null);
				destructableComponent2.TriggerOnHit(main, num, globalPosition, one, ref missionWeapon, -1, null);
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000B01E File Offset: 0x0000921E
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000B02C File Offset: 0x0000922C
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000B044 File Offset: 0x00009244
		private MissionShip CreateMissionShip(Ship ship, string spawnPointId, Formation formation)
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointId));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			MissionShip missionShip = missionBehavior.SpawnShip(ship, globalFrame, formation.Team, formation, false, 8, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000B0F0 File Offset: 0x000092F0
		private void SpawnEnemyShips()
		{
			MBList<Formation> formationsIncludingEmpty = Mission.GetTeam(2).FormationsIncludingEmpty;
			this._enemyMissionShipsOrdered = new MBList<MissionShip>();
			for (int i = 0; i < this._enemyShipHulls.Length; i++)
			{
				ValueTuple<string, string> valueTuple = this._enemyShipHulls[i];
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				ShipHull shipHullObject = Campaign.Current.ObjectManager.GetObject<ShipHull>(item);
				Ship ship;
				if ((ship = MapEvent.PlayerMapEvent.GetLeaderParty(Mission.Current.PlayerEnemyTeam.Side).Ships.FirstOrDefault((Ship x) => x.ShipHull == shipHullObject)) == null)
				{
					Ship ship2 = new Ship(shipHullObject);
					ship2.IsTradeable = false;
					ship2.IsUsedByQuest = true;
					ship = ship2;
					ship2.Owner = MapEvent.PlayerMapEvent.GetLeaderParty(Mission.Current.PlayerEnemyTeam.Side);
				}
				Ship ship3 = ship;
				if (ship3.HasSlot("fore"))
				{
					bool flag = !this.IsStartedFromCheckpoint && this._enemyShipsToAddBallista.ContainsKey(i + 1);
					ship3.SetPieceAtSlot("fore", flag ? Campaign.Current.ObjectManager.GetObject<ShipUpgradePiece>(this._enemyShipsToAddBallista[i + 1]) : null);
				}
				MissionShip missionShip = this.CreateMissionShip(ship3, item2, formationsIncludingEmpty[i]);
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(item2);
				missionShip.SetShipOrderActive(false);
				missionShip.ShipOrder.SetOrderOarsmenLevel(0);
				missionShip.SetCustomSailSetting(true, SailInput.Raised);
				missionShip.SetController(ShipControllerType.None, false);
				missionShip.ShipControllerMachine.PilotStandingPoint.SetDisabled(false);
				missionShip.SetCanBeTakenOver(false);
				this._navalShipsLogic.TeleportShip(missionShip, gameEntity.GetGlobalFrame(), false, true, true);
				if (missionShip.ShipSiegeWeapon != null)
				{
					this._enemySiegeWeaponDestructables.Add(missionShip.ShipSiegeWeapon.DestructionComponent);
				}
				this._enemyMissionShipsOrdered.Add(missionShip);
			}
			foreach (DestructableComponent destructableComponent in this._enemySiegeWeaponDestructables)
			{
				destructableComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnEnemyShipBallistaDestroyed);
				DestructableComponent destructableComponent2 = destructableComponent.GameEntity.GetFirstChildEntityWithTag("ballista_cover").GetScriptComponents<DestructableComponent>().FirstOrDefault<DestructableComponent>();
				if (destructableComponent2 != null)
				{
					this._enemySiegeWeaponByCover.Add(destructableComponent2, destructableComponent);
					destructableComponent2.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnEnemyShipBallistaCoverDestroyed);
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000B374 File Offset: 0x00009574
		private void ConnectEnemyShips()
		{
			for (int i = 0; i < this._enemyMissionShipsOrdered.Count; i++)
			{
				int index = i + 1;
				if (i == this._enemyMissionShipsOrdered.Count - 1)
				{
					index = 0;
				}
				this.TryMaintainConnection(this._enemyMissionShipsOrdered[i], this._enemyMissionShipsOrdered[index]);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000B3CC File Offset: 0x000095CC
		private void TryMaintainConnection(MissionShip ship, MissionShip otherShip)
		{
			int num = 0;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip == otherShip)
				{
					num++;
				}
			}
			if (num >= 1)
			{
				return;
			}
			Vec3 fortressCenter = Vec3.Zero;
			foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
			{
				fortressCenter += missionShip.GameEntity.GlobalPosition;
			}
			fortressCenter /= (float)this._enemyMissionShipsOrdered.Count;
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in from x in ship.AttachmentMachines
			orderby x.GameEntity.GlobalPosition.DistanceSquared(fortressCenter)
			select x)
			{
				if (shipAttachmentMachine2.CurrentAttachment == null)
				{
					shipAttachmentMachine2.SetPreferredTargetShip(otherShip);
					if (shipAttachmentMachine2.LinkedAttachmentPointMachine.CurrentAttachment == null)
					{
						shipAttachmentMachine2.SetCanConnectToFriends(true);
						ShipAttachmentPointMachine bestEnemyAttachment = shipAttachmentMachine2.GetBestEnemyAttachment(true, true);
						if (bestEnemyAttachment != null)
						{
							shipAttachmentMachine2.ConnectWithAttachmentPointMachine(bestEnemyAttachment, true, true);
							num++;
							if (num >= 1)
							{
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000B564 File Offset: 0x00009764
		private void SpawnPlayer()
		{
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.SpawnNextBatch(0, false, null);
			Agent main = Agent.Main;
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(main, this._playerShip, null);
			Mission.Current.PlayerTeam.PlayerOrderController.Owner = main;
			base.Mission.PlayerTeam.GetFormation(0).PlayerOwner = main;
			main.OnAgentHealthChanged += new Agent.OnAgentHealthChangedDelegate(this.OnMainAgentHealthChanged);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000B604 File Offset: 0x00009804
		private void SpawnPlayerShipAgents()
		{
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in this._playerShipTroops)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(this._playerShip, list.Count + 1);
			int deckFrameCount = this._playerShip.DeckFrameCount;
			Extensions.Shuffle<CharacterObject>(list);
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				MatrixFrame nextOuterInnerSpawnGlobalFrame = this._playerShip.GetNextOuterInnerSpawnGlobalFrame();
				CharacterObject characterObject = list.ElementAtOrDefault(num);
				if (characterObject == null)
				{
					return;
				}
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam).Formation(this._playerShip.Formation).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				agent.SetAlarmState(3);
				missionBehavior.AddAgentToShip(agent, this._playerShip);
				num++;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B798 File Offset: 0x00009998
		private void SetWindStrengthAndDirection(Vec2 direction, float strength)
		{
			Scene scene = Mission.Current.Scene;
			Vec2 vec = strength * direction;
			scene.SetGlobalWindVelocity(ref vec);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B7C0 File Offset: 0x000099C0
		private void SpawnEnemyShipAgents(MissionShip ship, ValueTuple<string, int>[] source)
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, source.Sum((ValueTuple<string, int> x) => x.Item2));
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in source)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			Extensions.Shuffle<CharacterObject>(list);
			int deckFrameCount = ship.DeckFrameCount;
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				CharacterObject characterObject = list[num];
				if (characterObject == null)
				{
					return;
				}
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).Formation(ship.Formation).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				agent.SetAlarmState(3);
				missionBehavior.AddAgentToShip(agent, ship);
				num++;
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B934 File Offset: 0x00009B34
		private void SpawnAllyShipAgents(MissionShip ship, ValueTuple<string, int>[] source)
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, source.Sum((ValueTuple<string, int> x) => x.Item2));
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in source)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			Extensions.Shuffle<CharacterObject>(list);
			int deckFrameCount = ship.DeckFrameCount;
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				CharacterObject characterObject = list[num];
				if (characterObject == null)
				{
					return;
				}
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerAllyTeam).InitialPosition(ref nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
				agent.SetAlarmState(3);
				missionBehavior.AddAgentToShip(agent, ship);
				num++;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000BA9C File Offset: 0x00009C9C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if ((Extensions.IsEmpty<Agent>(base.Mission.PlayerTeam.ActiveAgents) || (affectedAgent.IsMainAgent && !this._shouldStartPhaseTwo)) && !this._isMissionSuccessful)
			{
				this.OnMissionFailed();
				return;
			}
			if (Extensions.IsEmpty<Agent>(base.Mission.PlayerEnemyTeam.ActiveAgents) && !this._isMissionFailed && !this._isMissionSuccessful)
			{
				this.OnMissionSucceeded();
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000BB0C File Offset: 0x00009D0C
		private void OnMainAgentHealthChanged(Agent agent, float oldHealth, float newHealth)
		{
			if (!this._shouldStartPhaseTwo && newHealth <= 0f)
			{
				this.OnMissionFailed();
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000BB24 File Offset: 0x00009D24
		private void OnMissionSucceeded()
		{
			if (this._isMissionSuccessful || this._isMissionFailed || Mission.Current.CurrentState == 3)
			{
				return;
			}
			this._isMissionSuccessful = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(2, false);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000BB57 File Offset: 0x00009D57
		private void OnMissionFailed()
		{
			if (this._isMissionFailed || this._isMissionSuccessful || Mission.Current.CurrentState == 3)
			{
				return;
			}
			this._isMissionFailed = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(1, false);
			base.Mission.EndMission();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000BB98 File Offset: 0x00009D98
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool result = false;
			if (this._isMissionSuccessful)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, true);
				result = true;
			}
			else if (this._isMissionFailed)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				result = true;
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000BBDC File Offset: 0x00009DDC
		public void OnViewFadeOut(int reason)
		{
			switch (reason)
			{
			case 0:
				break;
			case 1:
			{
				this._playerShip.SetShipOrderActive(true);
				MBList<ShipMangonel> mblist = new MBList<ShipMangonel>();
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					if (missionShip.ShipSiegeWeapon != null)
					{
						mblist.Add(missionShip.ShipSiegeWeapon as ShipMangonel);
					}
				}
				this._missionObjectiveLogic.StartObjective(new DestroyMangonelsObjective(base.Mission, mblist));
				Agent.Main.Controller = 2;
				return;
			}
			case 2:
			{
				CaptureTheImperialMerchantPrusas captureTheImperialMerchantPrusas = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase x) => x is CaptureTheImperialMerchantPrusas) as CaptureTheImperialMerchantPrusas;
				if (captureTheImperialMerchantPrusas != null)
				{
					captureTheImperialMerchantPrusas.OnCheckPointReached();
				}
				this._shouldStartPhaseTwo = true;
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000BCD4 File Offset: 0x00009ED4
		public override void OnRetreatMission()
		{
			this._isMissionFailed = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(1, false);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000BCEC File Offset: 0x00009EEC
		private void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex)
		{
			if (weapon.CurrentUsageItem == null)
			{
				return;
			}
			if (Extensions.HasAnyFlag<WeaponFlags>(weapon.CurrentUsageItem.WeaponFlags, 131072L) && ship == this._playerShip && !this._isPhaseTwoInitialized)
			{
				this._playerShipHitLine.TryPlayLine();
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000BD38 File Offset: 0x00009F38
		private void DestroyEnemyBallistas()
		{
			int internalValue = (int)Game.Current.ObjectManager.GetObject<ItemObject>("ballista_projectile").Id.InternalValue;
			for (int i = this._enemySiegeWeaponDestructables.Count - 1; i >= 0; i--)
			{
				DestructableComponent destructableComponent = this._enemySiegeWeaponDestructables[i];
				Agent main = Agent.Main;
				int num = 1000;
				Vec3 globalPosition = this._enemySiegeWeaponDestructables[i].GameEntity.GlobalPosition;
				Vec3 one = Vec3.One;
				MissionWeapon missionWeapon = new MissionWeapon(ItemObject.GetItemFromWeaponKind(internalValue), null, null);
				destructableComponent.TriggerOnHit(main, num, globalPosition, one, ref missionWeapon, -1, null);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000BDCC File Offset: 0x00009FCC
		private Vec3 GetRandomPointOnCircle(Vec3 center, float radius)
		{
			float num = MBRandom.RandomFloat * 3.1415927f * 2f;
			float num2 = center.x + radius * MathF.Cos(num);
			float num3 = center.y + radius * MathF.Sin(num);
			return new Vec3(num2, num3, center.z, -1f);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000BE1B File Offset: 0x0000A01B
		private static string GetAllySpawnPoint(int i)
		{
			return string.Format("sp_player_reinforcement_{0}", i + 1);
		}

		// Token: 0x040000A6 RID: 166
		private const float PlayerShipTargetingWarningDistance = 15f;

		// Token: 0x040000A7 RID: 167
		private const float TimeToLoseAfterLastBallistaShot = 5f;

		// Token: 0x040000A8 RID: 168
		private const float BallistaRandomAttackRadius = 15f;

		// Token: 0x040000A9 RID: 169
		private const float BallistaRandomAttackPointSelectionTime = 1f;

		// Token: 0x040000AA RID: 170
		private const string PlayerPhaseOneSpawnPointTag = "sp_player_ship";

		// Token: 0x040000AB RID: 171
		private const string PlayerPhaseTwoSpawnPointTag = "sp_player_phase_two_start";

		// Token: 0x040000AC RID: 172
		private const float PlayerShipTooCloseThresholdDistanceSquared = 10000f;

		// Token: 0x040000AD RID: 173
		private const float PlayerShipLowHpThresholdRatio = 0.65f;

		// Token: 0x040000AE RID: 174
		private const float PlayerRemainingAmmoThresholdRatio = 3f;

		// Token: 0x040000AF RID: 175
		private const float AllyShipAnchorFrameConnectionDistanceSquared = 900f;

		// Token: 0x040000B0 RID: 176
		private const string PlayerStartingShipHull = "naval_storyline_quest_4_player_medit_ship";

		// Token: 0x040000B1 RID: 177
		private const float AllyShipDistanceToSelfAnchor = 200f;

		// Token: 0x040000B2 RID: 178
		private const int PlayerBallistaStartingAmmo = 30;

		// Token: 0x040000B3 RID: 179
		private const int BridgesBetweenEnemyShips = 1;

		// Token: 0x040000B4 RID: 180
		private static readonly List<ValueTuple<string, string>[]> AllyShipUpgrades = new List<ValueTuple<string, string>[]>
		{
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl2"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl1")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl3"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl2")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl2"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl2")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl3"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl3")
			}
		};

		// Token: 0x040000B5 RID: 181
		private readonly List<Figurehead> _allyShipFigureheads = new List<Figurehead>
		{
			DefaultFigureheads.Raven,
			DefaultFigureheads.Turtle,
			DefaultFigureheads.Boar,
			DefaultFigureheads.Dragon
		};

		// Token: 0x040000B6 RID: 182
		private readonly List<string> _allyShipHulls = new List<string>
		{
			"northern_medium_ship",
			"northern_medium_ship",
			"northern_light_ship",
			"northern_medium_ship"
		};

		// Token: 0x040000B7 RID: 183
		private readonly List<ValueTuple<string, int>[]> _allyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 40)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 39)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 16),
				new ValueTuple<string, int>("skolderbrotva_tier_2", 3)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("gangradirs_kin_melee", 20),
				new ValueTuple<string, int>("gangradirs_kin_ranged", 20)
			}
		};

		// Token: 0x040000B8 RID: 184
		private readonly List<ValueTuple<string, int>> _playerShipTroops = new List<ValueTuple<string, int>>
		{
			new ValueTuple<string, int>("skolderbrotva_tier_2", 2),
			new ValueTuple<string, int>("skolderbrotva_tier_3", 28)
		};

		// Token: 0x040000B9 RID: 185
		private readonly Dictionary<string, string> _playerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"fore",
				"fore_ballista"
			},
			{
				"aft",
				""
			},
			{
				"hull",
				""
			},
			{
				"deck",
				""
			},
			{
				"oars",
				""
			},
			{
				"sail",
				"sails_lvl3"
			},
			{
				"roof",
				"roof_8"
			}
		};

		// Token: 0x040000BA RID: 186
		private readonly ValueTuple<string, string>[] _enemyShipHulls = new ValueTuple<string, string>[]
		{
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_1"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_2"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_3"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_round_ship", "sp_enemy_ship_4"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_5"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_7"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_6"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_8")
		};

		// Token: 0x040000BB RID: 187
		private readonly List<ValueTuple<string, int>[]> _initialEnemyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 5),
				new ValueTuple<string, int>("sea_hounds", 10)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 6),
				new ValueTuple<string, int>("sea_hounds_pups", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 9),
				new ValueTuple<string, int>("sea_hounds_pups", 14)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 4),
				new ValueTuple<string, int>("sea_hounds", 11)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 3),
				new ValueTuple<string, int>("sea_hounds", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 3),
				new ValueTuple<string, int>("sea_hounds_pups", 6)
			}
		};

		// Token: 0x040000BC RID: 188
		private readonly List<ValueTuple<string, int>[]> _reinforcementEnemyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 5),
				new ValueTuple<string, int>("sea_hounds_pups", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 1),
				new ValueTuple<string, int>("sea_hounds_pups", 3)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 6),
				new ValueTuple<string, int>("sea_hounds", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 1),
				new ValueTuple<string, int>("sea_hounds_pups", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			}
		};

		// Token: 0x040000BD RID: 189
		private readonly Dictionary<int, string> _enemyShipsToAddBallista = new Dictionary<int, string>
		{
			{
				2,
				"fore_mangonel"
			},
			{
				4,
				"fore_mangonel"
			},
			{
				6,
				"fore_mangonel"
			},
			{
				8,
				"fore_mangonel"
			}
		};

		// Token: 0x040000BE RID: 190
		private MissionShip _playerShip;

		// Token: 0x040000C1 RID: 193
		private GameEntity _trailingTargetObject;

		// Token: 0x040000C2 RID: 194
		private ShipTargetMissionObject _playerShipTargetObject;

		// Token: 0x040000C3 RID: 195
		private readonly FloatingFortressSetPieceBattleMissionController.TrailController _playerShipTargetObjectTrailController = new FloatingFortressSetPieceBattleMissionController.TrailController(6f, 0.25f);

		// Token: 0x040000C4 RID: 196
		private MBList<MissionShip> _enemyMissionShipsOrdered;

		// Token: 0x040000C5 RID: 197
		private bool _isPhaseOneInitialized;

		// Token: 0x040000C6 RID: 198
		private int _currentPhaseOneInitializationTick;

		// Token: 0x040000C7 RID: 199
		private float _playerLoseRemainingTime = 5f;

		// Token: 0x040000C8 RID: 200
		private float _lastRandomAttackPointPickTime;

		// Token: 0x040000C9 RID: 201
		private Vec3 _randomAttackPoint;

		// Token: 0x040000CA RID: 202
		private bool _shouldStartPhaseTwo;

		// Token: 0x040000CB RID: 203
		private bool _isPhaseTwoInitialized;

		// Token: 0x040000CC RID: 204
		private int _currentPhaseTwoInitializationTick;

		// Token: 0x040000CD RID: 205
		private bool _isMissionSuccessful;

		// Token: 0x040000CE RID: 206
		private bool _isMissionFailed;

		// Token: 0x040000CF RID: 207
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x040000D0 RID: 208
		private readonly MBList<MissionShip> _playerAllyMissionShips = new MBList<MissionShip>();

		// Token: 0x040000D1 RID: 209
		private readonly MBList<ValueTuple<MissionShip, bool>> _playerAllyShipAnchorState = new MBList<ValueTuple<MissionShip, bool>>();

		// Token: 0x040000D2 RID: 210
		private readonly MBList<DestructableComponent> _enemySiegeWeaponDestructables = new MBList<DestructableComponent>();

		// Token: 0x040000D3 RID: 211
		private readonly Dictionary<DestructableComponent, DestructableComponent> _enemySiegeWeaponByCover = new Dictionary<DestructableComponent, DestructableComponent>();

		// Token: 0x040000D4 RID: 212
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x040000D5 RID: 213
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040000D6 RID: 214
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipTooCloseLine;

		// Token: 0x040000D7 RID: 215
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipLowHpLine;

		// Token: 0x040000D8 RID: 216
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipRemainingAmmoLine;

		// Token: 0x040000D9 RID: 217
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipStandingStillLine;

		// Token: 0x040000DA RID: 218
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipHitLine;

		// Token: 0x040000DB RID: 219
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipSailDestroyedLine;

		// Token: 0x040000DC RID: 220
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerTookMangonelDownLine;

		// Token: 0x040000DD RID: 221
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerTookAllMangonelsDownLine;

		// Token: 0x040000DE RID: 222
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x040000DF RID: 223
		private BoardFloatingFortressObjective _boardFloatingFortressObjective;

		// Token: 0x040000E0 RID: 224
		private DefeatTheEnemyCrewObjective _defeatTheEnemyCrewObjective;

		// Token: 0x02000171 RID: 369
		private abstract class ConversationLine
		{
			// Token: 0x060016DF RID: 5855 RVA: 0x0009D503 File Offset: 0x0009B703
			public void TryPlayLine()
			{
				if (!this.CanBePlayed())
				{
					return;
				}
				this.Play();
			}

			// Token: 0x060016E0 RID: 5856
			protected abstract void Play();

			// Token: 0x060016E1 RID: 5857
			public abstract void Stop();

			// Token: 0x060016E2 RID: 5858
			public abstract bool IsPlaying();

			// Token: 0x060016E3 RID: 5859
			protected abstract bool CanBePlayed();
		}

		// Token: 0x02000172 RID: 370
		private class SimpleConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060016E5 RID: 5861 RVA: 0x0009D51C File Offset: 0x0009B71C
			public SimpleConversationLine(CharacterObject speaker, string line, float cooldown, MBInformationManager.NotificationPriority priority)
			{
				this._speaker = speaker;
				this._cooldown = cooldown;
				this._priority = priority;
				this._line = new TextObject(line, null);
				this._blockedTime = 0f;
			}

			// Token: 0x060016E6 RID: 5862 RVA: 0x0009D552 File Offset: 0x0009B752
			protected override void Play()
			{
				this._handle = CampaignInformationManager.AddDialogLine(this._line, this._speaker, null, 0, this._priority);
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060016E7 RID: 5863 RVA: 0x0009D58A File Offset: 0x0009B78A
			public override void Stop()
			{
				CampaignInformationManager.ClearDialogNotification(this._handle, false);
			}

			// Token: 0x060016E8 RID: 5864 RVA: 0x0009D598 File Offset: 0x0009B798
			public override bool IsPlaying()
			{
				return this._handle != null && CampaignInformationManager.GetStatusOfDialogNotification(this._handle) == 1;
			}

			// Token: 0x060016E9 RID: 5865 RVA: 0x0009D5B2 File Offset: 0x0009B7B2
			protected override bool CanBePlayed()
			{
				return this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000B4B RID: 2891
			private readonly TextObject _line;

			// Token: 0x04000B4C RID: 2892
			private readonly CharacterObject _speaker;

			// Token: 0x04000B4D RID: 2893
			private readonly float _cooldown;

			// Token: 0x04000B4E RID: 2894
			private readonly MBInformationManager.NotificationPriority _priority;

			// Token: 0x04000B4F RID: 2895
			private MBInformationManager.DialogNotificationHandle _handle;

			// Token: 0x04000B50 RID: 2896
			private float _blockedTime;
		}

		// Token: 0x02000173 RID: 371
		private class VariantConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060016EA RID: 5866 RVA: 0x0009D5CC File Offset: 0x0009B7CC
			public VariantConversationLine(FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType variationType, float cooldown, bool canShowEachLineOnce = false)
			{
				this._lines = lines.ToList<FloatingFortressSetPieceBattleMissionController.ConversationLine>();
				this._variationType = variationType;
				this._cooldown = cooldown;
				this._canShowEachLineOnce = canShowEachLineOnce;
				this._current = -1;
				this._active = null;
				this._blockedTime = 0f;
			}

			// Token: 0x060016EB RID: 5867 RVA: 0x0009D61C File Offset: 0x0009B81C
			protected override void Play()
			{
				FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType variationType = this._variationType;
				if (variationType != FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered)
				{
					if (variationType != FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Random)
					{
						Debug.FailedAssert("Unknown variation type!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\FloatingFortressSetPieceBattleMissionController.cs", "Play", 131);
						throw new ArgumentOutOfRangeException();
					}
					this._current = MBRandom.RandomInt(0, this._lines.Count);
				}
				else
				{
					this._current = (this._current + 1) % this._lines.Count;
				}
				this._active = this._lines[this._current];
				this._active.TryPlayLine();
				if (this._canShowEachLineOnce)
				{
					this._lines.RemoveAt(this._current);
				}
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060016EC RID: 5868 RVA: 0x0009D6DF File Offset: 0x0009B8DF
			public override void Stop()
			{
				this._active.Stop();
				this._active = null;
			}

			// Token: 0x060016ED RID: 5869 RVA: 0x0009D6F3 File Offset: 0x0009B8F3
			public override bool IsPlaying()
			{
				return this._active != null && this._active.IsPlaying();
			}

			// Token: 0x060016EE RID: 5870 RVA: 0x0009D70A File Offset: 0x0009B90A
			protected override bool CanBePlayed()
			{
				return this._lines.Count > 0 && this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000B51 RID: 2897
			private int _current;

			// Token: 0x04000B52 RID: 2898
			private FloatingFortressSetPieceBattleMissionController.ConversationLine _active;

			// Token: 0x04000B53 RID: 2899
			private float _blockedTime;

			// Token: 0x04000B54 RID: 2900
			private readonly List<FloatingFortressSetPieceBattleMissionController.ConversationLine> _lines;

			// Token: 0x04000B55 RID: 2901
			private readonly float _cooldown;

			// Token: 0x04000B56 RID: 2902
			private readonly FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType _variationType;

			// Token: 0x04000B57 RID: 2903
			private readonly bool _canShowEachLineOnce;

			// Token: 0x02000276 RID: 630
			public enum VariationType
			{
				// Token: 0x04001006 RID: 4102
				Ordered,
				// Token: 0x04001007 RID: 4103
				Random
			}
		}

		// Token: 0x02000174 RID: 372
		private class SequencedConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060016EF RID: 5871 RVA: 0x0009D731 File Offset: 0x0009B931
			public SequencedConversationLine(FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines, float cooldown)
			{
				this._lines = lines;
				this._cooldown = cooldown;
				this._blockedTime = 0f;
			}

			// Token: 0x060016F0 RID: 5872 RVA: 0x0009D754 File Offset: 0x0009B954
			protected override void Play()
			{
				FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines = this._lines;
				for (int i = 0; i < lines.Length; i++)
				{
					lines[i].TryPlayLine();
				}
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060016F1 RID: 5873 RVA: 0x0009D798 File Offset: 0x0009B998
			public override void Stop()
			{
				FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines = this._lines;
				for (int i = 0; i < lines.Length; i++)
				{
					lines[i].Stop();
				}
			}

			// Token: 0x060016F2 RID: 5874 RVA: 0x0009D7C2 File Offset: 0x0009B9C2
			public override bool IsPlaying()
			{
				return this._lines.Any((FloatingFortressSetPieceBattleMissionController.ConversationLine x) => x.IsPlaying());
			}

			// Token: 0x060016F3 RID: 5875 RVA: 0x0009D7EE File Offset: 0x0009B9EE
			protected override bool CanBePlayed()
			{
				return this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000B58 RID: 2904
			private float _blockedTime;

			// Token: 0x04000B59 RID: 2905
			private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine[] _lines;

			// Token: 0x04000B5A RID: 2906
			private readonly float _cooldown;
		}

		// Token: 0x02000175 RID: 373
		private class CircularBuffer<T>
		{
			// Token: 0x060016F4 RID: 5876 RVA: 0x0009D805 File Offset: 0x0009BA05
			public CircularBuffer(int capacity)
			{
				this._capacity = capacity;
				this._buffer = new T[capacity];
				this._head = 0;
				this._tail = 0;
				this.Count = 0;
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x060016F5 RID: 5877 RVA: 0x0009D835 File Offset: 0x0009BA35
			// (set) Token: 0x060016F6 RID: 5878 RVA: 0x0009D83D File Offset: 0x0009BA3D
			public int Count { get; private set; }

			// Token: 0x060016F7 RID: 5879 RVA: 0x0009D848 File Offset: 0x0009BA48
			public void Add(T item)
			{
				this._buffer[this._tail] = item;
				this._tail = (this._tail + 1) % this._capacity;
				if (this.Count < this._capacity)
				{
					int count = this.Count;
					this.Count = count + 1;
					return;
				}
				this._head = (this._head + 1) % this._capacity;
			}

			// Token: 0x170003AD RID: 941
			public T this[int index]
			{
				get
				{
					int num = (this._head + index) % this._capacity;
					return this._buffer[num];
				}
				set
				{
					int num = (this._head + index) % this._capacity;
					this._buffer[num] = value;
				}
			}

			// Token: 0x04000B5B RID: 2907
			private readonly T[] _buffer;

			// Token: 0x04000B5C RID: 2908
			private int _head;

			// Token: 0x04000B5D RID: 2909
			private int _tail;

			// Token: 0x04000B5E RID: 2910
			private readonly int _capacity;
		}

		// Token: 0x02000176 RID: 374
		private class TrailController
		{
			// Token: 0x060016FA RID: 5882 RVA: 0x0009D908 File Offset: 0x0009BB08
			public TrailController(float trailDelay, float recordInterval)
			{
				this._trailDelay = trailDelay;
				this._recordInterval = recordInterval;
				this._lastRecordTime = 0f;
				int num = (int)Math.Ceiling((double)(trailDelay / recordInterval));
				num = Math.Max(num, 10) + 1;
				this._positions = new FloatingFortressSetPieceBattleMissionController.CircularBuffer<Vec3>(num);
				this._timestamps = new FloatingFortressSetPieceBattleMissionController.CircularBuffer<float>(num);
			}

			// Token: 0x060016FB RID: 5883 RVA: 0x0009D962 File Offset: 0x0009BB62
			public void RecordPosition(Vec3 position, float currentTime)
			{
				if (currentTime - this._lastRecordTime >= this._recordInterval)
				{
					this._positions.Add(position);
					this._timestamps.Add(currentTime);
					this._lastRecordTime = currentTime;
				}
			}

			// Token: 0x060016FC RID: 5884 RVA: 0x0009D994 File Offset: 0x0009BB94
			public Vec3 GetTrailEndPosition(float currentTime)
			{
				if (this._positions.Count == 0)
				{
					return default(Vec3);
				}
				float num = currentTime - this._trailDelay;
				for (int i = this._timestamps.Count - 1; i >= 1; i--)
				{
					float num2 = this._timestamps[i - 1];
					float num3 = this._timestamps[i];
					if (num >= num2 && num <= num3)
					{
						float num4 = (num - num2) / (num3 - num2);
						Vec3 vec = this._positions[i - 1];
						Vec3 vec2 = this._positions[i];
						return Vec3.Lerp(vec, vec2, num4);
					}
				}
				if (num > this._timestamps[0])
				{
					return this._positions[this._positions.Count - 1];
				}
				return this._positions[0];
			}

			// Token: 0x04000B60 RID: 2912
			private readonly FloatingFortressSetPieceBattleMissionController.CircularBuffer<Vec3> _positions;

			// Token: 0x04000B61 RID: 2913
			private readonly FloatingFortressSetPieceBattleMissionController.CircularBuffer<float> _timestamps;

			// Token: 0x04000B62 RID: 2914
			private readonly float _trailDelay;

			// Token: 0x04000B63 RID: 2915
			private readonly float _recordInterval;

			// Token: 0x04000B64 RID: 2916
			private float _lastRecordTime;
		}
	}
}
