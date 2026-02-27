using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000191 RID: 401
	[HarmonyPatch(typeof(MobileParty))]
	public class MobilePartyBesiegerCampSetter
	{
		// Token: 0x06000C1B RID: 3099 RVA: 0x0006F03C File Offset: 0x0006D23C
		[HarmonyPrefix]
		[HarmonyPatch("BesiegerCamp", 2)]
		public static void Prefix(MobileParty __instance)
		{
			bool flag = __instance == MobileParty.MainParty;
			if (flag)
			{
				StackTrace stackTrace = new StackTrace(true);
				TKLog.Instance.Debug("MobileParty|BesiegerCamp|Setter StackTrace: " + stackTrace.ToString());
			}
		}
	}
}
