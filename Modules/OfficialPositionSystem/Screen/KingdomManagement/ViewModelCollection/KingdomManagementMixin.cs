using System;
using System.Reflection;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x02000128 RID: 296
	[ViewModelMixin("RefreshValues")]
	public class KingdomManagementMixin : BaseViewModelMixin<KingdomManagementVM>
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x0004EBBC File Offset: 0x0004CDBC
		public KingdomManagementMixin(KingdomManagementVM vm) : base(vm)
		{
			this._vm = vm;
			this._forceDecision = KingdomManagementMixin.GetKingdomManagementVMForceDecideDecisionDelegate(vm);
			this.OfficialPosition = new KingdomOfficialPositionVM(vm.Kingdom, this._forceDecision);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0004EBF4 File Offset: 0x0004CDF4
		private static Action<KingdomDecision> GetKingdomManagementVMForceDecideDecisionDelegate(KingdomManagementVM instance)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance");
			}
			Type typeFromHandle = typeof(KingdomManagementVM);
			MethodInfo method = typeFromHandle.GetMethod("ForceDecideDecision", BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag2 = method == null;
			if (flag2)
			{
				throw new InvalidOperationException("Method [ForceDecideDecision] not found in type '" + typeFromHandle.FullName + "'.");
			}
			return (Action<KingdomDecision>)Delegate.CreateDelegate(typeof(Action<KingdomDecision>), instance, method);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0004EC71 File Offset: 0x0004CE71
		public override void OnRefresh()
		{
			this.OfficialPositionText = GameTexts.FindText("str_officialposition_group", null).ToString();
			KingdomOfficialPositionVM officialPosition = this.OfficialPosition;
			if (officialPosition != null)
			{
				officialPosition.RefreshValues();
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0004EC9D File Offset: 0x0004CE9D
		[DataSourceMethod]
		public void ExecuteShowClan_Patched()
		{
			this.SetSelectedCategory(1);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0004ECA8 File Offset: 0x0004CEA8
		[DataSourceMethod]
		public void ExecuteShowFiefs_Patched()
		{
			this.SetSelectedCategory(2);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0004ECB3 File Offset: 0x0004CEB3
		[DataSourceMethod]
		public void ExecuteShowOfficialPosition()
		{
			this.SetSelectedCategory(3);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0004ECBE File Offset: 0x0004CEBE
		[DataSourceMethod]
		public void ExecuteShowPolicies_Patched()
		{
			this.SetSelectedCategory(4);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0004ECC9 File Offset: 0x0004CEC9
		[DataSourceMethod]
		public void ExecuteShowArmy_Patched()
		{
			this.SetSelectedCategory(5);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0004ECD4 File Offset: 0x0004CED4
		[DataSourceMethod]
		public void ExecuteShowDiplomacy_Patched()
		{
			this.SetSelectedCategory(6);
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0004ECE0 File Offset: 0x0004CEE0
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0004ECF8 File Offset: 0x0004CEF8
		[DataSourceProperty]
		public string OfficialPositionText
		{
			get
			{
				return this._officialPositionText;
			}
			set
			{
				bool flag = value != this._officialPositionText;
				if (flag)
				{
					this._officialPositionText = value;
					KingdomManagementVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<string>(value, "OfficialPositionText");
					}
				}
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0004ED38 File Offset: 0x0004CF38
		private void SetSelectedCategory(int index)
		{
			this._vm.Clan.Show = false;
			this._vm.Settlement.Show = false;
			this._vm.Policy.Show = false;
			this._vm.Army.Show = false;
			this._vm.Diplomacy.Show = false;
			this.OfficialPosition.Show = false;
			TKReflectionHelper.SetPrivateFieldValue<KingdomManagementVM, int>(this._vm, "_currentCategory", index);
			bool flag = index == 1;
			if (flag)
			{
				this._vm.Clan.Show = true;
			}
			else
			{
				bool flag2 = index == 2;
				if (flag2)
				{
					this._vm.Settlement.Show = true;
				}
				else
				{
					bool flag3 = index == 3;
					if (flag3)
					{
						this.OfficialPosition.Show = true;
					}
					else
					{
						bool flag4 = index == 4;
						if (flag4)
						{
							this._vm.Policy.Show = true;
						}
						else
						{
							bool flag5 = index == 5;
							if (flag5)
							{
								this._vm.Army.Show = true;
							}
							else
							{
								TKReflectionHelper.SetPrivateFieldValue<KingdomManagementVM, int>(this._vm, "_currentCategory", 6);
								this._vm.Diplomacy.Show = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0004EE78 File Offset: 0x0004D078
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0004EE90 File Offset: 0x0004D090
		[DataSourceProperty]
		public KingdomOfficialPositionVM OfficialPosition
		{
			get
			{
				return this._officialPosition;
			}
			set
			{
				bool flag = value != this._officialPosition;
				if (flag)
				{
					this._officialPosition = value;
					KingdomManagementVM viewModel = base.ViewModel;
					if (viewModel != null)
					{
						viewModel.OnPropertyChangedWithValue<KingdomOfficialPositionVM>(value, "OfficialPosition");
					}
				}
			}
		}

		// Token: 0x04000313 RID: 787
		private string _officialPositionText;

		// Token: 0x04000314 RID: 788
		private KingdomOfficialPositionVM _officialPosition;

		// Token: 0x04000315 RID: 789
		private readonly KingdomManagementVM _vm;

		// Token: 0x04000316 RID: 790
		private readonly Action<KingdomDecision> _forceDecision;
	}
}
