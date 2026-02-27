using System;
using System.ComponentModel;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryPopUp
{
	// Token: 0x02000130 RID: 304
	public class CreateOfficialPositionPopUpVM : OfficialPositionPopUpVM
	{
		// Token: 0x06000745 RID: 1861 RVA: 0x00052068 File Offset: 0x00050268
		public CreateOfficialPositionPopUpVM(Action closeQuery) : base(closeQuery)
		{
			base.OnOfficialPositionPropertyChanged += this.OnParentPropertyChanged;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00052088 File Offset: 0x00050288
		protected override void OnParentPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			bool flag = e.PropertyName == "SoldierBonusInt";
			if (flag)
			{
				Console.WriteLine("Parent's SoldierBonusInt property has changed.");
				this.UpdateOPCost();
				this.UpdateCreateOfficialPositionButton();
			}
			else
			{
				bool flag2 = e.PropertyName == "CompanionBonusInt";
				if (flag2)
				{
					Console.WriteLine("Parent's CompanionBonusInt property has changed.");
					this.UpdateOPCost();
					this.UpdateCreateOfficialPositionButton();
				}
				else
				{
					bool flag3 = e.PropertyName == "ArmyBonusInt";
					if (flag3)
					{
						Console.WriteLine("Parent's ArmyBonusInt property has changed.");
						this.UpdateOPCost();
						this.UpdateCreateOfficialPositionButton();
					}
					else
					{
						bool flag4 = e.PropertyName == "OpNameText";
						if (flag4)
						{
							Console.WriteLine("Parent's OpNameText property has changed.");
							this.UpdateCreateOfficialPositionButton();
						}
						else
						{
							bool flag5 = e.PropertyName == "_opLevel";
							if (flag5)
							{
								Console.WriteLine("Parent's _opLevel property has changed.");
								this.UpdateOPCost();
								this.UpdateCreateOfficialPositionButton();
							}
							else
							{
								bool flag6 = e.PropertyName == "_governedByOP";
								if (flag6)
								{
									Console.WriteLine("Parent's _governedByOP property has changed.");
									this.UpdateCreateOfficialPositionButton();
								}
								else
								{
									bool flag7 = e.PropertyName == "_opToAssignTo";
									if (flag7)
									{
										Console.WriteLine("Parent's _opToAssignTo property has changed.");
										this.UpdateCreateOfficialPositionButton();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000521E8 File Offset: 0x000503E8
		private void UpdateCreateOfficialPositionButton()
		{
			Tuple<bool, string> tuple = (this._newOfficialPositionConditon != null) ? this._newOfficialPositionConditon(this._opLevel, this._opNameText, this._opToAssignTo, this._governedByOP, this._inputSoldierBonusText, this._inputCompanionBonus, this._inputArmyBonus, this.OPInfluenceCost) : null;
			base.IsButtonOkEnabled = (tuple == null || tuple.Item1);
			base.DoneButtonDisabledReasonHint.HintText = (string.IsNullOrEmpty((tuple != null) ? tuple.Item2 : null) ? TextObject.Empty : new TextObject("{=!}" + tuple.Item2, null));
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0005228C File Offset: 0x0005048C
		protected override void UpdateOPCost()
		{
			this.OPInfluenceCost = (this._opLevel * 100 + base.SoldierBonusInt * 10 + base.CompanionBonusInt * 30 + base.ArmyBonusInt * 60) / (this._data.IsPropose ? 2 : 1);
			base.InfluenceCostColor = (((float)this.OPInfluenceCost > Clan.PlayerClan.Influence) ? new Color(1f, 0f, 0f, 1f) : Color.White);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00052314 File Offset: 0x00050514
		public override void ExecuteAffirmativeAction()
		{
			bool flag = this._createAffirmativeAction != null;
			if (flag)
			{
				this._createAffirmativeAction(this._opToAssignTo, this._opLevel, this._opNameText, this._governedByOP, this._inputSoldierBonusText, this._inputCompanionBonus, this._inputArmyBonus, this.OPInfluenceCost);
			}
			base.ExecuteAffirmativeAction();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00052374 File Offset: 0x00050574
		public override bool IsCreateOP
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00052388 File Offset: 0x00050588
		[DataSourceProperty]
		public override int SoldierBonusIntMax
		{
			get
			{
				return TKCampaign.Current.Military.Level2SoldierBonusDict[(uint)this._opLevel];
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x000523B4 File Offset: 0x000505B4
		[DataSourceProperty]
		public override int CompanionBonusIntMax
		{
			get
			{
				return TKCampaign.Current.Military.Level2CompanionBonusDict[(uint)this._opLevel];
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x000523E0 File Offset: 0x000505E0
		[DataSourceProperty]
		public override int ArmyBonusIntMax
		{
			get
			{
				return TKCampaign.Current.Military.Level2ArmyBonusDict[(uint)this._opLevel];
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0005240C File Offset: 0x0005060C
		public override void SetData(OfficialPositionInquiryData data)
		{
			this._data = data;
			this._newOfficialPositionConditon = (data as CreateOfficialPositionInquiryData).CreateOfficialPositionConditon;
			this._createAffirmativeAction = (data as CreateOfficialPositionInquiryData).CreateAffirmativeAction;
			base.TitleText = this._data.TitleText;
			this._opLevelSelector = new SelectorVM<SelectorItemVM>(0, new Action<SelectorVM<SelectorItemVM>>(base.OnOPLevelSelectorChange));
			foreach (string text in data.AvailableOfficialPositionLevelDict.Keys)
			{
				this._opLevelSelector.AddItem(new SelectorItemVM(text));
			}
			this._opLevelSelector.SelectedIndex = 0;
			base.AssignToUnit = new CustomOfficialPositionHeroUnitVM(null, true, new Action(this.ExecuteAssignOPToNpc));
			this._governedBySelector = new SelectorVM<SelectorItemVM>(0, new Action<SelectorVM<SelectorItemVM>>(base.OnGovernedBySelectorChange));
			foreach (string text2 in data.CourtOfficialPositionDict.Keys)
			{
				this._governedBySelector.AddItem(new SelectorItemVM(text2));
			}
			this._governedBySelector.SelectedIndex = 0;
			base.ButtonOkLabel = this._data.AffirmativeText;
			base.ButtonCancelLabel = this._data.NegativeText;
			base.IsButtonOkShown = this._data.IsAffirmativeOptionShown;
			base.IsButtonCancelShown = this._data.IsNegativeOptionShown;
			this.UpdateOPCost();
			this.UpdateCreateOfficialPositionButton();
		}

		// Token: 0x0400033C RID: 828
		private Func<int, string, Hero, OfficialPosition, int, int, int, int, Tuple<bool, string>> _newOfficialPositionConditon;

		// Token: 0x0400033D RID: 829
		private Action<Hero, int, string, OfficialPosition, int, int, int, int> _createAffirmativeAction;
	}
}
