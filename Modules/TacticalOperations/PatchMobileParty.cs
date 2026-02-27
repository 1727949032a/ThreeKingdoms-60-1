using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A5 RID: 165
	public class PatchMobileParty
	{
		// Token: 0x0600038C RID: 908 RVA: 0x0003A330 File Offset: 0x00038530
		public static bool OnMapClickPrefix(ref bool __result, bool followModifierUsed)
		{
			bool isMainHeroAmbush = TacticalContext.IsMainHeroAmbush;
			bool result;
			if (isMainHeroAmbush)
			{
				__result = false;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0003A354 File Offset: 0x00038554
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MobileParty), "FindNextLocatable")]
		public static void FindNextLocatablePostfix(MobileParty __instance, ref MobileParty __result, ref LocatableSearchData<MobileParty> data)
		{
			MobileParty mobileParty = __result;
			bool flag = ((mobileParty != null) ? mobileParty.LeaderHero : null) == null;
			if (!flag)
			{
				bool isAmbushing = GeneralExtensions.GetValueSafe<Hero, TacticalContext>(TacticalBehavior.AllTacticalContext, __result.LeaderHero).IsAmbushing;
				if (isAmbushing)
				{
					__result = MobileParty.FindNextLocatable(ref data);
				}
			}
		}
	}
}
