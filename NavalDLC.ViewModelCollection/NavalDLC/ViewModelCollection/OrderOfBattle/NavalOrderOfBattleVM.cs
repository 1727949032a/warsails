using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CampaignBehaviors;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;
using TaleWorlds.MountAndBlade.ViewModelCollection.OrderOfBattle;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000028 RID: 40
	public class NavalOrderOfBattleVM : ViewModel
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000F5E9 File Offset: 0x0000D7E9
		public MBReadOnlyList<NavalOrderOfBattleFormationItemVM> AllFormations
		{
			get
			{
				return this._allFormations;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000F5F1 File Offset: 0x0000D7F1
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000F5F9 File Offset: 0x0000D7F9
		public List<MissionOrderVM.FormationConfiguration> CurrentFilterConfiguration { get; private set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000F602 File Offset: 0x0000D802
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000F60A File Offset: 0x0000D80A
		public List<MissionOrderVM.ClassConfiguration> CurrentClassConfiguration { get; private set; }

		// Token: 0x0600030F RID: 783 RVA: 0x0000F614 File Offset: 0x0000D814
		public NavalOrderOfBattleVM(Mission mission, Action<NavalOrderOfBattleFormationItemVM> onFormationSelected, Action clearFormationSelection, Action onAutoDeploy, Action onBeginMission)
		{
			this._mission = mission;
			this._onFormationSelected = onFormationSelected;
			this._clearFormationSelection = clearFormationSelection;
			this._onAutoDeploy = onAutoDeploy;
			this._onBeginMission = onBeginMission;
			this._allFormations = new MBList<NavalOrderOfBattleFormationItemVM>();
			this.LeftFormations = new MBBindingList<NavalOrderOfBattleFormationItemVM>();
			this.RightFormations = new MBBindingList<NavalOrderOfBattleFormationItemVM>();
			this._allHeroes = new List<NavalOrderOfBattleHeroItemVM>();
			this._allShips = new List<NavalOrderOfBattleShipItemVM>();
			this.UnassignedHeroes = new MBBindingList<NavalOrderOfBattleHeroItemVM>();
			this.UnassignedShips = new MBBindingList<NavalOrderOfBattleShipItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.BeginMissionText = new TextObject("{=SYYOSOoa}Ready", null).ToString();
			this.AutoDeployText = GameTexts.FindText("str_auto_deploy", null).ToString();
			this._allHeroes.ForEach(delegate(NavalOrderOfBattleHeroItemVM h)
			{
				h.RefreshValues();
			});
			this._allShips.ForEach(delegate(NavalOrderOfBattleShipItemVM s)
			{
				s.RefreshValues();
			});
			this.LeftFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.RefreshValues();
			});
			this.RightFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.RefreshValues();
			});
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000F7CC File Offset: 0x0000D9CC
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this.IsEnabled)
			{
				this.SaveConfiguration();
			}
			if (this._navalDeploymentController != null)
			{
				this._navalDeploymentController.PlayerShipsUpdated -= this.OnPlayerShipsUpdated;
				this._navalDeploymentController = null;
			}
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged -= this.OnSelectedFormationsChanged;
				this._orderController = null;
			}
			NavalOrderOfBattleFormationItemVM.OnAcceptCaptain = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.OnAcceptCaptain, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptCaptain));
			NavalOrderOfBattleFormationItemVM.OnAcceptShip = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.OnAcceptShip, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptShip));
			NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter = (Func<DeploymentFormationClass, FormationFilterType, int>)Delegate.Remove(NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter, new Func<DeploymentFormationClass, FormationFilterType, int>(this.GetTroopCountWithFilter));
			this.IsEnabled = false;
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			this.DoneInputKey = null;
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.OnFinalize();
			}
			this.ResetInputKey = null;
			this.LeftFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.OnFinalize();
			});
			this.LeftFormations.Clear();
			this.RightFormations.ApplyActionOnAllItems(delegate(NavalOrderOfBattleFormationItemVM f)
			{
				f.OnFinalize();
			});
			this.RightFormations.Clear();
			this._allFormations.Clear();
			this._allHeroes.ForEach(delegate(NavalOrderOfBattleHeroItemVM h)
			{
				h.OnFinalize();
			});
			this._allShips.ForEach(delegate(NavalOrderOfBattleShipItemVM s)
			{
				s.OnFinalize();
			});
			this._allHeroes.Clear();
			this._allShips.Clear();
			this.UnassignedHeroes.Clear();
			this.UnassignedShips.Clear();
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000F9C8 File Offset: 0x0000DBC8
		public void Initialize()
		{
			this._navalShipsLogic = this._mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalDeploymentController = this._mission.GetMissionBehavior<NavalDeploymentMissionController>();
			this._assignPlayerRoleInTeamMissioncontroller = this._mission.GetMissionBehavior<AssignPlayerRoleInTeamMissionController>();
			this._navalDeploymentController.PlayerShipsUpdated += this.OnPlayerShipsUpdated;
			this._orderController = this._mission.PlayerTeam.PlayerOrderController;
			this._orderController.OnSelectedFormationsChanged += this.OnSelectedFormationsChanged;
			NavalOrderOfBattleFormationItemVM.OnAcceptCaptain = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.OnAcceptCaptain, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptCaptain));
			NavalOrderOfBattleFormationItemVM.OnAcceptShip = (Action<NavalOrderOfBattleFormationItemVM>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.OnAcceptShip, new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationAcceptShip));
			NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter = (Func<DeploymentFormationClass, FormationFilterType, int>)Delegate.Combine(NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter, new Func<DeploymentFormationClass, FormationFilterType, int>(this.GetTroopCountWithFilter));
			this.IsPlayerGeneral = this._mission.PlayerTeam.IsPlayerGeneral;
			this.CurrentFilterConfiguration = new List<MissionOrderVM.FormationConfiguration>();
			this.CurrentClassConfiguration = new List<MissionOrderVM.ClassConfiguration>();
			this.RefreshAll();
			this.LoadConfigurationShips();
			if (this.IsAssignmentDirty)
			{
				this._finalizeInitializationOnNextUpdate = true;
			}
			else
			{
				this.FinalizeInitialization();
			}
			this.IsEnabled = true;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000FB02 File Offset: 0x0000DD02
		public void ExecuteAutoDeploy()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			this.IsAssignmentDirty = true;
			Action onAutoDeploy = this._onAutoDeploy;
			if (onAutoDeploy == null)
			{
				return;
			}
			onAutoDeploy();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000FB24 File Offset: 0x0000DD24
		public void ExecuteBeginMission()
		{
			if (this.IsAssignmentDirty || !this.CanStartMission)
			{
				return;
			}
			List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration = this.CurrentFilterConfiguration;
			if (currentFilterConfiguration != null)
			{
				currentFilterConfiguration.Clear();
			}
			List<MissionOrderVM.ClassConfiguration> currentClassConfiguration = this.CurrentClassConfiguration;
			if (currentClassConfiguration != null)
			{
				currentClassConfiguration.Clear();
			}
			foreach (NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM in this.AllFormations)
			{
				if (navalOrderOfBattleFormationItemVM.Formation.CountOfUnits > 0)
				{
					List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration2 = this.CurrentFilterConfiguration;
					if (currentFilterConfiguration2 != null)
					{
						currentFilterConfiguration2.Add(new MissionOrderVM.FormationConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, (from f in navalOrderOfBattleFormationItemVM.FilterItems
						where f.IsActive
						select f.FilterType).ToList<FormationFilterType>()));
					}
					List<MissionOrderVM.ClassConfiguration> currentClassConfiguration2 = this.CurrentClassConfiguration;
					if (currentClassConfiguration2 != null)
					{
						currentClassConfiguration2.Add(new MissionOrderVM.ClassConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, navalOrderOfBattleFormationItemVM.SelectedClass));
					}
				}
				else
				{
					List<MissionOrderVM.FormationConfiguration> currentFilterConfiguration3 = this.CurrentFilterConfiguration;
					if (currentFilterConfiguration3 != null)
					{
						currentFilterConfiguration3.Add(new MissionOrderVM.FormationConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, new List<FormationFilterType>()));
					}
					List<MissionOrderVM.ClassConfiguration> currentClassConfiguration3 = this.CurrentClassConfiguration;
					if (currentClassConfiguration3 != null)
					{
						currentClassConfiguration3.Add(new MissionOrderVM.ClassConfiguration(navalOrderOfBattleFormationItemVM.Formation.Index, 1));
					}
				}
			}
			Action onBeginMission = this._onBeginMission;
			if (onBeginMission != null)
			{
				onBeginMission();
			}
			MBInformationManager.HideInformations();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
		public void ExecuteClearHeroAndShipSelection()
		{
			this.SelectedHero = null;
			this.SelectedShip = null;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000FCD4 File Offset: 0x0000DED4
		public bool OnEscape()
		{
			bool result = false;
			if (this.AllFormations.Any((NavalOrderOfBattleFormationItemVM x) => x.IsSelected))
			{
				Action clearFormationSelection = this._clearFormationSelection;
				if (clearFormationSelection != null)
				{
					clearFormationSelection();
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000FD24 File Offset: 0x0000DF24
		private void RefreshFormations()
		{
			if (this.AllFormations.Count == 0)
			{
				MBReadOnlyList<Formation> usableFormations = this._navalDeploymentController.GetUsableFormations();
				for (int i = 0; i < usableFormations.Count; i++)
				{
					NavalOrderOfBattleFormationItemVM item = new NavalOrderOfBattleFormationItemVM(usableFormations[i], new Action<NavalOrderOfBattleFormationItemVM>(this.OnFormationSelected), new Action<NavalOrderOfBattleFormationItemVM>(this.OnClassChanged), new Action<NavalOrderOfBattleFormationItemVM>(this.OnFilterUseToggled));
					if (i < usableFormations.Count / 2)
					{
						this.LeftFormations.Add(item);
					}
					else
					{
						this.RightFormations.Add(item);
					}
					this._allFormations.Add(item);
				}
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000FDC0 File Offset: 0x0000DFC0
		private void RefreshShips()
		{
			if (this._allShips.Count == 0)
			{
				foreach (IShipOrigin shipOrigin in this._navalDeploymentController.GetAllPlayerShips())
				{
					this._allShips.Add(new NavalOrderOfBattleShipItemVM(shipOrigin, new Action<NavalOrderOfBattleShipItemVM, bool>(this.OnShipSelected), new Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM>(this.FindFormationOfShip)));
				}
			}
			for (int i = 0; i < this._allShips.Count; i++)
			{
				NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM = this._allShips[i];
				ShipAssignment shipAssignment;
				bool flag = this._navalShipsLogic.FindAssignmentOfShipOrigin(navalOrderOfBattleShipItemVM.ShipOrigin, out shipAssignment);
				NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM2 = navalOrderOfBattleShipItemVM;
				bool isDisabled;
				if (!this.IsPlayerGeneral)
				{
					if (PartyBase.MainParty.Ships.Contains(navalOrderOfBattleShipItemVM.ShipOrigin))
					{
						if (flag)
						{
							Agent captain = shipAssignment.Formation.Captain;
							isDisabled = (captain == null || !captain.IsMainAgent);
						}
						else
						{
							isDisabled = false;
						}
					}
					else
					{
						isDisabled = true;
					}
				}
				else
				{
					isDisabled = false;
				}
				navalOrderOfBattleShipItemVM2.IsDisabled = isDisabled;
				if (flag)
				{
					navalOrderOfBattleShipItemVM.MissionShip = shipAssignment.MissionShip;
					if (this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Remove(navalOrderOfBattleShipItemVM);
					}
					for (int j = 0; j < this.AllFormations.Count; j++)
					{
						if (this.AllFormations[j].Formation == shipAssignment.Formation && this.AllFormations[j].Ship != navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[j].Ship = navalOrderOfBattleShipItemVM;
						}
						else if (this.AllFormations[j].Formation != shipAssignment.Formation && this.AllFormations[j].Ship == navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[j].Ship = null;
						}
					}
				}
				else
				{
					navalOrderOfBattleShipItemVM.MissionShip = null;
					for (int k = 0; k < this.AllFormations.Count; k++)
					{
						if (this.AllFormations[k].Ship == navalOrderOfBattleShipItemVM)
						{
							this.AllFormations[k].Ship = null;
						}
					}
					if (!navalOrderOfBattleShipItemVM.IsDisabled && !this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Add(navalOrderOfBattleShipItemVM);
					}
					else if (navalOrderOfBattleShipItemVM.IsDisabled && this.UnassignedShips.Contains(navalOrderOfBattleShipItemVM))
					{
						this.UnassignedShips.Remove(navalOrderOfBattleShipItemVM);
					}
				}
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00010040 File Offset: 0x0000E240
		private void RefreshHeroes()
		{
			if (this._allHeroes.Count == 0)
			{
				foreach (IAgentOriginBase agentOrigin in this._navalDeploymentController.GetAllPlayerTeamHeroes())
				{
					this._allHeroes.Add(new NavalOrderOfBattleHeroItemVM(agentOrigin, new Action<NavalOrderOfBattleHeroItemVM, bool>(this.OnHeroSelected), new Func<NavalOrderOfBattleHeroItemVM, NavalOrderOfBattleFormationItemVM>(this.FindFormationOfCaptain)));
				}
			}
			for (int i = 0; i < this._allHeroes.Count; i++)
			{
				NavalOrderOfBattleHeroItemVM heroVM = this._allHeroes[i];
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations.FirstOrDefault(delegate(NavalOrderOfBattleFormationItemVM x)
				{
					Agent captain = x.Formation.Captain;
					return ((captain != null) ? captain.Origin : null) == heroVM.AgentOrigin;
				});
				heroVM.IsDisabled = (!this.IsPlayerGeneral && !heroVM.IsMainHero);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					if (this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Remove(heroVM);
					}
					for (int j = 0; j < this.AllFormations.Count; j++)
					{
						NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM2 = this.AllFormations[j];
						if (navalOrderOfBattleFormationItemVM2 == navalOrderOfBattleFormationItemVM && navalOrderOfBattleFormationItemVM2.Captain != heroVM)
						{
							navalOrderOfBattleFormationItemVM2.Captain = heroVM;
						}
						else if (navalOrderOfBattleFormationItemVM2 != navalOrderOfBattleFormationItemVM && navalOrderOfBattleFormationItemVM2.Captain == heroVM)
						{
							navalOrderOfBattleFormationItemVM2.Captain = null;
						}
					}
				}
				else
				{
					for (int k = 0; k < this.AllFormations.Count; k++)
					{
						if (this.AllFormations[k].Captain == heroVM)
						{
							this.AllFormations[k].Captain = null;
						}
					}
					if (!heroVM.IsDisabled && !this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Add(heroVM);
					}
					else if (heroVM.IsDisabled && this.UnassignedHeroes.Contains(heroVM))
					{
						this.UnassignedHeroes.Remove(heroVM);
					}
				}
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001027C File Offset: 0x0000E47C
		private void RefreshFormationsDisabledAndReason()
		{
			NavalShipDeploymentLimit navalShipDeploymentLimit;
			this._navalShipsLogic.GetShipDeploymentLimit(0, out navalShipDeploymentLimit);
			NavalShipDeploymentLimit navalShipDeploymentLimit2;
			int shipDeploymentLimit = this._navalShipsLogic.GetShipDeploymentLimit(1, out navalShipDeploymentLimit2);
			int num = this._allShips.Count((NavalOrderOfBattleShipItemVM x) => !x.IsDisabled);
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				int num2 = i + 1;
				if (navalOrderOfBattleFormationItemVM.Formation.PlayerOwner != Agent.Main)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintGeneral, null);
				}
				else if (num2 > 8 - shipDeploymentLimit)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintAllies, null);
				}
				else if (num2 > navalShipDeploymentLimit.PartiesLimit)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintSkills, null);
				}
				else if (num2 > num)
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = false;
					navalOrderOfBattleFormationItemVM.DisabledHint = new HintViewModel(this._formationsDisabledHintShips, null);
				}
				else
				{
					navalOrderOfBattleFormationItemVM.IsEnabled = true;
					navalOrderOfBattleFormationItemVM.DisabledHint = null;
				}
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000103B4 File Offset: 0x0000E5B4
		private void RefreshCanStartMission()
		{
			if (!this.IsPlayerGeneral)
			{
				this.CanStartMission = true;
				this.CanStartHint = null;
			}
			if (this.AllFormations.Any((NavalOrderOfBattleFormationItemVM x) => x.HasShip && x.TroopCount == 0))
			{
				this.CanStartMission = false;
				this.CanStartHint = new HintViewModel(new TextObject("{=UL3x9GoP}There is a ship without any troops!", null), null);
				return;
			}
			this.CanStartMission = true;
			this.CanStartHint = null;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00010430 File Offset: 0x0000E630
		private void FinalizeInitialization()
		{
			this.LoadConfigurationAgents();
			if (!this.IsPlayerGeneral)
			{
				this._assignPlayerRoleInTeamMissioncontroller.OnPlayerChoiceFinalized();
				this.RefreshAll();
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00010454 File Offset: 0x0000E654
		private void RefreshAll()
		{
			this.ExecuteClearHeroAndShipSelection();
			Action clearFormationSelection = this._clearFormationSelection;
			if (clearFormationSelection != null)
			{
				clearFormationSelection();
			}
			this.RefreshFormations();
			this.RefreshShips();
			this.RefreshHeroes();
			this.RefreshFormationsDisabledAndReason();
			this.RefreshValues();
			this.RefreshCanStartMission();
			this.IsAssignmentDirty = false;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000104A4 File Offset: 0x0000E6A4
		private void LoadConfigurationShips()
		{
			Campaign campaign = Campaign.Current;
			this._navalOrderOfBattleCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<NavalOrderOfBattleCampaignBehavior>() : null);
			if (this._navalOrderOfBattleCampaignBehavior == null || !this.IsPlayerGeneral || MobileParty.MainParty.Army != null)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData formationInfo = this._navalOrderOfBattleCampaignBehavior.GetFormationDataAtIndex(i);
				if (formationInfo != null && navalOrderOfBattleFormationItemVM.IsEnabled)
				{
					if (formationInfo.Ship != null)
					{
						NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM = this._allShips.FirstOrDefault((NavalOrderOfBattleShipItemVM x) => x.ShipOrigin == formationInfo.Ship);
						if (navalOrderOfBattleShipItemVM != null && navalOrderOfBattleShipItemVM.GetCanBeUnassignedOrMoved() && navalOrderOfBattleFormationItemVM.GetCanAcceptShip())
						{
							flag = (flag || this.AssignShipToFormation(navalOrderOfBattleShipItemVM, navalOrderOfBattleFormationItemVM, true));
						}
						else
						{
							NavalOrderOfBattleShipItemVM ship = navalOrderOfBattleFormationItemVM.Ship;
							if (ship == null || ship.GetCanBeUnassignedOrMoved())
							{
								flag = (flag || this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, true));
							}
						}
					}
					else
					{
						NavalOrderOfBattleShipItemVM ship2 = navalOrderOfBattleFormationItemVM.Ship;
						if (ship2 == null || ship2.GetCanBeUnassignedOrMoved())
						{
							flag = (flag || this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, true));
						}
					}
				}
			}
			if (flag)
			{
				this._navalDeploymentController.UpdateShips(0);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000105E8 File Offset: 0x0000E7E8
		private void LoadConfigurationAgents()
		{
			if (this._navalOrderOfBattleCampaignBehavior == null || !this.IsPlayerGeneral || MobileParty.MainParty.Army != null)
			{
				return;
			}
			this._isLoadingConfigurationAgents = true;
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData formationInfo = this._navalOrderOfBattleCampaignBehavior.GetFormationDataAtIndex(i);
				if (formationInfo != null && navalOrderOfBattleFormationItemVM.IsEnabled)
				{
					if (formationInfo.Captain != null)
					{
						NavalOrderOfBattleHeroItemVM navalOrderOfBattleHeroItemVM = this._allHeroes.FirstOrDefault((NavalOrderOfBattleHeroItemVM x) => x.AgentOrigin.Troop == formationInfo.Captain.CharacterObject);
						if (navalOrderOfBattleHeroItemVM != null && navalOrderOfBattleHeroItemVM.GetCanBeUnassignedOrMoved() && navalOrderOfBattleFormationItemVM.GetCanAcceptCaptain())
						{
							this.AssignCaptainToFormation(navalOrderOfBattleHeroItemVM, navalOrderOfBattleFormationItemVM);
						}
						else
						{
							NavalOrderOfBattleHeroItemVM captain = navalOrderOfBattleFormationItemVM.Captain;
							if (captain == null || captain.GetCanBeUnassignedOrMoved())
							{
								this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
							}
						}
					}
					else
					{
						NavalOrderOfBattleHeroItemVM captain2 = navalOrderOfBattleFormationItemVM.Captain;
						if (captain2 == null || captain2.GetCanBeUnassignedOrMoved())
						{
							this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
						}
					}
					if (formationInfo.FormationClass != null && navalOrderOfBattleFormationItemVM.IsSelectable)
					{
						if (formationInfo.FormationClass == 1)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectInfantry();
						}
						else if (formationInfo.FormationClass == 2)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectRanged();
						}
						else if (formationInfo.FormationClass == 5)
						{
							navalOrderOfBattleFormationItemVM.ExecuteSelectInfantryAndRanged();
						}
						bool isActive;
						formationInfo.Filters.TryGetValue(1, out isActive);
						bool isActive2;
						formationInfo.Filters.TryGetValue(4, out isActive2);
						bool isActive3;
						formationInfo.Filters.TryGetValue(3, out isActive3);
						bool isActive4;
						formationInfo.Filters.TryGetValue(5, out isActive4);
						bool isActive5;
						formationInfo.Filters.TryGetValue(6, out isActive5);
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == 1).IsActive = isActive;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == 3).IsActive = isActive3;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == 4).IsActive = isActive2;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == 5).IsActive = isActive4;
						navalOrderOfBattleFormationItemVM.FilterItems.FirstOrDefault((OrderOfBattleFormationFilterSelectorItemVM f) => f.FilterType == 6).IsActive = isActive5;
					}
				}
			}
			this._navalDeploymentController.UpdateShips(0);
			this.IsAssignmentDirty = true;
			this._isLoadingConfigurationAgents = false;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000108BC File Offset: 0x0000EABC
		private void SaveConfiguration()
		{
			if (this._navalOrderOfBattleCampaignBehavior == null)
			{
				return;
			}
			bool flag = MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle();
			if (this.IsPlayerGeneral && flag && MobileParty.MainParty.Army == null)
			{
				List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData> list = new List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>();
				for (int i = 0; i < this.AllFormations.Count; i++)
				{
					NavalOrderOfBattleFormationItemVM formationItemVM = this.AllFormations[i];
					IShipOrigin shipOrigin = null;
					Hero captain = null;
					bool isSelectable = formationItemVM.IsSelectable;
					if (isSelectable)
					{
						NavalOrderOfBattleShipItemVM ship = formationItemVM.Ship;
						if (((ship != null) ? ship.ShipOrigin : null) != null && !formationItemVM.Ship.IsDisabled)
						{
							shipOrigin = formationItemVM.Ship.ShipOrigin;
						}
						NavalOrderOfBattleHeroItemVM captain2 = formationItemVM.Captain;
						if (((captain2 != null) ? captain2.AgentOrigin : null) != null && !formationItemVM.Captain.IsDisabled)
						{
							captain = Hero.FindFirst((Hero h) => h.CharacterObject == formationItemVM.Captain.AgentOrigin.Troop);
						}
					}
					DeploymentFormationClass formationClass = isSelectable ? formationItemVM.FormationClassInt : 0;
					Dictionary<FormationFilterType, bool> dictionary = new Dictionary<FormationFilterType, bool>();
					dictionary[1] = (isSelectable && formationItemVM.HasFilter(1));
					dictionary[3] = (isSelectable && formationItemVM.HasFilter(3));
					dictionary[4] = (isSelectable && formationItemVM.HasFilter(4));
					dictionary[5] = (isSelectable && formationItemVM.HasFilter(5));
					dictionary[6] = (isSelectable && formationItemVM.HasFilter(6));
					Dictionary<FormationFilterType, bool> filters = dictionary;
					list.Add(new NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData(captain, shipOrigin as Ship, formationClass, filters));
				}
				this._navalOrderOfBattleCampaignBehavior.SetFormationInfos(list);
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00010A8C File Offset: 0x0000EC8C
		private void OnClassChanged(NavalOrderOfBattleFormationItemVM formationItem)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			TroopTraitsMask filter = TroopFilteringUtilities.GetFilter(OrderOfBattleFormationExtensions.GetFormationClasses(formationItem.SelectedClass).ToArray());
			if (this._navalDeploymentController.SetTroopClassFilter(filter, formationItem.Formation, !this._isLoadingConfigurationAgents))
			{
				this.IsAssignmentDirty = true;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00010ADC File Offset: 0x0000ECDC
		private void OnFilterUseToggled(NavalOrderOfBattleFormationItemVM formationItem)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			TroopTraitsMask filter = TroopFilteringUtilities.GetFilter((from f in formationItem.FilterItems
			where f.IsActive
			select f.FilterType).ToArray<FormationFilterType>());
			if (this._navalDeploymentController.SetTroopTraitsFilter(filter, formationItem.Formation, !this._isLoadingConfigurationAgents))
			{
				this.IsAssignmentDirty = true;
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010B6F File Offset: 0x0000ED6F
		private void OnFormationSelected(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			Action<NavalOrderOfBattleFormationItemVM> onFormationSelected = this._onFormationSelected;
			if (onFormationSelected == null)
			{
				return;
			}
			onFormationSelected(formation);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00010B8C File Offset: 0x0000ED8C
		private void OnSelectedFormationsChanged()
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				navalOrderOfBattleFormationItemVM.IsSelected = this._orderController.IsFormationListening(navalOrderOfBattleFormationItemVM.Formation);
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00010BD4 File Offset: 0x0000EDD4
		private void OnShipSelected(NavalOrderOfBattleShipItemVM ship, bool isSelected)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (isSelected)
			{
				this.SelectedShip = ship;
				this.SelectedHero = null;
				return;
			}
			if (this.SelectedShip == ship)
			{
				this.SelectedShip = null;
				return;
			}
			Debug.FailedAssert("Trying to deselect ship that isn't SelectedShip!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnShipSelected", 804);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00010C28 File Offset: 0x0000EE28
		private void OnHeroSelected(NavalOrderOfBattleHeroItemVM hero, bool isSelected)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (isSelected)
			{
				this.SelectedHero = hero;
				this.SelectedShip = null;
				return;
			}
			if (this.SelectedHero == hero)
			{
				this.SelectedHero = null;
				return;
			}
			Debug.FailedAssert("Trying to deselect hero that isn't SelectedHero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnHeroSelected", 828);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00010C7C File Offset: 0x0000EE7C
		private void OnFormationAcceptCaptain(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedHero != null)
			{
				this.AssignCaptainToFormation(this.SelectedHero, formation);
				this.SelectedHero = null;
				return;
			}
			Debug.FailedAssert("OnFormationAcceptCaptain called without a selected hero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnFormationAcceptCaptain", 846);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00010CC8 File Offset: 0x0000EEC8
		private void OnFormationAcceptShip(NavalOrderOfBattleFormationItemVM formation)
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedShip != null)
			{
				this.AssignShipToFormation(this.SelectedShip, formation, false);
				this.SelectedShip = null;
				return;
			}
			Debug.FailedAssert("OnFormationAcceptShip called without a selected ship!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "OnFormationAcceptShip", 864);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00010D18 File Offset: 0x0000EF18
		public void ExecuteReturnHeroToPool()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedHero != null)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.FindFormationOfCaptain(this.SelectedHero);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					this.AssignCaptainToFormation(null, navalOrderOfBattleFormationItemVM);
				}
				this.SelectedHero = null;
				return;
			}
			Debug.FailedAssert("ExecuteReturnHeroToPool called without a selected hero!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "ExecuteReturnHeroToPool", 887);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00010D70 File Offset: 0x0000EF70
		public void ExecuteReturnShipToPool()
		{
			if (this.IsAssignmentDirty)
			{
				return;
			}
			if (this.SelectedShip != null)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.FindFormationOfShip(this.SelectedShip);
				if (navalOrderOfBattleFormationItemVM != null)
				{
					this.AssignShipToFormation(null, navalOrderOfBattleFormationItemVM, false);
				}
				this.SelectedShip = null;
				return;
			}
			Debug.FailedAssert("ExecuteReturnShipToPool called without a selected ship!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "ExecuteReturnShipToPool", 910);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00010DCC File Offset: 0x0000EFCC
		private void AssignCaptainToFormation(NavalOrderOfBattleHeroItemVM hero, NavalOrderOfBattleFormationItemVM formation)
		{
			if (formation == null)
			{
				Debug.FailedAssert("Trying to assign hero to null formation!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "AssignCaptainToFormation", 918);
				return;
			}
			bool flag = false;
			if (this._navalDeploymentController.IsShipAssignedToFormation(formation.Formation))
			{
				flag = this._navalDeploymentController.TryAssignCaptainToFormation((hero != null) ? hero.AgentOrigin : null, formation.Formation);
			}
			if (flag)
			{
				this.RefreshAll();
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00010E34 File Offset: 0x0000F034
		private bool AssignShipToFormation(NavalOrderOfBattleShipItemVM ship, NavalOrderOfBattleFormationItemVM formation, bool isBatch = false)
		{
			if (formation == null)
			{
				Debug.FailedAssert("Trying to assign ship to null formation!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\OrderOfBattle\\NavalOrderOfBattleVM.cs", "AssignShipToFormation", 944);
				return false;
			}
			bool flag = this._navalDeploymentController.TryAssignShipToFormation((ship != null) ? ship.ShipOrigin : null, formation.Formation, !isBatch);
			if (flag)
			{
				this.IsAssignmentDirty = true;
			}
			return flag;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00010E8C File Offset: 0x0000F08C
		private void OnSelectionUpdated()
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = this.AllFormations[i];
				navalOrderOfBattleFormationItemVM.IsAcceptingCaptain = (this.HasSelectedHero && this.SelectedHero != navalOrderOfBattleFormationItemVM.Captain && navalOrderOfBattleFormationItemVM.GetCanAcceptCaptain() && this.SelectedHero.GetCanBeUnassignedOrMoved());
				navalOrderOfBattleFormationItemVM.IsAcceptingShip = (this.HasSelectedShip && this.SelectedShip != navalOrderOfBattleFormationItemVM.Ship && navalOrderOfBattleFormationItemVM.GetCanAcceptShip() && this.SelectedShip.GetCanBeUnassignedOrMoved());
			}
			this.IsPoolAcceptingHero = (this.HasSelectedHero && !this.UnassignedHeroes.Contains(this.SelectedHero) && this.SelectedHero.GetCanBeUnassignedOrMoved());
			this.IsPoolAcceptingShip = (this.HasSelectedShip && !this.UnassignedShips.Contains(this.SelectedShip) && this.SelectedShip.GetCanBeUnassignedOrMoved());
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00010F81 File Offset: 0x0000F181
		private void OnPlayerShipsUpdated()
		{
			this.RefreshAll();
			if (this._finalizeInitializationOnNextUpdate)
			{
				this.FinalizeInitialization();
				this._finalizeInitializationOnNextUpdate = false;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00010FA0 File Offset: 0x0000F1A0
		private NavalOrderOfBattleFormationItemVM FindFormationOfCaptain(NavalOrderOfBattleHeroItemVM hero)
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				if (this.AllFormations[i].Captain == hero)
				{
					return this.AllFormations[i];
				}
			}
			return null;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		private NavalOrderOfBattleFormationItemVM FindFormationOfShip(NavalOrderOfBattleShipItemVM ship)
		{
			for (int i = 0; i < this.AllFormations.Count; i++)
			{
				if (this.AllFormations[i].Ship == ship)
				{
					return this.AllFormations[i];
				}
			}
			return null;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00011030 File Offset: 0x0000F230
		private int GetTroopCountWithFilter(DeploymentFormationClass orderOfBattleFormationClass, FormationFilterType filterType)
		{
			int num = 0;
			List<FormationClass> formationClasses = OrderOfBattleFormationExtensions.GetFormationClasses(orderOfBattleFormationClass);
			foreach (NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM in this.AllFormations)
			{
				List<FormationClass> formationClasses2 = OrderOfBattleFormationExtensions.GetFormationClasses(navalOrderOfBattleFormationItemVM.SelectedClass);
				if (formationClasses.Intersect(formationClasses2).Any<FormationClass>())
				{
					switch (filterType)
					{
					case 1:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.HasShieldCached);
						break;
					case 3:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.HasThrownCached);
						break;
					case 4:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => MissionGameModels.Current.AgentStatCalculateModel.HasHeavyArmor(a));
						break;
					case 5:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.Character.GetBattleTier() >= 4);
						break;
					case 6:
						num += navalOrderOfBattleFormationItemVM.Formation.GetCountOfUnitsWithCondition((Agent a) => a.Character.GetBattleTier() <= 3);
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000332 RID: 818 RVA: 0x000111CC File Offset: 0x0000F3CC
		// (set) Token: 0x06000333 RID: 819 RVA: 0x000111D4 File Offset: 0x0000F3D4
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000334 RID: 820 RVA: 0x000111F2 File Offset: 0x0000F3F2
		// (set) Token: 0x06000335 RID: 821 RVA: 0x000111FA File Offset: 0x0000F3FA
		[DataSourceProperty]
		public bool IsAssignmentDirty
		{
			get
			{
				return this._isAssignmentDirty;
			}
			set
			{
				if (value != this._isAssignmentDirty)
				{
					this._isAssignmentDirty = value;
					base.OnPropertyChangedWithValue(value, "IsAssignmentDirty");
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00011218 File Offset: 0x0000F418
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00011220 File Offset: 0x0000F420
		[DataSourceProperty]
		public bool CanStartMission
		{
			get
			{
				return this._canStartMission;
			}
			set
			{
				if (value != this._canStartMission)
				{
					this._canStartMission = value;
					base.OnPropertyChangedWithValue(value, "CanStartMission");
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0001123E File Offset: 0x0000F43E
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00011246 File Offset: 0x0000F446
		[DataSourceProperty]
		public bool IsPlayerGeneral
		{
			get
			{
				return this._isPlayerGeneral;
			}
			set
			{
				if (value != this._isPlayerGeneral)
				{
					this._isPlayerGeneral = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerGeneral");
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00011264 File Offset: 0x0000F464
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0001126C File Offset: 0x0000F46C
		[DataSourceProperty]
		public bool AreCameraControlsEnabled
		{
			get
			{
				return this._areCameraControlsEnabled;
			}
			set
			{
				if (value != this._areCameraControlsEnabled)
				{
					this._areCameraControlsEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreCameraControlsEnabled");
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0001128A File Offset: 0x0000F48A
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00011292 File Offset: 0x0000F492
		[DataSourceProperty]
		public bool HasSelectedHero
		{
			get
			{
				return this._hasSelectedHero;
			}
			set
			{
				if (value != this._hasSelectedHero)
				{
					this._hasSelectedHero = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedHero");
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000112B0 File Offset: 0x0000F4B0
		// (set) Token: 0x0600033F RID: 831 RVA: 0x000112B8 File Offset: 0x0000F4B8
		[DataSourceProperty]
		public bool HasSelectedShip
		{
			get
			{
				return this._hasSelectedShip;
			}
			set
			{
				if (value != this._hasSelectedShip)
				{
					this._hasSelectedShip = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedShip");
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000112D6 File Offset: 0x0000F4D6
		// (set) Token: 0x06000341 RID: 833 RVA: 0x000112DE File Offset: 0x0000F4DE
		[DataSourceProperty]
		public string BeginMissionText
		{
			get
			{
				return this._beginMissionText;
			}
			set
			{
				if (value != this._beginMissionText)
				{
					this._beginMissionText = value;
					base.OnPropertyChangedWithValue<string>(value, "BeginMissionText");
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00011301 File Offset: 0x0000F501
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00011309 File Offset: 0x0000F509
		[DataSourceProperty]
		public string AutoDeployText
		{
			get
			{
				return this._autoDeployText;
			}
			set
			{
				if (value != this._autoDeployText)
				{
					this._autoDeployText = value;
					base.OnPropertyChangedWithValue<string>(value, "AutoDeployText");
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0001132C File Offset: 0x0000F52C
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00011334 File Offset: 0x0000F534
		[DataSourceProperty]
		public NavalOrderOfBattleShipItemVM SelectedShip
		{
			get
			{
				return this._selectedShip;
			}
			set
			{
				if (value != this._selectedShip)
				{
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = false;
					}
					this._selectedShip = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleShipItemVM>(value, "SelectedShip");
					this.HasSelectedShip = (this._selectedShip != null);
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = true;
					}
					this.OnSelectionUpdated();
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0001139A File Offset: 0x0000F59A
		// (set) Token: 0x06000347 RID: 839 RVA: 0x000113A4 File Offset: 0x0000F5A4
		[DataSourceProperty]
		public NavalOrderOfBattleHeroItemVM SelectedHero
		{
			get
			{
				return this._selectedHero;
			}
			set
			{
				if (value != this._selectedHero)
				{
					if (this._selectedHero != null)
					{
						this._selectedHero.IsSelected = false;
					}
					this._selectedHero = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleHeroItemVM>(value, "SelectedHero");
					this.HasSelectedHero = (this._selectedHero != null);
					if (this._selectedHero != null)
					{
						this._selectedHero.IsSelected = true;
					}
					this.OnSelectionUpdated();
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0001140A File Offset: 0x0000F60A
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00011412 File Offset: 0x0000F612
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleFormationItemVM> LeftFormations
		{
			get
			{
				return this._leftFormations;
			}
			set
			{
				if (value != this._leftFormations)
				{
					this._leftFormations = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleFormationItemVM>>(value, "LeftFormations");
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00011430 File Offset: 0x0000F630
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00011438 File Offset: 0x0000F638
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleFormationItemVM> RightFormations
		{
			get
			{
				return this._rightFormations;
			}
			set
			{
				if (value != this._rightFormations)
				{
					this._rightFormations = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleFormationItemVM>>(value, "RightFormations");
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00011456 File Offset: 0x0000F656
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0001145E File Offset: 0x0000F65E
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleHeroItemVM> UnassignedHeroes
		{
			get
			{
				return this._unassignedHeroes;
			}
			set
			{
				if (value != this._unassignedHeroes)
				{
					this._unassignedHeroes = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleHeroItemVM>>(value, "UnassignedHeroes");
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0001147C File Offset: 0x0000F67C
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00011484 File Offset: 0x0000F684
		[DataSourceProperty]
		public MBBindingList<NavalOrderOfBattleShipItemVM> UnassignedShips
		{
			get
			{
				return this._unassignedShips;
			}
			set
			{
				if (value != this._unassignedShips)
				{
					this._unassignedShips = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalOrderOfBattleShipItemVM>>(value, "UnassignedShips");
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000114A2 File Offset: 0x0000F6A2
		// (set) Token: 0x06000351 RID: 849 RVA: 0x000114AA File Offset: 0x0000F6AA
		[DataSourceProperty]
		public bool AreHotkeysEnabled
		{
			get
			{
				return this._areHotkeysEnabled;
			}
			set
			{
				if (value != this._areHotkeysEnabled)
				{
					this._areHotkeysEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreHotkeysEnabled");
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000352 RID: 850 RVA: 0x000114C8 File Offset: 0x0000F6C8
		// (set) Token: 0x06000353 RID: 851 RVA: 0x000114D0 File Offset: 0x0000F6D0
		[DataSourceProperty]
		public bool IsPoolAcceptingHero
		{
			get
			{
				return this._isPoolAcceptingHero;
			}
			set
			{
				if (value != this._isPoolAcceptingHero)
				{
					this._isPoolAcceptingHero = value;
					base.OnPropertyChangedWithValue(value, "IsPoolAcceptingHero");
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000354 RID: 852 RVA: 0x000114EE File Offset: 0x0000F6EE
		// (set) Token: 0x06000355 RID: 853 RVA: 0x000114F6 File Offset: 0x0000F6F6
		[DataSourceProperty]
		public bool IsPoolAcceptingShip
		{
			get
			{
				return this._isPoolAcceptingShip;
			}
			set
			{
				if (value != this._isPoolAcceptingShip)
				{
					this._isPoolAcceptingShip = value;
					base.OnPropertyChangedWithValue(value, "IsPoolAcceptingShip");
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00011514 File Offset: 0x0000F714
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0001151C File Offset: 0x0000F71C
		[DataSourceProperty]
		public HintViewModel CanStartHint
		{
			get
			{
				return this._canStartHint;
			}
			set
			{
				if (value != this._canStartHint)
				{
					this._canStartHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CanStartHint");
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0001153A File Offset: 0x0000F73A
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00011542 File Offset: 0x0000F742
		[DataSourceProperty]
		public bool CanToggleHeroOrShipSelection
		{
			get
			{
				return this._canToggleHeroOrShipSelection;
			}
			set
			{
				if (value != this._canToggleHeroOrShipSelection)
				{
					this._canToggleHeroOrShipSelection = value;
					base.OnPropertyChangedWithValue(value, "CanToggleHeroOrShipSelection");
				}
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00011560 File Offset: 0x0000F760
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0001156F File Offset: 0x0000F76F
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0001157E File Offset: 0x0000F77E
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00011586 File Offset: 0x0000F786
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600035E RID: 862 RVA: 0x000115A4 File Offset: 0x0000F7A4
		// (set) Token: 0x0600035F RID: 863 RVA: 0x000115AC File Offset: 0x0000F7AC
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x04000122 RID: 290
		private readonly MBList<NavalOrderOfBattleFormationItemVM> _allFormations;

		// Token: 0x04000123 RID: 291
		private readonly List<NavalOrderOfBattleHeroItemVM> _allHeroes;

		// Token: 0x04000124 RID: 292
		private readonly List<NavalOrderOfBattleShipItemVM> _allShips;

		// Token: 0x04000127 RID: 295
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000128 RID: 296
		private NavalDeploymentMissionController _navalDeploymentController;

		// Token: 0x04000129 RID: 297
		private OrderController _orderController;

		// Token: 0x0400012A RID: 298
		private NavalOrderOfBattleCampaignBehavior _navalOrderOfBattleCampaignBehavior;

		// Token: 0x0400012B RID: 299
		private AssignPlayerRoleInTeamMissionController _assignPlayerRoleInTeamMissioncontroller;

		// Token: 0x0400012C RID: 300
		private readonly Action<NavalOrderOfBattleFormationItemVM> _onFormationSelected;

		// Token: 0x0400012D RID: 301
		private readonly Action _clearFormationSelection;

		// Token: 0x0400012E RID: 302
		private readonly Action _onAutoDeploy;

		// Token: 0x0400012F RID: 303
		private readonly Action _onBeginMission;

		// Token: 0x04000130 RID: 304
		private readonly Mission _mission;

		// Token: 0x04000131 RID: 305
		private readonly TextObject _formationsDisabledHintGeneral = new TextObject("{=ZixS1b4u}You're not leading this battle.", null);

		// Token: 0x04000132 RID: 306
		private readonly TextObject _formationsDisabledHintAllies = new TextObject("{=O4n4SAqo}Formation is reserved for allied parties.", null);

		// Token: 0x04000133 RID: 307
		private readonly TextObject _formationsDisabledHintSkills = new TextObject("{=Vs5NavCd}You do not have enough skills/perks for this formation.", null);

		// Token: 0x04000134 RID: 308
		private readonly TextObject _formationsDisabledHintShips = new TextObject("{=bID6axoH}You do not have enough ships for this formation.", null);

		// Token: 0x04000135 RID: 309
		private bool _finalizeInitializationOnNextUpdate;

		// Token: 0x04000136 RID: 310
		private bool _isLoadingConfigurationAgents;

		// Token: 0x04000137 RID: 311
		private bool _isEnabled;

		// Token: 0x04000138 RID: 312
		private bool _isAssignmentDirty;

		// Token: 0x04000139 RID: 313
		private bool _canStartMission;

		// Token: 0x0400013A RID: 314
		private bool _isPlayerGeneral;

		// Token: 0x0400013B RID: 315
		private bool _areCameraControlsEnabled;

		// Token: 0x0400013C RID: 316
		private bool _hasSelectedHero;

		// Token: 0x0400013D RID: 317
		private bool _hasSelectedShip;

		// Token: 0x0400013E RID: 318
		private string _beginMissionText;

		// Token: 0x0400013F RID: 319
		private string _autoDeployText;

		// Token: 0x04000140 RID: 320
		private NavalOrderOfBattleShipItemVM _selectedShip;

		// Token: 0x04000141 RID: 321
		private NavalOrderOfBattleHeroItemVM _selectedHero;

		// Token: 0x04000142 RID: 322
		private MBBindingList<NavalOrderOfBattleFormationItemVM> _leftFormations;

		// Token: 0x04000143 RID: 323
		private MBBindingList<NavalOrderOfBattleFormationItemVM> _rightFormations;

		// Token: 0x04000144 RID: 324
		private MBBindingList<NavalOrderOfBattleHeroItemVM> _unassignedHeroes;

		// Token: 0x04000145 RID: 325
		private MBBindingList<NavalOrderOfBattleShipItemVM> _unassignedShips;

		// Token: 0x04000146 RID: 326
		private bool _areHotkeysEnabled;

		// Token: 0x04000147 RID: 327
		private bool _isPoolAcceptingHero;

		// Token: 0x04000148 RID: 328
		private bool _isPoolAcceptingShip;

		// Token: 0x04000149 RID: 329
		private HintViewModel _canStartHint;

		// Token: 0x0400014A RID: 330
		private bool _canToggleHeroOrShipSelection;

		// Token: 0x0400014B RID: 331
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400014C RID: 332
		private InputKeyItemVM _resetInputKey;
	}
}
