using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Encounters;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x020001A2 RID: 418
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoLootInventory
	{
		// Token: 0x06000C3D RID: 3133 RVA: 0x0006F4A0 File Offset: 0x0006D6A0
		[HarmonyPrefix]
		[HarmonyPatch("DoLootInventory")]
		public static void Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|DoLootInventory StackTrace: " + stackTrace.ToString());
		}
	}
}
