using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001F RID: 31
	[HarmonyPatch(typeof(DefaultEncyclopediaHeroPage))]
	public class DefaultEncyclopediaHeroPage_InitializeFilterItems_Patch
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000DE1C File Offset: 0x0000C01C
		[HarmonyPostfix]
		[HarmonyPatch("InitializeFilterItems")]
		public static void Postfix(ref IEnumerable<EncyclopediaFilterGroup> __result)
		{
			HashSet<string> hashSet = new HashSet<string>
			{
				"雍凉",
				"兖州",
				"益州",
				"扬州",
				"冀州",
				"幽州",
				"豫州",
				"荆州",
				"交州",
				"司隶",
				"徐州",
				"并州",
				"青州",
				"黄巾乱军",
				"乌桓鲜卑部落",
				"蛮族",
				"山越",
				"羌族",
				"河西马贼",
				"刑徒",
				"水贼"
			};
			foreach (EncyclopediaFilterGroup encyclopediaFilterGroup in __result)
			{
				List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
				bool flag = encyclopediaFilterGroup.Name.ToString() == GameTexts.FindText("str_culture", null).ToString();
				if (flag)
				{
					foreach (EncyclopediaFilterItem encyclopediaFilterItem in encyclopediaFilterGroup.Filters)
					{
						bool flag2 = !hashSet.Contains(encyclopediaFilterItem.Name.ToString());
						if (flag2)
						{
							list.Add(encyclopediaFilterItem);
						}
					}
					foreach (EncyclopediaFilterItem item in list)
					{
						encyclopediaFilterGroup.Filters.Remove(item);
					}
				}
			}
		}
	}
}
