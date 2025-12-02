using System;
using NavalDLC.Missions.Deployment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000C3 RID: 195
	public class NavalCustomBattleWindAndWaveLogic : MissionLogic
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x0006C3AB File Offset: 0x0006A5AB
		public NavalCustomBattleWindAndWaveLogic(NavalCustomBattleWindConfig.Direction windDirection, TerrainType terrainType)
		{
			this._windDirection = windDirection;
			this._terrainType = terrainType;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0006C3C1 File Offset: 0x0006A5C1
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalDeploymentMissionController = base.Mission.GetMissionBehavior<NavalDeploymentMissionController>();
			this._navalDeploymentMissionController.OnAfterSetupTeams += this.OnAfterSetupTeams;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0006C3F1 File Offset: 0x0006A5F1
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalDeploymentMissionController.OnAfterSetupTeams -= this.OnAfterSetupTeams;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0006C410 File Offset: 0x0006A610
		public override void AfterStart()
		{
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0006C412 File Offset: 0x0006A612
		public void OnAfterSetupTeams()
		{
			this.UpdateSceneWindDirection();
			this.UpdateSceneWaterStrength();
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0006C420 File Offset: 0x0006A620
		private void UpdateSceneWindDirection()
		{
			Vec2 vec = Vec2.Zero;
			Vec2 vec2 = Vec2.Zero;
			int num = 0;
			int num2 = 0;
			foreach (Team team in Mission.Current.Teams)
			{
				if (team.Side == 1)
				{
					Vec2 vec3 = vec;
					MatrixFrame deploymentFrame = base.Mission.DeploymentPlan.GetDeploymentFrame(team);
					vec = vec3 + deploymentFrame.origin.AsVec2;
					num++;
				}
				else if (team.Side == null)
				{
					Vec2 vec4 = vec2;
					MatrixFrame deploymentFrame = base.Mission.DeploymentPlan.GetDeploymentFrame(team);
					vec2 = vec4 + deploymentFrame.origin.AsVec2;
					num2++;
				}
			}
			vec /= (float)num;
			vec2 /= (float)num2;
			Vec2 vec5 = (vec2 - vec).Normalized();
			float length = Mission.Current.Scene.GetGlobalWindVelocity().Length;
			Vec2 vec6 = length * vec5;
			switch (this._windDirection)
			{
			case NavalCustomBattleWindConfig.Direction.TowardsDefender:
				vec6.RotateCCW(-0.5235988f);
				break;
			case NavalCustomBattleWindConfig.Direction.TowardsAttacker:
				vec6 *= -1f;
				vec6.RotateCCW(-0.5235988f);
				break;
			case NavalCustomBattleWindConfig.Direction.Side:
				vec6 = Vec3.CrossProduct(Vec3.Up, vec5.ToVec3(0f)).AsVec2 * length;
				break;
			case NavalCustomBattleWindConfig.Direction.Random:
				vec6 = length * new Vec2(MBRandom.RandomFloatNormal, MBRandom.RandomFloatNormal).Normalized();
				break;
			}
			Mission.Current.Scene.SetGlobalWindVelocity(ref vec6);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0006C5E0 File Offset: 0x0006A7E0
		private void UpdateSceneWaterStrength()
		{
			if (this._terrainType == 11)
			{
				Mission.Current.Scene.SetWaterStrength(0.5f);
			}
		}

		// Token: 0x040008B0 RID: 2224
		private NavalCustomBattleWindConfig.Direction _windDirection;

		// Token: 0x040008B1 RID: 2225
		private TerrainType _terrainType;

		// Token: 0x040008B2 RID: 2226
		private NavalDeploymentMissionController _navalDeploymentMissionController;
	}
}
