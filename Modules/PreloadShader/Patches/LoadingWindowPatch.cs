using System;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.GauntletUI;

namespace YiGu.ThreeKingdoms.Modules.PreloadShader.Patches
{
	// Token: 0x020000DE RID: 222
	[HarmonyPatch]
	internal class LoadingWindowPatch
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x00047354 File Offset: 0x00045554
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LoadingWindowViewModel), "Update")]
		public static void PostFix2(LoadingWindowViewModel __instance)
		{
			int numberOfShaderCompilationsInProgress = Utilities.GetNumberOfShaderCompilationsInProgress();
			bool flag = numberOfShaderCompilationsInProgress > 0;
			if (flag)
			{
				TextObject textObject = new TextObject("{=*}编译着色器中，剩余数: {SHADER_COUNT}", null);
				MBTextManager.SetTextVariable("SHADER_COUNT", numberOfShaderCompilationsInProgress.ToString(), false);
				__instance.DescriptionText = textObject.ToString();
			}
		}
	}
}
