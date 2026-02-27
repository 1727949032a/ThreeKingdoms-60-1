using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.UIEX
{
	// Token: 0x020000B7 RID: 183
	[ViewModelMixin("RefreshValues")]
	internal class EncyclopediaHeroPageVM_Speciality_Mixin : BaseViewModelMixin<EncyclopediaHeroPageVM>
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x0003E784 File Offset: 0x0003C984
		public EncyclopediaHeroPageVM_Speciality_Mixin(EncyclopediaHeroPageVM vm) : base(vm)
		{
			this._vm = vm;
			this._hero = TKReflectionHelper.GetPrivateFieldValue<EncyclopediaHeroPageVM, Hero>(vm, "_hero");
			this.Specialities = new MBBindingList<HeroSpecialityVM>();
			this.OnRefresh();
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0003E7BC File Offset: 0x0003C9BC
		public override void OnRefresh()
		{
			HashSet<HeroSpeciality> heroAllSpecialitiesReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroAllSpecialitiesReadOnly(this._hero);
			this.Specialities = new MBBindingList<HeroSpecialityVM>();
			bool flag = heroAllSpecialitiesReadOnly != null;
			if (flag)
			{
				heroAllSpecialitiesReadOnly.ToList<HeroSpeciality>().ForEach(delegate(HeroSpeciality hs)
				{
					this.Specialities.Add(new HeroSpecialityVM(hs));
				});
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0003E80C File Offset: 0x0003CA0C
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0003E824 File Offset: 0x0003CA24
		[DataSourceProperty]
		public MBBindingList<HeroSpecialityVM> Specialities
		{
			get
			{
				return this._specialities;
			}
			set
			{
				bool flag = value != this._specialities;
				if (flag)
				{
					this._specialities = value;
					EncyclopediaHeroPageVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<MBBindingList<HeroSpecialityVM>>(value, "Specialities");
					}
				}
			}
		}

		// Token: 0x040001AE RID: 430
		private readonly EncyclopediaHeroPageVM _vm;

		// Token: 0x040001AF RID: 431
		private readonly Hero _hero;

		// Token: 0x040001B0 RID: 432
		private MBBindingList<HeroSpecialityVM> _specialities;
	}
}
