using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000026 RID: 38
	[HarmonyPatch(typeof(PartyScreenManager), "GetRosterWithAllGameTroops")]
	public static class PartyScreenManagerPatch
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x0000ED90 File Offset: 0x0000CF90
		[HarmonyPostfix]
		private static void Postfix(ref TroopRoster __result)
		{
			bool flag = __result == null;
			if (!flag)
			{
				try
				{
					TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
					for (int i = 0; i < __result.Count; i++)
					{
						TroopRosterElement elementCopyAtIndex = __result.GetElementCopyAtIndex(i);
						bool flag2 = !TroopItemBlockUtils.ShouldBlockTroop(elementCopyAtIndex.Character);
						if (flag2)
						{
							troopRoster.AddToCounts(elementCopyAtIndex.Character, elementCopyAtIndex.Number, false, 0, 0, true, -1);
						}
					}
					__result = troopRoster;
				}
				catch (Exception ex)
				{
					TKLog.Instance.Debug("PartyScreenManagerPatch error: " + ex.Message);
				}
			}
		}
	}
}
