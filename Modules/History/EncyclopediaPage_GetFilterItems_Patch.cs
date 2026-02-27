using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Encyclopedia;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.History
{
	// Token: 0x02000210 RID: 528
	public class EncyclopediaPage_GetFilterItems_Patch
	{
		// Token: 0x06001186 RID: 4486 RVA: 0x000A8CBC File Offset: 0x000A6EBC
		public static bool Prefix(EncyclopediaPage __instance)
		{
			IEnumerable<EncyclopediaFilterGroup> privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<EncyclopediaPage, IEnumerable<EncyclopediaFilterGroup>>(__instance, "_filters");
			TKLog.Instance.Debug(privateFieldValue.Count<EncyclopediaFilterGroup>().ToString());
			return true;
		}
	}
}
