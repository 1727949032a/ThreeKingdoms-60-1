using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009D RID: 157
	public class PatchArmy
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00039F34 File Offset: 0x00038134
		[HarmonyPrefix]
		[HarmonyPatch("DisperseInternal")]
		public static bool DisperseInternalPrefix(Army __instance, Army.ArmyDispersionReason reason)
		{
			bool flag = __instance.ArmyOwner == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(__instance.ArmyOwner, out tacticalContext);
				bool isStart = tacticalContext.IsStart;
				result = !isStart;
			}
			return result;
		}
	}
}
