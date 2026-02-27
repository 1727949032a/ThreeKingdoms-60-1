using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000028 RID: 40
	[HarmonyPatch(typeof(CampaignSceneNotificationHelper), "GetFormalNameForKingdom")]
	public class GetFormalNameForKingdom_Patch
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x0000EE50 File Offset: 0x0000D050
		private static bool Prefix(Kingdom kingdom, ref TextObject __result)
		{
			bool flag = kingdom == null;
			bool result;
			if (flag)
			{
				__result = TextObject.Empty;
				result = false;
			}
			else
			{
				bool flag2 = kingdom.Leader == Hero.MainHero;
				if (flag2)
				{
					__result = kingdom.InformalName;
					result = false;
				}
				else
				{
					__result = kingdom.Name;
					result = false;
				}
			}
			return result;
		}
	}
}
