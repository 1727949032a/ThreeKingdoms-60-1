using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003E RID: 62
	[HarmonyPatch(typeof(TroopRoster), "ClampXp")]
	public class TroopRosterClampXpPatch
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00010A64 File Offset: 0x0000EC64
		[HarmonyPrefix]
		private static bool Prefix(TroopRoster __instance, int index)
		{
			bool result;
			try
			{
				bool flag = __instance == null || index < 0 || index >= __instance.Count;
				if (flag)
				{
					result = false;
				}
				else
				{
					CharacterObject characterAtIndex = __instance.GetCharacterAtIndex(index);
					bool flag2 = ((characterAtIndex != null) ? characterAtIndex.UpgradeTargets : null) == null;
					if (flag2)
					{
						result = false;
					}
					else
					{
						foreach (CharacterObject characterObject in characterAtIndex.UpgradeTargets)
						{
							bool flag3 = characterObject == null;
							if (flag3)
							{
								return false;
							}
						}
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				string str = "[Prefix] has err:";
				Exception ex2 = ex;
				instance.Debug(str + ((ex2 != null) ? ex2.ToString() : null));
				result = false;
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00010B2C File Offset: 0x0000ED2C
		[HarmonyFinalizer]
		private static void Finalizer(TroopRoster __instance, int index, Exception __exception)
		{
			bool flag = __exception is IndexOutOfRangeException;
			if (flag)
			{
				TKLog.Instance.Warning("[Finalizer] 阻止了ClampXp索引越界异常");
			}
			else
			{
				bool flag2 = __exception != null;
				if (flag2)
				{
					TKLog.Instance.Warning("[Finalizer] has err:" + ((__exception != null) ? __exception.ToString() : null));
				}
			}
		}
	}
}
