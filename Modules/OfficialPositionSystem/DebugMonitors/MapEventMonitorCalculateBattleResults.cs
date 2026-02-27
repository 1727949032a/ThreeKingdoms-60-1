using System;
using System.Diagnostics;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem.MapEvents;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200018F RID: 399
	[HarmonyPatch(typeof(MapEvent))]
	public class MapEventMonitorCalculateBattleResults
	{
		// Token: 0x06000C17 RID: 3095 RVA: 0x0006EF24 File Offset: 0x0006D124
		[HarmonyPrefix]
		[HarmonyPatch("CalculateBattleResults")]
		public static bool Prefix(MapEvent __instance)
		{
			bool result;
			try
			{
				StackTrace stackTrace = new StackTrace();
				ILogger instance = TKLog.Instance;
				string str = "MapEvent|CalculateBattleResults StackTrace: ";
				StackTrace stackTrace2 = stackTrace;
				instance.Debug(str + ((stackTrace2 != null) ? stackTrace2.ToString() : null));
				bool isPlayerMapEvent = __instance.IsPlayerMapEvent;
				if (isPlayerMapEvent)
				{
					bool flag = __instance.WinningSide != __instance.PlayerSide && TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
					if (flag)
					{
						return false;
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, "Error in MapEventMonitorCalculateBattleResults.Prefix: " + ex.Message);
				result = true;
			}
			return result;
		}
	}
}
