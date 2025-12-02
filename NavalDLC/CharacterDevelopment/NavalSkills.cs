using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000145 RID: 325
	public class NavalSkills
	{
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0008CEAF File Offset: 0x0008B0AF
		private static NavalSkills Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalSkills;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0008CEBB File Offset: 0x0008B0BB
		public static SkillObject Mariner
		{
			get
			{
				return NavalSkills.Instance._skillMariner;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0008CEC7 File Offset: 0x0008B0C7
		public static SkillObject Boatswain
		{
			get
			{
				return NavalSkills.Instance._skillBoatswain;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0008CED3 File Offset: 0x0008B0D3
		public static SkillObject Shipmaster
		{
			get
			{
				return NavalSkills.Instance._skillShipmaster;
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0008CEDF File Offset: 0x0008B0DF
		private SkillObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<SkillObject>(new SkillObject(stringId));
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0008CEF8 File Offset: 0x0008B0F8
		private void InitializeAll()
		{
			this._skillMariner.Initialize(new TextObject("{=bOhiqquf}Mariner", null), new TextObject("{=JSvE81Iw}Enhances your personal combat prowess during naval engagements and bolsters your effectiveness in leading troops and employing tactics in sea battles.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Endurance,
				DefaultCharacterAttributes.Cunning
			});
			this._skillBoatswain.Initialize(new TextObject("{=olTmdP9j}Boatswain", null), new TextObject("{=SZ0BH8b1}Governs the well-being and discipline of your ship's crew, as well as the vessel's overall combat readiness, including rigging and supplies.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Control,
				DefaultCharacterAttributes.Social
			});
			this._skillShipmaster.Initialize(new TextObject("{=SSLTboWZ}Shipmaster", null), new TextObject("{=CmXMqtcU}Improves your navigational abilities, the effectiveness of naval siege engines under your command, and the speed and quality of ship repairs and upgrades.", null), new CharacterAttribute[]
			{
				DefaultCharacterAttributes.Vigor,
				DefaultCharacterAttributes.Intelligence
			});
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0008CFAD File Offset: 0x0008B1AD
		public NavalSkills()
		{
			this.RegisterAll();
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0008CFBB File Offset: 0x0008B1BB
		private void RegisterAll()
		{
			this._skillMariner = this.Create("Mariner");
			this._skillBoatswain = this.Create("Boatswain");
			this._skillShipmaster = this.Create("Shipmaster");
			this.InitializeAll();
		}

		// Token: 0x04000ACF RID: 2767
		private SkillObject _skillMariner;

		// Token: 0x04000AD0 RID: 2768
		private SkillObject _skillBoatswain;

		// Token: 0x04000AD1 RID: 2769
		private SkillObject _skillShipmaster;
	}
}
