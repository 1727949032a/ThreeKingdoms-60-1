using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003A RID: 58
	[HarmonyPatch(typeof(SkillHelper), "GetEffectivePartyLeaderForSkill")]
	public static class SkillHelperGetEffectivePartyLeaderForSkillPatch
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x000105E0 File Offset: 0x0000E7E0
		[HarmonyPrefix]
		private static bool Prefix(PartyBase party, ref CharacterObject __result)
		{
			bool flag = party == null;
			bool result;
			if (flag)
			{
				__result = null;
				result = false;
			}
			else
			{
				bool flag2 = party.LeaderHero != null;
				if (flag2)
				{
					__result = party.LeaderHero.CharacterObject;
					result = false;
				}
				else
				{
					TroopRoster memberRoster = party.MemberRoster;
					bool flag3 = memberRoster == null || memberRoster.TotalManCount <= 0;
					if (flag3)
					{
						__result = null;
						result = false;
					}
					else
					{
						try
						{
							__result = memberRoster.GetCharacterAtIndex(0);
							result = false;
						}
						catch (Exception)
						{
							__result = null;
							result = false;
						}
					}
				}
			}
			return result;
		}
	}
}
