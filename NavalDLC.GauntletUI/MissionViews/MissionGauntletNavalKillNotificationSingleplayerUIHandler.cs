using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.KillFeed;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x02000017 RID: 23
	[OverrideView(typeof(MissionSingleplayerKillNotificationUIHandler))]
	internal class MissionGauntletNavalKillNotificationSingleplayerUIHandler : MissionGauntletKillNotificationSingleplayerUIHandler
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000062F1 File Offset: 0x000044F1
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			if (this._navalShipsLogic != null)
			{
				this._navalShipsLogic.ShipRammingEvent += this.OnShipRamming;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00006329 File Offset: 0x00004529
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			if (this._navalShipsLogic != null)
			{
				this._navalShipsLogic.ShipRammingEvent -= this.OnShipRamming;
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00006350 File Offset: 0x00004550
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (this._dataSource != null)
			{
				SPKillFeedVM dataSource = this._dataSource;
				NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
				dataSource.IsAgentStatusPrioritized = (((navalShipsLogic != null) ? navalShipsLogic.PlayerControlledShip : null) == null);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00006384 File Offset: 0x00004584
		private void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			if (this._isPersonalFeedEnabled && this._dataSource != null && isFirstImpact && damagePercent > 0f && rammingShip != null && rammedShip != null && rammingShip.IsPlayerShip && rammingShip.CanDealDamage(rammedShip))
			{
				string text;
				switch (ramQuality)
				{
				case 1:
					text = new TextObject("{=P49bHPbv}Ineffective Ram!", null).ToString();
					break;
				case 2:
					text = new TextObject("{=SdAhadD3}Weak Ram!", null).ToString();
					break;
				case 3:
					text = new TextObject("{=CbaYmAuR}Average Ram!", null).ToString();
					break;
				case 4:
					text = new TextObject("{=GaCMFRjH}Good Ram!", null).ToString();
					break;
				case 5:
					text = new TextObject("{=DKukCkai}Excellent Ram!", null).ToString();
					break;
				default:
					Debug.FailedAssert("Ram quality is out of bounds!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.GauntletUI\\MissionViews\\MissionGauntletNavalKillNotificationSingleplayerUIHandler.cs", "OnShipRamming", 80);
					text = new TextObject("{=CbaYmAuR}Average Ram!", null).ToString();
					break;
				}
				this._dataSource.OnPersonalMessage(text);
			}
		}

		// Token: 0x04000045 RID: 69
		private NavalShipsLogic _navalShipsLogic;
	}
}
