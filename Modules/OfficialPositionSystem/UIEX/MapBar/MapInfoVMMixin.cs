using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.UIEX.MapBar
{
	// Token: 0x02000114 RID: 276
	[ViewModelMixin("Refresh")]
	public class MapInfoVMMixin : BaseViewModelMixin<MapInfoVM>
	{
		// Token: 0x0600066D RID: 1645 RVA: 0x0004D8BF File Offset: 0x0004BABF
		public MapInfoVMMixin(MapInfoVM vm) : base(vm)
		{
			this._vm = vm;
			this._meritHint = new BasicTooltipViewModel(() => "功勋");
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0004D8FC File Offset: 0x0004BAFC
		public override void OnRefresh()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition != null;
			if (flag)
			{
				int merit = heroActiveOfficialPosition.Merit;
				this.Merit = heroActiveOfficialPosition.Merit;
				this.MeritWithAbbrText = CampaignUIHelper.GetAbbreviatedValueTextFromValue(this.Merit);
			}
			else
			{
				TKLog.Instance.Error("无法刷新玩家功勋值。原因：无法获取玩家当前的官职信息.");
				this.IsMeritTooltipWarning = true;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0004D96B File Offset: 0x0004BB6B
		[DataSourceProperty]
		public WeakReference<MapInfoVMMixin> MapInfoMerit
		{
			get
			{
				return new WeakReference<MapInfoVMMixin>(this);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0004D974 File Offset: 0x0004BB74
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0004D98C File Offset: 0x0004BB8C
		[DataSourceProperty]
		public BasicTooltipViewModel MeritHint
		{
			get
			{
				return this._meritHint;
			}
			set
			{
				bool flag = value != this._meritHint;
				if (flag)
				{
					this._meritHint = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "MeritHint");
					}
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0004D9CC File Offset: 0x0004BBCC
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		[DataSourceProperty]
		public int Merit
		{
			get
			{
				return this._merit;
			}
			set
			{
				bool flag = value != this._merit;
				if (flag)
				{
					this._merit = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue(value, "Merit");
					}
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0004DA24 File Offset: 0x0004BC24
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0004DA3C File Offset: 0x0004BC3C
		[DataSourceProperty]
		public string MeritWithAbbrText
		{
			get
			{
				return this._meritWithAbbrText;
			}
			set
			{
				bool flag = value != this._meritWithAbbrText;
				if (flag)
				{
					this._meritWithAbbrText = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<string>(value, "MeritWithAbbrText");
					}
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0004DA7C File Offset: 0x0004BC7C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0004DA94 File Offset: 0x0004BC94
		[DataSourceProperty]
		public bool IsMeritTooltipWarning
		{
			get
			{
				return this._isMeritTooltipWarning;
			}
			set
			{
				bool flag = value != this._isMeritTooltipWarning;
				if (flag)
				{
					this._isMeritTooltipWarning = value;
					MapInfoVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue(value, "IsMeritTooltipWarning");
					}
				}
			}
		}

		// Token: 0x040002FA RID: 762
		private readonly MapInfoVM _vm;

		// Token: 0x040002FB RID: 763
		private BasicTooltipViewModel _meritHint;

		// Token: 0x040002FC RID: 764
		private int _merit;

		// Token: 0x040002FD RID: 765
		private string _meritWithAbbrText;

		// Token: 0x040002FE RID: 766
		private bool _isMeritTooltipWarning;
	}
}
