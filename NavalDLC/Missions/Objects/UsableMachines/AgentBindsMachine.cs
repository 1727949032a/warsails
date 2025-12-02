using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000A8 RID: 168
	public class AgentBindsMachine : UsableMachine
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00060327 File Offset: 0x0005E527
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x0006032F File Offset: 0x0005E52F
		public ShipOarMachine ShipOarMachine { get; private set; }

		// Token: 0x06000C5B RID: 3163 RVA: 0x00060338 File Offset: 0x0005E538
		public void SetOarMachine(ShipOarMachine shipOarMachine)
		{
			this.ShipOarMachine = shipOarMachine;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00060341 File Offset: 0x0005E541
		public bool HasCaptive
		{
			get
			{
				return this.ShipOarMachine.PilotStandingPoint.HasUser;
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00060353 File Offset: 0x0005E553
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00060367 File Offset: 0x0005E567
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0006036C File Offset: 0x0005E56C
		protected override void OnTick(float dt)
		{
			ShipOarMachine shipOarMachine = this.ShipOarMachine;
			Agent agent = (shipOarMachine != null) ? shipOarMachine.PilotAgent : null;
			base.PilotStandingPoint.SetIsDeactivatedSynched(agent == null);
			if (base.PilotAgent != null)
			{
				if (base.PilotAgent.SetActionChannel(0, ref this._breakChainsShortAction, false, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
				{
					if (base.PilotAgent.GetCurrentActionProgress(0) > 0.99f)
					{
						base.PilotAgent.SetActionChannel(0, ref ActionIndexCache.act_none, true, 0L, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						base.PilotAgent.StopUsingGameObject(true, 1);
						if (agent != null)
						{
							agent.StopUsingGameObject(true, 1);
							agent.ClearHandInverseKinematics();
							return;
						}
					}
				}
				else
				{
					base.PilotAgent.StopUsingGameObject(true, 1);
				}
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00060453 File Offset: 0x0005E653
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00060482 File Offset: 0x0005E682
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=ut9C8hA9}Chains", null);
		}

		// Token: 0x040007AE RID: 1966
		private readonly ActionIndexCache _breakChainsShortAction = ActionIndexCache.Create("act_cutscene_break_chains_short");
	}
}
