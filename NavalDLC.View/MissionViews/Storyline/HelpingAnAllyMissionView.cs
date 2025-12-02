using System;
using NavalDLC.Storyline;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews.Storyline
{
	// Token: 0x02000026 RID: 38
	public class HelpingAnAllyMissionView : MissionView
	{
		// Token: 0x060000FB RID: 251 RVA: 0x000079E0 File Offset: 0x00005BE0
		public override void OnBehaviorInitialize()
		{
			this._controller = base.Mission.GetMissionBehavior<HelpingAnAllySetPieceBattleMissionController>();
			if (this._controller != null)
			{
				HelpingAnAllySetPieceBattleMissionController controller = this._controller;
				controller.OnShipsInitializedEvent = (Action)Delegate.Combine(controller.OnShipsInitializedEvent, new Action(this.OnShipsInitialized));
				HelpingAnAllySetPieceBattleMissionController controller2 = this._controller;
				controller2.OnDefeatedEvent = (Action<float>)Delegate.Combine(controller2.OnDefeatedEvent, new Action<float>(this.OnDefeated));
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007A54 File Offset: 0x00005C54
		private void OnDefeated(float duration)
		{
			base.Mission.GetMissionBehavior<MissionCameraFadeView>().BeginFadeOut(duration);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007A67 File Offset: 0x00005C67
		private void OnShipsInitialized()
		{
			this.OnShipsInitializedInternal();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007A6F File Offset: 0x00005C6F
		protected virtual void OnShipsInitializedInternal()
		{
		}

		// Token: 0x04000064 RID: 100
		private HelpingAnAllySetPieceBattleMissionController _controller;
	}
}
