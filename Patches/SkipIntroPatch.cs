using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using SandBox;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003B RID: 59
	[HarmonyPatch]
	internal class SkipIntroPatch
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00010674 File Offset: 0x0000E874
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Module), "SetInitialModuleScreenAsRootScreen")]
		private static void HandleUserInputHook(Module __instance)
		{
			Traverse.Create(__instance).Field<bool>("_splashScreenPlayed").Value = true;
		}

		// Token: 0x020002BA RID: 698
		[HarmonyPatch(typeof(SandBoxGameManager), "OnLoadFinished")]
		private class OnLoadFinishedPatch
		{
			// Token: 0x060015EB RID: 5611 RVA: 0x000C6C30 File Offset: 0x000C4E30
			public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
			{
				bool flag = false;
				foreach (CodeInstruction codeInstruction in instructions)
				{
					bool flag2 = !flag && codeInstruction.ToString().IndexOf("get_IsDevelopmentMode") != -1;
					if (flag2)
					{
						flag = true;
					}
					else
					{
						bool flag3 = flag && codeInstruction.opcode == OpCodes.Brtrue_S;
						if (flag3)
						{
							codeInstruction.opcode = OpCodes.Brfalse_S;
							break;
						}
					}
				}
				return instructions;
			}
		}
	}
}
