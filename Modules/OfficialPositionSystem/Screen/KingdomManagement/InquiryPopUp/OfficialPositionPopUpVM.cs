using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Inquiries;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryPopUp
{
	// Token: 0x02000131 RID: 305
	public abstract class OfficialPositionPopUpVM : PopUpBaseVM, INotifyPropertyChanged
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x000525C0 File Offset: 0x000507C0
		public OfficialPositionPopUpVM(Action closeQuery) : base(closeQuery)
		{
			base.ButtonCancelHint = new HintViewModel();
			base.ButtonOkHint = new HintViewModel();
			this.DoneButtonDisabledReasonHint = new HintViewModel();
			this.CurrentUnit = new CustomOfficialPositionHeroUnitVM(null, false, null);
			this.AssignToUnit = new CustomOfficialPositionHeroUnitVM(null, false, null);
		}

		// Token: 0x06000750 RID: 1872
		public abstract void SetData(OfficialPositionInquiryData data);

		// Token: 0x06000751 RID: 1873 RVA: 0x00052618 File Offset: 0x00050818
		public void UpdateAffirmativeText(string affirmativeText)
		{
			base.ButtonOkLabel = affirmativeText;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00052623 File Offset: 0x00050823
		public override void ExecuteAffirmativeAction()
		{
			base.CloseQuery();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00052630 File Offset: 0x00050830
		public override void ExecuteNegativeAction()
		{
			Action negativeAction = this._data.NegativeAction;
			bool flag = negativeAction != null;
			if (flag)
			{
				negativeAction();
			}
			base.CloseQuery();
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00052664 File Offset: 0x00050864
		public virtual void ExecuteAssignOPToNpc()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (Hero hero in Clan.PlayerClan.Kingdom.Heroes)
			{
				bool isKingdomLeader = hero.IsKingdomLeader;
				if (!isKingdomLeader)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
					string text = (heroActiveMilitaryOP == null) ? hero.Name.ToString() : (heroActiveMilitaryOP.Name.ToString() + " " + hero.Name.ToString());
					bool flag = hero != null && (hero.IsLord || hero.IsPlayerCompanion) && hero.IsAlive && hero.IsActive;
					if (flag)
					{
						list.Add(new InquiryElement(hero, text, new ImageIdentifier(CharacterCode.CreateFrom(hero.CharacterObject)), true, string.Empty));
					}
				}
			}
			list.Add(new InquiryElement(null, "無", new ImageIdentifier(0)));
			MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(new TextObject("{=xxxxx}授予官职", null).ToString(), new TextObject("{=xxxxx}选择要将本官职授予给：", null).ToString(), list, true, 1, 1, GameTexts.FindText("str_done", null).ToString(), new TextObject("{=3CpNUnVl}Cancel", null).ToString(), new Action<List<InquiryElement>>(this.OnNpcSelectedForNewCustomOP), new Action<List<InquiryElement>>(this.OnNpcSelectionCancel), "", false), true, false);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x000527F8 File Offset: 0x000509F8
		protected void OnNpcSelectedForNewCustomOP(List<InquiryElement> npc)
		{
			bool flag = npc.First<InquiryElement>().Identifier == null;
			Hero hero;
			if (flag)
			{
				hero = null;
			}
			else
			{
				hero = (npc.First<InquiryElement>().Identifier as Hero);
			}
			this.AssignToUnit = new CustomOfficialPositionHeroUnitVM((hero == null) ? null : hero.CharacterObject, true, new Action(this.ExecuteAssignOPToNpc));
			this._opToAssignTo = hero;
			PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
			if (onOfficialPositionPropertyChanged != null)
			{
				onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("_opToAssignTo"));
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0005287B File Offset: 0x00050A7B
		protected void OnNpcSelectionCancel(List<InquiryElement> npc)
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0005287E File Offset: 0x00050A7E
		public override void OnClearData()
		{
			base.OnClearData();
			this._data = null;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0005288F File Offset: 0x00050A8F
		protected virtual void OnParentPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00052894 File Offset: 0x00050A94
		[DataSourceProperty]
		public virtual bool IsAssignOP
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x000528A8 File Offset: 0x00050AA8
		[DataSourceProperty]
		public virtual int PanelWidth
		{
			get
			{
				return 700;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000528C0 File Offset: 0x00050AC0
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x000528D8 File Offset: 0x00050AD8
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> SortSelectionOPLevel
		{
			get
			{
				return this._opLevelSelector;
			}
			set
			{
				bool flag = value != this._opLevelSelector;
				if (flag)
				{
					this._opLevelSelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "SortSelectionOPLevel");
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0005290C File Offset: 0x00050B0C
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x00052924 File Offset: 0x00050B24
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> SortSelectionGovernedBy
		{
			get
			{
				return this._governedBySelector;
			}
			set
			{
				bool flag = value != this._governedBySelector;
				if (flag)
				{
					this._governedBySelector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "SortSelectionGovernedBy");
				}
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00052958 File Offset: 0x00050B58
		protected void OnOPLevelSelectorChange(SelectorVM<SelectorItemVM> selector)
		{
			bool flag = selector != null;
			if (flag)
			{
				SelectorItemVM currentItem = selector.GetCurrentItem();
				bool flag2 = currentItem != null;
				if (flag2)
				{
					this._opLevel = this._data.AvailableOfficialPositionLevelDict[currentItem.StringItem];
					base.OnPropertyChangedWithValue(this.SoldierBonusIntMax, "SoldierBonusIntMax");
					base.OnPropertyChangedWithValue(this.CompanionBonusIntMax, "CompanionBonusIntMax");
					base.OnPropertyChangedWithValue(this.ArmyBonusIntMax, "ArmyBonusIntMax");
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("_opLevel"));
					}
				}
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x000529F4 File Offset: 0x00050BF4
		protected void OnGovernedBySelectorChange(SelectorVM<SelectorItemVM> selector)
		{
			bool flag = selector != null;
			if (flag)
			{
				SelectorItemVM currentItem = selector.GetCurrentItem();
				bool flag2 = currentItem != null;
				if (flag2)
				{
					this._governedByOP = this._data.CourtOfficialPositionDict[currentItem.StringItem];
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("_governedByOP"));
					}
				}
			}
		}

		// Token: 0x06000761 RID: 1889
		protected abstract void UpdateOPCost();

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00052A58 File Offset: 0x00050C58
		[DataSourceProperty]
		public virtual bool IsCreateOP
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00052A6C File Offset: 0x00050C6C
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00052A84 File Offset: 0x00050C84
		[DataSourceProperty]
		public string OpNameText
		{
			get
			{
				return this._opNameText;
			}
			set
			{
				bool flag = value != this._opNameText;
				if (flag)
				{
					this._opNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "OpNameText");
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("OpNameText"));
					}
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00052AD8 File Offset: 0x00050CD8
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00052AF0 File Offset: 0x00050CF0
		[DataSourceProperty]
		public CustomOfficialPositionHeroUnitVM CurrentUnit
		{
			get
			{
				return this._currentUnit;
			}
			set
			{
				bool flag = value != this._currentUnit;
				if (flag)
				{
					this._currentUnit = value;
					base.OnPropertyChangedWithValue<CustomOfficialPositionHeroUnitVM>(value, "CurrentUnit");
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00052B24 File Offset: 0x00050D24
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00052B3C File Offset: 0x00050D3C
		[DataSourceProperty]
		public CustomOfficialPositionHeroUnitVM AssignToUnit
		{
			get
			{
				return this._assignToUnit;
			}
			set
			{
				bool flag = value != this._assignToUnit;
				if (flag)
				{
					this._assignToUnit = value;
					base.OnPropertyChangedWithValue<CustomOfficialPositionHeroUnitVM>(value, "AssignToUnit");
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00052B70 File Offset: 0x00050D70
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00052B88 File Offset: 0x00050D88
		[DataSourceProperty]
		public int SoldierBonusInt
		{
			get
			{
				return this._inputSoldierBonusText;
			}
			set
			{
				bool flag = value != this._inputSoldierBonusText;
				if (flag)
				{
					this._inputSoldierBonusText = value;
					base.OnPropertyChangedWithValue(value, "SoldierBonusInt");
					base.OnPropertyChangedWithValue<string>(value.ToString(), "SoldierBonusText");
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("SoldierBonusInt"));
					}
				}
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00052BEC File Offset: 0x00050DEC
		[DataSourceProperty]
		public string SoldierBonusText
		{
			get
			{
				return this._inputSoldierBonusText.ToString();
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00052C09 File Offset: 0x00050E09
		[DataSourceProperty]
		public virtual int SoldierBonusIntMax { get; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00052C14 File Offset: 0x00050E14
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00052C2C File Offset: 0x00050E2C
		[DataSourceProperty]
		public int CompanionBonusInt
		{
			get
			{
				return this._inputCompanionBonus;
			}
			set
			{
				bool flag = value != this._inputCompanionBonus;
				if (flag)
				{
					this._inputCompanionBonus = value;
					base.OnPropertyChangedWithValue(value, "CompanionBonusInt");
					base.OnPropertyChangedWithValue<string>(value.ToString(), "CompanionBonusText");
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("CompanionBonusInt"));
					}
				}
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00052C90 File Offset: 0x00050E90
		[DataSourceProperty]
		public string CompanionBonusText
		{
			get
			{
				return this._inputCompanionBonus.ToString();
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00052CAD File Offset: 0x00050EAD
		[DataSourceProperty]
		public virtual int CompanionBonusIntMax { get; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00052CB8 File Offset: 0x00050EB8
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x00052CD0 File Offset: 0x00050ED0
		[DataSourceProperty]
		public int ArmyBonusInt
		{
			get
			{
				return this._inputArmyBonus;
			}
			set
			{
				bool flag = value != this._inputArmyBonus;
				if (flag)
				{
					this._inputArmyBonus = value;
					base.OnPropertyChangedWithValue(value, "ArmyBonusInt");
					base.OnPropertyChangedWithValue<string>(value.ToString(), "ArmyBonusText");
					PropertyChangedEventHandler onOfficialPositionPropertyChanged = this.OnOfficialPositionPropertyChanged;
					if (onOfficialPositionPropertyChanged != null)
					{
						onOfficialPositionPropertyChanged(this, new PropertyChangedEventArgs("ArmyBonusInt"));
					}
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00052D34 File Offset: 0x00050F34
		[DataSourceProperty]
		public string ArmyBonusText
		{
			get
			{
				return this._inputArmyBonus.ToString();
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00052D51 File Offset: 0x00050F51
		[DataSourceProperty]
		public virtual int ArmyBonusIntMax { get; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00052D5C File Offset: 0x00050F5C
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00052D74 File Offset: 0x00050F74
		[DataSourceProperty]
		public Color InfluenceCostColor
		{
			get
			{
				return this._influenceCostColor;
			}
			set
			{
				this._influenceCostColor = value;
				base.OnPropertyChangedWithValue(value, "InfluenceCostColor");
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00052D8C File Offset: 0x00050F8C
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00052DA4 File Offset: 0x00050FA4
		[DataSourceProperty]
		public virtual int OPInfluenceCost
		{
			get
			{
				return this._influenceCost;
			}
			set
			{
				this._influenceCost = value;
				base.OnPropertyChangedWithValue(value, "OPInfluenceCost");
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x00052DBC File Offset: 0x00050FBC
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x00052DD4 File Offset: 0x00050FD4
		[DataSourceProperty]
		public HintViewModel DoneButtonDisabledReasonHint
		{
			get
			{
				return this._doneButtonDisabledReasonHint;
			}
			set
			{
				bool flag = value != this._doneButtonDisabledReasonHint;
				if (flag)
				{
					this._doneButtonDisabledReasonHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DoneButtonDisabledReasonHint");
				}
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600077B RID: 1915 RVA: 0x00052E08 File Offset: 0x00051008
		// (remove) Token: 0x0600077C RID: 1916 RVA: 0x00052E40 File Offset: 0x00051040
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		protected event PropertyChangedEventHandler OnOfficialPositionPropertyChanged;

		// Token: 0x04000341 RID: 833
		protected OfficialPositionInquiryData _data;

		// Token: 0x04000342 RID: 834
		protected SelectorVM<SelectorItemVM> _opLevelSelector;

		// Token: 0x04000343 RID: 835
		protected int _opLevel;

		// Token: 0x04000345 RID: 837
		protected SelectorVM<SelectorItemVM> _governedBySelector;

		// Token: 0x04000346 RID: 838
		protected OfficialPosition _officialPosition;

		// Token: 0x04000347 RID: 839
		protected OfficialPosition _governedByOP;

		// Token: 0x04000348 RID: 840
		protected Hero _opToAssignTo;

		// Token: 0x04000349 RID: 841
		private CustomOfficialPositionHeroUnitVM _currentUnit;

		// Token: 0x0400034A RID: 842
		private CustomOfficialPositionHeroUnitVM _assignToUnit;

		// Token: 0x0400034B RID: 843
		protected string _opNameText;

		// Token: 0x0400034C RID: 844
		protected int _inputSoldierBonusText;

		// Token: 0x0400034D RID: 845
		protected int _inputCompanionBonus;

		// Token: 0x0400034E RID: 846
		protected int _inputArmyBonus;

		// Token: 0x0400034F RID: 847
		private int _influenceCost;

		// Token: 0x04000350 RID: 848
		private Color _influenceCostColor;

		// Token: 0x04000351 RID: 849
		private HintViewModel _doneButtonDisabledReasonHint;
	}
}
