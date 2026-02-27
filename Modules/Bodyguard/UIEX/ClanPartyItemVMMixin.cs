using System;
using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x02000270 RID: 624
	[ViewModelMixin("RefreshValues")]
	internal sealed class ClanPartyItemVMMixin : BaseViewModelMixin<ClanPartyItemVM>
	{
		// Token: 0x06001434 RID: 5172 RVA: 0x000BEC68 File Offset: 0x000BCE68
		public ClanPartyItemVMMixin(ClanPartyItemVM vm) : base(vm)
		{
			this.ExtendedRoles = new MBBindingList<ExtendedClanRoleItemVM>();
			this._vm = vm;
			this._vm.RefreshValues();
			SpriteData spriteData = UIResourceManager.SpriteData;
			TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
			ResourceDepot uiresourceDepot = UIResourceManager.UIResourceDepot;
			this._partyCategory = spriteData.SpriteCategories["ui_partyscreen"];
			this._partyCategory.Load(resourceContext, uiresourceDepot);
			bool flag = this._vm.Party == PartyBase.MainParty;
			if (flag)
			{
				Campaign.Current.BodyguardComponent().ActiveExtendedClanParty = this;
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000BECFC File Offset: 0x000BCEFC
		public override void OnRefresh()
		{
			this.UpdateExtendedProperties();
			base.OnPropertyChanged("ExtendedRoles");
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000BED12 File Offset: 0x000BCF12
		public override void OnFinalize()
		{
			this._partyCategory.Unload();
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000BED24 File Offset: 0x000BCF24
		public void UpdateExtendedProperties()
		{
			this.ExtendedRoles.ApplyActionOnAllItems(delegate(ExtendedClanRoleItemVM x)
			{
				x.OnFinalize();
			});
			this.ExtendedRoles.Clear();
			foreach (ExtendedPartyRole role in this.GetExtendedAssignablePartyRoles())
			{
				this.ExtendedRoles.Add(new ExtendedClanRoleItemVM(this._vm.Party.MobileParty, role, this._vm.HeroMembers, new Action<ExtendedClanRoleItemVM>(this.OnExtendedRoleSelectionToggled), new Action(this.OnExtendedRoleAssigned)));
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x000BEDEC File Offset: 0x000BCFEC
		private IEnumerable<ExtendedPartyRole> GetExtendedAssignablePartyRoles()
		{
			yield return ExtendedPartyRole.CaptainOfBodyguard;
			yield break;
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000BEDFC File Offset: 0x000BCFFC
		private void OnExtendedRoleSelectionToggled(ExtendedClanRoleItemVM role)
		{
			this.LastOpenedExtendedRoleSelection = role;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000BEE08 File Offset: 0x000BD008
		private void OnExtendedRoleAssigned()
		{
			this._vm.Roles.ApplyActionOnAllItems(delegate(ClanRoleItemVM x)
			{
				x.Refresh();
			});
			this.ExtendedRoles.ApplyActionOnAllItems(delegate(ExtendedClanRoleItemVM x)
			{
				x.Refresh();
			});
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x000BEE74 File Offset: 0x000BD074
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x000BEE8C File Offset: 0x000BD08C
		[DataSourceProperty]
		public MBBindingList<ExtendedClanRoleItemVM> ExtendedRoles
		{
			get
			{
				return this._extendedRoles;
			}
			set
			{
				bool flag = value != this._extendedRoles;
				if (flag)
				{
					this._extendedRoles = value;
					ClanPartyItemVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<MBBindingList<ExtendedClanRoleItemVM>>(value, "ExtendedRoles");
					}
				}
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x000BEECC File Offset: 0x000BD0CC
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x000BEEE4 File Offset: 0x000BD0E4
		[DataSourceProperty]
		public ExtendedClanRoleItemVM LastOpenedExtendedRoleSelection
		{
			get
			{
				return this._lastOpenedExtendedRoleSelection;
			}
			set
			{
				bool flag = value != this._lastOpenedExtendedRoleSelection;
				if (flag)
				{
					this._lastOpenedExtendedRoleSelection = value;
					ClanPartyItemVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<ExtendedClanRoleItemVM>(value, "LastOpenedExtendedRoleSelection");
					}
				}
			}
		}

		// Token: 0x0400096A RID: 2410
		private readonly ClanPartyItemVM _vm;

		// Token: 0x0400096B RID: 2411
		private MBBindingList<ExtendedClanRoleItemVM> _extendedRoles;

		// Token: 0x0400096C RID: 2412
		private SpriteCategory _partyCategory;

		// Token: 0x0400096D RID: 2413
		private ExtendedClanRoleItemVM _lastOpenedExtendedRoleSelection;
	}
}
