using System;
using System.Reflection;
using HarmonyLib;
using SandBox;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000036 RID: 54
	[HarmonyPatch]
	internal class OnInitPatch
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x000103F8 File Offset: 0x0000E5F8
		private static MethodBase TargetMethod()
		{
			MethodBase methodBase = AccessTools.PropertyGetter(typeof(SettlementPositionScript), "SettlementsDistanceCacheFilePath");
			bool flag = methodBase == null;
			if (flag)
			{
				Debug.Print("Target method for patch not found: SettlementsDistanceCacheFilePath", 0, 12, 17592186044416UL);
				throw new ArgumentException("Target method for patch not found: SettlementsDistanceCacheFilePath");
			}
			return methodBase;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00010450 File Offset: 0x0000E650
		[HarmonyPrefix]
		private static bool Prefix(ref string __result)
		{
			__result = ModuleHelper.GetModuleFullPath("YiGuThreeKingdoms") + "ModuleData/settlements_distance_cache.bin";
			return false;
		}
	}
}
