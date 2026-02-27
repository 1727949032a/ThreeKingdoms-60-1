using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x0200012A RID: 298
	public class KingdomManagementOPUnitVM : ViewModel
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x0004F480 File Offset: 0x0004D680
		public KingdomManagementOPUnitVM(Hero hero, OfficialPosition heroCourtOP, KingdomOfficialPositionVM parentVM)
		{
			this._parentVM = parentVM;
			this.ImageIdentifier = ((hero != null) ? new ImageIdentifierVM(CharacterCode.CreateFrom(hero.CharacterObject)) : new ImageIdentifierVM(0));
			this.CharacterNameText = ((hero != null) ? hero.Name.ToString() : string.Empty);
			this.CharacterNameplateAlphaFactor = ((hero != null) ? 1f : 0.4f);
			this.NameText = heroCourtOP.Name.ToString();
			this.HeroStatusInForceData = OfficialPositionUIHelper.GetCharacterStatusInForceData(hero, false);
			this.HeroCourtOPData = OfficialPositionUIHelper.GetCharacterCourtOPData(hero, false);
			this.HeroTaiShouOPData = OfficialPositionUIHelper.GetCharacterTaiShouOPData(hero, false);
			this.HeroNobleOPData = OfficialPositionUIHelper.GetCharacterNobleOPData(hero, false);
			this.ShouldShowNameplate = (hero != null);
			this.RefreshAllIconsPositionYOffset();
			bool flag = hero != null;
			if (flag)
			{
				this.CharacterNameTextBrush = "OfficialPosition.SubPage.Element.WenName.Text";
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0004F562 File Offset: 0x0004D762
		private void ExecuteOfficialPositionEdit()
		{
			this._parentVM.OnOPNodeSelected(this);
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0004F574 File Offset: 0x0004D774
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0004F58C File Offset: 0x0004D78C
		public bool IsActiveUnit
		{
			get
			{
				return this._isActiveUnit;
			}
			set
			{
				bool flag = value != this._isActiveUnit;
				if (flag)
				{
					this._isActiveUnit = value;
					base.OnPropertyChangedWithValue(value, "IsActiveUnit");
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0004F5C0 File Offset: 0x0004D7C0
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0004F5D8 File Offset: 0x0004D7D8
		[DataSourceProperty]
		public ImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._ImageIdentifier;
			}
			set
			{
				bool flag = value != this._ImageIdentifier;
				if (flag)
				{
					this._ImageIdentifier = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0004F60C File Offset: 0x0004D80C
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0004F624 File Offset: 0x0004D824
		[DataSourceProperty]
		public string CharacterNameText
		{
			get
			{
				return this._characterNameText;
			}
			set
			{
				bool flag = value != this._characterNameText;
				if (flag)
				{
					this._characterNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "CharacterNameText");
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0004F658 File Offset: 0x0004D858
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0004F670 File Offset: 0x0004D870
		[DataSourceProperty]
		public float CharacterNameplateAlphaFactor
		{
			get
			{
				return this._characterNameplateAlphaFactor;
			}
			set
			{
				bool flag = value != this._characterNameplateAlphaFactor;
				if (flag)
				{
					this._characterNameplateAlphaFactor = value;
					base.OnPropertyChangedWithValue(value, "CharacterNameplateAlphaFactor");
				}
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0004F6A4 File Offset: 0x0004D8A4
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0004F6BC File Offset: 0x0004D8BC
		[DataSourceProperty]
		public string CharacterNameTextBrush
		{
			get
			{
				return this._characterNameTextBrush;
			}
			set
			{
				bool flag = value != this._characterNameTextBrush;
				if (flag)
				{
					this._characterNameTextBrush = value;
					base.OnPropertyChangedWithValue<string>(value, "CharacterNameTextBrush");
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0004F6F0 File Offset: 0x0004D8F0
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0004F708 File Offset: 0x0004D908
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				bool flag = value != this._nameText;
				if (flag)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0004F73C File Offset: 0x0004D93C
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0004F754 File Offset: 0x0004D954
		[DataSourceProperty]
		public OfficialPositionPanelIconStringItemWithHintVM HeroStatusInForceData
		{
			get
			{
				return this._heroStatusInForceData;
			}
			set
			{
				bool flag = value != this._heroStatusInForceData;
				if (flag)
				{
					this._heroStatusInForceData = value;
					this.RefreshAllIconsPositionYOffset();
					base.OnPropertyChangedWithValue<OfficialPositionPanelIconStringItemWithHintVM>(value, "HeroStatusInForceData");
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0004F790 File Offset: 0x0004D990
		public int HeroStatusInForceDataPositionYOffset
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0004F7A4 File Offset: 0x0004D9A4
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0004F7BC File Offset: 0x0004D9BC
		[DataSourceProperty]
		public OfficialPositionPanelIconStringItemWithHintVM HeroCourtOPData
		{
			get
			{
				return this._heroCourtOPData;
			}
			set
			{
				bool flag = value != this._heroCourtOPData;
				if (flag)
				{
					this._heroCourtOPData = value;
					this.RefreshAllIconsPositionYOffset();
					base.OnPropertyChangedWithValue<OfficialPositionPanelIconStringItemWithHintVM>(value, "HeroCourtOPData");
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0004F7F8 File Offset: 0x0004D9F8
		public int HeroCourtOPDataPositionYOffset
		{
			get
			{
				int num = 5;
				bool flag = !string.IsNullOrEmpty(this.HeroStatusInForceData.Text);
				if (flag)
				{
					num += 20;
				}
				return num;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0004F82C File Offset: 0x0004DA2C
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0004F844 File Offset: 0x0004DA44
		[DataSourceProperty]
		public OfficialPositionPanelIconStringItemWithHintVM HeroTaiShouOPData
		{
			get
			{
				return this._heroTaiShouOPData;
			}
			set
			{
				bool flag = value != this._heroTaiShouOPData;
				if (flag)
				{
					this._heroTaiShouOPData = value;
					this.RefreshAllIconsPositionYOffset();
					base.OnPropertyChangedWithValue<OfficialPositionPanelIconStringItemWithHintVM>(value, "HeroTaiShouOPData");
				}
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0004F880 File Offset: 0x0004DA80
		public int HeroTaiShouOPDataPositionYOffset
		{
			get
			{
				int num = 5;
				bool flag = !string.IsNullOrEmpty(this.HeroStatusInForceData.Text);
				if (flag)
				{
					num += 20;
				}
				bool flag2 = !string.IsNullOrEmpty(this.HeroCourtOPData.Text);
				if (flag2)
				{
					num += 20;
				}
				return num;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0004F8D4 File Offset: 0x0004DAD4
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0004F8EC File Offset: 0x0004DAEC
		[DataSourceProperty]
		public OfficialPositionPanelIconStringItemWithHintVM HeroNobleOPData
		{
			get
			{
				return this._heroNobleOPData;
			}
			set
			{
				bool flag = value != this._heroNobleOPData;
				if (flag)
				{
					this._heroNobleOPData = value;
					this.RefreshAllIconsPositionYOffset();
					base.OnPropertyChangedWithValue<OfficialPositionPanelIconStringItemWithHintVM>(value, "HeroNobleOPData");
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0004F928 File Offset: 0x0004DB28
		public int HeroNobleOPDataPositionYOffset
		{
			get
			{
				int num = 5;
				bool flag = !string.IsNullOrEmpty(this.HeroStatusInForceData.Text);
				if (flag)
				{
					num += 20;
				}
				bool flag2 = !string.IsNullOrEmpty(this.HeroCourtOPData.Text);
				if (flag2)
				{
					num += 20;
				}
				bool flag3 = !string.IsNullOrEmpty(this.HeroTaiShouOPData.Text);
				if (flag3)
				{
					num += 20;
				}
				return num;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0004F99C File Offset: 0x0004DB9C
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0004F9B4 File Offset: 0x0004DBB4
		[DataSourceProperty]
		public bool ShouldShowNameplate
		{
			get
			{
				return this._shouldShowNameplate;
			}
			set
			{
				bool flag = value != this._shouldShowNameplate;
				if (flag)
				{
					this._shouldShowNameplate = value;
					base.OnPropertyChangedWithValue(value, "ShouldShowNameplate");
					bool shouldShowNameplate = this._shouldShowNameplate;
					if (shouldShowNameplate)
					{
						this.LineMarginTop = 144;
					}
					else
					{
						this.LineMarginTop = 129;
					}
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0004FA10 File Offset: 0x0004DC10
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0004FA28 File Offset: 0x0004DC28
		[DataSourceProperty]
		public int LineSuggestedHeight
		{
			get
			{
				return this._lineSuggestedHeight;
			}
			set
			{
				bool flag = value != this._lineSuggestedHeight;
				if (flag)
				{
					this._lineSuggestedHeight = value;
					base.OnPropertyChangedWithValue(value, "LineSuggestedHeight");
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0004FA5C File Offset: 0x0004DC5C
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0004FA74 File Offset: 0x0004DC74
		[DataSourceProperty]
		public int LineMarginTop
		{
			get
			{
				return this._lineMarginTop;
			}
			set
			{
				bool flag = value != this._lineMarginTop;
				if (flag)
				{
					this._lineMarginTop = value;
					base.OnPropertyChangedWithValue(value, "LineMarginTop");
				}
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0004FAA8 File Offset: 0x0004DCA8
		private void RefreshAllIconsPositionYOffset()
		{
			bool flag = this.HeroStatusInForceData != null;
			if (flag)
			{
				this.HeroStatusInForceData.PositionYOffset = this.HeroStatusInForceDataPositionYOffset;
				this.HeroStatusInForceData.BrushName = "OfficialPosition.SubPage.Element.CourtOPHint.Text";
			}
			bool flag2 = this.HeroCourtOPData != null;
			if (flag2)
			{
				this.HeroCourtOPData.PositionYOffset = this.HeroCourtOPDataPositionYOffset;
				this.HeroCourtOPData.BrushName = "OfficialPosition.SubPage.Element.CourtOPHint.Text";
			}
			bool flag3 = this.HeroTaiShouOPData != null;
			if (flag3)
			{
				this.HeroTaiShouOPData.PositionYOffset = this.HeroTaiShouOPDataPositionYOffset;
				this.HeroTaiShouOPData.BrushName = "OfficialPosition.SubPage.Element.CourtOPHint.Text";
			}
			bool flag4 = this.HeroNobleOPData != null;
			if (flag4)
			{
				this.HeroNobleOPData.PositionYOffset = this.HeroNobleOPDataPositionYOffset;
				this.HeroNobleOPData.BrushName = "OfficialPosition.SubPage.Element.NobleOPHint.Text";
			}
		}

		// Token: 0x0400031E RID: 798
		private ImageIdentifierVM _ImageIdentifier;

		// Token: 0x0400031F RID: 799
		private string _characterNameText;

		// Token: 0x04000320 RID: 800
		private string _characterNameTextBrush;

		// Token: 0x04000321 RID: 801
		private float _characterNameplateAlphaFactor;

		// Token: 0x04000322 RID: 802
		private string _nameText;

		// Token: 0x04000323 RID: 803
		private OfficialPositionPanelIconStringItemWithHintVM _heroStatusInForceData;

		// Token: 0x04000324 RID: 804
		private OfficialPositionPanelIconStringItemWithHintVM _heroCourtOPData;

		// Token: 0x04000325 RID: 805
		private OfficialPositionPanelIconStringItemWithHintVM _heroTaiShouOPData;

		// Token: 0x04000326 RID: 806
		private OfficialPositionPanelIconStringItemWithHintVM _heroNobleOPData;

		// Token: 0x04000327 RID: 807
		private bool _shouldShowNameplate;

		// Token: 0x04000328 RID: 808
		private int _lineSuggestedHeight;

		// Token: 0x04000329 RID: 809
		private int _lineMarginTop;

		// Token: 0x0400032A RID: 810
		private KingdomOfficialPositionVM _parentVM;

		// Token: 0x0400032B RID: 811
		private bool _isActiveUnit;
	}
}
