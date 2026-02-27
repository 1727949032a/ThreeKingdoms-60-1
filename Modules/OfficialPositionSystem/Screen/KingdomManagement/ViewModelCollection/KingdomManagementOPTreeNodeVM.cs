using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x02000129 RID: 297
	public class KingdomManagementOPTreeNodeVM : ViewModel
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x0004EED0 File Offset: 0x0004D0D0
		public KingdomManagementOPTreeNodeVM(Kingdom kingdom, OfficialPosition forceLeaderOP_With_Subordinates, bool isRootNode, KingdomOfficialPositionVM parentVm, KingdomManagementOPTreeNodeVM governedByVm)
		{
			KingdomManagementOPTreeNodeVM <>4__this = this;
			this._kingdom = kingdom;
			this._officialPosition = forceLeaderOP_With_Subordinates;
			this._kingdomOfficialPositionVM = parentVm;
			this._governedBy = governedByVm;
			TKCampaign tkcampaign = TKCampaign.Current;
			Hero hero;
			if (tkcampaign == null)
			{
				hero = null;
			}
			else
			{
				OfficialPositionMilitaryBehavior military = tkcampaign.Military;
				hero = ((military != null) ? military.GetHeroWithMilitaryOpInForce(kingdom, forceLeaderOP_With_Subordinates) : null);
			}
			Hero hero2 = hero;
			this._hero = hero2;
			this.Unit = new KingdomManagementOPUnitVM(hero2, forceLeaderOP_With_Subordinates, parentVm);
			this.Branch = null;
			bool flag = !isRootNode;
			if (flag)
			{
				this.Branch = new MBBindingList<KingdomManagementOPTreeNodeVM>();
				List<OfficialPosition> subordinates = forceLeaderOP_With_Subordinates.GetSubordinates(kingdom);
				if (subordinates != null)
				{
					subordinates.ForEach(delegate(OfficialPosition subordinateOp)
					{
						<>4__this.Branch.Add(new KingdomManagementOPTreeNodeVM(kingdom, subordinateOp, false, parentVm, <>4__this));
					});
				}
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0004EFAC File Offset: 0x0004D1AC
		public void DelayedTreeInitialize()
		{
			bool flag = this.Branch == null;
			if (flag)
			{
				this.Branch = new MBBindingList<KingdomManagementOPTreeNodeVM>();
				List<OfficialPosition> subordinates = this._officialPosition.GetSubordinates(this._kingdom);
				if (subordinates != null)
				{
					subordinates.ForEach(delegate(OfficialPosition subordinateOp)
					{
						this.Branch.Add(new KingdomManagementOPTreeNodeVM(this._kingdom, subordinateOp, false, this._kingdomOfficialPositionVM, this));
					});
				}
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0004F000 File Offset: 0x0004D200
		public bool TryRemoveBranch(KingdomManagementOPTreeNodeVM branchItem)
		{
			MBBindingList<KingdomManagementOPTreeNodeVM> branch = this.Branch;
			this.Branch = new MBBindingList<KingdomManagementOPTreeNodeVM>();
			foreach (KingdomManagementOPTreeNodeVM kingdomManagementOPTreeNodeVM in branch)
			{
				bool flag = kingdomManagementOPTreeNodeVM != branchItem;
				if (flag)
				{
					this.Branch.Add(kingdomManagementOPTreeNodeVM);
				}
			}
			return true;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0004F07C File Offset: 0x0004D27C
		public void TryAttachNewBranch(KingdomManagementOPTreeNodeVM branchItem)
		{
			this.Branch.Add(branchItem);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0004F08C File Offset: 0x0004D28C
		public bool TryAttachCustomOP(OfficialPosition customOp)
		{
			bool flag = customOp.IsGovernedBy(this._kingdom, this._officialPosition);
			bool result;
			if (flag)
			{
				this.Branch.Add(new KingdomManagementOPTreeNodeVM(this._kingdom, customOp, false, this._kingdomOfficialPositionVM, this));
				result = true;
			}
			else
			{
				foreach (KingdomManagementOPTreeNodeVM kingdomManagementOPTreeNodeVM in this.Branch)
				{
					bool flag2 = kingdomManagementOPTreeNodeVM.TryAttachCustomOP(customOp);
					bool flag3 = flag2;
					if (flag3)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0004F130 File Offset: 0x0004D330
		public void RefreshSelectedNode(KingdomManagementOPUnitVM unit)
		{
			bool flag = this.Unit == unit;
			if (flag)
			{
				this.Unit.IsActiveUnit = !this.Unit.IsActiveUnit;
			}
			else
			{
				this.Unit.IsActiveUnit = false;
			}
			foreach (KingdomManagementOPTreeNodeVM kingdomManagementOPTreeNodeVM in this.Branch)
			{
				kingdomManagementOPTreeNodeVM.RefreshSelectedNode(unit);
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0004F1C0 File Offset: 0x0004D3C0
		public KingdomManagementOPTreeNodeVM GetTopMostSelectedNode()
		{
			TKLog.Instance.Debug(string.Format("正在检查{0}", this._officialPosition.Name));
			bool isActiveUnit = this.Unit.IsActiveUnit;
			KingdomManagementOPTreeNodeVM result;
			if (isActiveUnit)
			{
				result = this;
			}
			else
			{
				bool flag = this.Branch != null;
				if (flag)
				{
					foreach (KingdomManagementOPTreeNodeVM kingdomManagementOPTreeNodeVM in this.Branch)
					{
						KingdomManagementOPTreeNodeVM topMostSelectedNode = kingdomManagementOPTreeNodeVM.GetTopMostSelectedNode();
						bool flag2 = topMostSelectedNode != null;
						if (flag2)
						{
							return topMostSelectedNode;
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0004F270 File Offset: 0x0004D470
		private bool HasCourtOP(Hero hero, List<OfficialPosition> heroAllTypeOPs)
		{
			foreach (OfficialPosition officialPosition in heroAllTypeOPs)
			{
				bool flag = officialPosition.IsMilitaryOP() && !officialPosition.IsLowLevelMilitaryOP() && officialPosition.ID != "sg_op_baishen" && (officialPosition.ID != "sg_op_biebusima" || hero == Hero.MainHero);
				if (flag)
				{
					return true;
				}
				bool flag2 = officialPosition.IsNobleOP();
				if (flag2)
				{
					return true;
				}
				bool flag3 = officialPosition.IsPoliticalOP() && officialPosition.ID != "sg_op_taishou";
				if (flag3)
				{
					return true;
				}
				bool flag4 = officialPosition.IsWartempOP();
				if (flag4)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0004F358 File Offset: 0x0004D558
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0004F370 File Offset: 0x0004D570
		[DataSourceProperty]
		public MBBindingList<KingdomManagementOPTreeNodeVM> Branch
		{
			get
			{
				return this._branch;
			}
			set
			{
				bool flag = value != this._branch;
				if (flag)
				{
					this._branch = value;
					base.OnPropertyChangedWithValue<MBBindingList<KingdomManagementOPTreeNodeVM>>(value, "Branch");
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0004F3A4 File Offset: 0x0004D5A4
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0004F3BC File Offset: 0x0004D5BC
		[DataSourceProperty]
		public KingdomManagementOPUnitVM Unit
		{
			get
			{
				return this._unit;
			}
			set
			{
				bool flag = value != this._unit;
				if (flag)
				{
					this._unit = value;
					base.OnPropertyChangedWithValue<KingdomManagementOPUnitVM>(value, "Unit");
				}
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0004F3F0 File Offset: 0x0004D5F0
		public override void RefreshValues()
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0004F3F4 File Offset: 0x0004D5F4
		public OfficialPosition UnderlyingOfficialPosition
		{
			get
			{
				return this._officialPosition;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0004F40C File Offset: 0x0004D60C
		public Hero UnderlyingHero
		{
			get
			{
				return this._hero;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0004F424 File Offset: 0x0004D624
		private int GetHeroMaxOPLevel(List<OfficialPosition> heroAllTypeOPs)
		{
			return (int)heroAllTypeOPs.Max((OfficialPosition o) => o.Level);
		}

		// Token: 0x04000317 RID: 791
		private KingdomManagementOPTreeNodeVM _governedBy;

		// Token: 0x04000318 RID: 792
		private KingdomManagementOPUnitVM _unit;

		// Token: 0x04000319 RID: 793
		private MBBindingList<KingdomManagementOPTreeNodeVM> _branch;

		// Token: 0x0400031A RID: 794
		private Kingdom _kingdom;

		// Token: 0x0400031B RID: 795
		private OfficialPosition _officialPosition;

		// Token: 0x0400031C RID: 796
		private Hero _hero;

		// Token: 0x0400031D RID: 797
		private KingdomOfficialPositionVM _kingdomOfficialPositionVM;
	}
}
