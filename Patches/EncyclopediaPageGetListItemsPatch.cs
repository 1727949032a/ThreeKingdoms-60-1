using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000025 RID: 37
	[HarmonyPatch(typeof(EncyclopediaPage), "GetListItems")]
	public static class EncyclopediaPageGetListItemsPatch
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x0000EC78 File Offset: 0x0000CE78
		[HarmonyPostfix]
		private static void Postfix(EncyclopediaPage __instance, ref IEnumerable<EncyclopediaListItem> __result)
		{
			bool flag = !(__instance is DefaultEncyclopediaUnitPage);
			if (!flag)
			{
				bool flag2 = __result == null;
				if (!flag2)
				{
					try
					{
						List<EncyclopediaListItem> list = new List<EncyclopediaListItem>();
						foreach (EncyclopediaListItem encyclopediaListItem in __result)
						{
							try
							{
								bool flag3 = encyclopediaListItem.Object == null;
								if (!flag3)
								{
									CharacterObject characterObject = encyclopediaListItem.Object as CharacterObject;
									bool flag4 = characterObject != null && TroopItemBlockUtils.ShouldBlockTroop(characterObject);
									if (!flag4)
									{
										list.Add(encyclopediaListItem);
									}
								}
							}
							catch (Exception ex)
							{
								TKLog.Instance.Debug("EncyclopediaPageGetListItemsPatch item error: " + ex.Message);
							}
						}
						__result = list;
					}
					catch (Exception ex2)
					{
						TKLog.Instance.Debug("EncyclopediaPageGetListItemsPatch error: " + ex2.Message);
					}
				}
			}
		}
	}
}
