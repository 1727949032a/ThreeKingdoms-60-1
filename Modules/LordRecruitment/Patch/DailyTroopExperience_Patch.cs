using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DC RID: 476
	[HarmonyPatch(typeof(MobilePartyTrainingBehavior), "OnDailyTickParty")]
	public class DailyTroopExperience_Patch
	{
		// Token: 0x06000F07 RID: 3847 RVA: 0x0008CCF8 File Offset: 0x0008AEF8
		private static void Postfix(MobileParty mobileParty)
		{
			try
			{
				bool flag = mobileParty == null || mobileParty == MobileParty.MainParty;
				if (!flag)
				{
					bool flag2 = mobileParty.MapEvent != null;
					if (!flag2)
					{
						Hero leaderHero = mobileParty.LeaderHero;
						bool flag3 = leaderHero == null;
						if (!flag3)
						{
							int heroTroopLevelUp = LordRecruitmentBehavior.GetHeroTroopLevelUp(leaderHero);
							MobilePartyHelper.PartyAddSharedXp(mobileParty, (float)heroTroopLevelUp);
						}
					}
				}
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("Postfix异常: {0}", arg));
			}
		}
	}
}
