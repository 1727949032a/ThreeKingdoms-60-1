using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000195 RID: 405
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterInitAux
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x0006F144 File Offset: 0x0006D344
		[HarmonyPrefix]
		[HarmonyPatch("InitAux")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|InitAux StackTrace: " + stackTrace.ToString());
		}
	}
}
