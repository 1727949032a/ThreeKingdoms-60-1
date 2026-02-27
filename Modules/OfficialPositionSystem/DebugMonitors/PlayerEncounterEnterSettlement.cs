using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.DebugMonitors
{
	// Token: 0x020001A4 RID: 420
	[HarmonyPatch(typeof(PlayerEncounter))]
	public class PlayerEncounterEnterSettlement
	{
		// Token: 0x06000C41 RID: 3137 RVA: 0x0006F518 File Offset: 0x0006D718
		[HarmonyPrefix]
		[HarmonyPatch("EnterSettlement")]
		public static bool Prefix()
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("PlayerEncounter|EnterSettlement StackTrace: " + stackTrace.ToString());
			PartyBase partyToFollow = TKCampaign.Current.PlayerCampSystem.PartyToFollow;
			bool flag = partyToFollow != null && partyToFollow.MobileParty.CurrentSettlement == null;
			return !flag;
		}

		// Token: 0x02000349 RID: 841
		[HarmonyPatch(typeof(PlayerEncounter))]
		public class PlayerEncounterLeaveSettlement
		{
			// Token: 0x060017D1 RID: 6097 RVA: 0x000CA0C4 File Offset: 0x000C82C4
			[HarmonyPrefix]
			[HarmonyPatch("LeaveSettlement")]
			public static void Prefix()
			{
				StackTrace stackTrace = new StackTrace(true);
				TKLog.Instance.Debug("PlayerEncounter|LeaveSettlement StackTrace: " + stackTrace.ToString());
			}
		}

		// Token: 0x0200034A RID: 842
		[HarmonyPatch(typeof(BeHostileAction))]
		public class BeHostileActionApplyEncounterHostileAction
		{
			// Token: 0x060017D3 RID: 6099 RVA: 0x000CA100 File Offset: 0x000C8300
			[HarmonyPrefix]
			[HarmonyPatch("ApplyEncounterHostileAction")]
			public static void Prefix()
			{
				StackTrace stackTrace = new StackTrace(true);
				TKLog.Instance.Debug("BeHostileAction|ApplyEncounterHostileAction|Setter StackTrace: " + stackTrace.ToString());
			}
		}
	}
}
