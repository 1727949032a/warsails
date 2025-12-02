using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200014A RID: 330
	public class NavalCharacterCreationCampaignBehavior : CampaignBehaviorBase, ICharacterCreationContentHandler
	{
		// Token: 0x060014F3 RID: 5363 RVA: 0x0008DD8C File Offset: 0x0008BF8C
		private string GetMotherEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId)
		{
			string str;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, ref str);
			return "mother_char_creation_" + str + "_" + cultureId;
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0008DDBC File Offset: 0x0008BFBC
		private string GetFatherEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId)
		{
			string str;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, ref str);
			return "father_char_creation_" + str + "_" + cultureId;
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x0008DDEC File Offset: 0x0008BFEC
		private string GetPlayerEquipmentId(CharacterCreationManager characterCreationManager, string occupationType, string cultureId, bool isFemale)
		{
			string text;
			characterCreationManager.CharacterCreationContent.TryGetEquipmentToUse(occupationType, ref text);
			return string.Concat(new string[]
			{
				"player_char_creation_",
				cultureId,
				"_",
				text,
				"_",
				isFemale ? "f" : "m"
			});
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x0008DE46 File Offset: 0x0008C046
		public override void RegisterEvents()
		{
			CampaignEvents.OnCharacterCreationInitializedEvent.AddNonSerializedListener(this, new Action<CharacterCreationManager>(this.OnCharacterCreationInitialized));
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x0008DE5F File Offset: 0x0008C05F
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0008DE64 File Offset: 0x0008C064
		private void OnCharacterCreationInitialized(CharacterCreationManager characterCreationManager)
		{
			this._focusToAdd = characterCreationManager.CharacterCreationContent.FocusToAdd;
			this._skillLevelToAdd = characterCreationManager.CharacterCreationContent.SkillLevelToAdd;
			this._attributeLevelToAdd = characterCreationManager.CharacterCreationContent.AttributeLevelToAdd;
			characterCreationManager.CharacterCreationContent.DefaultSelectedTitleType = "guard";
			characterCreationManager.RegisterCharacterCreationContentHandler(this, 1000);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0008DEC0 File Offset: 0x0008C0C0
		void ICharacterCreationContentHandler.InitializeContent(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.AddEquipmentToUseGetter(delegate(string occupationId, out string equipmentId)
			{
				return this._occupationToEquipmentMapping.TryGetValue(occupationId, out equipmentId);
			});
			this.InitializeCharacterCreationCultures(characterCreationManager);
			this.InitializeData(characterCreationManager);
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0008DEE7 File Offset: 0x0008C0E7
		void ICharacterCreationContentHandler.AfterInitializeContent(CharacterCreationManager characterCreationManager)
		{
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0008DEE9 File Offset: 0x0008C0E9
		void ICharacterCreationContentHandler.OnStageCompleted(CharacterCreationStageBase stage)
		{
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x0008DEEB File Offset: 0x0008C0EB
		void ICharacterCreationContentHandler.OnCharacterCreationFinalize(CharacterCreationManager characterCreationManager)
		{
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0008DEED File Offset: 0x0008C0ED
		public void InitializeCharacterCreationCultures(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.AddCharacterCreationCulture(Game.Current.ObjectManager.GetObject<CultureObject>("nord"), 1, 10);
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0008DF14 File Offset: 0x0008C114
		public void InitializeData(CharacterCreationManager characterCreationManager)
		{
			this.AddVlandiaParentMenuOptions(characterCreationManager);
			this.AddSturgiaParentMenuOptions(characterCreationManager);
			this.AddAseraiParentMenuOptions(characterCreationManager);
			this.AddBattaniaParentMenuOptions(characterCreationManager);
			this.AddKhuzaitParentMenuOptions(characterCreationManager);
			this.AddEmpireParentMenuOptions(characterCreationManager);
			this.AddNordParentMenuOptions(characterCreationManager);
			this.AddEarlyChildhoodMenuOptions(characterCreationManager);
			this.AddEducationMenuOptions(characterCreationManager);
			this.AddYouthMenuOptions(characterCreationManager);
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0008DF68 File Offset: 0x0008C168
		private void AddVlandiaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("vlandia_coastal_fisherman_option", new TextObject("{=MPaZbhRc}Coastal fisherman", null), new TextObject("{=VBy8WxVw}Your family has been fishing these waters for generations, struggling to make a living off the unpredictable sea. You grew up mending nets, hauling in catches, and dreaming of a life beyond the constant struggle for survival.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetVlandiaCoastalFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.VlandiaCoastalFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.VlandiaCoastalFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("vlandia_dockers_option", new TextObject("{=rsUCF3H8}Dockers", null), new TextObject("{=OyIKF2r6}Your family toiled on the docks, their hands calloused from hauling the endless flow of goods from the sea. A vital but often thankless task that kept Vlandia's ports alive. You learned the rhythm of the tides and the languages of foreign sailors before you learned to read.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetVlandiaDockersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.VlandiaDockersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetVlandiaDockersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0008E01C File Offset: 0x0008C21C
		private void GetVlandiaCoastalFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0008E070 File Offset: 0x0008C270
		private bool VlandiaCoastalFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia";
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x0008E08C File Offset: 0x0008C28C
		private void VlandiaCoastalFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_vlandia_fisherman_mother";
			string fatherAnimation = "act_character_creation_vlandia_fisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_fisherman_mother");
					narrativeMenuCharacter.SetLeftHandItem("fishnet_char_creation");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_fisherman_father");
					narrativeMenuCharacter.SetRightHandItem("fishing_rod_s");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0008E1C8 File Offset: 0x0008C3C8
		private void GetVlandiaDockersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Athletics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0008E21C File Offset: 0x0008C41C
		private bool VlandiaDockersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia";
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x0008E238 File Offset: 0x0008C438
		private void GetVlandiaDockersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_vlandia_dockers_mother";
			string fatherAnimation = "act_character_creation_vlandia_dockers_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_dockers_mother");
					narrativeMenuCharacter.SetRightHandItem("sack_s");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_vlandia_dockers_father");
					narrativeMenuCharacter.SetRightHandItem("sack");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x0008E374 File Offset: 0x0008C574
		private void AddSturgiaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("sturgia_river_fisherman_option", new TextObject("{=iuAi8rZ4}River Fisherman", null), new TextObject("{=gpNBMzW8}Your family lived by the water, skilled in casting nets, setting lines, and mending the wear and tear of daily fishing. You understood the currents, the seasons of the fish, and the importance of a good catch for your community. Life was dictated by the river's flow and its bounty.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetSturgiaRiverFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.SturgiaRiverFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetSturgiaRiverFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("sturgia_shipbuilders_option", new TextObject("{=V0GSUvaU}Shipbuilders", null), new TextObject("{=9XmQrI23}Your family builded longships for the Sturgian river lords. You grew up amidst the sounds of hammering and the smell of tar, learning the craft of shipbuilding from your father and uncles.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetSturgiaShipbuildersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.SturgiaShipbuildersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetSturgiaShipbuildersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x0008E428 File Offset: 0x0008C628
		private void GetSturgiaRiverFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Throwing
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0008E47C File Offset: 0x0008C67C
		private bool SturgiaRiverFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0008E498 File Offset: 0x0008C698
		private void GetSturgiaRiverFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_sturgia_riverfisherman_mother";
			string fatherAnimation = "act_character_creation_sturgia_riverfisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_riverfisherman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_riverfisherman_father");
					narrativeMenuCharacter.SetLeftHandItem("fishnet");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0008E5C8 File Offset: 0x0008C7C8
		private void GetSturgiaShipbuildersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Engineering
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0008E61C File Offset: 0x0008C81C
		private bool SturgiaShipbuildersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0008E638 File Offset: 0x0008C838
		private void GetSturgiaShipbuildersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_sturgia_shipbuilder_mother";
			string fatherAnimation = "act_character_creation_sturgia_shipbuilder_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_shipbuilder_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_sturgia_shipbuilder_father");
					narrativeMenuCharacter.SetLeftHandItem("blacksmith_hammer");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0008E768 File Offset: 0x0008C968
		private void AddAseraiParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("aserai_ferryman_option", new TextObject("{=PaXaNLrb}Ferryman", null), new TextObject("{=LtOCnEC8}Your family are from a small rural community along a river bank where they operated a small ferry to transport goods and people across the river, connecting rural communities. You learned about boats and ebbs and flows of the river navigation.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetAseraiFerrymanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.AseraiFerrymanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetAseraiFerrymanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("aserai_corsair_traders_option", new TextObject("{=V0IGaFFn}Corsair Traders", null), new TextObject("{=Gl5CFpEM}Raised on Aserai dhows, your father thought you about the trade winds and routes. The ship you were raised in made long and tedious voyages, smuggling silks and spices or ambushing Vlandian ships when profits dwindled.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetAseraiCorsairTradersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.AseraiCorsairTradersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetAseraiCorsairTradersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0008E81C File Offset: 0x0008CA1C
		private void GetAseraiFerrymanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0008E870 File Offset: 0x0008CA70
		private bool AseraiFerrymanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0008E88C File Offset: 0x0008CA8C
		private void GetAseraiFerrymanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_aserai_ferryman_mother";
			string fatherAnimation = "act_character_creation_aserai_ferryman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_aserai_ferryman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_aserai_ferryman_father");
					narrativeMenuCharacter.SetRightHandItem("shovel_right_hand");
				}
			}
			foreach (NarrativeMenuCharacter narrativeMenuCharacter2 in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter2.StringId == "mother_character")
				{
					narrativeMenuCharacter2.SetAnimationId("act_character_creation_aserai_ferryman_mother");
				}
				if (narrativeMenuCharacter2.StringId == "father_character")
				{
					narrativeMenuCharacter2.SetAnimationId("act_character_creation_aserai_ferryman_father");
					narrativeMenuCharacter2.SetRightHandItem("shovel_right_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0008EA48 File Offset: 0x0008CC48
		private void GetAseraiCorsairTradersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				NavalSkills.Mariner
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0008EA9C File Offset: 0x0008CC9C
		private bool AseraiCorsairTradersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0008EAB8 File Offset: 0x0008CCB8
		private void GetAseraiCorsairTradersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_aserai_corsair_trader_mother";
			string fatherAnimation = "act_character_creation_aserai_corsair_trader_father";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0008EB58 File Offset: 0x0008CD58
		private void AddBattaniaParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("battania_currach_sailors_option", new TextObject("{=4zNU0J1S}Currach Sailors", null), new TextObject("{=bnrmJHc6}Your kin braved the lakes and rivers in hide-covered currachs, fishing icy waters and facing the dangers of strong currents and occasional banditry. You grew up learning to navigate the treacherous waters and to defend yourself from those who would prey on the river traffic.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetBattaniaCurrachSailorsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.BattaniaCurrachSailorsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetBattaniaCurrachSailorsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("battania_guardian_of_the_lake_option", new TextObject("{=o7BFw2WW}Guardian of the Lake", null), new TextObject("{=ydyaMa6E}Your kin were part of a group of warriors tasked with maintaining small boats for defense or patrol of vital waterways, protecting it from raiders or invaders. While they weren't around much while you were growing up, you still earned some riverine navigation and combat skills.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetBattaniaGuardianOfTheLakeNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.BattaniaGuardianOfTheLakeNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetBattaniaGuardianOfTheLakeNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0008EC0C File Offset: 0x0008CE0C
		private void GetBattaniaCurrachSailorsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Bow
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0008EC60 File Offset: 0x0008CE60
		private bool BattaniaCurrachSailorsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0008EC7C File Offset: 0x0008CE7C
		private void GetBattaniaCurrachSailorsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_battania_currach_sailors_mother";
			string fatherAnimation = "act_character_creation_battania_currach_sailors_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_currach_sailors_mother");
					narrativeMenuCharacter.SetLeftHandItem("bow");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_currach_sailors_father");
					narrativeMenuCharacter.SetRightHandItem("battle_axe");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0008EDB8 File Offset: 0x0008CFB8
		private void GetBattaniaGuardianOfTheLakeNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.Polearm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0008EE0C File Offset: 0x0008D00C
		private bool BattaniaGuardianOfTheLakeNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0008EE28 File Offset: 0x0008D028
		private void GetBattaniaGuardianOfTheLakeNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_battania_guardian_of_the_lake_mother";
			string fatherAnimation = "act_character_creation_battania_guardian_of_the_lake_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_guardian_of_the_lake_mother");
					narrativeMenuCharacter.SetRightHandItem("javelin_a");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_battania_guardian_of_the_lake_father");
					narrativeMenuCharacter.SetLeftHandItem("heater_shield");
					narrativeMenuCharacter.SetRightHandItem("blacksmith_sword");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0008EF70 File Offset: 0x0008D170
		private void AddKhuzaitParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("khuzait_river_foragers_option", new TextObject("{=fEIzJtSF}River Foragers", null), new TextObject("{=2rNqqZnm}Along the winding veins of a major river that cuts through the steppe, your family carved a life from the water's edge. Using small, makeshift rafts and boats, they developed a keen eye for the river's bounty, gathering specific plants from its banks and fishing in its shallows. From your humble parents, you inherited a deep well of knowledge.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetKhuzaitRiverForagersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.KhuzaitRiverForagersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetKhuzaitRiverForagersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("khuzait_river_traders_option", new TextObject("{=DQQogYtq}River Traders", null), new TextObject("{=enS8isiB}Your family transports goods and people along the river, facing the dangers of strong currents and occasional banditry. You grew up learning to navigate the treacherous waters and to defend yourself from those who would prey on the river traffic.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetKhuzaitRiverTradersNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.KhuzaitRiverTradersNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetKhuzaitRiverTradersNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0008F024 File Offset: 0x0008D224
		private void GetKhuzaitRiverForagersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0008F078 File Offset: 0x0008D278
		private bool KhuzaitRiverForagersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0008F094 File Offset: 0x0008D294
		private void GetKhuzaitRiverForagersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_khuzait_river_foragers_mother";
			string fatherAnimation = "act_character_creation_khuzait_river_foragers_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_father");
					narrativeMenuCharacter.SetLeftHandItem("fish_stick");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0008F1C4 File Offset: 0x0008D3C4
		private void GetKhuzaitRiverTradersNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				NavalSkills.Mariner
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0008F218 File Offset: 0x0008D418
		private bool KhuzaitRiverTradersNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0008F234 File Offset: 0x0008D434
		private void GetKhuzaitRiverTradersNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_khuzait_river_traders_mother";
			string fatherAnimation = "act_character_creation_khuzait_river_traders_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_khuzait_river_foragers_father");
					narrativeMenuCharacter.SetLeftHandItem("stick");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x0008F364 File Offset: 0x0008D564
		private void AddEmpireParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("empire_small_boat_fisherman_option", new TextObject("{=e1aebAAL}Small Boat Fisherman", null), new TextObject("{=nBr0jL3X}Your family inhabited a small, relatively isolated coastal village within the Empire. They foraged along the shoreline for fish using small boats. You grew up with the smell of salt and the rhythm of the tides, learning to navigate close to shore and brave the smaller waves in your sturdy little vessel.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEmpireSmallBoatFishermanNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EmpireSmallBoatFishermanNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetEmpireSmallBoatFishermanNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("empire_imperial_fleet_option", new TextObject("{=LdCQfaUi}Imperial Fleet", null), new TextObject("{=N6o7Gnpz}Your father served in one the Imperial Navy's liburna as a quartermaster. He bought supplies for the crew and basically kept the ship running. He wanted the same path for you so you were schooled in trading and ship maintenance.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEmpireImperialFleetNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EmpireImperialFleetNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetEmpireImperialFleetNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0008F418 File Offset: 0x0008D618
		private void GetEmpireSmallBoatFishermanNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Throwing
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0008F46C File Offset: 0x0008D66C
		private bool EmpireSmallBoatFishermanNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0008F488 File Offset: 0x0008D688
		private void GetEmpireSmallBoatFishermanNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_empire_smallboatfisherman_mother";
			string fatherAnimation = "act_character_creation_empire_smallboatfisherman_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_smallboatfisherman_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_smallboatfisherman_father");
					narrativeMenuCharacter.SetLeftHandItem("hanging_fishes");
					narrativeMenuCharacter.SetRightHandItem("hanging_fishes");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0008F5C4 File Offset: 0x0008D7C4
		private void GetEmpireImperialFleetNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0008F618 File Offset: 0x0008D818
		private bool EmpireImperialFleetNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0008F634 File Offset: 0x0008D834
		private void GetEmpireImperialFleetNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_empire_imperial_fleet_mother";
			string fatherAnimation = "act_character_creation_empire_imperial_fleet_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_imperial_fleet_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_empire_imperial_fleet_father");
					narrativeMenuCharacter.SetRightHandItem("book_right_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0008F764 File Offset: 0x0008D964
		private void AddNordParentMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_parent_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("nord_hersir_option", new TextObject("{=DRC5bTE5}Hersir", null), new TextObject("{=w3AI4lwM}Your family's loyalty ran deep, not in sprawling lands or grand titles, but in service. For generations, they'd served as hersirs, the trusted retainers, for a minor Jarl who kept watch over a windswept corner of the Nord territory.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordHersirNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordHersirNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordHersirNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("nord_market_trader_option", new TextObject("{=uqpHfuZV}Peddler", null), new TextObject("{=DvgmjoCE}You grew up amidst the bustling chaos of a Norse market town, a hub of trade where goods from across the known world exchanged hands. Your family were established traders, perhaps dealing in furs, amber, crafted goods, or even imported luxuries. You learned the art of negotiation, the value of different commodities, and the diverse languages and customs of the merchants who passed through. The market was your school, and shrewd dealing your lesson.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordMarketTraderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordMarketTraderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordMarketTraderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
			NarrativeMenuOption narrativeMenuOption3 = new NarrativeMenuOption("nord_skald_option", new TextObject("{=1lX8eks5}Travelling skalds", null), new TextObject("{=KtucaHqd}Your family's voices carried the tales of the North. Not grand courtly Skalds, but traveling storytellers with weathered cloaks and worn lutes. They wandered from village to village, weaving tales of heroes and hearth into songs and sagas. You grew up surrounded by the rhythmic strum of their instruments and the flickering firelight reflecting off their eyes as they spun fantastical yarns. These weren't just stories - they were the beating heart of Nord culture, passed down from generation to generation by your family's calloused hands and booming voices.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordSkaldNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordSkaldNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordSkaldNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption3);
			NarrativeMenuOption narrativeMenuOption4 = new NarrativeMenuOption("nord_blacksmith_option", new TextObject("{=v48N6h1t}Urban artisans", null), new TextObject("{=AAHhp1ly}The clang of hammer on hot iron was the defining sound of your upbringing. Your family were more than mere smiths; they were artisans who coaxed wonders from limited resources, shaping valuable iron into formidable weapons and treasured tools. From the forge, you learned to work with what little you had, understanding the unique properties of each piece and the almost magical skill required to transform it.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordBlacksmithNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordBlacksmithNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordBlacksmithNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption4);
			NarrativeMenuOption narrativeMenuOption5 = new NarrativeMenuOption("nord_hunter_option", new TextObject("{=izTHRXo5}Hunters", null), new TextObject("{=rdRamFhv}You were born into a family of foresters living off the land. You learned to track prey, hunt for sustenance and gathering herbs and mushrooms from a young age. The forest provided, but it also demanded respect. You learned the medicinal properties of plants and mushrooms for the inevitable scrapes and ailments that came with life in the wild. The harsh environment became your teacher, and survival your greatest lesson.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordHunterNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordHunterNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordHunterNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption5);
			NarrativeMenuOption narrativeMenuOption6 = new NarrativeMenuOption("nord_vagabonds_option", new TextObject("{=TPoK3GSj}Vagabonds", null), new TextObject("{=nrtrMbLx}You were part of a tight-knit family scraping by on the fringes of a bustling Nord port. Hard work wasn't always an option, and your kin did what they had to - unloading ships one day, \"borrowing\" a stray coin the next. Life was rough, lessons learned on cobblestone streets, but the fierce loyalty that bound your family together was stronger than any harbor wall.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordVagabondNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordVagabondNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.NordVagabondNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption6);
			NarrativeMenuOption narrativeMenuOption7 = new NarrativeMenuOption("nord_sailors_option", new TextObject("{=6aKaV4ua}Sailors", null), new TextObject("{=BbOM3F8H}Your family was a tight-knit crew on a sturdy fishing vessel. They weren't charting uncharted seas, but venturing just beyond the familiar fjords, bartering with coastal settlements for smoked fish and bragging rights about the biggest catch. Tales of faraway lands might have been spun under flickering lanterns, but the reality was weathered sails, calloused hands, and a knack for reading the temperamental sea.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordSailorsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordSailorsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetNordSailorsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption7);
			NarrativeMenuOption narrativeMenuOption8 = new NarrativeMenuOption("nord_shipwrights_option", new TextObject("{=WYS68dRq}Shipwrights", null), new TextObject("{=qUwVnncn}Your kin weren't grand shipwrights building mighty drakkars, but a family of skilled boatbuilders crafting sturdy vessels. Their longships weren't feared in battle, but prized for braving the treacherous coasts. Each plank and sail held the legacy of generations, passed down through calloused hands and the rhythmic tap of the hammer.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetNordShipwrightsNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.NordShipwrightsNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.GetNordShipwrightsNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption8);
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0008F9EC File Offset: 0x0008DBEC
		private void GetNordHersirNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Steward,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0008FA40 File Offset: 0x0008DC40
		private bool NordHersirNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0008FA5C File Offset: 0x0008DC5C
		private void NordHersirNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("retainer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_1";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_1";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0008FAFC File Offset: 0x0008DCFC
		private void GetNordMarketTraderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0008FB50 File Offset: 0x0008DD50
		private bool NordMarketTraderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0008FB6C File Offset: 0x0008DD6C
		private void NordMarketTraderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("merchant_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_2";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_2";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0008FC0C File Offset: 0x0008DE0C
		private void GetNordSkaldNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Scouting,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0008FC60 File Offset: 0x0008DE60
		private bool NordSkaldNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0008FC7C File Offset: 0x0008DE7C
		private void NordSkaldNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("bard");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_father_sitting";
			string fatherAnimation = "act_character_creation_male_default_father_sitting";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0008FD1C File Offset: 0x0008DF1C
		private void GetNordBlacksmithNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Crafting,
				DefaultSkills.Engineering
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0008FD70 File Offset: 0x0008DF70
		private bool NordBlacksmithNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0008FD8C File Offset: 0x0008DF8C
		private void NordBlacksmithNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("artisan_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_mother_front";
			string fatherAnimation = "act_character_creation_male_default_mother_front";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0008FE2C File Offset: 0x0008E02C
		private void GetNordHunterNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				DefaultSkills.Medicine
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0008FE80 File Offset: 0x0008E080
		private bool NordHunterNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0008FE9C File Offset: 0x0008E09C
		private void NordHunterNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("hunter");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_side_to_side_3";
			string fatherAnimation = "act_character_creation_male_default_side_to_side_3";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0008FF3C File Offset: 0x0008E13C
		private void GetNordVagabondNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.Roguery
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0008FF90 File Offset: 0x0008E190
		private bool NordVagabondNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0008FFAC File Offset: 0x0008E1AC
		private void NordVagabondNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("vagabond_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_female_default_hugging";
			string fatherAnimation = "act_character_creation_male_default_hugging";
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0009004C File Offset: 0x0008E24C
		private void GetNordSailorsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Trade,
				NavalSkills.Boatswain
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000900A0 File Offset: 0x0008E2A0
		private bool NordSailorsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000900BC File Offset: 0x0008E2BC
		private void GetNordSailorsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("seafarer");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_nord_sailors_mother";
			string fatherAnimation = "act_character_creation_nord_sailors_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_sailors_mother");
					narrativeMenuCharacter.SetRightHandItem("fish_basket");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_sailors_father");
					narrativeMenuCharacter.SetLeftHandItem("fish_left_hand");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000901F8 File Offset: 0x0008E3F8
		private void GetNordShipwrightsNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Engineering,
				NavalSkills.Shipmaster
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0009024C File Offset: 0x0008E44C
		private bool NordShipwrightsNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00090268 File Offset: 0x0008E468
		private void GetNordShipwrightsNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SetParentOccupation("shipmaster_urban");
			string motherEquipmentId = this.GetMotherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			string fatherEquipmentId = this.GetFatherEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedParentOccupation, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(motherEquipmentId);
			MBEquipmentRoster object2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(fatherEquipmentId);
			string motherAnimation = "act_character_creation_nord_shipwrights_mother";
			string fatherAnimation = "act_character_creation_nord_shipwrights_father";
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "mother_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_shipwrights_mother");
				}
				if (narrativeMenuCharacter.StringId == "father_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_shipwrights_father");
					narrativeMenuCharacter.SetRightHandItem("blacksmith_hammer");
				}
			}
			this.UpdateParentEquipment(characterCreationManager, @object, object2, motherAnimation, fatherAnimation);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x00090398 File Offset: 0x0008E598
		private void UpdateParentEquipment(CharacterCreationManager characterCreationManager, MBEquipmentRoster motherEquipment, MBEquipmentRoster fatherEquipment, string motherAnimation, string fatherAnimation)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId.Equals("mother_character"))
				{
					narrativeMenuCharacter.SetEquipment(motherEquipment);
					narrativeMenuCharacter.SetAnimationId(motherAnimation);
				}
				if (narrativeMenuCharacter.StringId.Equals("father_character"))
				{
					narrativeMenuCharacter.SetEquipment(fatherEquipment);
					narrativeMenuCharacter.SetAnimationId(fatherAnimation);
				}
			}
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0009042C File Offset: 0x0008E62C
		private void AddEarlyChildhoodMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_childhood_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("childhood_predict_weather_option", new TextObject("{=cYIB0838}your uncanny ability to predict the weather.", null), new TextObject("{=w77I1ijB}You were fascinated with clouds and patterns and always observed weather, often warning your family of impending storms with uncanny accuracy.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetChildhoodPredictWeatherOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.ChildhoodPredictWeatherOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.ChildhoodPredictWeatherOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00090490 File Offset: 0x0008E690
		private void GetChildhoodPredictWeatherOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000904E4 File Offset: 0x0008E6E4
		private bool ChildhoodPredictWeatherOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return true;
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000904E8 File Offset: 0x0008E6E8
		private void ChildhoodPredictWeatherOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_childhood_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_memory");
				}
			}
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x00090558 File Offset: 0x0008E758
		private void AddEducationMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_education_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("education_fishing_boat", new TextObject("{=MHXeREoc}worked as a deckhand on a fishing boat.", null), new TextObject("{=3H4sk6zN}You spent your adolescence helping your uncle with his fishing business, learning the ropes (literally!) of seamanship, from mending nets to hauling in the catch.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEducationFishingBoatOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EducationFishingBoatOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.EducationFishingBoatOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("education_docks", new TextObject("{=eTXb0QYP}worked at the docks.", null), new TextObject("{=EDwrct2r}You spent your adolescence helping out at the bustling docks, assisting with the loading and unloading of ships, and learning the ins and outs of maritime trade. You witnessed the arrival and departure of exotic goods and people from far-off lands, fueling your dreams of adventure on the high seas.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetEducationDocksOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.EducationDocksOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.EducationDocksOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0009060C File Offset: 0x0008E80C
		private void GetEducationFishingBoatOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.Athletics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x00090660 File Offset: 0x0008E860
		private bool EducationFishingBoatOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return !NavalCharacterCreationCampaignBehavior.NavalCharacterOccupationTypes.IsUrbanOccupation(characterCreationManager.CharacterCreationContent.SelectedParentOccupation);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x00090678 File Offset: 0x0008E878
		private void EducationFishingBoatOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_education_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					break;
				}
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000906E8 File Offset: 0x0008E8E8
		private void GetEducationDocksOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Shipmaster,
				DefaultSkills.Trade
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0009073C File Offset: 0x0008E93C
		private bool EducationDocksOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return NavalCharacterCreationCampaignBehavior.NavalCharacterOccupationTypes.IsUrbanOccupation(characterCreationManager.CharacterCreationContent.SelectedParentOccupation);
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00090750 File Offset: 0x0008E950
		private void EducationDocksOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_education_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_tough");
					break;
				}
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000907C0 File Offset: 0x0008E9C0
		private void AddYouthMenuOptions(CharacterCreationManager characterCreationManager)
		{
			NarrativeMenu narrativeMenuWithId = characterCreationManager.GetNarrativeMenuWithId("narrative_youth_menu");
			NarrativeMenuOption narrativeMenuOption = new NarrativeMenuOption("youth_nord_guard_option", new TextObject("{=I23UbK4E}served as a shieldbearer to a huscarl.", null), new TextObject("{=Rffyscuk}War was a constant presence in your village. You served as a shieldbearer to a renowned Huscarl, a veteran Nord warrior. Witnessing countless battles and learning the art of defense from a master, you yearn to prove yourself worthy of wielding a weapon in the front lines.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordGuardOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordGuardOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordGuardOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption);
			NarrativeMenuOption narrativeMenuOption2 = new NarrativeMenuOption("youth_nord_skirmisher_option", new TextObject("{=8c7mwLQQ}joined the raiders as a lookout.", null), new TextObject("{=6X2hZY6z}Growing up on the harsh Nordic coast, you were trained from a young age to spot enemy sails and signal incoming raids. Agile and quick-witted, you honed your skills with a throwing axe and learned to fight in skirmishes. You dream of joining a raiding party and tasting the glory of conquest.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordSkirmisherOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordSkirmisherOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordSkirmisherOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption2);
			NarrativeMenuOption narrativeMenuOption3 = new NarrativeMenuOption("youth_nord_vagabond_option", new TextObject("{=T7B4KmHz}drafted to war as a thrall.", null), new TextObject("{=lilGmaCg}Thrown into servitude to a Jarl, war ripped through your village. Drafted alongside other thralls, you were thrown into battle with minimal training and a simple spear. Though fear grips you, a deep loyalty to your Jarl and a desperate will to survive drive you forward.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordVagabondOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordVagabondOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordVagabondOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption3);
			NarrativeMenuOption narrativeMenuOption4 = new NarrativeMenuOption("youth_nord_artisan_option", new TextObject("{=qJweXkmJ}stood sentry at the Walls of the Hold.", null), new TextObject("{=XpiyI865}With enemy forces constantly threatening your village, you spent your youth helping fortify the local hold. You became skilled in basic construction, learned to use a pickaxe and shovel, and assisted in defending the walls during sieges. Now, you yearn to be part of the offensive and take the fight to the enemy.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordArtisanOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordArtisanOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordArtisanOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption4);
			NarrativeMenuOption narrativeMenuOption5 = new NarrativeMenuOption("youth_nord_infantry_option", new TextObject("{=ZfaBIuFL}scavenged the battlefields for scraps.", null), new TextObject("{=unIV7bqB}Born into a Calradia perpetually at war, you didn't know playgrounds, you knew battlefields. Survival as a youngster meant picking through the battlefields. You learned to be self-sufficient, sometimes tending to wounds amidst the carnage. The law of the battlefield was simple: take what you can, and don't get caught.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordInfantryOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordInfantryOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordInfantryOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption5);
			NarrativeMenuOption narrativeMenuOption6 = new NarrativeMenuOption("youth_nord_mercenary_option", new TextObject("{=On8SIR0J}became a warchild of the North.", null), new TextObject("{=La4V8zQn}War ravaged your village, leaving you orphaned and hardened by hardship. You scavenged for scraps, learning to fight for survival in the harsh wilderness. Now, driven by a thirst for vengeance and a desire to carve your own path, you seek to join a warband and prove your worth.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthNordMercenaryOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthNordMercenaryOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthNordMercenaryOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption6);
			NarrativeMenuOption narrativeMenuOption7 = new NarrativeMenuOption("youth_crewed_a_galley_option", new TextObject("{=Hhkt6gtQ}crewed a galley in the coastal raids.", null), new TextObject("{=KWI2QOAO}You spent your youth participating in coastal raids, learning the skills of a rower, a lookout, and a boarding party. You witnessed the thrill of naval combat firsthand, experiencing the fear and the glory of maritime warfare.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthCrewedAGalleyNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthCrewedAGalleyNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthCrewedAGalleyNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption7);
			NarrativeMenuOption narrativeMenuOption8 = new NarrativeMenuOption("youth_rowed_river_trader_option", new TextObject("{=BRcMIDYK}rowed on a river trader.", null), new TextObject("{=urpdbYXl}You spent your youth helping your family transport goods along the river, learning to navigate the treacherous currents and to defend yourselves from raiders. You witnessed the bustling trade centers and encountered a diverse array of cultures.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthRowedRiverTraderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthRowedRiverTraderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthRowedRiverTraderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption8);
			NarrativeMenuOption narrativeMenuOption9 = new NarrativeMenuOption("youth_deckhand_corsair_option", new TextObject("{=h0h4abww}served as a deckhand on a corsair.", null), new TextObject("{=LVxRFT5b}Growing up in a coastal town, you were drawn to the allure of the sea and the thrill of adventure. You joined a corsair crew as a deckhand, learning the ropes seamanship and witnessing the brutality of pirate raids firsthand.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthDeckhandCorsairNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthDeckhandCorsairNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthDeckhandCorsairNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption9);
			NarrativeMenuOption narrativeMenuOption10 = new NarrativeMenuOption("youth_raided_river_traffic_option", new TextObject("{=C04DgO2S}raided river traffic.", null), new TextObject("{=lHd0H3jg}You grew up along the great rivers, learning to navigate the treacherous currents and to fight from swift riverboats. You learned to raid rival clans and extort tribute from wealthy merchants, honing your skills as a river pirate.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthRaidedRiverTrafficNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthRaidedRiverTrafficNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthRaidedRiverTrafficNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption10);
			NarrativeMenuOption narrativeMenuOption11 = new NarrativeMenuOption("youth_coastal_defender_option", new TextObject("{=OMnJGBCR}served as a coastal defender.", null), new TextObject("{=gvp4AsMQ}You grew up amidst tales of legendary sea battles and legendary heroes, destined to carry on the proud traditions of your seafaring ancestors and defend your coastal towns just like them. You learned the skills of a mariner, a rower, and a warrior.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthCoastalDefenderNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthCoastalDefenderNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthCoastalDefenderNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption11);
			NarrativeMenuOption narrativeMenuOption12 = new NarrativeMenuOption("youth_serve_raider_ship_option", new TextObject("{=8GnOKv5r}went serving on a raider ship.", null), new TextObject("{=Xclr9fU3}You grew up in a coastal village, surrounded by tales of legendary Viking warriors and their daring voyages. As a youth, you learned the skills of a sailor, a warrior, and a raider, preparing for the day when you would join your kin on a voyage of exploration and conquest.", null), new GetNarrativeMenuOptionArgsDelegate(this.GetYouthServeRaiderShipNarrativeOptionArgs), new NarrativeMenuOptionOnConditionDelegate(this.YouthServeRaiderShipNarrativeOptionOnCondition), new NarrativeMenuOptionOnSelectDelegate(this.YouthServeRaiderShipNarrativeOptionOnSelect), null);
			narrativeMenuWithId.AddNarrativeMenuOption(narrativeMenuOption12);
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00090B84 File Offset: 0x0008ED84
		private void GetYouthNordGuardOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Charm,
				DefaultSkills.Scouting
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00090BD8 File Offset: 0x0008EDD8
		private bool YouthNordGuardOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00090BF4 File Offset: 0x0008EDF4
		private void YouthNordGuardOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "guard";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_served_as_a_shieldbearer");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00090CB8 File Offset: 0x0008EEB8
		private void GetYouthNordSkirmisherOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.Tactics
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00090D0C File Offset: 0x0008EF0C
		private bool YouthNordSkirmisherOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x00090D28 File Offset: 0x0008EF28
		private void YouthNordSkirmisherOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "skirmisher";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_fox");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x00090DEC File Offset: 0x0008EFEC
		private void GetYouthNordVagabondOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Athletics,
				DefaultSkills.Polearm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00090E40 File Offset: 0x0008F040
		private bool YouthNordVagabondOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00090E5C File Offset: 0x0008F05C
		private void YouthNordVagabondOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "vagabond";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_drafted_to_war_pose");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x00090F20 File Offset: 0x0008F120
		private void GetYouthNordArtisanOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Engineering,
				DefaultSkills.Bow
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Intelligence, this._attributeLevelToAdd);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x00090F74 File Offset: 0x0008F174
		private bool YouthNordArtisanOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00090F90 File Offset: 0x0008F190
		private void YouthNordArtisanOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "artisan";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_decisive");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x00091054 File Offset: 0x0008F254
		private void GetYouthNordInfantryOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Roguery,
				DefaultSkills.Medicine
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x000910A8 File Offset: 0x0008F2A8
		private bool YouthNordInfantryOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x000910C4 File Offset: 0x0008F2C4
		private void YouthNordInfantryOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "infantry";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_character_creation_nord_served_as_a_shieldbearer");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x00091188 File Offset: 0x0008F388
		private void GetYouthNordMercenaryOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Throwing,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Control, this._attributeLevelToAdd);
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000911DC File Offset: 0x0008F3DC
		private bool YouthNordMercenaryOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000911F8 File Offset: 0x0008F3F8
		private void YouthNordMercenaryOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "mercenary";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_decisive");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000912BC File Offset: 0x0008F4BC
		private void GetYouthCrewedAGalleyNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x00091310 File Offset: 0x0008F510
		private bool YouthCrewedAGalleyNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "vlandia" || characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "empire";
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0009134C File Offset: 0x0008F54C
		private void YouthCrewedAGalleyNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00091410 File Offset: 0x0008F610
		private void GetYouthRowedRiverTraderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Boatswain,
				DefaultSkills.TwoHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Endurance, this._attributeLevelToAdd);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00091464 File Offset: 0x0008F664
		private bool YouthRowedRiverTraderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "sturgia";
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00091480 File Offset: 0x0008F680
		private void YouthRowedRiverTraderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00091544 File Offset: 0x0008F744
		private void GetYouthDeckhandCorsairNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Cunning, this._attributeLevelToAdd);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00091598 File Offset: 0x0008F798
		private bool YouthDeckhandCorsairNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "aserai";
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000915B4 File Offset: 0x0008F7B4
		private void YouthDeckhandCorsairNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00091678 File Offset: 0x0008F878
		private void GetYouthRaidedRiverTrafficNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.Charm
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Social, this._attributeLevelToAdd);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000916CC File Offset: 0x0008F8CC
		private bool YouthRaidedRiverTrafficNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "khuzait";
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000916E8 File Offset: 0x0008F8E8
		private void YouthRaidedRiverTrafficNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000917AC File Offset: 0x0008F9AC
		private void GetYouthCoastalDefenderNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				DefaultSkills.Bow,
				NavalSkills.Boatswain
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00091800 File Offset: 0x0008FA00
		private bool YouthCoastalDefenderNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "battania";
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0009181C File Offset: 0x0008FA1C
		private void YouthCoastalDefenderNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x000918E0 File Offset: 0x0008FAE0
		private void GetYouthServeRaiderShipNarrativeOptionArgs(NarrativeMenuOptionArgs args)
		{
			SkillObject[] affectedSkills = new SkillObject[]
			{
				NavalSkills.Mariner,
				DefaultSkills.OneHanded
			};
			args.SetAffectedSkills(affectedSkills);
			args.SetFocusToSkills(this._focusToAdd);
			args.SetLevelToSkills(this._skillLevelToAdd);
			args.SetLevelToAttribute(DefaultCharacterAttributes.Vigor, this._attributeLevelToAdd);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00091934 File Offset: 0x0008FB34
		private bool YouthServeRaiderShipNarrativeOptionOnCondition(CharacterCreationManager characterCreationManager)
		{
			return characterCreationManager.CharacterCreationContent.SelectedCulture.StringId == "nord";
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00091950 File Offset: 0x0008FB50
		private void YouthServeRaiderShipNarrativeOptionOnSelect(CharacterCreationManager characterCreationManager)
		{
			characterCreationManager.CharacterCreationContent.SelectedTitleType = "seafarer";
			string playerEquipmentId = this.GetPlayerEquipmentId(characterCreationManager, characterCreationManager.CharacterCreationContent.SelectedTitleType, characterCreationManager.CharacterCreationContent.SelectedCulture.StringId, Hero.MainHero.IsFemale);
			foreach (NarrativeMenuCharacter narrativeMenuCharacter in characterCreationManager.CurrentMenu.Characters)
			{
				if (narrativeMenuCharacter.StringId == "player_youth_character")
				{
					narrativeMenuCharacter.SetAnimationId("act_childhood_athlete");
					narrativeMenuCharacter.SetEquipment(Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(playerEquipmentId));
				}
			}
		}

		// Token: 0x04000ADD RID: 2781
		private readonly IReadOnlyDictionary<string, string> _occupationToEquipmentMapping = new Dictionary<string, string>
		{
			{
				"retainer",
				"retainer"
			},
			{
				"bard",
				"bard"
			},
			{
				"hunter",
				"hunter"
			},
			{
				"mercenary",
				"mercenary"
			},
			{
				"infantry",
				"infantry"
			},
			{
				"skirmisher",
				"skirmisher"
			},
			{
				"artisan",
				"artisan"
			},
			{
				"vagabond",
				"vagabond"
			},
			{
				"guard",
				"guard"
			},
			{
				"artisan_urban",
				"artisan"
			},
			{
				"mercenary_urban",
				"artisan"
			},
			{
				"merchant_urban",
				"merchant"
			},
			{
				"vagabond_urban",
				"vagabond"
			},
			{
				"seafarer",
				"seafarer"
			},
			{
				"shipmaster_urban",
				"shipmaster"
			}
		};

		// Token: 0x04000ADE RID: 2782
		public const string MotherNarrativeCharacterStringId = "mother_character";

		// Token: 0x04000ADF RID: 2783
		public const string FatherNarrativeCharacterStringId = "father_character";

		// Token: 0x04000AE0 RID: 2784
		public const string PlayerChildhoodCharacterStringId = "player_childhood_character";

		// Token: 0x04000AE1 RID: 2785
		public const string PlayerEducationCharacterStringId = "player_education_character";

		// Token: 0x04000AE2 RID: 2786
		public const string PlayerYouthCharacterStringId = "player_youth_character";

		// Token: 0x04000AE3 RID: 2787
		private int _focusToAdd;

		// Token: 0x04000AE4 RID: 2788
		private int _skillLevelToAdd;

		// Token: 0x04000AE5 RID: 2789
		private int _attributeLevelToAdd;

		// Token: 0x0200025C RID: 604
		private static class NavalCharacterOccupationTypes
		{
			// Token: 0x06001A3B RID: 6715 RVA: 0x000A8F30 File Offset: 0x000A7130
			public static bool IsUrbanOccupation(string occupation)
			{
				return occupation == "mercenary_urban" || occupation == "merchant_urban" || occupation == "vagabond_urban" || occupation == "artisan_urban" || occupation == "shipmaster_urban" || occupation == "retainer_urban" || occupation == "physician_urban" || occupation == "healer_urban" || occupation == "bard_urban";
			}

			// Token: 0x04000FB3 RID: 4019
			public const string Retainer = "retainer";

			// Token: 0x04000FB4 RID: 4020
			public const string Bard = "bard";

			// Token: 0x04000FB5 RID: 4021
			public const string Hunter = "hunter";

			// Token: 0x04000FB6 RID: 4022
			public const string Mercenary = "mercenary";

			// Token: 0x04000FB7 RID: 4023
			public const string Infantry = "infantry";

			// Token: 0x04000FB8 RID: 4024
			public const string Skirmisher = "skirmisher";

			// Token: 0x04000FB9 RID: 4025
			public const string Artisan = "artisan";

			// Token: 0x04000FBA RID: 4026
			public const string Vagabond = "vagabond";

			// Token: 0x04000FBB RID: 4027
			public const string Guard = "guard";

			// Token: 0x04000FBC RID: 4028
			public const string ArtisanUrban = "artisan_urban";

			// Token: 0x04000FBD RID: 4029
			public const string MercenaryUrban = "mercenary_urban";

			// Token: 0x04000FBE RID: 4030
			public const string MerchantUrban = "merchant_urban";

			// Token: 0x04000FBF RID: 4031
			public const string VagabondUrban = "vagabond_urban";

			// Token: 0x04000FC0 RID: 4032
			public const string RetainerUrban = "retainer_urban";

			// Token: 0x04000FC1 RID: 4033
			public const string PhysicianUrban = "physician_urban";

			// Token: 0x04000FC2 RID: 4034
			public const string HealerUrban = "healer_urban";

			// Token: 0x04000FC3 RID: 4035
			public const string BardUrban = "bard_urban";

			// Token: 0x04000FC4 RID: 4036
			public const string Seafarer = "seafarer";

			// Token: 0x04000FC5 RID: 4037
			public const string ShipmasterUrban = "shipmaster_urban";
		}
	}
}
