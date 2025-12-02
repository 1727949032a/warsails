using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Encyclopedia
{
	// Token: 0x02000038 RID: 56
	[EncyclopediaViewModel(typeof(Settlement))]
	public class NavalEncyclopediaSettlementPageVM : EncyclopediaSettlementPageVM
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00012FEF File Offset: 0x000111EF
		public NavalEncyclopediaSettlementPageVM(EncyclopediaPageArgs args) : base(args)
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012FF8 File Offset: 0x000111F8
		public override void Refresh()
		{
			base.Refresh();
			Town town = this._settlement.Town;
			if (((town != null) ? town.GetShipyard() : null) != null)
			{
				TextObject textObject;
				bool flag = CampaignUIHelper.IsSettlementInformationHidden(this._settlement, ref textObject);
				string text = GameTexts.FindText("str_missing_info_indicator", null).ToString();
				string shipyardText;
				if (!flag)
				{
					Town town2 = this._settlement.Town;
					if (town2 == null)
					{
						shipyardText = null;
					}
					else
					{
						Building shipyard = town2.GetShipyard();
						shipyardText = ((shipyard != null) ? shipyard.CurrentLevel.ToString() : null);
					}
				}
				else
				{
					shipyardText = text;
				}
				this.ShipyardText = shipyardText;
				this.ShipyardHint = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this._settlement.Town));
				for (int i = 0; i < base.LeftSideProperties.Count; i++)
				{
					if (base.LeftSideProperties[i].TypeString == "Wall")
					{
						EncyclopediaSettlementPageStatItemVM item = base.LeftSideProperties[base.LeftSideProperties.Count - 1];
						base.LeftSideProperties.Remove(item);
						base.RightSideProperties.Insert(0, item);
						base.LeftSideProperties.Insert(i + 1, new EncyclopediaSettlementPageStatItemVM(this.ShipyardHint, 1, this.ShipyardText));
						return;
					}
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00013127 File Offset: 0x00011327
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0001312F File Offset: 0x0001132F
		[DataSourceProperty]
		public string ShipyardText
		{
			get
			{
				return this._shipyardText;
			}
			set
			{
				if (value != this._shipyardText)
				{
					this._shipyardText = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipyardText");
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013152 File Offset: 0x00011352
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0001315A File Offset: 0x0001135A
		[DataSourceProperty]
		public BasicTooltipViewModel ShipyardHint
		{
			get
			{
				return this._shipyardHint;
			}
			set
			{
				if (value != this._shipyardHint)
				{
					this._shipyardHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "ShipyardHint");
				}
			}
		}

		// Token: 0x04000195 RID: 405
		private string _shipyardText;

		// Token: 0x04000196 RID: 406
		private BasicTooltipViewModel _shipyardHint;
	}
}
