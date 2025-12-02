using System;
using NavalDLC.Map;
using SandBox;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Visuals
{
	// Token: 0x02000033 RID: 51
	public class StormVisual : MapEntityVisual<Storm>
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public override CampaignVec2 InteractionPositionForPlayer
		{
			get
			{
				return new CampaignVec2(base.MapEntity.CurrentPosition, true);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000C1C3 File Offset: 0x0000A3C3
		public override MapEntityVisual AttachedTo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000C1C6 File Offset: 0x0000A3C6
		public bool IsReadyToBeReleased
		{
			get
			{
				return base.MapEntity.IsReadyToBeFinalized;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		public StormVisual(Storm storm) : base(storm)
		{
			this._mapScene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
			this._visualState = StormVisual.StormVisualState.VisualNotInitialized;
			this._stormSoundEvent = SoundManager.CreateEvent("event:/map/ambient/node/hurricane", this._mapScene);
			this._stormSoundEvent.SetPosition(storm.CurrentPosition.ToVec3(0f));
			this._stormSoundEvent.SetParameter("StormIntensity", (float)storm.StormType);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000C254 File Offset: 0x0000A454
		public override bool OnMapClick(bool followModifierUsed)
		{
			return false;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000C257 File Offset: 0x0000A457
		public override void OnHover()
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000C259 File Offset: 0x0000A459
		public override void OnOpenEncyclopedia()
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000C25B File Offset: 0x0000A45B
		public override bool IsVisibleOrFadingOut()
		{
			return base.MapEntity.IsActive;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000C268 File Offset: 0x0000A468
		public override Vec3 GetVisualPosition()
		{
			return this.InteractionPositionForPlayer.AsVec3();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000C284 File Offset: 0x0000A484
		public void Tick()
		{
			StormVisual.StormVisualState stormVisualState = this.GetStormVisualState(base.MapEntity);
			if (this._visualState != stormVisualState)
			{
				this.UpdateVisualState(stormVisualState);
			}
			if (this.VisualEntity != null)
			{
				this.VisualTick();
			}
			base.MapEntity.OnVisualUpdated();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		private void VisualTick()
		{
			Vec3 localPosition;
			localPosition..ctor(base.MapEntity.CurrentPosition, 0f, -1f);
			this.VisualEntity.SetLocalPosition(localPosition);
			this._stormSoundEvent.SetPosition(this.VisualEntity.GlobalPosition);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000C31C File Offset: 0x0000A51C
		private void UpdateVisualState(StormVisual.StormVisualState newState)
		{
			if (this.VisualEntity != null)
			{
				this._mapScene.RemoveEntity(this.VisualEntity, 0);
				this.VisualEntity = null;
			}
			this._visualState = newState;
			switch (newState)
			{
			case StormVisual.StormVisualState.Developing:
				if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
				{
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "editor_cube", MatrixFrame.Identity, true, "");
					return;
				}
				break;
			case StormVisual.StormVisualState.Active:
				this._stormSoundEvent.Play();
				switch (base.MapEntity.StormType)
				{
				case Storm.StormTypes.Storm:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_lightclouds", MatrixFrame.Identity, true, "");
					break;
				case Storm.StormTypes.ThunderStorm:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_darkclouds", MatrixFrame.Identity, true, "");
					break;
				case Storm.StormTypes.Hurricane:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_typhoon", MatrixFrame.Identity, true, "");
					break;
				}
				this._visualState = StormVisual.StormVisualState.Active;
				return;
			case StormVisual.StormVisualState.Finalizing:
				this._stormSoundEvent.Stop();
				if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
				{
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "editor_cube", MatrixFrame.Identity, true, "");
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000C47A File Offset: 0x0000A67A
		private StormVisual.StormVisualState GetStormVisualState(Storm storm)
		{
			if (storm.IsReadyToBeFinalized)
			{
				return StormVisual.StormVisualState.ReadyToBeReleased;
			}
			if (storm.IsActive)
			{
				return StormVisual.StormVisualState.Active;
			}
			if (storm.IsInDevelopingState)
			{
				return StormVisual.StormVisualState.Developing;
			}
			if (storm.IsInFinalizingState)
			{
				return StormVisual.StormVisualState.Finalizing;
			}
			return StormVisual.StormVisualState.VisualNotInitialized;
		}

		// Token: 0x040000B4 RID: 180
		public const int DefaultStormVisualHeight = 0;

		// Token: 0x040000B5 RID: 181
		private StormVisual.StormVisualState _visualState;

		// Token: 0x040000B6 RID: 182
		private SoundEvent _stormSoundEvent;

		// Token: 0x040000B7 RID: 183
		public GameEntity VisualEntity;

		// Token: 0x040000B8 RID: 184
		private Scene _mapScene;

		// Token: 0x0200004E RID: 78
		private enum StormVisualState
		{
			// Token: 0x0400012E RID: 302
			VisualNotInitialized,
			// Token: 0x0400012F RID: 303
			Developing,
			// Token: 0x04000130 RID: 304
			Active,
			// Token: 0x04000131 RID: 305
			Finalizing,
			// Token: 0x04000132 RID: 306
			ReadyToBeReleased
		}
	}
}
