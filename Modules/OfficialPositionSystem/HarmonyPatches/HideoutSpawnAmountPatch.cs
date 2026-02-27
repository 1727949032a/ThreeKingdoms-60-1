using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000165 RID: 357
	[HarmonyPatch(typeof(BanditsCampaignBehavior), "SpawnBanditOrLooterPartiesAroundAHideoutOrSettlement")]
	public class HideoutSpawnAmountPatch
	{
		// Token: 0x06000B6F RID: 2927 RVA: 0x000699FC File Offset: 0x00067BFC
		[HarmonyPrefix]
		private static void Prefix(ref int numberOfBanditsWillBeSpawned)
		{
			int num = numberOfBanditsWillBeSpawned;
			if (!true)
			{
			}
			int num2;
			if (num != 1)
			{
				if (num != 2)
				{
					num2 = numberOfBanditsWillBeSpawned;
				}
				else
				{
					num2 = 2 * numberOfBanditsWillBeSpawned;
				}
			}
			else
			{
				num2 = 3 * numberOfBanditsWillBeSpawned;
			}
			if (!true)
			{
			}
			numberOfBanditsWillBeSpawned = num2;
			numberOfBanditsWillBeSpawned = Math.Min(numberOfBanditsWillBeSpawned, 6);
		}
	}
}
