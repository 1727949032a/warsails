using System;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Cinematic
{
	// Token: 0x02000039 RID: 57
	public class PopupSceneShipController : ScriptComponentBehavior
	{
		// Token: 0x060001CB RID: 459 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 16;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000D5DE File Offset: 0x0000B7DE
		public PopupSceneShipController()
		{
			this.StartApplyingForce = new SimpleButton();
			this.StopApplyingForce = new SimpleButton();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000D612 File Offset: 0x0000B812
		protected override void OnInit()
		{
			base.OnInit();
			this._isApplyingForce = true;
			this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000D638 File Offset: 0x0000B838
		protected override void OnFixedTick(float fixedDt)
		{
			this.ApplyForce(fixedDt);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000D641 File Offset: 0x0000B841
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.ApplyForce(0.016f);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000D655 File Offset: 0x0000B855
		protected override void OnParallelFixedTick(float fixedDt)
		{
			base.OnParallelFixedTick(fixedDt);
			this.ApplyForce(fixedDt);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000D668 File Offset: 0x0000B868
		private void ApplyForce(float dt)
		{
			GameEntity targetShipEntity = this._targetShipEntity;
			if (((targetShipEntity != null) ? targetShipEntity.Scene : null) != base.Scene)
			{
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
			}
			GameEntity targetShipEntity2 = this._targetShipEntity;
			if (((targetShipEntity2 != null) ? targetShipEntity2.Scene : null) != base.Scene)
			{
				return;
			}
			NavalPhysics firstScriptOfType = this._targetShipEntity.GetFirstScriptOfType<NavalPhysics>();
			if (this._isAnchored)
			{
				if (firstScriptOfType != null)
				{
					firstScriptOfType.SetAnchorFrame(Vec2.Zero, Vec2.Forward, 1f);
					firstScriptOfType.SetAnchor(true, false, 1f);
					return;
				}
			}
			else if (this._isApplyingForce)
			{
				Vec3 vec = this._continousForce * this._targetShipEntity.Mass * dt;
				GameEntityPhysicsExtensions.ApplyLocalForceAtLocalPosToDynamicBody(this._targetShipEntity, base.GameEntity.CenterOfMass, vec, 0);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000D748 File Offset: 0x0000B948
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "StartApplyingForce")
			{
				if (this._isApplyingForce)
				{
					return;
				}
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
				if (this._targetShipEntity != null)
				{
					this._isApplyingForce = true;
					this._initialShipFrame = this._targetShipEntity.GetGlobalFrame();
					return;
				}
			}
			else if (variableName == "StopApplyingForce")
			{
				if (!this._isApplyingForce)
				{
					return;
				}
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
				if (this._targetShipEntity != null)
				{
					this._targetShipEntity.SetGlobalFrame(ref this._initialShipFrame, true);
					GameEntityPhysicsExtensions.SetAngularVelocity(this._targetShipEntity, Vec3.Zero);
					GameEntityPhysicsExtensions.SetLinearVelocity(this._targetShipEntity, Vec3.Zero);
					this._isApplyingForce = false;
				}
			}
		}

		// Token: 0x040000CC RID: 204
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _continousForce = Vec3.Zero;

		// Token: 0x040000CD RID: 205
		[EditableScriptComponentVariable(true, "")]
		private bool _isAnchored;

		// Token: 0x040000CE RID: 206
		[EditableScriptComponentVariable(true, "")]
		private string _targetShipEntityTag = string.Empty;

		// Token: 0x040000CF RID: 207
		private GameEntity _targetShipEntity;

		// Token: 0x040000D0 RID: 208
		private MatrixFrame _initialShipFrame;

		// Token: 0x040000D1 RID: 209
		private bool _isApplyingForce;

		// Token: 0x040000D2 RID: 210
		public SimpleButton StartApplyingForce;

		// Token: 0x040000D3 RID: 211
		public SimpleButton StopApplyingForce;
	}
}
