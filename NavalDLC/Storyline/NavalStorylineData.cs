using System;
using Helpers;
using NavalDLC.Storyline.CampaignBehaviors;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002D RID: 45
	public class NavalStorylineData
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00013447 File Offset: 0x00011647
		public static Hero Naukos
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._naukos;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00013458 File Offset: 0x00011658
		public static Hero Gangradir
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._gangradir;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00013469 File Offset: 0x00011669
		public static Hero Valmissa
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._valmissa;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0001347A File Offset: 0x0001167A
		public static Hero Bjolgur
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._bjolgur;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0001348B File Offset: 0x0001168B
		public static Hero Purig
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._purig;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0001349C File Offset: 0x0001169C
		public static Hero Lahar
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._lahar;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600028D RID: 653 RVA: 0x000134AD File Offset: 0x000116AD
		public static Hero EmiraAlFahda
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._emiraAlFahda;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600028E RID: 654 RVA: 0x000134BE File Offset: 0x000116BE
		public static Hero Prusas
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._prusas;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600028F RID: 655 RVA: 0x000134CF File Offset: 0x000116CF
		public static Settlement HomeSettlement
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._homeSettlement;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000290 RID: 656 RVA: 0x000134E0 File Offset: 0x000116E0
		public static Settlement Act3Quest1TargetSettlement
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._act3Quest1TargetSettlement;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000134F1 File Offset: 0x000116F1
		public static Settlement Act3Quest2TargetSettlement
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._act3Quest2TargetSettlement;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00013502 File Offset: 0x00011702
		public static Settlement Act3Quest3TargetSettlement
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._act3Quest3TargetSettlement;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00013513 File Offset: 0x00011713
		public static Settlement Act3Quest4TargetSettlement
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._act3Quest4TargetSettlement;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00013524 File Offset: 0x00011724
		public static Banner CorsairBanner
		{
			get
			{
				return NavalDLCManager.Instance.NavalStorylineData._corsairBanner;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00013538 File Offset: 0x00011738
		public void Initialize()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				this.CacheNavalStorylineSettlements();
				this.CreateStorylineHero("naval_storyline_naukos", out this._naukos);
				this.CreateStorylineHero("naval_storyline_gangradir", out this._gangradir);
				this.CreateStorylineHero("naval_storyline_valmissa", out this._valmissa);
				this.CreateStorylineHero("naval_storyline_bjolgur", out this._bjolgur);
				this.CreateStorylineHero("naval_storyline_northerner", out this._purig);
				this.CreateStorylineHero("naval_storyline_lahar", out this._lahar);
				this.CreateStorylineHero("naval_storyline_emira_al_fahda", out this._emiraAlFahda);
				this.CreateStorylineHero("naval_storyline_crusas", out this._prusas);
				this._corsairBanner = new Banner("11.97.166.1528.1528.764.764.1.0.0.500.35.171.555.555.764.764.0.0.0.167.35.171.350.350.764.764.0.0.0");
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x000135F0 File Offset: 0x000117F0
		private void CacheNavalStorylineSettlements()
		{
			this._homeSettlement = Settlement.Find("town_V8");
			this._act3Quest1TargetSettlement = Settlement.Find("town_N1");
			this._act3Quest2TargetSettlement = Settlement.Find("town_A1");
			this._act3Quest3TargetSettlement = Settlement.Find("town_S3");
			this._act3Quest4TargetSettlement = Settlement.Find("town_V7");
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00013650 File Offset: 0x00011850
		private void CreateStorylineHero(string stringId, out Hero hero)
		{
			hero = Campaign.Current.CampaignObjectManager.Find<Hero>(stringId);
			if (hero == null)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(stringId);
				HeroCreator.CreateBasicHero(stringId, @object, ref hero, true);
				hero.SetName(@object.Name, @object.Name);
				CampaignTime randomBirthDayForAge = HeroHelper.GetRandomBirthDayForAge(@object.Age);
				hero.SetBirthDay(randomBirthDayForAge);
				hero.SetNewOccupation(31);
				if (@object.Culture.StringId == "aserai")
				{
					hero.BornSettlement = NavalStorylineData.Act3Quest2TargetSettlement;
				}
				else
				{
					hero.BornSettlement = NavalStorylineData.HomeSettlement;
				}
			}
			hero.CharacterObject.SetTransferableInPartyScreen(false);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x000136F8 File Offset: 0x000118F8
		public static bool IsNavalStorylineHero(Hero hero)
		{
			return hero == NavalStorylineData.Gangradir || hero == NavalStorylineData.Valmissa || hero == NavalStorylineData.Purig || hero == NavalStorylineData.Bjolgur || hero == NavalStorylineData.Naukos || hero == NavalStorylineData.Lahar || hero == NavalStorylineData.EmiraAlFahda || hero == NavalStorylineData.Prusas;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00013747 File Offset: 0x00011947
		public static void StartNavalStoryline()
		{
			new InquireAtOstican().StartQuest();
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00013753 File Offset: 0x00011953
		public static bool IsStorylineActivationPossible()
		{
			return !Campaign.Current.IsMainHeroDisguised && MobileParty.MainParty.Army == null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00013770 File Offset: 0x00011970
		public static void ActivateNavalStoryline()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			if (campaignBehavior != null && !campaignBehavior.IsNavalStorylineActive())
			{
				campaignBehavior.ChangeNavalStorylineActivity(true);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0001379C File Offset: 0x0001199C
		public static void DeactivateNavalStoryline()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			if (campaignBehavior != null && campaignBehavior.IsNavalStorylineActive())
			{
				campaignBehavior.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000137C8 File Offset: 0x000119C8
		public static bool IsMainPartyAllowed()
		{
			SettlementAccessModel.AccessDetails accessDetails;
			Campaign.Current.Models.SettlementAccessModel.CanMainHeroEnterSettlement(Settlement.CurrentSettlement, ref accessDetails);
			return accessDetails.AccessLevel == 2 && !Clan.PlayerClan.MapFaction.IsAtWarWith(Settlement.CurrentSettlement.MapFaction) && (Settlement.CurrentSettlement.SiegeEvent == null || (!Settlement.CurrentSettlement.SiegeEvent.IsBlockadeActive && MobileParty.MainParty.HasNavalNavigationCapability));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00013844 File Offset: 0x00011A44
		public static bool IsTutorialSkipped()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			return campaignBehavior != null && campaignBehavior.IsTutorialSkipped();
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00013868 File Offset: 0x00011A68
		public static bool IsNavalStoryLineActive()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			return campaignBehavior != null && campaignBehavior.IsNavalStorylineActive();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0001388C File Offset: 0x00011A8C
		public static bool HasCompletedLast(NavalStorylineData.NavalStorylineStage stage)
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			return campaignBehavior != null && stage == campaignBehavior.GetNavalStorylineStage();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000138B4 File Offset: 0x00011AB4
		public static NavalStorylineData.NavalStorylineStage GetStorylineStage()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			if (campaignBehavior != null)
			{
				return campaignBehavior.GetNavalStorylineStage();
			}
			return NavalStorylineData.NavalStorylineStage.None;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000138D8 File Offset: 0x00011AD8
		public static bool IsNavalStorylineCanceled()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			return campaignBehavior == null || campaignBehavior.GetIsNavalStorylineCanceled();
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000138FC File Offset: 0x00011AFC
		public static void OnStorylineProgress(NavalStorylineQuestBase navalQuest)
		{
			NavalStorylineData.ActivateNavalStoryline();
			NavalStorylineData.FadeToBlack();
			if (navalQuest.Template != null)
			{
				MobileParty.MainParty.InitializeMobilePartyAtPosition(navalQuest.Template, MobileParty.MainParty.Position);
				foreach (Ship ship in MobileParty.MainParty.Ships)
				{
					ship.IsTradeable = false;
					ship.IsUsedByQuest = true;
				}
			}
			NavalStorylineData.AddGangradirToMainParty();
			NavalStorylineData.GiveProvisionsToPlayer();
			MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
			PlayerEncounter.Finish(true);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000139A8 File Offset: 0x00011BA8
		private static void GiveProvisionsToPlayer()
		{
			NavalStorylineCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineCampaignBehavior>();
			if (campaignBehavior == null)
			{
				return;
			}
			campaignBehavior.GiveProvisionsToPlayer();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x000139BE File Offset: 0x00011BBE
		public static void AddGangradirToMainParty()
		{
			NavalStorylineData.Gangradir.Heal(NavalStorylineData.Gangradir.MaxHitPoints, false);
			MobileParty.MainParty.MemberRoster.AddToCounts(NavalStorylineData.Gangradir.CharacterObject, 1, false, 0, 0, true, -1);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000139F8 File Offset: 0x00011BF8
		public static void TeleportMainHeroAndGangradirBackToBase()
		{
			NavalStorylineData.FadeToBlack();
			if (MobileParty.MainParty.CurrentSettlement != NavalStorylineData.HomeSettlement)
			{
				MobileParty.MainParty.Position = (MobileParty.MainParty.HasNavalNavigationCapability ? NavalStorylineData.HomeSettlement.PortPosition : NavalStorylineData.HomeSettlement.GatePosition);
				MobileParty.MainParty.IsCurrentlyAtSea = MobileParty.MainParty.HasNavalNavigationCapability;
				if (PlayerEncounter.Current != null)
				{
					PlayerEncounter.Finish(true);
				}
				if (MobileParty.MainParty.IsInRaftState)
				{
					RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
				}
				if (Hero.MainHero.IsPrisoner)
				{
					EndCaptivityAction.ApplyByReleasedAfterBattle(Hero.MainHero);
				}
				if (MobileParty.MainParty.Anchor.IsValid)
				{
					MobileParty.MainParty.Anchor.SetPosition(new CampaignVec2(Vec2.Invalid, false));
				}
				EncounterManager.StartSettlementEncounter(MobileParty.MainParty, NavalStorylineData.HomeSettlement);
			}
			NavalStorylineData.Gangradir.Heal(NavalStorylineData.Gangradir.MaxHitPoints, false);
			EnterSettlementAction.ApplyForCharacterOnly(NavalStorylineData.Gangradir, NavalStorylineData.HomeSettlement);
			GameMenu.ActivateGameMenu("naval_storyline_outside_town");
			MobileParty.MainParty.SetMoveModeHold();
			MapState mapState;
			if ((mapState = (GameStateManager.Current.ActiveState as MapState)) != null)
			{
				mapState.Handler.TeleportCameraToMainParty();
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00013B28 File Offset: 0x00011D28
		private static void FadeToBlack()
		{
			MapState mapState;
			if ((mapState = (Game.Current.GameStateManager.ActiveState as MapState)) != null)
			{
				mapState.OnFadeInAndOut(0.1f, 0.5f, 0.35f);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00013B64 File Offset: 0x00011D64
		public static MissionInitializerRecord GetNavalMissionInitializerTemplate(string sceneName)
		{
			MissionInitializerRecord result;
			result..ctor(sceneName);
			result.DamageToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
			result.DamageFromPlayerToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
			result.DecalAtlasGroup = 2;
			return result;
		}

		// Token: 0x040001B3 RID: 435
		private const string NaukosStringId = "naval_storyline_naukos";

		// Token: 0x040001B4 RID: 436
		private const string GangradirStringId = "naval_storyline_gangradir";

		// Token: 0x040001B5 RID: 437
		private const string ValmissaStringId = "naval_storyline_valmissa";

		// Token: 0x040001B6 RID: 438
		private const string BjolgurStringId = "naval_storyline_bjolgur";

		// Token: 0x040001B7 RID: 439
		private const string PurigStringId = "naval_storyline_northerner";

		// Token: 0x040001B8 RID: 440
		private const string EmiraAlFahdaStringId = "naval_storyline_emira_al_fahda";

		// Token: 0x040001B9 RID: 441
		private const string LaharStringId = "naval_storyline_lahar";

		// Token: 0x040001BA RID: 442
		private const string PrusasStringId = "naval_storyline_crusas";

		// Token: 0x040001BB RID: 443
		public const string NavalStoryLineOutOfTownMenuId = "naval_storyline_outside_town";

		// Token: 0x040001BC RID: 444
		public const string NavalStoryLineEncounterBlockingMenuId = "naval_storyline_encounter_blocking";

		// Token: 0x040001BD RID: 445
		public const string NavalStoryLineVirtualPortMenuId = "naval_storyline_virtualport";

		// Token: 0x040001BE RID: 446
		public const string NavalStoryLineEncounterMeetingMenuId = "naval_storyline_encounter_meeting";

		// Token: 0x040001BF RID: 447
		public const string NavalStoryLineEncounterMenuId = "naval_storyline_encounter";

		// Token: 0x040001C0 RID: 448
		public const string NavalStoryLineJoinEncounterMenuId = "naval_storyline_join_encounter";

		// Token: 0x040001C1 RID: 449
		private const string HomeSettlementStringId = "town_V8";

		// Token: 0x040001C2 RID: 450
		private const string Act3Quest1TargetSettlementStringId = "town_N1";

		// Token: 0x040001C3 RID: 451
		private const string Act3Quest2TargetSettlementStringId = "town_A1";

		// Token: 0x040001C4 RID: 452
		private const string Act3Quest3TargetSettlementStringId = "town_S3";

		// Token: 0x040001C5 RID: 453
		private const string Act3Quest4TargetSettlementStringId = "town_V7";

		// Token: 0x040001C6 RID: 454
		public const string GunnarsVillageStringId = "castle_village_N7_2";

		// Token: 0x040001C7 RID: 455
		public const string InquireAtOsticanCharacterSpawnPointTag = "sp_storyline_npc";

		// Token: 0x040001C8 RID: 456
		private Hero _naukos;

		// Token: 0x040001C9 RID: 457
		private Hero _gangradir;

		// Token: 0x040001CA RID: 458
		private Hero _valmissa;

		// Token: 0x040001CB RID: 459
		private Hero _bjolgur;

		// Token: 0x040001CC RID: 460
		private Hero _purig;

		// Token: 0x040001CD RID: 461
		private Hero _lahar;

		// Token: 0x040001CE RID: 462
		private Hero _emiraAlFahda;

		// Token: 0x040001CF RID: 463
		private Hero _prusas;

		// Token: 0x040001D0 RID: 464
		private Banner _corsairBanner;

		// Token: 0x040001D1 RID: 465
		private Settlement _homeSettlement;

		// Token: 0x040001D2 RID: 466
		private Settlement _act3Quest1TargetSettlement;

		// Token: 0x040001D3 RID: 467
		private Settlement _act3Quest2TargetSettlement;

		// Token: 0x040001D4 RID: 468
		private Settlement _act3Quest3TargetSettlement;

		// Token: 0x040001D5 RID: 469
		private Settlement _act3Quest4TargetSettlement;

		// Token: 0x0200018B RID: 395
		public enum NavalStorylineStage
		{
			// Token: 0x04000BC4 RID: 3012
			None = -1,
			// Token: 0x04000BC5 RID: 3013
			Act1,
			// Token: 0x04000BC6 RID: 3014
			Act2,
			// Token: 0x04000BC7 RID: 3015
			Act3Quest1,
			// Token: 0x04000BC8 RID: 3016
			Act3Quest2,
			// Token: 0x04000BC9 RID: 3017
			Act3SpeakToSailors,
			// Token: 0x04000BCA RID: 3018
			Act3Quest4,
			// Token: 0x04000BCB RID: 3019
			Act3Quest5,
			// Token: 0x04000BCC RID: 3020
			Act3SpeakToGunnarAndSister
		}
	}
}
