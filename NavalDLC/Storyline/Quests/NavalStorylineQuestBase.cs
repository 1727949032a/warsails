using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000036 RID: 54
	public abstract class NavalStorylineQuestBase : QuestBase
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001AAAB File Offset: 0x00018CAB
		public sealed override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0001AAAE File Offset: 0x00018CAE
		public sealed override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003C3 RID: 963
		public abstract NavalStorylineData.NavalStorylineStage Stage { get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003C4 RID: 964
		public abstract bool WillProgressStoryline { get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003C5 RID: 965
		protected abstract string MainPartyTemplateStringId { get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0001AAB1 File Offset: 0x00018CB1
		public PartyTemplateObject Template
		{
			get
			{
				if (string.IsNullOrEmpty(this.MainPartyTemplateStringId))
				{
					return null;
				}
				return Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>(this.MainPartyTemplateStringId);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001AAD7 File Offset: 0x00018CD7
		protected NavalStorylineQuestBase(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001AAE4 File Offset: 0x00018CE4
		protected sealed override void RegisterEvents()
		{
			NavalDLCEvents.OnNavalStorylineActivityChangedEvent.AddNonSerializedListener(this, new Action<bool>(this.OnNavalStorylineActivityChanged));
			NavalDLCEvents.IsNavalQuestPartyEvent.AddNonSerializedListener(this, new Action<PartyBase, NavalStorylinePartyData>(this.IsNavalQuestParty));
			this.RegisterEventsInternal();
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001AB1C File Offset: 0x00018D1C
		private void IsNavalQuestParty(PartyBase partyBase, NavalStorylinePartyData data)
		{
			if (partyBase == PartyBase.MainParty)
			{
				data.IsQuestParty = true;
				data.Template = this.Template;
				if (data.Template != null)
				{
					data.PartySize = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(data.Template).ResultNumber + 2;
				}
			}
			this.IsNavalQuestPartyInternal(partyBase, data);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001AB70 File Offset: 0x00018D70
		protected virtual void IsNavalQuestPartyInternal(PartyBase partyBase, NavalStorylinePartyData data)
		{
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001AB72 File Offset: 0x00018D72
		private void OnNavalStorylineActivityChanged(bool activity)
		{
			if (base.IsOngoing && !activity)
			{
				this.ResetQuest();
			}
			this.OnNavalStorylineActivityChangedInternal(activity);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001AB8C File Offset: 0x00018D8C
		protected virtual void OnNavalStorylineActivityChangedInternal(bool activity)
		{
		}

		// Token: 0x060003CD RID: 973
		protected abstract void RegisterEventsInternal();

		// Token: 0x060003CE RID: 974 RVA: 0x0001AB8E File Offset: 0x00018D8E
		public void ResetQuest()
		{
			base.CompleteQuestWithCancel(null);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001AB97 File Offset: 0x00018D97
		protected sealed override void OnStartQuest()
		{
			if (this.WillProgressStoryline)
			{
				NavalStorylineData.OnStorylineProgress(this);
			}
			this.OnStartQuestInternal();
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001ABAD File Offset: 0x00018DAD
		protected sealed override void OnFinalize()
		{
			this.OnFinalizeInternal();
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001ABB5 File Offset: 0x00018DB5
		protected sealed override void InitializeQuestOnGameLoad()
		{
			this.InitializeQuestOnGameLoadInternal();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001ABBD File Offset: 0x00018DBD
		protected virtual void InitializeQuestOnGameLoadInternal()
		{
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001ABBF File Offset: 0x00018DBF
		protected virtual void OnStartQuestInternal()
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001ABC1 File Offset: 0x00018DC1
		protected virtual void OnFinalizeInternal()
		{
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001ABC3 File Offset: 0x00018DC3
		public sealed override void OnCanceled()
		{
			this.OnCanceledInternal();
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001ABCB File Offset: 0x00018DCB
		protected virtual void OnCanceledInternal()
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001ABCD File Offset: 0x00018DCD
		public sealed override void OnFailed()
		{
			this.OnFailedInternal();
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001ABD5 File Offset: 0x00018DD5
		protected virtual void OnFailedInternal()
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001ABD7 File Offset: 0x00018DD7
		protected sealed override void OnCompleteWithSuccess()
		{
			this.OnCompleteWithSuccessInternal();
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001ABDF File Offset: 0x00018DDF
		protected virtual void OnCompleteWithSuccessInternal()
		{
		}
	}
}
