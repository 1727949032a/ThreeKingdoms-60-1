using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x020001A1 RID: 417
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoLootParty
	{
		// Token: 0x06000C3B RID: 3131 RVA: 0x0006F464 File Offset: 0x0006D664
		[HarmonyPrefix]
		[HarmonyPatch("DoLootParty")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoLootParty StackTrace: " + stackTrace.ToString());
		}
	}
}
