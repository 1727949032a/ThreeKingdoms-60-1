using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000193 RID: 403
	[HarmonyPatch(typeof(PartyBase))]
	public class PartyBaseMapEventSideSetter
	{
		// Token: 0x06000C1F RID: 3103 RVA: 0x0006F0C0 File Offset: 0x0006D2C0
		[HarmonyPrefix]
		[HarmonyPatch("MapEventSide", 2)]
		public static void Prefix(PartyBase __instance)
		{
			bool flag = __instance == PartyBase.MainParty;
			if (flag)
			{
				StackTrace stackTrace = new StackTrace(true);
				TKLog.Instance.Debug("PartyBase|MapEventSide|Setter StackTrace: " + stackTrace.ToString());
			}
		}
	}
}
