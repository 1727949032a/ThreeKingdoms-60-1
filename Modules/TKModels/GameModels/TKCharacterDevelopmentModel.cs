using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Patches;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005E RID: 94
	public class TKCharacterDevelopmentModel : DefaultCharacterDevelopmentModel
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0001C75C File Offset: 0x0001A95C
		public override List<Tuple<SkillObject, int>> GetSkillsDerivedFromTraits(Hero hero = null, CharacterObject templateCharacter = null, bool isByNaturalGrowth = false)
		{
			bool flag = ((hero != null) ? hero.CharacterObject : null) == null;
			List<Tuple<SkillObject, int>> result;
			if (flag)
			{
				result = base.GetSkillsDerivedFromTraits(hero, templateCharacter, isByNaturalGrowth);
			}
			else
			{
				CharacterObject characterObject = hero.CharacterObject;
				bool flag2 = characterObject == null;
				if (flag2)
				{
					result = base.GetSkillsDerivedFromTraits(hero, templateCharacter, isByNaturalGrowth);
				}
				else
				{
					bool flag3 = !HeroNengLiLoader.IsHeroNengLiDefined(characterObject.StringId);
					if (flag3)
					{
						result = base.GetSkillsDerivedFromTraits(hero, templateCharacter, isByNaturalGrowth);
					}
					else
					{
						Dictionary<SkillObject, HeroNengLi> dictionary = new Dictionary<SkillObject, HeroNengLi>
						{
							{
								DefaultSkills.Steward,
								HeroNengLi.Steward
							},
							{
								DefaultSkills.Trade,
								HeroNengLi.Trade
							},
							{
								DefaultSkills.Crafting,
								HeroNengLi.Crafting
							},
							{
								DefaultSkills.Medicine,
								HeroNengLi.Medicine
							},
							{
								DefaultSkills.Roguery,
								HeroNengLi.Roguery
							},
							{
								DefaultSkills.Leadership,
								HeroNengLi.Leadership
							},
							{
								DefaultSkills.Tactics,
								HeroNengLi.Tactics
							},
							{
								DefaultSkills.Engineering,
								HeroNengLi.Engineering
							},
							{
								DefaultSkills.Scouting,
								HeroNengLi.Scouting
							},
							{
								DefaultSkills.Charm,
								HeroNengLi.Charm
							},
							{
								DefaultSkills.OneHanded,
								HeroNengLi.OneHanded
							},
							{
								DefaultSkills.TwoHanded,
								HeroNengLi.TwoHanded
							},
							{
								DefaultSkills.Polearm,
								HeroNengLi.Polearm
							},
							{
								DefaultSkills.Bow,
								HeroNengLi.Bow
							},
							{
								DefaultSkills.Crossbow,
								HeroNengLi.Crossbow
							},
							{
								DefaultSkills.Throwing,
								HeroNengLi.Throwing
							},
							{
								DefaultSkills.Athletics,
								HeroNengLi.Athletics
							},
							{
								DefaultSkills.Riding,
								HeroNengLi.Riding
							}
						};
						List<Tuple<SkillObject, int>> list = new List<Tuple<SkillObject, int>>();
						foreach (KeyValuePair<SkillObject, HeroNengLi> keyValuePair in dictionary)
						{
							int num = HeroNengLiLoader.GetHeroNengLiValue(characterObject.StringId, keyValuePair.Value);
							num = Math.Max(num, 0);
							list.Add(new Tuple<SkillObject, int>(keyValuePair.Key, num));
						}
						Campaign campaign = Campaign.Current;
						AgeModel ageModel;
						if (campaign == null)
						{
							ageModel = null;
						}
						else
						{
							GameModels models = campaign.Models;
							ageModel = ((models != null) ? models.AgeModel : null);
						}
						AgeModel ageModel2 = ageModel;
						bool flag4 = ageModel2 == null;
						if (flag4)
						{
							result = list;
						}
						else
						{
							for (int i = list.Count - 1; i >= 0; i--)
							{
								Tuple<SkillObject, int> tuple = list[i];
								SkillObject item = tuple.Item1;
								int item2 = tuple.Item2;
								float num2 = ageModel2.GetSkillScalingModifierForAge(hero, item, isByNaturalGrowth);
								num2 = Math.Max(num2, 0f);
								int num3 = MathF.Floor((float)item2 * num2);
								num3 = Math.Max(num3, 0);
								list[i] = new Tuple<SkillObject, int>(item, num3);
							}
							result = list;
						}
					}
				}
			}
			return result;
		}
	}
}
