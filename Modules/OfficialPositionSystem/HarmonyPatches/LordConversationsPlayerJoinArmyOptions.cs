using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200017A RID: 378
	[HarmonyPatch(typeof(LordConversationsCampaignBehavior))]
	public class LordConversationsPlayerJoinArmyOptions
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x0006AC64 File Offset: 0x00068E64
		[HarmonyPostfix]
		[HarmonyPatch("conversation_lord_join_army_on_condition")]
		public static void Postfix(ref bool __result)
		{
			bool flag = __result;
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool flag2 = heroActiveMilitaryOP != null && heroActiveMilitaryOP.IsHighLevelMilitaryOP();
				if (flag2)
				{
					__result = true;
				}
				else
				{
					__result = false;
				}
			}
		}
	}
}
