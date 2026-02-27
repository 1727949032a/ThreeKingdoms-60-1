using System;
using System.Diagnostics;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem.GameMenus;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200018D RID: 397
	[HarmonyPatch(typeof(GameMenu))]
	public class GameMenuActivateGameMenu
	{
		// Token: 0x06000C13 RID: 3091 RVA: 0x0006EE8C File Offset: 0x0006D08C
		[HarmonyPrefix]
		[HarmonyPatch("ActivateGameMenu")]
		public static void Prefix(string menuId)
		{
			StackTrace stackTrace = new StackTrace(true);
			ILogger instance = TKLog.Instance;
			string str = "GameMenu|ActivateGameMenu:";
			string str2 = " StackTrace: ";
			StackTrace stackTrace2 = stackTrace;
			instance.Debug(str + menuId + str2 + ((stackTrace2 != null) ? stackTrace2.ToString() : null));
		}
	}
}
