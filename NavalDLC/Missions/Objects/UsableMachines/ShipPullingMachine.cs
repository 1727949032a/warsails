using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B4 RID: 180
	public class ShipPullingMachine : UsableMachine
	{
		// Token: 0x06000D48 RID: 3400 RVA: 0x00066131 File Offset: 0x00064331
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00066145 File Offset: 0x00064345
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 2;
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00066148 File Offset: 0x00064348
		private void RotateMachine(float dt)
		{
			float num = 0f;
			Vec2 vec;
			vec..ctor(-Input.GetMouseMoveX(), -Input.GetMouseMoveY());
			if (vec.IsNonZero())
			{
				float num2 = Math.Min(vec.Normalize(), 5f) * 0.2f;
				num = vec.x * num2;
			}
			if (num != 0f)
			{
				this.currentDirection += 1f * dt * num;
				this.currentDirection = MBMath.WrapAngle(this.currentDirection);
			}
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.rotation = Mat3.Identity;
			frame.rotation.RotateAboutUp(this.currentDirection);
			base.GameEntity.SetFrame(ref frame, true);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00066207 File Offset: 0x00064407
		protected override void OnFixedTick(float fixedDt)
		{
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0006620C File Offset: 0x0006440C
		protected override void OnTick(float dt)
		{
			if (base.UserCountNotInStruckAction > 0 && base.PilotAgent != null)
			{
				this.RotateMachine(dt);
				if (!base.PilotAgent.IsInBeingStruckAction && base.PilotAgent.Mission.InputManager.IsGameKeyDown(9))
				{
					if (this.pointToPull != null)
					{
						this.PullOtherShip(this.pointToPull);
						return;
					}
				}
				else
				{
					this.FindPointToPull();
				}
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00066278 File Offset: 0x00064478
		private void FindPointToPull()
		{
			WeakGameEntity pullPointHolderEntity = WeakGameEntity.Invalid;
			foreach (WeakGameEntity pullPointHolderEntity2 in base.GameEntity.Root.GetChildren())
			{
				if (pullPointHolderEntity2.Name == "pull_point_holder")
				{
					pullPointHolderEntity = pullPointHolderEntity2;
					break;
				}
			}
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 vec = globalFrame.rotation.f.NormalizedCopy();
			IEnumerable<GameEntity> enumerable = from x in base.Scene.FindEntitiesWithTag("ShipPullPoint")
			where x.Parent != pullPointHolderEntity
			select x;
			GameEntity gameEntity = null;
			float num = -1.1f;
			Vec3 lookDirection = base.StandingPoints[0].UserAgent.LookDirection;
			Vec3 position = base.StandingPoints[0].UserAgent.Position;
			lookDirection.Normalize();
			foreach (GameEntity gameEntity2 in enumerable)
			{
				MatrixFrame globalFrame2 = gameEntity2.GetGlobalFrame();
				if (Vec3.DotProduct(globalFrame2.origin - globalFrame.origin, vec) > 0f && Vec3.DotProduct(globalFrame2.rotation.f.NormalizedCopy(), vec) < 0f)
				{
					float num2 = Vec3.DotProduct((globalFrame2.origin - position).NormalizedCopy(), lookDirection);
					if (num2 > num)
					{
						num = num2;
						gameEntity = gameEntity2;
					}
				}
			}
			if (gameEntity != null)
			{
				this.pointToPull = gameEntity;
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00066444 File Offset: 0x00064644
		private void PullOtherShip(GameEntity otherAttachmentPoint)
		{
			MissionShip missionShip = base.GameEntity.Root.GetScriptComponents<MissionShip>().First<MissionShip>();
			MissionShip missionShip2 = otherAttachmentPoint.Root.GetScriptComponents<MissionShip>().First<MissionShip>();
			Vec3 vec = otherAttachmentPoint.GlobalPosition - base.GameEntity.GlobalPosition;
			vec.Normalize();
			float num = 25f;
			NavalPhysics physics = missionShip.Physics;
			MatrixFrame frame = base.GameEntity.GetFrame();
			Vec3 vec2 = vec * num;
			physics.ApplyGlobalForceAtLocalPos(frame.origin, vec2, 0);
			NavalPhysics physics2 = missionShip2.Physics;
			frame = otherAttachmentPoint.GetFrame();
			vec2 = -vec * num;
			physics2.ApplyGlobalForceAtLocalPos(frame.origin, vec2, 0);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000664FD File Offset: 0x000646FD
		protected override void OnMissionReset()
		{
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000664FF File Offset: 0x000646FF
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0006652E File Offset: 0x0006472E
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=5Pf5coO6}Ship Pulling machine", null);
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0006653B File Offset: 0x0006473B
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipPullingMachineAI(this);
		}

		// Token: 0x04000851 RID: 2129
		private const string ShipPullPointTag = "ShipPullPoint";

		// Token: 0x04000852 RID: 2130
		private const float pullForceMult = 25f;

		// Token: 0x04000853 RID: 2131
		private float currentDirection;

		// Token: 0x04000854 RID: 2132
		private GameEntity pointToPull;
	}
}
