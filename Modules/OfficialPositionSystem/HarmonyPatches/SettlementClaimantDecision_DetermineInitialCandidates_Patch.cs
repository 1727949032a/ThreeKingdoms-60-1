using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000167 RID: 359
	[HarmonyPatch(typeof(SettlementClaimantDecision))]
	public class SettlementClaimantDecision_DetermineInitialCandidates_Patch
	{
		// Token: 0x06000B73 RID: 2931 RVA: 0x00069A98 File Offset: 0x00067C98
		[HarmonyPostfix]
		[HarmonyPatch("DetermineInitialCandidates")]
		public static void Postfix(ref IEnumerable<DecisionOutcome> __result)
		{
			bool flag = __result.Any((DecisionOutcome decisionOutcome) => (decisionOutcome as SettlementClaimantDecision.ClanAsDecisionOutcome).Clan == Clan.PlayerClan);
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool flag2 = heroActiveMilitaryOP == null || !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
				if (flag2)
				{
					DecisionOutcome playerClanAsInitialCandidate = __result.First((DecisionOutcome decisionOutcome) => (decisionOutcome as SettlementClaimantDecision.ClanAsDecisionOutcome).Clan == Clan.PlayerClan);
					__result = from decisionOutcome in __result
					where decisionOutcome != playerClanAsInitialCandidate
					select decisionOutcome;
				}
			}
		}
	}
}
