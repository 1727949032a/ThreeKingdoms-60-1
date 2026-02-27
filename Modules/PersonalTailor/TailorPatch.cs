using System;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F9 RID: 249
	public static class TailorPatch
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x0004AF84 File Offset: 0x00049184
		public static float CalculateProbabilityOfDeath()
		{
			return MBRandom.RandomFloatRanged(0f, 1f);
		}
	}
}
