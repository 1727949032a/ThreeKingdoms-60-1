using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A2 RID: 162
	public class PatchMapEvent
	{
		// Token: 0x06000386 RID: 902 RVA: 0x0003A140 File Offset: 0x00038340
		[HarmonyPrefix]
		[HarmonyPatch("CalculateNextSimulationTime")]
		public static bool CalculateNextSimulationTimePrefix(ref CampaignTime __result)
		{
			__result = CampaignTime.Now + CampaignTime.Minutes(TacticalOperationsConfig.AISimulationTimeMinutes);
			return false;
		}
	}
}
