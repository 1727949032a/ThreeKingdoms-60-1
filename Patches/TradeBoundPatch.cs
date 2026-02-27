using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000035 RID: 53
	[HarmonyPatch]
	internal class TradeBoundPatch
	{
		// Token: 0x060000CE RID: 206 RVA: 0x000103AC File Offset: 0x0000E5AC
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method("VillageTradeBoundCampaignBehavior:TryToAssignTradeBoundForVillage", new Type[]
			{
				typeof(Village)
			}, null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000103DC File Offset: 0x0000E5DC
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			foreach (CodeInstruction instruction in instructions)
			{
				bool flag = instruction.opcode == OpCodes.Ldc_R4 && CodeInstructionExtensions.OperandIs(instruction, 150);
				if (flag)
				{
					instruction.operand = 1E+09f;
				}
				yield return instruction;
				instruction = null;
			}
			IEnumerator<CodeInstruction> enumerator = null;
			yield break;
			yield break;
		}
	}
}
