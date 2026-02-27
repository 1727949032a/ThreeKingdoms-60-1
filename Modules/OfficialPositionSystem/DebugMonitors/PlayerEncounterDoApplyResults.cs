using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019C RID: 412
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoApplyResults
	{
		// Token: 0x06000C31 RID: 3121 RVA: 0x0006F300 File Offset: 0x0006D500
		[HarmonyPrefix]
		[HarmonyPatch("DoApplyResults")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoApplyResults StackTrace: " + stackTrace.ToString());
		}
	}
}
