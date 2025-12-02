using System;
using NavalDLC.Map;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010A RID: 266
	public class NavalDLCMobilePartyAIModel : MobilePartyAIModel
	{
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x000833A3 File Offset: 0x000815A3
		private IPiratePatrolBehavior PiratePatrolBehavior
		{
			get
			{
				if (this._piratePatrolBehavior == null)
				{
					this._piratePatrolBehavior = Campaign.Current.GetCampaignBehavior<IPiratePatrolBehavior>();
				}
				return this._piratePatrolBehavior;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x000833C3 File Offset: 0x000815C3
		public override float AiCheckInterval
		{
			get
			{
				return base.BaseModel.AiCheckInterval;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x000833D0 File Offset: 0x000815D0
		public override float FleeToNearbyPartyRadius
		{
			get
			{
				return base.BaseModel.FleeToNearbyPartyRadius;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x000833DD File Offset: 0x000815DD
		public override float FleeToNearbySettlementRadius
		{
			get
			{
				return base.BaseModel.FleeToNearbySettlementRadius;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x000833EA File Offset: 0x000815EA
		public override float HideoutPatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.HideoutPatrolDistanceAsDays;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x000833F7 File Offset: 0x000815F7
		public override float FortificationPatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.FortificationPatrolDistanceAsDays;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00083404 File Offset: 0x00081604
		public override float VillagePatrolDistanceAsDays
		{
			get
			{
				return base.BaseModel.VillagePatrolDistanceAsDays;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x00083411 File Offset: 0x00081611
		public override float SettlementDefendingNearbyPartyCheckRadius
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00083418 File Offset: 0x00081618
		public override float SettlementDefendingWaitingPositionRadius
		{
			get
			{
				return 3f;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x0008341F File Offset: 0x0008161F
		public override float NeededFoodsInDaysThresholdForSiege
		{
			get
			{
				return base.BaseModel.NeededFoodsInDaysThresholdForSiege;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x0008342C File Offset: 0x0008162C
		public override float NeededFoodsInDaysThresholdForRaid
		{
			get
			{
				return base.BaseModel.NeededFoodsInDaysThresholdForRaid;
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0008343C File Offset: 0x0008163C
		public override float GetPatrolRadius(MobileParty mobileParty, CampaignVec2 patrolPoint)
		{
			if (!patrolPoint.IsOnLand && patrolPoint.IsValid())
			{
				if (mobileParty.IsBandit && this.PiratePatrolBehavior != null)
				{
					return this.PiratePatrolBehavior.GetPatrolRadius(mobileParty);
				}
				if (mobileParty.IsLordParty)
				{
					if (!mobileParty.IsCurrentlyAtSea)
					{
						return 0f;
					}
					float num = MBMath.Map(mobileParty.TargetSettlement.NearbyNavalThreatIntensity, 0f, 2f, 1f, 0.5f);
					return base.BaseModel.GetPatrolRadius(mobileParty, patrolPoint) * num;
				}
				else if (mobileParty.IsPatrolParty)
				{
					return Campaign.Current.EstimatedAverageBanditPartyNavalSpeed * (float)CampaignTime.HoursInDay * 0.5f;
				}
			}
			return base.BaseModel.GetPatrolRadius(mobileParty, patrolPoint);
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x000834F5 File Offset: 0x000816F5
		public override bool ShouldPartyCheckInitiativeBehavior(MobileParty mobileParty)
		{
			return base.BaseModel.ShouldPartyCheckInitiativeBehavior(mobileParty);
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00083504 File Offset: 0x00081704
		public override void GetBestInitiativeBehavior(MobileParty mobileParty, out AiBehavior bestInitiativeBehavior, out MobileParty bestInitiativeTargetParty, out float bestInitiativeBehaviorScore, out Vec2 averageEnemyVec)
		{
			base.BaseModel.GetBestInitiativeBehavior(mobileParty, ref bestInitiativeBehavior, ref bestInitiativeTargetParty, ref bestInitiativeBehaviorScore, ref averageEnemyVec);
			float num = (mobileParty.ShortTermBehavior == 10 && mobileParty.ShortTermTargetParty == null) ? 0.7f : 0.5f;
			Storm storm = null;
			float num2 = float.MaxValue;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive)
				{
					num2 = storm2.CurrentPosition.Distance(mobileParty.Position.ToVec2());
					if (num2 < storm2.EffectRadius)
					{
						storm = storm2;
					}
				}
			}
			if (storm != null && mobileParty.IsCurrentlyAtSea)
			{
				float num3 = 1f - num2 / storm.EffectRadius;
				float num4 = LinQuick.SumQ<Ship>(mobileParty.Ships, (Ship x) => x.HitPoints / x.MaxHitPoints) / (float)mobileParty.Ships.Count - num;
				if (num3 - num4 > 0f)
				{
					bestInitiativeBehaviorScore = 5f;
					bestInitiativeTargetParty = null;
					if (NavalDLCManager.Instance.GameModels.MapStormModel.CanPartyGetDamagedByStorm(mobileParty))
					{
						bool debugVisualsEnabled = NavalDLCManager.Instance.StormManager.DebugVisualsEnabled;
						averageEnemyVec = storm.CurrentPosition - mobileParty.Position.ToVec2();
						bestInitiativeBehavior = 10;
						return;
					}
					if (mobileParty.CurrentSettlement != null)
					{
						bestInitiativeBehavior = 0;
					}
				}
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00083698 File Offset: 0x00081898
		public override bool ShouldConsiderAttacking(MobileParty party, MobileParty targetParty)
		{
			return (!NavalStorylineData.IsNavalStoryLineActive() || (!targetParty.IsNavalStorylineQuestParty() && !targetParty.IsMainParty) || party.IsBandit) && (!party.IsBandit || !party.IsCurrentlyAtSea || !Campaign.Current.Models.BanditDensityModel.IsPositionInsideNavalSafeZone(targetParty.Position)) && base.BaseModel.ShouldConsiderAttacking(party, targetParty);
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00083701 File Offset: 0x00081901
		public override bool ShouldConsiderAvoiding(MobileParty party, MobileParty targetParty)
		{
			return (party.IsCurrentlyAtSea == targetParty.IsCurrentlyAtSea || party.CurrentSettlement == null) && base.BaseModel.ShouldConsiderAvoiding(party, targetParty);
		}

		// Token: 0x04000A0A RID: 2570
		private IPiratePatrolBehavior _piratePatrolBehavior;
	}
}
