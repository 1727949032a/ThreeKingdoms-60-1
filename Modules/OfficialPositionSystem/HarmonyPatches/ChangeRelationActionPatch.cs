using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Actions;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200015F RID: 351
	[HarmonyPatch(typeof(ChangeRelationAction))]
	public class ChangeRelationActionPatch
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x00069278 File Offset: 0x00067478
		[HarmonyPrefix]
		[HarmonyPatch("ApplyRelationChangeBetweenHeroes")]
		public static bool Prefix()
		{
			bool isDoingRetirement = TKCampaign.Current.PlayerCampSystem.IsDoingRetirement;
			return !isDoingRetirement;
		}
	}
}
