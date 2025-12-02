using System;
using NavalDLC.Map;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC
{
	// Token: 0x02000019 RID: 25
	public class NavalDLCEvents : CampaignEventReceiver
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00007060 File Offset: 0x00005260
		public static NavalDLCEvents Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalDLCEvents;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000706C File Offset: 0x0000526C
		public override void RemoveListeners(object obj)
		{
			this._onNavalStorylineActivityChangedEvent.ClearListeners(obj);
			this._isPartyQuestPartyEvent.ClearListeners(obj);
			this._onGangradirSavedEvent.ClearListeners(obj);
			this._onNavalStorylineCanceledEvent.ClearListeners(obj);
			this._onStormCreatedEvent.ClearListeners(obj);
			this._onNavalStorylineTutorialSkippedEvent.ClearListeners(obj);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x000070C1 File Offset: 0x000052C1
		public static IMbEvent<PartyBase, NavalStorylinePartyData> IsNavalQuestPartyEvent
		{
			get
			{
				return NavalDLCEvents.Instance._isPartyQuestPartyEvent;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000070CD File Offset: 0x000052CD
		public void IsNavalQuestParty(PartyBase party, NavalStorylinePartyData result)
		{
			NavalDLCEvents.Instance._isPartyQuestPartyEvent.Invoke(party, result);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000070E0 File Offset: 0x000052E0
		public static IMbEvent<bool> OnNavalStorylineActivityChangedEvent
		{
			get
			{
				return NavalDLCEvents.Instance._onNavalStorylineActivityChangedEvent;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000070EC File Offset: 0x000052EC
		public void OnNavalStorylineActivityChanged(bool activity)
		{
			NavalDLCEvents.Instance._onNavalStorylineActivityChangedEvent.Invoke(activity);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000070FE File Offset: 0x000052FE
		public static IMbEvent OnGangradirSavedEvent
		{
			get
			{
				return NavalDLCEvents.Instance._onGangradirSavedEvent;
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000710A File Offset: 0x0000530A
		public void OnGangradirSaved()
		{
			NavalDLCEvents.Instance._onGangradirSavedEvent.Invoke();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000711B File Offset: 0x0000531B
		public static IMbEvent OnNavalStorylineCanceledEvent
		{
			get
			{
				return NavalDLCEvents.Instance._onNavalStorylineCanceledEvent;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007127 File Offset: 0x00005327
		public void OnNavalStorylineCanceled()
		{
			NavalDLCEvents.Instance._onNavalStorylineCanceledEvent.Invoke();
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00007138 File Offset: 0x00005338
		public static IMbEvent OnNavalStorylineTutorialSkippedEvent
		{
			get
			{
				return NavalDLCEvents.Instance._onNavalStorylineTutorialSkippedEvent;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007144 File Offset: 0x00005344
		public void OnNavalStorylineTutorialSkipped()
		{
			NavalDLCEvents.Instance._onNavalStorylineTutorialSkippedEvent.Invoke();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00007155 File Offset: 0x00005355
		public static IMbEvent<Storm> OnStormCreatedEvent
		{
			get
			{
				return NavalDLCEvents.Instance._onStormCreatedEvent;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007161 File Offset: 0x00005361
		public void OnStormCreated(Storm storm)
		{
			NavalDLCEvents.Instance._onStormCreatedEvent.Invoke(storm);
		}

		// Token: 0x04000075 RID: 117
		private readonly MbEvent<PartyBase, NavalStorylinePartyData> _isPartyQuestPartyEvent = new MbEvent<PartyBase, NavalStorylinePartyData>();

		// Token: 0x04000076 RID: 118
		private readonly MbEvent<bool> _onNavalStorylineActivityChangedEvent = new MbEvent<bool>();

		// Token: 0x04000077 RID: 119
		private readonly MbEvent _onGangradirSavedEvent = new MbEvent();

		// Token: 0x04000078 RID: 120
		private readonly MbEvent _onNavalStorylineCanceledEvent = new MbEvent();

		// Token: 0x04000079 RID: 121
		private readonly MbEvent _onNavalStorylineTutorialSkippedEvent = new MbEvent();

		// Token: 0x0400007A RID: 122
		private readonly MbEvent<Storm> _onStormCreatedEvent = new MbEvent<Storm>();
	}
}
