using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions.Objects;
using NavalDLC.View.Map.Visuals;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.View
{
	// Token: 0x02000006 RID: 6
	public class NavalDLCViewHelpers
	{
		// Token: 0x0200003E RID: 62
		public static class ShipVisualHelper
		{
			// Token: 0x060001D7 RID: 471 RVA: 0x0000D898 File Offset: 0x0000BA98
			public static GameEntity GetFlagshipEntity(PartyBase party, Scene scene)
			{
				if (party.Ships.Count > 0)
				{
					Ship flagShip = party.FlagShip;
					return NavalDLCViewHelpers.ShipVisualHelper.GetShipEntityForCampaign(flagShip, scene, flagShip.GetShipVisualSlotInfos());
				}
				float num = 0.4f;
				MatrixFrame identity = MatrixFrame.Identity;
				GameEntity gameEntity = GameEntity.CreateEmpty(scene, true, true, true);
				gameEntity.AddMultiMesh(MetaMesh.GetCopy("boat_sail_on", true, false), true);
				identity.rotation.ApplyScaleLocal(num);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x0000D908 File Offset: 0x0000BB08
			public static GameEntity GetShipEntity(Ship ship, Scene scene, List<ShipVisualSlotInfo> selectedPieces, bool createPhysics = false)
			{
				MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(ship.ShipHull.MissionShipObjectId);
				int randomValue = ship.RandomValue;
				float mapVisualScale = ship.ShipHull.MapVisualScale;
				string text = (@object != null) ? @object.Prefab : null;
				ValueTuple<uint, uint> sailColors = ShipHelper.GetSailColors(ship, null);
				uint item = sailColors.Item1;
				uint item2 = sailColors.Item2;
				GameEntity gameEntity = VisualShipFactory.CreateVisualShip(text, scene, selectedPieces, randomValue, ship.HitPoints / ship.MaxHitPoints, item, item2, createPhysics);
				ShipVisual firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null && sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
							{
								NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, ShipHelper.GetShipBanner(ship, null), false);
							}
						}
					}
				}
				if (gameEntity != null)
				{
					GameEntityPhysicsExtensions.SetPhysicsState(gameEntity, false, true);
				}
				gameEntity.SetBodyFlags(144);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.ApplyScaleLocal(mapVisualScale);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x0000DA40 File Offset: 0x0000BC40
			public static GameEntity GetShipEntityForCampaign(Ship ship, Scene scene, List<ShipVisualSlotInfo> selectedPieces)
			{
				MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(ship.ShipHull.MissionShipObjectId);
				int randomValue = ship.RandomValue;
				float mapVisualScale = ship.ShipHull.MapVisualScale;
				string text = (@object != null) ? @object.Prefab : null;
				ValueTuple<uint, uint> sailColors = ShipHelper.GetSailColors(ship, null);
				uint item = sailColors.Item1;
				uint item2 = sailColors.Item2;
				GameEntity gameEntity = VisualShipFactory.CreateVisualShipForCampaign(text, scene, selectedPieces, randomValue, item, item2);
				ShipVisual firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null && sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
							{
								NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, ShipHelper.GetShipBanner(ship, null), false);
							}
						}
					}
				}
				if (gameEntity != null)
				{
					GameEntityPhysicsExtensions.SetPhysicsState(gameEntity, false, true);
				}
				gameEntity.SetBodyFlags(144);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.ApplyScaleLocal(mapVisualScale);
				gameEntity.SetFrame(ref identity, true);
				return gameEntity;
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000DB68 File Offset: 0x0000BD68
			public static void CollectSailVisuals(WeakGameEntity shipEntity, List<SailVisual> sailVisuals)
			{
				sailVisuals.Clear();
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								sailVisual.SailEnabled = false;
								sailVisual.SetFoldSailStepMultiplier(0.3f);
								sailVisual.SetFoldSailDuration(0.4f);
								sailVisual.SetUnfoldSailDuration(0.2f);
								sailVisual.FoldAnimationEnabled = false;
								sailVisuals.Add(sailVisual);
							}
						}
					}
				}
			}

			// Token: 0x060001DB RID: 475 RVA: 0x0000DC04 File Offset: 0x0000BE04
			public static void FoldSails(List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.SailEnabled = false;
				}
			}

			// Token: 0x060001DC RID: 476 RVA: 0x0000DC50 File Offset: 0x0000BE50
			public static void UnfoldSails(List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.SailEnabled = true;
				}
			}

			// Token: 0x060001DD RID: 477 RVA: 0x0000DC9C File Offset: 0x0000BE9C
			public static void RefreshShipVisuals(WeakGameEntity shipEntity, Ship ship, List<SailVisual> sailVisuals)
			{
				VisualShipFactory.RefreshUpgrades(shipEntity, ship.GetShipVisualSlotInfos());
				ValueTuple<uint, uint> sailColors = ShipHelper.GetSailColors(ship, null);
				foreach (SailVisual sailVisual in sailVisuals)
				{
					sailVisual.ShipVisual.SailColors = sailColors;
					sailVisual.ShipVisual.Health = ship.HitPoints / ship.MaxHitPoints;
					sailVisual.RefreshSailVisual();
				}
				NavalDLCViewHelpers.ShipVisualHelper.UpdateBanner(ShipHelper.GetShipBanner(ship, null), sailVisuals);
				foreach (Mesh mesh in shipEntity.GetAllMeshesWithTag("faction_color"))
				{
					mesh.Color = sailColors.Item1;
					mesh.Color2 = sailColors.Item2;
				}
			}

			// Token: 0x060001DE RID: 478 RVA: 0x0000DD80 File Offset: 0x0000BF80
			public static void RefreshShipVisuals(GameEntity shipEntity, List<ShipVisualSlotInfo> selectedPieces, uint sailColor1, uint sailColor2, Banner banner, float healthPercent)
			{
				VisualShipFactory.RefreshUpgrades(shipEntity.WeakEntity, selectedPieces);
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.SailColors = new ValueTuple<uint, uint>(sailColor1, sailColor2);
					firstScriptOfType.Health = healthPercent;
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								if (sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
								{
									NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, banner, false);
								}
								sailVisual.RefreshSailVisual();
							}
						}
					}
				}
				foreach (Mesh mesh in shipEntity.GetAllMeshesWithTag("faction_color"))
				{
					mesh.Color = sailColor1;
					mesh.Color2 = sailColor2;
				}
			}

			// Token: 0x060001DF RID: 479 RVA: 0x0000DE7C File Offset: 0x0000C07C
			private static void UpdateBanner(Banner banner, List<SailVisual> sailVisuals)
			{
				foreach (SailVisual sailVisual in sailVisuals)
				{
					if (sailVisual.SailTopBannerEntity != null && sailVisual.SailTopBannerEntity.HasTag("banner_with_faction_color"))
					{
						NavalDLCViewHelpers.ShipVisualHelper.SetBanner(sailVisual.SailTopBannerEntity, banner, true);
					}
				}
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
			private static void SetBanner(GameEntity bannerEntity, Banner banner, bool isUpdated = false)
			{
				NavalDLCViewHelpers.ShipVisualHelper.<>c__DisplayClass11_0 CS$<>8__locals1 = new NavalDLCViewHelpers.ShipVisualHelper.<>c__DisplayClass11_0();
				CS$<>8__locals1.bannerEntity = bannerEntity;
				CS$<>8__locals1.isUpdated = isUpdated;
				BannerDebugInfo bannerDebugInfo = BannerDebugInfo.CreateManual("SetBanner");
				BannerVisualExtensions.GetTableauTextureLarge(banner, ref bannerDebugInfo, new Action<Texture>(CS$<>8__locals1.<SetBanner>g__onTextureRendered|0));
			}

			// Token: 0x040000EE RID: 238
			private const string BannerTag = "banner_with_faction_color";

			// Token: 0x040000EF RID: 239
			private const float AnimationSpeedMultiplier = 0.1f;
		}

		// Token: 0x0200003F RID: 63
		public static class BannerVisualHelper
		{
			// Token: 0x060001E1 RID: 481 RVA: 0x0000DF34 File Offset: 0x0000C134
			public static MetaMesh GetBannerOfCharacter(Banner banner, string bannerMeshName)
			{
				MetaMesh copy = MetaMesh.GetCopy(bannerMeshName, true, false);
				for (int i = 0; i < copy.MeshCount; i++)
				{
					Mesh meshAtIndex = copy.GetMeshAtIndex(i);
					if (!meshAtIndex.HasTag("dont_use_tableau"))
					{
						Material material = meshAtIndex.GetMaterial();
						Material tableauMaterial = null;
						Tuple<Material, Banner> key = new Tuple<Material, Banner>(material, banner);
						if (MapScreen.Instance.CharacterBannerMaterialCache.ContainsKey(key))
						{
							tableauMaterial = MapScreen.Instance.CharacterBannerMaterialCache[key];
						}
						else
						{
							tableauMaterial = material.CreateCopy();
							Action<Texture> action = delegate(Texture tex)
							{
								tableauMaterial.SetTexture(1, tex);
								uint num = (uint)tableauMaterial.GetShader().GetMaterialShaderFlagMask("use_tableau_blending", true);
								ulong shaderFlags = tableauMaterial.GetShaderFlags();
								tableauMaterial.SetShaderFlags(shaderFlags | (ulong)num);
							};
							BannerDebugInfo bannerDebugInfo = BannerDebugInfo.CreateManual("GetBannerOfCharacter");
							BannerVisualExtensions.GetTableauTextureLarge(banner, ref bannerDebugInfo, action);
							MapScreen.Instance.CharacterBannerMaterialCache[key] = tableauMaterial;
						}
						meshAtIndex.SetMaterial(tableauMaterial);
					}
				}
				return copy;
			}
		}

		// Token: 0x02000040 RID: 64
		public static class BlockadeVisualHelper
		{
			// Token: 0x060001E2 RID: 482 RVA: 0x0000E01C File Offset: 0x0000C21C
			public static List<Vec3> GetPositionsOnBlockadeArc(Settlement settlement, int numberOfArcs, int numberOfPositions, float angle, float distanceBetweenArcs)
			{
				CampaignVec2 portPosition = settlement.PortPosition;
				Vec2 vec = settlement.PortPosition.ToVec2() - settlement.Position.ToVec2();
				List<Vec3> list = new List<Vec3>();
				Vec2 vec2 = vec.Normalized();
				vec2.RotateCCW(-angle / 2f);
				Vec2 vec3 = vec2;
				int num = 1;
				while (numberOfArcs >= num && numberOfPositions > 0)
				{
					int num2 = MathF.Min(num, numberOfPositions);
					for (int i = 0; i < num2; i++)
					{
						Vec3 item = ((num == 1) ? portPosition : (portPosition + vec3 * (float)(num - 1) * distanceBetweenArcs)).AsVec3();
						vec3.RotateCCW(angle / (float)MathF.Max(1, num2 - 1));
						list.Add(item);
					}
					vec3 = vec2;
					numberOfPositions -= num;
					num++;
				}
				return list;
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000E0F8 File Offset: 0x0000C2F8
			public static void AddBlockadeVisuals(Dictionary<Ship, NavalMobilePartyVisual.BlockadeShipVisual> shipToBlockadeShipVisualCache, PartyBase party, GameEntity strategicEntity)
			{
				int num = 0;
				int num2 = 0;
				SiegeEvent siegeEvent = party.MobileParty.SiegeEvent;
				Settlement besiegedSettlement = siegeEvent.BesiegedSettlement;
				BlockadePositionScript firstScriptOfType = SettlementVisualManager.Current.GetSettlementVisual(besiegedSettlement).StrategicEntity.GetFirstScriptOfType<BlockadePositionScript>();
				IEnumerable<PartyBase> involvedPartiesForEventType = siegeEvent.BesiegerCamp.GetInvolvedPartiesForEventType(5);
				MobileParty leaderParty = siegeEvent.BesiegerCamp.LeaderParty;
				if (firstScriptOfType != null)
				{
					if (!Extensions.IsEmpty<KeyValuePair<Ship, NavalMobilePartyVisual.BlockadeShipVisual>>(shipToBlockadeShipVisualCache))
					{
						foreach (KeyValuePair<Ship, NavalMobilePartyVisual.BlockadeShipVisual> keyValuePair in shipToBlockadeShipVisualCache)
						{
							keyValuePair.Value.ShipEntity.SetVisibilityExcludeParents(false);
						}
					}
					Vec3 centerOfArc;
					List<List<Vec3>> blockadeArc = firstScriptOfType.GetBlockadeArc(involvedPartiesForEventType.Sum((PartyBase p) => p.Ships.Count), ref centerOfArc);
					int num3 = (leaderParty.Ships.Count > 0) ? (blockadeArc[0].Count / 2) : -1;
					foreach (PartyBase partyBase in involvedPartiesForEventType)
					{
						if (num == blockadeArc.Count)
						{
							break;
						}
						if (!Extensions.IsEmpty<Ship>(partyBase.Ships))
						{
							Ship flagShip = partyBase.FlagShip;
							if (leaderParty.Party == partyBase)
							{
								if (partyBase == party)
								{
									NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual;
									if (!shipToBlockadeShipVisualCache.TryGetValue(flagShip, out blockadeShipVisual))
									{
										blockadeShipVisual = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(partyBase, strategicEntity.Scene));
										shipToBlockadeShipVisualCache[flagShip] = blockadeShipVisual;
									}
									NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[0][num3], blockadeShipVisual.ShipEntity, centerOfArc);
								}
							}
							else
							{
								if (num2 == num3 && num == 0)
								{
									num2++;
								}
								if (num2 < blockadeArc[num].Count && partyBase == party)
								{
									NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual2;
									if (!shipToBlockadeShipVisualCache.TryGetValue(flagShip, out blockadeShipVisual2))
									{
										blockadeShipVisual2 = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(partyBase, strategicEntity.Scene));
										shipToBlockadeShipVisualCache[flagShip] = blockadeShipVisual2;
									}
									NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[num][num2], blockadeShipVisual2.ShipEntity, centerOfArc);
								}
								num2++;
							}
							if (num2 >= blockadeArc[num].Count)
							{
								num++;
								num2 = 0;
							}
						}
					}
					if (num < blockadeArc.Count)
					{
						foreach (PartyBase partyBase2 in involvedPartiesForEventType)
						{
							if (num == blockadeArc.Count)
							{
								break;
							}
							if (partyBase2.Ships.Count<Ship>() > 1)
							{
								List<Ship> list;
								if (partyBase2 != party)
								{
									list = partyBase2.Ships;
								}
								else
								{
									list = Extensions.ToMBList<Ship>(from x in partyBase2.Ships
									orderby x.FlagshipScore descending
									select x);
								}
								foreach (Ship ship in list)
								{
									if (num == blockadeArc.Count)
									{
										break;
									}
									if (ship != partyBase2.FlagShip)
									{
										if (num2 == num3 && num == 0)
										{
											num2++;
										}
										if (partyBase2 == party)
										{
											NavalMobilePartyVisual.BlockadeShipVisual blockadeShipVisual3;
											if (!shipToBlockadeShipVisualCache.TryGetValue(ship, out blockadeShipVisual3))
											{
												blockadeShipVisual3 = NavalDLCViewHelpers.BlockadeVisualHelper.CreateBlockadeShipVisual(NavalDLCViewHelpers.ShipVisualHelper.GetShipEntityForCampaign(ship, strategicEntity.Scene, ship.GetShipVisualSlotInfos()));
												shipToBlockadeShipVisualCache[ship] = blockadeShipVisual3;
											}
											NavalDLCViewHelpers.BlockadeVisualHelper.InitializeBlockadeVisual(blockadeArc[num][num2], blockadeShipVisual3.ShipEntity, centerOfArc);
										}
										num2++;
										if (num2 >= blockadeArc[num].Count)
										{
											num++;
											num2 = 0;
										}
									}
								}
							}
						}
					}
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000E4EC File Offset: 0x0000C6EC
			private static NavalMobilePartyVisual.BlockadeShipVisual CreateBlockadeShipVisual(GameEntity shipEntity)
			{
				return new NavalMobilePartyVisual.BlockadeShipVisual
				{
					ShipEntity = shipEntity,
					RockingPhase = MBRandom.RandomFloatRanged(-3.1415927f, 3.1415927f)
				};
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x0000E520 File Offset: 0x0000C720
			private static void InitializeBlockadeVisual(Vec3 position, GameEntity shipEntity, Vec3 centerOfArc)
			{
				Vec2 vec = position.AsVec2 - centerOfArc.AsVec2;
				MatrixFrame frame = shipEntity.GetFrame();
				frame.origin = position;
				float num = vec.AngleBetween(frame.rotation.f.AsVec2);
				frame.Rotate(1.5707964f - num, ref Vec3.Up);
				shipEntity.SetFrame(ref frame, true);
				shipEntity.SetVisibilityExcludeParents(true);
				ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SailVisual sailVisual;
							if ((sailVisual = (enumerator.Current as SailVisual)) != null)
							{
								sailVisual.SailEnabled = false;
								sailVisual.SetFoldSailStepMultiplier(0.3f);
								sailVisual.SetFoldSailDuration(0.4f);
								sailVisual.SetUnfoldSailDuration(0.2f);
								sailVisual.FoldAnimationEnabled = false;
							}
						}
					}
				}
			}

			// Token: 0x040000F0 RID: 240
			private const float AnimationSpeedMultiplier = 0.1f;
		}
	}
}
