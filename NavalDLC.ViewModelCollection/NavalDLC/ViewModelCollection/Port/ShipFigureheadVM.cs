using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000F RID: 15
	public class ShipFigureheadVM : ShipUpgradePieceBaseVM
	{
		// Token: 0x060000CA RID: 202 RVA: 0x000075DE File Offset: 0x000057DE
		public ShipFigureheadVM(Figurehead figurehead, Action<ShipUpgradePieceBaseVM> onSelected) : base(onSelected)
		{
			this.Figurehead = figurehead;
			base.Price = 0;
			base.UpgradePieceTier = ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Diamond;
			base.Identifier = figurehead.StringId;
			this.RefreshValues();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000761E File Offset: 0x0000581E
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Name = this.Figurehead.Name.ToString();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000763C File Offset: 0x0000583C
		protected override PropertyBasedTooltipVM GetProperties()
		{
			object[] array = new object[]
			{
				this.Figurehead
			};
			PropertyBasedTooltipVM propertyBasedTooltipVM = new PropertyBasedTooltipVM(typeof(Figurehead), array);
			if (!TextObject.IsNullOrEmpty(this.Figurehead.Description))
			{
				TooltipProperty item = new TooltipProperty(this.Figurehead.Description.ToString(), string.Empty, 0, false, 0);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(0, item);
				item = new TooltipProperty(" ", " ", 0, false, 0);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(1, item);
			}
			if (this.EquippedShip != null)
			{
				propertyBasedTooltipVM.AddProperty(" ", " ", 0, 0);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=bQzObjHj}Attached ship", null).ToString(), this.EquippedShip.Name.ToString(), 0, 0);
			}
			else if (base.IsDisabled)
			{
				propertyBasedTooltipVM.AddProperty(" ", " ", 0, 0);
				propertyBasedTooltipVM.AddProperty(new TextObject("{=4RUs8Cfu}Not unlocked", null).ToString(), string.Empty, 0, 0);
			}
			return propertyBasedTooltipVM;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00007743 File Offset: 0x00005943
		public override void ExecuteInspectBegin()
		{
			base.ExecuteInspectBegin();
			if (base.IsUnexamined)
			{
				this._viewDataTracker.OnFigureheadExamined(this.Figurehead);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00007764 File Offset: 0x00005964
		public override void Update()
		{
			base.Update();
			base.IsUnexamined = (!base.IsDisabled && this._viewDataTracker.UnexaminedFigureheads.Contains(this.Figurehead));
		}

		// Token: 0x04000045 RID: 69
		public Ship EquippedShip;

		// Token: 0x04000046 RID: 70
		public readonly Figurehead Figurehead;

		// Token: 0x04000047 RID: 71
		private readonly IViewDataTracker _viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
	}
}
