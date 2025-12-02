using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000016 RID: 22
	public class ShipUpgradePieceVM : ShipUpgradePieceBaseVM
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000180 RID: 384 RVA: 0x0000969C File Offset: 0x0000789C
		// (remove) Token: 0x06000181 RID: 385 RVA: 0x000096D0 File Offset: 0x000078D0
		public static event Func<Ship, ShipUpgradePiece, int> GetUpgradePrice;

		// Token: 0x06000182 RID: 386 RVA: 0x00009704 File Offset: 0x00007904
		public ShipUpgradePieceVM(ShipUpgradePiece piece, Ship ship, Action<ShipUpgradePieceBaseVM> onSelected) : base(onSelected)
		{
			this.Piece = piece;
			this.Ship = ship;
			base.UpgradePieceTier = (ShipUpgradePieceBaseVM.ShipUpgradePieceTier)MathF.Clamp((float)this.Piece.RequiredPortLevel, 1f, 4f);
			base.Identifier = piece.StringId;
			this.RefreshValues();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000975C File Offset: 0x0000795C
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Name = this.Piece.GetName().ToString();
			Func<Ship, ShipUpgradePiece, int> getUpgradePrice = ShipUpgradePieceVM.GetUpgradePrice;
			base.Price = ((getUpgradePrice != null) ? getUpgradePrice(this.Ship, this.Piece) : 0);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000097A8 File Offset: 0x000079A8
		protected override PropertyBasedTooltipVM GetProperties()
		{
			object[] array = new object[]
			{
				this.Piece
			};
			PropertyBasedTooltipVM propertyBasedTooltipVM = new PropertyBasedTooltipVM(typeof(ShipUpgradePiece), array);
			if (!TextObject.IsNullOrEmpty(this.Piece.Description))
			{
				TooltipProperty item = new TooltipProperty(this.Piece.Description.ToString(), string.Empty, 0, false, 0);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(0, item);
				item = new TooltipProperty(" ", " ", 0, false, 0);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(1, item);
			}
			propertyBasedTooltipVM.AddProperty(" ", " ", 0, 0);
			if (base.IsDisabled)
			{
				propertyBasedTooltipVM.AddProperty(new TextObject("{=DovqkMg1}Not available in settlement", null).ToString(), string.Empty, 0, 0);
			}
			else
			{
				propertyBasedTooltipVM.AddProperty(new TextObject("{=ebUrBmHK}Price", null).ToString(), base.Price.ToString(), 0, 0);
			}
			return propertyBasedTooltipVM;
		}

		// Token: 0x04000092 RID: 146
		public readonly ShipUpgradePiece Piece;

		// Token: 0x04000093 RID: 147
		public readonly Ship Ship;
	}
}
