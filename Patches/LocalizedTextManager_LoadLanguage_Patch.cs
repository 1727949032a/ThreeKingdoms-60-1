using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.ModuleManager;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000030 RID: 48
	[HarmonyPatch]
	public static class LocalizedTextManager_LoadLanguage_Patch
	{
		// Token: 0x060000BD RID: 189 RVA: 0x0000FCD8 File Offset: 0x0000DED8
		private static MethodBase TargetMethod()
		{
			Type type = AccessTools.TypeByName("LocalizedTextManager");
			bool flag = type == null;
			if (flag)
			{
				throw new Exception("Failed to find LocalizedTextManager class.");
			}
			MethodInfo methodInfo = AccessTools.Method(type, "LoadLanguage", new Type[]
			{
				typeof(string)
			}, null);
			bool flag2 = methodInfo == null;
			if (flag2)
			{
				throw new Exception("Failed to find LoadLanguage(string languageId) method.");
			}
			return methodInfo;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000FD48 File Offset: 0x0000DF48
		private static bool Prefix(string languageId)
		{
			Console.WriteLine("Intercepted LoadLanguage with languageId: " + languageId);
			TKLocalizedTextPreloader.LoadThreeKingdomsLocalizationXMLs(ModuleHelper.GetModuleInfo(PathHelper.ModuleName).FolderPath, languageId);
			return true;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000FD82 File Offset: 0x0000DF82
		private static void Postfix(string languageId)
		{
		}
	}
}
