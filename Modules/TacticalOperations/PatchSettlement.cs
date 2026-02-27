using System;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A7 RID: 167
	public class PatchSettlement
	{
		// Token: 0x06000392 RID: 914 RVA: 0x0003A420 File Offset: 0x00038620
		public static bool OnMapClickPrefix(ref bool __result, bool followModifierUsed)
		{
			bool isMainHeroAmbush = TacticalContext.IsMainHeroAmbush;
			bool result;
			if (isMainHeroAmbush)
			{
				__result = false;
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
