using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A9 RID: 169
	public class PatchThreatSeeker
	{
		// Token: 0x06000396 RID: 918 RVA: 0x0003A480 File Offset: 0x00038680
		public static bool GetPositionMultiplierOfFormationPrefix(ref float __result, Formation formation, IEnumerable<ICastleKeyPosition> referencePositions)
		{
			bool isTacticalBattle = TacticalContext.IsTacticalBattle;
			bool result;
			if (isTacticalBattle)
			{
				__result = 1f;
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
