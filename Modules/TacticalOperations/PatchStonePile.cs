using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A8 RID: 168
	internal class PatchStonePile
	{
		// Token: 0x06000394 RID: 916 RVA: 0x0003A450 File Offset: 0x00038650
		[HarmonyPrefix]
		[HarmonyPatch("Side", 1)]
		public static bool SidePrefix(StonePile __instance, ref BattleSideEnum __result)
		{
			bool isTacticalBattle = TacticalContext.IsTacticalBattle;
			bool result;
			if (isTacticalBattle)
			{
				__result = 1;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
