using System;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000F RID: 15
	public static class TKFlagHelper
	{
		// Token: 0x06000060 RID: 96 RVA: 0x0000ABDC File Offset: 0x00008DDC
		public static void ApplyFlag(ref ulong flagToBeUpdated, ulong newFlagToApply)
		{
			flagToBeUpdated |= newFlagToApply;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000ABE5 File Offset: 0x00008DE5
		public static void RemoveFlag(ref ulong flagToBeUpdated, ulong flagToRemove)
		{
			flagToBeUpdated &= ~flagToRemove;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		public static bool IsFlaggedWith(ulong flagToBeChecked, ulong flag)
		{
			return (flagToBeChecked & flag) == flag;
		}
	}
}
