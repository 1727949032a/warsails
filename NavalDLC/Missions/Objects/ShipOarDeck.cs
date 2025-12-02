using System;
using System.Collections.Generic;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A2 RID: 162
	public class ShipOarDeck : ScriptComponentBehavior
	{
		// Token: 0x06000C12 RID: 3090 RVA: 0x0005BB6C File Offset: 0x00059D6C
		public OarDeckParameters GetParameters()
		{
			if (this._oarDeckParameters == null)
			{
				this._oarDeckParameters = new OarDeckParameters(this._verticalBaseAngle * 0.017453292f, this._lateralBaseAngle * 0.017453292f, this._verticalRotationAngle * 0.017453292f, this._lateralRotationAngle * 0.017453292f, this._oarLength, 0.4f, 1f);
			}
			else
			{
				this._oarDeckParameters.SetParameters(this._verticalBaseAngle * 0.017453292f, this._lateralBaseAngle * 0.017453292f, this._verticalRotationAngle * 0.017453292f, this._lateralRotationAngle * 0.017453292f, this._oarLength, 0.4f, 1f);
			}
			return this._oarDeckParameters;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0005BC20 File Offset: 0x00059E20
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.UpdateOarLength();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.CollectChildrenEntitiesWithTag("seat_mesh_entity"))
			{
				WeakGameEntity firstChildEntityWithName = MBExtensions.GetFirstChildEntityWithName(weakGameEntity, "floor");
				if (firstChildEntityWithName != null)
				{
					firstChildEntityWithName.Remove(78);
				}
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0005BCB0 File Offset: 0x00059EB0
		internal void UpdateOarLength()
		{
			List<WeakGameEntity> list = base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_left");
			list.AddRange(base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_right"));
			if (list.Count > 0)
			{
				float num = -1f;
				foreach (WeakGameEntity weakGameEntity in list)
				{
					Mesh firstMesh = weakGameEntity.GetFirstMesh();
					WeakGameEntity weakGameEntity2 = weakGameEntity;
					if (firstMesh == null)
					{
						WeakGameEntity firstChildEntityWithTag = weakGameEntity.GetFirstChildEntityWithTag("upgrade_slot");
						if (firstChildEntityWithTag.ChildCount > 0)
						{
							WeakGameEntity weakGameEntity3 = firstChildEntityWithTag.GetFirstChildEntityWithTag("base");
							if (!weakGameEntity3.IsValid)
							{
								weakGameEntity3 = firstChildEntityWithTag.GetChild(0);
							}
							firstMesh = weakGameEntity3.GetFirstMesh();
							weakGameEntity2 = weakGameEntity3;
						}
					}
					if (firstMesh != null)
					{
						float num2 = float.MinValue;
						if (weakGameEntity2.MultiMeshComponentCount == 0)
						{
							Vec3 boundingBoxMax = firstMesh.GetBoundingBoxMax();
							num2 = MathF.Max(boundingBoxMax.x, boundingBoxMax.y, boundingBoxMax.z);
						}
						else
						{
							for (int i = 0; i < weakGameEntity2.MultiMeshComponentCount; i++)
							{
								MetaMesh metaMesh = weakGameEntity2.GetMetaMesh(i);
								for (int j = 0; j < metaMesh.MeshCount; j++)
								{
									Vec3 boundingBoxMax2 = metaMesh.GetMeshAtIndex(j).GetBoundingBoxMax();
									num2 = MathF.Max(MathF.Max(boundingBoxMax2.x, boundingBoxMax2.y, boundingBoxMax2.z), num2);
								}
							}
						}
						if (num >= 0f)
						{
							MBMath.ApproximatelyEquals(num2, num, 1E-05f);
							num = MathF.Max(num, num2);
						}
						else
						{
							num = num2;
						}
					}
				}
				this._oarLength = num;
				return;
			}
			this._oarLength = 0f;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0005BE8C File Offset: 0x0005A08C
		public static WeakGameEntity GetOarEntity(WeakGameEntity oarScriptEntity)
		{
			WeakGameEntity result = oarScriptEntity.GetFirstChildEntityWithTag("oar_entity");
			if (!result.IsValid)
			{
				foreach (WeakGameEntity weakGameEntity in oarScriptEntity.GetChildren())
				{
					if (weakGameEntity.Name == "oar")
					{
						result = weakGameEntity;
					}
				}
			}
			return result;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0005BF00 File Offset: 0x0005A100
		public static void LoadOarScriptEntity(WeakGameEntity oarScriptEntity, out WeakGameEntity oarEntity, ref MatrixFrame oarExtractedEntitialFrame, ref MatrixFrame oarRetractedEntitialFrame, out WeakGameEntity handTargetEntity)
		{
			handTargetEntity = WeakGameEntity.Invalid;
			oarEntity = ShipOarDeck.GetOarEntity(oarScriptEntity);
			WeakGameEntity weakGameEntity = oarScriptEntity.GetFirstChildEntityWithTag("retracted_entity");
			if (oarEntity.IsValid)
			{
				oarExtractedEntitialFrame = oarEntity.GetFrame();
				handTargetEntity = oarEntity.GetFirstChildEntityWithTag("hand_target_entity");
				if (weakGameEntity.IsValid)
				{
					oarRetractedEntitialFrame = weakGameEntity.GetFrame();
				}
				if (!handTargetEntity.IsValid)
				{
					foreach (WeakGameEntity weakGameEntity2 in oarEntity.GetChildren())
					{
						if (weakGameEntity2.Name == "hand_position")
						{
							handTargetEntity = weakGameEntity2;
						}
					}
				}
				if (!weakGameEntity.IsValid)
				{
					foreach (WeakGameEntity weakGameEntity3 in oarEntity.GetChildren())
					{
						if (weakGameEntity3.Name == "retracted_frame")
						{
							oarRetractedEntitialFrame = weakGameEntity3.GetFrame();
							weakGameEntity = weakGameEntity3;
						}
					}
				}
				if (weakGameEntity != null)
				{
					weakGameEntity.Remove(66);
				}
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0005C040 File Offset: 0x0005A240
		private static WeakGameEntity GetRetractedFrameEntity(WeakGameEntity oarMachine)
		{
			WeakGameEntity result = oarMachine.GetFirstChildEntityWithTag("retracted_entity");
			if (result.IsValid)
			{
				return result;
			}
			WeakGameEntity oarEntity = ShipOarDeck.GetOarEntity(oarMachine);
			if (oarEntity.IsValid && !result.IsValid)
			{
				foreach (WeakGameEntity weakGameEntity in oarEntity.GetChildren())
				{
					if (weakGameEntity.Name == "retracted_frame")
					{
						result = weakGameEntity;
					}
				}
			}
			return result;
		}

		// Token: 0x0400074C RID: 1868
		public const string OarEntityName = "oar";

		// Token: 0x0400074D RID: 1869
		public const string OarRetractedFrameEntityName = "retracted_frame";

		// Token: 0x0400074E RID: 1870
		public const string RightOarMachinesHolderName = "right_oar_machines";

		// Token: 0x0400074F RID: 1871
		public const string LeftOarMachinesHolderName = "left_oar_machines";

		// Token: 0x04000750 RID: 1872
		public const string LeftOarGateTag = "oar_gate_left";

		// Token: 0x04000751 RID: 1873
		public const string RightOarGateTag = "oar_gate_right";

		// Token: 0x04000752 RID: 1874
		public const string HandTargetEntityName = "hand_position";

		// Token: 0x04000753 RID: 1875
		public const string OarEntityTag = "oar_entity";

		// Token: 0x04000754 RID: 1876
		public const string RetractedEntityTag = "retracted_entity";

		// Token: 0x04000755 RID: 1877
		public const string HandTargetEntityTag = "hand_target_entity";

		// Token: 0x04000756 RID: 1878
		public const string SeatLocationEntity = "seat_location_entity";

		// Token: 0x04000757 RID: 1879
		public const string ShipBodyPhysicsEntityTag = "body_mesh";

		// Token: 0x04000758 RID: 1880
		public const string SeatMeshTag = "seat_mesh_entity";

		// Token: 0x04000759 RID: 1881
		[EditableScriptComponentVariable(true, "")]
		private float _verticalBaseAngle = 15f;

		// Token: 0x0400075A RID: 1882
		[EditableScriptComponentVariable(true, "")]
		private float _lateralBaseAngle;

		// Token: 0x0400075B RID: 1883
		[EditableScriptComponentVariable(true, "")]
		private float _verticalRotationAngle = 10f;

		// Token: 0x0400075C RID: 1884
		[EditableScriptComponentVariable(true, "")]
		private float _lateralRotationAngle = 17.2f;

		// Token: 0x0400075D RID: 1885
		private float _oarLength;

		// Token: 0x0400075E RID: 1886
		private OarDeckParameters _oarDeckParameters;
	}
}
