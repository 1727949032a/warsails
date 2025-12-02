using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000026 RID: 38
	public class NavalOrderOfBattleHeroItemVM : ViewModel
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		public NavalOrderOfBattleHeroItemVM(IAgentOriginBase agentOrigin, Action<NavalOrderOfBattleHeroItemVM, bool> onSelected, Func<NavalOrderOfBattleHeroItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfHero)
		{
			this._onSelected = onSelected;
			this._findFormationOfHero = findFormationOfHero;
			this.AgentOrigin = agentOrigin;
			this.ImageIdentifier = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(agentOrigin.Troop));
			this.IsMainHero = agentOrigin.Troop.IsPlayerCharacter;
			this.Tooltip = new BasicTooltipViewModel(() => this._cachedTooltipProperties);
			this.RefreshValues();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000E58C File Offset: 0x0000C78C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._cachedTooltipProperties = this.GetTooltip();
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000E5A0 File Offset: 0x0000C7A0
		public void ExecuteSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, true);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000E5BC File Offset: 0x0000C7BC
		public void ExecuteToggleSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, !this.IsSelected);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		public void ExecuteDeselect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleHeroItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, false);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000E5FC File Offset: 0x0000C7FC
		private List<TooltipProperty> GetTooltip()
		{
			CharacterObject characterObject = this.AgentOrigin.Troop as CharacterObject;
			Hero hero = (characterObject != null) ? characterObject.HeroObject : null;
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(((hero != null) ? hero.Name.ToString() : null) ?? this.AgentOrigin.Troop.Name.ToString(), string.Empty, 0, false, 4096)
			};
			if (this.IsMainHero)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=9y7LtTLf}Main hero is always assigned to the first formation.", null).ToString(), 0, false, 0));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0));
			}
			else if (this.IsDisabled)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=3XlyBbSE}You cannot move heroes when you are not the general.", null).ToString(), 0, false, 0));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0));
			}
			if (((hero != null) ? hero.PartyBelongedTo : null) != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_party", null).ToString(), hero.PartyBelongedTo.Name.ToString(), 0, false, 0));
			}
			if (hero != null)
			{
				foreach (SkillObject skillObject in Skills.All)
				{
					if (skillObject.StringId == "Mariner" || skillObject.StringId == "Boatswain" || skillObject.StringId == "Shipmaster")
					{
						list.Add(new TooltipProperty(skillObject.Name.ToString(), hero.GetSkillValue(skillObject).ToString(), 0, false, 0)
						{
							OnlyShowWhenNotExtended = true
						});
					}
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 1024)
				{
					OnlyShowWhenNotExtended = true
				});
				List<PerkObject> first;
				float captainRatingForTroopUsages = Campaign.Current.Models.BattleCaptainModel.GetCaptainRatingForTroopUsages(hero, FormationClassExtensions.GetTroopUsageFlags(0), ref first);
				List<PerkObject> second;
				float captainRatingForTroopUsages2 = Campaign.Current.Models.BattleCaptainModel.GetCaptainRatingForTroopUsages(hero, FormationClassExtensions.GetTroopUsageFlags(1), ref second);
				list.Add(new TooltipProperty(this._infantryInfluenceText.ToString(), ((int)(captainRatingForTroopUsages * 100f)).ToString(), 0, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(this._rangedInfluenceText.ToString(), ((int)(captainRatingForTroopUsages2 * 100f)).ToString(), 0, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
				List<PerkObject> list2 = first.Union(second).ToList<PerkObject>();
				list2.Sort(this._perkComparer);
				if (list2.Count != 0)
				{
					list.Add(new TooltipProperty(this._captainPerksText.ToString(), string.Empty, 0, true, 4096));
					using (List<PerkObject>.Enumerator enumerator2 = list2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							PerkObject perkObject = enumerator2.Current;
							if (perkObject.PrimaryRole == 13 || perkObject.SecondaryRole == 13)
							{
								TextObject textObject = (perkObject.PrimaryRole == 13) ? perkObject.PrimaryDescription : perkObject.SecondaryDescription;
								string genericImageText = HyperlinkTexts.GetGenericImageText(CampaignUIHelper.GetSkillMeshId(perkObject.Skill, true), 2);
								this._perkDefinitionText.SetTextVariable("PERK_NAME", perkObject.Name).SetTextVariable("SKILL", genericImageText).SetTextVariable("SKILL_LEVEL", perkObject.RequiredSkillValue, 2);
								list.Add(new TooltipProperty(this._perkDefinitionText.ToString(), textObject.ToString(), 0, true, 0));
							}
						}
						goto IL_3EA;
					}
				}
				list.Add(new TooltipProperty(this._noPerksText.ToString(), string.Empty, 0, true, 0));
				IL_3EA:
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", GameKeyTextExtensions.GetHotKeyGameText(Game.Current.GameTextManager, "MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, 0)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000EA94 File Offset: 0x0000CC94
		public bool GetCanBeUnassignedOrMoved()
		{
			return !this.IsDisabled && !this.IsMainHero;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000EAAC File Offset: 0x0000CCAC
		private bool FormationHasNonPlayerFlagship()
		{
			Func<NavalOrderOfBattleHeroItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfHero = this._findFormationOfHero;
			NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM;
			if (findFormationOfHero == null)
			{
				navalOrderOfBattleShipItemVM = null;
			}
			else
			{
				NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = findFormationOfHero(this);
				navalOrderOfBattleShipItemVM = ((navalOrderOfBattleFormationItemVM != null) ? navalOrderOfBattleFormationItemVM.Ship : null);
			}
			NavalOrderOfBattleShipItemVM navalOrderOfBattleShipItemVM2 = navalOrderOfBattleShipItemVM;
			Ship ship = ((navalOrderOfBattleShipItemVM2 != null) ? navalOrderOfBattleShipItemVM2.ShipOrigin : null) as Ship;
			object obj;
			if (ship == null)
			{
				obj = null;
			}
			else
			{
				PartyBase owner = ship.Owner;
				obj = ((owner != null) ? owner.MobileParty : null);
			}
			object obj2 = obj;
			return (obj2 == null || !obj2.IsMainParty) && navalOrderOfBattleShipItemVM2 != null && navalOrderOfBattleShipItemVM2.IsFlagship;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000EB1D File Offset: 0x0000CD1D
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000EB25 File Offset: 0x0000CD25
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000EB43 File Offset: 0x0000CD43
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000EB4B File Offset: 0x0000CD4B
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000EB69 File Offset: 0x0000CD69
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000EB71 File Offset: 0x0000CD71
		[DataSourceProperty]
		public bool IsMainHero
		{
			get
			{
				return this._isMainHero;
			}
			set
			{
				if (value != this._isMainHero)
				{
					this._isMainHero = value;
					base.OnPropertyChangedWithValue(value, "IsMainHero");
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000EB8F File Offset: 0x0000CD8F
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000EB97 File Offset: 0x0000CD97
		[DataSourceProperty]
		public CharacterImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				if (value != this._imageIdentifier)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000EBB5 File Offset: 0x0000CDB5
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000EBBD File Offset: 0x0000CDBD
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x040000FF RID: 255
		public readonly IAgentOriginBase AgentOrigin;

		// Token: 0x04000100 RID: 256
		private readonly Action<NavalOrderOfBattleHeroItemVM, bool> _onSelected;

		// Token: 0x04000101 RID: 257
		private readonly Func<NavalOrderOfBattleHeroItemVM, NavalOrderOfBattleFormationItemVM> _findFormationOfHero;

		// Token: 0x04000102 RID: 258
		private List<TooltipProperty> _cachedTooltipProperties;

		// Token: 0x04000103 RID: 259
		private readonly TextObject _perkDefinitionText = new TextObject("{=jCdZY3i4}{PERK_NAME} ({SKILL_LEVEL} - {SKILL})", null);

		// Token: 0x04000104 RID: 260
		private readonly TextObject _captainPerksText = new TextObject("{=pgXuyHxH}Captain Perks", null);

		// Token: 0x04000105 RID: 261
		private readonly TextObject _infantryInfluenceText = new TextObject("{=SSLUHH6j}Infantry Influence", null);

		// Token: 0x04000106 RID: 262
		private readonly TextObject _rangedInfluenceText = new TextObject("{=0DMM0agr}Ranged Influence", null);

		// Token: 0x04000107 RID: 263
		private readonly TextObject _noPerksText = new TextObject("{=7yaDnyKb}There is no additional perk influence.", null);

		// Token: 0x04000108 RID: 264
		private readonly PerkObjectComparer _perkComparer = new PerkObjectComparer();

		// Token: 0x04000109 RID: 265
		private bool _isDisabled;

		// Token: 0x0400010A RID: 266
		private bool _isSelected;

		// Token: 0x0400010B RID: 267
		private bool _isMainHero;

		// Token: 0x0400010C RID: 268
		private CharacterImageIdentifierVM _imageIdentifier;

		// Token: 0x0400010D RID: 269
		private BasicTooltipViewModel _tooltip;
	}
}
