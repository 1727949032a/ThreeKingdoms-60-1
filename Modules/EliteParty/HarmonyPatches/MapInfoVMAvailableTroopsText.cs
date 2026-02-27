using System;
using HarmonyLib;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.HarmonyPatches
{
	// Token: 0x02000231 RID: 561
	public class MapInfoVMAvailableTroopsText
	{
		// Token: 0x06001248 RID: 4680 RVA: 0x000AF8D6 File Offset: 0x000ADAD6
		[HarmonyPostfix]
		[HarmonyPatch("AvailableTroopsText", 1)]
		public static void Postfix(ref string __result)
		{
			__result = "飞熊军\n" + __result;
		}
	}
}
