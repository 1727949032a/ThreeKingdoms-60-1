using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryPopUp
{
	// Token: 0x0200012F RID: 303
	public class AssignOfficialPositionPopUpVM : OfficialPositionPopUpVM
	{
		// Token: 0x06000739 RID: 1849 RVA: 0x00051808 File Offset: 0x0004FA08
		public AssignOfficialPositionPopUpVM(Action closeQuery) : base(closeQuery)
		{
			base.OnOfficialPositionPropertyChanged += this.OnParentPropertyChanged;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00051828 File Offset: 0x0004FA28
		protected override void OnParentPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			bool flag = e.PropertyName == "_opToAssignTo";
			if (flag)
			{
				Console.WriteLine("Parent's _opToAssignTo property has changed.");
				this.UpdateOPCost();
				this.UpdateCreateOfficialPositionButton();
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00051868 File Offset: 0x0004FA68
		private void UpdateCreateOfficialPositionButton()
		{
			Tuple<bool, string> tuple = (this._assignOfficialPositionConditon != null) ? this._assignOfficialPositionConditon(this._opCurrentNpc, this._opToAssignTo, this.OPInfluenceCost) : null;
			base.IsButtonOkEnabled = (tuple == null || tuple.Item1);
			base.DoneButtonDisabledReasonHint.HintText = (string.IsNullOrEmpty((tuple != null) ? tuple.Item2 : null) ? TextObject.Empty : new TextObject("{=!}" + tuple.Item2, null));
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000518F0 File Offset: 0x0004FAF0
		protected override void UpdateOPCost()
		{
			int num = (int)(this._officialPosition.Level * 100U + (uint)(this._officialPosition.PartySizeLimitBonus * 10) + (uint)(this._officialPosition.CompanionNumberBonus * 30) + (uint)(this._officialPosition.ArmyNumberBonus * 60));
			bool flag = !this._data.IsPropose;
			if (flag)
			{
				bool flag2 = this._opCurrentNpc == null && this._opToAssignTo != null;
				if (flag2)
				{
					this.OPInfluenceCost = (int)(this._officialPosition.Level * 20U);
				}
				else
				{
					bool flag3 = this._opCurrentNpc != null && this._opToAssignTo == null;
					if (flag3)
					{
						this.OPInfluenceCost = (int)(this._officialPosition.Level * 40U);
					}
					else
					{
						bool flag4 = this._opCurrentNpc != null && this._opToAssignTo != null && this._opCurrentNpc != this._opToAssignTo;
						if (flag4)
						{
							this.OPInfluenceCost = (int)(this._officialPosition.Level * 50U);
						}
					}
				}
			}
			else
			{
				bool flag5 = this._opCurrentNpc == null && this._opToAssignTo != null;
				if (flag5)
				{
					this.OPInfluenceCost = (int)(this._officialPosition.Level * 10U);
				}
				else
				{
					bool flag6 = this._opCurrentNpc != null && this._opToAssignTo == null;
					if (flag6)
					{
						this.OPInfluenceCost = (int)(this._officialPosition.Level * 20U);
					}
					else
					{
						bool flag7 = this._opCurrentNpc != null && this._opToAssignTo != null && this._opCurrentNpc != this._opToAssignTo;
						if (flag7)
						{
							this.OPInfluenceCost = (int)(this._officialPosition.Level * 25U);
						}
					}
				}
			}
			base.InfluenceCostColor = (((float)this.OPInfluenceCost > Clan.PlayerClan.Influence) ? new Color(1f, 0f, 0f, 1f) : Color.White);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00051ADC File Offset: 0x0004FCDC
		public override void ExecuteAffirmativeAction()
		{
			bool flag = this._assignAffirmativeAction != null;
			if (flag)
			{
				this._assignAffirmativeAction(this._officialPosition, this._opCurrentNpc, this._opToAssignTo, this.OPInfluenceCost);
			}
			base.ExecuteAffirmativeAction();
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00051B24 File Offset: 0x0004FD24
		public override void ExecuteAssignOPToNpc()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			foreach (Hero hero in Clan.PlayerClan.Kingdom.Heroes)
			{
				bool isKingdomLeader = hero.IsKingdomLeader;
				if (!isKingdomLeader)
				{
					bool flag = hero != this._opCurrentNpc;
					if (flag)
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
						string text;
						if (heroActiveMilitaryOP != null)
						{
							TextObject name = heroActiveMilitaryOP.Name;
							string str = (name != null) ? name.ToString() : null;
							string str2 = " ";
							TextObject name2 = hero.Name;
							text = str + str2 + ((name2 != null) ? name2.ToString() : null);
						}
						else
						{
							text = hero.Name.ToString();
						}
						string text2 = text;
						bool flag2 = (hero.IsLord || hero.IsPlayerCompanion) && hero.IsAlive && hero.IsActive;
						if (flag2)
						{
							list.Add(new InquiryElement(hero, text2, new ImageIdentifier(CharacterCode.CreateFrom(hero.CharacterObject)), true, string.Empty));
						}
					}
				}
			}
			list.Add(new InquiryElement(null, "無", new ImageIdentifier(0)));
			MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(new TextObject("{=xxxxx}授予官职", null).ToString(), new TextObject("{=xxxxx}选择要将本官职改授给：", null).ToString(), list, true, 1, 1, GameTexts.FindText("str_done", null).ToString(), new TextObject("{=3CpNUnVl}Cancel", null).ToString(), new Action<List<InquiryElement>>(base.OnNpcSelectedForNewCustomOP), new Action<List<InquiryElement>>(base.OnNpcSelectionCancel), "", false), true, false);
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00051CDC File Offset: 0x0004FEDC
		public override bool IsAssignOP
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00051CF0 File Offset: 0x0004FEF0
		public override int PanelWidth
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00051D08 File Offset: 0x0004FF08
		[DataSourceProperty]
		public override int SoldierBonusIntMax
		{
			get
			{
				return this._officialPosition.PartySizeLimitBonus;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00051D28 File Offset: 0x0004FF28
		[DataSourceProperty]
		public override int CompanionBonusIntMax
		{
			get
			{
				return this._officialPosition.CompanionNumberBonus;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00051D48 File Offset: 0x0004FF48
		[DataSourceProperty]
		public override int ArmyBonusIntMax
		{
			get
			{
				return this._officialPosition.ArmyNumberBonus;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00051D68 File Offset: 0x0004FF68
		public override void SetData(OfficialPositionInquiryData data)
		{
			AssignOfficialPositionInquiryData assignOpData = data as AssignOfficialPositionInquiryData;
			this._data = data;
			bool flag = assignOpData != null;
			if (flag)
			{
				this._assignOfficialPositionConditon = assignOpData.AssignOfficialPositionConditon;
				this._assignAffirmativeAction = assignOpData.AssignAffirmativeAction;
				base.TitleText = this._data.TitleText;
				this._officialPosition = assignOpData.CurrentOfficialPosition;
				this._opCurrentNpc = assignOpData.CurrentHeroInOP;
				this._governedByOP = (from op in assignOpData.CourtOfficialPositionDict.Values
				where op.ID == assignOpData.CurrentOfficialPosition.GetAttachedTo(data.Kingdom).ID
				select op).First<OfficialPosition>();
				this._opLevelSelector = new SelectorVM<SelectorItemVM>(0, null);
				this._opLevelSelector.AddItem(new SelectorItemVM(new TextObject(this._data.AvailableOfficialPositionLevelDict.First<KeyValuePair<string, int>>().Key, null)));
				this._opLevelSelector.SelectedIndex = 0;
				base.OpNameText = assignOpData.CurrentOfficialPosition.Name.ToString();
				base.SoldierBonusInt = assignOpData.CurrentOfficialPosition.PartySizeLimitBonus;
				base.CompanionBonusInt = assignOpData.CurrentOfficialPosition.CompanionNumberBonus;
				base.ArmyBonusInt = assignOpData.CurrentOfficialPosition.ArmyNumberBonus;
				Hero currentHeroInOP = assignOpData.CurrentHeroInOP;
				base.CurrentUnit = new CustomOfficialPositionHeroUnitVM((currentHeroInOP != null) ? currentHeroInOP.CharacterObject : null, true, null);
				base.AssignToUnit = new CustomOfficialPositionHeroUnitVM(null, true, new Action(this.ExecuteAssignOPToNpc));
				this._governedBySelector = new SelectorVM<SelectorItemVM>(0, new Action<SelectorVM<SelectorItemVM>>(base.OnGovernedBySelectorChange));
				this._governedBySelector.AddItem(new SelectorItemVM((from kvp in this._data.CourtOfficialPositionDict
				where kvp.Value.ID == assignOpData.CurrentOfficialPosition.GetAttachedTo(data.Kingdom).ID
				select kvp).First<KeyValuePair<string, OfficialPosition>>().Key));
				this._governedBySelector.SelectedIndex = 0;
				foreach (KeyValuePair<string, OfficialPosition> keyValuePair in this._data.CourtOfficialPositionDict)
				{
					bool flag2 = keyValuePair.Value != this._governedByOP && keyValuePair.Value != assignOpData.CurrentOfficialPosition;
					if (flag2)
					{
						this._governedBySelector.AddItem(new SelectorItemVM(keyValuePair.Key));
					}
				}
			}
			base.ButtonOkLabel = this._data.AffirmativeText;
			base.ButtonCancelLabel = this._data.NegativeText;
			base.IsButtonOkShown = this._data.IsAffirmativeOptionShown;
			base.IsButtonCancelShown = this._data.IsNegativeOptionShown;
			this.UpdateOPCost();
			this.UpdateCreateOfficialPositionButton();
		}

		// Token: 0x04000339 RID: 825
		protected Hero _opCurrentNpc;

		// Token: 0x0400033A RID: 826
		private Func<Hero, Hero, int, Tuple<bool, string>> _assignOfficialPositionConditon;

		// Token: 0x0400033B RID: 827
		private Action<OfficialPosition, Hero, Hero, int> _assignAffirmativeAction;
	}
}
