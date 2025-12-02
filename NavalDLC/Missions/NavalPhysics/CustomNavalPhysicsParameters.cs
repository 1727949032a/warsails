using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000B8 RID: 184
	public class CustomNavalPhysicsParameters : ScriptComponentBehavior
	{
		// Token: 0x06000D65 RID: 3429 RVA: 0x00066904 File Offset: 0x00064B04
		protected override void OnInit()
		{
			base.OnInit();
			base.GameEntity.GetFirstScriptOfType<NavalPhysics>().SetContinuousDriftSpeed(this.ContinuousDriftSpeed);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00066930 File Offset: 0x00064B30
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			NavalPhysics firstScriptOfType = base.GameEntity.GetFirstScriptOfType<NavalPhysics>();
			if (firstScriptOfType == null)
			{
				return;
			}
			firstScriptOfType.SetContinuousDriftSpeed(this.ContinuousDriftSpeed);
		}

		// Token: 0x0400085C RID: 2140
		public bool BehaveLikeShip;

		// Token: 0x0400085D RID: 2141
		public float FloatingForceMultiplier = 1f;

		// Token: 0x0400085E RID: 2142
		public float LinearFrictionMultiplierRight = 1f;

		// Token: 0x0400085F RID: 2143
		public float LinearFrictionMultiplierLeft = 1f;

		// Token: 0x04000860 RID: 2144
		public float LinearFrictionMultiplierForward = 1f;

		// Token: 0x04000861 RID: 2145
		public float LinearFrictionMultiplierBackward = 1f;

		// Token: 0x04000862 RID: 2146
		public float LinearFrictionMultiplierUp = 1f;

		// Token: 0x04000863 RID: 2147
		public float LinearFrictionMultiplierDown = 1f;

		// Token: 0x04000864 RID: 2148
		public Vec3 AngularFrictionMultiplier = Vec3.One;

		// Token: 0x04000865 RID: 2149
		public float ContinuousDriftSpeed;
	}
}
