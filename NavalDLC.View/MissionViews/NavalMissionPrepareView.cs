using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace NavalDLC.View.MissionViews
{
	// Token: 0x0200001E RID: 30
	public class NavalMissionPrepareView : MissionView
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00006BAC File Offset: 0x00004DAC
		private string BannerTag
		{
			get
			{
				return "banner_with_faction_color";
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this._navalShipsLogic.ShipsSwappedBetweenFormationsEvent += this.StartBannerChangeAnimationForShip;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006C08 File Offset: 0x00004E08
		public void OnShipSpawned(MissionShip missionShip)
		{
			foreach (GameEntity bannerEntity in missionShip.BannerEntities)
			{
				this.SetOwnerBanner(bannerEntity, missionShip.Banner);
			}
			foreach (GameEntity sailEntity in missionShip.SailMeshEntities)
			{
				ValueTuple<uint, uint> sailColors = missionShip.SailColors;
				uint item = sailColors.Item1;
				uint item2 = sailColors.Item2;
				this.SetSailColors(sailEntity, item, item2);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006CBC File Offset: 0x00004EBC
		private void SetSailColors(GameEntity sailEntity, uint sailColor1, uint sailColor2)
		{
			if (sailEntity.Skeleton != null)
			{
				foreach (Mesh mesh in sailEntity.Skeleton.GetAllMeshes())
				{
					if (mesh.HasTag("faction_color"))
					{
						mesh.Color = sailColor1;
						mesh.Color2 = sailColor2;
					}
				}
			}
			foreach (Mesh mesh2 in sailEntity.GetAllMeshesWithTag("faction_color"))
			{
				mesh2.Color = sailColor1;
				mesh2.Color2 = sailColor2;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006D78 File Offset: 0x00004F78
		private void SetOwnerBanner(GameEntity bannerEntity, Banner ownerBanner)
		{
			BannerDebugInfo bannerDebugInfo = BannerDebugInfo.CreateManual(base.GetType().Name);
			BannerVisualExtensions.GetTableauTextureLarge(ownerBanner, ref bannerDebugInfo, delegate(Texture tex)
			{
				this.OnTextureRendered(tex, bannerEntity);
			});
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006DC0 File Offset: 0x00004FC0
		private void OnTextureRendered(Texture tex, GameEntity bannerEntity)
		{
			List<Mesh> list = bannerEntity.GetAllMeshesWithTag(this.BannerTag).ToList<Mesh>();
			if (Extensions.IsEmpty<Mesh>(list))
			{
				list.Add(bannerEntity.GetFirstMesh());
			}
			foreach (Mesh mesh in list)
			{
				if (mesh != null)
				{
					Material material = mesh.GetMaterial().CreateCopy();
					material.SetTexture(1, tex);
					uint num = (uint)material.GetShader().GetMaterialShaderFlagMask("use_tableau_blending", true);
					ulong shaderFlags = material.GetShaderFlags();
					material.SetShaderFlags(shaderFlags | (ulong)num);
					mesh.SetMaterial(material);
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006E7C File Offset: 0x0000507C
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006E9C File Offset: 0x0000509C
		public void StartBannerChangeAnimationForShip(MissionShip ship, MissionShip ship2, Formation formation, Formation formation2)
		{
			Banner banner = ship.Banner;
			BannerDebugInfo bannerDebugInfo = BannerDebugInfo.CreateManual(base.GetType().Name);
			BannerVisualExtensions.GetTableauTextureLarge(banner, ref bannerDebugInfo, delegate(Texture tex)
			{
				this.OnCaptureBannerTextureRendered(tex, ship);
			});
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006EF0 File Offset: 0x000050F0
		private void OnCaptureBannerTextureRendered(Texture newTexture, MissionShip ship)
		{
			foreach (MissionSail missionSail in ship.Sails)
			{
				missionSail.StartShipCaptureAnimation(newTexture);
			}
		}

		// Token: 0x0400004C RID: 76
		private NavalShipsLogic _navalShipsLogic;
	}
}
