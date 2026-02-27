using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.UIEX.EncyclopediaHeroPage
{
	// Token: 0x02000116 RID: 278
	[ViewModelMixin("RefreshValues")]
	internal sealed class EncyclopediaHeroPageVMMixin : BaseViewModelMixin<EncyclopediaHeroPageVM>
	{
		// Token: 0x0600067B RID: 1659 RVA: 0x0004DAE8 File Offset: 0x0004BCE8
		public EncyclopediaHeroPageVMMixin(EncyclopediaHeroPageVM vm) : base(vm)
		{
			this._vm = vm;
			this._hero = TKReflectionHelper.GetPrivateFieldValue<EncyclopediaHeroPageVM, Hero>(vm, "_hero");
			this.HeroOfficialPosition = new HeroOfficialPositionVM(TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(this._hero), this._hero);
			this.OnRefresh();
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0004DB44 File Offset: 0x0004BD44
		public override void OnRefresh()
		{
			this.MilitaryOP = null;
			this.WarTempOP = null;
			this.PoliticalOP = null;
			this.NobleOP = null;
			foreach (OfficialPosition officialPosition in this._heroOfficialPosition.OfficialPositions)
			{
				bool flag = officialPosition != null && officialPosition.IsMilitaryOP();
				if (flag)
				{
					this.MilitaryOP = new StringItemWithHintVM(this._heroOfficialPosition.OfficialPositionNames[0].Text, this._heroOfficialPosition.OfficialPositionNames[0].Hint.HintText);
				}
				else
				{
					bool flag2 = officialPosition != null && officialPosition.IsWartempOP();
					if (flag2)
					{
						this.WarTempOP = new StringItemWithHintVM(this._heroOfficialPosition.OfficialPositionNames[1].Text, this._heroOfficialPosition.OfficialPositionNames[1].Hint.HintText);
					}
					else
					{
						bool flag3 = officialPosition != null && officialPosition.IsPoliticalOP();
						if (flag3)
						{
							this.PoliticalOP = new StringItemWithHintVM(this._heroOfficialPosition.OfficialPositionNames[2].Text, this._heroOfficialPosition.OfficialPositionNames[2].Hint.HintText);
						}
						else
						{
							bool flag4 = officialPosition != null && officialPosition.IsNobleOP();
							if (flag4)
							{
								bool flag5 = this._heroOfficialPosition.Fief != null;
								if (flag5)
								{
									TextObject name = this._heroOfficialPosition.Fief.Name;
									this.NobleOP = new StringItemWithHintVM(((name != null) ? name.ToString() : null) + this._heroOfficialPosition.OfficialPositionNames[3].Text, this._heroOfficialPosition.OfficialPositionNames[3].Hint.HintText);
								}
								else
								{
									bool flag6 = this._heroOfficialPosition.WangName != null;
									if (flag6)
									{
										TextObject wangName = this._heroOfficialPosition.WangName;
										this.NobleOP = new StringItemWithHintVM(((wangName != null) ? wangName.ToString() : null) + this._heroOfficialPosition.OfficialPositionNames[3].Text, this._heroOfficialPosition.OfficialPositionNames[3].Hint.HintText);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0004DD98 File Offset: 0x0004BF98
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0004DDB0 File Offset: 0x0004BFB0
		[DataSourceProperty]
		public HeroOfficialPositionVM HeroOfficialPosition
		{
			get
			{
				return this._heroOfficialPosition;
			}
			set
			{
				bool flag = value != this._heroOfficialPosition;
				if (flag)
				{
					this._heroOfficialPosition = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<HeroOfficialPositionVM>(value, "HeroOfficialPosition");
					}
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0004DDF0 File Offset: 0x0004BFF0
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0004DE08 File Offset: 0x0004C008
		[DataSourceProperty]
		public StringItemWithHintVM MilitaryOP
		{
			get
			{
				return this._militaryOP;
			}
			set
			{
				bool flag = value != this._militaryOP;
				if (flag)
				{
					this._militaryOP = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "MilitaryOP");
					}
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0004DE48 File Offset: 0x0004C048
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0004DE60 File Offset: 0x0004C060
		[DataSourceProperty]
		public StringItemWithHintVM WarTempOP
		{
			get
			{
				return this._warTempOP;
			}
			set
			{
				bool flag = value != this._warTempOP;
				if (flag)
				{
					this._warTempOP = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "WarTempOP");
					}
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0004DEA0 File Offset: 0x0004C0A0
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0004DEB8 File Offset: 0x0004C0B8
		[DataSourceProperty]
		public StringItemWithHintVM PoliticalOP
		{
			get
			{
				return this._politicalOP;
			}
			set
			{
				bool flag = value != this._politicalOP;
				if (flag)
				{
					this._politicalOP = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "PoliticalOP");
					}
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0004DEF8 File Offset: 0x0004C0F8
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0004DF10 File Offset: 0x0004C110
		[DataSourceProperty]
		public StringItemWithHintVM NobleOP
		{
			get
			{
				return this._nobleOP;
			}
			set
			{
				bool flag = value != this._nobleOP;
				if (flag)
				{
					this._nobleOP = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<StringItemWithHintVM>(value, "NobleOP");
					}
				}
			}
		}

		// Token: 0x040002FF RID: 767
		private readonly EncyclopediaHeroPageVM _vm;

		// Token: 0x04000300 RID: 768
		private readonly Hero _hero;

		// Token: 0x04000301 RID: 769
		private HeroOfficialPositionVM _heroOfficialPosition;

		// Token: 0x04000302 RID: 770
		private StringItemWithHintVM _militaryOP;

		// Token: 0x04000303 RID: 771
		private StringItemWithHintVM _warTempOP;

		// Token: 0x04000304 RID: 772
		private StringItemWithHintVM _politicalOP;

		// Token: 0x04000305 RID: 773
		private StringItemWithHintVM _nobleOP;
	}
}
