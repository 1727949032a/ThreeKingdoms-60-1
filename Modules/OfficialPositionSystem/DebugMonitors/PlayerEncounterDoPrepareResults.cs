using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019B RID: 411
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoPrepareResults
	{
		// Token: 0x06000C2F RID: 3119 RVA: 0x0006F2C4 File Offset: 0x0006D4C4
		[HarmonyPrefix]
		[HarmonyPatch("DoPrepareResults")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoPrepareResults StackTrace: " + stackTrace.ToString());
		}
	}
}
