using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A6 RID: 166
	public class PatchMobilePartyAi
	{
		// Token: 0x0600038F RID: 911 RVA: 0x0003A3AC File Offset: 0x000385AC
		public static bool SetMoveGoToPointPrefix(MobilePartyAi __instance)
		{
			bool isMainHeroAmbush = TacticalContext.IsMainHeroAmbush;
			if (isMainHeroAmbush)
			{
				MobileParty mobileParty = PatchMobilePartyAi.MPAiField.GetValue(__instance) as MobileParty;
				bool flag = ((mobileParty != null) ? mobileParty.LeaderHero : null) == Hero.MainHero;
				if (flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000183 RID: 387
		public static FieldInfo MPAiField = typeof(MobilePartyAi).GetField("_mobileParty", AccessTools.all);
	}
}
