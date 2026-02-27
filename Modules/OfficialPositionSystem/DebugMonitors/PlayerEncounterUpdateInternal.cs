using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x02000196 RID: 406
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterUpdateInternal
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x0006F180 File Offset: 0x0006D380
		[HarmonyPrefix]
		[HarmonyPatch("UpdateInternal")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|UpdateInternal StackTrace: " + stackTrace.ToString());
		}
	}
}
