using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005F RID: 95
	public class TKCharacterStatsModel : DefaultCharacterStatsModel
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0001CA10 File Offset: 0x0001AC10
		public override int MaxCharacterTier
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0001CA24 File Offset: 0x0001AC24
		public override int GetTier(CharacterObject character)
		{
			bool isHero = character.IsHero;
			int result;
			if (isHero)
			{
				result = 0;
			}
			else
			{
				result = MathF.Min(MathF.Max(MathF.Ceiling(((float)character.Level - 5f) / 5f), 0), Campaign.Current.Models.CharacterStatsModel.MaxCharacterTier);
			}
			return result;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001CA7C File Offset: 0x0001AC7C
		public override ExplainedNumber MaxHitpoints(CharacterObject character, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(100f, includeDescriptions, null);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Trainer, character, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.UnwaveringDefense, character, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.ThickHides, character, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.WellBuilt, character, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Medicine.PreventiveMedicine, character, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Medicine.DoctorsOath, character, false, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Medicine.FortitudeTonic, character, false, ref result);
			bool flag = character.IsHero && character.HeroObject.PartyBelongedTo != null && character.HeroObject.PartyBelongedTo.LeaderHero != character.HeroObject && character.HeroObject.PartyBelongedTo.HasPerk(DefaultPerks.Medicine.FortitudeTonic, false);
			if (flag)
			{
				result.Add(DefaultPerks.Medicine.FortitudeTonic.PrimaryBonus, DefaultPerks.Medicine.FortitudeTonic.Name, null);
			}
			bool perkValue = character.GetPerkValue(DefaultPerks.Athletics.MightyBlow);
			if (perkValue)
			{
				int num = character.GetSkillValue(DefaultSkills.Athletics) - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus;
				result.Add((float)num, DefaultPerks.Athletics.MightyBlow.Name, null);
			}
			return result;
		}
	}
}
