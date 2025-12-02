using System;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B6 RID: 182
	public class ShipUnmannedOar : ScriptComponentBehavior, IShipOarScriptComponent
	{
		// Token: 0x06000D59 RID: 3417 RVA: 0x000665E8 File Offset: 0x000647E8
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity weakGameEntity;
			WeakGameEntity gameEntity;
			ShipOarDeck.LoadOarScriptEntity(base.GameEntity, out weakGameEntity, ref this._oarExtractedEntitialFrame, ref this._oarRetractedEntitialFrame, out gameEntity);
			this._oarEntity = (weakGameEntity.IsValid ? GameEntity.CreateFromWeakEntity(weakGameEntity) : null);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			gameEntity = base.GameEntity;
			gameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			gameEntity = base.GameEntity;
			this._unmannedOarBaseBoundingBox = gameEntity.ComputeBoundingBoxFromLongestHalfDimension(2f);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00066662 File Offset: 0x00064862
		public void InitializeOar(MissionOar oar)
		{
			this._oar = oar;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0006666B File Offset: 0x0006486B
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | 4;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00066678 File Offset: 0x00064878
		public void ArrangeOarBoundingBox()
		{
			base.GameEntity.SetManualLocalBoundingBox(ref this._unmannedOarBaseBoundingBox);
			base.GameEntity.Parent.SetBoundingboxDirty();
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000666B0 File Offset: 0x000648B0
		protected override void OnBoundingBoxValidate()
		{
			BoundingBox boundingBox = base.GameEntity.ComputeBoundingBoxIncludeChildren();
			boundingBox.RelaxWithBoundingBox(this._unmannedOarBaseBoundingBox);
			boundingBox.RecomputeRadius();
			base.GameEntity.RelaxLocalBoundingBox(ref boundingBox);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x000666F0 File Offset: 0x000648F0
		public bool CheckOarMachineFlags(bool editMode)
		{
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				if (!Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 131072) && !Extensions.HasAnyFlag<EntityFlags>(weakGameEntity.EntityFlags, 4096))
				{
					string text = string.Format("Root Entity: {0} {1}'s child {2} must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name, weakGameEntity.Name);
					if (editMode)
					{
						MBEditor.AddEntityWarning(weakGameEntity, text);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000667B0 File Offset: 0x000649B0
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._oar.SetSlowDownPhaseForDuration(slowDownMultiplier, slowDownDuration);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000667C0 File Offset: 0x000649C0
		protected override void OnTickParallel(float dt)
		{
			this._oar.SetUsed(this._oar.OwnerShip.FireHitPoints > 0f && this._oar.OwnerShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating, -1);
			MissionOar oar = this._oar;
			MatrixFrame localFrame = base.GameEntity.GetLocalFrame();
			MatrixFrame localFrame2 = this._oarEntity.GetLocalFrame();
			MatrixFrame matrixFrame = oar.ComputeOarEntityFrame(dt, localFrame, localFrame2, this._oarExtractedEntitialFrame, this._oarRetractedEntitialFrame, this._lastIdleTime, true);
			this._oarEntity.SetLocalFrame(ref matrixFrame, false);
			if (!this._oar.IsExtracted)
			{
				this._lastIdleTime = Mission.Current.CurrentTime;
			}
		}

		// Token: 0x04000856 RID: 2134
		private GameEntity _oarEntity;

		// Token: 0x04000857 RID: 2135
		private MatrixFrame _oarExtractedEntitialFrame;

		// Token: 0x04000858 RID: 2136
		private MatrixFrame _oarRetractedEntitialFrame;

		// Token: 0x04000859 RID: 2137
		private MissionOar _oar;

		// Token: 0x0400085A RID: 2138
		private float _lastIdleTime;

		// Token: 0x0400085B RID: 2139
		private BoundingBox _unmannedOarBaseBoundingBox;
	}
}
