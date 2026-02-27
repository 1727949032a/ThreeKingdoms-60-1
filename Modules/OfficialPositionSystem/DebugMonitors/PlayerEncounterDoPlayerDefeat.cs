using System;
using System.Diagnostics;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x0200019E RID: 414
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterDoPlayerDefeat
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x0006F378 File Offset: 0x0006D578
		[HarmonyPrefix]
		[HarmonyPatch("DoPlayerDefeat")]
		public static bool Prefix(ref bool ____stateHandled)
		{
			StackTrace stackTrace = new StackTrace(true);
			ILogger instance = TKLog.Instance;
			string str = "PlayerEncounter|DoPlayerDefeat StackTrace: ";
			StackTrace stackTrace2 = stackTrace;
			instance.Debug(str + ((stackTrace2 != null) ? stackTrace2.ToString() : null));
			bool flag = TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			bool result;
			if (flag)
			{
				GameMenu.ActivateGameMenu("camp_junsima_doing_sentry_end_battle_end_battle_fail");
				____stateHandled = true;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
