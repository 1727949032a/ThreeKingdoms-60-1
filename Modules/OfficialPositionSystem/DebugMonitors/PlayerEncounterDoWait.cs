using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000199 RID: 409
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoWait
	{
		// Token: 0x06000C2B RID: 3115 RVA: 0x0006F234 File Offset: 0x0006D434
		[HarmonyPrefix]
		[HarmonyPatch("DoWait")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoWait StackTrace: " + stackTrace.ToString());
		}
	}
}
