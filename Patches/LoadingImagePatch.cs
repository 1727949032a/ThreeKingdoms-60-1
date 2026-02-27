using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade.GauntletUI;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200002F RID: 47
	[HarmonyPatch]
	internal class LoadingImagePatch
	{
		// Token: 0x060000BB RID: 187 RVA: 0x0000FCC5 File Offset: 0x0000DEC5
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LoadingWindowViewModel), "SetTotalGenericImageCount", new Type[]
		{
			typeof(int)
		})]
		private static void SetTotalGenericImageCountPatch(int totalGenericImageCount, ref int ____totalGenericImageCount)
		{
			____totalGenericImageCount = 11;
		}
	}
}
