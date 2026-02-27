using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000198 RID: 408
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoBegin
	{
		// Token: 0x06000C29 RID: 3113 RVA: 0x0006F1F8 File Offset: 0x0006D3F8
		[HarmonyPrefix]
		[HarmonyPatch("DoBegin")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoBegin StackTrace: " + stackTrace.ToString());
		}
	}
}
