using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000034 RID: 52
	[HarmonyPatch]
	internal class MapFixPatch
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00010357 File Offset: 0x0000E557
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MobilePartyAi), "InitCached")]
		private static void InitCachedHook(MobilePartyAi __instance)
		{
			Traverse.Create(__instance.Path).Property("PathPoints", null).SetValue(new Vec2[512]);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00010380 File Offset: 0x0000E580
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SandBoxManager), "Initialize", new Type[]
		{
			typeof(CampaignGameStarter)
		})]
		private static void InitializeHook(CampaignGameStarter gameStarter)
		{
			gameStarter.RemoveBehaviors<BackstoryCampaignBehavior>();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0001038A File Offset: 0x0000E58A
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Campaign), "DefaultStartingPosition", 1)]
		private static void DefaultStartingPositionHook(ref Vec2 __result)
		{
			__result = new Vec2(1556.87f, 1280.49f);
		}

		// Token: 0x020002B8 RID: 696
		[HarmonyPatch]
		private class ConversationWandererIntroductionOnConditionPatch
		{
			// Token: 0x060015DF RID: 5599 RVA: 0x000C69E8 File Offset: 0x000C4BE8
			public static MethodBase TargetMethod()
			{
				return AccessTools.FindIncludingInnerTypes<MethodInfo>(typeof(LordConversationsCampaignBehavior), (Type t) => AccessTools.FirstMethod(t, (MethodInfo m) => m.Name.Contains("<conversation_wanderer_introduction_on_condition>") && m.ReturnType == typeof(bool)));
			}

			// Token: 0x060015E0 RID: 5600 RVA: 0x000C6A28 File Offset: 0x000C4C28
			public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
			{
				foreach (CodeInstruction instruction in instructions)
				{
					bool flag = instruction.opcode == OpCodes.Ldstr && CodeInstructionExtensions.OperandIs(instruction, "town_ES4");
					if (flag)
					{
						instruction.operand = "city_sili_jingzhaoyin_changan";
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
}
