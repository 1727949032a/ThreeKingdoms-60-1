using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019A RID: 410
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterCheckIfBattleShouldContinueAfterBattleMission
	{
		// Token: 0x06000C2D RID: 3117 RVA: 0x0006F270 File Offset: 0x0006D470
		[HarmonyPostfix]
		[HarmonyPatch("CheckIfBattleShouldContinueAfterBattleMission")]
		public static void Postfix(ref bool __result)
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|CheckIfBattleShouldContinueAfterBattleMission StackTrace: " + stackTrace.ToString());
			TKLog.Instance.Debug("PlayerEncounter|CheckIfBattleShouldContinueAfterBattleMission : [DoesBattleContinue] = " + __result.ToString());
		}
	}
}
