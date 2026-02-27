using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x02000272 RID: 626
	public class ExtendedClanRoleItemVM : ViewModel
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x000BEF23 File Offset: 0x000BD123
		// (set) Token: 0x06001440 RID: 5184 RVA: 0x000BEF2B File Offset: 0x000BD12B
		public ExtendedPartyRole Role { get; private set; }

		// Token: 0x06001441 RID: 5185 RVA: 0x000BEF34 File Offset: 0x000BD134
		public ExtendedClanRoleItemVM(MobileParty party, ExtendedPartyRole role, MBBindingList<ClanPartyMemberItemVM> heroMembers, Action<ExtendedClanRoleItemVM> onRoleSelectionToggled, Action onRoleAssigned)
		{
			this.Role = role;
			this._comparer = new ExtendedClanRoleItemVM.ExtendedClanRoleMemberComparer();
			this._party = party;
			this._onRoleSelectionToggled = onRoleSelectionToggled;
			this._onRoleAssigned = onRoleAssigned;
			this._heroMembers = heroMembers;
			this.Members = new MBBindingList<ExtendedClanRoleMemberItemVM>();
			this.NotAssignedHint = new HintViewModel(new TextObject("{=S1iS3OYj}Party leader is default for unassigned roles", null), null);
			OfficialPosition heroActiveCourtOp = TKCampaign.Current.Military.GetHeroActiveCourtOp(party.LeaderHero);
			bool flag = heroActiveCourtOp != null && heroActiveCourtOp.IsHighLevelMilitaryOP();
			if (flag)
			{
				this.DisabledHint = new HintViewModel();
				this.IsEnabled = true;
			}
			else
			{
				this.DisabledHint = new HintViewModel(new TextObject("需要至少中郎将等阶的廷臣官职，才可以任命亲卫统领。", null), null);
				this.IsEnabled = false;
			}
			this.Refresh();
			this.RefreshValues();
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x000BF00C File Offset: 0x000BD20C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = "亲卫统领";
			this.NoEffectText = GameTexts.FindText("str_clan_role_no_effect", null).ToString();
			ExtendedClanRoleMemberItemVM effectiveOwner = this.EffectiveOwner;
			this.HasEffects = !string.IsNullOrEmpty(this.AssignedMemberEffects);
			this.Members.ApplyActionOnAllItems(delegate(ExtendedClanRoleMemberItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000BF08B File Offset: 0x000BD28B
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Members.ApplyActionOnAllItems(delegate(ExtendedClanRoleMemberItemVM x)
			{
				x.OnFinalize();
			});
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000BF0C0 File Offset: 0x000BD2C0
		public void Refresh()
		{
			this.Members.ApplyActionOnAllItems(delegate(ExtendedClanRoleMemberItemVM x)
			{
				x.OnFinalize();
			});
			this.Members.Clear();
			foreach (ClanPartyMemberItemVM clanPartyMemberItemVM in this._heroMembers)
			{
				bool flag = ExtendedClanRoleMemberItemVM.IsHeroAssignableForRole(clanPartyMemberItemVM.HeroObject, this.Role, this._party);
				if (flag)
				{
					this.Members.Add(new ExtendedClanRoleMemberItemVM(this._party, this.Role, clanPartyMemberItemVM, new Action(this.OnRoleAssigned)));
				}
			}
			this.Members.Add(new ExtendedClanRoleMemberItemVM(this._party, this.Role, null, new Action(this.OnRoleAssigned)));
			this.Members.Sort(this._comparer);
			Hero effectiveRoleOwner;
			Hero hero;
			this.GetMemberAssignedToRole(this._party, this.Role, out hero, out effectiveRoleOwner);
			this.EffectiveOwner = this.Members.FirstOrDefault(delegate(ExtendedClanRoleMemberItemVM x)
			{
				ClanPartyMemberItemVM member = x.Member;
				return ((member != null) ? member.HeroObject : null) == effectiveRoleOwner;
			});
			this.IsNotAssigned = (hero == null);
			this.IsTalkButtonVisible = (hero != null && !this.IsNotAssigned && hero != Hero.MainHero);
			this.IsTalkButtonEnabled = (this.IsTalkButtonVisible && !hero.IsWounded);
			bool flag2 = this.IsTalkButtonVisible && !this.IsTalkButtonEnabled;
			if (flag2)
			{
				this.TalkNotEnabledHint = new HintViewModel(new TextObject(string.Format("副将{0}正在养伤，暂时无法商谈军务。", hero.Name), null), null);
			}
			else
			{
				this.TalkNotEnabledHint = new HintViewModel();
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x000BF29C File Offset: 0x000BD49C
		public void ExecuteTalk()
		{
			ExtendedClanRoleMemberItemVM effectiveOwner = this.EffectiveOwner;
			Hero hero;
			if (effectiveOwner == null)
			{
				hero = null;
			}
			else
			{
				ClanPartyMemberItemVM member = effectiveOwner.Member;
				hero = ((member != null) ? member.HeroObject : null);
			}
			bool flag = hero != Hero.MainHero;
			if (flag)
			{
				ExtendedClanRoleMemberItemVM effectiveOwner2 = this.EffectiveOwner;
				CharacterObject characterObject;
				if (effectiveOwner2 == null)
				{
					characterObject = null;
				}
				else
				{
					ClanPartyMemberItemVM member2 = effectiveOwner2.Member;
					characterObject = ((member2 != null) ? member2.HeroObject.CharacterObject : null);
				}
				CharacterObject characterObject2 = characterObject;
				bool flag2 = Settlement.CurrentSettlement == null || LocationComplex.Current == null;
				if (flag2)
				{
					CampaignMission.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, false, false, false, false, false, false), new ConversationCharacterData(characterObject2, PartyBase.MainParty, false, false, false, false, false, false), "", "");
				}
				else
				{
					PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationOfCharacter(LocationComplex.Current.GetFirstLocationCharacterOfCharacter(characterObject2)), null, characterObject2, null);
				}
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000BF374 File Offset: 0x000BD574
		public void ExecuteToggleRoleSelection()
		{
			Action<ExtendedClanRoleItemVM> onRoleSelectionToggled = this._onRoleSelectionToggled;
			bool flag = onRoleSelectionToggled == null;
			if (!flag)
			{
				onRoleSelectionToggled(this);
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000BF39C File Offset: 0x000BD59C
		private void GetMemberAssignedToRole(MobileParty party, ExtendedPartyRole role, out Hero roleOwner, out Hero effectiveRoleOwner)
		{
			bool flag = role == ExtendedPartyRole.CaptainOfBodyguard;
			if (flag)
			{
				Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(party);
				bool flag2 = captainOfBodyguard != null;
				if (flag2)
				{
					effectiveRoleOwner = captainOfBodyguard;
					roleOwner = captainOfBodyguard;
					return;
				}
			}
			effectiveRoleOwner = party.LeaderHero;
			roleOwner = null;
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x000BF3E8 File Offset: 0x000BD5E8
		private void OnRoleAssigned()
		{
			MBInformationManager.HideInformations();
			Action onRoleAssigned = this._onRoleAssigned;
			bool flag = onRoleAssigned == null;
			if (!flag)
			{
				onRoleAssigned();
			}
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x000BF415 File Offset: 0x000BD615
		public void SetEnabled(bool enabled, TextObject disabledHint)
		{
			this.IsEnabled = enabled;
			this.DisabledHint.HintText = disabledHint;
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x000BF42C File Offset: 0x000BD62C
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x000BF444 File Offset: 0x000BD644
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				bool flag = value != this._isEnabled;
				if (flag)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x000BF478 File Offset: 0x000BD678
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x000BF490 File Offset: 0x000BD690
		[DataSourceProperty]
		public bool IsTalkButtonVisible
		{
			get
			{
				return this.isTalkButtonVisible;
			}
			set
			{
				bool flag = value != this.isTalkButtonVisible;
				if (flag)
				{
					this.isTalkButtonVisible = value;
					base.OnPropertyChangedWithValue(value, "IsTalkButtonVisible");
				}
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x000BF4C4 File Offset: 0x000BD6C4
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x000BF4DC File Offset: 0x000BD6DC
		[DataSourceProperty]
		public bool IsTalkButtonEnabled
		{
			get
			{
				return this._isTalkButtonEnabled;
			}
			set
			{
				bool flag = value != this._isTalkButtonEnabled;
				if (flag)
				{
					this._isTalkButtonEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsTalkButtonEnabled");
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x000BF510 File Offset: 0x000BD710
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x000BF528 File Offset: 0x000BD728
		[DataSourceProperty]
		public MBBindingList<ExtendedClanRoleMemberItemVM> Members
		{
			get
			{
				return this._members;
			}
			set
			{
				bool flag = value != this._members;
				if (flag)
				{
					this._members = value;
					base.OnPropertyChangedWithValue<MBBindingList<ExtendedClanRoleMemberItemVM>>(value, "Members");
				}
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x000BF55C File Offset: 0x000BD75C
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x000BF574 File Offset: 0x000BD774
		[DataSourceProperty]
		public ExtendedClanRoleMemberItemVM EffectiveOwner
		{
			get
			{
				return this._effectiveOwner;
			}
			set
			{
				bool flag = value != this._effectiveOwner;
				if (flag)
				{
					this._effectiveOwner = value;
					base.OnPropertyChangedWithValue<ExtendedClanRoleMemberItemVM>(value, "EffectiveOwner");
				}
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x000BF5A8 File Offset: 0x000BD7A8
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x000BF5C0 File Offset: 0x000BD7C0
		[DataSourceProperty]
		public HintViewModel NotAssignedHint
		{
			get
			{
				return this._notAssignedHint;
			}
			set
			{
				bool flag = value != this._notAssignedHint;
				if (flag)
				{
					this._notAssignedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "NotAssignedHint");
				}
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x000BF5F4 File Offset: 0x000BD7F4
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x000BF60C File Offset: 0x000BD80C
		[DataSourceProperty]
		public HintViewModel TalkNotEnabledHint
		{
			get
			{
				return this._talkNotEnabledHint;
			}
			set
			{
				bool flag = value != this._talkNotEnabledHint;
				if (flag)
				{
					this._talkNotEnabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "TalkNotEnabledHint");
				}
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x000BF640 File Offset: 0x000BD840
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x000BF658 File Offset: 0x000BD858
		[DataSourceProperty]
		public HintViewModel DisabledHint
		{
			get
			{
				return this._disabledHint;
			}
			set
			{
				bool flag = value != this._disabledHint;
				if (flag)
				{
					this._disabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DisabledHint");
				}
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x000BF68C File Offset: 0x000BD88C
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x000BF6A4 File Offset: 0x000BD8A4
		[DataSourceProperty]
		public bool IsNotAssigned
		{
			get
			{
				return this._isNotAssigned;
			}
			set
			{
				bool flag = value != this._isNotAssigned;
				if (flag)
				{
					this._isNotAssigned = value;
					base.OnPropertyChangedWithValue(value, "IsNotAssigned");
				}
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000BF6D8 File Offset: 0x000BD8D8
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x000BF6F0 File Offset: 0x000BD8F0
		[DataSourceProperty]
		public bool HasEffects
		{
			get
			{
				return this._hasEffects;
			}
			set
			{
				bool flag = value != this._hasEffects;
				if (flag)
				{
					this._hasEffects = value;
					base.OnPropertyChangedWithValue(value, "HasEffects");
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x000BF724 File Offset: 0x000BD924
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x000BF73C File Offset: 0x000BD93C
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				bool flag = value != this._name;
				if (flag)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x000BF770 File Offset: 0x000BD970
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x000BF788 File Offset: 0x000BD988
		[DataSourceProperty]
		public string AssignedMemberEffects
		{
			get
			{
				return this._assignedMemberEffects;
			}
			set
			{
				bool flag = value != this._assignedMemberEffects;
				if (flag)
				{
					this._assignedMemberEffects = value;
					base.OnPropertyChangedWithValue<string>(value, "AssignedMemberEffects");
				}
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000BF7BC File Offset: 0x000BD9BC
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x000BF7D4 File Offset: 0x000BD9D4
		[DataSourceProperty]
		public string NoEffectText
		{
			get
			{
				return this._noEffectText;
			}
			set
			{
				bool flag = value != this._noEffectText;
				if (flag)
				{
					this._noEffectText = value;
					base.OnPropertyChangedWithValue<string>(value, "NoEffectText");
				}
			}
		}

		// Token: 0x04000973 RID: 2419
		private Action<ExtendedClanRoleItemVM> _onRoleSelectionToggled;

		// Token: 0x04000974 RID: 2420
		private Action _onRoleAssigned;

		// Token: 0x04000975 RID: 2421
		private MBBindingList<ClanPartyMemberItemVM> _heroMembers;

		// Token: 0x04000976 RID: 2422
		private MobileParty _party;

		// Token: 0x04000977 RID: 2423
		private ExtendedClanRoleItemVM.ExtendedClanRoleMemberComparer _comparer;

		// Token: 0x04000978 RID: 2424
		private bool _isEnabled;

		// Token: 0x04000979 RID: 2425
		private bool isTalkButtonVisible;

		// Token: 0x0400097A RID: 2426
		private bool _isTalkButtonEnabled;

		// Token: 0x0400097B RID: 2427
		private MBBindingList<ExtendedClanRoleMemberItemVM> _members;

		// Token: 0x0400097C RID: 2428
		private ExtendedClanRoleMemberItemVM _effectiveOwner;

		// Token: 0x0400097D RID: 2429
		private HintViewModel _notAssignedHint;

		// Token: 0x0400097E RID: 2430
		private HintViewModel _talkNotEnabledHint;

		// Token: 0x0400097F RID: 2431
		private HintViewModel _disabledHint;

		// Token: 0x04000980 RID: 2432
		private bool _isNotAssigned;

		// Token: 0x04000981 RID: 2433
		private bool _hasEffects;

		// Token: 0x04000982 RID: 2434
		private string _name;

		// Token: 0x04000983 RID: 2435
		private string _assignedMemberEffects;

		// Token: 0x04000984 RID: 2436
		private string _noEffectText;

		// Token: 0x020003E2 RID: 994
		private class ExtendedClanRoleMemberComparer : IComparer<ExtendedClanRoleMemberItemVM>
		{
			// Token: 0x06001A98 RID: 6808 RVA: 0x000D4080 File Offset: 0x000D2280
			public int Compare(ExtendedClanRoleMemberItemVM x, ExtendedClanRoleMemberItemVM y)
			{
				int num = y.RelevantSkillValue.CompareTo(x.RelevantSkillValue);
				bool flag = num == 0;
				int result;
				if (flag)
				{
					result = x.Member.HeroObject.Name.ToString().CompareTo(y.Member.HeroObject.Name.ToString());
				}
				else
				{
					result = num;
				}
				return result;
			}
		}
	}
}
