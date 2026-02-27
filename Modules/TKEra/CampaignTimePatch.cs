using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.TKEra
{
	// Token: 0x02000079 RID: 121
	[HarmonyPatch(typeof(CampaignTime))]
	public class CampaignTimePatch
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x000281A4 File Offset: 0x000263A4
		[HarmonyPatch("ToString")]
		[HarmonyPrefix]
		public static bool ToString_Prefix(ref string __result, CampaignTime __instance)
		{
			__result = ThreeKingdomsEraConverter.GetThreeKingdomsCampaignTimeStr(__instance, Clan.PlayerClan.Kingdom);
			return false;
		}
	}
}
