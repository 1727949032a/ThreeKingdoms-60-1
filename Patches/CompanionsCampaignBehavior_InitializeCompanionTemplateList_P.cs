using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001E RID: 30
	[HarmonyPatch(typeof(CompanionsCampaignBehavior))]
	public class CompanionsCampaignBehavior_InitializeCompanionTemplateList_Patch
	{
		// Token: 0x06000095 RID: 149 RVA: 0x0000DC58 File Offset: 0x0000BE58
		[HarmonyPrefix]
		[HarmonyPatch("InitializeCompanionTemplateList")]
		public static void Prefix()
		{
			using (List<CultureObject>.Enumerator enumerator = MBObjectManager.Instance.GetObjectTypeList<CultureObject>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CultureObject cultureObject = enumerator.Current;
					List<CharacterObject> list = new List<CharacterObject>();
					foreach (CharacterObject characterObject in cultureObject.NotableAndWandererTemplates)
					{
						bool flag = characterObject.Occupation == 16;
						if (flag)
						{
							bool flag2 = !CompanionsCampaignBehavior_InitializeCompanionTemplateList_Patch.AllCultures.Contains(characterObject.Culture.StringId);
							if (flag2)
							{
								list.Add(characterObject);
							}
						}
					}
					list.ForEach(delegate(CharacterObject x)
					{
						cultureObject.NotableAndWandererTemplates.Remove(x);
					});
				}
			}
		}

		// Token: 0x04000091 RID: 145
		private static HashSet<string> AllCultures = new HashSet<string>
		{
			"yongliang",
			"yanzhou",
			"yizhou",
			"yangzhou",
			"jizhou",
			"youzhou",
			"yuzhou",
			"jingzhou",
			"qingzhou",
			"xuzhou",
			"bingzhou",
			"sili",
			"jiaozhou"
		};
	}
}
