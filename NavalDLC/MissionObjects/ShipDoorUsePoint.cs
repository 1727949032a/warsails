using System;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.MissionObjects
{
	// Token: 0x020000E9 RID: 233
	public class ShipDoorUsePoint : UsableMissionObject
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x0007C041 File Offset: 0x0007A241
		public ShipDoorUsePoint() : base(false)
		{
			this._actionStringId = string.Empty;
			this._descriptionStringId = string.Empty;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0007C060 File Offset: 0x0007A260
		protected override void OnInit()
		{
			base.OnInit();
			this._isEnabled = false;
			this.ActionMessage = GameTexts.FindText(string.IsNullOrEmpty(this._actionStringId) ? "str_open_ship_door" : this._actionStringId, null);
			this.ActionMessage.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			this.DescriptionMessage = GameTexts.FindText(string.IsNullOrEmpty(this._descriptionStringId) ? "str_ui_door" : this._descriptionStringId, null);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0007C0ED File Offset: 0x0007A2ED
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return this.DescriptionMessage;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0007C0F8 File Offset: 0x0007A2F8
		public override void OnUse(Agent userAgent, sbyte agentBoneIndex)
		{
			base.OnUse(userAgent, agentBoneIndex);
			if (userAgent.IsMainAgent)
			{
				string text = "event:/mission/movement/foley/door_open";
				Vec3 position = userAgent.Position;
				SoundManager.StartOneShotEvent(text, ref position);
				userAgent.StopUsingGameObject(true, 1);
			}
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0007C131 File Offset: 0x0007A331
		public override void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex)
		{
			base.OnUseStopped(userAgent, isSuccessful, preferenceIndex);
			if (this.LockUserFrames || this.LockUserPositions)
			{
				userAgent.ClearTargetFrame();
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0007C152 File Offset: 0x0007A352
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !this._isEnabled && !agent.IsMainAgent;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0007C168 File Offset: 0x0007A368
		public override bool IsUsableByAgent(Agent userAgent)
		{
			return this._isEnabled && userAgent.IsMainAgent && base.GameEntity.GlobalPosition.Distance(Agent.Main.Position) <= 2f;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		public void SetShipDoorUsePointEnabled(bool isEnabled)
		{
			if (this._isEnabled != isEnabled || this._highlight == null)
			{
				this._isEnabled = isEnabled;
				if (this._highlight == null)
				{
					foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
					{
						if (weakGameEntity.HasTag("ship_door_highlight"))
						{
							this._highlight = GameEntity.CreateFromWeakEntity(weakGameEntity);
						}
					}
				}
				GameEntity highlight = this._highlight;
				if (highlight == null)
				{
					return;
				}
				highlight.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x040009AF RID: 2479
		private const string ShipDoorHighlightTag = "ship_door_highlight";

		// Token: 0x040009B0 RID: 2480
		private GameEntity _highlight;

		// Token: 0x040009B1 RID: 2481
		private bool _isEnabled;

		// Token: 0x040009B2 RID: 2482
		[EditableScriptComponentVariable(true, "ActionStringId")]
		private string _actionStringId;

		// Token: 0x040009B3 RID: 2483
		[EditableScriptComponentVariable(true, "DescriptionStringId")]
		private string _descriptionStringId;
	}
}
