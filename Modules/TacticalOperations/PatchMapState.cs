using System;
using HarmonyLib;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A3 RID: 163
	public class PatchMapState
	{
		// Token: 0x06000388 RID: 904 RVA: 0x0003A178 File Offset: 0x00038378
		[HarmonyPrefix]
		[HarmonyPatch("ProcessTravel", new Type[]
		{
			typeof(Vec2)
		})]
		public static bool ProcessTravelPrefix()
		{
			bool isMainHeroAmbush = TacticalContext.IsMainHeroAmbush;
			return !isMainHeroAmbush;
		}
	}
}
