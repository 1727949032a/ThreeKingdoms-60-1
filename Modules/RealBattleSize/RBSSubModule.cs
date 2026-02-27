using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000D9 RID: 217
	public class RBSSubModule : ModuleBase
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00046274 File Offset: 0x00044474
		public override void OnSubModuleLoad()
		{
			Harmony harmony = new Harmony("com.YiGu.ThreeKingdoms.Modules.RealBattleSize");
			Type typeFromHandle = typeof(MissionAgentSpawnLogic);
			Type nestedType = typeFromHandle.GetNestedType("MissionSide", AccessTools.all);
			PatchMissionAgentSpawnLogic.SpawnLogicField = nestedType.GetField("_spawnLogic", AccessTools.all);
			MethodInfo method = nestedType.GetMethod("SpawnTroops", AccessTools.all);
			MethodInfo method2 = nestedType.GetMethod("CheckReinforcementBatch", AccessTools.all);
			MethodInfo method3 = typeof(PatchMissionAgentSpawnLogic).GetMethod("SpawnTroopsPrefix");
			MethodInfo method4 = typeof(PatchMissionAgentSpawnLogic).GetMethod("CheckReinforcementBatchPretfix");
			harmony.Patch(method, new HarmonyMethod(method3), null, null, null);
			harmony.Patch(method2, new HarmonyMethod(method4), null, null, null);
			int[] value = new int[]
			{
				100,
				400,
				800,
				1000,
				1400,
				1800,
				2000
			};
			typeof(BannerlordConfig).GetField("_battleSizes", AccessTools.all).SetValue(null, value);
			typeof(BannerlordConfig).GetField("_siegeBattleSizes", AccessTools.all).SetValue(null, value);
			RealBattleSizeConfig.ReadConfig();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00046390 File Offset: 0x00044590
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			InformationManager.DisplayMessage(new InformationMessage(string.Format("RealBattleSize-> ReinforcementInterval:{0} , RetreatProportion:{1}", RealBattleSizeConfig.ReinforcementInterval, RealBattleSizeConfig.RetreatProportion)));
			bool canClear = RBSSubModule.CanClear;
			if (canClear)
			{
				RealBattleSizeConfig.ClearOriginalText();
				RBSSubModule.CanClear = false;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000463E7 File Offset: 0x000445E7
		public override void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
			base.OnBeforeMissionBehaviorInitialize(mission);
			ExtensionMissionAgentSpawnLogic._realBattleSize = BannerlordConfig.GetRealBattleSize();
			ExtensionMissionAgentSpawnLogic._initialSpawnOver = false;
		}

		// Token: 0x04000264 RID: 612
		private static bool CanClear = true;
	}
}
