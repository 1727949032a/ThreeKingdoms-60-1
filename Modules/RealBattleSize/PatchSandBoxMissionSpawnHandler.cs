using System;
using SandBox.Missions.MissionLogics;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D7 RID: 215
	public class PatchSandBoxMissionSpawnHandler
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00045F14 File Offset: 0x00044114
		public static bool CreateSandBoxBattleWaveSpawnSettingsPrefix(SandBoxMissionSpawnHandler __instance, ref MissionSpawnSettings __result)
		{
			int reinforcementWaveCount = BannerlordConfig.GetReinforcementWaveCount();
			__result = RealBattleSizeConfig.GetMissionSpawnSettings(reinforcementWaveCount);
			return false;
		}
	}
}
