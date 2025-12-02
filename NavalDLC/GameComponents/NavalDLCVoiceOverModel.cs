using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000126 RID: 294
	public class NavalDLCVoiceOverModel : VoiceOverModel
	{
		// Token: 0x0600134D RID: 4941 RVA: 0x000871B8 File Offset: 0x000853B8
		public override string GetSoundPathForCharacter(CharacterObject character, VoiceObject voiceObject)
		{
			return base.BaseModel.GetSoundPathForCharacter(character, voiceObject);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000871C7 File Offset: 0x000853C7
		public override string GetAccentClass(CultureObject culture, bool isHighClass)
		{
			if (culture.StringId == "nord")
			{
				return "nord";
			}
			if (culture.StringId == "sea_raiders")
			{
				return "sea_raiders";
			}
			return base.BaseModel.GetAccentClass(culture, isHighClass);
		}

		// Token: 0x04000A25 RID: 2597
		private const string NordClass = "nord";

		// Token: 0x04000A26 RID: 2598
		private const string PirateClass = "sea_raiders";
	}
}
