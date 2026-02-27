using System;
using System.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200017E RID: 382
	[HarmonyPatch(typeof(TakePrisonerAction))]
	public class TakePrisonerActionApplyInternal
	{
		// Token: 0x06000BA7 RID: 2983 RVA: 0x0006AE84 File Offset: 0x00069084
		[HarmonyPrefix]
		[HarmonyPatch("ApplyInternal")]
		public static void Prefix(PartyBase capturerParty, Hero prisonerCharacter, bool isEventCalled = true)
		{
			bool flag = prisonerCharacter == Hero.MainHero;
			if (flag)
			{
				StackTrace stackTrace = new StackTrace(true);
				TKLog.Instance.Debug("TakePrisonerAction.ApplyInternal StackTrace: " + stackTrace.ToString());
			}
		}
	}
}
