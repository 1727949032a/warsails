using System;
using System.Collections.Generic;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x0200007C RID: 124
	public class ShipOrder
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x000394D9 File Offset: 0x000376D9
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x000394E1 File Offset: 0x000376E1
		public MissionShip TargetShip { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x000394EA File Offset: 0x000376EA
		public bool HasAIController
		{
			get
			{
				return this._ownerShip.IsAIControlled;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000394F7 File Offset: 0x000376F7
		public bool HasStaticOrder
		{
			get
			{
				return this.MovementOrderEnum < ShipOrder.ShipMovementOrderEnum.StaticOrderCount;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00039502 File Offset: 0x00037702
		public bool IsAutoSelectingTargetShip
		{
			get
			{
				return this._autoSelectTargetShip;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0003950A File Offset: 0x0003770A
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00039512 File Offset: 0x00037712
		public int OarsmenLevel { get; private set; } = 2;

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0003951B File Offset: 0x0003771B
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00039523 File Offset: 0x00037723
		public bool TickDetachmentsNeeded { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0003952C File Offset: 0x0003772C
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00039534 File Offset: 0x00037734
		public bool BoardAtWill { get; private set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0003953D File Offset: 0x0003773D
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00039545 File Offset: 0x00037745
		public bool IsBoardingAvailable { get; set; } = true;

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0003954E File Offset: 0x0003774E
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00039556 File Offset: 0x00037756
		public ShipOrder.ShipMovementOrderEnum MovementOrderEnum { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0003955F File Offset: 0x0003775F
		public MissionShip ClosestEnemyShip
		{
			get
			{
				return this._closestEnemyShip.Value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x0003956C File Offset: 0x0003776C
		public bool IsEnemyOnShip
		{
			get
			{
				return this._isEnemyOnShip.Value;
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0003957C File Offset: 0x0003777C
		public ShipOrder(MissionShip missionShip, Formation ownerFormation)
		{
			this._ownerShip = missionShip;
			this.FormationJoinShip(ownerFormation);
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipControllerChanged += this.OnShipControllerChanged;
			this._navalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this._isEnemyOnShip = new QueryData<bool>(delegate()
			{
				if (this._ownerShip.Team == null)
				{
					return false;
				}
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.IsEnemyOf(this._ownerShip.Team))
					{
						foreach (Agent agent in team.ActiveAgents)
						{
							if (this._ownerShip.GetIsAgentOnShip(agent))
							{
								return true;
							}
						}
					}
				}
				return false;
			}, 3f);
			this._closestEnemyShip = new QueryData<MissionShip>(delegate()
			{
				float num = float.MaxValue;
				MissionShip result = null;
				Vec3 origin = this._ownerShip.GlobalFrame.origin;
				foreach (Team team in Mission.Current.Teams)
				{
					if (MBExtensions.IsOpponentOf(this._ownerFormation.Team.Side, team.Side))
					{
						foreach (Formation formation in team.FormationsIncludingEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								MissionShip missionShip2;
								this._navalShipsLogic.GetShip(team.TeamSide, formation.FormationIndex, out missionShip2);
								float num2 = missionShip2.GlobalFrame.origin.DistanceSquared(origin);
								if (num2 < num)
								{
									num = num2;
									result = missionShip2;
								}
							}
						}
					}
				}
				return result;
			}, 5f);
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Stop;
			this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
			this._detachmentTickTimer = new RandomTimer(Mission.Current.CurrentTime, 0.9f, 1.1f);
			this.TickDetachmentsNeeded = true;
			this._availableUnitList = new MBList<IFormationUnit>();
			this._orderTimer = new MissionTimer(1f);
			this._orderTimer.Set(MBRandom.RandomFloat * 1f);
			this._placementDetachmentTimer = new MissionTimer(5f);
			this._placementDetachmentTimer.Set(MBRandom.RandomFloat * 5f);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000396DF File Offset: 0x000378DF
		public void MakeEnemyOnShipExpire()
		{
			this._isEnemyOnShip.Expire();
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000396EC File Offset: 0x000378EC
		public void SetFormation(Formation formation)
		{
			this._ownerFormation = formation;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000396F8 File Offset: 0x000378F8
		public void OnShipSwappedBetweenTeams(MissionShip ship1, MissionShip ship2)
		{
			this._closestEnemyShip.Expire();
			this._isEnemyOnShip.Expire();
			MissionShip targetShip = this.TargetShip;
			TeamSideEnum? teamSideEnum;
			if (targetShip == null)
			{
				teamSideEnum = null;
			}
			else
			{
				Formation formation = targetShip.Formation;
				if (formation == null)
				{
					teamSideEnum = null;
				}
				else
				{
					Team team = formation.Team;
					teamSideEnum = ((team != null) ? new TeamSideEnum?(team.TeamSide) : null);
				}
			}
			TeamSideEnum? teamSideEnum2 = teamSideEnum;
			Formation formation2 = this._ownerShip.Formation;
			TeamSideEnum? teamSideEnum3;
			if (formation2 == null)
			{
				teamSideEnum3 = null;
			}
			else
			{
				Team team2 = formation2.Team;
				teamSideEnum3 = ((team2 != null) ? new TeamSideEnum?(team2.TeamSide) : null);
			}
			TeamSideEnum? teamSideEnum4 = teamSideEnum3;
			if (!(teamSideEnum2.GetValueOrDefault() == teamSideEnum4.GetValueOrDefault() & teamSideEnum2 != null == (teamSideEnum4 != null)))
			{
				this.TargetShip = null;
				if (!this.HasStaticOrder)
				{
					this._orderTimer.Reset();
					this.UpdateDynamicMovementOrder();
				}
			}
			if (this._ownerShip == ship1 || this._ownerShip == ship2)
			{
				RangedSiegeWeapon shipSiegeWeapon = this._ownerShip.ShipSiegeWeapon;
				if (shipSiegeWeapon == null)
				{
					return;
				}
				shipSiegeWeapon.OnShipSwappedBetweenTeams((this._ownerShip == ship1) ? ship1.Formation.Team.Side : ship2.Formation.Team.Side);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00039834 File Offset: 0x00037A34
		public void FormationJoinShip(Formation formation)
		{
			if (formation != null && formation != this._ownerFormation)
			{
				this._ownerFormation = formation;
				this._ownerFormation.JoinDetachment(this._ownerShip.ClimbingMachineDetachment);
				foreach (ShipOarMachine shipOarMachine in this._ownerShip.LeftSideShipOarMachines)
				{
					ModuleExtensions.StartUsingMachine(this._ownerFormation, shipOarMachine, true);
				}
				foreach (ShipOarMachine shipOarMachine2 in this._ownerShip.RightSideShipOarMachines)
				{
					ModuleExtensions.StartUsingMachine(this._ownerFormation, shipOarMachine2, true);
				}
				if (this._ownerShip.ShipSiegeWeapon != null)
				{
					ModuleExtensions.StartUsingMachine(this._ownerFormation, this._ownerShip.ShipSiegeWeapon, true);
				}
				ModuleExtensions.StartUsingMachine(this._ownerFormation, this._ownerShip.ShipControllerMachine, true);
				this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.ShipAttachmentMachines)
				{
					ModuleExtensions.StartUsingMachine(this._ownerFormation, shipAttachmentMachine, true);
					shipAttachmentMachine.SetIsDisabledForAI(true);
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
				{
					ModuleExtensions.StartUsingMachine(this._ownerFormation, shipAttachmentPointMachine, true);
					shipAttachmentPointMachine.SetIsDisabledForAI(true);
				}
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00039A10 File Offset: 0x00037C10
		public void StopUsingMachines(bool includeAttachmentMachines)
		{
			if (this._ownerFormation != null)
			{
				if (this._ownerShip.FireHitPoints > 0f)
				{
					this._ownerFormation.LeaveDetachment(this._ownerShip.ClimbingMachineDetachment);
					foreach (ShipOarMachine shipOarMachine in this._ownerShip.LeftSideShipOarMachines)
					{
						if (!shipOarMachine.IsDisabled)
						{
							ModuleExtensions.StopUsingMachine(this._ownerFormation, shipOarMachine, true);
						}
					}
					foreach (ShipOarMachine shipOarMachine2 in this._ownerShip.RightSideShipOarMachines)
					{
						if (!shipOarMachine2.IsDisabled)
						{
							ModuleExtensions.StopUsingMachine(this._ownerFormation, shipOarMachine2, true);
						}
					}
					if (this._ownerShip.ShipSiegeWeapon != null && !this._ownerShip.ShipSiegeWeapon.IsDisabled && !Extensions.IsEmpty<Formation>(this._ownerShip.ShipSiegeWeapon.UserFormations))
					{
						ModuleExtensions.StopUsingMachine(this._ownerFormation, this._ownerShip.ShipSiegeWeapon, true);
					}
					if (!this._ownerShip.ShipControllerMachine.IsDisabled)
					{
						ModuleExtensions.StopUsingMachine(this._ownerFormation, this._ownerShip.ShipControllerMachine, true);
					}
					if (includeAttachmentMachines)
					{
						foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.ShipAttachmentMachines)
						{
							if (!shipAttachmentMachine.IsDisabled)
							{
								ModuleExtensions.StopUsingMachine(this._ownerFormation, shipAttachmentMachine, true);
								shipAttachmentMachine.SetIsDisabledForAI(true);
							}
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (!shipAttachmentPointMachine.IsDisabled)
						{
							ModuleExtensions.StopUsingMachine(this._ownerFormation, shipAttachmentPointMachine, true);
							shipAttachmentPointMachine.SetIsDisabledForAI(true);
						}
					}
					if (this._ownerFormation.Detachments.Contains(this._ownerShip.ShipPlacementDetachment))
					{
						this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
						return;
					}
				}
				else if (includeAttachmentMachines)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.ShipAttachmentMachines)
					{
						if (!shipAttachmentMachine2.IsDisabled)
						{
							ModuleExtensions.StopUsingMachine(this._ownerFormation, shipAttachmentMachine2, true);
							shipAttachmentMachine2.SetIsDisabledForAI(true);
						}
					}
				}
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00039CD4 File Offset: 0x00037ED4
		public void FormationLeaveShip()
		{
			if (this._ownerFormation != null)
			{
				this.StopUsingMachines(true);
				this._ownerFormation = null;
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00039CEC File Offset: 0x00037EEC
		public bool IsOarsmenLevelLocked()
		{
			return this._oarLevelOverridden;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00039CF4 File Offset: 0x00037EF4
		public void SetOrderOarsmenLevel(int newOarsmenLevel)
		{
			this._originalOarsmenLevel = newOarsmenLevel;
			if (!this._oarLevelOverridden)
			{
				this.SetOarsmenLevel(this._originalOarsmenLevel);
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00039D14 File Offset: 0x00037F14
		private void SetOarsmenLevel(int newOarsmenLevel)
		{
			if (this.OarsmenLevel != newOarsmenLevel)
			{
				bool flag = newOarsmenLevel > this.OarsmenLevel;
				if (flag)
				{
					this.TickDetachmentsNeeded = true;
				}
				int num = 1;
				if (newOarsmenLevel == 1)
				{
					num = ((MathF.Abs(newOarsmenLevel - this.OarsmenLevel) > 1) ? 1 : 2);
				}
				int num2 = 0;
				int num3 = int.MaxValue;
				if (flag && this.OarsmenLevel == 1)
				{
					num3 = (this._ownerFormation.Arrangement.UnitCount + this._ownerShip.ShipPlacementDetachment.CountOfAgents) / 2;
				}
				int num4 = (num == 1) ? 0 : ((this.OarsmenLevel + newOarsmenLevel > 1) ? 1 : 0);
				while (num4 < this._ownerShip.LeftSideShipOarMachines.Count && num4 < this._ownerShip.RightSideShipOarMachines.Count)
				{
					if (flag)
					{
						this._ownerShip.LeftSideShipOarMachines[num4].SetIsDisabledForAI(false);
						this._ownerShip.RightSideShipOarMachines[num4].SetIsDisabledForAI(false);
						if (newOarsmenLevel == 1)
						{
							num2 += 2;
							if (num2 >= num3)
							{
								break;
							}
						}
					}
					else
					{
						Agent pilotAgent;
						if (newOarsmenLevel == 1)
						{
							if (num4 < this._ownerShip.LeftSideShipOarMachines.Count - 1 && !this._ownerShip.LeftSideShipOarMachines[num4].PilotStandingPoint.HasUser && !this._ownerShip.LeftSideShipOarMachines[num4].PilotStandingPoint.HasAIMovingTo)
							{
								this._ownerShip.LeftSideShipOarMachines[num4 + 1].SetIsDisabledForAI(true);
								pilotAgent = this._ownerShip.LeftSideShipOarMachines[num4 + 1].PilotAgent;
								if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
								{
									pilotAgent.StopUsingGameObject(true, 1);
								}
							}
							if (num4 < this._ownerShip.RightSideShipOarMachines.Count - 1 && !this._ownerShip.RightSideShipOarMachines[num4].PilotStandingPoint.HasUser && !this._ownerShip.RightSideShipOarMachines[num4].PilotStandingPoint.HasAIMovingTo)
							{
								this._ownerShip.RightSideShipOarMachines[num4 + 1].SetIsDisabledForAI(true);
								pilotAgent = this._ownerShip.RightSideShipOarMachines[num4 + 1].PilotAgent;
								if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
								{
									pilotAgent.StopUsingGameObject(true, 1);
								}
							}
						}
						this._ownerShip.LeftSideShipOarMachines[num4].SetIsDisabledForAI(true);
						pilotAgent = this._ownerShip.LeftSideShipOarMachines[num4].PilotAgent;
						if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent.StopUsingGameObject(true, 1);
						}
						this._ownerShip.RightSideShipOarMachines[num4].SetIsDisabledForAI(true);
						pilotAgent = this._ownerShip.RightSideShipOarMachines[num4].PilotAgent;
						if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent.StopUsingGameObject(true, 1);
						}
					}
					num4 += num;
				}
				this.OarsmenLevel = newOarsmenLevel;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0003A018 File Offset: 0x00038218
		public bool GetIsCuttingLoose()
		{
			return this._cutLooseOrderActive && this._ownerShip.GetIsAnyBridgeActive();
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0003A02F File Offset: 0x0003822F
		public void ToggleCutLoose()
		{
			this.SetCutLoose(!this._cutLooseOrderActive);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0003A040 File Offset: 0x00038240
		public void SetCutLoose(bool enable)
		{
			if (this._cutLooseOrderActive != enable)
			{
				if (enable)
				{
					this.SetBoardingTargetShip(null);
					foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.ShipAttachmentMachines)
					{
						if (!shipAttachmentMachine.IsShipAttachmentMachineBridged())
						{
							if (shipAttachmentMachine.PilotAgent != null)
							{
								shipAttachmentMachine.PilotAgent.StopUsingGameObjectMT(true, 3);
							}
							else if (shipAttachmentMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, 3);
							}
						}
					}
					this.TickDetachmentsNeeded = true;
				}
				this._cutLooseOrderActive = enable;
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.ShipAttachmentMachines)
				{
					if (this._cutLooseOrderActive)
					{
						if (!shipAttachmentMachine2.IsShipAttachmentMachineBridged())
						{
							if (shipAttachmentMachine2.PilotAgent != null)
							{
								shipAttachmentMachine2.PilotAgent.StopUsingGameObjectMT(true, 3);
							}
							else
							{
								Agent movingAgent = shipAttachmentMachine2.PilotStandingPoint.MovingAgent;
								if (movingAgent != null)
								{
									movingAgent.StopUsingGameObjectMT(true, 3);
								}
							}
						}
						shipAttachmentMachine2.SetIsDisabledForAI(false);
					}
					shipAttachmentMachine2.SetIsDisabledForAI(!enable);
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
				{
					shipAttachmentPointMachine.SetIsDisabledForAI(!enable);
				}
				this._navalShipsLogic.OnCutLooseOrder(this._ownerShip);
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0003A1E0 File Offset: 0x000383E0
		public bool GetIsAttemptingBoarding()
		{
			return this._boardingTargetShip != null && !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, true, false, false);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0003A204 File Offset: 0x00038404
		public void SetBoardingTargetShip(MissionShip missionShip)
		{
			if (this._boardingTargetShip != missionShip && this.IsBoardingAvailable)
			{
				if (missionShip != null)
				{
					this._cutLooseOrderActive = false;
					foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.ShipAttachmentMachines)
					{
						if (shipAttachmentMachine.IsShipAttachmentMachineBridged() || !shipAttachmentMachine.CalculateCanConnectToTargetShip(missionShip))
						{
							if (shipAttachmentMachine.PilotAgent != null)
							{
								shipAttachmentMachine.PilotAgent.StopUsingGameObjectMT(true, 3);
							}
							else if (shipAttachmentMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, 3);
							}
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged())
						{
							if (shipAttachmentPointMachine.PilotAgent != null)
							{
								shipAttachmentPointMachine.PilotAgent.StopUsingGameObjectMT(true, 3);
							}
							else if (shipAttachmentPointMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentPointMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, 3);
							}
						}
					}
					this.TickDetachmentsNeeded = true;
					this._navalShipsLogic.OnBoardingOrder(this._ownerShip, missionShip);
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.ShipAttachmentMachines)
				{
					if (missionShip != null)
					{
						shipAttachmentMachine2.SetPreferredTargetShip(missionShip);
						shipAttachmentMachine2.SetIsDisabledForAI(false);
					}
					else
					{
						shipAttachmentMachine2.SetPreferredTargetShip(null);
						shipAttachmentMachine2.SetIsDisabledForAI(true);
					}
				}
				this._boardingTargetShip = missionShip;
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0003A3C4 File Offset: 0x000385C4
		public void SetShipStopOrder()
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Stop;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetStopShipAux();
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0003A3E5 File Offset: 0x000385E5
		public void SetShipMovementOrder(in Vec2 targetPosition)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Move;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetTargetPosition(targetPosition);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0003A408 File Offset: 0x00038608
		public void SetShipRetreatOrder()
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Retreat;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			Vec2 asVec = Mission.Current.GetClosestFleePositionForFormation(this._ownerFormation).AsVec2;
			this.SetTargetPosition(asVec);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0003A450 File Offset: 0x00038650
		public void Tick()
		{
			if (this.HasAIController && this._ownerShip.AIController.HasTarget && !this._ownerShip.AnyActiveFormationTroopOnShip)
			{
				this._ownerShip.AIController.ClearTarget();
			}
			if (this._ownerFormation != null)
			{
				if (Mission.Current.IsDeploymentFinished)
				{
					if (this._ownerShip.GetIsConnected())
					{
						switch (this.MovementOrderEnum)
						{
						case ShipOrder.ShipMovementOrderEnum.Move:
						case ShipOrder.ShipMovementOrderEnum.Retreat:
						case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
						case ShipOrder.ShipMovementOrderEnum.Skirmish:
							if (this._boardingTargetShip == null || !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, false, false, true))
							{
								this.SetCutLoose(true);
							}
							break;
						case ShipOrder.ShipMovementOrderEnum.Engage:
							if ((!this._autoSelectTargetShip && (this.TargetShip == null || !this._ownerShip.SearchShipConnection(this.TargetShip, true, false, false, true)) && (this._boardingTargetShip == null || !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, false, false, true))) || (this._autoSelectTargetShip && !this._ownerShip.SearchShipConnection(null, true, true, true, true)))
							{
								this.SetCutLoose(true);
							}
							break;
						}
					}
					else if (!this.HasStaticOrder && this._orderTimer.Check(true))
					{
						this.UpdateDynamicMovementOrder();
					}
				}
				this.CheckAndChangeIndependenceState();
				if (this.HasAIController)
				{
					this.DecideOarsmenLevel();
				}
				this.TickClimbingMachines();
				if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					Vec2 localDir;
					if (this._ownerShip.GetIsConnectedToEnemyWithSide(out localDir))
					{
						this._ownerShip.ShipPlacementDetachment.SetBoarding(true, localDir);
					}
					else
					{
						this._ownerShip.ShipPlacementDetachment.SetBoarding(false, localDir);
						this._ownerShip.ShipPlacementDetachment.SetUnderMissileFire(this._ownerFormation.QuerySystem.IsUnderRangedAttack);
					}
					if (this._ownerShip.ShipPlacementDetachment.IsTickRequired)
					{
						this._ownerShip.ShipPlacementDetachment.Tick();
					}
				}
				if (!this._ownerShip.IsSinking && (this.TickDetachmentsNeeded || this._detachmentTickTimer.Check(Mission.Current.CurrentTime)))
				{
					this.ManageShipDetachments();
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
				}
				if ((!this._ownerFormation.IsAIControlled || !this._ownerFormation.IsAIOwned) && this._ownerFormation.IsPlayerTroopInFormation)
				{
					MovementOrder.MovementOrderEnum orderEnum = this._ownerFormation.GetReadonlyMovementOrderReference().OrderEnum;
					if (orderEnum != 2)
					{
						if (orderEnum != 4)
						{
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
								return;
							}
							if (this._isChargeOrderOverridden && this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								this.SetChargeOrder(true);
								this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								this._isChargeOrderOverridden = false;
							}
						}
						else if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
							return;
						}
					}
					else if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
					{
						if (this._ownerShip.SearchShipConnection(null, true, true, true, true))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
							return;
						}
					}
					else if (!this._ownerShip.SearchShipConnection(null, true, true, true, true))
					{
						this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
						this._ownerShip.SetPositioningOrdersToRallyPoint(true, false);
						this._isChargeOrderOverridden = true;
						return;
					}
				}
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0003A7F4 File Offset: 0x000389F4
		public void SetShipSkirmishOrder(bool autoTargetClosest = true)
		{
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Skirmish;
				this._autoSelectTargetShip = autoTargetClosest;
				this._orderTimer.Reset();
				this.UpdateSkirmishOrder(closestEnemyShip);
				return;
			}
			this.SetShipStopOrder();
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0003A834 File Offset: 0x00038A34
		public void SetShipFollowOrder(MissionShip shipToFollow, float offsetDistance)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.StaticOrderCount;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			Vec2 vec;
			vec..ctor(offsetDistance, -15f);
			this.UpdateFollowOrder(shipToFollow, vec);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0003A870 File Offset: 0x00038A70
		public void SetShipMovementOrder(Vec2 targetPosition, in Vec2 targetDirection)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Move;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetTargetState(targetPosition, targetDirection);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0003A894 File Offset: 0x00038A94
		public void SetShipEngageOrder(bool autoTargetClosest = true)
		{
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Engage;
				this._autoSelectTargetShip = autoTargetClosest;
				this._orderTimer.Reset();
				this.UpdateEngageOrder(closestEnemyShip);
				return;
			}
			this.SetShipStopOrder();
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0003A8D2 File Offset: 0x00038AD2
		public void SetShipEngageOrder(MissionShip shipToEngage)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Engage;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.UpdateEngageOrder(shipToEngage);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0003A8F4 File Offset: 0x00038AF4
		public void SetShipSkirmishOrder(MissionShip shipToSkirmish)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Skirmish;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.UpdateSkirmishOrder(shipToSkirmish);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0003A918 File Offset: 0x00038B18
		private void ProjectOrderPositionToBoundaries(ref Vec2 orderPosition)
		{
			Mission mission = Mission.Current;
			bool flag = false;
			NavalMissionDeploymentPlanningLogic navalMissionDeploymentPlanningLogic = null;
			if (mission.IsDeploymentFinished)
			{
				flag = true;
			}
			else if (this._ownerShip.Team != null && mission.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(ref navalMissionDeploymentPlanningLogic))
			{
				if (!navalMissionDeploymentPlanningLogic.IsPositionInsideDeploymentBoundaries(this._ownerShip.Team, ref orderPosition))
				{
					Vec2 closestDeploymentBoundaryPosition = navalMissionDeploymentPlanningLogic.GetClosestDeploymentBoundaryPosition(this._ownerShip.Team, ref orderPosition);
					orderPosition = closestDeploymentBoundaryPosition;
				}
			}
			else
			{
				flag = true;
			}
			if (flag && !Mission.Current.IsPositionInsideBoundaries(orderPosition))
			{
				Vec2 closestBoundaryPosition = Mission.Current.GetClosestBoundaryPosition(orderPosition);
				orderPosition = closestBoundaryPosition;
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0003A9B4 File Offset: 0x00038BB4
		private Agent GetNextAgent(ref int currentIndex)
		{
			while (currentIndex >= 0)
			{
				List<IFormationUnit> availableUnitList = this._availableUnitList;
				int num = currentIndex;
				currentIndex = num - 1;
				Agent agent;
				if ((agent = (availableUnitList[num] as Agent)) != null && agent.IsAIControlled && agent.IsDetachableFromFormation && agent.CanBeAssignedForScriptedMovement())
				{
					return agent;
				}
			}
			return null;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0003AA00 File Offset: 0x00038C00
		private void UpdateStaticMovementOrder()
		{
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Stop)
			{
				this.SetShipStopOrder();
				return;
			}
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Move)
			{
				this.SetShipMovementOrder(this._orderGlobalPosition, this._orderGlobalDirection);
				return;
			}
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Retreat)
			{
				this.SetShipRetreatOrder();
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0003AA3C File Offset: 0x00038C3C
		public void TickClimbingMachines()
		{
			this._ownerShip.ClimbingMachineDetachment.TickClimbingMachines();
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0003AA50 File Offset: 0x00038C50
		private void UpdateDynamicMovementOrder()
		{
			switch (this.MovementOrderEnum)
			{
			case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateFollowOrder(this.TargetShip, this._offsetPosition);
				return;
			case ShipOrder.ShipMovementOrderEnum.Engage:
				if (this._autoSelectTargetShip)
				{
					this.TrySelectBetterTargetShip(4f);
				}
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateEngageOrder(this.TargetShip);
				return;
			case ShipOrder.ShipMovementOrderEnum.Skirmish:
				if (this._autoSelectTargetShip)
				{
					this.TrySelectBetterTargetShip(4f);
				}
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateSkirmishOrder(this.TargetShip);
				return;
			default:
				return;
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0003AAF8 File Offset: 0x00038CF8
		private void TrySelectBetterTargetShip(float decisionDistance = 4f)
		{
			if (this.TargetShip == null)
			{
				this.TargetShip = this.ClosestEnemyShip;
				return;
			}
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
				Vec2 asVec = globalFrame.origin.AsVec2;
				globalFrame = this.TargetShip.GlobalFrame;
				float num = asVec.Distance(globalFrame.origin.AsVec2);
				globalFrame = closestEnemyShip.GlobalFrame;
				if (asVec.Distance(globalFrame.origin.AsVec2) + decisionDistance < num)
				{
					this.TargetShip = closestEnemyShip;
				}
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0003AB84 File Offset: 0x00038D84
		private void DecideOarsmenLevel()
		{
			ShipOrder.ShipMovementOrderEnum movementOrderEnum = this.MovementOrderEnum;
			if (movementOrderEnum != ShipOrder.ShipMovementOrderEnum.Stop)
			{
				if (movementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage)
				{
					this.SetOrderOarsmenLevel(2);
					return;
				}
				if (movementOrderEnum != ShipOrder.ShipMovementOrderEnum.Skirmish)
				{
					return;
				}
				if (this.TargetShip != null)
				{
					if (this._originalOarsmenLevel != 0)
					{
						float num = this.TargetShip.GameEntity.GlobalPosition.DistanceSquared(this._ownerShip.GameEntity.GlobalPosition);
						float num2 = 4356f;
						float num3 = 3240f;
						if (num <= num2 && num >= num3)
						{
							this.SetOrderOarsmenLevel(0);
							return;
						}
					}
					else
					{
						float num4 = this.TargetShip.GameEntity.GlobalPosition.DistanceSquared(this._ownerShip.GameEntity.GlobalPosition);
						float num5 = 5184f;
						float num6 = 2304f;
						if (num4 > num5 || num4 < num6)
						{
							this.SetOrderOarsmenLevel(2);
							return;
						}
					}
				}
			}
			else
			{
				this.SetOrderOarsmenLevel(2);
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0003AC6C File Offset: 0x00038E6C
		private void UpdateFollowOrder(MissionShip shipToFollow, in Vec2 offsetPosition)
		{
			this.SetTargetShip(shipToFollow, offsetPosition, 0f);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0003AC7C File Offset: 0x00038E7C
		private void UpdateSkirmishOrder(MissionShip shipToSkirmish)
		{
			MatrixFrame globalFrame = shipToSkirmish.GlobalFrame;
			Vec3 globalPosition = this._ownerShip.GameEntity.GlobalPosition;
			Vec2 vec = globalFrame.TransformToLocal(ref globalPosition).AsVec2;
			vec = vec.Normalized() * 60f;
			this.SetTargetShip(shipToSkirmish, vec, 0f);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0003ACD8 File Offset: 0x00038ED8
		private void UpdateEngageOrder(MissionShip shipToEngage)
		{
			MatrixFrame globalFrame = shipToEngage.GlobalFrame;
			Vec2 vec;
			vec..ctor(((this._ownerShip.GlobalFrame.origin - globalFrame.origin).AsVec2.DotProduct(globalFrame.rotation.f.AsVec2.RightVec()) > 0f) ? 12f : -12f, 0f);
			float directionOffset = 0f;
			this.SetTargetShip(shipToEngage, vec, directionOffset);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0003AD68 File Offset: 0x00038F68
		private void SetStopShipAux()
		{
			Vec2 asVec = this._ownerShip.GlobalFrame.origin.AsVec2;
			this.SetTargetPosition(asVec);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0003AD98 File Offset: 0x00038F98
		private void SetTargetPosition(in Vec2 targetPosition)
		{
			this.TargetShip = null;
			this._offsetPosition = Vec2.Zero;
			this._offsetDirection = 0f;
			Vec2 orderGlobalDirection = this._ownerShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			this._orderGlobalPosition = targetPosition;
			this._orderGlobalDirection = orderGlobalDirection;
			if (!this._lastCheckedOrderPosition.IsValid || this._orderGlobalPosition.DistanceSquared(this._lastCheckedOrderPosition) >= 4f)
			{
				this.ProjectOrderPositionToBoundaries(ref this._orderGlobalPosition);
				this._lastCheckedOrderPosition = this._orderGlobalPosition;
			}
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				this.TryTeleportShipAux(this._orderGlobalPosition, this._orderGlobalDirection);
			}
			if (this.HasAIController && this._ownerShip.AnyActiveFormationTroopOnShip)
			{
				AIShipController aicontroller = this._ownerShip.AIController;
				NavalState navalState = new NavalState(ref this._orderGlobalPosition, ref this._orderGlobalDirection, 0f);
				aicontroller.SetTargetState(navalState, true);
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0003AE98 File Offset: 0x00039098
		private void SetTargetState(in Vec2 targetPosition, in Vec2 targetDirection)
		{
			this.TargetShip = null;
			this._offsetPosition = Vec2.Zero;
			this._offsetDirection = 0f;
			this._orderGlobalPosition = targetPosition;
			this._orderGlobalDirection = targetDirection;
			if (!this._lastCheckedOrderPosition.IsValid || this._orderGlobalPosition.DistanceSquared(this._lastCheckedOrderPosition) >= 4f)
			{
				this.ProjectOrderPositionToBoundaries(ref this._orderGlobalPosition);
				this._lastCheckedOrderPosition = this._orderGlobalPosition;
			}
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				this.TryTeleportShipAux(this._orderGlobalPosition, this._orderGlobalDirection);
			}
			if (this.HasAIController && this._ownerShip.AnyActiveFormationTroopOnShip)
			{
				this._ownerShip.AIController.SetTargetState(this._orderGlobalPosition, this._orderGlobalDirection, false);
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0003AF68 File Offset: 0x00039168
		private void SetTargetShip(MissionShip targetShip, in Vec2 positionOffset, float directionOffset = 0f)
		{
			this.TargetShip = targetShip;
			this._offsetPosition = positionOffset;
			directionOffset = MBMath.WrapAngle(directionOffset);
			this._offsetDirection = directionOffset;
			MatrixFrame globalFrame = this.TargetShip.GlobalFrame;
			Vec2 vec = globalFrame.rotation.s.AsVec2.Normalized();
			Vec2 vec2 = globalFrame.rotation.f.AsVec2.Normalized();
			this._orderGlobalPosition = globalFrame.origin.AsVec2 + this._offsetPosition.X * vec + this._offsetPosition.Y * vec2;
			this._orderGlobalDirection = globalFrame.rotation.f.AsVec2.Normalized();
			this._orderGlobalDirection.RotateCCW(this._offsetDirection);
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				Vec2 orderGlobalPosition = this._orderGlobalPosition;
				Vec2 vec3 = Mission.Current.IsDeploymentFinished ? this._orderGlobalDirection : (this._orderGlobalPosition - this._ownerShip.GlobalFrame.origin.AsVec2).Normalized();
				if (!Mission.Current.IsDeploymentFinished)
				{
					this.ProjectOrderPositionToBoundaries(ref orderGlobalPosition);
				}
				this.TryTeleportShipAux(orderGlobalPosition, vec3);
			}
			if (this.HasAIController && this._ownerShip.AnyActiveFormationTroopOnShip)
			{
				AIShipController aicontroller = this._ownerShip.AIController;
				MissionShip targetShip2 = this.TargetShip;
				NavalVec navalVec = new NavalVec(ref this._offsetPosition, this._offsetDirection, 0f);
				aicontroller.SetTargetShipWithOffset(targetShip2, navalVec, false, false);
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0003B108 File Offset: 0x00039308
		public void ManageShipDetachments()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
			{
				if (this._boardingTargetShip != null && MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) && shipAttachmentMachine.GetBestEnemyAttachment(false, true) == null)
				{
					if (shipAttachmentMachine.PilotAgent != null && shipAttachmentMachine.PilotAgent.IsAIControlled)
					{
						shipAttachmentMachine.PilotAgent.StopUsingGameObject(true, 3);
					}
					else if (shipAttachmentMachine.PilotStandingPoint.MovingAgent != null)
					{
						shipAttachmentMachine.PilotStandingPoint.MovingAgent.StopUsingGameObject(true, 3);
					}
				}
			}
			Agent captain = this._ownerFormation.Captain;
			ShipControllerMachine shipControllerMachine = this._ownerShip.ShipControllerMachine;
			if ((shipControllerMachine.PilotAgent == null || shipControllerMachine.PilotAgent.IsAIControlled || this._navalShipsLogic.IsDeploymentMode) && captain != null && captain.IsAIControlled && (this._navalShipsLogic.IsDeploymentMode || (captain.MovementMode == 1 && (!captain.IsDetachedFromFormation || !(captain.Detachment is ClimbingMachineDetachment)))))
			{
				if (captain.IsDetachedFromFormation && captain.CurrentlyUsedGameObject != shipControllerMachine.PilotStandingPoint && captain.HumanAIComponent.GetCurrentlyMovingGameObject() != shipControllerMachine.PilotStandingPoint)
				{
					if (captain.IsUsingGameObject)
					{
						captain.StopUsingGameObject(true, 3);
					}
					else
					{
						captain.TryAttachToFormation();
					}
				}
				if (shipControllerMachine.PilotAgent != null && shipControllerMachine.PilotAgent != captain)
				{
					shipControllerMachine.PilotAgent.StopUsingGameObject(true, 3);
				}
				if (captain.Detachment == null && !shipControllerMachine.IsDisabledForAI)
				{
					shipControllerMachine.AddAgentAtSlotIndex(captain, shipControllerMachine.PilotStandingPointSlotIndex);
				}
			}
			if (this._ownerFormation.CountOfDetachableNonPlayerUnits > 0)
			{
				this._ownerFormation.Arrangement.GetAllUnits(ref this._availableUnitList);
				int i = this._availableUnitList.Count - 1;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (this._boardingTargetShip != null)
				{
					while (i >= 0)
					{
						if (num >= this._ownerShip.AttachmentMachines.Count)
						{
							break;
						}
						ShipAttachmentMachine shipAttachmentMachine2 = this._ownerShip.AttachmentMachines[num++];
						if (shipAttachmentMachine2.PilotAgent == null && !shipAttachmentMachine2.PilotStandingPoint.HasAIMovingTo && shipAttachmentMachine2.CurrentAttachment == null && !shipAttachmentMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine2.CalculateCanConnectToTargetShip(this._boardingTargetShip) && (!MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || shipAttachmentMachine2.GetBestEnemyAttachment(false, true) != null))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentMachine2.AddAgentAtSlotIndex(nextAgent, shipAttachmentMachine2.PilotStandingPointSlotIndex);
						}
					}
				}
				else if (this._cutLooseOrderActive)
				{
					while (i >= 0)
					{
						if (num >= this._ownerShip.AttachmentMachines.Count)
						{
							break;
						}
						ShipAttachmentMachine shipAttachmentMachine3 = this._ownerShip.AttachmentMachines[num++];
						if (shipAttachmentMachine3.IsShipAttachmentMachineBridged() && !shipAttachmentMachine3.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine3.PilotAgent == null && !shipAttachmentMachine3.PilotStandingPoint.HasAIMovingTo)
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentMachine3.AddAgentAtSlotIndex(nextAgent, shipAttachmentMachine3.PilotStandingPointSlotIndex);
						}
					}
					while (i >= 0 && num2 < this._ownerShip.AttachmentPointMachines.Count)
					{
						ShipAttachmentPointMachine shipAttachmentPointMachine = this._ownerShip.AttachmentPointMachines[num2++];
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged() && !shipAttachmentPointMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentPointMachine.PilotAgent == null && !shipAttachmentPointMachine.PilotStandingPoint.HasAIMovingTo)
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentPointMachine.AddAgentAtSlotIndex(nextAgent, shipAttachmentPointMachine.PilotStandingPointSlotIndex);
						}
					}
				}
				if (this._ownerShip.ShipSiegeWeapon != null)
				{
					RangedSiegeWeapon shipSiegeWeapon = this._ownerShip.ShipSiegeWeapon;
					if (shipSiegeWeapon.PilotAgent == null && !shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo && !shipSiegeWeapon.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
					{
						Agent nextAgent = this.GetNextAgent(ref i);
						if (nextAgent != null)
						{
							shipSiegeWeapon.AddAgentAtSlotIndex(nextAgent, shipSiegeWeapon.PilotStandingPointSlotIndex);
						}
					}
				}
				if (this._ownerShip.ShipControllerMachine.PilotAgent == null && !this._ownerShip.ShipControllerMachine.PilotStandingPoint.HasAIMovingTo && !this._ownerShip.ShipControllerMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && (!this._ownerShip.IsPlayerShip || Mission.Current.MainAgent == null))
				{
					Agent nextAgent = this.GetNextAgent(ref i);
					if (nextAgent != null)
					{
						this._ownerShip.ShipControllerMachine.AddAgentAtSlotIndex(nextAgent, this._ownerShip.ShipControllerMachine.PilotStandingPointSlotIndex);
					}
				}
				while (i >= 0 && (num3 < this._ownerShip.LeftSideShipOarMachines.Count || num3 < this._ownerShip.RightSideShipOarMachines.Count))
				{
					if (num3 < this._ownerShip.LeftSideShipOarMachines.Count)
					{
						ShipOarMachine shipOarMachine = this._ownerShip.LeftSideShipOarMachines[num3];
						if (shipOarMachine.PilotAgent == null && !shipOarMachine.PilotStandingPoint.HasAIMovingTo && !shipOarMachine.PilotStandingPoint.IsDeactivated && !shipOarMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipOarMachine.AddAgentAtSlotIndex(nextAgent, shipOarMachine.PilotStandingPointSlotIndex);
						}
					}
					if (num3 < this._ownerShip.RightSideShipOarMachines.Count)
					{
						ShipOarMachine shipOarMachine2 = this._ownerShip.RightSideShipOarMachines[num3];
						if (shipOarMachine2.PilotAgent == null && !shipOarMachine2.PilotStandingPoint.HasAIMovingTo && !shipOarMachine2.PilotStandingPoint.IsDeactivated && !shipOarMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipOarMachine2.AddAgentAtSlotIndex(nextAgent, shipOarMachine2.PilotStandingPointSlotIndex);
						}
					}
					num3++;
				}
				if (this._ownerShip.ShipPlacementDetachment != null && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					while (i >= 0)
					{
						if (!this._ownerShip.ShipPlacementDetachment.HasAvailableSlots)
						{
							return;
						}
						Agent nextAgent = this.GetNextAgent(ref i);
						if (nextAgent == null)
						{
							break;
						}
						this._ownerShip.ShipPlacementDetachment.AddAgent(nextAgent);
					}
				}
			}
			else
			{
				ShipOrder.ShipDetachmentPriority shipDetachmentPriority = ShipOrder.ShipDetachmentPriority.ConnectionMachine;
				IDetachment detachment = null;
				bool flag = false;
				if (this._cutLooseOrderActive)
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine2.IsShipAttachmentPointBridged() && !shipAttachmentPointMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentPointMachine2.PilotAgent == null && !shipAttachmentPointMachine2.PilotStandingPoint.HasAIMovingTo)
						{
							detachment = shipAttachmentPointMachine2;
							break;
						}
					}
					if (detachment != null)
					{
						goto IL_9E2;
					}
				}
				if (this._cutLooseOrderActive || this._boardingTargetShip != null)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine4 in this._ownerShip.AttachmentMachines)
					{
						if (((this._cutLooseOrderActive && shipAttachmentMachine4.IsShipAttachmentMachineBridged()) || (this._boardingTargetShip != null && shipAttachmentMachine4.CurrentAttachment == null && shipAttachmentMachine4.CalculateCanConnectToTargetShip(this._boardingTargetShip) && (!MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || shipAttachmentMachine4.GetBestEnemyAttachment(false, true) != null))) && !shipAttachmentMachine4.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine4.PilotAgent == null && !shipAttachmentMachine4.PilotStandingPoint.HasAIMovingTo)
						{
							detachment = shipAttachmentMachine4;
							break;
						}
					}
					if (detachment != null)
					{
						goto IL_9E2;
					}
				}
				shipDetachmentPriority--;
				if (this._ownerShip.ShipSiegeWeapon != null)
				{
					RangedSiegeWeapon shipSiegeWeapon2 = this._ownerShip.ShipSiegeWeapon;
					if (shipSiegeWeapon2.PilotAgent == null && !shipSiegeWeapon2.PilotStandingPoint.HasAIMovingTo && !shipSiegeWeapon2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
					{
						detachment = shipSiegeWeapon2;
						goto IL_9E2;
					}
				}
				if (detachment == null)
				{
					shipDetachmentPriority--;
					if (this._ownerShip.ShipControllerMachine.PilotAgent == null && !this._ownerShip.ShipControllerMachine.PilotStandingPoint.HasAIMovingTo && !this._ownerShip.ShipControllerMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && (!this._ownerShip.IsPlayerShip || Mission.Current.MainAgent == null))
					{
						detachment = this._ownerShip.ShipControllerMachine;
					}
					else
					{
						shipDetachmentPriority--;
						int num4 = 0;
						while (num4 < this._ownerShip.LeftSideShipOarMachines.Count || num4 < this._ownerShip.RightSideShipOarMachines.Count)
						{
							if (num4 < this._ownerShip.LeftSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine3 = this._ownerShip.LeftSideShipOarMachines[num4];
								if (shipOarMachine3.PilotAgent == null && !shipOarMachine3.PilotStandingPoint.HasAIMovingTo && !shipOarMachine3.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
								{
									detachment = shipOarMachine3;
									break;
								}
							}
							if (num4 < this._ownerShip.RightSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine4 = this._ownerShip.RightSideShipOarMachines[num4];
								if (shipOarMachine4.PilotAgent == null && !shipOarMachine4.PilotStandingPoint.HasAIMovingTo && !shipOarMachine4.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
								{
									detachment = shipOarMachine4;
									break;
								}
							}
							num4++;
						}
						if (detachment == null)
						{
							shipDetachmentPriority--;
						}
					}
				}
				IL_9E2:
				if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.PlacementDetachment)
				{
					UsableMachine usableMachine;
					int num5 = ((usableMachine = (detachment as UsableMachine)) != null) ? usableMachine.PilotStandingPointSlotIndex : 0;
					if (this._ownerShip.ShipPlacementDetachment.HasAgent)
					{
						Agent agent = this._ownerShip.ShipPlacementDetachment.PickLastAgent();
						detachment.AddAgentAtSlotIndex(agent, num5);
						return;
					}
					if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.Oar)
					{
						int num6 = 0;
						while (num6 < this._ownerShip.LeftSideShipOarMachines.Count || num6 < this._ownerShip.RightSideShipOarMachines.Count)
						{
							if (num6 < this._ownerShip.LeftSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine5 = this._ownerShip.LeftSideShipOarMachines[num6];
								if (shipOarMachine5.PilotAgent != null && shipOarMachine5.PilotAgent.IsAIControlled)
								{
									Agent pilotAgent = shipOarMachine5.PilotAgent;
									pilotAgent.StopUsingGameObject(true, 3);
									detachment.AddAgentAtSlotIndex(pilotAgent, num5);
									flag = true;
									break;
								}
							}
							if (num6 < this._ownerShip.RightSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine6 = this._ownerShip.RightSideShipOarMachines[num6];
								if (shipOarMachine6.PilotAgent != null && shipOarMachine6.PilotAgent.IsAIControlled)
								{
									Agent pilotAgent2 = shipOarMachine6.PilotAgent;
									pilotAgent2.StopUsingGameObject(true, 3);
									detachment.AddAgentAtSlotIndex(pilotAgent2, num5);
									flag = true;
									break;
								}
							}
							num6++;
						}
						if (flag)
						{
							return;
						}
						if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.ControllerMachine && this._ownerShip.ShipControllerMachine.PilotAgent != null && this._ownerShip.ShipControllerMachine.PilotAgent.IsAIControlled)
						{
							Agent pilotAgent3 = this._ownerShip.ShipControllerMachine.PilotAgent;
							pilotAgent3.StopUsingGameObject(true, 3);
							detachment.AddAgentAtSlotIndex(pilotAgent3, num5);
							return;
						}
						if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.SiegeWeapon)
						{
							RangedSiegeWeapon shipSiegeWeapon3 = this._ownerShip.ShipSiegeWeapon;
							if (((shipSiegeWeapon3 != null) ? shipSiegeWeapon3.PilotAgent : null) != null && shipSiegeWeapon3.PilotAgent.IsAIControlled)
							{
								Agent pilotAgent4 = shipSiegeWeapon3.PilotAgent;
								pilotAgent4.StopUsingGameObject(true, 3);
								detachment.AddAgentAtSlotIndex(pilotAgent4, num5);
								return;
							}
						}
					}
					this.TickDetachmentsNeeded = false;
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
					return;
				}
				else
				{
					this.TickDetachmentsNeeded = false;
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
				}
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0003BD5C File Offset: 0x00039F5C
		private void TryTeleportShipAux(in Vec2 position, in Vec2 direction)
		{
			MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
			Vec2 vec = position;
			if (vec.DistanceSquared(globalFrame.origin.AsVec2) < 0.01f)
			{
				vec = direction;
				if (vec.AngleBetween(globalFrame.rotation.f.AsVec2.Normalized()) < 0.1f)
				{
					return;
				}
			}
			Vec2 vec2 = position;
			vec = direction;
			Vec2 vec3 = vec.IsValid ? direction : this._ownerShip.GameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized();
			Vec3 origin = vec2.ToVec3(0f);
			Vec3 f = vec3.ToVec3(0f).NormalizedCopy();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.f = f;
			identity.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			identity.origin = origin;
			bool anchorShip = this._ownerShip.Physics != null && this._ownerShip.Physics.IsAnchored;
			this._navalShipsLogic.TeleportShip(this._ownerShip, identity, true, anchorShip, true);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0003BE9F File Offset: 0x0003A09F
		private void SetChargeOrder(bool applyToPlayerFormation)
		{
			if (applyToPlayerFormation || this._ownerFormation.PlayerOwner != Mission.Current.MainAgent || !this._ownerFormation.HasPlayerControlledTroop)
			{
				this._ownerFormation.SetMovementOrder(MovementOrder.MovementOrderCharge);
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0003BED8 File Offset: 0x0003A0D8
		public void JoinPlayerFormationToPlacementDetachment(bool isPlayersOrder)
		{
			if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
			{
				this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
			}
			if (isPlayersOrder)
			{
				this._isChargeOrderOverridden = false;
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0003BF14 File Offset: 0x0003A114
		private void CheckAndChangeIndependenceState()
		{
			MissionShip boardingTargetShip = this._boardingTargetShip;
			bool flag = boardingTargetShip != null && boardingTargetShip.AnyActiveFormationTroopOnShip && MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip);
			bool flag2 = flag || this._isEnemyOnShip.Value;
			if (!flag2)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
				{
					if (shipAttachmentMachine.IsShipAttachmentMachineBridged())
					{
						flag2 = true;
						flag = true;
						break;
					}
					if (!flag2 && ShipAttachmentMachine.DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(shipAttachmentMachine.CurrentAttachment))
					{
						flag2 = true;
					}
					if (shipAttachmentMachine.IsShipAttachmentMachineConnectedToEnemy())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged())
						{
							flag2 = true;
							flag = true;
							break;
						}
						if (!flag2 && ShipAttachmentMachine.DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(shipAttachmentPointMachine.CurrentAttachment))
						{
							flag2 = true;
						}
						if (shipAttachmentPointMachine.IsShipAttachmentPointConnectedToEnemy())
						{
							flag = true;
							break;
						}
					}
				}
			}
			switch (this._shipIndependenceState)
			{
			case ShipOrder.ShipIndependenceState.Independent:
				if (flag || this._isEnemyOnShip.Value)
				{
					if (flag2)
					{
						this._oarLevelOverridden = true;
						this._originalOarsmenLevel = this.OarsmenLevel;
						this.SetOarsmenLevel(0);
					}
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(true);
					Agent pilotAgent = this._ownerShip.ShipControllerMachine.PilotAgent;
					if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent.StopUsingGameObject(true, 1);
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Connected;
				}
				if (this._isEnemyOnShip.Value)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.ShipAttachmentMachines)
					{
						shipAttachmentMachine2.SetIsDisabledForAI(true);
						Agent pilotAgent2 = shipAttachmentMachine2.PilotAgent;
						if (pilotAgent2 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent2.StopUsingGameObject(true, 1);
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._ownerShip.AttachmentPointMachines)
					{
						shipAttachmentPointMachine2.SetIsDisabledForAI(true);
						Agent pilotAgent3 = shipAttachmentPointMachine2.PilotAgent;
						if (pilotAgent3 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent3.StopUsingGameObject(true, 1);
						}
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.EnemyOnShip;
				}
				break;
			case ShipOrder.ShipIndependenceState.Connected:
				if (this._isEnemyOnShip.Value)
				{
					Agent pilotAgent4;
					foreach (ShipAttachmentMachine shipAttachmentMachine3 in this._ownerShip.ShipAttachmentMachines)
					{
						shipAttachmentMachine3.SetIsDisabledForAI(true);
						pilotAgent4 = shipAttachmentMachine3.PilotAgent;
						if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent4.StopUsingGameObject(true, 1);
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine3 in this._ownerShip.AttachmentPointMachines)
					{
						shipAttachmentPointMachine3.SetIsDisabledForAI(true);
						pilotAgent4 = shipAttachmentPointMachine3.PilotAgent;
						if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent4.StopUsingGameObject(true, 1);
						}
					}
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(true);
					pilotAgent4 = this._ownerShip.ShipControllerMachine.PilotAgent;
					if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent4.StopUsingGameObject(true, 1);
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.EnemyOnShip;
					this.SetChargeOrder(false);
				}
				else if (!flag)
				{
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
					this.SetOarsmenLevel(this._originalOarsmenLevel);
					this._oarLevelOverridden = false;
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(false);
				}
				else if (!this._oarLevelOverridden && flag2)
				{
					this._oarLevelOverridden = true;
					this._originalOarsmenLevel = this.OarsmenLevel;
					this.SetOarsmenLevel(0);
				}
				break;
			case ShipOrder.ShipIndependenceState.EnemyOnShip:
				if (!this._isEnemyOnShip.Value)
				{
					if (this._cutLooseOrderActive)
					{
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine4 in this._ownerShip.AttachmentPointMachines)
						{
							shipAttachmentPointMachine4.SetIsDisabledForAI(false);
						}
					}
					if (this._cutLooseOrderActive || this._boardingTargetShip != null)
					{
						foreach (ShipAttachmentMachine shipAttachmentMachine4 in this._ownerShip.ShipAttachmentMachines)
						{
							shipAttachmentMachine4.SetIsDisabledForAI(false);
						}
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Connected;
					if (!flag)
					{
						this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
						this.SetOarsmenLevel(this._originalOarsmenLevel);
						this._oarLevelOverridden = false;
						this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(false);
					}
				}
				break;
			}
			switch (this._shipIndependenceState)
			{
			case ShipOrder.ShipIndependenceState.Independent:
				if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && !this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
				}
				this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
				return;
			case ShipOrder.ShipIndependenceState.Connected:
				if (this._ownerFormation.IsAIControlled)
				{
					if (this._boardingTargetShip != null && MissionShip.AreShipsConnected(this._boardingTargetShip, this._ownerShip) && this._boardingTargetShip.Formation != null && this._ownerShip.SearchShipConnection(null, true, true, true, true))
					{
						if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
						}
						this.SetChargeOrder(false);
						return;
					}
					if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && !this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
					{
						this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
					}
					this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
					return;
				}
				else if (!this._ownerFormation.HasPlayerControlledTroop)
				{
					switch (this.MovementOrderEnum)
					{
					case ShipOrder.ShipMovementOrderEnum.Move:
					case ShipOrder.ShipMovementOrderEnum.Retreat:
					case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
					case ShipOrder.ShipMovementOrderEnum.Skirmish:
						if (this._boardingTargetShip == null || !MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || !this._boardingTargetShip.AnyActiveFormationTroopOnShip)
						{
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
						}
						this.SetChargeOrder(false);
						return;
					case ShipOrder.ShipMovementOrderEnum.Engage:
						if (!this._autoSelectTargetShip)
						{
							if (MissionShip.AreShipsConnected(this._ownerShip, this.TargetShip) && this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
								{
									this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								}
								this.SetChargeOrder(false);
								return;
							}
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						else
						{
							if (this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
								{
									this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								}
								this.SetChargeOrder(false);
								return;
							}
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						break;
					default:
						return;
					}
				}
				break;
			case ShipOrder.ShipIndependenceState.EnemyOnShip:
				if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
				}
				this.SetChargeOrder(false);
				break;
			default:
				return;
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0003C81C File Offset: 0x0003AA1C
		private void OnShipControllerChanged(MissionShip ship)
		{
			if (this._ownerShip == ship)
			{
				if (!this._ownerShip.IsAIControlled)
				{
					this.SetShipStopOrder();
					return;
				}
				if (this.HasStaticOrder)
				{
					this.UpdateStaticMovementOrder();
					return;
				}
				this._orderTimer.Reset();
				this.UpdateDynamicMovementOrder();
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0003C85B File Offset: 0x0003AA5B
		internal void OnOwnerShipRemoved()
		{
			this._navalShipsLogic.ShipControllerChanged -= this.OnShipControllerChanged;
			this._navalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0003C88B File Offset: 0x0003AA8B
		private void OnShipRemoved(MissionShip ship)
		{
			if (ship != this._ownerShip && this.TargetShip == ship)
			{
				this.TargetShip = null;
			}
			if (this._boardingTargetShip == ship)
			{
				this._boardingTargetShip = null;
			}
		}

		// Token: 0x040004F4 RID: 1268
		private const float BoardingDistance = 12f;

		// Token: 0x040004F5 RID: 1269
		private const float SkirmishDistance = 60f;

		// Token: 0x040004F6 RID: 1270
		private const float TimerDuration = 1f;

		// Token: 0x040004F7 RID: 1271
		private const float TargetCorrectionCheckDistance = 2f;

		// Token: 0x040004F8 RID: 1272
		private readonly QueryData<bool> _isEnemyOnShip;

		// Token: 0x040004F9 RID: 1273
		private readonly QueryData<MissionShip> _closestEnemyShip;

		// Token: 0x040004FA RID: 1274
		private Vec2 _orderGlobalPosition = Vec2.Invalid;

		// Token: 0x040004FB RID: 1275
		private Vec2 _orderGlobalDirection = Vec2.Forward;

		// Token: 0x040004FC RID: 1276
		private readonly MissionShip _ownerShip;

		// Token: 0x040004FE RID: 1278
		private float _offsetDirection;

		// Token: 0x040004FF RID: 1279
		private bool _autoSelectTargetShip;

		// Token: 0x04000500 RID: 1280
		private Vec2 _offsetPosition = Vec2.Zero;

		// Token: 0x04000501 RID: 1281
		private Formation _ownerFormation;

		// Token: 0x04000503 RID: 1283
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000504 RID: 1284
		private bool _cutLooseOrderActive;

		// Token: 0x04000505 RID: 1285
		private MissionShip _boardingTargetShip;

		// Token: 0x04000506 RID: 1286
		private ShipOrder.ShipIndependenceState _shipIndependenceState;

		// Token: 0x04000507 RID: 1287
		private RandomTimer _detachmentTickTimer;

		// Token: 0x04000509 RID: 1289
		private bool _oarLevelOverridden;

		// Token: 0x0400050A RID: 1290
		private int _originalOarsmenLevel = 2;

		// Token: 0x0400050B RID: 1291
		private bool _isChargeOrderOverridden;

		// Token: 0x0400050C RID: 1292
		private MBList<IFormationUnit> _availableUnitList;

		// Token: 0x0400050D RID: 1293
		private Vec2 _lastCheckedOrderPosition = Vec2.Invalid;

		// Token: 0x0400050F RID: 1295
		private MissionTimer _orderTimer;

		// Token: 0x04000510 RID: 1296
		private MissionTimer _placementDetachmentTimer;

		// Token: 0x020001CD RID: 461
		public enum ShipMovementOrderEnum
		{
			// Token: 0x04000D17 RID: 3351
			Stop,
			// Token: 0x04000D18 RID: 3352
			Move,
			// Token: 0x04000D19 RID: 3353
			Retreat,
			// Token: 0x04000D1A RID: 3354
			StaticOrderCount,
			// Token: 0x04000D1B RID: 3355
			Follow = 3,
			// Token: 0x04000D1C RID: 3356
			Engage,
			// Token: 0x04000D1D RID: 3357
			Skirmish
		}

		// Token: 0x020001CE RID: 462
		private enum ShipIndependenceState
		{
			// Token: 0x04000D1F RID: 3359
			Independent,
			// Token: 0x04000D20 RID: 3360
			Connected,
			// Token: 0x04000D21 RID: 3361
			EnemyOnShip
		}

		// Token: 0x020001CF RID: 463
		private enum ShipDetachmentPriority
		{
			// Token: 0x04000D23 RID: 3363
			PlacementDetachment = 1,
			// Token: 0x04000D24 RID: 3364
			Oar,
			// Token: 0x04000D25 RID: 3365
			ControllerMachine,
			// Token: 0x04000D26 RID: 3366
			SiegeWeapon,
			// Token: 0x04000D27 RID: 3367
			ConnectionMachine
		}
	}
}
