using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.SceneInformationPopupTypes
{
	// Token: 0x02000079 RID: 121
	public class NavalSaveSisterSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x000384CF File Offset: 0x000366CF
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x000384D7 File Offset: 0x000366D7
		public Hero MainHero { get; private set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x000384E0 File Offset: 0x000366E0
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x000384E8 File Offset: 0x000366E8
		public Hero Sister { get; private set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x000384F1 File Offset: 0x000366F1
		public override string SceneID
		{
			get
			{
				return "cutscene_saving_sister";
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000384F8 File Offset: 0x000366F8
		public override SceneNotificationData.RelevantContextType RelevantContext
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000384FB File Offset: 0x000366FB
		public override TextObject TitleText
		{
			get
			{
				return new TextObject("{=kpBuCL0h}The danger has passed. Your sister is now out of harm's way.", null);
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00038508 File Offset: 0x00036708
		public NavalSaveSisterSceneNotificationItem(Hero mainHero, Hero sister, Action onCloseAction)
		{
			this.MainHero = mainHero;
			this.Sister = sister;
			this._onCloseAction = onCloseAction;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00038528 File Offset: 0x00036728
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			new List<SceneNotificationData.SceneNotificationCharacter>();
			Equipment equipment = this.MainHero.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment, true, false);
			Equipment equipment2 = this.Sister.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment2, true, false);
			Equipment equipment3 = this.Sister.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment3, true, false);
			return new SceneNotificationData.SceneNotificationCharacter[]
			{
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.MainHero, equipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false),
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.Sister, equipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false),
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.Sister, equipment3, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false)
			};
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x000385F2 File Offset: 0x000367F2
		public override void OnCloseAction()
		{
			base.OnCloseAction();
			Action onCloseAction = this._onCloseAction;
			if (onCloseAction == null)
			{
				return;
			}
			onCloseAction();
		}

		// Token: 0x040004CA RID: 1226
		private readonly Action _onCloseAction;
	}
}
