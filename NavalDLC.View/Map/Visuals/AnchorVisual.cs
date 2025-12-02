using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using SandBox;
using SandBox.View.Map;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Visuals
{
	// Token: 0x02000031 RID: 49
	public class AnchorVisual : MapEntityVisual<AnchorPoint>
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00008EEB File Offset: 0x000070EB
		public override CampaignVec2 InteractionPositionForPlayer
		{
			get
			{
				return base.MapEntity.GetInteractionPosition(MobileParty.MainParty);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00008EFD File Offset: 0x000070FD
		public override MapEntityVisual AttachedTo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00008F00 File Offset: 0x00007100
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00008F08 File Offset: 0x00007108
		public GameEntity Entity { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00008F14 File Offset: 0x00007114
		private Scene MapScene
		{
			get
			{
				if (this._mapScene == null && Campaign.Current != null && Campaign.Current.MapSceneWrapper != null)
				{
					this._mapScene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
				}
				return this._mapScene;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00008F62 File Offset: 0x00007162
		public AnchorVisual(AnchorPoint mapEntity) : base(mapEntity)
		{
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008F78 File Offset: 0x00007178
		public override Vec3 GetVisualPosition()
		{
			return base.MapEntity.Position.AsVec3();
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00008F98 File Offset: 0x00007198
		public override bool IsVisibleOrFadingOut()
		{
			return !base.MapEntity.Owner.IsTransitionInProgress;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00008FAD File Offset: 0x000071AD
		public override void OnHover()
		{
			InformationManager.ShowTooltip(typeof(AnchorPoint), new object[]
			{
				base.MapEntity
			});
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00008FCD File Offset: 0x000071CD
		public override bool OnMapClick(bool followModifierUsed)
		{
			MobileParty.MainParty.SetMoveGoToInteractablePoint(base.MapEntity, 3);
			return true;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008FE1 File Offset: 0x000071E1
		public override void ReleaseResources()
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00008FE3 File Offset: 0x000071E3
		public override void OnOpenEncyclopedia()
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008FE5 File Offset: 0x000071E5
		public void OnStartup()
		{
			if (this.Entity != null)
			{
				this.OnVisualUpdate();
				return;
			}
			this.RefreshGameEntity();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00009004 File Offset: 0x00007204
		public void OnRemoved()
		{
			if (PartyBase.MainParty.Ships.Count > 0)
			{
				this.Entity.SetVisibilityExcludeParents(false);
				return;
			}
			base.MapEntity.ResetPosition();
			GameEntity entity = this.Entity;
			if (entity != null)
			{
				entity.Remove(111);
			}
			this.Entity = null;
			this.ResetVersionCache();
			this._sailVisuals.Clear();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009068 File Offset: 0x00007268
		public void OnVisualUpdate()
		{
			Ship flagShip = PartyBase.MainParty.FlagShip;
			if (this._flagshipHull == null || this._flagshipHull != flagShip.ShipHull)
			{
				if (this.Entity != null)
				{
					MapScreen.VisualsOfEntities.Remove(this.Entity.Pointer);
					GameEntity entity = this.Entity;
					if (entity != null)
					{
						entity.Remove(111);
					}
				}
				this.RefreshGameEntity();
				return;
			}
			if (flagShip.VersionNo != this._cachedVersion)
			{
				this.UpdateVersionCache();
				NavalDLCViewHelpers.ShipVisualHelper.RefreshShipVisuals(this.Entity.WeakEntity, flagShip, this._sailVisuals);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00009100 File Offset: 0x00007300
		private void UpdateVersionCache()
		{
			Ship flagShip = PartyBase.MainParty.FlagShip;
			this._cachedVersion = flagShip.VersionNo;
			this._flagshipHull = flagShip.ShipHull;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00009130 File Offset: 0x00007330
		private void ResetVersionCache()
		{
			this._flagshipHull = null;
			this._cachedVersion = 0U;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009140 File Offset: 0x00007340
		private void RefreshGameEntity()
		{
			this.UpdateVersionCache();
			this.Entity = NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(PartyBase.MainParty, this.MapScene);
			NavalDLCViewHelpers.ShipVisualHelper.CollectSailVisuals(this.Entity.WeakEntity, this._sailVisuals);
			this.Entity.SetVisibilityExcludeParents(false);
			GameEntityPhysicsExtensions.AddSphereAsBody(this.Entity, new Vec3(0f, 0f, 0f, -1f), 3f, 144);
			this.UpdateAnchorVisualPosition();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000091C0 File Offset: 0x000073C0
		internal void UpdateAnchorVisualPosition()
		{
			MatrixFrame matrixFrame = this.CalculateAnchorFrame(base.MapEntity);
			this.Entity.SetFrame(ref matrixFrame, true);
			this.Entity.SetVisibilityExcludeParents(true);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000091F4 File Offset: 0x000073F4
		private MatrixFrame CalculateAnchorFrame(AnchorPoint anchor)
		{
			Vec2 vec = (anchor.GetInteractionPosition(anchor.Owner).ToVec2() - anchor.Position.ToVec2()).Normalized();
			Vec3 localScale = this.Entity.GetLocalScale();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = this.GetVisualPosition();
			identity.rotation.f.AsVec2 = vec.RightVec();
			identity.rotation.f.NormalizeWithoutChangingZ();
			identity.rotation.Orthonormalize();
			identity.rotation.ApplyScaleLocal(ref localScale);
			return identity;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009296 File Offset: 0x00007496
		private bool CanHaveAnchor()
		{
			return base.MapEntity.Owner.HasNavalNavigationCapability && base.MapEntity.IsValid && !base.MapEntity.IsDisabled;
		}

		// Token: 0x04000089 RID: 137
		private ShipHull _flagshipHull;

		// Token: 0x0400008A RID: 138
		private uint _cachedVersion;

		// Token: 0x0400008B RID: 139
		private List<SailVisual> _sailVisuals = new List<SailVisual>();

		// Token: 0x0400008C RID: 140
		private Scene _mapScene;
	}
}
