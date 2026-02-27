using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors.AiBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.LinQuick;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000164 RID: 356
	[HarmonyPatch(typeof(AiBanditPatrollingBehavior), "AiHourlyTick")]
	public class HideoutBanditBehaviorPatch
	{
		// Token: 0x06000B6D RID: 2925 RVA: 0x00069940 File Offset: 0x00067B40
		[HarmonyPrefix]
		private static bool Prefix(MobileParty mobileParty, PartyThinkParams p)
		{
			bool flag = !mobileParty.IsBandit || mobileParty.IsBanditBossParty;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				bool flag2 = currentSettlement != null && currentSettlement.IsHideout;
				if (flag2)
				{
					int num = LinQuick.CountQ<MobileParty>(mobileParty.CurrentSettlement.Parties, (MobileParty x) => x.IsBandit && !x.IsBanditBossParty);
					bool flag3 = num > 3;
					if (flag3)
					{
						AIBehaviorTuple item;
						item..ctor(mobileParty.HomeSettlement, 13, false);
						float item2 = 1f;
						ValueTuple<AIBehaviorTuple, float> valueTuple = new ValueTuple<AIBehaviorTuple, float>(item, item2);
						p.AddBehaviorScore(ref valueTuple);
						return false;
					}
				}
				result = true;
			}
			return result;
		}
	}
}
