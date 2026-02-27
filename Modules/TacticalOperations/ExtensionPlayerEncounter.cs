using System;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x02000098 RID: 152
	public static class ExtensionPlayerEncounter
	{
		// Token: 0x06000374 RID: 884 RVA: 0x00039D85 File Offset: 0x00037F85
		public static bool IsAmbushBattle()
		{
			return ExtensionPlayerEncounter.IsAmbush;
		}

		// Token: 0x04000182 RID: 386
		public static bool IsAmbush;
	}
}
