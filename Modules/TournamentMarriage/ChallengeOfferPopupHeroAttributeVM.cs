using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x02000049 RID: 73
	internal class ChallengeOfferPopupHeroAttributeVM : ViewModel
	{
		// Token: 0x06000111 RID: 273 RVA: 0x000128E2 File Offset: 0x00010AE2
		public ChallengeOfferPopupHeroAttributeVM(Hero hero, CharacterAttribute attribute)
		{
			this._hero = hero;
			this._attribute = attribute;
			this.FillSkillsList();
			this.RefreshValues();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00012908 File Offset: 0x00010B08
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00012920 File Offset: 0x00010B20
		[DataSourceProperty]
		public string AttributeText
		{
			get
			{
				return this._attributeText;
			}
			set
			{
				bool flag = value != this._attributeText;
				if (flag)
				{
					this._attributeText = value;
					base.OnPropertyChangedWithValue<string>(value, "AttributeText");
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00012954 File Offset: 0x00010B54
		// (set) Token: 0x06000115 RID: 277 RVA: 0x0001296C File Offset: 0x00010B6C
		[DataSourceProperty]
		public MBBindingList<EncyclopediaSkillVM> AttributeSkills
		{
			get
			{
				return this._attributeSkills;
			}
			set
			{
				bool flag = value != this._attributeSkills;
				if (flag)
				{
					this._attributeSkills = value;
					base.OnPropertyChangedWithValue<MBBindingList<EncyclopediaSkillVM>>(value, "AttributeSkills");
				}
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000129A0 File Offset: 0x00010BA0
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject textObject = GameTexts.FindText("str_STR1_space_STR2", null);
			textObject.SetTextVariable("STR1", this._attribute.Name);
			TextObject textObject2 = GameTexts.FindText("str_STR_in_parentheses", null);
			textObject2.SetTextVariable("STR", this._hero.GetAttributeValue(this._attribute));
			textObject.SetTextVariable("STR2", textObject2);
			this._attributeText = textObject.ToString();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00012A1C File Offset: 0x00010C1C
		private void FillSkillsList()
		{
			this._attributeSkills = new MBBindingList<EncyclopediaSkillVM>();
			foreach (SkillObject skillObject in this._attribute.Skills)
			{
				this._attributeSkills.Add(new EncyclopediaSkillVM(skillObject, this._hero.GetSkillValue(skillObject)));
			}
		}

		// Token: 0x040000B0 RID: 176
		private readonly CharacterAttribute _attribute;

		// Token: 0x040000B1 RID: 177
		private readonly Hero _hero;

		// Token: 0x040000B2 RID: 178
		private MBBindingList<EncyclopediaSkillVM> _attributeSkills;

		// Token: 0x040000B3 RID: 179
		private string _attributeText;
	}
}
