using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using Helpers;
using SandBox.BoardGames;
using SandBox.BoardGames.AI;
using SandBox.BoardGames.MissionLogics;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.BoardGames.Gobang;
using YiGu.ThreeKingdoms.Modules.BoardGames.LinearJump;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Patches
{
	// Token: 0x0200027E RID: 638
	[HarmonyPatch]
	internal class BoardGamePatch
	{
		// Token: 0x060014A6 RID: 5286 RVA: 0x000C1028 File Offset: 0x000BF228
		public static string GetPrefabName(CultureObject.BoardGameType gameType)
		{
			CultureObject.BoardGameType boardGameType = gameType;
			CultureObject.BoardGameType boardGameType2 = boardGameType;
			string result;
			if (boardGameType2 != null)
			{
				if (boardGameType2 != 4)
				{
					result = gameType.ToString();
				}
				else
				{
					result = "Gobang";
				}
			}
			else
			{
				result = "LinearJump";
			}
			return result;
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x000C1068 File Offset: 0x000BF268
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MissionBoardGameLogic), "RequiresDiceRolling")]
		private static void RequiresDiceRollingPatch(MissionBoardGameLogic __instance, ref bool __result)
		{
			CultureObject.BoardGameType currentBoardGame = __instance.CurrentBoardGame;
			CultureObject.BoardGameType boardGameType = currentBoardGame;
			if (boardGameType != null)
			{
				if (boardGameType == 4)
				{
					__result = false;
				}
			}
			else
			{
				__result = false;
			}
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x000C1094 File Offset: 0x000BF294
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionBoardGameLogic), "Board", 2)]
		public static void BoardSetPatch(MissionBoardGameLogic __instance, ref BoardGameBase value)
		{
			bool flag = value != null;
			if (flag)
			{
				PlayerTurn playerTurn = value.PlayerTurn;
				bool flag2 = value.GetType() == typeof(BoardGameSeega);
				if (flag2)
				{
					value = new BoardGameLinearJump(__instance, playerTurn);
				}
				else
				{
					bool flag3 = value.GetType() == typeof(BoardGameTablut);
					if (flag3)
					{
						value = new BoardGameGobang(__instance, playerTurn);
					}
				}
			}
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x000C1104 File Offset: 0x000BF304
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionBoardGameLogic), "AIOpponent", 2)]
		public static void AIOpponentSetPatch(MissionBoardGameLogic __instance, ref BoardGameAIBase value)
		{
			bool flag = value != null;
			if (flag)
			{
				BoardGameHelper.AIDifficulty difficulty = __instance.Difficulty;
				bool flag2 = value.GetType() == typeof(BoardGameAISeega);
				if (flag2)
				{
					value = new BoardGameLinearJumpAI(difficulty, __instance);
				}
				else
				{
					bool flag3 = value.GetType() == typeof(BoardGameAITablut);
					if (flag3)
					{
						value = new BoardGameGobangAI(difficulty, __instance);
					}
				}
			}
		}

		// Token: 0x020003E8 RID: 1000
		[HarmonyPatch(typeof(BoardGameCampaignBehavior), "InitializeBoardGamePrefabInMission")]
		private class InitializeBoardGamePrefabInMissionPatch
		{
			// Token: 0x06001AA8 RID: 6824 RVA: 0x000D41DC File Offset: 0x000D23DC
			public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
			{
				List<CodeInstruction> list = new List<CodeInstruction>(instructions);
				int num = list.FindIndex((CodeInstruction x) => x.opcode == OpCodes.Ldstr && x.operand.ToString() == "BoardGame");
				bool flag = num != -1;
				if (flag)
				{
					list[num + 1].opcode = OpCodes.Ldloc_S;
					list[num + 2].opcode = OpCodes.Call;
					list[num + 2].operand = AccessTools.Method(typeof(BoardGamePatch), "GetPrefabName", null, null);
				}
				return list.AsEnumerable<CodeInstruction>();
			}
		}
	}
}
