using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000197 RID: 407
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterFinish
	{
		// Token: 0x06000C27 RID: 3111 RVA: 0x0006F1BC File Offset: 0x0006D3BC
		[HarmonyPrefix]
		[HarmonyPatch("Finish")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|Finish StackTrace: " + stackTrace.ToString());
		}
	}
}
