using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D5 RID: 213
	public class PatchAgent
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x00045E90 File Offset: 0x00044090
		private static void Postfix(Agent __instance, Blow b, Agent.KillInfo overrideKillInfo = -1)
		{
			PatchAgent.RetreatMount(__instance);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00045E9C File Offset: 0x0004409C
		private static void RetreatMount(Agent __instance)
		{
			bool hasMount = __instance.HasMount;
			if (hasMount)
			{
				bool flag = MBRandom.RandomFloat < 0.8f;
				if (flag)
				{
					__instance.MountAgent.Retreat(__instance.Mission.GetClosestFleePositionForAgent(__instance));
				}
			}
		}
	}
}
