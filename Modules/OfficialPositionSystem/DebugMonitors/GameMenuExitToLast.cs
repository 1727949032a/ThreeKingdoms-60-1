using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.GameMenus;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200018E RID: 398
	[HarmonyPatch(typeof(GameMenu))]
	public class GameMenuExitToLast
	{
		// Token: 0x06000C15 RID: 3093 RVA: 0x0006EED4 File Offset: 0x0006D0D4
		[HarmonyPrefix]
		[HarmonyPatch("SwitchToMenu")]
		public static void Prefix(string menuId)
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("GameMenu|SwitchToMenu: " + menuId);
			TKLog.Instance.Debug("GameMenu|SwitchToMenu StackTrace: " + stackTrace.ToString());
		}
	}
}
