using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000134 RID: 308
	public class DWAObstacleVertex : IDWAObstacleVertex
	{
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x00089B2A File Offset: 0x00087D2A
		int IDWAObstacleVertex.Id
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00089B32 File Offset: 0x00087D32
		Vec2 IDWAObstacleVertex.Point
		{
			get
			{
				return this.Point;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x00089B3A File Offset: 0x00087D3A
		float IDWAObstacleVertex.PointZ
		{
			get
			{
				return this.PointZ;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060013B6 RID: 5046 RVA: 0x00089B42 File Offset: 0x00087D42
		public int Id { get; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00089B4A File Offset: 0x00087D4A
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x00089B52 File Offset: 0x00087D52
		public Vec2 Point { get; internal set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00089B5C File Offset: 0x00087D5C
		public Vec3 Point3D
		{
			get
			{
				return this.Point.ToVec3(this.PointZ);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00089B7D File Offset: 0x00087D7D
		// (set) Token: 0x060013BB RID: 5051 RVA: 0x00089B85 File Offset: 0x00087D85
		public float PointZ { get; internal set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x00089B8E File Offset: 0x00087D8E
		// (set) Token: 0x060013BD RID: 5053 RVA: 0x00089B96 File Offset: 0x00087D96
		public Vec2 Direction
		{
			get
			{
				return this._direction;
			}
			internal set
			{
				this._direction = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x00089B9F File Offset: 0x00087D9F
		// (set) Token: 0x060013BF RID: 5055 RVA: 0x00089BA7 File Offset: 0x00087DA7
		public DWAObstacleVertex Previous { get; internal set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00089BB0 File Offset: 0x00087DB0
		// (set) Token: 0x060013C1 RID: 5057 RVA: 0x00089BB8 File Offset: 0x00087DB8
		public DWAObstacleVertex Next { get; internal set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x00089BC1 File Offset: 0x00087DC1
		// (set) Token: 0x060013C3 RID: 5059 RVA: 0x00089BC9 File Offset: 0x00087DC9
		public bool IsConvex { get; internal set; }

		// Token: 0x060013C4 RID: 5060 RVA: 0x00089BD4 File Offset: 0x00087DD4
		internal DWAObstacleVertex(int id)
		{
			this.Id = id;
			this.Point = Vec2.Invalid;
			this.PointZ = 0f;
			this.Direction = Vec2.Forward;
			this.Previous = null;
			this.Next = null;
			this.IsConvex = false;
		}

		// Token: 0x04000A4E RID: 2638
		private Vec2 _direction;
	}
}
