using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.MissionSpawnHandlers;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D6 RID: 214
	public class PatchCustomMissionSpawnHandler
	{
		// Token: 0x06000503 RID: 1283 RVA: 0x00045EEC File Offset: 0x000440EC
		public static bool CreateCustomBattleWaveSpawnSettingsPrefix(CustomMissionSpawnHandler __instance, ref MissionSpawnSettings __result)
		{
			__result = RealBattleSizeConfig.GetMissionSpawnSettings(0);
			return false;
		}
	}
}
