using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000194 RID: 404
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterStart
	{
		// Token: 0x06000C21 RID: 3105 RVA: 0x0006F108 File Offset: 0x0006D308
		[HarmonyPrefix]
		[HarmonyPatch("Start")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|Start StackTrace: " + stackTrace.ToString());
		}
	}
}
