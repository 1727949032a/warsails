using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200000B RID: 11
	public class NavalBattleEndLogic : MissionLogic, IBattleEndLogic
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003E0A File Offset: 0x0000200A
		public bool PlayerVictory
		{
			get
			{
				return this.IsEnemySideRetreating || this._isEnemySideDepleted;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003E1C File Offset: 0x0000201C
		public bool EnemyVictory
		{
			get
			{
				return this._isPlayerSideRetreating || this._isPlayerSideDepleted;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003E2E File Offset: 0x0000202E
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003E36 File Offset: 0x00002036
		public bool IsEnemySideRetreating { get; private set; }

		// Token: 0x0600005B RID: 91 RVA: 0x00003E40 File Offset: 0x00002040
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._checkRetreatingTimer = new BasicMissionTimer();
			this._missionSpawnLogic = base.Mission.GetMissionBehavior<IMissionAgentSpawnLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.MissionEndEvent += this.OnMissionEnd;
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003EA8 File Offset: 0x000020A8
		public override void OnMissionTick(float dt)
		{
			if (!base.Mission.IsDeploymentFinished)
			{
				return;
			}
			if (base.Mission.IsMissionEnding)
			{
				if (this._notificationsDisabled)
				{
					this._scoreBoardOpenedOnceOnMissionEnd = true;
				}
				if (this._missionEndedMessageShown && !this._scoreBoardOpenedOnceOnMissionEnd)
				{
					if (this._checkRetreatingTimer.ElapsedTime > 7f)
					{
						this.CheckIsEnemySideRetreatingOrOneSideDepleted();
						this._checkRetreatingTimer.Reset();
						if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerDefeated)
						{
							GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_lost_press_tab_to_view_results", null), 0, null, null, "");
						}
						else if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerVictory)
						{
							if (this._isEnemySideDepleted)
							{
								GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
								MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_won_press_tab_to_view_results", null), 0, null, null, "");
							}
						}
						else
						{
							GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_finished_press_tab_to_view_results", null), 0, null, null, "");
						}
					}
				}
				else if (this._checkRetreatingTimer.ElapsedTime > 3f && !this._scoreBoardOpenedOnceOnMissionEnd)
				{
					if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerDefeated)
					{
						if (this._isPlayerSideDepleted)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_lost", null), 0, null, null, "");
						}
						else if (this._isPlayerSideRetreating)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_friendlies_are_fleeing_you_lost", null), 0, null, null, "");
						}
					}
					else if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerVictory)
					{
						if (this._isEnemySideDepleted)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_won", null), 0, null, null, "");
						}
						else if (this.IsEnemySideRetreating)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_enemies_are_fleeing_you_won", null), 0, null, null, "");
						}
					}
					else
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_finished", null), 0, null, null, "");
					}
					this._missionEndedMessageShown = true;
					this._checkRetreatingTimer.Reset();
				}
				if (!this._victoryReactionsActivated)
				{
					AgentVictoryLogic missionBehavior = base.Mission.GetMissionBehavior<AgentVictoryLogic>();
					if (missionBehavior != null)
					{
						this.CheckIsEnemySideRetreatingOrOneSideDepleted();
						if (this._isEnemySideDepleted)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnBattleEnd(base.Mission.PlayerTeam.Side);
							this._victoryReactionsActivated = true;
							return;
						}
						if (this._isPlayerSideDepleted)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnBattleEnd(base.Mission.PlayerEnemyTeam.Side);
							this._victoryReactionsActivated = true;
							return;
						}
						if (this.IsEnemySideRetreating && !this._victoryReactionsActivatedForRetreating)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnRetreat(base.Mission.PlayerTeam.Side);
							this._victoryReactionsActivatedForRetreating = true;
							return;
						}
						if (this._isPlayerSideRetreating && !this._victoryReactionsActivatedForRetreating)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnRetreat(base.Mission.PlayerEnemyTeam.Side);
							this._victoryReactionsActivatedForRetreating = true;
							return;
						}
					}
				}
			}
			else if (this._checkRetreatingTimer.ElapsedTime > 1f)
			{
				this.CheckIsEnemySideRetreatingOrOneSideDepleted();
				this._checkRetreatingTimer.Reset();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004220 File Offset: 0x00002420
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool flag = false;
			if (this.IsEnemySideRetreating || this._isEnemySideDepleted)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, this.IsEnemySideRetreating);
				flag = true;
			}
			else if (this._isPlayerSideRetreating || this._isPlayerSideDepleted)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				flag = true;
			}
			if (flag)
			{
				this._missionSpawnLogic.StopSpawner(1);
				this._missionSpawnLogic.StopSpawner(0);
			}
			return flag;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004291 File Offset: 0x00002491
		public override void OnMissionStateFinalized()
		{
			this._navalShipsLogic.MissionEndEvent -= this.OnMissionEnd;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000042AC File Offset: 0x000024AC
		private void OnMissionEnd()
		{
			if (this.IsEnemySideRetreating)
			{
				foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
				{
					IAgentOriginBase origin = agent.Origin;
					if (origin != null)
					{
						origin.SetRouted(true);
					}
				}
				MBList<MissionShip> mblist = new MBList<MissionShip>();
				this._navalShipsLogic.FillTeamShips(2, mblist);
				MBList<IAgentOriginBase> mblist2 = new MBList<IAgentOriginBase>();
				foreach (MissionShip ship in mblist)
				{
					this._navalAgentsLogic.FillReservedTroopsOfShip(ship, mblist2);
				}
				foreach (IAgentOriginBase agentOriginBase in mblist2)
				{
					agentOriginBase.SetRouted(true);
				}
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000043B8 File Offset: 0x000025B8
		public void ChangeCanCheckForEndCondition(bool canCheckForEndCondition)
		{
			this._canCheckForEndCondition = canCheckForEndCondition;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000043C4 File Offset: 0x000025C4
		public NavalBattleEndLogic.ExitResult TryExit()
		{
			if (GameNetwork.IsClientOrReplay)
			{
				return NavalBattleEndLogic.ExitResult.False;
			}
			Agent mainAgent = base.Mission.MainAgent;
			if ((mainAgent != null && mainAgent.IsActive() && base.Mission.IsPlayerCloseToAnEnemy(5f)) || (!base.Mission.MissionEnded && (this.PlayerVictory || this.EnemyVictory)))
			{
				return NavalBattleEndLogic.ExitResult.False;
			}
			if (!base.Mission.MissionEnded && !this.IsEnemySideRetreating)
			{
				return NavalBattleEndLogic.ExitResult.NeedsPlayerConfirmation;
			}
			base.Mission.EndMission();
			return NavalBattleEndLogic.ExitResult.True;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004447 File Offset: 0x00002647
		public void SetNotificationDisabled(bool value)
		{
			this._notificationsDisabled = value;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004450 File Offset: 0x00002650
		private void CheckIsEnemySideRetreatingOrOneSideDepleted()
		{
			if (this._canCheckForEndCondition)
			{
				BattleSideEnum side = base.Mission.PlayerTeam.Side;
				BattleSideEnum oppositeSide = Extensions.GetOppositeSide(side);
				bool flag = false;
				bool flag2 = false;
				foreach (Team team in Mission.Current.Teams)
				{
					if (!team.IsPlayerTeam && !team.IsPlayerAlly)
					{
						goto IL_9A;
					}
					if (!flag)
					{
						using (List<Formation>.Enumerator enumerator2 = team.FormationsIncludingEmpty.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.CountOfUnits > 0)
								{
									flag = true;
									break;
								}
							}
							goto IL_ED;
						}
						goto IL_9A;
					}
					IL_ED:
					if (flag && flag2)
					{
						break;
					}
					continue;
					IL_9A:
					if (team.IsEnemyOf(base.Mission.PlayerTeam) && !flag2)
					{
						using (List<Formation>.Enumerator enumerator2 = team.FormationsIncludingEmpty.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.CountOfUnits > 0)
								{
									flag2 = true;
									break;
								}
							}
						}
						goto IL_ED;
					}
					goto IL_ED;
				}
				this._isPlayerSideDepleted = (!flag || this._missionSpawnLogic.IsSideDepleted(side) || this.CheckAllShipsAgentsNotOnShip(side));
				this._isEnemySideDepleted = (!flag2 || this._missionSpawnLogic.IsSideDepleted(oppositeSide) || this.CheckAllShipsAgentsNotOnShip(oppositeSide));
				if (this._isEnemySideDepleted || this._isPlayerSideDepleted)
				{
					return;
				}
				if (base.Mission.MainAgent != null && base.Mission.MainAgent.IsPlayerControlled && base.Mission.MainAgent.IsActive())
				{
					this._playerSideNotYetRetreatingTime = MissionTime.Now;
				}
				else
				{
					bool flag3 = true;
					foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
					{
						if (missionShip.Team != null && missionShip.Team.Side == side && !missionShip.IsRetreating)
						{
							flag3 = false;
							break;
						}
					}
					if (!flag3)
					{
						this._playerSideNotYetRetreatingTime = MissionTime.Now;
					}
				}
				if (this._playerSideNotYetRetreatingTime.ElapsedSeconds > 5f)
				{
					this._isPlayerSideRetreating = true;
				}
				bool flag4 = true;
				foreach (MissionShip missionShip2 in this._navalShipsLogic.AllShips)
				{
					if (missionShip2.Team != null && missionShip2.Team.Side == oppositeSide && !missionShip2.IsRetreating)
					{
						flag4 = false;
						break;
					}
				}
				if (!flag4)
				{
					this._enemySideNotYetRetreatingTime = MissionTime.Now;
				}
				if (this._enemySideNotYetRetreatingTime.ElapsedSeconds > 5f)
				{
					this.IsEnemySideRetreating = true;
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000474C File Offset: 0x0000294C
		private bool CheckAllShipsAgentsNotOnShip(BattleSideEnum side)
		{
			bool flag = true;
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip.Team != null && missionShip.Team.Side == side)
				{
					foreach (Agent agent in this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip))
					{
						AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
						if (((component != null) ? component.SteppedShip : null) != null)
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x04000038 RID: 56
		public const float RetreatCheckDuration = 5f;

		// Token: 0x0400003A RID: 58
		private IMissionAgentSpawnLogic _missionSpawnLogic;

		// Token: 0x0400003B RID: 59
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400003C RID: 60
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400003D RID: 61
		private bool _notificationsDisabled;

		// Token: 0x0400003E RID: 62
		private MissionTime _enemySideNotYetRetreatingTime;

		// Token: 0x0400003F RID: 63
		private MissionTime _playerSideNotYetRetreatingTime;

		// Token: 0x04000040 RID: 64
		private BasicMissionTimer _checkRetreatingTimer;

		// Token: 0x04000041 RID: 65
		private bool _isPlayerSideRetreating;

		// Token: 0x04000042 RID: 66
		private bool _isEnemySideDepleted;

		// Token: 0x04000043 RID: 67
		private bool _isPlayerSideDepleted;

		// Token: 0x04000044 RID: 68
		private bool _canCheckForEndCondition = true;

		// Token: 0x04000045 RID: 69
		private bool _missionEndedMessageShown;

		// Token: 0x04000046 RID: 70
		private bool _victoryReactionsActivated;

		// Token: 0x04000047 RID: 71
		private bool _victoryReactionsActivatedForRetreating;

		// Token: 0x04000048 RID: 72
		private bool _scoreBoardOpenedOnceOnMissionEnd;

		// Token: 0x02000164 RID: 356
		public enum ExitResult
		{
			// Token: 0x04000B26 RID: 2854
			False,
			// Token: 0x04000B27 RID: 2855
			NeedsPlayerConfirmation,
			// Token: 0x04000B28 RID: 2856
			True
		}
	}
}
