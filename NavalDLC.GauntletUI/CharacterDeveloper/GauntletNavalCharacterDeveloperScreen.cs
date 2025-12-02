using System;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.CharacterDeveloper
{
	// Token: 0x02000023 RID: 35
	[GameStateScreen(typeof(CharacterDeveloperState))]
	public class GauntletNavalCharacterDeveloperScreen : GauntletCharacterDeveloperScreen
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00009770 File Offset: 0x00007970
		public GauntletNavalCharacterDeveloperScreen(CharacterDeveloperState clanState) : base(clanState)
		{
			this._navalSpriteCategory = UIResourceManager.GetSpriteCategory("ui_naval_character_developer");
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00009789 File Offset: 0x00007989
		protected override void OnActivate()
		{
			base.OnActivate();
			Extensions.Load(this._navalSpriteCategory);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000979C File Offset: 0x0000799C
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this._navalSpriteCategory.Unload();
		}

		// Token: 0x04000077 RID: 119
		private SpriteCategory _navalSpriteCategory;
	}
}
