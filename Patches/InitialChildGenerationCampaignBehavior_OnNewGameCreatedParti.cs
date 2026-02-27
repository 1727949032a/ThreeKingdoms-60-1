using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001D RID: 29
	[HarmonyPatch(typeof(InitialChildGenerationCampaignBehavior))]
	public class InitialChildGenerationCampaignBehavior_OnNewGameCreatedPartialFollowUp_Patch
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		[HarmonyPatch("OnNewGameCreatedPartialFollowUp")]
		[HarmonyPrefix]
		public static bool Prefix()
		{
			return false;
		}
	}
}
