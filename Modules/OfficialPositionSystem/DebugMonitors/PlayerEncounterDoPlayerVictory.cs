using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019D RID: 413
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoPlayerVictory
	{
		// Token: 0x06000C33 RID: 3123 RVA: 0x0006F33C File Offset: 0x0006D53C
		[HarmonyPrefix]
		[HarmonyPatch("DoPlayerVictory")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoPlayerVictory StackTrace: " + stackTrace.ToString());
		}
	}
}
