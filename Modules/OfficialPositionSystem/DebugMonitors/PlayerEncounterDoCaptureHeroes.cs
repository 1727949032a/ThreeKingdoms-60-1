using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019F RID: 415
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoCaptureHeroes
	{
		// Token: 0x06000C37 RID: 3127 RVA: 0x0006F3EC File Offset: 0x0006D5EC
		[HarmonyPrefix]
		[HarmonyPatch("DoCaptureHeroes")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoCaptureHeroes StackTrace: " + stackTrace.ToString());
		}
	}
}
