using System;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D4 RID: 212
	public static class ExtensionMissionAgentSpawnLogic
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00045E71 File Offset: 0x00044071
		public static int RealBattleSize(this MissionAgentSpawnLogic logic)
		{
			return ExtensionMissionAgentSpawnLogic._realBattleSize;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00045E78 File Offset: 0x00044078
		public static bool InitialSpawnOver(this MissionAgentSpawnLogic logic)
		{
			return ExtensionMissionAgentSpawnLogic._initialSpawnOver;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00045E7F File Offset: 0x0004407F
		public static int NumberOfAllAgents(this MissionAgentSpawnLogic logic)
		{
			return Mission.Current.AllAgents.Count;
		}

		// Token: 0x0400025E RID: 606
		public static int _realBattleSize;

		// Token: 0x0400025F RID: 607
		public static bool _initialSpawnOver;

		// Token: 0x04000260 RID: 608
		public static int _numberOfAllAgents;
	}
}
