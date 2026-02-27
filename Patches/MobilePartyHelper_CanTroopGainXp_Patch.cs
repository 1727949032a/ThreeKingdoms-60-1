using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000037 RID: 55
	[HarmonyPatch(typeof(MobilePartyHelper), "CanTroopGainXp")]
	public class MobilePartyHelper_CanTroopGainXp_Patch
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00010484 File Offset: 0x0000E684
		private static bool Prefix(PartyBase owner, CharacterObject character, ref int gainableMaxXp, ref bool __result)
		{
			gainableMaxXp = 0;
			bool flag = owner == null || character == null;
			bool result;
			if (flag)
			{
				__result = false;
				result = false;
			}
			else
			{
				bool flag2 = owner.MemberRoster == null || character.UpgradeTargets == null;
				if (flag2)
				{
					__result = false;
					result = false;
				}
				else
				{
					int num = owner.MemberRoster.FindIndexOfTroop(character);
					bool flag3 = num < 0;
					if (flag3)
					{
						__result = false;
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}
	}
}
