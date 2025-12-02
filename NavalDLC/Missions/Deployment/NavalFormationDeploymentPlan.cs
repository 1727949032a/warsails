using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000D2 RID: 210
	public class NavalFormationDeploymentPlan : IFormationDeploymentPlan
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x000751CB File Offset: 0x000733CB
		public FormationClass Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x000751D3 File Offset: 0x000733D3
		public FormationClass SpawnClass
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x000751DC File Offset: 0x000733DC
		public float PlannedWidth
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0f;
				}
				return this.ShipObject.DeploymentArea.X;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0007520C File Offset: 0x0007340C
		public float PlannedDepth
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0f;
				}
				return this.ShipObject.DeploymentArea.Y;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0007523A File Offset: 0x0007343A
		public int PlannedTroopCount
		{
			get
			{
				if (this.ShipObject == null)
				{
					return 0;
				}
				return this.ShipOrigin.TotalCrewCapacity;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00075251 File Offset: 0x00073451
		public bool HasDimensions
		{
			get
			{
				return this.PlannedWidth >= 1E-05f && this.PlannedDepth >= 1E-05f;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00075272 File Offset: 0x00073472
		public bool HasShipObject
		{
			get
			{
				return this.ShipObject != null;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0007527D File Offset: 0x0007347D
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00075285 File Offset: 0x00073485
		public IShipOrigin ShipOrigin { get; private set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0007528E File Offset: 0x0007348E
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00075296 File Offset: 0x00073496
		public MissionShipObject ShipObject { get; private set; }

		// Token: 0x06001012 RID: 4114 RVA: 0x0007529F File Offset: 0x0007349F
		public NavalFormationDeploymentPlan(FormationClass fClass, Mission mission)
		{
			this._class = fClass;
			this.Clear();
			this._hasFrame = false;
			this.ShipOrigin = null;
			this.ShipObject = null;
			this._mission = mission;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x000752D0 File Offset: 0x000734D0
		public bool HasFrame()
		{
			return this._hasFrame;
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x000752D8 File Offset: 0x000734D8
		public FormationDeploymentFlank GetDefaultFlank()
		{
			if (!this.HasShipObject)
			{
			}
			switch (this._class)
			{
			case 1:
			case 8:
			case 9:
			case 10:
				return 3;
			case 2:
			case 7:
				return 1;
			case 3:
			case 6:
				return 2;
			}
			return 0;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00075339 File Offset: 0x00073539
		public MatrixFrame GetFrame()
		{
			this.UpdateFrameZ();
			return this._spawnFrame;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00075347 File Offset: 0x00073547
		public Vec3 GetPosition()
		{
			this.UpdateFrameZ();
			return this._spawnFrame.origin;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0007535A File Offset: 0x0007355A
		public Vec2 GetDirection()
		{
			return this._spawnFrame.rotation.f.AsVec2;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00075371 File Offset: 0x00073571
		public WorldPosition CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			return WorldPosition.Invalid;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00075378 File Offset: 0x00073578
		public void Clear()
		{
			this._spawnFrame = MatrixFrame.Identity;
			this._hasFrame = false;
			this.ShipOrigin = null;
			this.ShipObject = null;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0007539A File Offset: 0x0007359A
		public void SetShipOrigin(IShipOrigin shipOrigin)
		{
			if (shipOrigin != null)
			{
				this.ShipOrigin = shipOrigin;
			}
			else
			{
				this.ShipOrigin = null;
			}
			if (this.ShipOrigin != null)
			{
				this.ShipObject = MBObjectManager.Instance.GetObject<MissionShipObject>(this.ShipOrigin.OriginShipId);
				return;
			}
			this.ShipObject = null;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x000753DC File Offset: 0x000735DC
		public void SetFrame(in Vec2 deployPosition, in Vec2 deployDirection)
		{
			Vec2 vec = deployDirection;
			Vec3 vec2 = vec.ToVec3(0f);
			Mat3 mat = Mat3.CreateMat3WithForward(ref vec2);
			vec = deployPosition;
			vec2 = vec.ToVec3(0f);
			this._spawnFrame = new MatrixFrame(ref mat, ref vec2);
			this.UpdateFrameZ();
			this._hasFrame = true;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00075435 File Offset: 0x00073635
		private void UpdateFrameZ()
		{
			this._spawnFrame.origin.z = this._mission.Scene.GetWaterLevelAtPosition(this._spawnFrame.origin.AsVec2, true, false);
		}

		// Token: 0x04000944 RID: 2372
		private MatrixFrame _spawnFrame;

		// Token: 0x04000945 RID: 2373
		private readonly FormationClass _class;

		// Token: 0x04000946 RID: 2374
		private bool _hasFrame;

		// Token: 0x04000947 RID: 2375
		private Mission _mission;
	}
}
