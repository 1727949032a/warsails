using System;
using NavalDLC.View.Map.Visuals;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Managers
{
	// Token: 0x02000036 RID: 54
	public class AnchorVisualManager : EntityVisualManagerBase<AnchorPoint>
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000C792 File Offset: 0x0000A992
		public static AnchorVisualManager Current
		{
			get
			{
				return SandBoxViewSubModule.SandBoxViewVisualManager.GetEntityComponent<AnchorVisualManager>();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000C79E File Offset: 0x0000A99E
		public override int Priority
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000C7AA File Offset: 0x0000A9AA
		public override MapEntityVisual<AnchorPoint> GetVisualOfEntity(AnchorPoint entity)
		{
			return this._anchorVisual;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
		protected override void OnInitialize()
		{
			base.OnInitialize();
			if (this.CanPartyHaveAnchor())
			{
				if (this._anchorVisual == null)
				{
					this.CreateNewVisual();
				}
				else
				{
					this._anchorVisual.OnVisualUpdate();
				}
			}
			this._anchorCircleDecal = MapScreen.DecalEntity.Create(base.MapScene, "decal_city_circle_a", "TownCircle");
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000C808 File Offset: 0x0000AA08
		public override bool OnVisualIntersected(Ray mouseRay, UIntPtr[] intersectedEntityIDs, Intersection[] intersectionInfos, int entityCount, Vec3 worldMouseNear, Vec3 worldMouseFar, Vec3 terrainIntersectionPoint, ref MapEntityVisual hoveredVisual, ref MapEntityVisual selectedVisual)
		{
			for (int i = entityCount - 1; i >= 0; i--)
			{
				UIntPtr uintPtr = intersectedEntityIDs[i];
				MapEntityVisual mapEntityVisual;
				if (uintPtr != UIntPtr.Zero && MapScreen.VisualsOfEntities.TryGetValue(uintPtr, out mapEntityVisual) && mapEntityVisual is AnchorVisual && mapEntityVisual.IsVisibleOrFadingOut())
				{
					hoveredVisual = mapEntityVisual;
					selectedVisual = mapEntityVisual;
				}
			}
			return selectedVisual != null;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000C864 File Offset: 0x0000AA64
		public override void OnVisualTick(MapScreen screen, float realDt, float dt)
		{
			bool flag = false;
			MatrixFrame identity = MatrixFrame.Identity;
			if (this._anchorVisual != null && ((MobileParty.MainParty.Ai.AiBehaviorInteractable != null && MobileParty.MainParty.Ai.AiBehaviorInteractable is AnchorPoint) || (MapScreen.Instance.CurrentVisualOfTooltip != null && MapScreen.Instance.CurrentVisualOfTooltip is AnchorVisual)))
			{
				flag = true;
				identity.origin = this._anchorVisual.GetVisualPosition();
			}
			this._anchorCircleDecal.GameEntity.SetVisibilityExcludeParents(flag);
			if (flag)
			{
				this._anchorCircleDecal.Decal.SetVectorArgument(1f, 1f, 0f, 0f);
				this._anchorCircleDecal.Decal.SetFactor1Linear(4291596077U);
				this._anchorCircleDecal.GameEntity.SetGlobalFrame(ref identity, true);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000C93C File Offset: 0x0000AB3C
		public override void OnTick(float realDt, float dt)
		{
			base.OnTick(realDt, dt);
			AnchorVisual anchorVisual = this._anchorVisual;
			bool flag = ((anchorVisual != null) ? anchorVisual.Entity : null) != null && this._anchorVisual.Entity.IsVisibleIncludeParents() && (this._anchorVisual.MapEntity != MobileParty.MainParty.Anchor || !MobileParty.MainParty.IsActive || MobileParty.MainParty.Anchor.IsDisabled);
			if (this._anchorVisual != null && (flag || PartyBase.MainParty.Ships.Count == 0))
			{
				this.RemoveAnchorVisual();
			}
			if (this._anchorVisual != null && this.CanPartyHaveAnchor())
			{
				this.UpdateAnchorVisual();
			}
			if (this._cachedPosition != MobileParty.MainParty.Anchor.Position && (this._cachedPosition.IsValid() || MobileParty.MainParty.Anchor.IsValid) && !MobileParty.MainParty.Anchor.IsDisabled)
			{
				this.OnAnchorPositionUpdated();
				this._cachedPosition = MobileParty.MainParty.Anchor.Position;
			}
			if (this._cachedDisabledValue != MobileParty.MainParty.Anchor.IsDisabled)
			{
				this.OnAnchorPositionUpdated();
				this._cachedDisabledValue = MobileParty.MainParty.Anchor.IsDisabled;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000CA86 File Offset: 0x0000AC86
		internal void OnAnchorPositionUpdated()
		{
			if (this._anchorVisual == null)
			{
				if (this.CanPartyHaveAnchor())
				{
					this.CreateNewVisual();
				}
				return;
			}
			if (this.CanPartyHaveAnchor())
			{
				this._anchorVisual.UpdateAnchorVisualPosition();
				return;
			}
			this.RemoveAnchorVisual();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000CAB9 File Offset: 0x0000ACB9
		private bool CanPartyHaveAnchor()
		{
			return MobileParty.MainParty.IsActive && MobileParty.MainParty.Anchor.IsValid && MobileParty.MainParty.HasNavalNavigationCapability && !MobileParty.MainParty.Anchor.IsDisabled;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
		private void CreateNewVisual()
		{
			this._anchorVisual = new AnchorVisual(MobileParty.MainParty.Anchor);
			this._anchorVisual.OnStartup();
			this._cachedPosition = this._anchorVisual.MapEntity.Position;
			MapScreen.VisualsOfEntities.Add(this._anchorVisual.Entity.Pointer, this._anchorVisual);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000CB5B File Offset: 0x0000AD5B
		private void RemoveAnchorVisual()
		{
			MapScreen.VisualsOfEntities.Remove(this._anchorVisual.Entity.Pointer);
			this._anchorVisual.OnRemoved();
			this._cachedPosition = CampaignVec2.Invalid;
			this._anchorVisual = null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000CB98 File Offset: 0x0000AD98
		private void UpdateAnchorVisual()
		{
			this._anchorVisual.OnVisualUpdate();
			AnchorVisual anchorVisual = this._anchorVisual;
			if (((anchorVisual != null) ? anchorVisual.Entity : null) != null && !MapScreen.VisualsOfEntities.ContainsKey(this._anchorVisual.Entity.Pointer))
			{
				MapScreen.VisualsOfEntities.Add(this._anchorVisual.Entity.Pointer, this._anchorVisual);
			}
		}

		// Token: 0x040000BA RID: 186
		private const float DecalEntityHeight = 1f;

		// Token: 0x040000BB RID: 187
		private const uint DecalColor = 4291596077U;

		// Token: 0x040000BC RID: 188
		private AnchorVisual _anchorVisual;

		// Token: 0x040000BD RID: 189
		private MapScreen.DecalEntity _anchorCircleDecal;

		// Token: 0x040000BE RID: 190
		private CampaignVec2 _cachedPosition;

		// Token: 0x040000BF RID: 191
		private bool _cachedDisabledValue;
	}
}
