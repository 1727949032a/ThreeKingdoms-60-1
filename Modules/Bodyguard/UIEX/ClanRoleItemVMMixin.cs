using System;
using System.Linq;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.UIEX
{
	// Token: 0x02000263 RID: 611
	[ViewModelMixin("Refresh")]
	internal sealed class ClanRoleItemVMMixin : BaseViewModelMixin<ClanRoleItemVM>
	{
		// Token: 0x060013BE RID: 5054 RVA: 0x000BACB3 File Offset: 0x000B8EB3
		public ClanRoleItemVMMixin(ClanRoleItemVM vm) : base(vm)
		{
			this._vm = vm;
			this._vm.Refresh();
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000BACD4 File Offset: 0x000B8ED4
		public override void OnRefresh()
		{
			ClanRoleMemberItemVM effectiveOwner = this._vm.EffectiveOwner;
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
			Hero hero2 = hero;
			this.IsTalkButtonVisible = (hero2 != null && !this._vm.IsNotAssigned && hero2 != Hero.MainHero);
			this.IsTalkButtonEnabled = (this.IsTalkButtonVisible && !hero2.IsWounded);
			bool flag = this.IsTalkButtonVisible && !this.IsTalkButtonEnabled;
			if (flag)
			{
				this.TalkNotEnabledHint = new HintViewModel(new TextObject(string.Format("副将{0}正在养伤，暂时无法商谈军务。", hero2.Name), null), null);
			}
			else
			{
				this.TalkNotEnabledHint = new HintViewModel();
			}
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000BAD94 File Offset: 0x000B8F94
		[DataSourceMethod]
		public void ExecuteTalk()
		{
			ClanRoleMemberItemVM effectiveOwner = this._vm.EffectiveOwner;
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
				ClanRoleMemberItemVM effectiveOwner2 = this._vm.EffectiveOwner;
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
				bool flag2 = Settlement.CurrentSettlement == null;
				if (flag2)
				{
					CampaignMission.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, false, false, false, false, false, false), new ConversationCharacterData(characterObject2, PartyBase.MainParty, false, false, false, false, false, false), "", "");
				}
				else
				{
					LocationComplex.Current.FindAll((string b) => true).ToList<Location>().ForEach(delegate(Location location)
					{
						bool flag3 = location != null;
						if (flag3)
						{
							foreach (LocationCharacter locationCharacter in location.GetCharacterList())
							{
								TKLog.Instance.Information(string.Format("定居点角色：{0} {1}", locationCharacter.Character.Name, location.Name));
							}
						}
					});
					PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationOfCharacter(LocationComplex.Current.GetFirstLocationCharacterOfCharacter(characterObject2)), null, characterObject2, null);
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000BAEC0 File Offset: 0x000B90C0
		// (set) Token: 0x060013C2 RID: 5058 RVA: 0x000BAED8 File Offset: 0x000B90D8
		[DataSourceProperty]
		public bool IsTalkButtonVisible
		{
			get
			{
				return this._isTalkButtonVisible;
			}
			set
			{
				bool flag = value != this._isTalkButtonVisible;
				if (flag)
				{
					this._isTalkButtonVisible = value;
					base.OnPropertyChangedWithValue(value, "IsTalkButtonVisible");
				}
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x000BAF14 File Offset: 0x000B9114
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x000BAF2C File Offset: 0x000B912C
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x000BAF68 File Offset: 0x000B9168
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x000BAF80 File Offset: 0x000B9180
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
					base.OnPropertyChangedWithValue(value, "TalkNotEnabledHint");
				}
			}
		}

		// Token: 0x04000956 RID: 2390
		private readonly ClanRoleItemVM _vm;

		// Token: 0x04000957 RID: 2391
		private bool _isTalkButtonVisible;

		// Token: 0x04000958 RID: 2392
		private bool _isTalkButtonEnabled;

		// Token: 0x04000959 RID: 2393
		private HintViewModel _talkNotEnabledHint;
	}
}
