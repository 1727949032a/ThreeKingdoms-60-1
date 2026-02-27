using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x020001A3 RID: 419
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterFindNonAttachedNpcPartiesWhoWillJoinEvent
	{
		// Token: 0x06000C3F RID: 3135 RVA: 0x0006F4DC File Offset: 0x0006D6DC
		[HarmonyPrefix]
		[HarmonyPatch("FindNonAttachedNpcPartiesWhoWillJoinEvent")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|FindNonAttachedNpcPartiesWhoWillJoinEvent StackTrace: " + stackTrace.ToString());
		}
	}
}
