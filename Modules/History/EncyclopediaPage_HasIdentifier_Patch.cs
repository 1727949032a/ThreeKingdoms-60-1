using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encyclopedia;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.History
{
	// Token: 0x0200020F RID: 527
	[HarmonyPatch(typeof(EncyclopediaPage))]
	public class EncyclopediaPage_HasIdentifier_Patch
	{
		// Token: 0x06001184 RID: 4484 RVA: 0x000A8C78 File Offset: 0x000A6E78
		[HarmonyPrefix]
		[HarmonyPatch("HasIdentifier")]
		public static bool Prefix(EncyclopediaPage __instance, string identifier)
		{
			Dictionary<Type, string> privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<EncyclopediaPage, Dictionary<Type, string>>(__instance, "_identifiers");
			TKLog.Instance.Debug(privateFieldValue.Count.ToString());
			return true;
		}
	}
}
