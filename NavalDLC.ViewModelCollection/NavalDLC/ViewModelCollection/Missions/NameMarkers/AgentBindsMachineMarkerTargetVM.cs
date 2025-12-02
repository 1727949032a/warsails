using System;
using NavalDLC.Missions.Objects.UsableMachines;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.Missions.NameMarkers
{
	// Token: 0x0200002B RID: 43
	public class AgentBindsMachineMarkerTargetVM : MissionNameMarkerTargetVM<AgentBindsMachine>
	{
		// Token: 0x060003AD RID: 941 RVA: 0x00011F7C File Offset: 0x0001017C
		public AgentBindsMachineMarkerTargetVM(AgentBindsMachine target) : base(target)
		{
			base.NameType = "Normal";
			base.IconType = "prisoner";
			this.RefreshValues();
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011FA4 File Offset: 0x000101A4
		public override void UpdatePosition(Camera missionCamera)
		{
			if (Agent.Main == null || !base.Target.IsStandingPointAvailableForAgent(Agent.Main))
			{
				base.ScreenPosition = new Vec2(-5000f, -5000f);
				base.Distance = -1;
				return;
			}
			base.UpdatePositionWith(missionCamera, base.Target.GameEntity.GlobalPosition + base.Target.GameEntity.GetGlobalFrame().rotation.u * 1.5f);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001202D File Offset: 0x0001022D
		protected override TextObject GetName()
		{
			return new TextObject("{=mx9zqEzQ}Unchain", null);
		}
	}
}
