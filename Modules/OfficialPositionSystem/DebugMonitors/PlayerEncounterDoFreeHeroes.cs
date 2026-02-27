using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x020001A0 RID: 416
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoFreeHeroes
	{
		// Token: 0x06000C39 RID: 3129 RVA: 0x0006F428 File Offset: 0x0006D628
		[HarmonyPrefix]
		[HarmonyPatch("DoFreeHeroes")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoFreeHeroes StackTrace: " + stackTrace.ToString());
		}
	}
}
