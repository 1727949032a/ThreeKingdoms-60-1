using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x02000273 RID: 627
	public class ExtendedClanRoleMemberItemVM : ViewModel
	{
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x000BF808 File Offset: 0x000BDA08
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x000BF810 File Offset: 0x000BDA10
		public ExtendedPartyRole Role { get; private set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x000BF819 File Offset: 0x000BDA19
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x000BF821 File Offset: 0x000BDA21
		public SkillObject RelevantSkill { get; private set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x000BF82A File Offset: 0x000BDA2A
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x000BF832 File Offset: 0x000BDA32
		public int RelevantSkillValue { get; private set; }

		// Token: 0x0600146A RID: 5226 RVA: 0x000BF83C File Offset: 0x000BDA3C
		public ExtendedClanRoleMemberItemVM(MobileParty party, ExtendedPartyRole role, ClanPartyMemberItemVM member, Action onRoleAssigned)
		{
			this.Role = role;
			this.Member = member;
			this._party = party;
			this._onRoleAssigned = onRoleAssigned;
			this.RelevantSkill = ExtendedClanRoleMemberItemVM.GetRelevantSkillForRole(role);
			ClanPartyMemberItemVM member2 = this.Member;
			bool flag = member2 == null;
			int? num;
			if (flag)
			{
				num = null;
			}
			else
			{
				Hero heroObject = member2.HeroObject;
				num = ((heroObject != null) ? new int?(heroObject.GetSkillValue(this.RelevantSkill)) : null);
			}
			this.RelevantSkillValue = num.GetValueOrDefault(-1);
			this._skillEffects = from x in SkillEffect.All
			where x.PrimaryRole != 12 || x.SecondaryRole != 12
			select x;
			this._perks = from x in PerkObject.All
			where this.Member.HeroObject.GetPerkValue(x)
			select x;
			this.IsRemoveAssigneeOption = (this.Member == null);
			this.Hint = new HintViewModel(this.IsRemoveAssigneeOption ? new TextObject("{=bfWlTVjs}Remove assignee", null) : this.GetRoleHint(this.Role), null);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x000BF95A File Offset: 0x000BDB5A
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x000BF964 File Offset: 0x000BDB64
		public override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000BF970 File Offset: 0x000BDB70
		public void ExecuteAssignHeroToRole()
		{
			bool flag = this.Member == null;
			if (flag)
			{
				ExtendedPartyRole role = this.Role;
				ExtendedPartyRole extendedPartyRole = role;
				if (extendedPartyRole == ExtendedPartyRole.CaptainOfBodyguard)
				{
					Campaign.Current.BodyguardComponent().UpdateCaptainOfBodyguard(this._party, null);
				}
			}
			else
			{
				this.OnSetMemberAsRole(this.Role);
			}
			Action onRoleAssigned = this._onRoleAssigned;
			bool flag2 = onRoleAssigned == null;
			if (!flag2)
			{
				onRoleAssigned();
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x000BF9E4 File Offset: 0x000BDBE4
		private void OnSetMemberAsRole(ExtendedPartyRole role)
		{
			bool flag = role > ExtendedPartyRole.None;
			if (flag)
			{
				bool flag2 = this._party.GetExtendedHeroPerkRole(this.Member.HeroObject) != role;
				if (flag2)
				{
					this._party.RemoveHeroPerkRole(this.Member.HeroObject);
					this._party.RemoveExtendedHeroPerkRole(this.Member.HeroObject);
					bool flag3 = role == ExtendedPartyRole.CaptainOfBodyguard;
					if (flag3)
					{
						Campaign.Current.BodyguardComponent().UpdateCaptainOfBodyguard(this._party, this.Member.HeroObject);
						Game game = Game.Current;
						bool flag4 = game != null;
						if (flag4)
						{
						}
					}
				}
			}
			else
			{
				bool flag5 = role == ExtendedPartyRole.None;
				if (flag5)
				{
					this._party.RemoveHeroPerkRole(this.Member.HeroObject);
					this._party.RemoveExtendedHeroPerkRole(this.Member.HeroObject);
				}
			}
			Action onRoleAssigned = this._onRoleAssigned;
			bool flag6 = onRoleAssigned == null;
			if (!flag6)
			{
				onRoleAssigned();
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000BFAE8 File Offset: 0x000BDCE8
		private TextObject GetRoleHint(ExtendedPartyRole role)
		{
			bool flag = this.RelevantSkillValue <= 0;
			string text;
			if (flag)
			{
				GameTexts.SetVariable("LEFT", this.RelevantSkill.Name.ToString());
				GameTexts.SetVariable("RIGHT", this.RelevantSkillValue.ToString());
				GameTexts.SetVariable("STR2", GameTexts.FindText("str_LEFT_colon_RIGHT", null).ToString());
				GameTexts.SetVariable("STR1", this.Member.Name.ToString());
				text = GameTexts.FindText("str_string_newline_string", null).ToString();
			}
			else
			{
				bool flag2 = !ExtendedClanRoleMemberItemVM.DoesHeroHaveEnoughSkillForRole(this.Member.HeroObject, role, this._party);
				if (flag2)
				{
					GameTexts.SetVariable("SKILL_NAME", this.RelevantSkill.Name.ToString());
					GameTexts.SetVariable("MIN_SKILL_AMOUNT", 0);
					text = GameTexts.FindText("str_character_role_disabled_tooltip", null).ToString();
				}
				else
				{
					bool flag3 = !role.Equals(ExtendedPartyRole.None);
					if (flag3)
					{
						GameTexts.SetVariable("LEFT", this.RelevantSkill.Name.ToString());
						GameTexts.SetVariable("RIGHT", this.RelevantSkillValue.ToString());
						GameTexts.SetVariable("STR2", GameTexts.FindText("str_LEFT_colon_RIGHT", null).ToString());
						GameTexts.SetVariable("STR1", this.Member.Name.ToString());
						text = GameTexts.FindText("str_string_newline_string", null).ToString();
						int num = 0;
						TextObject textObject = GameTexts.FindText("str_LEFT_colon_RIGHT", null).CopyTextObject();
						textObject.SetTextVariable("LEFT", new TextObject("{=Avy8Gua1}Perks", null));
						textObject.SetTextVariable("RIGHT", new TextObject("{=Gp2vmZGZ}{PERKS}", null));
						GameTexts.SetVariable("newline", "\n \n");
						bool flag4 = num > 0;
						if (flag4)
						{
							GameTexts.SetVariable("STR1", text);
							GameTexts.SetVariable("STR2", textObject.ToString());
							text = GameTexts.FindText("str_string_newline_string", null).ToString();
						}
						GameTexts.SetVariable("LEFT", new TextObject("{=DKJIp6xG}Effects", null).ToString());
						string text2 = GameTexts.FindText("str_LEFT_colon", null).ToString();
						GameTexts.SetVariable("STR1", text);
						GameTexts.SetVariable("STR2", text2);
						text = GameTexts.FindText("str_string_newline_string", null).ToString();
						GameTexts.SetVariable("newline", "\n");
					}
					text = null;
				}
			}
			bool flag5 = !string.IsNullOrEmpty(text);
			TextObject result;
			if (flag5)
			{
				result = new TextObject("{=!}" + text, null);
			}
			else
			{
				result = TextObject.Empty;
			}
			return result;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x000BFDB8 File Offset: 0x000BDFB8
		public string GetEffectsList(SkillEffect.PerkRole role)
		{
			string text = "";
			IEnumerable<SkillEffect> enumerable = from x in this._skillEffects
			where x.PrimaryRole == role || x.SecondaryRole == role
			select x;
			int num = 0;
			bool flag = this.RelevantSkillValue > 0;
			if (flag)
			{
				foreach (SkillEffect skillEffect in enumerable)
				{
					bool flag2 = num == 0;
					if (flag2)
					{
						text = SkillHelper.GetEffectDescriptionForSkillLevel(skillEffect, this.RelevantSkillValue);
					}
					else
					{
						GameTexts.SetVariable("STR1", text);
						GameTexts.SetVariable("STR2", SkillHelper.GetEffectDescriptionForSkillLevel(skillEffect, this.RelevantSkillValue));
						text = GameTexts.FindText("str_string_newline_string", null).ToString();
					}
					num++;
				}
			}
			return text;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000BFEA4 File Offset: 0x000BE0A4
		private static SkillObject GetRelevantSkillForRole(ExtendedPartyRole role)
		{
			bool flag = role == ExtendedPartyRole.CaptainOfBodyguard;
			SkillObject result;
			if (flag)
			{
				result = DefaultSkills.Leadership;
			}
			else
			{
				Debug.FailedAssert(string.Format("Undefined clan role relevant skill {0}", role), "ExtendedClanRoleMemberItemVM.cs", "GetRelevantSkillForRole", 248);
				result = null;
			}
			return result;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000BFEF0 File Offset: 0x000BE0F0
		public static bool IsHeroAssignableForRole(Hero hero, ExtendedPartyRole role, MobileParty party)
		{
			return ExtendedClanRoleMemberItemVM.DoesHeroHaveEnoughSkillForRole(hero, role, party) && hero.CanBeGovernorOrHavePartyRole();
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000BFF18 File Offset: 0x000BE118
		private static bool DoesHeroHaveEnoughSkillForRole(Hero hero, ExtendedPartyRole role, MobileParty party)
		{
			bool flag = Campaign.Current.BodyguardComponent().IsCaptainOfBodyguard(hero, party);
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = role == ExtendedPartyRole.CaptainOfBodyguard && Campaign.Current.BodyguardComponent().IsHeroAssignableForCaptainOfBodyguardInParty(hero, party);
				result = flag2;
			}
			return result;
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x000BFF68 File Offset: 0x000BE168
		// (set) Token: 0x06001475 RID: 5237 RVA: 0x000BFF80 File Offset: 0x000BE180
		[DataSourceProperty]
		public ClanPartyMemberItemVM Member
		{
			get
			{
				return this._member;
			}
			set
			{
				bool flag = value != this._member;
				if (flag)
				{
					this._member = value;
					base.OnPropertyChangedWithValue<ClanPartyMemberItemVM>(value, "Member");
				}
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x000BFFB4 File Offset: 0x000BE1B4
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x000BFFCC File Offset: 0x000BE1CC
		[DataSourceProperty]
		public HintViewModel Hint
		{
			get
			{
				return this._hint;
			}
			set
			{
				bool flag = value != this._hint;
				if (flag)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x000C0000 File Offset: 0x000BE200
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x000C0018 File Offset: 0x000BE218
		[DataSourceProperty]
		public bool IsRemoveAssigneeOption
		{
			get
			{
				return this._isRemoveAssigneeOption;
			}
			set
			{
				bool flag = value != this._isRemoveAssigneeOption;
				if (flag)
				{
					this._isRemoveAssigneeOption = value;
					base.OnPropertyChangedWithValue(value, "IsRemoveAssigneeOption");
				}
			}
		}

		// Token: 0x04000988 RID: 2440
		private Action _onRoleAssigned;

		// Token: 0x04000989 RID: 2441
		private MobileParty _party;

		// Token: 0x0400098A RID: 2442
		private readonly IEnumerable<SkillEffect> _skillEffects;

		// Token: 0x0400098B RID: 2443
		private readonly IEnumerable<PerkObject> _perks;

		// Token: 0x0400098C RID: 2444
		private ClanPartyMemberItemVM _member;

		// Token: 0x0400098D RID: 2445
		private HintViewModel _hint;

		// Token: 0x0400098E RID: 2446
		private bool _isRemoveAssigneeOption;
	}
}
