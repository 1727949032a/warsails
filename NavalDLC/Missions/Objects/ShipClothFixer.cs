using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009E RID: 158
	internal class ShipClothFixer : ScriptComponentBehavior
	{
		// Token: 0x06000BD4 RID: 3028 RVA: 0x000597BA File Offset: 0x000579BA
		private ShipClothFixer()
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000597E3 File Offset: 0x000579E3
		protected override void OnEditorInit()
		{
			this.FetchClothComponents();
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000597EB File Offset: 0x000579EB
		protected override void OnInit()
		{
			this.FetchClothComponents();
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000597F4 File Offset: 0x000579F4
		protected override void OnEditorTick(float dt)
		{
			foreach (ShipClothFixer.ClothData prevFrameToCloth in this._shipCloths)
			{
				this.SetPrevFrameToCloth(prevFrameToCloth);
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00059848 File Offset: 0x00057A48
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return 36;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0005984C File Offset: 0x00057A4C
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this._prevPrevShipFrame = this._prevShipFrame;
			this._prevShipFrame = base.GameEntity.Root.GetBodyWorldTransform();
			this._fixedDt = fixedDt;
			this._frameCounter++;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00059898 File Offset: 0x00057A98
		protected override void OnTickParallel(float dt)
		{
			foreach (ShipClothFixer.ClothData prevFrameToCloth in this._shipCloths)
			{
				this.SetPrevFrameToCloth(prevFrameToCloth);
			}
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000598EC File Offset: 0x00057AEC
		private void FetchClothComponents()
		{
			this._shipCloths.Clear();
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.Root.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				int componentCount = weakGameEntity.GetComponentCount(3);
				for (int i = 0; i < componentCount; i++)
				{
					ShipClothFixer.ClothData item = default(ShipClothFixer.ClothData);
					item.ClothComponent = (weakGameEntity.GetComponentAtIndex(i, 3) as ClothSimulatorComponent);
					MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
					item.ShipLocalFrame = globalFrame.TransformToLocal(ref globalFrame2);
					this._shipCloths.Add(item);
				}
				if (weakGameEntity.Skeleton != null)
				{
					int componentCount2 = weakGameEntity.Skeleton.GetComponentCount(3);
					for (int j = 0; j < componentCount2; j++)
					{
						ShipClothFixer.ClothData item2 = default(ShipClothFixer.ClothData);
						item2.ClothComponent = (weakGameEntity.Skeleton.GetComponentAtIndex(3, j) as ClothSimulatorComponent);
						MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
						item2.ShipLocalFrame = globalFrame.TransformToLocal(ref globalFrame2);
						this._shipCloths.Add(item2);
					}
				}
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00059A54 File Offset: 0x00057C54
		private void SetPrevFrameToCloth(ShipClothFixer.ClothData clothData)
		{
			Vec3 vec = Vec3.Zero;
			if (this._frameCounter > 2)
			{
				vec = (this._prevShipFrame.TransformToParent(ref clothData.ShipLocalFrame.origin) - this._prevPrevShipFrame.TransformToParent(ref clothData.ShipLocalFrame.origin)) / this._fixedDt;
			}
			clothData.ClothComponent.SetForcedVelocity(ref vec);
		}

		// Token: 0x04000715 RID: 1813
		private List<ShipClothFixer.ClothData> _shipCloths = new List<ShipClothFixer.ClothData>();

		// Token: 0x04000716 RID: 1814
		private MatrixFrame _prevPrevShipFrame = MatrixFrame.Identity;

		// Token: 0x04000717 RID: 1815
		private MatrixFrame _prevShipFrame = MatrixFrame.Identity;

		// Token: 0x04000718 RID: 1816
		private float _fixedDt;

		// Token: 0x04000719 RID: 1817
		private int _frameCounter;

		// Token: 0x020001FD RID: 509
		private struct ClothData
		{
			// Token: 0x04000E01 RID: 3585
			internal ClothSimulatorComponent ClothComponent;

			// Token: 0x04000E02 RID: 3586
			internal MatrixFrame ShipLocalFrame;
		}
	}
}
