using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryPopUp
{
	// Token: 0x0200012E RID: 302
	public class AbolishOfficialPositionPopUpVM : OfficialPositionPopUpVM
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x000513B2 File Offset: 0x0004F5B2
		public AbolishOfficialPositionPopUpVM(Action closeQuery) : base(closeQuery)
		{
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000513C4 File Offset: 0x0004F5C4
		private void UpdateAbolishOfficialPositionButton()
		{
			Tuple<bool, string> tuple = (this._abolishOfficialPositionConditon != null) ? this._abolishOfficialPositionConditon(this.OPInfluenceCost) : null;
			base.IsButtonOkEnabled = (tuple == null || tuple.Item1);
			base.DoneButtonDisabledReasonHint.HintText = (string.IsNullOrEmpty((tuple != null) ? tuple.Item2 : null) ? TextObject.Empty : new TextObject("{=!}" + tuple.Item2, null));
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00051440 File Offset: 0x0004F640
		protected override void UpdateOPCost()
		{
			int num = (this._opToAssignTo != null) ? 70 : 40;
			this.OPInfluenceCost = (int)(this._officialPosition.Level * (uint)num);
			base.InfluenceCostColor = (((float)this.OPInfluenceCost > Clan.PlayerClan.Influence) ? new Color(1f, 0f, 0f, 1f) : Color.White);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000514AC File Offset: 0x0004F6AC
		public override void ExecuteAffirmativeAction()
		{
			bool flag = this._abolishAffirmativeAction != null;
			if (flag)
			{
				this._abolishAffirmativeAction(this._officialPosition, this._opToAssignTo, this._governedByOP, this._governedByOPNpc, this.OPInfluenceCost);
			}
			base.ExecuteAffirmativeAction();
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x000514FC File Offset: 0x0004F6FC
		[DataSourceProperty]
		public override int SoldierBonusIntMax
		{
			get
			{
				return this._officialPosition.PartySizeLimitBonus;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0005151C File Offset: 0x0004F71C
		[DataSourceProperty]
		public override int CompanionBonusIntMax
		{
			get
			{
				return this._officialPosition.CompanionNumberBonus;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0005153C File Offset: 0x0004F73C
		[DataSourceProperty]
		public override int ArmyBonusIntMax
		{
			get
			{
				return this._officialPosition.ArmyNumberBonus;
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0005155C File Offset: 0x0004F75C
		public override void SetData(OfficialPositionInquiryData data)
		{
			AbolishOfficialPositionInquiryData abolishOfficialPositionInquiryData = data as AbolishOfficialPositionInquiryData;
			this._data = data;
			this._abolishOfficialPositionConditon = abolishOfficialPositionInquiryData.AbolishOfficialPositionConditon;
			this._abolishAffirmativeAction = abolishOfficialPositionInquiryData.AbolishAffirmativeAction;
			base.TitleText = this._data.TitleText;
			this._officialPosition = abolishOfficialPositionInquiryData.CurrentOfficialPosition;
			this._opToAssignTo = abolishOfficialPositionInquiryData.CurrentHeroInOP;
			this._governedByOP = (from op in abolishOfficialPositionInquiryData.CourtOfficialPositionDict.Values
			where op.ID == this._officialPosition.GetAttachedTo(data.Kingdom).ID
			select op).First<OfficialPosition>();
			this._opLevelSelector = new SelectorVM<SelectorItemVM>(0, null);
			this._opLevelSelector.AddItem(new SelectorItemVM(new TextObject(this._data.AvailableOfficialPositionLevelDict.First<KeyValuePair<string, int>>().Key, null)));
			this._opLevelSelector.SelectedIndex = 0;
			base.OpNameText = this._officialPosition.Name.ToString();
			base.SoldierBonusInt = this._officialPosition.PartySizeLimitBonus;
			base.CompanionBonusInt = this._officialPosition.CompanionNumberBonus;
			base.ArmyBonusInt = this._officialPosition.ArmyNumberBonus;
			base.CurrentUnit = new CustomOfficialPositionHeroUnitVM((abolishOfficialPositionInquiryData.CurrentHeroInOP != null) ? abolishOfficialPositionInquiryData.CurrentHeroInOP.CharacterObject : null, true, new Action(this.ExecuteAssignOPToNpc));
			this._governedBySelector = new SelectorVM<SelectorItemVM>(0, new Action<SelectorVM<SelectorItemVM>>(base.OnGovernedBySelectorChange));
			this._governedBySelector.AddItem(new SelectorItemVM((from kvp in this._data.CourtOfficialPositionDict
			where kvp.Value.ID == this._officialPosition.GetAttachedTo(data.Kingdom).ID
			select kvp).First<KeyValuePair<string, OfficialPosition>>().Key));
			this._governedBySelector.SelectedIndex = 0;
			foreach (KeyValuePair<string, OfficialPosition> keyValuePair in this._data.CourtOfficialPositionDict)
			{
				bool flag = keyValuePair.Value != this._governedByOP && keyValuePair.Value != this._officialPosition;
				if (flag)
				{
					this._governedBySelector.AddItem(new SelectorItemVM(keyValuePair.Key));
				}
			}
			base.ButtonOkLabel = this._data.AffirmativeText;
			base.ButtonCancelLabel = this._data.NegativeText;
			base.IsButtonOkShown = this._data.IsAffirmativeOptionShown;
			base.IsButtonCancelShown = this._data.IsNegativeOptionShown;
			this.UpdateOPCost();
			this.UpdateAbolishOfficialPositionButton();
		}

		// Token: 0x04000336 RID: 822
		private Hero _governedByOPNpc = null;

		// Token: 0x04000337 RID: 823
		private Func<int, Tuple<bool, string>> _abolishOfficialPositionConditon;

		// Token: 0x04000338 RID: 824
		private Action<OfficialPosition, Hero, OfficialPosition, Hero, int> _abolishAffirmativeAction;
	}
}
